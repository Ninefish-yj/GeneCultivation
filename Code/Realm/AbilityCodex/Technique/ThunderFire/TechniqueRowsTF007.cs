namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 雷系全篇同源（291..417）/ 驭雷链（418..426）/ 驭火链（427..435）技巧行（第 7 批）：纯数据，由 tools/gen_thunder_fire_145.py 生成。
    /// </summary>
    internal static class TechniqueRowsTF007
    {
        internal static readonly TechniqueRow[] All =
        {
            // ==================== 忘川电（Forgetful Flow · sprite_403）====================
            // 忘川电 · 忘川电·起手：忘川电之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_403_1", "忘川电·起手", "Forgetful Flow: Start",
                "忘川电之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_403", 8, 6,
                AbilityCostKind.Lifespan, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandArc", "HandCage", 0x9F8FE8,
                2.04f, 3.36f, 3.7f,
                "stunned", 2.3f, 4.2f),

            // 忘川电 · 忘川电·变招：忘川电之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_403_2", "忘川电·变招", "Forgetful Flow: Variation",
                "忘川电之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_403", 9, 6,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandArc", "HandCage", 0x9F8FE8,
                2.10f, 3.36f, 3.9f,
                "stunned", 2.4f, 5.8f),

            // 忘川电 · 忘川电·接应：忘川电之势化入接应，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_403_3", "忘川电·接应", "Forgetful Flow: Answer",
                "忘川电之势化入接应，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_403", 9, 6,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandArc", "HandCage", 0x9F8FE8,
                2.16f, 3.36f, 4.0f,
                "stunned", 2.6f, 7.4f),

            // 忘川电 · 忘川电·护身：忘川电之势化入护身，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_403_4", "忘川电·护身", "Forgetful Flow: Guard",
                "忘川电之势化入护身，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_403", 10, 6,
                AbilityCostKind.Lifespan, 0.06f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandArc", "HandCage", 0x9F8FE8,
                2.22f, 3.36f, 4.2f,
                "dodge", 2.7f, 9.0f),

            // 忘川电 · 忘川电·归宗：忘川电之势化入归宗，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_403_5", "忘川电·归宗", "Forgetful Flow: Finish",
                "忘川电之势化入归宗，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_403", 10, 6,
                AbilityCostKind.Lifespan, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandArc", "HandCage", 0x9F8FE8,
                2.28f, 3.36f, 4.3f,
                "stunned", 2.9f, 10.6f),

            // ==================== 炉心电（Furnace Heart · sprite_404）====================
            // 炉心电 · 炉心电·起手：炉心电之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_404_1", "炉心电·起手", "Furnace Heart: Start",
                "炉心电之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_404", 8, 6,
                AbilityCostKind.Lifespan, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandSpark", "HandCloud", 0x9F8FE8,
                2.04f, 3.46f, 3.7f,
                "stunned", 2.4f, 4.6f),

            // 炉心电 · 炉心电·变招：炉心电之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_404_2", "炉心电·变招", "Furnace Heart: Variation",
                "炉心电之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_404", 9, 6,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandSpark", "HandCloud", 0x9F8FE8,
                2.10f, 3.46f, 3.9f,
                "stunned", 2.5f, 6.2f),

            // 炉心电 · 炉心电·接应：炉心电之势化入接应，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_404_3", "炉心电·接应", "Furnace Heart: Answer",
                "炉心电之势化入接应，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_404", 9, 6,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandSpark", "HandCloud", 0x9F8FE8,
                2.16f, 3.46f, 4.0f,
                "stunned", 2.7f, 7.8f),

            // 炉心电 · 炉心电·护身：炉心电之势化入护身，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_404_4", "炉心电·护身", "Furnace Heart: Guard",
                "炉心电之势化入护身，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_404", 10, 6,
                AbilityCostKind.Lifespan, 0.06f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandSpark", "HandCloud", 0x9F8FE8,
                2.22f, 3.46f, 4.2f,
                "dodge", 2.9f, 9.4f),

            // 炉心电 · 炉心电·归宗：炉心电之势化入归宗，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_404_5", "炉心电·归宗", "Furnace Heart: Finish",
                "炉心电之势化入归宗，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_404", 10, 6,
                AbilityCostKind.Lifespan, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandSpark", "HandCloud", 0x9F8FE8,
                2.28f, 3.46f, 4.3f,
                "stunned", 3.0f, 11.0f),

            // ==================== 炉鸣电（Furnace Peal · sprite_405）====================
            // 炉鸣电 · 炉鸣电·起手：炉鸣电之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_405_1", "炉鸣电·起手", "Furnace Peal: Start",
                "炉鸣电之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_405", 8, 6,
                AbilityCostKind.Lifespan, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.04f, 3.06f, 3.7f,
                "stunned", 2.5f, 3.0f),

            // 炉鸣电 · 炉鸣电·变招：炉鸣电之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_405_2", "炉鸣电·变招", "Furnace Peal: Variation",
                "炉鸣电之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_405", 9, 6,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.10f, 3.06f, 3.9f,
                "stunned", 2.7f, 4.6f),

            // 炉鸣电 · 炉鸣电·接应：炉鸣电之势化入接应，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_405_3", "炉鸣电·接应", "Furnace Peal: Answer",
                "炉鸣电之势化入接应，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_405", 9, 6,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.16f, 3.06f, 4.0f,
                "stunned", 2.8f, 6.2f),

            // 炉鸣电 · 炉鸣电·护身：炉鸣电之势化入护身，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_405_4", "炉鸣电·护身", "Furnace Peal: Guard",
                "炉鸣电之势化入护身，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_405", 10, 6,
                AbilityCostKind.Lifespan, 0.06f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.22f, 3.06f, 4.2f,
                "dodge", 3.0f, 7.8f),

            // 炉鸣电 · 炉鸣电·归宗：炉鸣电之势化入归宗，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_405_5", "炉鸣电·归宗", "Furnace Peal: Finish",
                "炉鸣电之势化入归宗，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_405", 10, 6,
                AbilityCostKind.Lifespan, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.28f, 3.06f, 4.3f,
                "stunned", 3.1f, 9.4f),

            // ==================== 余烬电（Lingering Ash · sprite_406）====================
            // 余烬电 · 余烬电·起手：余烬电之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_406_1", "余烬电·起手", "Lingering Ash: Start",
                "余烬电之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_406", 8, 6,
                AbilityCostKind.Lifespan, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandCloud", "HandThunder", 0x9F8FE8,
                2.04f, 3.16f, 3.7f,
                "stunned", 1.8f, 3.4f),

            // 余烬电 · 余烬电·变招：余烬电之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_406_2", "余烬电·变招", "Lingering Ash: Variation",
                "余烬电之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_406", 9, 6,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandCloud", "HandThunder", 0x9F8FE8,
                2.10f, 3.16f, 3.9f,
                "stunned", 1.9f, 5.0f),

            // 余烬电 · 余烬电·接应：余烬电之势化入接应，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_406_3", "余烬电·接应", "Lingering Ash: Answer",
                "余烬电之势化入接应，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_406", 9, 6,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandCloud", "HandThunder", 0x9F8FE8,
                2.16f, 3.16f, 4.0f,
                "stunned", 2.1f, 6.6f),

            // 余烬电 · 余烬电·护身：余烬电之势化入护身，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_406_4", "余烬电·护身", "Lingering Ash: Guard",
                "余烬电之势化入护身，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_406", 10, 6,
                AbilityCostKind.Lifespan, 0.06f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandCloud", "HandThunder", 0x9F8FE8,
                2.22f, 3.16f, 4.2f,
                "dodge", 2.2f, 8.2f),

            // 余烬电 · 余烬电·归宗：余烬电之势化入归宗，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_406_5", "余烬电·归宗", "Lingering Ash: Finish",
                "余烬电之势化入归宗，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_406", 10, 6,
                AbilityCostKind.Lifespan, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandCloud", "HandThunder", 0x9F8FE8,
                2.28f, 3.16f, 4.3f,
                "stunned", 2.4f, 9.8f),

            // ==================== 残雷（Remnant Thunder · sprite_407）====================
            // 残雷 · 残雷·起手：残雷之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_407_1", "残雷·起手", "Remnant Thunder: Start",
                "残雷之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_407", 8, 6,
                AbilityCostKind.Lifespan, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandPillar", "HandArc", 0x9F8FE8,
                2.04f, 3.26f, 3.7f,
                "stunned", 1.9f, 3.8f),

            // 残雷 · 残雷·变招：残雷之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_407_2", "残雷·变招", "Remnant Thunder: Variation",
                "残雷之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_407", 9, 6,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandPillar", "HandArc", 0x9F8FE8,
                2.10f, 3.26f, 3.9f,
                "stunned", 2.1f, 5.4f),

            // 残雷 · 残雷·接应：残雷之势化入接应，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_407_3", "残雷·接应", "Remnant Thunder: Answer",
                "残雷之势化入接应，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_407", 9, 6,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandPillar", "HandArc", 0x9F8FE8,
                2.16f, 3.26f, 4.0f,
                "stunned", 2.2f, 7.0f),

            // 残雷 · 残雷·护身：残雷之势化入护身，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_407_4", "残雷·护身", "Remnant Thunder: Guard",
                "残雷之势化入护身，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_407", 10, 6,
                AbilityCostKind.Lifespan, 0.06f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandPillar", "HandArc", 0x9F8FE8,
                2.22f, 3.26f, 4.2f,
                "dodge", 2.4f, 8.6f),

            // 残雷 · 残雷·归宗：残雷之势化入归宗，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_407_5", "残雷·归宗", "Remnant Thunder: Finish",
                "残雷之势化入归宗，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_407", 10, 6,
                AbilityCostKind.Lifespan, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandPillar", "HandArc", 0x9F8FE8,
                2.28f, 3.26f, 4.3f,
                "stunned", 2.5f, 10.2f),

            // ==================== 原电（Primordial Charge · sprite_408）====================
            // 原电 · 原电·起手：原电之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_408_1", "原电·起手", "Primordial Charge: Start",
                "原电之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_408", 9, 6,
                AbilityCostKind.Soul, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandThunder", "HandSpark", 0x9F8FE8,
                2.04f, 3.36f, 3.7f,
                "weakened", 2.0f, 4.2f),

            // 原电 · 原电·变招：原电之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_408_2", "原电·变招", "Primordial Charge: Variation",
                "原电之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_408", 10, 6,
                AbilityCostKind.Soul, 0.07f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandThunder", "HandSpark", 0x9F8FE8,
                2.10f, 3.36f, 3.9f,
                "weakened", 2.2f, 5.8f),

            // 原电 · 原电·接应：原电之势化入接应，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_408_3", "原电·接应", "Primordial Charge: Answer",
                "原电之势化入接应，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_408", 10, 6,
                AbilityCostKind.Soul, 0.08f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandThunder", "HandSpark", 0x9F8FE8,
                2.16f, 3.36f, 4.0f,
                "weakened", 2.3f, 7.4f),

            // 原电 · 原电·护身：原电之势化入护身，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_408_4", "原电·护身", "Primordial Charge: Guard",
                "原电之势化入护身，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_408", 11, 6,
                AbilityCostKind.Soul, 0.09f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandThunder", "HandSpark", 0x9F8FE8,
                2.22f, 3.36f, 4.2f,
                "dodge", 2.5f, 9.0f),

            // 原电 · 原电·归宗：原电之势化入归宗，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_408_5", "原电·归宗", "Primordial Charge: Finish",
                "原电之势化入归宗，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_408", 11, 6,
                AbilityCostKind.Soul, 0.10f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandThunder", "HandSpark", 0x9F8FE8,
                2.28f, 3.36f, 4.3f,
                "weakened", 2.6f, 10.6f),

            // ==================== 万川电（Ten Thousand Currents · sprite_409）====================
            // 万川电 · 万川电·起手：万川电之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_409_1", "万川电·起手", "Ten Thousand Currents: Start",
                "万川电之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_409", 9, 6,
                AbilityCostKind.Soul, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandArc", "HandCage", 0x9F8FE8,
                2.04f, 3.46f, 3.7f,
                "weakened", 2.2f, 4.6f),

            // 万川电 · 万川电·变招：万川电之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_409_2", "万川电·变招", "Ten Thousand Currents: Variation",
                "万川电之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_409", 10, 6,
                AbilityCostKind.Soul, 0.07f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandArc", "HandCage", 0x9F8FE8,
                2.10f, 3.46f, 3.9f,
                "weakened", 2.3f, 6.2f),

            // 万川电 · 万川电·接应：万川电之势化入接应，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_409_3", "万川电·接应", "Ten Thousand Currents: Answer",
                "万川电之势化入接应，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_409", 10, 6,
                AbilityCostKind.Soul, 0.08f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandArc", "HandCage", 0x9F8FE8,
                2.16f, 3.46f, 4.0f,
                "weakened", 2.5f, 7.8f),

            // 万川电 · 万川电·护身：万川电之势化入护身，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_409_4", "万川电·护身", "Ten Thousand Currents: Guard",
                "万川电之势化入护身，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_409", 11, 6,
                AbilityCostKind.Soul, 0.09f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandArc", "HandCage", 0x9F8FE8,
                2.22f, 3.46f, 4.2f,
                "dodge", 2.6f, 9.4f),

            // 万川电 · 万川电·归宗：万川电之势化入归宗，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_409_5", "万川电·归宗", "Ten Thousand Currents: Finish",
                "万川电之势化入归宗，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_409", 11, 6,
                AbilityCostKind.Soul, 0.10f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandArc", "HandCage", 0x9F8FE8,
                2.28f, 3.46f, 4.3f,
                "weakened", 2.8f, 11.0f),

            // ==================== 电祖（Ancestral Current · sprite_410）====================
            // 电祖 · 电祖·起手：电祖之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_410_1", "电祖·起手", "Ancestral Current: Start",
                "电祖之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_410", 9, 6,
                AbilityCostKind.Soul, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandSpark", "HandCloud", 0x9F8FE8,
                2.04f, 3.06f, 3.7f,
                "weakened", 2.3f, 3.0f),

            // 电祖 · 电祖·变招：电祖之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_410_2", "电祖·变招", "Ancestral Current: Variation",
                "电祖之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_410", 10, 6,
                AbilityCostKind.Soul, 0.07f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandSpark", "HandCloud", 0x9F8FE8,
                2.10f, 3.06f, 3.9f,
                "weakened", 2.4f, 4.6f),

            // 电祖 · 电祖·接应：电祖之势化入接应，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_410_3", "电祖·接应", "Ancestral Current: Answer",
                "电祖之势化入接应，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_410", 10, 6,
                AbilityCostKind.Soul, 0.08f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandSpark", "HandCloud", 0x9F8FE8,
                2.16f, 3.06f, 4.0f,
                "weakened", 2.6f, 6.2f),

            // 电祖 · 电祖·护身：电祖之势化入护身，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_410_4", "电祖·护身", "Ancestral Current: Guard",
                "电祖之势化入护身，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_410", 11, 6,
                AbilityCostKind.Soul, 0.09f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandSpark", "HandCloud", 0x9F8FE8,
                2.22f, 3.06f, 4.2f,
                "dodge", 2.7f, 7.8f),

            // 电祖 · 电祖·归宗：电祖之势化入归宗，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_410_5", "电祖·归宗", "Ancestral Current: Finish",
                "电祖之势化入归宗，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_410", 11, 6,
                AbilityCostKind.Soul, 0.10f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandSpark", "HandCloud", 0x9F8FE8,
                2.28f, 3.06f, 4.3f,
                "weakened", 2.9f, 9.4f),

            // ==================== 祖海（Ancestral Sea · sprite_411）====================
            // 祖海 · 祖海·起手：祖海之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_411_1", "祖海·起手", "Ancestral Sea: Start",
                "祖海之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_411", 9, 6,
                AbilityCostKind.Soul, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.04f, 3.16f, 3.7f,
                "weakened", 2.4f, 3.4f),

            // 祖海 · 祖海·变招：祖海之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_411_2", "祖海·变招", "Ancestral Sea: Variation",
                "祖海之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_411", 10, 6,
                AbilityCostKind.Soul, 0.07f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.10f, 3.16f, 3.9f,
                "weakened", 2.5f, 5.0f),

            // 祖海 · 祖海·接应：祖海之势化入接应，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_411_3", "祖海·接应", "Ancestral Sea: Answer",
                "祖海之势化入接应，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_411", 10, 6,
                AbilityCostKind.Soul, 0.08f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.16f, 3.16f, 4.0f,
                "weakened", 2.7f, 6.6f),

            // 祖海 · 祖海·护身：祖海之势化入护身，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_411_4", "祖海·护身", "Ancestral Sea: Guard",
                "祖海之势化入护身，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_411", 11, 6,
                AbilityCostKind.Soul, 0.09f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.22f, 3.16f, 4.2f,
                "dodge", 2.9f, 8.2f),

            // 祖海 · 祖海·归宗：祖海之势化入归宗，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_411_5", "祖海·归宗", "Ancestral Sea: Finish",
                "祖海之势化入归宗，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_411", 11, 6,
                AbilityCostKind.Soul, 0.10f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.28f, 3.16f, 4.3f,
                "weakened", 3.0f, 9.8f),

            // ==================== 太初（Primordial One · sprite_412）====================
            // 太初 · 太初·起手：太初之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_412_1", "太初·起手", "Primordial One: Start",
                "太初之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_412", 9, 6,
                AbilityCostKind.Soul, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandCloud", "HandThunder", 0x9F8FE8,
                2.04f, 3.26f, 3.7f,
                "weakened", 2.5f, 3.8f),

            // 太初 · 太初·变招：太初之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_412_2", "太初·变招", "Primordial One: Variation",
                "太初之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_412", 10, 6,
                AbilityCostKind.Soul, 0.07f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandCloud", "HandThunder", 0x9F8FE8,
                2.10f, 3.26f, 3.9f,
                "weakened", 2.7f, 5.4f),

            // 太初 · 太初·接应：太初之势化入接应，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_412_3", "太初·接应", "Primordial One: Answer",
                "太初之势化入接应，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_412", 10, 6,
                AbilityCostKind.Soul, 0.08f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandCloud", "HandThunder", 0x9F8FE8,
                2.16f, 3.26f, 4.0f,
                "weakened", 2.8f, 7.0f),

            // 太初 · 太初·护身：太初之势化入护身，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_412_4", "太初·护身", "Primordial One: Guard",
                "太初之势化入护身，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_412", 11, 6,
                AbilityCostKind.Soul, 0.09f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandCloud", "HandThunder", 0x9F8FE8,
                2.22f, 3.26f, 4.2f,
                "dodge", 3.0f, 8.6f),

            // 太初 · 太初·归宗：太初之势化入归宗，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_412_5", "太初·归宗", "Primordial One: Finish",
                "太初之势化入归宗，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_412", 11, 6,
                AbilityCostKind.Soul, 0.10f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandCloud", "HandThunder", 0x9F8FE8,
                2.28f, 3.26f, 4.3f,
                "weakened", 3.1f, 10.2f),

            // ==================== 无尽电（Endless Current · sprite_413）====================
            // 无尽电 · 无尽电·起手：无尽电之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_413_1", "无尽电·起手", "Endless Current: Start",
                "无尽电之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_413", 9, 6,
                AbilityCostKind.Soul, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandPillar", "HandArc", 0x9F8FE8,
                2.04f, 3.36f, 3.7f,
                "weakened", 1.8f, 4.2f),

            // 无尽电 · 无尽电·变招：无尽电之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_413_2", "无尽电·变招", "Endless Current: Variation",
                "无尽电之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_413", 10, 6,
                AbilityCostKind.Soul, 0.07f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandPillar", "HandArc", 0x9F8FE8,
                2.10f, 3.36f, 3.9f,
                "weakened", 1.9f, 5.8f),

            // 无尽电 · 无尽电·接应：无尽电之势化入接应，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_413_3", "无尽电·接应", "Endless Current: Answer",
                "无尽电之势化入接应，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_413", 10, 6,
                AbilityCostKind.Soul, 0.08f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandPillar", "HandArc", 0x9F8FE8,
                2.16f, 3.36f, 4.0f,
                "weakened", 2.1f, 7.4f),

            // 无尽电 · 无尽电·护身：无尽电之势化入护身，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_413_4", "无尽电·护身", "Endless Current: Guard",
                "无尽电之势化入护身，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_413", 11, 6,
                AbilityCostKind.Soul, 0.09f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandPillar", "HandArc", 0x9F8FE8,
                2.22f, 3.36f, 4.2f,
                "dodge", 2.2f, 9.0f),

            // 无尽电 · 无尽电·归宗：无尽电之势化入归宗，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_413_5", "无尽电·归宗", "Endless Current: Finish",
                "无尽电之势化入归宗，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_413", 11, 6,
                AbilityCostKind.Soul, 0.10f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandPillar", "HandArc", 0x9F8FE8,
                2.28f, 3.36f, 4.3f,
                "weakened", 2.4f, 10.6f),
        };
    }
}
