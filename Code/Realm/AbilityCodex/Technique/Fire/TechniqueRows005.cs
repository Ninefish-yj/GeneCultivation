namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 火篇 · 燎原（sprite_005）技巧行表：6 条。纯数据，不引用 Unity；事实源 verification/ability/tech_roster.json。
    /// </summary>
    internal static class TechniqueRows005
    {
        internal static readonly TechniqueRow[] All =
        {
            // 燎原：贴地火线铺开成一片燎原，火舌沿地面蔓延。
            new TechniqueRow(
                "tq_liaoyuan", "燎原", "Prairie Wildfire",
                "贴地火线铺开成一片燎原，火舌沿地面蔓延。",
                TechniqueId.Field, "sprite_005", 2, 2,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "HandRuneRing", "HandEmbersFloat", 0xFF8C42,
                0.80f, 3.50f, 4.00f,
                "burning", 2.0f, 12.0f),

            // 播火：一把火星撒出去，落地处四面同时冒火，火头各不一样高
            new TechniqueRow(
                "tq_bohuo", "播火", "Sow Fire",
                "一把火星撒出去，落地处四面同时冒火，火头各不一样高",
                TechniqueId.Ranged, "sprite_005", 3, 3,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandScorch", "AtomBeam", 0xFF8C42,
                1.00f, 2.40f, 3.00f,
                "burning", 3.0f, 8.0f),

            // 延烧：一道火线贴地往前爬，爬过的地方留下烧焦的地皮，前锋还在分叉
            new TechniqueRow(
                "tq_yanshao", "延烧", "Backburn",
                "一道火线贴地往前爬，爬过的地方留下烧焦的地皮，前锋还在分叉",
                TechniqueId.Field, "sprite_005", 3, 3,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandRuneRing", "HandEmbersFloat", 0xFF8C42,
                1.16f, 4.00f, 2.00f,
                null, 0.0f, 9.0f),

            // 烧荒：一片地皮从边缘往里被舔黑，黑过的还在冒细烟，中间的还没烧完
            new TechniqueRow(
                "tq_shaohuang", "烧荒", "Burn the Field",
                "一片地皮从边缘往里被舔黑，黑过的还在冒细烟，中间的还没烧完",
                TechniqueId.Field, "sprite_005", 4, 4,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Dot, AbilityFxPattern.Field,
                "HandRuneRing", "HandEmbersFloat", 0xFF8C42,
                0.90f, 4.20f, 3.00f,
                "burning", 3.0f, 14.0f),

            // 野火：落点地面成片暗红发亮，火从地皮缝里一簇簇冒出来又塌下去
            new TechniqueRow(
                "tq_yehuo", "野火", "Wildfire",
                "落点地面成片暗红发亮，火从地皮缝里一簇簇冒出来又塌下去",
                TechniqueId.Field, "sprite_005", 4, 4,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Dot, AbilityFxPattern.Field,
                "HandRuneRing", "HandEmbersFloat", 0xFF8C42,
                1.10f, 3.60f, 3.00f,
                "burning", 3.0f, 12.0f),

            // 原火：一圈火从脚下推成整盘，火墙沿边立起，火头一浪接一浪往外压，整片同时烧。
            new TechniqueRow(
                "tq_yuanhuo", "原火", "Prairie Fire",
                "一圈火从脚下推成整盘，火墙沿边立起，火头一浪接一浪往外压，整片同时烧。",
                TechniqueId.Field, "sprite_005", 6, 6,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "HandRuneRing", "HandEmbersFloat", 0xFF8C42,
                1.00f, 6.00f, 4.00f,
                "burning", 4.0f, 34.0f),


        };
    }
}
