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

        public static float ExpressionScale(int pLevel)
        {
            return 0.40f + 0.15f * Mathf.Clamp(pLevel, 0, 5);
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

        private static readonly Dictionary<string, float> _desiredBuf = new Dictionary<string, float>();
        private static readonly Dictionary<string, float> _oneBuf = new Dictionary<string, float>();

        public static void ApplyAnnual(Actor pActor)
        {
            if (pActor == null || !pActor.isAlive()) return;
            var genes = CultivationData.GetUnlockedElements(pActor);
            if (genes == null || genes.Count == 0) return;

            var desired = _desiredBuf;
            desired.Clear();
            for (int i = 0; i < genes.Count; i++)
            {
                string id = genes[i];
                if (!GenomeEffects.IsGeneMounted(pActor, id)) continue;
                var one = _oneBuf;
                one.Clear();
                BaseOf(id, one);
                if (one.Count == 0) continue;
                float scale = ExpressionScale(GenomeEffects.GetExpressionLevel(pActor, id));
                foreach (var kv in one)
                {
                    float cap = CapOf(kv.Key);
                    float cur;
                    desired.TryGetValue(kv.Key, out cur);
                    float next = cur + kv.Value * scale;
                    desired[kv.Key] = cap > 0f ? Mathf.Min(next, cap) : next;
                }
            }
            if (desired.Count == 0) return;

            long aid = pActor.getID();
            Dictionary<string, float> had;
            if (!_applied.TryGetValue(aid, out had))
            {
                had = new Dictionary<string, float>();
                _applied[aid] = had;
            }
            foreach (var kv in desired)
            {
                float prev;
                had.TryGetValue(kv.Key, out prev);
                float delta = kv.Value - prev;
                if (Mathf.Abs(delta) < 0.01f) continue;
                float after;
                if (SimObjectAccess.TryAddStat(pActor, kv.Key, delta, out after))
                    had[kv.Key] = kv.Value;
            }
        }

        public static void Forget(Actor pActor)
        {
            if (pActor == null) return;
            _applied.Remove(pActor.getID());
        }

        public static void ClearAll()
        {
            _applied.Clear();
        }
    }
}
