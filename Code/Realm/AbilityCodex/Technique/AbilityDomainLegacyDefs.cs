using System.Collections.Generic;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 17 条旧名册真域技行（tq_*）迁移快照：领域技彻底统一为注册表合成 dm_sprite_XXX 后，
    /// 这 17 条的名称 / 描述 / 代价 / 效果 / 图元 / 色 / 数值 / 状态 / 冷却 / 门槛原样搬进合成 def 管线，
    /// 保证技巧库面板显示的字号、数值、说明与迁移前一致（画面演出仍由已验收的 PxTech&lt;术&gt; 领域场承担，逐像素不变）。
    /// 键 = 超能条目 id（sprite_XXX）；值 = 旧 TechniqueRow 快照字段。
    /// </summary>
    internal static class AbilityDomainLegacyDefs
    {
        /// <summary>一条旧名册域技行的纯数据快照（字段口径与 <see cref="TechniqueRow"/> 一致）。</summary>
        internal readonly struct Snapshot
        {
            public readonly string NameZh;
            public readonly string NameEn;
            public readonly string DescZh;
            public readonly int RequireRealmTier;
            public readonly int Tier;
            public readonly AbilityCostKind CostKind;
            public readonly float CostValue;
            public readonly float RageCost;
            public readonly AbilityEffectKind EffectKind;
            public readonly AbilityFxPattern Pattern;
            public readonly string Art;
            public readonly string SecondaryArt;
            public readonly uint Rgb;
            public readonly float Power;
            public readonly float Radius;
            public readonly float Duration;
            public readonly string StatusId;
            public readonly float StatusDuration;
            public readonly float Cooldown;

            public Snapshot(
                string pNameZh, string pNameEn, string pDescZh,
                int pRequireRealmTier, int pTier,
                AbilityCostKind pCostKind, float pCostValue, float pRageCost,
                AbilityEffectKind pEffectKind, AbilityFxPattern pPattern,
                string pArt, string pSecondaryArt, uint pRgb,
                float pPower, float pRadius, float pDuration,
                string pStatusId, float pStatusDuration, float pCooldown)
            {
                NameZh = pNameZh; NameEn = pNameEn; DescZh = pDescZh;
                RequireRealmTier = pRequireRealmTier; Tier = pTier;
                CostKind = pCostKind; CostValue = pCostValue; RageCost = pRageCost;
                EffectKind = pEffectKind; Pattern = pPattern;
                Art = pArt; SecondaryArt = pSecondaryArt; Rgb = pRgb;
                Power = pPower; Radius = pRadius; Duration = pDuration;
                StatusId = pStatusId; StatusDuration = pStatusDuration; Cooldown = pCooldown;
            }
        }

        private static readonly Dictionary<string, Snapshot> ByEntry = Build();

        private static Dictionary<string, Snapshot> Build()
        {
            var map = new Dictionary<string, Snapshot>(17, System.StringComparer.Ordinal)
            {
                // sprite_001 · 留温（旧 tq_liuwen）
                { "sprite_001", new Snapshot(
                    "留温", "Held Warmth",
                    "脚下铺开一圈焦土，边沿火舌贴地起步，环上符文绕着盘走，那一片被人一直站在火边烘着，退不出去。",
                    6, 6, AbilityCostKind.None, 0.00f, 0f,
                    AbilityEffectKind.Damage, AbilityFxPattern.Field,
                    "HandRuneRing", "HandEmbersFloat", 0xFF6A2B,
                    1.00f, 5.00f, 3.50f, "burning", 3.5f, 30.0f) },
                // sprite_002 · 续薪（旧 tq_xuxin）
                { "sprite_002", new Snapshot(
                    "续薪", "Feed the Fire",
                    "脚下焦土盘铺开，盘面火苗一簇簇往上抬，外圈火被往里续，站在里面的火势越来越旺。",
                    6, 6, AbilityCostKind.None, 0.00f, 0f,
                    AbilityEffectKind.Damage, AbilityFxPattern.Field,
                    "HandRuneRing", "HandEmbersFloat", 0xFF7A18,
                    1.00f, 5.20f, 4.00f, "burning", 3.0f, 32.0f) },
                // sprite_003 · 焦风（旧 tq_jiaofeng）
                { "sprite_003", new Snapshot(
                    "焦风", "Searing Wind",
                    "一片地皮被抽干压实，火贴地矮伏全被吹向一侧，尘与烬屑横着抽走，进去的人脚下发涩。",
                    6, 6, AbilityCostKind.None, 0.00f, 0f,
                    AbilityEffectKind.Damage, AbilityFxPattern.Field,
                    "HandRuneRing", "HandEmbersFloat", 0xFF5E1A,
                    1.00f, 5.60f, 3.50f, "slowness", 3.0f, 30.0f) },
                // sprite_004 · 熔窟（旧 tq_rongku）
                { "sprite_004", new Snapshot(
                    "熔窟", "Molten Hollow",
                    "骨白的焦土盘铺开，盘面裂隙里渗出发亮的熔线，站在上面血像被一点点熔走。",
                    6, 6, AbilityCostKind.Health, 0.10f, 0f,
                    AbilityEffectKind.Damage, AbilityFxPattern.Field,
                    "HandRuneRing", "HandEmbersFloat", 0xFF9500,
                    1.00f, 4.80f, 3.50f, "burning", 3.5f, 30.0f) },
                // sprite_005 · 原火（旧 tq_yuanhuo）
                { "sprite_005", new Snapshot(
                    "原火", "Prairie Fire",
                    "一圈火从脚下推成整盘，火墙沿边立起，火头一浪接一浪往外压，整片同时烧。",
                    6, 6, AbilityCostKind.None, 0.00f, 0f,
                    AbilityEffectKind.Damage, AbilityFxPattern.Field,
                    "HandRuneRing", "HandEmbersFloat", 0xFF8C42,
                    1.00f, 6.00f, 4.00f, "burning", 4.0f, 34.0f) },
                // sprite_006 · 心炉（旧 tq_xinlu）
                { "sprite_006", new Snapshot(
                    "心炉", "Heart Furnace",
                    "深红的火收在盘心，一胀一缩像在跳，火簇都往中间聚，中间那团最亮，边上只剩零星。",
                    6, 6, AbilityCostKind.Health, 0.12f, 0f,
                    AbilityEffectKind.Damage, AbilityFxPattern.Field,
                    "HandRuneRing", "HandEmbersFloat", 0xFF2E2E,
                    1.00f, 4.60f, 4.00f, "burning", 3.5f, 30.0f) },
                // sprite_008 · 不熄（旧 tq_buxi）
                { "sprite_008", new Snapshot(
                    "不熄", "Unending Ember",
                    "盘面灰冷，一簇一簇地熄下去又从灰里冒回来，看着像灭了，其实一直在烧。",
                    6, 6, AbilityCostKind.None, 0.00f, 0f,
                    AbilityEffectKind.Damage, AbilityFxPattern.Field,
                    "HandRuneRing", "HandEmbersFloat", 0xFFB05A,
                    1.00f, 5.00f, 4.00f, "burning", 4.0f, 28.0f) },
                // sprite_009 · 归位（旧 tq_guiwei）
                { "sprite_009", new Snapshot(
                    "归位", "Return to Place",
                    "一圈金白的火从脚下摊开成盘，盘面亮而不烫，立于其中的人被一层薄壳护住。",
                    6, 6, AbilityCostKind.Health, 0.15f, 0f,
                    AbilityEffectKind.Heal, AbilityFxPattern.Field,
                    "HandRuneRing", "HandEmbersFloat", 0xFFD27A,
                    0.90f, 4.40f, 3.00f, "shield", 3.0f, 36.0f) },
                // sprite_036 · 轮焰·环内转（旧 tq_lunyan_huanneizhuan）
                { "sprite_036", new Snapshot(
                    "轮焰·环内转", "Turning Blaze: Inner Orbit",
                    "轮在圈里转，圈跟着轮收，轨道上的火一层层压向同一个方向。",
                    6, 6, AbilityCostKind.Lifespan, 0.04f, 0f,
                    AbilityEffectKind.Damage, AbilityFxPattern.Field,
                    "DetailedFireVortex", "HandDivineCircle", 0xFF5C08,
                    1.4f, 5.3f, 3.8f, "burning", 3f, 11f) },
                // sprite_045 · 天炉降世·扣界（旧 tq_tianlujiangshi_koujie）
                { "sprite_045", new Snapshot(
                    "天炉降世·扣界", "Descent of the Sky Furnace: Bound Dome",
                    "一座无形天炉自天上扣下，炉身即为边界，炉内自成火界。",
                    8, 6, AbilityCostKind.Soul, 0.08f, 0f,
                    AbilityEffectKind.Damage, AbilityFxPattern.Field,
                    "HandDivineCircle", "DetailedFireVortex", 0xFF4400,
                    2.12f, 6.9f, 4f, "burning", 3.5f, 11f) },
                // sprite_123 · 劫灰·叠场（旧 tq_jiehui_diechang）
                { "sprite_123", new Snapshot(
                    "劫灰·叠场", "Kalpa Ash: Layered Field",
                    "热意摊成三层叠场，灰薄一层压一层，地上的人像过了许多年，旧皮旧甲一同崩离。",
                    6, 6, AbilityCostKind.Lifespan, 0.05f, 0f,
                    AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                    "HandAsh", "DetailedFireVortex", 0xC08A6A,
                    1.44f, 4.9f, 4f, "burning", 3.5f, 10f) },
                // sprite_124 · 劫焰·环火（旧 tq_jieyan_huohuo）
                { "sprite_124", new Snapshot(
                    "劫焰·环火", "Kalpa Flame: Ring Blaze",
                    "劫焰摊成外环火舌，不分昼夜地烧着，焰里的人和物都在褪色，火不见旺，柴却在尽。",
                    7, 6, AbilityCostKind.Soul, 0.06f, 0f,
                    AbilityEffectKind.Damage, AbilityFxPattern.Field,
                    "DetailedFireVortex", "HandDivineCircle", 0xE06A2A,
                    1.68f, 5.7f, 3.5f, "burning", 3.5f, 10f) },
                // sprite_125 · 劫炎临世·三环（旧 tq_jieyanlinshi_sanhuan）
                { "sprite_125", new Snapshot(
                    "劫炎临世·三环", "Kalpa Descends: Triple Ring",
                    "一整个纪元浓缩成三重赤红环场，环环相压，光里万物都被推着往终局那边走。",
                    8, 6, AbilityCostKind.Soul, 0.07f, 0f,
                    AbilityEffectKind.Damage, AbilityFxPattern.Field,
                    "HandDivineCircle", "DetailedFireVortex", 0xFF3E00,
                    2f, 6.7f, 3.5f, "burning", 3.5f, 10f) },
                // sprite_131 · 焚界·火界（旧 tq_fenjie_huojie）
                { "sprite_131", new Snapshot(
                    "焚界·火界", "Realm Burn: Fire Realm",
                    "火意铺开成一片火界，目光所及皆在燃烧之内，地界一层层烘烫，远山轮廓都在火里轻晃。",
                    6, 6, AbilityCostKind.Lifespan, 0.05f, 0f,
                    AbilityEffectKind.Damage, AbilityFxPattern.Field,
                    "HandDivineCircle", "DetailedFireVortex", 0xFF7E2E,
                    1.84f, 5.8f, 4.5f, "burning", 3.5f, 10f) },
                // sprite_132 · 炎皇·万火俯首（旧 tq_yanhuang_wanfu）
                { "sprite_132", new Snapshot(
                    "炎皇·万火俯首", "Sovereign Flame: Submission",
                    "皇气铺开成一片御火之场，万火俯首，自身火气一时臻于极盛，场中再无火焰敢与之争高。",
                    7, 6, AbilityCostKind.Soul, 0.08f, 0f,
                    AbilityEffectKind.Buff, AbilityFxPattern.Field,
                    "HandDivineCircle", "HandRuneGlow", 0xFFF6D8,
                    2.71f, 6.2f, 4.5f, "rage", 4f, 20f) },
                // sprite_134 · 终炎·尽路（旧 tq_zhongyan_jinlu）
                { "sprite_134", new Snapshot(
                    "终炎·尽路", "Last Flame: End Road",
                    "余白铺成一片尽路之场，三重环光一层层压过，场中可烧之物皆已烧到尽头。",
                    9, 6, AbilityCostKind.Soul, 0.09f, 0f,
                    AbilityEffectKind.Damage, AbilityFxPattern.Field,
                    "HandDivineCircle", "HandRuneGlow", 0xFFF8E8,
                    2.54f, 6.6f, 4.5f, "burning", 3.5f, 10f) },
                // sprite_135 · 焚世·劫余焦土（旧 tq_fenshi_jiaotu）
                { "sprite_135", new Snapshot(
                    "焚世·劫余焦土", "World-Burning: Scorched Remnant",
                    "把余温按进地面，焦土裂开一圈火口，踩上去的都要替这轮火世再烧一遍。",
                    9, 6, AbilityCostKind.Lifespan, 0.07f, 0f,
                    AbilityEffectKind.Dot, AbilityFxPattern.Field,
                    "HandDivineCircle", "DetailedFireVortex", 0xFFB868,
                    2.1f, 5.8f, 4f, "burning", 3f, 10f) },
            };
            return map;
        }

        /// <summary>按超能条目 id 取旧名册域技行快照；无快照返回 false。</summary>
        public static bool TryGet(string pEntryId, out Snapshot pSnapshot)
        {
            if (string.IsNullOrEmpty(pEntryId)) { pSnapshot = default(Snapshot); return false; }
            return ByEntry.TryGetValue(pEntryId, out pSnapshot);
        }

        /// <summary>迁移快照条数（恒为 17）。</summary>
        public static int Count { get { return ByEntry.Count; } }
    }
}
