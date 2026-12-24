using System;
using System.Collections.Generic;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 六阶「域技」严格认定（2026-12-24 用户口径纠正：大范围 AoE / 控制阵不是领域技）。
    ///
    /// 硬条件（四条全过才算候选）：
    ///   ① <see cref="TechniqueId.Field"/>：Kind 必须是 Field —— 与 <c>TechniqueCaster.isField</c> 同口径，
    ///      Hex（控制阵 / 困阵：断力、封路、封柱、热涡、封锋、锁穹、封界）、Self、Ranged 等一律不算；
    ///   ② <see cref="AbilityFxPattern.Field"/>：演出形态是场域；
    ///   ③ RequireRealmTier ≥ <see cref="RealmGate"/>（6 = A 级/灵域境，与 <c>TechniqueCaster.FieldRealmGate</c> 同值）；
    ///   ④ Duration &gt; 0：要持续留场，不是瞬发。
    ///
    /// 语义复核：硬条件筛不掉「Kind 写成 Field、也带留场 Duration，但描述是一次性天降打击 / 爆发」的行
    /// （例如天光压顶一坠、火柱冲天、天柱压下、天炉巨柱压落、倾泻、无声光雨、飘灰落下、一刹白闪…）。
    /// 故另设集中剔除表 <see cref="NonFieldSemanticIds"/>，逐条按名册描述原文 + 数值（Power / Cooldown / 是否写成「铺开/盘/场/界/一直在烧」）裁定。
    /// 命中剔除表者仍是普通技巧：走各自旧的一次性 px-tech-* 特效，不进常驻纯领域场、不进 <see cref="TechniqueDomainRule"/> 自动开域。
    /// 名册 34 条「六阶 Pattern=Field」行逐条裁定结果：真领域 17 条（17 个超能）/ 控制阵 7 条 / 大范围 AoE 10 条，
    /// 明细表见 verification/domain_field/全超能领域场设计.md §1。
    /// </summary>
    public static class TechniqueDomainScope
    {
        /// <summary>开域境界门槛（六阶 = A 级/灵域境）；与 TechniqueCaster.FieldRealmGate / TechniqueDomainRule.RealmGate 同值。</summary>
        public const int RealmGate = 6;

        /// <summary>
        /// 硬条件（Kind=Field / Pattern=Field / RequireRealmTier≥6 / Duration&gt;0）过了，但语义不是「展开并持续留场的一片领域」的行。
        /// 每条的裁定依据（名册描述原文节选 + 数值档位）见行尾注释；顺序与名册一致。
        /// </summary>
        public static readonly string[] NonFieldSemanticIds =
        {
            // —— 天降打击 / 一次性爆发：描述是「垂落 / 压下 / 压下巨柱 / 压顶一坠 / 倾泻 / 光雨 / 飘灰 / 白闪」，不是铺开的场地 ——
            "tq_tianfen",                // 天焚（sprite_007）： 「火从裂缝里垂落成几道火雨，落地炸开成小片火面」—— 天降火雨打击；Power 1.52 / Dur 2.5s 为九律里最爆发的短促档
            "tq_jinran_ranshenhuozhu",   // 燃身火柱（sprite_037）：「火柱冲天而起」—— 自身爆发火柱，不是展开的场
            "tq_jinran_yunuchenghui",    // 一怒成灰（sprite_037）：「白亮天光压顶一坠…余波落处」—— 天光坠落一击（Power 2.3 / CD 23）
            "tq_luqing_xiefu",           // 炉倾·泻釜（sprite_044）：「整座天炉往侧里一倾…一齐泻下」—— 倾泻一击（Power 1.78）
            "tq_yanlongjiang_tianzhu",   // 炎龙降·天柱（sprite_122）：「炎龙化作一根赤红天柱压下」—— 天柱压下（Power 1.84）
            "tq_jiehui_piaohui",         // 劫灰·飘灰（sprite_123）：「灰白劫灰簌簌自天飘落」—— 天降飘灰（Dur 1.8s / CD 4 短促）
            "tq_jiehui_liewang",         // 劫灰·裂网（sprite_123）：「一场终局模样铺展开来，灰散之后只余残土」—— 一次性爆发（Power 1.98 / CD 20）
            "tq_jieyanlinshi_tianlu",    // 劫炎临世·天炉（sprite_125）：「天炉巨柱轰然压落」—— 天降巨柱一击（Power 2.75 / CD 22）
            "tq_wanyan_guiyu",           // 万炎·归雨（sprite_133）：「落成一场无声光雨」—— 光雨一击（Power 2.29）
            "tq_zhongyan_huojin",        // 终炎·火尽（sprite_134）：「余白在天顶凝成一刹白闪」—— 一刹白闪（Power 3.45 / CD 22）
        };

        private static readonly HashSet<string> NonFieldSemantic = new HashSet<string>(NonFieldSemanticIds, StringComparer.Ordinal);

        /// <summary>
        /// 域技唯一判定入口：字段全部来自名册行（RequireRealmTier / Kind / Pattern / Duration / Id）；<see cref="TechniqueRow.IsDomain"/> 与 <c>TechniqueDb.IsDomain</c> 共用。
        /// </summary>
        public static bool IsDomain(string pId, TechniqueId pKind, AbilityFxPattern pPattern, int pRequireRealmTier, float pDuration)
        {
            if (string.IsNullOrEmpty(pId)) return false;
            if (pKind != TechniqueId.Field) return false;
            if (pPattern != AbilityFxPattern.Field) return false;
            if (pRequireRealmTier < RealmGate) return false;
            if (!(pDuration > 0f)) return false;
            return !NonFieldSemantic.Contains(pId);
        }
    }
}