namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 火篇 · 引火（sprite_001）技巧行表：9 条。纯数据，不引用 Unity；事实源 verification/ability/tech_roster.json。
    /// </summary>
    internal static class TechniqueRows001
    {
        internal static readonly TechniqueRow[] All =
        {
            // 复燃：在已认下的目标身上烙一个会自己爆的记号。
            new TechniqueRow(
                "tq_furan", "复燃", "Rekindle",
                "在已认下的目标身上烙一个会自己爆的记号。",
                TechniqueId.Hex, "sprite_001", 1, 1,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "HandScorch", "HandRuneGlow", 0xC24A1E,
                1.10f, 1.60f, 5.00f,
                "burning", 5.0f, 8.0f),

            // 燎刃：把余温压进刃口，贴上去的一下不只是砍，还烧。
            new TechniqueRow(
                "tq_liaoren", "燎刃", "Blaze Edge",
                "把余温压进刃口，贴上去的一下不只是砍，还烧。",
                TechniqueId.Melee, "sprite_001", 1, 1,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandEmber", "HandScorch", 0xFF6A2B,
                1.00f, 1.60f, 0.60f,
                "burning", 2.5f, 3.0f),

            // 流矢：火不必等贴脸，把一点余温顺着手甩出去，就是一支箭。
            new TechniqueRow(
                "tq_liushi", "流矢", "Ember Bolt",
                "火不必等贴脸，把一点余温顺着手甩出去，就是一支箭。",
                TechniqueId.Ranged, "sprite_001", 1, 1,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandScorch", "AtomBeam", 0xFF8C42,
                1.10f, 1.20f, 0.50f,
                "burning", 3.0f, 5.0f),

            // 退火：沿已经烧过的地方后撤，落脚留一点温。
            new TechniqueRow(
                "tq_tuihuo", "退火", "Ash Retreat",
                "沿已经烧过的地方后撤，落脚留一点温。",
                TechniqueId.Mobility, "sprite_001", 1, 1,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "HandAsh", "HandEmber", 0xFF5E1A,
                0.60f, 1.80f, 0.40f,
                "slowness", 2.0f, 6.0f),

            // 引燃：一圈引线一次认下，落点一片同时被烧。
            new TechniqueRow(
                "tq_yinran", "引燃", "Kindle Field",
                "一圈引线一次认下，落点一片同时被烧。",
                TechniqueId.Field, "sprite_001", 1, 1,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandRuneRing", "HandEmbersFloat", 0xFF9A2E,
                1.00f, 2.60f, 6.00f,
                "burning", 4.0f, 10.0f),

            // 余温护体：把还没散尽的余温收回体表，短时间替你挡。
            new TechniqueRow(
                "tq_yuwen", "余温护体", "Lingering Warmth",
                "把还没散尽的余温收回体表，短时间替你挡。",
                TechniqueId.Boon, "sprite_001", 1, 1,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandEmbersFloat", 0xFFB362,
                0.80f, 1.60f, 6.00f,
                "shield", 6.0f, 14.0f),

            // 火种：一点火种离手划一道短弧落地，落地处先亮一下，再腾起一小簇火
            new TechniqueRow(
                "tq_huozhong", "火种", "Seed Spark",
                "一点火种离手划一道短弧落地，落地处先亮一下，再腾起一小簇火",
                TechniqueId.Ranged, "sprite_001", 2, 2,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandScorch", "AtomBeam", 0xFF6A2B,
                0.90f, 1.60f, 2.50f,
                "burning", 2.5f, 6.0f),

            // 温养：胸口那点余温往下走，伤口边缘被烘得收住，体表浮起一层薄薄热气
            new TechniqueRow(
                "tq_wenyang", "温养", "Warm Nurture",
                "胸口那点余温往下走，伤口边缘被烘得收住，体表浮起一层薄薄热气",
                TechniqueId.Boon, "sprite_001", 2, 2,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Heal, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandEmbersFloat", 0xFF6A2B,
                0.60f, 6.00f, 3.00f,
                "shield", 3.0f, 12.0f),

            // 留温：脚下铺开一圈焦土，边沿火舌贴地起步，环上篆字绕着盘走，那一片被人一直站在
            new TechniqueRow(
                "tq_liuwen", "留温", "Held Warmth",
                "脚下铺开一圈焦土，边沿火舌贴地起步，环上篆字绕着盘走，那一片被人一直站在火边烘着，退不出去。",
                TechniqueId.Field, "sprite_001", 6, 6,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "HandRuneRing", "HandEmbersFloat", 0xFF6A2B,
                1.00f, 5.00f, 3.50f,
                "burning", 3.5f, 30.0f),


        };
    }
}
