namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 火篇 · 熔骨（sprite_004）技巧行表：6 条。纯数据，不引用 Unity；事实源 verification/ability/tech_roster.json。
    /// </summary>
    internal static class TechniqueRows004
    {
        internal static readonly TechniqueRow[] All =
        {
            // 熔骨穿：一记穿甲直刺，端点熔蚀亮环，目标甲片软化。
            new TechniqueRow(
                "tq_ronggu", "熔骨穿", "Molten Pierce",
                "一记穿甲直刺，端点熔蚀亮环，目标甲片软化。",
                TechniqueId.Melee, "sprite_004", 1, 1,
                AbilityCostKind.Health, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "HandEmber", "HandScorch", 0xFF9500,
                1.30f, 1.40f, 0.50f,
                "weakened", 3.0f, 5.0f),

            // 淬骨：皮肤表面结起一层发亮硬壳，壳面有细密裂纹透出橙光
            new TechniqueRow(
                "tq_cuigu", "淬骨", "Quenched Bone",
                "皮肤表面结起一层发亮硬壳，壳面有细密裂纹透出橙光",
                TechniqueId.Boon, "sprite_004", 2, 2,
                AbilityCostKind.Health, 0.05f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandEmbersFloat", 0xFF9500,
                0.80f, 6.00f, 6.00f,
                "shield", 6.0f, 12.0f),

            // 熔骨横扫：熔骨之力横扫一弧，弧上敌人骨节发脆、甲片崩裂。
            new TechniqueRow(
                "tq_hengsao", "熔骨横扫", "Molten Sweep",
                "熔骨之力横扫一弧，弧上敌人骨节发脆、甲片崩裂。",
                TechniqueId.Melee, "sprite_004", 2, 2,
                AbilityCostKind.Health, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "HandEmber", "HandScorch", 0xFF9500,
                0.30f, 1.80f, 0.80f,
                "weakened", 3.0f, 4.0f),

            // 铁水：一团白热熔滴被甩出去，落地摊成一小片发亮液面，边沿慢慢变暗
            new TechniqueRow(
                "tq_tieshui", "铁水", "Molten Iron",
                "一团白热熔滴被甩出去，落地摊成一小片发亮液面，边沿慢慢变暗",
                TechniqueId.Ranged, "sprite_004", 3, 3,
                AbilityCostKind.Health, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandScorch", "AtomBeam", 0xFF9500,
                1.20f, 2.00f, 2.50f,
                "burning", 2.5f, 8.0f),

            // 销骨：接触处骨节发白发软，从骨缝里渗出熔橙的亮线，亮线慢慢往下淌
            new TechniqueRow(
                "tq_xiaogu", "销骨", "Bone Melt",
                "接触处骨节发白发软，从骨缝里渗出熔橙的亮线，亮线慢慢往下淌",
                TechniqueId.Hex, "sprite_004", 3, 3,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Dot, AbilityFxPattern.Burst,
                "HandScorch", "HandRuneGlow", 0xFF9500,
                1.00f, 1.80f, 6.00f,
                "burning", 6.0f, 9.0f),

            // 熔窟：骨白的焦土盘铺开，盘面裂隙里渗出发亮的熔线，站在上面血像被一点点熔走。
            new TechniqueRow(
                "tq_rongku", "熔窟", "Molten Hollow",
                "骨白的焦土盘铺开，盘面裂隙里渗出发亮的熔线，站在上面血像被一点点熔走。",
                TechniqueId.Field, "sprite_004", 6, 6,
                AbilityCostKind.Health, 0.10f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "HandRuneRing", "HandEmbersFloat", 0xFF9500,
                1.00f, 4.80f, 3.50f,
                "burning", 3.5f, 30.0f),


        };
    }
}
