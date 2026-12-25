namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 水篇 · 九律（sprite_137~145）技巧行表：9 条。纯数据，不引用 Unity；事实源 verification/ability/tech_roster.json。
    /// </summary>
    internal static class TechniqueRows018
    {
        internal static readonly TechniqueRow[] All =
        {
            // 点露：指端凝出一滴凉露，脱手成细针射向目标，落点溅开一圈浅水痕，沾上的人脚步发沉。
            new TechniqueRow(
                "tq_yinlu", "点露", "Dew Point",
                "指端凝出一滴凉露，脱手成细针射向目标，落点溅开一圈浅水痕，沾上的人脚步发沉。",
                TechniqueId.Ranged, "sprite_137", 1, 1,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterNeedle", "WaterRipple", 0x7FC8F2,
                1.00f, 1.20f, 1.00f,
                "slowness", 2.5f, 4.0f),

            // 聚流：脚下浅流先自一点汇成细渠，再顺着地皮铺开成一片，浸在流里的人被凉意拖住，行动渐缓。
            new TechniqueRow(
                "tq_huiliu", "聚流", "Gathering Stream",
                "脚下浅流先自一点汇成细渠，再顺着地皮铺开成一片，浸在流里的人被凉意拖住，行动渐缓。",
                TechniqueId.Field, "sprite_138", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Dot, AbilityFxPattern.Wave,
                "WaterStream", "WaterRipple", 0x5FB4E6,
                0.80f, 2.60f, 5.00f,
                "slowness", 4.0f, 8.0f),

            // 蚀流：一缕寒意水汽贴着地波推散，泡到的人皮肉发软，力气被潮气一点点浸松。
            new TechniqueRow(
                "tq_shenshi", "蚀流", "Corrosive Seep",
                "一缕寒意水汽贴着地波推散，泡到的人皮肉发软，力气被潮气一点点浸松。",
                TechniqueId.Hex, "sprite_139", 3, 3,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Wave,
                "WaterMist", "WaterCurrent", 0x4A96D2,
                0.70f, 2.40f, 3.50f,
                "weakened", 3.0f, 6.0f),

            // 潜针：一线极细的水刃贴着水面潜射贯入，窄而沉，穿过后留下一道未干的水线，被穿中的人动作迟滞。
            new TechniqueRow(
                "tq_qianzhen", "潜针", "Drowning Needle",
                "一线极细的水刃贴着水面潜射贯入，窄而沉，穿过后留下一道未干的水线，被穿中的人动作迟滞。",
                TechniqueId.Ranged, "sprite_140", 4, 4,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "WaterNeedle", "WaterCurrent", 0x3375BF,
                1.30f, 1.40f, 0.80f,
                "slow", 2.0f, 5.0f),

            // 漫潮：潮水一波跟着一波向外漫开，水线层层叠过地皮，漫到的人被浅水裹住，脚步拖不动。
            new TechniqueRow(
                "tq_manchao", "漫潮", "Spreading Tide",
                "潮水一波跟着一波向外漫开，水线层层叠过地皮，漫到的人被浅水裹住，脚步拖不动。",
                TechniqueId.Hex, "sprite_141", 5, 5,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Wave,
                "WaterTide", "WaterRipple", 0x2C63A8,
                0.90f, 3.60f, 4.50f,
                "slowness", 4.0f, 9.0f),

            // 沉渊：体内聚起一渊深水压在肩头，周身浮起一层暗蓝水膜护住自身，出手都带着沉坠的劲。
            new TechniqueRow(
                "tq_chenyuan", "沉渊", "Sunken Abyss",
                "体内聚起一渊深水压在肩头，周身浮起一层暗蓝水膜护住自身，出手都带着沉坠的劲。",
                TechniqueId.Boon, "sprite_142", 6, 6,
                AbilityCostKind.Lifespan, 0.02f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "WaterAbyss", "WaterRipple", 0x245596,
                0.90f, 2.00f, 8.00f,
                "shield", 8.0f, 12.0f),

            // 倾潮：头顶一片潮幕砸落下来，大水直直盖向落点，落地翻成一片碎浪，被淋到的人步履踉跄。
            new TechniqueRow(
                "tq_qingtian", "倾潮", "Skyfall Tide",
                "头顶一片潮幕砸落下来，大水直直盖向落点，落地翻成一片碎浪，被淋到的人步履踉跄。",
                TechniqueId.Ranged, "sprite_143", 7, 6,
                AbilityCostKind.Health, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterDeluge", "WaterTide", 0x1E4A88,
                1.40f, 3.20f, 2.50f,
                "slowness", 2.5f, 12.0f),

            // 回澜：退出去的浪势从身外卷回自身，一圈回卷的水弧在体表收拢成护壳，替人挡住接下来的冲击。
            new TechniqueRow(
                "tq_huilan", "回澜", "Returning Wave",
                "退出去的浪势从身外卷回自身，一圈回卷的水弧在体表收拢成护壳，替人挡住接下来的冲击。",
                TechniqueId.Boon, "sprite_144", 8, 6,
                AbilityCostKind.Soul, 0.02f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterUndertow", "WaterRipple", 0x3B7FC0,
                1.00f, 1.60f, 8.00f,
                "shield", 8.0f, 18.0f),

            // 归墟：四周水流齐齐汇向渊心，承用者在归流之中沉回完整，一身损耗随潮水一并收尽。
            new TechniqueRow(
                "tq_guiyu", "归墟", "Return to the Deep",
                "四周水流齐齐汇向渊心，承用者在归流之中沉回完整，一身损耗随潮水一并收尽。",
                TechniqueId.Boon, "sprite_145", 9, 6,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Heal, AbilityFxPattern.Burst,
                "WaterVoidsea", "WaterTide", 0x8FD0F0,
                1.20f, 3.00f, 3.00f,
                null, 0.0f, 30.0f),
        };
    }
}
