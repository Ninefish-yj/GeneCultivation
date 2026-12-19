using System.Collections.Generic;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 超能「潜力品质」纯逻辑层（无 UnityEngine 依赖，可单测）：
    /// Tier 是当前阶位/当前强度（1~9 阶）；潜力品质 F~SSS 是贴在成长命格上的成长上限评级，
    /// 由同系 Tier+1 进化链的链顶（Ceiling）派生，不随当前阶位波动。
    /// </summary>
    public static class AbilityQuality
    {
        public const int MinTier = 1;
        public const int MaxTier = 9;

        // 品质 10 档单轴阶梯：1=F .. 9=SSS，10=九律（SSS 之上的最高档，专属于九律 9 条超能）
        public const int MaxGradeIndex = 10;
        private static readonly string[] GradeCodes = { "F", "E", "D", "C", "B", "A", "S", "SS", "SSS", "九律" };
        private static readonly string[] GradeNamesZh = { "F级", "E级", "D级", "C级", "B级", "A级", "S级", "SS级", "SSS级", "九律" };

        // 成长斜率：品质越高，每阶成长增幅越大（进化成功率/门槛亦随之更优）。
        private static readonly float[] GrowthByGrade = { 0.85f, 0.92f, 1.00f, 1.06f, 1.12f, 1.20f, 1.28f, 1.36f, 1.45f, 1.55f };
        // 觉醒/定相稀有度权重：按潜力品质反向加权，F 最常见 1.0，SSS 最稀有 0.005。
        private static readonly float[] RarityByGrade = { 1f, 0.5f, 0.25f, 0.12f, 0.06f, 0.025f, 0.012f, 0.007f, 0.005f, 0.003f };
        // 进化成功率加成：每高一级 +6%（SSS 相对 F 额外 +48%）。
        private const float EvolveBonusPerStep = 0.06f;
        // 高品质进化门槛减免：每高一级少 4% 所需年数/境界（最低 50%）。
        private const float GateDiscountPerStep = 0.04f;

        public static string GradeOfTier(int pTier)
        {
            if (pTier < MinTier || pTier > MaxGradeIndex) return "—";
            return GradeCodes[pTier - MinTier];
        }

        /// <summary>品质序号：F=1..SSS=9、九律=10，非法返回 0。</summary>
        public static int GradeIndexOf(string pGrade)
        {
            if (string.IsNullOrEmpty(pGrade)) return 0;
            string g = pGrade.Trim().ToUpperInvariant();
            int numeric;
            if (int.TryParse(g, out numeric) && numeric >= 1 && numeric <= MaxGradeIndex) return numeric;
            if (g.Length > 1 && g[g.Length - 1] == '级') g = g.Substring(0, g.Length - 1);
            for (int i = 0; i < GradeCodes.Length; i++)
                if (GradeCodes[i] == g) return i + 1;
            return 0;
        }

        /// <summary>本地化键：1~9 复用 proto_tier_1..9，10=九律 用 proto_quality_10。</summary>
        public static string LocalizationKey(string pGrade)
        {
            int idx = GradeIndexOf(pGrade);
            if (idx <= 0) return "proto_tier_1";
            return idx == MaxGradeIndex ? "proto_quality_10" : "proto_tier_" + idx;
        }

        public static string QualityName(string pGrade)
        {
            int idx = GradeIndexOf(pGrade);
            return idx <= 0 ? "—" : GradeNamesZh[idx - 1];
        }

        /// <summary>同传承链（ChainKey）内的下一阶条目（Tier+1）；无则返回 null。纯逻辑，供进化与测试共用。</summary>
        public static AbilityCodexEntry NextInChain(AbilityCodexEntry pEntry, IReadOnlyList<AbilityCodexEntry> pChain)
        {
            if (pEntry == null || pChain == null) return null;
            if (pEntry.Tier >= MaxTier) return null;
            for (int i = 0; i < pChain.Count; i++)
            {
                AbilityCodexEntry c = pChain[i];
                if (c == null) continue;
                if (c.ChainKey != pEntry.ChainKey) continue;
                if (c.Tier == pEntry.Tier + 1) return c;
            }
            return null;
        }

        /// <summary>
        /// 沿同 ChainKey（ChainId）的 Tier+1 链往上找最高可达阶位；防环（访问集合 + 步数上限）。
        /// 无后续进化条目则 ceiling = 自身 Tier。传入 ByChain 列表即可（传 BySeries 亦可，仍按同链过滤）。
        /// </summary>
        public static int CeilingTier(AbilityCodexEntry pEntry, IReadOnlyList<AbilityCodexEntry> pSeries)
        {
            if (pEntry == null) return 0;
            int selfTier = ClampTier(pEntry.Tier);
            if (pSeries == null || pSeries.Count == 0) return selfTier;

            var visited = new HashSet<string>();
            if (!string.IsNullOrEmpty(pEntry.Id)) visited.Add(pEntry.Id);
            AbilityCodexEntry cur = pEntry;
            int best = selfTier;
            for (int guard = 0; guard < MaxTier + 1; guard++)
            {
                AbilityCodexEntry next = null;
                for (int i = 0; i < pSeries.Count; i++)
                {
                    AbilityCodexEntry c = pSeries[i];
                    if (c == null) continue;
                    if (c.ChainKey != cur.ChainKey) continue;
                    if (c.Tier != cur.Tier + 1) continue;
                    if (!string.IsNullOrEmpty(c.Id) && visited.Contains(c.Id)) continue;
                    next = c;
                    break;
                }
                if (next == null) break;
                if (!string.IsNullOrEmpty(next.Id)) visited.Add(next.Id);
                cur = next;
                int t = ClampTier(cur.Tier);
                if (t > best) best = t;
            }
            return best;
        }

        /// <summary>潜力品质：优先显式覆写 Potential，否则由链顶派生。</summary>
        public static string GradeOf(AbilityCodexEntry pEntry, IReadOnlyList<AbilityCodexEntry> pSeries)
        {
            if (pEntry == null) return "—";
            if (GradeIndexOf(pEntry.Potential) > 0) return GradeCodes[GradeIndexOf(pEntry.Potential) - 1];
            return GradeOfTier(CeilingTier(pEntry, pSeries));
        }

        public static int RemainingSteps(AbilityCodexEntry pEntry, IReadOnlyList<AbilityCodexEntry> pSeries)
        {
            if (pEntry == null) return 0;
            int ceiling = CeilingTier(pEntry, pSeries);
            return ceiling > pEntry.Tier ? ceiling - pEntry.Tier : 0;
        }

        /// <summary>该条目的潜力是否已走到链顶（无剩余步数）。</summary>
        public static bool IsPotentialRealized(AbilityCodexEntry pEntry, IReadOnlyList<AbilityCodexEntry> pSeries)
        {
            return pEntry != null && RemainingSteps(pEntry, pSeries) == 0;
        }

        public static float GrowthFactor(AbilityCodexEntry pEntry, IReadOnlyList<AbilityCodexEntry> pSeries)
        {
            if (pEntry == null) return 1f;
            return GrowthFactorForGrade(GradeOf(pEntry, pSeries));
        }

        public static float GrowthFactorForGrade(string pGrade)
        {
            int idx = GradeIndexOf(pGrade);
            return idx <= 0 ? 1f : GrowthByGrade[idx - 1];
        }

        public static float RarityWeight(AbilityCodexEntry pEntry, IReadOnlyList<AbilityCodexEntry> pSeries)
        {
            if (pEntry == null) return 0f;
            return RarityWeightForGrade(GradeOf(pEntry, pSeries));
        }

        public static float RarityWeightForGrade(string pGrade)
        {
            int idx = GradeIndexOf(pGrade);
            return idx <= 0 ? 1f : RarityByGrade[idx - 1];
        }

        public static float EvolutionChanceBonus(string pGrade)
        {
            int idx = GradeIndexOf(pGrade);
            return idx <= 0 ? 0f : (idx - 1) * EvolveBonusPerStep;
        }

        public static float EvolutionChanceMul(AbilityCodexEntry pEntry, IReadOnlyList<AbilityCodexEntry> pSeries)
        {
            string g = GradeOf(pEntry, pSeries);
            return GrowthFactorForGrade(g) + EvolutionChanceBonus(g);
        }

        public static float GateDiscountFactor(string pGrade)
        {
            int idx = GradeIndexOf(pGrade);
            if (idx <= 0) return 1f;
            float f = 1f - (idx - 1) * GateDiscountPerStep;
            return f < 0.5f ? 0.5f : f;
        }

        /// <summary>单轴展示：统一「品质：X」，X 为 F~SSS 或「九律」。</summary>
        public static string QualityLabel(AbilityCodexEntry pEntry, IReadOnlyList<AbilityCodexEntry> pChain)
        {
            if (pEntry == null) return string.Empty;
            return "品质：" + GradeOf(pEntry, pChain);
        }

        /// <summary>传承链展示名（纯逻辑，不带系别前缀；未知 legacy_ 链回落「系别·通用」，其余回落 ChainId 本身）。</summary>
        public static string ChainDisplayName(string pChainId)
        {
            switch (pChainId)
            {
                case "fire_law_01": case "fire_law_02": case "fire_law_03":
                case "fire_law_04": case "fire_law_05": case "fire_law_06":
                case "fire_law_07": case "fire_law_08": case "fire_law_09": return "九律";
                case "fire_lampwick": return "灯芯";
                case "fire_ash": return "残烬";
                case "fire_flint": return "燧火";
                case "fire_molten": return "熔流";
                case "fire_hell": return "炎狱";
                case "fire_blaze": return "炽焰";
                case "fire_pyre": return "焚轮";
                case "fire_crucible": return "天炉";
                default:
                    if (!string.IsNullOrEmpty(pChainId) && pChainId.StartsWith("legacy_")) return pChainId.Substring(7) + "系·通用";
                    return pChainId ?? string.Empty;
            }
        }

        private static int ClampTier(int pTier)
        {
            if (pTier < MinTier) return MinTier;
            if (pTier > MaxTier) return MaxTier;
            return pTier;
        }
    }
}