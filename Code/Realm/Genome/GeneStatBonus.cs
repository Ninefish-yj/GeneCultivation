// ============================================================
// v0.35.3: gene stat bonus - expression-level scaling + per-stat caps
//   P2: base_stats are static; here we reconcile by expression level
//       (low expression subtracts, high expression adds)
//   P4: every stat has a total cap so stacking all 35 genes stays sane
//   Only touches vanilla stats via SimObjectAccess.TryAddStat,
//   never rewrites the gene assets themselves.
// ============================================================
using System.Collections.Generic;
using UnityEngine;
using Code.Data;

namespace Code.Realm.Genome
{
    public static class GeneStatBonus
    {
        // ---- v0.43.0: 总上限大幅提升——基因是build核心，不是小补丁 ----
        public const float CapDamage = 150f;
        public const float CapArmor = 80f;
        public const float CapHealth = 2000f;
        public const float CapSpeed = 50f;
        public const float CapIntelligence = 60f;

        // ---- 基因等级倍率：Ⅰ级50% / Ⅱ级100% / Ⅲ级160% / Ⅳ级250% ----
        private static float LevelScale(int level)
        {
            switch (level)
            {
                case 1: return 0.5f;
                case 2: return 1.0f;
                case 3: return 1.6f;
                case 4: return 2.5f;
                default: return 1.0f;
            }
        }

        // ---- P2: expression level 0..5 -> 0.40 / 0.55 / 0.70 / 0.85 / 1.00 / 1.15 ----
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

        /// <summary>v0.43.0: 重构为「类型分组 × 等级倍率」，数值大幅放大，等级差距拉开</summary>
        private static void BaseOf(string pGeneId, Dictionary<string, float> pOut)
        {
            if (string.IsNullOrEmpty(pGeneId) || pOut == null) return;

            // 特殊基因不分级
            if (pGeneId == "gene_super_source" || pGeneId == "gene_divine")
            {
                Add(pOut, "damage", 10f); Add(pOut, "health", 100f);
                Add(pOut, "speed", 5f); Add(pOut, "armor", 6f);
                return;
            }

            // 解析基因 id：gene_ess_fire_3 → 类型="fire"，等级=3
            int underscoreIdx = pGeneId.LastIndexOf('_');
            if (underscoreIdx <= 0 || underscoreIdx >= pGeneId.Length - 1) return;
            int level;
            if (!int.TryParse(pGeneId.Substring(underscoreIdx + 1), out level) || level < 1 || level > 4) return;
            string type = pGeneId.Substring(0, underscoreIdx); // e.g. "gene_ess_fire" / "gene_mech_strike"

            float scale = LevelScale(level);

            // ---- 本质基因（gene_ess_*）----
            if (type.StartsWith("gene_ess_"))
            {
                string elem = type.Substring("gene_ess_".Length);
                switch (elem)
                {
                    // 攻击向：火/雷/金/血/兽/死亡
                    case "fire": case "thunder": case "metal":
                    case "blood": case "beast": case "death":
                        Add(pOut, "damage", 12f * scale); return;
                    // 生存向：水/木/生命/自然/冰
                    case "water": case "wood": case "life":
                    case "nature": case "frost":
                        Add(pOut, "health", 120f * scale); return;
                    // 速度向：风/影/时空
                    case "wind": case "shadow": case "spacetime":
                        Add(pOut, "speed", 8f * scale); return;
                    // 防御向：土/强化
                    case "earth": case "fortify":
                        Add(pOut, "armor", 10f * scale); return;
                    // 特殊向：光/精神/星辰/神话/命运/召唤
                    case "light": case "psychic": case "celestial":
                    case "myth": case "fate": case "summon":
                        Add(pOut, "intelligence", 7f * scale); return;
                }
            }

            // ---- 机制基因（gene_mech_*）----
            if (type.StartsWith("gene_mech_"))
            {
                string mech = type.Substring("gene_mech_".Length);
                switch (mech)
                {
                    case "strike": case "chain": case "burn":
                        Add(pOut, "damage", 15f * scale); return;
                    case "guard": case "erode": case "reflect":
                        Add(pOut, "armor", 12f * scale); return;
                    case "evade":
                        Add(pOut, "speed", 12f * scale); return;
                    case "heal":
                        Add(pOut, "health", 120f * scale); return;
                    case "drain":
                        Add(pOut, "health", 60f * scale); return;
                    case "control": case "summon":
                        Add(pOut, "intelligence", 8f * scale); return;
                    case "domain":
                        Add(pOut, "health", 80f * scale); return;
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

        // v0.47.0：复用缓冲。原来每个单位每年为每个基因 new 一个 Dictionary（G+1 个/单位），
        // 年度结算 1000 单位就是上万次字典分配。
        private static readonly Dictionary<string, float> _desiredBuf = new Dictionary<string, float>();
        private static readonly Dictionary<string, float> _oneBuf = new Dictionary<string, float>();

        /// <summary>Annual reconcile: recompute by current expression level and write the delta into vanilla stats.</summary>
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

        /// <summary>Drop the record on death / body swap so reused ids never inherit stale deltas.</summary>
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
