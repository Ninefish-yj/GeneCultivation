using System.Collections.Generic;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 超能「品质」纯逻辑层（无 UnityEngine 依赖，可单测）：
    /// 口径（自进化）：每条超能永久独立，品质是条目自带的静态属性（F~SSS/九律/主宰，显式落在条目上）；
    /// 阶位是单位持有这条超能的「当前阶位」——初始取条目 Tier，自进化时原地 +1（不换条目、不改名），
    /// 上限为该超能自身品质对应的封顶阶位（品质表：F=1..SSS=9、九律=10、主宰=11）。
    /// 同源分组标签 ChainId 只用于展示归类，不再参与进化/品质/上限推导。
    /// </summary>
    public static class AbilityQuality
    {
        public const int MinTier = 1;
        // 品质 11 档单轴阶梯：1=F .. 9=SSS，10=九律（九律超能专属档），11=主宰（各系主超能最高档）。
        public const int MaxGradeIndex = 11;
        public const int NinefoldGradeIndex = 10;
        public const int OverlordGradeIndex = 11;
        /// <summary>条目自带品质对应的最高封顶阶位（主宰=11；SSS=9、九律=10）。</summary>
        public const int MaxTier = MaxGradeIndex;
        public const string GradeNinefold = "九律";
        public const string GradeOverlord = "主宰";
        private static readonly string[] GradeCodes = { "F", "E", "D", "C", "B", "A", "S", "SS", "SSS", "九律", "主宰" };
        private static readonly string[] GradeNamesZh = { "F级", "E级", "D级", "C级", "B级", "A级", "S级", "SS级", "SSS级", "九律", "主宰" };

        // 成长斜率：品质越高，每阶成长增幅越大（进化成功率/门槛亦随之更优）。主宰=最高档兜底。
        private static readonly float[] GrowthByGrade = { 0.85f, 0.92f, 1.00f, 1.06f, 1.12f, 1.20f, 1.28f, 1.36f, 1.45f, 1.55f, 1.65f };
        // 觉醒/定相稀有度权重：按品质反向加权，F 最常见 1.0，SSS 0.005，九律 0.003，主宰 0.001（最稀有）。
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

        /// <summary>
        /// 条目自带品质（静态事实源）：显式落在条目上的 Quality；若为空（旧构造/兜底）则按条目初始阶位推导 GradeOfTier(Tier)。
        /// 不再沿 ChainId 链顶派生。
        /// </summary>
        public static string GradeOf(AbilityCodexEntry pEntry)
        {
            if (pEntry == null) return "—";
            int idx = GradeIndexOf(pEntry.Quality);
            if (idx > 0) return GradeCodes[idx - 1];
            return GradeOfTier(ClampTier(pEntry.Tier));
        }

        /// <summary>
        /// 按单位结算品质：品质恒取条目自带；仅主超能（各系 *_lord_01）额外允许该单位觉醒时随机落定并持久化的品质覆盖
        /// （<see cref="AbilityCodexIdentity.GetQuality"/>）；普通超能忽略持久化品质。
        /// </summary>
        public static string GradeOf(AbilityCodexEntry pEntry, string pStoredGrade)
        {
            if (pEntry == null) return "—";
            if (AbilityHierarchy.IsLordEntry(pEntry) && GradeIndexOf(pStoredGrade) > 0)
                return GradeCodes[GradeIndexOf(pStoredGrade) - 1];
            return GradeOf(pEntry);
        }

        /// <summary>条目品质对应的封顶阶位：F=1..SSS=9、九律=10、主宰=11；且不低于条目初始阶位。</summary>
        public static int CeilingTier(AbilityCodexEntry pEntry)
        {
            if (pEntry == null) return 0;
            return CeilingTierOfGrade(GradeOf(pEntry), pEntry.Tier);
        }

        /// <summary>按单位结算封顶阶位：主超能以其觉醒落定的持久化品质为准，普通超能恒取条目自带品质。</summary>
        public static int CeilingTier(AbilityCodexEntry pEntry, string pStoredGrade)
        {
            if (pEntry == null) return 0;
            return CeilingTierOfGrade(GradeOf(pEntry, pStoredGrade), pEntry.Tier);
        }

        /// <summary>按指定品质（主超能持久化品质）与条目初始阶位算封顶阶位。</summary>
        public static int CeilingTierOfGrade(string pGrade, int pBaseTier)
        {
            int baseTier = ClampTier(pBaseTier);
            int idx = GradeIndexOf(pGrade);
            int ceiling = idx > 0 ? idx : baseTier;
            return ceiling < baseTier ? baseTier : ceiling;
        }

        /// <summary>
        /// 单位持有这条超能的「当前阶位」：持久化值（0=旧档缺省）回落条目初始阶位；夹在 [初始阶位, 品质封顶] 内。
        /// </summary>
        public static int CurrentTier(AbilityCodexEntry pEntry, int pStoredTier)
        {
            return CurrentTier(pEntry, null, pStoredTier);
        }

        /// <summary>按单位结算当前阶位（主超能以持久化品质封顶，普通超能以条目自带品质封顶）。</summary>
        public static int CurrentTier(AbilityCodexEntry pEntry, string pStoredGrade, int pStoredTier)
        {
            if (pEntry == null) return 0;
            int baseTier = ClampTier(pEntry.Tier);
            int ceiling = CeilingTier(pEntry, pStoredGrade);
            int tier = pStoredTier > 0 ? pStoredTier : baseTier;
            if (tier < baseTier) tier = baseTier;
            if (tier > ceiling) tier = ceiling;
            return tier;
        }

        /// <summary>
        /// 自进化的下一阶位（纯逻辑）：当前阶位 +1；已达该超能品质封顶则返回 0（不可再升）。
        /// 只在同一条超能自身升阶，永远不返回、不切换成任何其他条目。
        /// </summary>
        public static int NextTier(AbilityCodexEntry pEntry, string pStoredGrade, int pCurrentTier)
        {
            if (pEntry == null) return 0;
            int current = CurrentTier(pEntry, pStoredGrade, pCurrentTier);
            int ceiling = CeilingTier(pEntry, pStoredGrade);
            return current < ceiling ? current + 1 : 0;
        }

        public static int NextTier(AbilityCodexEntry pEntry, int pCurrentTier)
        {
            return NextTier(pEntry, null, pCurrentTier);
        }

        /// <summary>当前阶位距封顶还差几阶（已封顶返回 0）。</summary>
        public static int RemainingSteps(AbilityCodexEntry pEntry, int pCurrentTier)
        {
            return RemainingSteps(pEntry, null, pCurrentTier);
        }

        /// <summary>按单位结算剩余阶位（主超能以持久化品质为准）。</summary>
        public static int RemainingSteps(AbilityCodexEntry pEntry, string pStoredGrade, int pCurrentTier)
        {
            if (pEntry == null) return 0;
            int ceiling = CeilingTier(pEntry, pStoredGrade);
            int current = CurrentTier(pEntry, pStoredGrade, pCurrentTier);
            return ceiling > current ? ceiling - current : 0;
        }

        /// <summary>该超能当前是否已走到品质封顶（无剩余阶位）。</summary>
        public static bool IsPotentialRealized(AbilityCodexEntry pEntry, int pCurrentTier)
        {
            return pEntry != null && RemainingSteps(pEntry, pCurrentTier) == 0;
        }

        /// <summary>
        /// 主超能觉醒品质随机：按 RarityByGrade 全 11 档权重（F..SSS + 九律 + 主宰）抽取，输入 [0,1)。
        /// 仅用于主超能；普通超能品质恒取条目自带 Quality。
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

        public static float GrowthFactor(AbilityCodexEntry pEntry)
        {
            if (pEntry == null) return 1f;
            return GrowthFactorForGrade(GradeOf(pEntry));
        }

        public static float GrowthFactor(AbilityCodexEntry pEntry, string pStoredGrade)
        {
            if (pEntry == null) return 1f;
            return GrowthFactorForGrade(GradeOf(pEntry, pStoredGrade));
        }

        public static float GrowthFactorForGrade(string pGrade)
        {
            int idx = GradeIndexOf(pGrade);
            if (idx <= 0) return 1f;
            if (idx > GrowthByGrade.Length) idx = GrowthByGrade.Length; // 兜底：未知高档次按最高档
            return GrowthByGrade[idx - 1];
        }

        public static float RarityWeight(AbilityCodexEntry pEntry)
        {
            if (pEntry == null) return 0f;
            return RarityWeightForGrade(GradeOf(pEntry));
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

        public static float EvolutionChanceMul(AbilityCodexEntry pEntry)
        {
            string g = GradeOf(pEntry);
            return GrowthFactorForGrade(g) + EvolutionChanceBonus(g);
        }

        public static float EvolutionChanceMul(AbilityCodexEntry pEntry, string pStoredGrade)
        {
            string g = GradeOf(pEntry, pStoredGrade);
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
        public static string QualityLabel(AbilityCodexEntry pEntry)
        {
            if (pEntry == null) return string.Empty;
            return FormatQualityLabel(GradeOf(pEntry));
        }

        /// <summary>按单位展示：主超能使用该单位觉醒时随机持久化的品质。</summary>
        public static string QualityLabel(AbilityCodexEntry pEntry, string pStoredGrade)
        {
            if (pEntry == null) return string.Empty;
            return FormatQualityLabel(GradeOf(pEntry, pStoredGrade));
        }

        private static string FormatQualityLabel(string pGrade)
        {
            if (!Code.UI.UILocalization.IsEnglishUI) return "品质：" + pGrade;
            string key = LocalizationKey(pGrade);
            string raw = Code.UI.UILocalization.Get(key);
            if (string.IsNullOrEmpty(raw) || raw == key || raw.StartsWith("proto_tier_")) raw = pGrade;
            return "Quality: " + raw;
        }

        /// <summary>同源分组展示名（纯逻辑，不带系别前缀；未知 legacy_ 链回落「系别·通用」，其余回落 ChainId 本身）。仅作标签展示，不参与任何推导。</summary>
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
                case "water_spring": return "泉脉";
                case "water_lord_01": return "水主";
                // <<WATER_EXTRA_START>>
                case "water_dew": return "露珠";
                case "water_moss": return "苔痕";
                case "water_eave": return "檐滴";
                case "water_puddle": return "水洼";
                case "water_well": return "井水";
                case "water_bubble": return "泡影";
                case "water_drizzle": return "雨丝";
                case "water_inkstone": return "砚池";
                case "water_sweat": return "汗珠";
                case "water_tear": return "泪痕";
                case "water_mud": return "泥浆";
                case "water_mistveil": return "雾纱";
                case "water_wash": return "洗尘";
                case "water_kettle": return "壶汽";
                case "water_tea": return "茶沫";
                case "water_pebble": return "溪石";
                case "water_dampsmoke": return "湿烟";
                case "water_ripple": return "水纹";
                case "water_brook": return "浅溪";
                case "water_finerain": return "细雨";
                case "water_oldwell": return "古井";
                case "water_lotus": return "荷塘";
                case "water_mist": return "岚雾";
                case "water_hillspring": return "山泉";
                case "water_rinse": return "濯洗";
                case "water_soak": return "浸渍";
                case "water_splash": return "溅浪";
                case "water_rapid": return "激流";
                case "water_rainstorm": return "骤雨";
                case "water_drown": return "溺";
                case "water_mire": return "泥沼";
                case "water_fog": return "雾障";
                case "water_leak": return "漏雨";
                case "water_river": return "江河";
                case "water_fall": return "飞瀑";
                case "water_whirl": return "涡流";
                case "water_tide": return "潮汐";
                case "water_wave": return "海浪";
                case "water_deluge": return "覆舟";
                case "water_flood": return "洪";
                case "water_whirleye": return "涡眼";
                case "water_abyss": return "渊潮";
                case "water_homeflow": return "归流";
                case "water_tsunami": return "海啸";
                case "water_galaxy": return "天河";
                case "water_skyabyss": return "天渊";
                case "water_styx": return "冥河";
                case "water_primordial": return "太一";
                case "water_endless": return "无尽海";
                case "water_drive": return "驭水";
                // <<WATER_EXTRA_END>>
                // <<THUNDER_FIRE_CHAIN_START>>
                case "thunder_law_01":
                case "thunder_law_02":
                case "thunder_law_03":
                case "thunder_law_04":
                case "thunder_law_05":
                case "thunder_law_06":
                case "thunder_law_07":
                case "thunder_law_08":
                case "thunder_law_09": return "九律";
                case "thunder_f_static": return "静电";
                case "thunder_f_sting": return "蛰刺";
                case "thunder_f_mote": return "微芒";
                case "thunder_f_magnet": return "磁屑";
                case "thunder_f_hum": return "细鸣";
                case "thunder_f_gleam": return "闪粉";
                case "thunder_f_down": return "电絮";
                case "thunder_f_tingle": return "麻酥";
                case "thunder_f_goss": return "游丝";
                case "thunder_e_current": return "细电";
                case "thunder_e_before": return "雨前";
                case "thunder_e_wick": return "灯芯";
                case "thunder_e_flint": return "燧石";
                case "thunder_e_scar": return "痕电";
                case "thunder_e_mist": return "雾电";
                case "thunder_e_goss": return "游丝";
                case "thunder_e_coin": return "磁钱";
                case "thunder_d_chain": return "串电";
                case "thunder_d_swarm": return "萤群";
                case "thunder_d_net": return "电罗";
                case "thunder_d_sigil": return "符电";
                case "thunder_d_char": return "炭电";
                case "thunder_d_haze": return "烟电";
                case "thunder_d_barrage": return "蛰雨";
                case "thunder_d_puff": return "毛团";
                case "thunder_d_slip": return "溜电";
                case "thunder_c_forge": return "锻电";
                case "thunder_c_weave": return "织电";
                case "thunder_c_skin": return "燃肤";
                case "thunder_c_cable": return "电索";
                case "thunder_c_melt": return "熔滴";
                case "thunder_c_trip": return "绊足";
                case "thunder_c_lock": return "锁脉";
                case "thunder_b_serpent": return "电蛇";
                case "thunder_b_peal": return "霆啸";
                case "thunder_b_surge": return "浪涌";
                case "thunder_b_capsize": return "覆舟";
                case "thunder_b_cloud": return "云阵";
                case "thunder_b_quake": return "震地";
                case "thunder_b_gale": return "风旋";
                case "thunder_b_storm": return "磁暴";
                case "thunder_a_pinion": return "电羽";
                case "thunder_a_pulse": return "豆电";
                case "thunder_a_spring": return "泉脉";
                case "thunder_a_mist": return "岚雾";
                case "thunder_s_scale": return "龙鳞";
                case "thunder_s_seed": return "火种";
                case "thunder_s_tsunami": return "海啸";
                case "thunder_s_star": return "星瀑";
                case "thunder_s_dash": return "风驰";
                case "thunder_s_lev": return "磁悬";
                case "thunder_ss_kalpa": return "劫灰";
                case "thunder_ss_abyss": return "天渊";
                case "thunder_ss_styx": return "冥河";
                case "thunder_ss_furnace": return "天炉";
                case "thunder_ss_ash": return "余烬";
                case "thunder_sss_prim": return "先天";
                case "thunder_sss_anc": return "祖源";
                case "thunder_sss_taiji": return "太一";
                case "thunder_sss_legend": return "传说";
                case "thunder_sss_sup": return "至尊";
                case "thunder_drive": return "驭雷";
                case "fire_drive": return "驭火";
                // <<THUNDER_FIRE_CHAIN_END>>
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