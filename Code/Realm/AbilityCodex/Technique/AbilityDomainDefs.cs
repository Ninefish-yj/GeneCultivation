using System.Collections.Generic;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 全 290 超能领域 · 合成领域招式定义（运行时侧，依赖 TechniqueDef；测试工程不链接本文件）。
    /// 435 条领域技法 dm_sprite_XXX 全部由本管线合成：
    ///   · 17 条旧名册真域技行（见 <see cref="AbilityDomainLegacyDefs"/>）按迁移快照原样出 def，名称/描述/代价/数值/状态/门槛不变；
    ///   · 其余 273 个条目按注册表规格合成（Kind=Field / Pattern=Field / 门槛 6 / Duration&gt;0）。
    /// 合成 def 由 <see cref="TechniqueDb"/> 收进 Get 索引，供玩家技巧栏/技巧库与 AI 战斗释放走 TechniqueCaster.Cast。
    /// </summary>
    internal static class AbilityDomainDefs
    {
        /// <summary>为全 435 条注册表规格合成领域 TechniqueDef（id=dm_sprite_XXX；不进名册 All，供战斗释放、留场结算/常驻层取 fx）。</summary>
        public static TechniqueDef[] BuildSyntheticDefs()
        {
            var list = new List<TechniqueDef>(AbilityDomainRegistry.All.Length);
            for (int i = 0; i < AbilityDomainRegistry.All.Length; i++)
            {
                AbilityDomainSpec s = AbilityDomainRegistry.All[i];
                if (AbilityDomainLegacyDefs.TryGet(s.EntryId, out AbilityDomainLegacyDefs.Snapshot legacy))
                {
                    list.Add(new TechniqueDef(
                        s.TechniqueId, legacy.NameZh, legacy.NameEn, legacy.DescZh,
                        TechniqueId.Field, s.EntryId, legacy.RequireRealmTier,
                        legacy.CostKind, legacy.CostValue,
                        legacy.EffectKind, legacy.Pattern,
                        legacy.Art, legacy.SecondaryArt, legacy.Rgb,
                        legacy.Power, legacy.Radius, legacy.Duration,
                        legacy.StatusId, legacy.StatusDuration, legacy.Cooldown, legacy.Tier, legacy.RageCost));
                }
                else
                {
                    uint rgb = MidRgb(s.PaletteKey);
                    string branch = AbilityCodexBranches.BranchIdOf(AbilityCodexDb.Get(s.EntryId));
                    bool water = branch == "water";
                    bool thunder = branch == "thunder";
                    list.Add(new TechniqueDef(
                        s.TechniqueId, s.DomainNameZh, s.DomainNameEn,
                        "六阶领域·" + s.EntryNameZh + "：" + s.ThemeNote,
                        TechniqueId.Field, s.EntryId, s.Gate,
                        AbilityCostKind.None, 0f,
                        AbilityEffectKind.Damage, AbilityFxPattern.Field,
                        "HandRuneRing", water || thunder ? "HandRuneGlow" : "HandEmbersFloat", rgb,
                        1.00f, s.RadiusTiles, 3.50f,
                        water ? "slowness" : thunder ? "stunned" : "burning", 3.5f, 30.0f, s.Gate));
                }
            }
            return list.ToArray();
        }

        /// <summary>色族主亮色（合成领域 TechniqueDef.Rgb，供 UI/日志着色；与领域场 Pal14 同族）。</summary>
        public static uint MidRgb(string pPaletteKey)
        {
            if (pPaletteKey == "A") return 0xFF8A20u;
            if (pPaletteKey == "B") return 0xFF5A28u;
            if (pPaletteKey == "C") return 0xFFD44Au;
            if (pPaletteKey == "D") return 0xEF9250u;
            if (pPaletteKey == "E") return 0xF26A24u;
            if (pPaletteKey == "F") return 0xE08A44u;
            if (pPaletteKey == "G") return 0xFFCC44u;
            if (pPaletteKey == "H") return 0xF5D8ACu;
            if (pPaletteKey == "I") return 0xFF6078u;
            if (pPaletteKey == "J") return 0xFF9C80u;
            if (pPaletteKey == "K") return 0xF0B262u;
            if (pPaletteKey == "L") return 0xFF6040u;
            if (pPaletteKey == "M") return 0xFFD494u;
            if (pPaletteKey == "N") return 0xE4766Au;
            // 水系冷色族 O~W
            if (pPaletteKey == "O") return 0x6FB7E8u;
            if (pPaletteKey == "P") return 0x5FB4E6u;
            if (pPaletteKey == "Q") return 0x4A96D2u;
            if (pPaletteKey == "R") return 0x3375BFu;
            if (pPaletteKey == "S") return 0x2C63A8u;
            if (pPaletteKey == "T") return 0x245596u;
            if (pPaletteKey == "U") return 0x1E4A88u;
            if (pPaletteKey == "V") return 0x3B7FC0u;
            if (pPaletteKey == "W") return 0x8FD0F0u;
            // 雷系冷紫族 X
            if (pPaletteKey == "X") return 0x9F8FE8u;
            return 0xFF8A20u;
        }
    }
}
