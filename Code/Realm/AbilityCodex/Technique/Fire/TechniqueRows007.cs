namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 火篇 · 焚天（sprite_007）技巧行表：5 条。纯数据，不引用 Unity；事实源 verification/ability/tech_roster.json。
    /// </summary>
    internal static class TechniqueRows007
    {
        internal static readonly TechniqueRow[] All =
        {
            // 焚天落：天幕裂开一线，一团灼火从天幕砸落，落点冲击环推开。
            new TechniqueRow(
                "tq_fentian", "焚天落", "Skyburn Fall",
                "天幕裂开一线，一团灼火从天幕砸落，落点冲击环推开。",
                TechniqueId.Ranged, "sprite_007", 2, 2,
                AbilityCostKind.Health, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandScorch", "AtomBeam", 0xFF3D00,
                1.30f, 2.50f, 1.00f,
                "burning", 2.5f, 12.0f),

            // 焚天火沼：落点地面灼裂，一道贴地火沼翻卷，踩入者持续灼烫。
            new TechniqueRow(
                "tq_huozhao", "焚天火沼", "Ember Mire",
                "落点地面灼裂，一道贴地火沼翻卷，踩入者持续灼烫。",
                TechniqueId.Field, "sprite_007", 3, 3,
                AbilityCostKind.Health, 0.02f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandRuneRing", "HandEmbersFloat", 0xFF3D00,
                0.40f, 2.50f, 4.00f,
                "burning", 2.5f, 8.0f),

            // 日灼：空中聚起一个白亮点，一线光直直压下来，落点瞬间发白冒烟
            new TechniqueRow(
                "tq_rizhuo", "日灼", "Sunscorch",
                "空中聚起一个白亮点，一线光直直压下来，落点瞬间发白冒烟",
                TechniqueId.Ranged, "sprite_007", 5, 5,
                AbilityCostKind.Health, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandScorch", "AtomBeam", 0xFF3D00,
                1.50f, 1.60f, 3.00f,
                "burning", 3.0f, 14.0f),

            // 云焚：头顶那片天被烧出一块发暗焦色，火点隔一会儿落一颗，落地塌成小片火面
            new TechniqueRow(
                "tq_yunfen", "云焚", "Cloudburn",
                "头顶那片天被烧出一块发暗焦色，火点隔一会儿落一颗，落地塌成小片火面",
                TechniqueId.Field, "sprite_007", 5, 5,
                AbilityCostKind.Health, 0.06f,
                AbilityEffectKind.Dot, AbilityFxPattern.Field,
                "HandRuneRing", "HandEmbersFloat", 0xFF3D00,
                1.00f, 4.40f, 3.00f,
                "burning", 3.0f, 16.0f),

            // 天焚：天幕撕开一线，火从裂缝里垂落成几道火雨，落地炸开成小片火面
            new TechniqueRow(
                "tq_tianfen", "天焚", "Skyburn",
                "天幕撕开一线，火从裂缝里垂落成几道火雨，落地炸开成小片火面",
                TechniqueId.Field, "sprite_007", 6, 6,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "HandRuneRing", "HandEmbersFloat", 0xFF3D00,
                1.52f, 5.50f, 2.50f,
                null, 0.0f, 24.0f),


        };
    }
}
