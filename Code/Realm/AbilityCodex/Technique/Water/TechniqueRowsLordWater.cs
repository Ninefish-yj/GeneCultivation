namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 水主（sprite_146）·御水直控技巧组：5 条。水主总揽全水系超能的技巧之外，
    /// 另有这一组亲手驱使水的直控招式（聚水 / 驱水 / 夺水 / 水牢 / 万水听令）；
    /// 只挂 sprite_146 自身（RequireEntryId = "sprite_146"），不进任何同源组。
    /// 演出复用既有已注册特效（PxTechniqueTable 指向现役 px-tech-* 水系冷色特效，不新建特效类）；
    /// 境界门槛 9/9/10/10/11 对齐主宰封顶 11 阶；全部非 Field 形态（不属领域技）；rgb 全冷色。
    /// </summary>
    internal static class TechniqueRowsLordWater
    {
        internal static readonly TechniqueRow[] All =
        {
            // 普攻起手 · 水主·聚水：四面水汽被一指引来，在掌心聚成一颗浑圆水珠，越聚越沉，悬而不落。
            new TechniqueRow(
                "tq_shuizhu_jushui", "水主·聚水", "Water Lord: Gather Water",
                "四面水汽被一指引来，在掌心聚成一颗浑圆的水珠，越聚越沉，悬在指间迟迟不落。",
                TechniqueId.Ranged, "sprite_146", 9, 6,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterDew", "WaterNeedle", 0x7FC8F2,
                1.5f, 2.4f, 1.6f,
                "slowness", 2.5f, 5f),

            // 特征技 · 水主·驱水：掌心一送，聚来的水脱手成浪，贴地卷向敌手，浪头过处脚下尽湿。
            new TechniqueRow(
                "tq_shuizhu_qushui", "水主·驱水", "Water Lord: Drive Water",
                "掌心一送，聚来的水脱手成浪，贴地卷向敌手，浪头过处脚下尽湿，退步都踩不稳。",
                TechniqueId.Ranged, "sprite_146", 9, 6,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterTide", "WaterStream", 0x5FB4E6,
                1.7f, 3.2f, 2.0f,
                "slowness", 3.0f, 8f),

            // 控制技 · 水主·夺水：隔空一摄，把对方身边、体内之水硬抽出来，水线垂回掌心，人随水干而虚。
            new TechniqueRow(
                "tq_shuizhu_duoshui", "水主·夺水", "Water Lord: Siphon Water",
                "隔空一摄，把对方身边与体内之水硬抽出来，水线垂回掌心，人随水干，唇裂力虚。",
                TechniqueId.Hex, "sprite_146", 10, 6,
                AbilityCostKind.Soul, 0.04f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Chain,
                "WaterNeedle", "WaterRipple", 0x6FBEE8,
                1.6f, 3.0f, 2.4f,
                "weakened", 3.0f, 10f),

            // 控制技 · 水主·水牢：地面浮起一圈浑水，向中合拢围成水牢，水壁贴着四壁缓缓打转，困住的人挣不出。
            new TechniqueRow(
                "tq_shuizhu_shuilao", "水主·水牢", "Water Lord: Water Prison",
                "地面浮起一圈浑水向中合拢，围成一座四面打转的水牢，困在里面的人挣不出、喊不出。",
                TechniqueId.Hex, "sprite_146", 10, 6,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Control, AbilityFxPattern.Burst,
                "WaterTide", "WaterDeluge", 0x8FD0F0,
                1.4f, 3.6f, 3.0f,
                "ds_rooted", 2.5f, 14f),

            // 终结技 · 水主·万水听令：抬手向四方一按，江河湖海皆应此令，万道水头齐齐抬首，随声落向一处。
            new TechniqueRow(
                "tq_shuizhu_wanshui", "水主·万水听令", "Water Lord: All Waters Obey",
                "抬手向四方一按，江河湖海皆应此令，万道水头齐齐抬首，随声落向一处，落地即成汪洋。",
                TechniqueId.Summon, "sprite_146", 11, 6,
                AbilityCostKind.Soul, 0.13f,
                AbilityEffectKind.Damage, AbilityFxPattern.Summon,
                "WaterVoidsea", "WaterTide", 0xBFF4FF,
                3.0f, 6.0f, 4.0f,
                "slowness", 4.0f, 20f),
        };
    }
}