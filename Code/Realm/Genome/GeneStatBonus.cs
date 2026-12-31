using System.Collections.Generic;
using UnityEngine;
using Code.Data;

namespace Code.Realm.Genome
{
    public static class GeneStatBonus
    {
        public const float CapDamage = 150f;
        public const float CapArmor = 80f;
        public const float CapHealth = 2000f;
        public const float CapSpeed = 50f;
        public const float CapIntelligence = 60f;

        private static float LevelScale(int level)
        {
            switch (level)
            {
                case 1: return 0.5f;
                case 2: return 1.0f;
                case 3: return 1.6f;
                case 4: return 2.5f;
                case 5: return 3.6f;
                case 6: return 5.0f;
                default: return 1.0f;
            }
        }

        internal static readonly Dictionary<long, Dictionary<string, float>> _applied
            = new Dictionary<long, Dictionary<string, float>>();

        private static void Add(Dictionary<string, float> p, string k, float v)
        {
            float cur;
            p.TryGetValue(k, out cur);
            p[k] = cur + v;
        }

        private static void BaseOf(string pGeneId, Dictionary<string, float> pOut)
        {
            if (string.IsNullOrEmpty(pGeneId) || pOut == null) return;

            if (pGeneId == "gene_super_source")
            {
                Add(pOut, "damage", 10f); Add(pOut, "health", 100f);
                Add(pOut, "speed", 5f); Add(pOut, "armor", 6f);
                return;
            }

            int underscoreIdx = pGeneId.LastIndexOf('_');
            if (underscoreIdx <= 0 || underscoreIdx >= pGeneId.Length - 1) return;
            int level;
            if (!int.TryParse(pGeneId.Substring(underscoreIdx + 1), out level) || level < 1 || level > 6) return;
            string type = pGeneId.Substring(0, underscoreIdx);

            float scale = LevelScale(level);

            if (type.StartsWith("gene_ess_"))
            {
                string elem = type.Substring("gene_ess_".Length);
                switch (elem)
                {
                    case "fire": case "thunder": case "metal":
                    case "blood": case "beast": case "death":
                    case "poison": case "crystal": case "sound":
                        Add(pOut, "damage", 15f * scale); return;
                    case "water": case "wood": case "life":
                    case "nature": case "frost":
                        Add(pOut, "health", 120f * scale); return;
                    case "wind": case "shadow": case "spacetime":
                        Add(pOut, "speed", 10f * scale); return;
                    case "earth": case "fortify": case "sand":
                        Add(pOut, "armor", 12f * scale); return;
                    case "light": case "psychic": case "celestial":
                    case "myth": case "fate": case "summon": case "illusion":
                        Add(pOut, "intelligence", 8f * scale); return;
                }
            }
        }

        private static float CapOf(string pKey)
        {
            switch (pKey)
            {
                case "damage": return CapDamage;
                case "armor": return CapArmor;
                case "health": return CapHealth;
                case "speed": return CapSpeed;
                case "intelligence": return CapIntelligence;
                default: return 0f;
            }
        }

        private static Dictionary<string, float> BuildCaps()
        {
            return new Dictionary<string, float>
            {
                { "damage", CapDamage },
                { "armor", CapArmor },
                { "health", CapHealth },
                { "speed", CapSpeed },
                { "intelligence", CapIntelligence },
            };
        }

        private static readonly Dictionary<string, float> _caps = BuildCaps();
        private static readonly Dictionary<string, float> _desiredBuf = new Dictionary<string, float>();
        private static readonly Dictionary<string, float> _oneBuf = new Dictionary<string, float>();

        /// <summary>
        /// 年度重算基因加成：按本轮已挂载基因重算期望加成，与上一轮已落地记录比较出差量，
        /// 上升项加正增量、下降 / 卸载项加负增量回退；基因全部卸载时按已落地记录全量回退。
        /// </summary>
        public static void ApplyAnnual(Actor pActor)
        {
            if (pActor == null || !pActor.isAlive()) return;
            long aid = pActor.getID();

            var desired = _desiredBuf;
            desired.Clear();

            var genes = CultivationData.GetUnlockedElements(pActor);
            if (genes != null)
            {
                for (int i = 0; i < genes.Count; i++)
                {
                    string id = genes[i];
                    if (!GenomeEffects.IsGeneMounted(pActor, id)) continue;
                    var one = _oneBuf;
                    one.Clear();
                    BaseOf(id, one);
                    if (one.Count == 0) continue;
                    // 固定基础值 100% 结算；满协同基因 ×2。
                    float synergy = GenomeEffects.GetSynergyMultiplier(pActor, id);
                    foreach (var kv in one)
                    {
                        float cap = CapOf(kv.Key);
                        float cur;
                        desired.TryGetValue(kv.Key, out cur);
                        float next = cur + kv.Value * synergy;
                        desired[kv.Key] = cap > 0f ? Mathf.Min(next, cap) : next;
                    }
                }
            }

            Dictionary<string, float> had;
            if (!_applied.TryGetValue(aid, out had))
            {
                had = new Dictionary<string, float>();
                _applied[aid] = had;
            }

            var deltas = GeneStatBonusCore.ComputeDeltas(desired, had, _caps);
            foreach (var kv in deltas)
            {
                if (SimObjectAccess.TryAddStat(pActor, kv.Key, kv.Value, out _))
                {
                    float newValue;
                    desired.TryGetValue(kv.Key, out newValue);
                    had[kv.Key] = newValue;
                }
            }
        }

        /// <summary>
        /// 移除单位的基因加成记录。单位存活时先按已落地记录回退自身加成；
        /// 单位已死亡 / 跨世界（属性已无意义）或记录不存在时，直接清记录，不对失效 actor 写属性。
        /// </summary>
        public static void Forget(Actor pActor)
        {
            if (pActor == null) return;
            long aid = pActor.getID();

            Dictionary<string, float> had;
            if (!_applied.TryGetValue(aid, out had) || had.Count == 0)
            {
                _applied.Remove(aid);
                return;
            }

            if (pActor.isAlive())
            {
                foreach (var kv in had)
                {
                    float delta = -kv.Value;
                    if (System.Math.Abs(delta) < GeneStatBonusCore.DeltaEpsilon) continue;
                    SimObjectAccess.TryAddStat(pActor, kv.Key, delta, out _);
                }
            }
            _applied.Remove(aid);
        }

        public static void ClearAll()
        {
            _applied.Clear();
        }
    }
}
