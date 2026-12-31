namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 雷系全篇同源（291..417）/ 驭雷链（418..426）/ 驭火链（427..435）技巧行（第 4 批）：纯数据，由 tools/gen_thunder_fire_145.py 生成。
    /// </summary>
    internal static class TechniqueRowsTF004
    {
        internal static readonly TechniqueRow[] All =
        {
            // ==================== 麻筋（Tendon Tingle · sprite_361）====================
            // 麻筋 · 麻筋·起手：麻筋之势化入起手，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_361_1", "麻筋·起手", "Tendon Tingle: Start",
                "麻筋之势化入起手，先困其形再收其力；收势时余波不散。",
                TechniqueId.Ranged, "sprite_361", 4, 4,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandArc", "HandCage", 0x9F8FE8,
                1.60f, 2.64f, 2.9f,
                "stunned", 2.3f, 3.4f),

            // 麻筋 · 麻筋·变招：麻筋之势化入变招，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_361_2", "麻筋·变招", "Tendon Tingle: Variation",
                "麻筋之势化入变招，先困其形再收其力；收势时余波不散。",
                TechniqueId.Melee, "sprite_361", 5, 4,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandArc", "HandCage", 0x9F8FE8,
                1.66f, 2.64f, 3.0f,
                "stunned", 2.4f, 5.0f),

            // 麻筋 · 麻筋·接应：麻筋之势化入接应，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_361_3", "麻筋·接应", "Tendon Tingle: Answer",
                "麻筋之势化入接应，先困其形再收其力；收势时余波不散。",
                TechniqueId.Hex, "sprite_361", 5, 4,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandArc", "HandCage", 0x9F8FE8,
                1.72f, 2.64f, 3.2f,
                "stunned", 2.6f, 6.6f),

            // ==================== 小电蛇（Lesser Volt Serpent · sprite_362）====================
            // 小电蛇 · 小电蛇·起手：小电蛇之势化入起手，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_362_1", "小电蛇·起手", "Lesser Volt Serpent: Start",
                "小电蛇之势化入起手，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Ranged, "sprite_362", 5, 5,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandSpark", "HandCloud", 0x9F8FE8,
                1.82f, 3.00f, 3.3f,
                "slowness", 1.4f, 8.0f),

            // 小电蛇 · 小电蛇·变招：小电蛇之势化入变招，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_362_2", "小电蛇·变招", "Lesser Volt Serpent: Variation",
                "小电蛇之势化入变招，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Melee, "sprite_362", 6, 5,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandSpark", "HandCloud", 0x9F8FE8,
                1.88f, 3.00f, 3.4f,
                "slowness", 1.8f, 8.0f),

            // 小电蛇 · 小电蛇·接应：小电蛇之势化入接应，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_362_3", "小电蛇·接应", "Lesser Volt Serpent: Answer",
                "小电蛇之势化入接应，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Hex, "sprite_362", 6, 5,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandSpark", "HandCloud", 0x9F8FE8,
                1.94f, 3.00f, 3.6f,
                "slowness", 2.2f, 8.0f),

            // ==================== 赤练电（Red Coil · sprite_363）====================
            // 赤练电 · 赤练电·起手：赤练电之势化入起手，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_363_1", "赤练电·起手", "Red Coil: Start",
                "赤练电之势化入起手，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Ranged, "sprite_363", 5, 5,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandCage", "HandPillar", 0x9F8FE8,
                1.82f, 3.10f, 3.3f,
                "slowness", 1.4f, 8.0f),

            // 赤练电 · 赤练电·变招：赤练电之势化入变招，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_363_2", "赤练电·变招", "Red Coil: Variation",
                "赤练电之势化入变招，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Melee, "sprite_363", 6, 5,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandCage", "HandPillar", 0x9F8FE8,
                1.88f, 3.10f, 3.4f,
                "slowness", 1.8f, 8.0f),

            // 赤练电 · 赤练电·接应：赤练电之势化入接应，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_363_3", "赤练电·接应", "Red Coil: Answer",
                "赤练电之势化入接应，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Hex, "sprite_363", 6, 5,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandCage", "HandPillar", 0x9F8FE8,
                1.94f, 3.10f, 3.6f,
                "slowness", 2.2f, 8.0f),

            // ==================== 霆啸（Thunder Roar · sprite_364）====================
            // 霆啸 · 霆啸·起手：霆啸之势化入起手，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_364_1", "霆啸·起手", "Thunder Roar: Start",
                "霆啸之势化入起手，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Ranged, "sprite_364", 5, 5,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandCloud", "HandThunder", 0x9F8FE8,
                1.82f, 3.20f, 3.3f,
                "slowness", 1.4f, 8.0f),

            // 霆啸 · 霆啸·变招：霆啸之势化入变招，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_364_2", "霆啸·变招", "Thunder Roar: Variation",
                "霆啸之势化入变招，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Melee, "sprite_364", 6, 5,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandCloud", "HandThunder", 0x9F8FE8,
                1.88f, 3.20f, 3.4f,
                "slowness", 1.8f, 8.0f),

            // 霆啸 · 霆啸·接应：霆啸之势化入接应，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_364_3", "霆啸·接应", "Thunder Roar: Answer",
                "霆啸之势化入接应，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Hex, "sprite_364", 6, 5,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandCloud", "HandThunder", 0x9F8FE8,
                1.94f, 3.20f, 3.6f,
                "slowness", 2.2f, 8.0f),

            // ==================== 雷吼（Loud Peal · sprite_365）====================
            // 雷吼 · 雷吼·起手：雷吼之势化入起手，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_365_1", "雷吼·起手", "Loud Peal: Start",
                "雷吼之势化入起手，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Ranged, "sprite_365", 5, 5,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandPillar", "HandArc", 0x9F8FE8,
                1.82f, 2.80f, 3.3f,
                "slowness", 1.4f, 8.0f),

            // 雷吼 · 雷吼·变招：雷吼之势化入变招，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_365_2", "雷吼·变招", "Loud Peal: Variation",
                "雷吼之势化入变招，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Melee, "sprite_365", 6, 5,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandPillar", "HandArc", 0x9F8FE8,
                1.88f, 2.80f, 3.4f,
                "slowness", 1.8f, 8.0f),

            // 雷吼 · 雷吼·接应：雷吼之势化入接应，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_365_3", "雷吼·接应", "Loud Peal: Answer",
                "雷吼之势化入接应，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Hex, "sprite_365", 6, 5,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandPillar", "HandArc", 0x9F8FE8,
                1.94f, 2.80f, 3.6f,
                "slowness", 2.2f, 8.0f),

            // ==================== 电浪（Surge Wave · sprite_366）====================
            // 电浪 · 电浪·起手：电浪之势化入起手，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_366_1", "电浪·起手", "Surge Wave: Start",
                "电浪之势化入起手，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Ranged, "sprite_366", 5, 5,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandThunder", "HandSpark", 0x9F8FE8,
                1.82f, 2.90f, 3.3f,
                "slowness", 1.4f, 8.0f),

            // 电浪 · 电浪·变招：电浪之势化入变招，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_366_2", "电浪·变招", "Surge Wave: Variation",
                "电浪之势化入变招，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Melee, "sprite_366", 6, 5,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandThunder", "HandSpark", 0x9F8FE8,
                1.88f, 2.90f, 3.4f,
                "slowness", 1.8f, 8.0f),

            // 电浪 · 电浪·接应：电浪之势化入接应，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_366_3", "电浪·接应", "Surge Wave: Answer",
                "电浪之势化入接应，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Hex, "sprite_366", 6, 5,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandThunder", "HandSpark", 0x9F8FE8,
                1.94f, 2.90f, 3.6f,
                "slowness", 2.2f, 8.0f),

            // ==================== 拍岸电（Shore Zap · sprite_367）====================
            // 拍岸电 · 拍岸电·起手：拍岸电之势化入起手，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_367_1", "拍岸电·起手", "Shore Zap: Start",
                "拍岸电之势化入起手，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Ranged, "sprite_367", 5, 5,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandArc", "HandCage", 0x9F8FE8,
                1.82f, 3.00f, 3.3f,
                "slowness", 1.4f, 8.0f),

            // 拍岸电 · 拍岸电·变招：拍岸电之势化入变招，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_367_2", "拍岸电·变招", "Shore Zap: Variation",
                "拍岸电之势化入变招，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Melee, "sprite_367", 6, 5,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandArc", "HandCage", 0x9F8FE8,
                1.88f, 3.00f, 3.4f,
                "slowness", 1.8f, 8.0f),

            // 拍岸电 · 拍岸电·接应：拍岸电之势化入接应，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_367_3", "拍岸电·接应", "Shore Zap: Answer",
                "拍岸电之势化入接应，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Hex, "sprite_367", 6, 5,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandArc", "HandCage", 0x9F8FE8,
                1.94f, 3.00f, 3.6f,
                "slowness", 2.2f, 8.0f),

            // ==================== 翻浪电（Overturning Current · sprite_368）====================
            // 翻浪电 · 翻浪电·起手：翻浪电之势化入起手，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_368_1", "翻浪电·起手", "Overturning Current: Start",
                "翻浪电之势化入起手，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Ranged, "sprite_368", 5, 5,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandSpark", "HandCloud", 0x9F8FE8,
                1.82f, 3.10f, 3.3f,
                "slowness", 1.4f, 8.0f),

            // 翻浪电 · 翻浪电·变招：翻浪电之势化入变招，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_368_2", "翻浪电·变招", "Overturning Current: Variation",
                "翻浪电之势化入变招，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Melee, "sprite_368", 6, 5,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandSpark", "HandCloud", 0x9F8FE8,
                1.88f, 3.10f, 3.4f,
                "slowness", 1.8f, 8.0f),

            // 翻浪电 · 翻浪电·接应：翻浪电之势化入接应，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_368_3", "翻浪电·接应", "Overturning Current: Answer",
                "翻浪电之势化入接应，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Hex, "sprite_368", 6, 5,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandSpark", "HandCloud", 0x9F8FE8,
                1.94f, 3.10f, 3.6f,
                "slowness", 2.2f, 8.0f),

            // ==================== 没顶电（Drowning Charge · sprite_369）====================
            // 没顶电 · 没顶电·起手：没顶电之势化入起手，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_369_1", "没顶电·起手", "Drowning Charge: Start",
                "没顶电之势化入起手，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Ranged, "sprite_369", 5, 5,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandCage", "HandPillar", 0x9F8FE8,
                1.82f, 3.20f, 3.3f,
                "slowness", 1.4f, 8.0f),

            // 没顶电 · 没顶电·变招：没顶电之势化入变招，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_369_2", "没顶电·变招", "Drowning Charge: Variation",
                "没顶电之势化入变招，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Melee, "sprite_369", 6, 5,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandCage", "HandPillar", 0x9F8FE8,
                1.88f, 3.20f, 3.4f,
                "slowness", 1.8f, 8.0f),

            // 没顶电 · 没顶电·接应：没顶电之势化入接应，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_369_3", "没顶电·接应", "Drowning Charge: Answer",
                "没顶电之势化入接应，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Hex, "sprite_369", 6, 5,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandCage", "HandPillar", 0x9F8FE8,
                1.94f, 3.20f, 3.6f,
                "slowness", 2.2f, 8.0f),

            // ==================== 云阵（Electric Cloud · sprite_370）====================
            // 云阵 · 云阵·起手：云阵之势化入起手，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_370_1", "云阵·起手", "Electric Cloud: Start",
                "云阵之势化入起手，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Ranged, "sprite_370", 5, 5,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandCloud", "HandThunder", 0x9F8FE8,
                1.82f, 2.80f, 3.3f,
                "slowness", 1.4f, 8.0f),

            // 云阵 · 云阵·变招：云阵之势化入变招，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_370_2", "云阵·变招", "Electric Cloud: Variation",
                "云阵之势化入变招，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Melee, "sprite_370", 6, 5,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandCloud", "HandThunder", 0x9F8FE8,
                1.88f, 2.80f, 3.4f,
                "slowness", 1.8f, 8.0f),

            // 云阵 · 云阵·接应：云阵之势化入接应，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_370_3", "云阵·接应", "Electric Cloud: Answer",
                "云阵之势化入接应，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Hex, "sprite_370", 6, 5,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandCloud", "HandThunder", 0x9F8FE8,
                1.94f, 2.80f, 3.6f,
                "slowness", 2.2f, 8.0f),

            // ==================== 雾障电（Blind Veil · sprite_371）====================
            // 雾障电 · 雾障电·起手：雾障电之势化入起手，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_371_1", "雾障电·起手", "Blind Veil: Start",
                "雾障电之势化入起手，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Ranged, "sprite_371", 5, 5,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandPillar", "HandArc", 0x9F8FE8,
                1.82f, 2.90f, 3.3f,
                "slowness", 1.4f, 8.0f),

            // 雾障电 · 雾障电·变招：雾障电之势化入变招，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_371_2", "雾障电·变招", "Blind Veil: Variation",
                "雾障电之势化入变招，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Melee, "sprite_371", 6, 5,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandPillar", "HandArc", 0x9F8FE8,
                1.88f, 2.90f, 3.4f,
                "slowness", 1.8f, 8.0f),

            // 雾障电 · 雾障电·接应：雾障电之势化入接应，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_371_3", "雾障电·接应", "Blind Veil: Answer",
                "雾障电之势化入接应，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Hex, "sprite_371", 6, 5,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandPillar", "HandArc", 0x9F8FE8,
                1.94f, 2.90f, 3.6f,
                "slowness", 2.2f, 8.0f),

            // ==================== 震地电（Quake Zap · sprite_372）====================
            // 震地电 · 震地电·起手：震地电之势化入起手，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_372_1", "震地电·起手", "Quake Zap: Start",
                "震地电之势化入起手，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Ranged, "sprite_372", 5, 5,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandThunder", "HandSpark", 0x9F8FE8,
                1.82f, 3.00f, 3.3f,
                "slowness", 1.4f, 8.0f),

            // 震地电 · 震地电·变招：震地电之势化入变招，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_372_2", "震地电·变招", "Quake Zap: Variation",
                "震地电之势化入变招，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Melee, "sprite_372", 6, 5,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandThunder", "HandSpark", 0x9F8FE8,
                1.88f, 3.00f, 3.4f,
                "slowness", 1.8f, 8.0f),

            // 震地电 · 震地电·接应：震地电之势化入接应，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_372_3", "震地电·接应", "Quake Zap: Answer",
                "震地电之势化入接应，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Hex, "sprite_372", 6, 5,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandThunder", "HandSpark", 0x9F8FE8,
                1.94f, 3.00f, 3.6f,
                "slowness", 2.2f, 8.0f),

            // ==================== 风旋电（Gale Spin · sprite_373）====================
            // 风旋电 · 风旋电·起手：风旋电之势化入起手，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_373_1", "风旋电·起手", "Gale Spin: Start",
                "风旋电之势化入起手，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Ranged, "sprite_373", 5, 5,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandArc", "HandCage", 0x9F8FE8,
                1.82f, 3.10f, 3.3f,
                "slowness", 1.4f, 8.0f),

            // 风旋电 · 风旋电·变招：风旋电之势化入变招，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_373_2", "风旋电·变招", "Gale Spin: Variation",
                "风旋电之势化入变招，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Melee, "sprite_373", 6, 5,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandArc", "HandCage", 0x9F8FE8,
                1.88f, 3.10f, 3.4f,
                "slowness", 1.8f, 8.0f),

            // 风旋电 · 风旋电·接应：风旋电之势化入接应，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_373_3", "风旋电·接应", "Gale Spin: Answer",
                "风旋电之势化入接应，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Hex, "sprite_373", 6, 5,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandArc", "HandCage", 0x9F8FE8,
                1.94f, 3.10f, 3.6f,
                "slowness", 2.2f, 8.0f),

            // ==================== 磁暴电（Magnetic Storm · sprite_374）====================
            // 磁暴电 · 磁暴电·起手：磁暴电之势化入起手，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_374_1", "磁暴电·起手", "Magnetic Storm: Start",
                "磁暴电之势化入起手，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Ranged, "sprite_374", 5, 5,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandSpark", "HandCloud", 0x9F8FE8,
                1.82f, 3.20f, 3.3f,
                "slowness", 1.4f, 8.0f),

            // 磁暴电 · 磁暴电·变招：磁暴电之势化入变招，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_374_2", "磁暴电·变招", "Magnetic Storm: Variation",
                "磁暴电之势化入变招，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Melee, "sprite_374", 6, 5,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandSpark", "HandCloud", 0x9F8FE8,
                1.88f, 3.20f, 3.4f,
                "slowness", 1.8f, 8.0f),

            // 磁暴电 · 磁暴电·接应：磁暴电之势化入接应，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_374_3", "磁暴电·接应", "Magnetic Storm: Answer",
                "磁暴电之势化入接应，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Hex, "sprite_374", 6, 5,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandSpark", "HandCloud", 0x9F8FE8,
                1.94f, 3.20f, 3.6f,
                "slowness", 2.2f, 8.0f),

            // ==================== 雏羽电（Volt Down · sprite_375）====================
            // 雏羽电 · 雏羽电·起手：雏羽电之势化入起手，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_375_1", "雏羽电·起手", "Volt Down: Start",
                "雏羽电之势化入起手，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Ranged, "sprite_375", 6, 6,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.04f, 3.06f, 3.7f,
                "shield", 2.3f, 3.0f),

            // 雏羽电 · 雏羽电·变招：雏羽电之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_375_2", "雏羽电·变招", "Volt Down: Variation",
                "雏羽电之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_375", 7, 6,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.10f, 3.06f, 3.9f,
                "shield", 2.4f, 4.6f),

            // 雏羽电 · 雏羽电·接应：雏羽电之势化入接应，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_375_3", "雏羽电·接应", "Volt Down: Answer",
                "雏羽电之势化入接应，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Hex, "sprite_375", 7, 6,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.16f, 3.06f, 4.0f,
                "shield", 2.6f, 6.2f),

            // 雏羽电 · 雏羽电·护身：雏羽电之势化入护身，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_375_4", "雏羽电·护身", "Volt Down: Guard",
                "雏羽电之势化入护身，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_375", 8, 6,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.22f, 3.06f, 4.2f,
                "dodge", 2.7f, 7.8f),

            // ==================== 振羽电（Electric Pinion · sprite_376）====================
            // 振羽电 · 振羽电·起手：振羽电之势化入起手，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_376_1", "振羽电·起手", "Electric Pinion: Start",
                "振羽电之势化入起手，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Ranged, "sprite_376", 6, 6,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandCloud", "HandThunder", 0x9F8FE8,
                2.04f, 3.16f, 3.7f,
                "shield", 2.4f, 3.4f),

            // 振羽电 · 振羽电·变招：振羽电之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_376_2", "振羽电·变招", "Electric Pinion: Variation",
                "振羽电之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_376", 7, 6,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandCloud", "HandThunder", 0x9F8FE8,
                2.10f, 3.16f, 3.9f,
                "shield", 2.5f, 5.0f),

            // 振羽电 · 振羽电·接应：振羽电之势化入接应，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_376_3", "振羽电·接应", "Electric Pinion: Answer",
                "振羽电之势化入接应，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Hex, "sprite_376", 7, 6,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandCloud", "HandThunder", 0x9F8FE8,
                2.16f, 3.16f, 4.0f,
                "shield", 2.7f, 6.6f),

            // 振羽电 · 振羽电·护身：振羽电之势化入护身，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_376_4", "振羽电·护身", "Electric Pinion: Guard",
                "振羽电之势化入护身，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_376", 8, 6,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandCloud", "HandThunder", 0x9F8FE8,
                2.22f, 3.16f, 4.2f,
                "dodge", 2.9f, 8.2f),

            // ==================== 豆电（Pulse Charge · sprite_377）====================
            // 豆电 · 豆电·起手：豆电之势化入起手，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_377_1", "豆电·起手", "Pulse Charge: Start",
                "豆电之势化入起手，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Ranged, "sprite_377", 6, 6,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandPillar", "HandArc", 0x9F8FE8,
                2.04f, 3.26f, 3.7f,
                "shield", 2.5f, 3.8f),

            // 豆电 · 豆电·变招：豆电之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_377_2", "豆电·变招", "Pulse Charge: Variation",
                "豆电之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_377", 7, 6,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandPillar", "HandArc", 0x9F8FE8,
                2.10f, 3.26f, 3.9f,
                "shield", 2.7f, 5.4f),

            // 豆电 · 豆电·接应：豆电之势化入接应，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_377_3", "豆电·接应", "Pulse Charge: Answer",
                "豆电之势化入接应，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Hex, "sprite_377", 7, 6,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandPillar", "HandArc", 0x9F8FE8,
                2.16f, 3.26f, 4.0f,
                "shield", 2.8f, 7.0f),

            // 豆电 · 豆电·护身：豆电之势化入护身，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_377_4", "豆电·护身", "Pulse Charge: Guard",
                "豆电之势化入护身，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_377", 8, 6,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandPillar", "HandArc", 0x9F8FE8,
                2.22f, 3.26f, 4.2f,
                "dodge", 3.0f, 8.6f),
        };
    }
}
