namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 雷系全篇同源（291..417）/ 驭雷链（418..426）/ 驭火链（427..435）技巧行（第 6 批）：纯数据，由 tools/gen_thunder_fire_145.py 生成。
    /// </summary>
    internal static class TechniqueRowsTF006
    {
        internal static readonly TechniqueRow[] All =
        {
            // ==================== 狂澜电（Wild Surge · sprite_391）====================
            // 狂澜电 · 狂澜电·起手：狂澜电之势化入起手，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_391_1", "狂澜电·起手", "Wild Surge: Start",
                "狂澜电之势化入起手，借电光挪身换位；收势时余波不散。",
                TechniqueId.Ranged, "sprite_391", 7, 6,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandArc", "HandCage", 0x9F8FE8,
                2.04f, 3.16f, 3.7f,
                "dodge", 2.5f, 3.4f),

            // 狂澜电 · 狂澜电·变招：狂澜电之势化入变招，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_391_2", "狂澜电·变招", "Wild Surge: Variation",
                "狂澜电之势化入变招，借电光挪身换位；收势时余波不散。",
                TechniqueId.Melee, "sprite_391", 8, 6,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandArc", "HandCage", 0x9F8FE8,
                2.10f, 3.16f, 3.9f,
                "dodge", 2.7f, 5.0f),

            // 狂澜电 · 狂澜电·接应：狂澜电之势化入接应，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_391_3", "狂澜电·接应", "Wild Surge: Answer",
                "狂澜电之势化入接应，借电光挪身换位；收势时余波不散。",
                TechniqueId.Hex, "sprite_391", 8, 6,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandArc", "HandCage", 0x9F8FE8,
                2.16f, 3.16f, 4.0f,
                "dodge", 2.8f, 6.6f),

            // 狂澜电 · 狂澜电·护身：狂澜电之势化入护身，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_391_4", "狂澜电·护身", "Wild Surge: Guard",
                "狂澜电之势化入护身，借电光挪身换位；收势时余波不散。",
                TechniqueId.Boon, "sprite_391", 9, 6,
                AbilityCostKind.BodyHeat, 0.06f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandArc", "HandCage", 0x9F8FE8,
                2.22f, 3.16f, 4.2f,
                "dodge", 3.0f, 8.2f),

            // ==================== 怒潮电（Raging Tide · sprite_392）====================
            // 怒潮电 · 怒潮电·起手：怒潮电之势化入起手，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_392_1", "怒潮电·起手", "Raging Tide: Start",
                "怒潮电之势化入起手，借电光挪身换位；收势时余波不散。",
                TechniqueId.Ranged, "sprite_392", 7, 6,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandSpark", "HandCloud", 0x9F8FE8,
                2.04f, 3.26f, 3.7f,
                "dodge", 1.8f, 3.8f),

            // 怒潮电 · 怒潮电·变招：怒潮电之势化入变招，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_392_2", "怒潮电·变招", "Raging Tide: Variation",
                "怒潮电之势化入变招，借电光挪身换位；收势时余波不散。",
                TechniqueId.Melee, "sprite_392", 8, 6,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandSpark", "HandCloud", 0x9F8FE8,
                2.10f, 3.26f, 3.9f,
                "dodge", 1.9f, 5.4f),

            // 怒潮电 · 怒潮电·接应：怒潮电之势化入接应，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_392_3", "怒潮电·接应", "Raging Tide: Answer",
                "怒潮电之势化入接应，借电光挪身换位；收势时余波不散。",
                TechniqueId.Hex, "sprite_392", 8, 6,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandSpark", "HandCloud", 0x9F8FE8,
                2.16f, 3.26f, 4.0f,
                "dodge", 2.1f, 7.0f),

            // 怒潮电 · 怒潮电·护身：怒潮电之势化入护身，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_392_4", "怒潮电·护身", "Raging Tide: Guard",
                "怒潮电之势化入护身，借电光挪身换位；收势时余波不散。",
                TechniqueId.Boon, "sprite_392", 9, 6,
                AbilityCostKind.BodyHeat, 0.06f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandSpark", "HandCloud", 0x9F8FE8,
                2.22f, 3.26f, 4.2f,
                "dodge", 2.2f, 8.6f),

            // ==================== 啸浪电（Roaring Wave · sprite_393）====================
            // 啸浪电 · 啸浪电·起手：啸浪电之势化入起手，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_393_1", "啸浪电·起手", "Roaring Wave: Start",
                "啸浪电之势化入起手，借电光挪身换位；收势时余波不散。",
                TechniqueId.Ranged, "sprite_393", 7, 6,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.04f, 3.36f, 3.7f,
                "dodge", 1.9f, 4.2f),

            // 啸浪电 · 啸浪电·变招：啸浪电之势化入变招，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_393_2", "啸浪电·变招", "Roaring Wave: Variation",
                "啸浪电之势化入变招，借电光挪身换位；收势时余波不散。",
                TechniqueId.Melee, "sprite_393", 8, 6,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.10f, 3.36f, 3.9f,
                "dodge", 2.1f, 5.8f),

            // 啸浪电 · 啸浪电·接应：啸浪电之势化入接应，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_393_3", "啸浪电·接应", "Roaring Wave: Answer",
                "啸浪电之势化入接应，借电光挪身换位；收势时余波不散。",
                TechniqueId.Hex, "sprite_393", 8, 6,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.16f, 3.36f, 4.0f,
                "dodge", 2.2f, 7.4f),

            // 啸浪电 · 啸浪电·护身：啸浪电之势化入护身，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_393_4", "啸浪电·护身", "Roaring Wave: Guard",
                "啸浪电之势化入护身，借电光挪身换位；收势时余波不散。",
                TechniqueId.Boon, "sprite_393", 9, 6,
                AbilityCostKind.BodyHeat, 0.06f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.22f, 3.36f, 4.2f,
                "dodge", 2.4f, 9.0f),

            // ==================== 星瀑电（Starfall · sprite_394）====================
            // 星瀑电 · 星瀑电·起手：星瀑电之势化入起手，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_394_1", "星瀑电·起手", "Starfall: Start",
                "星瀑电之势化入起手，借电光挪身换位；收势时余波不散。",
                TechniqueId.Ranged, "sprite_394", 7, 6,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandCloud", "HandThunder", 0x9F8FE8,
                2.04f, 3.46f, 3.7f,
                "dodge", 2.0f, 4.6f),

            // 星瀑电 · 星瀑电·变招：星瀑电之势化入变招，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_394_2", "星瀑电·变招", "Starfall: Variation",
                "星瀑电之势化入变招，借电光挪身换位；收势时余波不散。",
                TechniqueId.Melee, "sprite_394", 8, 6,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandCloud", "HandThunder", 0x9F8FE8,
                2.10f, 3.46f, 3.9f,
                "dodge", 2.2f, 6.2f),

            // 星瀑电 · 星瀑电·接应：星瀑电之势化入接应，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_394_3", "星瀑电·接应", "Starfall: Answer",
                "星瀑电之势化入接应，借电光挪身换位；收势时余波不散。",
                TechniqueId.Hex, "sprite_394", 8, 6,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandCloud", "HandThunder", 0x9F8FE8,
                2.16f, 3.46f, 4.0f,
                "dodge", 2.3f, 7.8f),

            // 星瀑电 · 星瀑电·护身：星瀑电之势化入护身，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_394_4", "星瀑电·护身", "Starfall: Guard",
                "星瀑电之势化入护身，借电光挪身换位；收势时余波不散。",
                TechniqueId.Boon, "sprite_394", 9, 6,
                AbilityCostKind.BodyHeat, 0.06f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandCloud", "HandThunder", 0x9F8FE8,
                2.22f, 3.46f, 4.2f,
                "dodge", 2.5f, 9.4f),

            // ==================== 云河电（Sky River · sprite_395）====================
            // 云河电 · 云河电·起手：云河电之势化入起手，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_395_1", "云河电·起手", "Sky River: Start",
                "云河电之势化入起手，借电光挪身换位；收势时余波不散。",
                TechniqueId.Ranged, "sprite_395", 7, 6,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandPillar", "HandArc", 0x9F8FE8,
                2.04f, 3.06f, 3.7f,
                "dodge", 2.2f, 3.0f),

            // 云河电 · 云河电·变招：云河电之势化入变招，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_395_2", "云河电·变招", "Sky River: Variation",
                "云河电之势化入变招，借电光挪身换位；收势时余波不散。",
                TechniqueId.Melee, "sprite_395", 8, 6,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandPillar", "HandArc", 0x9F8FE8,
                2.10f, 3.06f, 3.9f,
                "dodge", 2.3f, 4.6f),

            // 云河电 · 云河电·接应：云河电之势化入接应，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_395_3", "云河电·接应", "Sky River: Answer",
                "云河电之势化入接应，借电光挪身换位；收势时余波不散。",
                TechniqueId.Hex, "sprite_395", 8, 6,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandPillar", "HandArc", 0x9F8FE8,
                2.16f, 3.06f, 4.0f,
                "dodge", 2.5f, 6.2f),

            // 云河电 · 云河电·护身：云河电之势化入护身，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_395_4", "云河电·护身", "Sky River: Guard",
                "云河电之势化入护身，借电光挪身换位；收势时余波不散。",
                TechniqueId.Boon, "sprite_395", 9, 6,
                AbilityCostKind.BodyHeat, 0.06f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandPillar", "HandArc", 0x9F8FE8,
                2.22f, 3.06f, 4.2f,
                "dodge", 2.6f, 7.8f),

            // ==================== 风驰电（Gale Dash · sprite_396）====================
            // 风驰电 · 风驰电·起手：风驰电之势化入起手，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_396_1", "风驰电·起手", "Gale Dash: Start",
                "风驰电之势化入起手，借电光挪身换位；收势时余波不散。",
                TechniqueId.Ranged, "sprite_396", 7, 6,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandThunder", "HandSpark", 0x9F8FE8,
                2.04f, 3.16f, 3.7f,
                "dodge", 2.3f, 3.4f),

            // 风驰电 · 风驰电·变招：风驰电之势化入变招，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_396_2", "风驰电·变招", "Gale Dash: Variation",
                "风驰电之势化入变招，借电光挪身换位；收势时余波不散。",
                TechniqueId.Melee, "sprite_396", 8, 6,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandThunder", "HandSpark", 0x9F8FE8,
                2.10f, 3.16f, 3.9f,
                "dodge", 2.4f, 5.0f),

            // 风驰电 · 风驰电·接应：风驰电之势化入接应，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_396_3", "风驰电·接应", "Gale Dash: Answer",
                "风驰电之势化入接应，借电光挪身换位；收势时余波不散。",
                TechniqueId.Hex, "sprite_396", 8, 6,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandThunder", "HandSpark", 0x9F8FE8,
                2.16f, 3.16f, 4.0f,
                "dodge", 2.6f, 6.6f),

            // 风驰电 · 风驰电·护身：风驰电之势化入护身，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_396_4", "风驰电·护身", "Gale Dash: Guard",
                "风驰电之势化入护身，借电光挪身换位；收势时余波不散。",
                TechniqueId.Boon, "sprite_396", 9, 6,
                AbilityCostKind.BodyHeat, 0.06f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandThunder", "HandSpark", 0x9F8FE8,
                2.22f, 3.16f, 4.2f,
                "dodge", 2.7f, 8.2f),

            // ==================== 磁悬电（Levitation Field · sprite_397）====================
            // 磁悬电 · 磁悬电·起手：磁悬电之势化入起手，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_397_1", "磁悬电·起手", "Levitation Field: Start",
                "磁悬电之势化入起手，借电光挪身换位；收势时余波不散。",
                TechniqueId.Ranged, "sprite_397", 7, 6,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandArc", "HandCage", 0x9F8FE8,
                2.04f, 3.26f, 3.7f,
                "dodge", 2.4f, 3.8f),

            // 磁悬电 · 磁悬电·变招：磁悬电之势化入变招，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_397_2", "磁悬电·变招", "Levitation Field: Variation",
                "磁悬电之势化入变招，借电光挪身换位；收势时余波不散。",
                TechniqueId.Melee, "sprite_397", 8, 6,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandArc", "HandCage", 0x9F8FE8,
                2.10f, 3.26f, 3.9f,
                "dodge", 2.5f, 5.4f),

            // 磁悬电 · 磁悬电·接应：磁悬电之势化入接应，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_397_3", "磁悬电·接应", "Levitation Field: Answer",
                "磁悬电之势化入接应，借电光挪身换位；收势时余波不散。",
                TechniqueId.Hex, "sprite_397", 8, 6,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandArc", "HandCage", 0x9F8FE8,
                2.16f, 3.26f, 4.0f,
                "dodge", 2.7f, 7.0f),

            // 磁悬电 · 磁悬电·护身：磁悬电之势化入护身，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_397_4", "磁悬电·护身", "Levitation Field: Guard",
                "磁悬电之势化入护身，借电光挪身换位；收势时余波不散。",
                TechniqueId.Boon, "sprite_397", 9, 6,
                AbilityCostKind.BodyHeat, 0.06f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandArc", "HandCage", 0x9F8FE8,
                2.22f, 3.26f, 4.2f,
                "dodge", 2.9f, 8.6f),

            // ==================== 劫灰电（Kalpa Remnant · sprite_398）====================
            // 劫灰电 · 劫灰电·起手：劫灰电之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_398_1", "劫灰电·起手", "Kalpa Remnant: Start",
                "劫灰电之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_398", 8, 6,
                AbilityCostKind.Lifespan, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandSpark", "HandCloud", 0x9F8FE8,
                2.04f, 3.36f, 3.7f,
                "stunned", 2.5f, 4.2f),

            // 劫灰电 · 劫灰电·变招：劫灰电之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_398_2", "劫灰电·变招", "Kalpa Remnant: Variation",
                "劫灰电之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_398", 9, 6,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandSpark", "HandCloud", 0x9F8FE8,
                2.10f, 3.36f, 3.9f,
                "stunned", 2.7f, 5.8f),

            // 劫灰电 · 劫灰电·接应：劫灰电之势化入接应，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_398_3", "劫灰电·接应", "Kalpa Remnant: Answer",
                "劫灰电之势化入接应，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_398", 9, 6,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandSpark", "HandCloud", 0x9F8FE8,
                2.16f, 3.36f, 4.0f,
                "stunned", 2.8f, 7.4f),

            // 劫灰电 · 劫灰电·护身：劫灰电之势化入护身，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_398_4", "劫灰电·护身", "Kalpa Remnant: Guard",
                "劫灰电之势化入护身，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_398", 10, 6,
                AbilityCostKind.Lifespan, 0.06f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandSpark", "HandCloud", 0x9F8FE8,
                2.22f, 3.36f, 4.2f,
                "dodge", 3.0f, 9.0f),

            // 劫灰电 · 劫灰电·归宗：劫灰电之势化入归宗，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_398_5", "劫灰电·归宗", "Kalpa Remnant: Finish",
                "劫灰电之势化入归宗，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_398", 10, 6,
                AbilityCostKind.Lifespan, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandSpark", "HandCloud", 0x9F8FE8,
                2.28f, 3.36f, 4.3f,
                "stunned", 3.1f, 10.6f),

            // ==================== 劫焰电（Kalpa Blaze · sprite_399）====================
            // 劫焰电 · 劫焰电·起手：劫焰电之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_399_1", "劫焰电·起手", "Kalpa Blaze: Start",
                "劫焰电之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_399", 8, 6,
                AbilityCostKind.Lifespan, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.04f, 3.46f, 3.7f,
                "stunned", 1.8f, 4.6f),

            // 劫焰电 · 劫焰电·变招：劫焰电之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_399_2", "劫焰电·变招", "Kalpa Blaze: Variation",
                "劫焰电之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_399", 9, 6,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.10f, 3.46f, 3.9f,
                "stunned", 1.9f, 6.2f),

            // 劫焰电 · 劫焰电·接应：劫焰电之势化入接应，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_399_3", "劫焰电·接应", "Kalpa Blaze: Answer",
                "劫焰电之势化入接应，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_399", 9, 6,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.16f, 3.46f, 4.0f,
                "stunned", 2.1f, 7.8f),

            // 劫焰电 · 劫焰电·护身：劫焰电之势化入护身，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_399_4", "劫焰电·护身", "Kalpa Blaze: Guard",
                "劫焰电之势化入护身，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_399", 10, 6,
                AbilityCostKind.Lifespan, 0.06f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.22f, 3.46f, 4.2f,
                "dodge", 2.2f, 9.4f),

            // 劫焰电 · 劫焰电·归宗：劫焰电之势化入归宗，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_399_5", "劫焰电·归宗", "Kalpa Blaze: Finish",
                "劫焰电之势化入归宗，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_399", 10, 6,
                AbilityCostKind.Lifespan, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.28f, 3.46f, 4.3f,
                "stunned", 2.4f, 11.0f),

            // ==================== 天渊电（Heaven Abyss · sprite_400）====================
            // 天渊电 · 天渊电·起手：天渊电之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_400_1", "天渊电·起手", "Heaven Abyss: Start",
                "天渊电之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_400", 8, 6,
                AbilityCostKind.Lifespan, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandCloud", "HandThunder", 0x9F8FE8,
                2.04f, 3.06f, 3.7f,
                "stunned", 1.9f, 3.0f),

            // 天渊电 · 天渊电·变招：天渊电之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_400_2", "天渊电·变招", "Heaven Abyss: Variation",
                "天渊电之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_400", 9, 6,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandCloud", "HandThunder", 0x9F8FE8,
                2.10f, 3.06f, 3.9f,
                "stunned", 2.1f, 4.6f),

            // 天渊电 · 天渊电·接应：天渊电之势化入接应，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_400_3", "天渊电·接应", "Heaven Abyss: Answer",
                "天渊电之势化入接应，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_400", 9, 6,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandCloud", "HandThunder", 0x9F8FE8,
                2.16f, 3.06f, 4.0f,
                "stunned", 2.2f, 6.2f),

            // 天渊电 · 天渊电·护身：天渊电之势化入护身，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_400_4", "天渊电·护身", "Heaven Abyss: Guard",
                "天渊电之势化入护身，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_400", 10, 6,
                AbilityCostKind.Lifespan, 0.06f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandCloud", "HandThunder", 0x9F8FE8,
                2.22f, 3.06f, 4.2f,
                "dodge", 2.4f, 7.8f),

            // 天渊电 · 天渊电·归宗：天渊电之势化入归宗，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_400_5", "天渊电·归宗", "Heaven Abyss: Finish",
                "天渊电之势化入归宗，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_400", 10, 6,
                AbilityCostKind.Lifespan, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandCloud", "HandThunder", 0x9F8FE8,
                2.28f, 3.06f, 4.3f,
                "stunned", 2.5f, 9.4f),

            // ==================== 渊门电（Gate of Depths · sprite_401）====================
            // 渊门电 · 渊门电·起手：渊门电之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_401_1", "渊门电·起手", "Gate of Depths: Start",
                "渊门电之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_401", 8, 6,
                AbilityCostKind.Lifespan, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandPillar", "HandArc", 0x9F8FE8,
                2.04f, 3.16f, 3.7f,
                "stunned", 2.0f, 3.4f),

            // 渊门电 · 渊门电·变招：渊门电之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_401_2", "渊门电·变招", "Gate of Depths: Variation",
                "渊门电之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_401", 9, 6,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandPillar", "HandArc", 0x9F8FE8,
                2.10f, 3.16f, 3.9f,
                "stunned", 2.2f, 5.0f),

            // 渊门电 · 渊门电·接应：渊门电之势化入接应，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_401_3", "渊门电·接应", "Gate of Depths: Answer",
                "渊门电之势化入接应，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_401", 9, 6,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandPillar", "HandArc", 0x9F8FE8,
                2.16f, 3.16f, 4.0f,
                "stunned", 2.3f, 6.6f),

            // 渊门电 · 渊门电·护身：渊门电之势化入护身，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_401_4", "渊门电·护身", "Gate of Depths: Guard",
                "渊门电之势化入护身，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_401", 10, 6,
                AbilityCostKind.Lifespan, 0.06f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandPillar", "HandArc", 0x9F8FE8,
                2.22f, 3.16f, 4.2f,
                "dodge", 2.5f, 8.2f),

            // 渊门电 · 渊门电·归宗：渊门电之势化入归宗，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_401_5", "渊门电·归宗", "Gate of Depths: Finish",
                "渊门电之势化入归宗，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_401", 10, 6,
                AbilityCostKind.Lifespan, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandPillar", "HandArc", 0x9F8FE8,
                2.28f, 3.16f, 4.3f,
                "stunned", 2.6f, 9.8f),

            // ==================== 冥河电（Styx Current · sprite_402）====================
            // 冥河电 · 冥河电·起手：冥河电之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_402_1", "冥河电·起手", "Styx Current: Start",
                "冥河电之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_402", 8, 6,
                AbilityCostKind.Lifespan, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandThunder", "HandSpark", 0x9F8FE8,
                2.04f, 3.26f, 3.7f,
                "stunned", 2.2f, 3.8f),

            // 冥河电 · 冥河电·变招：冥河电之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_402_2", "冥河电·变招", "Styx Current: Variation",
                "冥河电之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_402", 9, 6,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandThunder", "HandSpark", 0x9F8FE8,
                2.10f, 3.26f, 3.9f,
                "stunned", 2.3f, 5.4f),

            // 冥河电 · 冥河电·接应：冥河电之势化入接应，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_402_3", "冥河电·接应", "Styx Current: Answer",
                "冥河电之势化入接应，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_402", 9, 6,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandThunder", "HandSpark", 0x9F8FE8,
                2.16f, 3.26f, 4.0f,
                "stunned", 2.5f, 7.0f),

            // 冥河电 · 冥河电·护身：冥河电之势化入护身，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_402_4", "冥河电·护身", "Styx Current: Guard",
                "冥河电之势化入护身，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_402", 10, 6,
                AbilityCostKind.Lifespan, 0.06f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandThunder", "HandSpark", 0x9F8FE8,
                2.22f, 3.26f, 4.2f,
                "dodge", 2.6f, 8.6f),

            // 冥河电 · 冥河电·归宗：冥河电之势化入归宗，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_402_5", "冥河电·归宗", "Styx Current: Finish",
                "冥河电之势化入归宗，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_402", 10, 6,
                AbilityCostKind.Lifespan, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandThunder", "HandSpark", 0x9F8FE8,
                2.28f, 3.26f, 4.3f,
                "stunned", 2.8f, 10.2f),
        };
    }
}
