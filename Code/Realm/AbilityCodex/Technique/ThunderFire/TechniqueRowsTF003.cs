namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 雷系全篇同源（291..417）/ 驭雷链（418..426）/ 驭火链（427..435）技巧行（第 3 批）：纯数据，由 tools/gen_thunder_fire_145.py 生成。
    /// </summary>
    internal static class TechniqueRowsTF003
    {
        internal static readonly TechniqueRow[] All =
        {
            // ==================== 炭红电（Ember Current · sprite_341）====================
            // 炭红电 · 炭红电·起手：炭红电之势化入起手，伤处久久发麻；收势时余波不散。
            new TechniqueRow(
                "tq_tf_341_1", "炭红电·起手", "Ember Current: Start",
                "炭红电之势化入起手，伤处久久发麻；收势时余波不散。",
                TechniqueId.Ranged, "sprite_341", 3, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "HandPillar", "HandArc", 0x9F8FE8,
                1.38f, 2.38f, 2.5f,
                "slowness", 2.4f, 3.4f),

            // 炭红电 · 炭红电·变招：炭红电之势化入变招，伤处久久发麻；收势时余波不散。
            new TechniqueRow(
                "tq_tf_341_2", "炭红电·变招", "Ember Current: Variation",
                "炭红电之势化入变招，伤处久久发麻；收势时余波不散。",
                TechniqueId.Melee, "sprite_341", 4, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "HandPillar", "HandArc", 0x9F8FE8,
                1.44f, 2.38f, 2.6f,
                "slowness", 2.5f, 5.0f),

            // ==================== 炭爆电（Crack Zap · sprite_342）====================
            // 炭爆电 · 炭爆电·起手：炭爆电之势化入起手，伤处久久发麻；收势时余波不散。
            new TechniqueRow(
                "tq_tf_342_1", "炭爆电·起手", "Crack Zap: Start",
                "炭爆电之势化入起手，伤处久久发麻；收势时余波不散。",
                TechniqueId.Ranged, "sprite_342", 3, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "HandThunder", "HandSpark", 0x9F8FE8,
                1.38f, 2.48f, 2.5f,
                "slowness", 2.5f, 3.8f),

            // 炭爆电 · 炭爆电·变招：炭爆电之势化入变招，伤处久久发麻；收势时余波不散。
            new TechniqueRow(
                "tq_tf_342_2", "炭爆电·变招", "Crack Zap: Variation",
                "炭爆电之势化入变招，伤处久久发麻；收势时余波不散。",
                TechniqueId.Melee, "sprite_342", 4, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "HandThunder", "HandSpark", 0x9F8FE8,
                1.44f, 2.48f, 2.6f,
                "slowness", 2.7f, 5.4f),

            // ==================== 轻烟电（Haze Current · sprite_343）====================
            // 轻烟电 · 轻烟电·起手：轻烟电之势化入起手，伤处久久发麻；收势时余波不散。
            new TechniqueRow(
                "tq_tf_343_1", "轻烟电·起手", "Haze Current: Start",
                "轻烟电之势化入起手，伤处久久发麻；收势时余波不散。",
                TechniqueId.Ranged, "sprite_343", 3, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "HandArc", "HandCage", 0x9F8FE8,
                1.38f, 2.58f, 2.5f,
                "slowness", 1.8f, 4.2f),

            // 轻烟电 · 轻烟电·变招：轻烟电之势化入变招，伤处久久发麻；收势时余波不散。
            new TechniqueRow(
                "tq_tf_343_2", "轻烟电·变招", "Haze Current: Variation",
                "轻烟电之势化入变招，伤处久久发麻；收势时余波不散。",
                TechniqueId.Melee, "sprite_343", 4, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "HandArc", "HandCage", 0x9F8FE8,
                1.44f, 2.58f, 2.6f,
                "slowness", 1.9f, 5.8f),

            // ==================== 烟幕电（Veil Spark · sprite_344）====================
            // 烟幕电 · 烟幕电·起手：烟幕电之势化入起手，伤处久久发麻；收势时余波不散。
            new TechniqueRow(
                "tq_tf_344_1", "烟幕电·起手", "Veil Spark: Start",
                "烟幕电之势化入起手，伤处久久发麻；收势时余波不散。",
                TechniqueId.Ranged, "sprite_344", 3, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "HandSpark", "HandCloud", 0x9F8FE8,
                1.38f, 2.68f, 2.5f,
                "slowness", 1.9f, 4.6f),

            // 烟幕电 · 烟幕电·变招：烟幕电之势化入变招，伤处久久发麻；收势时余波不散。
            new TechniqueRow(
                "tq_tf_344_2", "烟幕电·变招", "Veil Spark: Variation",
                "烟幕电之势化入变招，伤处久久发麻；收势时余波不散。",
                TechniqueId.Melee, "sprite_344", 4, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "HandSpark", "HandCloud", 0x9F8FE8,
                1.44f, 2.68f, 2.6f,
                "slowness", 2.1f, 6.2f),

            // ==================== 蛰针雨（Sting Barrage · sprite_345）====================
            // 蛰针雨 · 蛰针雨·起手：蛰针雨之势化入起手，伤处久久发麻；收势时余波不散。
            new TechniqueRow(
                "tq_tf_345_1", "蛰针雨·起手", "Sting Barrage: Start",
                "蛰针雨之势化入起手，伤处久久发麻；收势时余波不散。",
                TechniqueId.Ranged, "sprite_345", 3, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "HandCage", "HandPillar", 0x9F8FE8,
                1.38f, 2.28f, 2.5f,
                "slowness", 2.0f, 3.0f),

            // 蛰针雨 · 蛰针雨·变招：蛰针雨之势化入变招，伤处久久发麻；收势时余波不散。
            new TechniqueRow(
                "tq_tf_345_2", "蛰针雨·变招", "Sting Barrage: Variation",
                "蛰针雨之势化入变招，伤处久久发麻；收势时余波不散。",
                TechniqueId.Melee, "sprite_345", 4, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "HandCage", "HandPillar", 0x9F8FE8,
                1.44f, 2.28f, 2.6f,
                "slowness", 2.2f, 4.6f),

            // ==================== 电毛团（Puff Charge · sprite_346）====================
            // 电毛团 · 电毛团·起手：电毛团之势化入起手，伤处久久发麻；收势时余波不散。
            new TechniqueRow(
                "tq_tf_346_1", "电毛团·起手", "Puff Charge: Start",
                "电毛团之势化入起手，伤处久久发麻；收势时余波不散。",
                TechniqueId.Ranged, "sprite_346", 3, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "HandCloud", "HandThunder", 0x9F8FE8,
                1.38f, 2.38f, 2.5f,
                "slowness", 2.2f, 3.4f),

            // 电毛团 · 电毛团·变招：电毛团之势化入变招，伤处久久发麻；收势时余波不散。
            new TechniqueRow(
                "tq_tf_346_2", "电毛团·变招", "Puff Charge: Variation",
                "电毛团之势化入变招，伤处久久发麻；收势时余波不散。",
                TechniqueId.Melee, "sprite_346", 4, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "HandCloud", "HandThunder", 0x9F8FE8,
                1.44f, 2.38f, 2.6f,
                "slowness", 2.3f, 5.0f),

            // ==================== 溜电（Sliding Spark · sprite_347）====================
            // 溜电 · 溜电·起手：溜电之势化入起手，伤处久久发麻；收势时余波不散。
            new TechniqueRow(
                "tq_tf_347_1", "溜电·起手", "Sliding Spark: Start",
                "溜电之势化入起手，伤处久久发麻；收势时余波不散。",
                TechniqueId.Ranged, "sprite_347", 3, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "HandPillar", "HandArc", 0x9F8FE8,
                1.38f, 2.48f, 2.5f,
                "slowness", 2.3f, 3.8f),

            // 溜电 · 溜电·变招：溜电之势化入变招，伤处久久发麻；收势时余波不散。
            new TechniqueRow(
                "tq_tf_347_2", "溜电·变招", "Sliding Spark: Variation",
                "溜电之势化入变招，伤处久久发麻；收势时余波不散。",
                TechniqueId.Melee, "sprite_347", 4, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "HandPillar", "HandArc", 0x9F8FE8,
                1.44f, 2.48f, 2.6f,
                "slowness", 2.4f, 5.4f),

            // ==================== 锻电（Forge Charge · sprite_348）====================
            // 锻电 · 锻电·起手：锻电之势化入起手，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_348_1", "锻电·起手", "Forge Charge: Start",
                "锻电之势化入起手，先困其形再收其力；收势时余波不散。",
                TechniqueId.Ranged, "sprite_348", 4, 4,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandThunder", "HandSpark", 0x9F8FE8,
                1.60f, 2.84f, 2.9f,
                "stunned", 2.4f, 4.2f),

            // 锻电 · 锻电·变招：锻电之势化入变招，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_348_2", "锻电·变招", "Forge Charge: Variation",
                "锻电之势化入变招，先困其形再收其力；收势时余波不散。",
                TechniqueId.Melee, "sprite_348", 5, 4,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandThunder", "HandSpark", 0x9F8FE8,
                1.66f, 2.84f, 3.0f,
                "stunned", 2.5f, 5.8f),

            // 锻电 · 锻电·接应：锻电之势化入接应，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_348_3", "锻电·接应", "Forge Charge: Answer",
                "锻电之势化入接应，先困其形再收其力；收势时余波不散。",
                TechniqueId.Hex, "sprite_348", 5, 4,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandThunder", "HandSpark", 0x9F8FE8,
                1.72f, 2.84f, 3.2f,
                "stunned", 2.7f, 7.4f),

            // ==================== 淬电（Quench Zap · sprite_349）====================
            // 淬电 · 淬电·起手：淬电之势化入起手，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_349_1", "淬电·起手", "Quench Zap: Start",
                "淬电之势化入起手，先困其形再收其力；收势时余波不散。",
                TechniqueId.Ranged, "sprite_349", 4, 4,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandArc", "HandCage", 0x9F8FE8,
                1.60f, 2.94f, 2.9f,
                "stunned", 2.5f, 4.6f),

            // 淬电 · 淬电·变招：淬电之势化入变招，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_349_2", "淬电·变招", "Quench Zap: Variation",
                "淬电之势化入变招，先困其形再收其力；收势时余波不散。",
                TechniqueId.Melee, "sprite_349", 5, 4,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandArc", "HandCage", 0x9F8FE8,
                1.66f, 2.94f, 3.0f,
                "stunned", 2.7f, 6.2f),

            // 淬电 · 淬电·接应：淬电之势化入接应，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_349_3", "淬电·接应", "Quench Zap: Answer",
                "淬电之势化入接应，先困其形再收其力；收势时余波不散。",
                TechniqueId.Hex, "sprite_349", 5, 4,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandArc", "HandCage", 0x9F8FE8,
                1.72f, 2.94f, 3.2f,
                "stunned", 2.8f, 7.8f),

            // ==================== 织电（Wire Weave · sprite_350）====================
            // 织电 · 织电·起手：织电之势化入起手，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_350_1", "织电·起手", "Wire Weave: Start",
                "织电之势化入起手，先困其形再收其力；收势时余波不散。",
                TechniqueId.Ranged, "sprite_350", 4, 4,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandSpark", "HandCloud", 0x9F8FE8,
                1.60f, 2.54f, 2.9f,
                "stunned", 1.8f, 3.0f),

            // 织电 · 织电·变招：织电之势化入变招，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_350_2", "织电·变招", "Wire Weave: Variation",
                "织电之势化入变招，先困其形再收其力；收势时余波不散。",
                TechniqueId.Melee, "sprite_350", 5, 4,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandSpark", "HandCloud", 0x9F8FE8,
                1.66f, 2.54f, 3.0f,
                "stunned", 1.9f, 4.6f),

            // 织电 · 织电·接应：织电之势化入接应，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_350_3", "织电·接应", "Wire Weave: Answer",
                "织电之势化入接应，先困其形再收其力；收势时余波不散。",
                TechniqueId.Hex, "sprite_350", 5, 4,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandSpark", "HandCloud", 0x9F8FE8,
                1.72f, 2.54f, 3.2f,
                "stunned", 2.1f, 6.2f),

            // ==================== 披电（Shroud Charge · sprite_351）====================
            // 披电 · 披电·起手：披电之势化入起手，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_351_1", "披电·起手", "Shroud Charge: Start",
                "披电之势化入起手，先困其形再收其力；收势时余波不散。",
                TechniqueId.Ranged, "sprite_351", 4, 4,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandCage", "HandPillar", 0x9F8FE8,
                1.60f, 2.64f, 2.9f,
                "stunned", 1.9f, 3.4f),

            // 披电 · 披电·变招：披电之势化入变招，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_351_2", "披电·变招", "Shroud Charge: Variation",
                "披电之势化入变招，先困其形再收其力；收势时余波不散。",
                TechniqueId.Melee, "sprite_351", 5, 4,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandCage", "HandPillar", 0x9F8FE8,
                1.66f, 2.64f, 3.0f,
                "stunned", 2.1f, 5.0f),

            // 披电 · 披电·接应：披电之势化入接应，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_351_3", "披电·接应", "Shroud Charge: Answer",
                "披电之势化入接应，先困其形再收其力；收势时余波不散。",
                TechniqueId.Hex, "sprite_351", 5, 4,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandCage", "HandPillar", 0x9F8FE8,
                1.72f, 2.64f, 3.2f,
                "stunned", 2.2f, 6.6f),

            // ==================== 灼皮（Searing Skin · sprite_352）====================
            // 灼皮 · 灼皮·起手：灼皮之势化入起手，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_352_1", "灼皮·起手", "Searing Skin: Start",
                "灼皮之势化入起手，先困其形再收其力；收势时余波不散。",
                TechniqueId.Ranged, "sprite_352", 4, 4,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandCloud", "HandThunder", 0x9F8FE8,
                1.60f, 2.74f, 2.9f,
                "stunned", 2.0f, 3.8f),

            // 灼皮 · 灼皮·变招：灼皮之势化入变招，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_352_2", "灼皮·变招", "Searing Skin: Variation",
                "灼皮之势化入变招，先困其形再收其力；收势时余波不散。",
                TechniqueId.Melee, "sprite_352", 5, 4,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandCloud", "HandThunder", 0x9F8FE8,
                1.66f, 2.74f, 3.0f,
                "stunned", 2.2f, 5.4f),

            // 灼皮 · 灼皮·接应：灼皮之势化入接应，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_352_3", "灼皮·接应", "Searing Skin: Answer",
                "灼皮之势化入接应，先困其形再收其力；收势时余波不散。",
                TechniqueId.Hex, "sprite_352", 5, 4,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandCloud", "HandThunder", 0x9F8FE8,
                1.72f, 2.74f, 3.2f,
                "stunned", 2.3f, 7.0f),

            // ==================== 灼骨（Searing Bone · sprite_353）====================
            // 灼骨 · 灼骨·起手：灼骨之势化入起手，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_353_1", "灼骨·起手", "Searing Bone: Start",
                "灼骨之势化入起手，先困其形再收其力；收势时余波不散。",
                TechniqueId.Ranged, "sprite_353", 4, 4,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandPillar", "HandArc", 0x9F8FE8,
                1.60f, 2.84f, 2.9f,
                "stunned", 2.2f, 4.2f),

            // 灼骨 · 灼骨·变招：灼骨之势化入变招，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_353_2", "灼骨·变招", "Searing Bone: Variation",
                "灼骨之势化入变招，先困其形再收其力；收势时余波不散。",
                TechniqueId.Melee, "sprite_353", 5, 4,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandPillar", "HandArc", 0x9F8FE8,
                1.66f, 2.84f, 3.0f,
                "stunned", 2.3f, 5.8f),

            // 灼骨 · 灼骨·接应：灼骨之势化入接应，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_353_3", "灼骨·接应", "Searing Bone: Answer",
                "灼骨之势化入接应，先困其形再收其力；收势时余波不散。",
                TechniqueId.Hex, "sprite_353", 5, 4,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandPillar", "HandArc", 0x9F8FE8,
                1.72f, 2.84f, 3.2f,
                "stunned", 2.5f, 7.4f),

            // ==================== 电索（Electric Cable · sprite_354）====================
            // 电索 · 电索·起手：电索之势化入起手，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_354_1", "电索·起手", "Electric Cable: Start",
                "电索之势化入起手，先困其形再收其力；收势时余波不散。",
                TechniqueId.Ranged, "sprite_354", 4, 4,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandThunder", "HandSpark", 0x9F8FE8,
                1.60f, 2.94f, 2.9f,
                "stunned", 2.3f, 4.6f),

            // 电索 · 电索·变招：电索之势化入变招，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_354_2", "电索·变招", "Electric Cable: Variation",
                "电索之势化入变招，先困其形再收其力；收势时余波不散。",
                TechniqueId.Melee, "sprite_354", 5, 4,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandThunder", "HandSpark", 0x9F8FE8,
                1.66f, 2.94f, 3.0f,
                "stunned", 2.4f, 6.2f),

            // 电索 · 电索·接应：电索之势化入接应，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_354_3", "电索·接应", "Electric Cable: Answer",
                "电索之势化入接应，先困其形再收其力；收势时余波不散。",
                TechniqueId.Hex, "sprite_354", 5, 4,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandThunder", "HandSpark", 0x9F8FE8,
                1.72f, 2.94f, 3.2f,
                "stunned", 2.6f, 7.8f),

            // ==================== 索缠（Coil Bind · sprite_355）====================
            // 索缠 · 索缠·起手：索缠之势化入起手，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_355_1", "索缠·起手", "Coil Bind: Start",
                "索缠之势化入起手，先困其形再收其力；收势时余波不散。",
                TechniqueId.Ranged, "sprite_355", 4, 4,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandArc", "HandCage", 0x9F8FE8,
                1.60f, 2.54f, 2.9f,
                "stunned", 2.4f, 3.0f),

            // 索缠 · 索缠·变招：索缠之势化入变招，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_355_2", "索缠·变招", "Coil Bind: Variation",
                "索缠之势化入变招，先困其形再收其力；收势时余波不散。",
                TechniqueId.Melee, "sprite_355", 5, 4,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandArc", "HandCage", 0x9F8FE8,
                1.66f, 2.54f, 3.0f,
                "stunned", 2.5f, 4.6f),

            // 索缠 · 索缠·接应：索缠之势化入接应，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_355_3", "索缠·接应", "Coil Bind: Answer",
                "索缠之势化入接应，先困其形再收其力；收势时余波不散。",
                TechniqueId.Hex, "sprite_355", 5, 4,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandArc", "HandCage", 0x9F8FE8,
                1.72f, 2.54f, 3.2f,
                "stunned", 2.7f, 6.2f),

            // ==================== 熔滴电（Melting Drop · sprite_356）====================
            // 熔滴电 · 熔滴电·起手：熔滴电之势化入起手，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_356_1", "熔滴电·起手", "Melting Drop: Start",
                "熔滴电之势化入起手，先困其形再收其力；收势时余波不散。",
                TechniqueId.Ranged, "sprite_356", 4, 4,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandSpark", "HandCloud", 0x9F8FE8,
                1.60f, 2.64f, 2.9f,
                "stunned", 2.5f, 3.4f),

            // 熔滴电 · 熔滴电·变招：熔滴电之势化入变招，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_356_2", "熔滴电·变招", "Melting Drop: Variation",
                "熔滴电之势化入变招，先困其形再收其力；收势时余波不散。",
                TechniqueId.Melee, "sprite_356", 5, 4,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandSpark", "HandCloud", 0x9F8FE8,
                1.66f, 2.64f, 3.0f,
                "stunned", 2.7f, 5.0f),

            // 熔滴电 · 熔滴电·接应：熔滴电之势化入接应，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_356_3", "熔滴电·接应", "Melting Drop: Answer",
                "熔滴电之势化入接应，先困其形再收其力；收势时余波不散。",
                TechniqueId.Hex, "sprite_356", 5, 4,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandSpark", "HandCloud", 0x9F8FE8,
                1.72f, 2.64f, 3.2f,
                "stunned", 2.8f, 6.6f),

            // ==================== 流电（Flowing Current · sprite_357）====================
            // 流电 · 流电·起手：流电之势化入起手，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_357_1", "流电·起手", "Flowing Current: Start",
                "流电之势化入起手，先困其形再收其力；收势时余波不散。",
                TechniqueId.Ranged, "sprite_357", 4, 4,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandCage", "HandPillar", 0x9F8FE8,
                1.60f, 2.74f, 2.9f,
                "stunned", 1.8f, 3.8f),

            // 流电 · 流电·变招：流电之势化入变招，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_357_2", "流电·变招", "Flowing Current: Variation",
                "流电之势化入变招，先困其形再收其力；收势时余波不散。",
                TechniqueId.Melee, "sprite_357", 5, 4,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandCage", "HandPillar", 0x9F8FE8,
                1.66f, 2.74f, 3.0f,
                "stunned", 1.9f, 5.4f),

            // 流电 · 流电·接应：流电之势化入接应，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_357_3", "流电·接应", "Flowing Current: Answer",
                "流电之势化入接应，先困其形再收其力；收势时余波不散。",
                TechniqueId.Hex, "sprite_357", 5, 4,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandCage", "HandPillar", 0x9F8FE8,
                1.72f, 2.74f, 3.2f,
                "stunned", 2.1f, 7.0f),

            // ==================== 绊足电（Trip Wire · sprite_358）====================
            // 绊足电 · 绊足电·起手：绊足电之势化入起手，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_358_1", "绊足电·起手", "Trip Wire: Start",
                "绊足电之势化入起手，先困其形再收其力；收势时余波不散。",
                TechniqueId.Ranged, "sprite_358", 4, 4,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandCloud", "HandThunder", 0x9F8FE8,
                1.60f, 2.84f, 2.9f,
                "stunned", 1.9f, 4.2f),

            // 绊足电 · 绊足电·变招：绊足电之势化入变招，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_358_2", "绊足电·变招", "Trip Wire: Variation",
                "绊足电之势化入变招，先困其形再收其力；收势时余波不散。",
                TechniqueId.Melee, "sprite_358", 5, 4,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandCloud", "HandThunder", 0x9F8FE8,
                1.66f, 2.84f, 3.0f,
                "stunned", 2.1f, 5.8f),

            // 绊足电 · 绊足电·接应：绊足电之势化入接应，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_358_3", "绊足电·接应", "Trip Wire: Answer",
                "绊足电之势化入接应，先困其形再收其力；收势时余波不散。",
                TechniqueId.Hex, "sprite_358", 5, 4,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandCloud", "HandThunder", 0x9F8FE8,
                1.72f, 2.84f, 3.2f,
                "stunned", 2.2f, 7.4f),

            // ==================== 缠筋（Bind Lash · sprite_359）====================
            // 缠筋 · 缠筋·起手：缠筋之势化入起手，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_359_1", "缠筋·起手", "Bind Lash: Start",
                "缠筋之势化入起手，先困其形再收其力；收势时余波不散。",
                TechniqueId.Ranged, "sprite_359", 4, 4,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandPillar", "HandArc", 0x9F8FE8,
                1.60f, 2.94f, 2.9f,
                "stunned", 2.0f, 4.6f),

            // 缠筋 · 缠筋·变招：缠筋之势化入变招，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_359_2", "缠筋·变招", "Bind Lash: Variation",
                "缠筋之势化入变招，先困其形再收其力；收势时余波不散。",
                TechniqueId.Melee, "sprite_359", 5, 4,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandPillar", "HandArc", 0x9F8FE8,
                1.66f, 2.94f, 3.0f,
                "stunned", 2.2f, 6.2f),

            // 缠筋 · 缠筋·接应：缠筋之势化入接应，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_359_3", "缠筋·接应", "Bind Lash: Answer",
                "缠筋之势化入接应，先困其形再收其力；收势时余波不散。",
                TechniqueId.Hex, "sprite_359", 5, 4,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandPillar", "HandArc", 0x9F8FE8,
                1.72f, 2.94f, 3.2f,
                "stunned", 2.3f, 7.8f),

            // ==================== 锁脉电（Meridian Lock · sprite_360）====================
            // 锁脉电 · 锁脉电·起手：锁脉电之势化入起手，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_360_1", "锁脉电·起手", "Meridian Lock: Start",
                "锁脉电之势化入起手，先困其形再收其力；收势时余波不散。",
                TechniqueId.Ranged, "sprite_360", 4, 4,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandThunder", "HandSpark", 0x9F8FE8,
                1.60f, 2.54f, 2.9f,
                "stunned", 2.2f, 3.0f),

            // 锁脉电 · 锁脉电·变招：锁脉电之势化入变招，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_360_2", "锁脉电·变招", "Meridian Lock: Variation",
                "锁脉电之势化入变招，先困其形再收其力；收势时余波不散。",
                TechniqueId.Melee, "sprite_360", 5, 4,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandThunder", "HandSpark", 0x9F8FE8,
                1.66f, 2.54f, 3.0f,
                "stunned", 2.3f, 4.6f),

            // 锁脉电 · 锁脉电·接应：锁脉电之势化入接应，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_360_3", "锁脉电·接应", "Meridian Lock: Answer",
                "锁脉电之势化入接应，先困其形再收其力；收势时余波不散。",
                TechniqueId.Hex, "sprite_360", 5, 4,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandThunder", "HandSpark", 0x9F8FE8,
                1.72f, 2.54f, 3.2f,
                "stunned", 2.5f, 6.2f),
        };
    }
}
