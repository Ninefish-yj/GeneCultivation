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

        // 品质 11 档单轴阶梯：1=F .. 9=SSS，10=九律（专属于九律 9 条超能），
        // 11=主宰（各系主超能共用的专属最高档，如 fire_lord_01 火主）。
        public const int MaxGradeIndex = 11;
        public const int NinefoldGradeIndex = 10;
        public const int OverlordGradeIndex = 11;
        public const string GradeNinefold = "九律";
        public const string GradeOverlord = "主宰";
        private static readonly string[] GradeCodes = { "F", "E", "D", "C", "B", "A", "S", "SS", "SSS", "九律", "主宰" };
        private static readonly string[] GradeNamesZh = { "F级", "E级", "D级", "C级", "B级", "A级", "S级", "SS级", "SSS级", "九律", "主宰" };

        // 成长斜率：品质越高，每阶成长增幅越大（进化成功率/门槛亦随之更优）。主宰=最高档兜底。
        private static readonly float[] GrowthByGrade = { 0.85f, 0.92f, 1.00f, 1.06f, 1.12f, 1.20f, 1.28f, 1.36f, 1.45f, 1.55f, 1.65f };
        // 觉醒/定相稀有度权重：按潜力品质反向加权，F 最常见 1.0，SSS 0.005，九律 0.003，主宰 0.001（最稀有）。
        private static readonly float[] RarityByGrade = { 1f, 0.5f, 0.25f, 0.12f, 0.06f, 0.025f, 0.012f, 0.007f, 0.005f, 0.003f, 0.001f };
        // 进化成功率加成：每高一级 +6%（SSS 相对 F 额外 +48%）。
        private const float EvolveBonusPerStep = 0.06f;
        // 高品质进化门槛减免：每高一级少 4% 所需年数/境界（最低 50%）。
        private const float GateDiscountPerStep = 0.04f;

        public static string GradeOfTier(int pTier)
        {
            if (pTier < MinTier || pTier > MaxGradeIndex) return "—";
            return GradeCodes[pTier - MinTier];
        }

        /// <summary>品质序号：F=1..SSS=9、九律=10、主宰=11，非法返回 0。</summary>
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

        /// <summary>规范化品质码（F..SSS/九律/主宰）；非法返回 null。</summary>
        public static string NormalizeGrade(string pGrade)
        {
            int idx = GradeIndexOf(pGrade);
            return idx <= 0 ? null : GradeCodes[idx - 1];
        }

        /// <summary>本地化键：1~9 复用 proto_tier_1..9，10=九律 用 proto_quality_10，11=主宰 用 proto_quality_11。</summary>
        public static string LocalizationKey(string pGrade)
        {
            int idx = GradeIndexOf(pGrade);
            if (idx <= 0) return "proto_tier_1";
            return idx >= NinefoldGradeIndex ? "proto_quality_" + idx : "proto_tier_" + idx;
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

        /// <summary>
        /// 按单位结算品质：主超能（各系 *_lord_01，如 fire_lord_01 火主）觉醒时品质随机并随单位存档，
        /// 传入该单位的持久化品质（<see cref="AbilityCodexIdentity.GetQuality"/>）即覆盖条目静态值；
        /// 非主超能忽略持久化品质，维持原链顶派生逻辑（旧存档兼容）。
        /// </summary>
        public static string GradeOf(AbilityCodexEntry pEntry, IReadOnlyList<AbilityCodexEntry> pSeries, string pStoredGrade)
        {
            if (pEntry == null) return "—";
            if (AbilityHierarchy.IsLordEntry(pEntry) && GradeIndexOf(pStoredGrade) > 0)
                return GradeCodes[GradeIndexOf(pStoredGrade) - 1];
            return GradeOf(pEntry, pSeries);
        }

        /// <summary>
        /// 主超能觉醒品质随机：按 RarityByGrade 全 11 档权重（F..SSS + 九律 + 主宰）抽取，输入 [0,1)。
        /// 仅用于主超能；普通超能品质仍由传承链顶派生。
        /// </summary>
        public static string RollAwakenGrade(float pRoll01)
        {
            float total = 0f;
            for (int i = 0; i < RarityByGrade.Length; i++) total += RarityByGrade[i];
            if (total <= 0f) return GradeCodes[0];
            float r = pRoll01 <= 0f ? 0f : (pRoll01 >= 1f ? total * 0.999999f : pRoll01 * total);
            float acc = 0f;
            for (int i = 0; i < RarityByGrade.Length; i++)
            {
                acc += RarityByGrade[i];
                if (r < acc) return GradeCodes[i];
            }
            return GradeCodes[GradeCodes.Length - 1];
        }

        /// <summary>某档位的觉醒随机权重（主超能随机池用；[0,1) 区间占比 = 权重 / 总权重）。</summary>
        public static float AwakenGradeWeight(string pGrade)
        {
            int idx = GradeIndexOf(pGrade);
            return idx <= 0 ? 0f : RarityByGrade[idx - 1];
        }

        public static float AwakenGradeTotalWeight()
        {
            float total = 0f;
            for (int i = 0; i < RarityByGrade.Length; i++) total += RarityByGrade[i];
            return total;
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

        public static float GrowthFactor(AbilityCodexEntry pEntry, IReadOnlyList<AbilityCodexEntry> pSeries, string pStoredGrade)
        {
            if (pEntry == null) return 1f;
            return GrowthFactorForGrade(GradeOf(pEntry, pSeries, pStoredGrade));
        }

        public static float GrowthFactorForGrade(string pGrade)
        {
            int idx = GradeIndexOf(pGrade);
            if (idx <= 0) return 1f;
            if (idx > GrowthByGrade.Length) idx = GrowthByGrade.Length; // 兜底：未知高档次按最高档
            return GrowthByGrade[idx - 1];
        }

        public static float RarityWeight(AbilityCodexEntry pEntry, IReadOnlyList<AbilityCodexEntry> pSeries)
        {
            if (pEntry == null) return 0f;
            return RarityWeightForGrade(GradeOf(pEntry, pSeries));
        }

        public static float RarityWeightForGrade(string pGrade)
        {
            int idx = GradeIndexOf(pGrade);
            if (idx <= 0) return 1f;
            if (idx > RarityByGrade.Length) idx = RarityByGrade.Length;
            return RarityByGrade[idx - 1];
        }

        public static float EvolutionChanceBonus(string pGrade)
        {
            int idx = GradeIndexOf(pGrade);
            if (idx <= 0) return 0f;
            if (idx > MaxGradeIndex) idx = MaxGradeIndex; // 兜底：最高档给满加成
            return (idx - 1) * EvolveBonusPerStep;
        }

        public static float EvolutionChanceMul(AbilityCodexEntry pEntry, IReadOnlyList<AbilityCodexEntry> pSeries)
        {
            string g = GradeOf(pEntry, pSeries);
            return GrowthFactorForGrade(g) + EvolutionChanceBonus(g);
        }

        public static float EvolutionChanceMul(AbilityCodexEntry pEntry, IReadOnlyList<AbilityCodexEntry> pSeries, string pStoredGrade)
        {
            string g = GradeOf(pEntry, pSeries, pStoredGrade);
            return GrowthFactorForGrade(g) + EvolutionChanceBonus(g);
        }

        public static float GateDiscountFactor(string pGrade)
        {
            int idx = GradeIndexOf(pGrade);
            if (idx <= 0) return 1f;
            if (idx > MaxGradeIndex) idx = MaxGradeIndex;
            float f = 1f - (idx - 1) * GateDiscountPerStep;
            return f < 0.5f ? 0.5f : f;
        }

        /// <summary>单轴展示：统一「品质：X」，X 为 F~SSS、「九律」或「主宰」；非中文界面返回英文。</summary>
        public static string QualityLabel(AbilityCodexEntry pEntry, IReadOnlyList<AbilityCodexEntry> pChain)
        {
            if (pEntry == null) return string.Empty;
            return FormatQualityLabel(GradeOf(pEntry, pChain));
        }

        /// <summary>按单位展示：主超能使用该单位觉醒时随机持久化的品质。</summary>
        public static string QualityLabel(AbilityCodexEntry pEntry, IReadOnlyList<AbilityCodexEntry> pChain, string pStoredGrade)
        {
            if (pEntry == null) return string.Empty;
            return FormatQualityLabel(GradeOf(pEntry, pChain, pStoredGrade));
        }

        private static string FormatQualityLabel(string pGrade)
        {
            if (!Code.UI.UILocalization.IsEnglishUI) return "品质：" + pGrade;
            string key = LocalizationKey(pGrade);
            string raw = Code.UI.UILocalization.Get(key);
            if (string.IsNullOrEmpty(raw) || raw == key || raw.StartsWith("proto_tier_")) raw = pGrade;
            return "Quality: " + raw;
        }

        /// <summary>传承链展示名（纯逻辑，不带系别前缀；未知 legacy_ 链回落「系别·通用」，其余回落 ChainId 本身）。</summary>
        public static string ChainDisplayName(string pChainId)
        {
            switch (pChainId)
            {
                case "fire_law_01": case "fire_law_02": case "fire_law_03":
                case "fire_law_04": case "fire_law_05": case "fire_law_06":
                case "fire_law_07": case "fire_law_08": case "fire_law_09": return "九律";
                case "water_law_01": case "water_law_02": case "water_law_03":
                case "water_law_04": case "water_law_05": case "water_law_06":
                case "water_law_07": case "water_law_08": case "water_law_09": return "九律";
                case "fire_lampwick": return "灯芯";
                case "fire_ash": return "残烬";
                case "fire_flint": return "燧火";
                case "fire_molten": return "熔流";
                case "fire_hell": return "炎狱";
                case "fire_blaze": return "炽焰";
                case "fire_pyre": return "焚轮";
                case "fire_crucible": return "天炉";
                case "fire_lord_01": return "火主";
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

        /// <summary>品质码表（F..主宰）只读视图，供工具与测试使用。</summary>
        public static IReadOnlyList<string> AllGradeCodes { get { return GradeCodes; } }
    }
}