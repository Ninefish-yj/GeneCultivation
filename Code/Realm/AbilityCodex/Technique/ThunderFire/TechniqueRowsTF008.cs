namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 雷系全篇同源（291..417）/ 驭雷链（418..426）/ 驭火链（427..435）技巧行（第 8 批）：纯数据，由 tools/gen_thunder_fire_145.py 生成。
    /// </summary>
    internal static class TechniqueRowsTF008
    {
        internal static readonly TechniqueRow[] All =
        {
            // ==================== 天威电（Sky Majesty · sprite_414）====================
            // 天威电 · 天威电·起手：天威电之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_414_1", "天威电·起手", "Sky Majesty: Start",
                "天威电之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_414", 9, 6,
                AbilityCostKind.Soul, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandThunder", "HandSpark", 0x9F8FE8,
                2.04f, 3.46f, 3.7f,
                "weakened", 1.9f, 4.6f),

            // 天威电 · 天威电·变招：天威电之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_414_2", "天威电·变招", "Sky Majesty: Variation",
                "天威电之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_414", 10, 6,
                AbilityCostKind.Soul, 0.07f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandThunder", "HandSpark", 0x9F8FE8,
                2.10f, 3.46f, 3.9f,
                "weakened", 2.1f, 6.2f),

            // 天威电 · 天威电·接应：天威电之势化入接应，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_414_3", "天威电·接应", "Sky Majesty: Answer",
                "天威电之势化入接应，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_414", 10, 6,
                AbilityCostKind.Soul, 0.08f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandThunder", "HandSpark", 0x9F8FE8,
                2.16f, 3.46f, 4.0f,
                "weakened", 2.2f, 7.8f),

            // 天威电 · 天威电·护身：天威电之势化入护身，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_414_4", "天威电·护身", "Sky Majesty: Guard",
                "天威电之势化入护身，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_414", 11, 6,
                AbilityCostKind.Soul, 0.09f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandThunder", "HandSpark", 0x9F8FE8,
                2.22f, 3.46f, 4.2f,
                "dodge", 2.4f, 9.4f),

            // 天威电 · 天威电·归宗：天威电之势化入归宗，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_414_5", "天威电·归宗", "Sky Majesty: Finish",
                "天威电之势化入归宗，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_414", 11, 6,
                AbilityCostKind.Soul, 0.10f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandThunder", "HandSpark", 0x9F8FE8,
                2.28f, 3.46f, 4.3f,
                "weakened", 2.5f, 11.0f),

            // ==================== 蛰龙电（Slumbering Dragon · sprite_415）====================
            // 蛰龙电 · 蛰龙电·起手：蛰龙电之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_415_1", "蛰龙电·起手", "Slumbering Dragon: Start",
                "蛰龙电之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_415", 9, 6,
                AbilityCostKind.Soul, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandArc", "HandCage", 0x9F8FE8,
                2.04f, 3.06f, 3.7f,
                "weakened", 2.0f, 3.0f),

            // 蛰龙电 · 蛰龙电·变招：蛰龙电之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_415_2", "蛰龙电·变招", "Slumbering Dragon: Variation",
                "蛰龙电之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_415", 10, 6,
                AbilityCostKind.Soul, 0.07f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandArc", "HandCage", 0x9F8FE8,
                2.10f, 3.06f, 3.9f,
                "weakened", 2.2f, 4.6f),

            // 蛰龙电 · 蛰龙电·接应：蛰龙电之势化入接应，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_415_3", "蛰龙电·接应", "Slumbering Dragon: Answer",
                "蛰龙电之势化入接应，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_415", 10, 6,
                AbilityCostKind.Soul, 0.08f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandArc", "HandCage", 0x9F8FE8,
                2.16f, 3.06f, 4.0f,
                "weakened", 2.3f, 6.2f),

            // 蛰龙电 · 蛰龙电·护身：蛰龙电之势化入护身，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_415_4", "蛰龙电·护身", "Slumbering Dragon: Guard",
                "蛰龙电之势化入护身，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_415", 11, 6,
                AbilityCostKind.Soul, 0.09f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandArc", "HandCage", 0x9F8FE8,
                2.22f, 3.06f, 4.2f,
                "dodge", 2.5f, 7.8f),

            // 蛰龙电 · 蛰龙电·归宗：蛰龙电之势化入归宗，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_415_5", "蛰龙电·归宗", "Slumbering Dragon: Finish",
                "蛰龙电之势化入归宗，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_415", 11, 6,
                AbilityCostKind.Soul, 0.10f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandArc", "HandCage", 0x9F8FE8,
                2.28f, 3.06f, 4.3f,
                "weakened", 2.6f, 9.4f),

            // ==================== 灭世电（World Devastator · sprite_416）====================
            // 灭世电 · 灭世电·起手：灭世电之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_416_1", "灭世电·起手", "World Devastator: Start",
                "灭世电之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_416", 9, 6,
                AbilityCostKind.Soul, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandSpark", "HandCloud", 0x9F8FE8,
                2.04f, 3.16f, 3.7f,
                "weakened", 2.2f, 3.4f),

            // 灭世电 · 灭世电·变招：灭世电之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_416_2", "灭世电·变招", "World Devastator: Variation",
                "灭世电之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_416", 10, 6,
                AbilityCostKind.Soul, 0.07f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandSpark", "HandCloud", 0x9F8FE8,
                2.10f, 3.16f, 3.9f,
                "weakened", 2.3f, 5.0f),

            // 灭世电 · 灭世电·接应：灭世电之势化入接应，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_416_3", "灭世电·接应", "World Devastator: Answer",
                "灭世电之势化入接应，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_416", 10, 6,
                AbilityCostKind.Soul, 0.08f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandSpark", "HandCloud", 0x9F8FE8,
                2.16f, 3.16f, 4.0f,
                "weakened", 2.5f, 6.6f),

            // 灭世电 · 灭世电·护身：灭世电之势化入护身，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_416_4", "灭世电·护身", "World Devastator: Guard",
                "灭世电之势化入护身，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_416", 11, 6,
                AbilityCostKind.Soul, 0.09f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandSpark", "HandCloud", 0x9F8FE8,
                2.22f, 3.16f, 4.2f,
                "dodge", 2.6f, 8.2f),

            // 灭世电 · 灭世电·归宗：灭世电之势化入归宗，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_416_5", "灭世电·归宗", "World Devastator: Finish",
                "灭世电之势化入归宗，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_416", 11, 6,
                AbilityCostKind.Soul, 0.10f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandSpark", "HandCloud", 0x9F8FE8,
                2.28f, 3.16f, 4.3f,
                "weakened", 2.8f, 9.8f),

            // ==================== 末雷（Final Thunder · sprite_417）====================
            // 末雷 · 末雷·起手：末雷之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_417_1", "末雷·起手", "Final Thunder: Start",
                "末雷之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_417", 9, 6,
                AbilityCostKind.Soul, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.04f, 3.26f, 3.7f,
                "weakened", 2.3f, 3.8f),

            // 末雷 · 末雷·变招：末雷之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_417_2", "末雷·变招", "Final Thunder: Variation",
                "末雷之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_417", 10, 6,
                AbilityCostKind.Soul, 0.07f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.10f, 3.26f, 3.9f,
                "weakened", 2.4f, 5.4f),

            // 末雷 · 末雷·接应：末雷之势化入接应，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_417_3", "末雷·接应", "Final Thunder: Answer",
                "末雷之势化入接应，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_417", 10, 6,
                AbilityCostKind.Soul, 0.08f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.16f, 3.26f, 4.0f,
                "weakened", 2.6f, 7.0f),

            // 末雷 · 末雷·护身：末雷之势化入护身，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_417_4", "末雷·护身", "Final Thunder: Guard",
                "末雷之势化入护身，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_417", 11, 6,
                AbilityCostKind.Soul, 0.09f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.22f, 3.26f, 4.2f,
                "dodge", 2.7f, 8.6f),

            // 末雷 · 末雷·归宗：末雷之势化入归宗，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_417_5", "末雷·归宗", "Final Thunder: Finish",
                "末雷之势化入归宗，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_417", 11, 6,
                AbilityCostKind.Soul, 0.10f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.28f, 3.26f, 4.3f,
                "weakened", 2.9f, 10.2f),

            // ==================== 雷鞭（Thunder Whip · sprite_418）====================
            // 雷鞭 · 雷鞭·抽电：雷鞭之势化入抽电，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_418_1", "雷鞭·抽电", "Thunder Whip: Whip: Lash",
                "雷鞭之势化入抽电，先困其形再收其力；收势时余波不散。",
                TechniqueId.Ranged, "sprite_418", 1, 1,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Wave,
                "HandCloud", "HandThunder", 0x9F8FE8,
                0.94f, 2.06f, 1.6f,
                "slowness", 2.4f, 4.2f),

            // 雷鞭 · 雷鞭·缠腕：雷鞭之势化入缠腕，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_418_2", "雷鞭·缠腕", "Thunder Whip: Whip: Bind Wrist",
                "雷鞭之势化入缠腕，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_418", 2, 1,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Chain,
                "HandCloud", "HandThunder", 0x9F8FE8,
                1.00f, 2.06f, 1.8f,
                "weakened", 2.5f, 5.8f),

            // 雷鞭 · 雷鞭·连响：雷鞭之势化入连响，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_418_3", "雷鞭·连响", "Thunder Whip: Whip: Crack",
                "雷鞭之势化入连响，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_418", 2, 1,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandCloud", "HandThunder", 0x9F8FE8,
                1.06f, 2.06f, 1.9f,
                "stunned", 2.7f, 7.4f),

            // 雷鞭 · 雷鞭·回抽：雷鞭之势化入回抽，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_418_4", "雷鞭·回抽", "Thunder Whip: Whip: Backlash",
                "雷鞭之势化入回抽，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_418", 3, 1,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandCloud", "HandThunder", 0x9F8FE8,
                1.12f, 2.06f, 2.1f,
                "stunned", 2.9f, 9.0f),

            // 雷鞭 · 雷鞭·盘身护：雷鞭之势化入盘身护，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_418_5", "雷鞭·盘身护", "Thunder Whip: Whip: Coil Guard",
                "雷鞭之势化入盘身护，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_418", 4, 1,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandCloud", "HandThunder", 0x9F8FE8,
                1.18f, 2.06f, 2.2f,
                "dodge", 3.0f, 10.6f),

            // ==================== 雷蛇（Thunder Serpent · sprite_419）====================
            // 雷蛇 · 雷蛇·吐信：雷蛇之势化入吐信，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_419_1", "雷蛇·吐信", "Thunder Serpent: Serpent: Tongue Flick",
                "雷蛇之势化入吐信，先困其形再收其力；收势时余波不散。",
                TechniqueId.Ranged, "sprite_419", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Wave,
                "HandPillar", "HandArc", 0x9F8FE8,
                1.16f, 2.42f, 2.0f,
                "slowness", 2.5f, 4.6f),

            // 雷蛇 · 雷蛇·绕足：雷蛇之势化入绕足，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_419_2", "雷蛇·绕足", "Thunder Serpent: Serpent: Ankle Coil",
                "雷蛇之势化入绕足，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_419", 3, 2,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Chain,
                "HandPillar", "HandArc", 0x9F8FE8,
                1.22f, 2.42f, 2.2f,
                "weakened", 2.7f, 6.2f),

            // 雷蛇 · 雷蛇·环咬：雷蛇之势化入环咬，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_419_3", "雷蛇·环咬", "Thunder Serpent: Serpent: Ring Bite",
                "雷蛇之势化入环咬，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_419", 3, 2,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandPillar", "HandArc", 0x9F8FE8,
                1.28f, 2.42f, 2.3f,
                "stunned", 2.8f, 7.8f),

            // 雷蛇 · 雷蛇·蜕皮：雷蛇之势化入蜕皮，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_419_4", "雷蛇·蜕皮", "Thunder Serpent: Serpent: Shed Skin",
                "雷蛇之势化入蜕皮，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_419", 4, 2,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandPillar", "HandArc", 0x9F8FE8,
                1.34f, 2.42f, 2.5f,
                "stunned", 3.0f, 9.4f),

            // 雷蛇 · 雷蛇·缠颈：雷蛇之势化入缠颈，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_419_5", "雷蛇·缠颈", "Thunder Serpent: Serpent: Throat Coil",
                "雷蛇之势化入缠颈，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_419", 5, 2,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandPillar", "HandArc", 0x9F8FE8,
                1.40f, 2.42f, 2.6f,
                "dodge", 3.1f, 11.0f),

            // ==================== 雷蟒（Thunder Python · sprite_420）====================
            // 雷蟒 · 雷蟒·盘落：雷蟒之势化入盘落，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_420_1", "雷蟒·盘落", "Thunder Python: Python: Coil Drop",
                "雷蟒之势化入盘落，先困其形再收其力；收势时余波不散。",
                TechniqueId.Ranged, "sprite_420", 3, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Wave,
                "HandThunder", "HandSpark", 0x9F8FE8,
                1.38f, 2.28f, 2.5f,
                "slowness", 1.8f, 3.0f),

            // 雷蟒 · 雷蟒·绞缠：雷蟒之势化入绞缠，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_420_2", "雷蟒·绞缠", "Thunder Python: Python: Constrict",
                "雷蟒之势化入绞缠，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_420", 4, 3,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Chain,
                "HandThunder", "HandSpark", 0x9F8FE8,
                1.44f, 2.28f, 2.6f,
                "weakened", 1.9f, 4.6f),

            // 雷蟒 · 雷蟒·吞电：雷蟒之势化入吞电，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_420_3", "雷蟒·吞电", "Thunder Python: Python: Swallow Charge",
                "雷蟒之势化入吞电，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_420", 4, 3,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandThunder", "HandSpark", 0x9F8FE8,
                1.50f, 2.28f, 2.8f,
                "stunned", 2.1f, 6.2f),

            // 雷蟒 · 雷蟒·潜行：雷蟒之势化入潜行，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_420_4", "雷蟒·潜行", "Thunder Python: Python: Slither Under",
                "雷蟒之势化入潜行，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_420", 5, 3,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandThunder", "HandSpark", 0x9F8FE8,
                1.56f, 2.28f, 2.9f,
                "stunned", 2.2f, 7.8f),

            // 雷蟒 · 雷蟒·盘牢：雷蟒之势化入盘牢，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_420_5", "雷蟒·盘牢", "Thunder Python: Python: Coil Prison",
                "雷蟒之势化入盘牢，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_420", 6, 3,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandThunder", "HandSpark", 0x9F8FE8,
                1.62f, 2.28f, 3.1f,
                "dodge", 2.4f, 9.4f),

            // ==================== 雷蛟（Thunder Jiao · sprite_421）====================
            // 雷蛟 · 雷蛟·出水：雷蛟之势化入出水，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_421_1", "雷蛟·出水", "Thunder Jiao: Jiao: Rise",
                "雷蛟之势化入出水，先困其形再收其力；收势时余波不散。",
                TechniqueId.Ranged, "sprite_421", 4, 4,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Wave,
                "HandArc", "HandCage", 0x9F8FE8,
                1.60f, 2.64f, 2.9f,
                "slowness", 1.9f, 3.4f),

            // 雷蛟 · 雷蛟·扑爪：雷蛟之势化入扑爪，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_421_2", "雷蛟·扑爪", "Thunder Jiao: Jiao: Claw Dive",
                "雷蛟之势化入扑爪，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_421", 5, 4,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Chain,
                "HandArc", "HandCage", 0x9F8FE8,
                1.66f, 2.64f, 3.0f,
                "weakened", 2.1f, 5.0f),

            // 雷蛟 · 雷蛟·盘云：雷蛟之势化入盘云，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_421_3", "雷蛟·盘云", "Thunder Jiao: Jiao: Coil Cloud",
                "雷蛟之势化入盘云，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_421", 5, 4,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandArc", "HandCage", 0x9F8FE8,
                1.72f, 2.64f, 3.2f,
                "stunned", 2.2f, 6.6f),

            // 雷蛟 · 雷蛟·摆尾：雷蛟之势化入摆尾，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_421_4", "雷蛟·摆尾", "Thunder Jiao: Jiao: Tail Sweep",
                "雷蛟之势化入摆尾，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_421", 6, 4,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandArc", "HandCage", 0x9F8FE8,
                1.78f, 2.64f, 3.3f,
                "stunned", 2.4f, 8.2f),

            // 雷蛟 · 雷蛟·翻江：雷蛟之势化入翻江，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_421_5", "雷蛟·翻江", "Thunder Jiao: Jiao: River Overturn",
                "雷蛟之势化入翻江，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_421", 7, 4,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandArc", "HandCage", 0x9F8FE8,
                1.84f, 2.64f, 3.5f,
                "dodge", 2.5f, 9.8f),

            // ==================== 雷轮（Thunder Wheel · sprite_422）====================
            // 雷轮 · 雷轮·转缘：雷轮之势化入转缘，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_422_1", "雷轮·转缘", "Thunder Wheel: Wheel: Spinning Rim",
                "雷轮之势化入转缘，先困其形再收其力；收势时余波不散。",
                TechniqueId.Ranged, "sprite_422", 5, 5,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Wave,
                "HandSpark", "HandCloud", 0x9F8FE8,
                1.82f, 3.00f, 3.3f,
                "slowness", 2.0f, 3.8f),

            // 雷轮 · 雷轮·磨身：雷轮之势化入磨身，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_422_2", "雷轮·磨身", "Thunder Wheel: Wheel: Grinding Guard",
                "雷轮之势化入磨身，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_422", 6, 5,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Chain,
                "HandSpark", "HandCloud", 0x9F8FE8,
                1.88f, 3.00f, 3.4f,
                "weakened", 2.2f, 5.4f),

            // 雷轮 · 雷轮·截腕：雷轮之势化入截腕，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_422_3", "雷轮·截腕", "Thunder Wheel: Wheel: Rim Snare",
                "雷轮之势化入截腕，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_422", 6, 5,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandSpark", "HandCloud", 0x9F8FE8,
                1.94f, 3.00f, 3.6f,
                "stunned", 2.3f, 7.0f),

            // 雷轮 · 雷轮·甩珠：雷轮之势化入甩珠，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_422_4", "雷轮·甩珠", "Thunder Wheel: Wheel: Bead Barrage",
                "雷轮之势化入甩珠，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_422", 7, 5,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandSpark", "HandCloud", 0x9F8FE8,
                2.00f, 3.00f, 3.8f,
                "stunned", 2.5f, 8.6f),

            // 雷轮 · 雷轮·回轮：雷轮之势化入回轮，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_422_5", "雷轮·回轮", "Thunder Wheel: Wheel: Reverse Wheel",
                "雷轮之势化入回轮，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_422", 8, 5,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandSpark", "HandCloud", 0x9F8FE8,
                2.06f, 3.00f, 3.9f,
                "dodge", 2.6f, 10.2f),

            // ==================== 雷翼（Thunder Wing · sprite_423）====================
            // 雷翼 · 雷翼·初振：雷翼之势化入初振，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_423_1", "雷翼·初振", "Thunder Wing: Wing: First Beat",
                "雷翼之势化入初振，先困其形再收其力；收势时余波不散。",
                TechniqueId.Ranged, "sprite_423", 6, 6,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Wave,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.04f, 3.36f, 3.7f,
                "slowness", 2.2f, 4.2f),

            // 雷翼 · 雷翼·翔空：雷翼之势化入翔空，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_423_2", "雷翼·翔空", "Thunder Wing: Wing: Glide",
                "雷翼之势化入翔空，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_423", 7, 6,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Chain,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.10f, 3.36f, 3.9f,
                "weakened", 2.3f, 5.8f),

            // 雷翼 · 雷翼·落羽：雷翼之势化入落羽，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_423_3", "雷翼·落羽", "Thunder Wing: Wing: Falling Feathers",
                "雷翼之势化入落羽，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_423", 7, 6,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.16f, 3.36f, 4.0f,
                "stunned", 2.5f, 7.4f),

            // 雷翼 · 雷翼·垂翼护：雷翼之势化入垂翼护，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_423_4", "雷翼·垂翼护", "Thunder Wing: Wing: Folded Guard",
                "雷翼之势化入垂翼护，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_423", 8, 6,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.22f, 3.36f, 4.2f,
                "stunned", 2.6f, 9.0f),

            // 雷翼 · 雷翼·翼斩：雷翼之势化入翼斩，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_423_5", "雷翼·翼斩", "Thunder Wing: Wing: Wing Cleave",
                "雷翼之势化入翼斩，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_423", 9, 6,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.28f, 3.36f, 4.3f,
                "dodge", 2.8f, 10.6f),

            // ==================== 雷幕（Thunder Curtain · sprite_424）====================
            // 雷幕 · 雷幕·垂帘：雷幕之势化入垂帘，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_424_1", "雷幕·垂帘", "Thunder Curtain: Curtain: Hanging Veil",
                "雷幕之势化入垂帘，先困其形再收其力；收势时余波不散。",
                TechniqueId.Ranged, "sprite_424", 7, 6,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Wave,
                "HandCloud", "HandThunder", 0x9F8FE8,
                2.04f, 3.46f, 3.7f,
                "slowness", 2.3f, 4.6f),

            // 雷幕 · 雷幕·障目：雷幕之势化入障目，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_424_2", "雷幕·障目", "Thunder Curtain: Curtain: Blinding Veil",
                "雷幕之势化入障目，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_424", 8, 6,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Chain,
                "HandCloud", "HandThunder", 0x9F8FE8,
                2.10f, 3.46f, 3.9f,
                "weakened", 2.4f, 6.2f),

            // 雷幕 · 雷幕·隔影：雷幕之势化入隔影，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_424_3", "雷幕·隔影", "Thunder Curtain: Curtain: Shroud Screen",
                "雷幕之势化入隔影，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_424", 8, 6,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandCloud", "HandThunder", 0x9F8FE8,
                2.16f, 3.46f, 4.0f,
                "stunned", 2.6f, 7.8f),

            // 雷幕 · 雷幕·叠帘：雷幕之势化入叠帘，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_424_4", "雷幕·叠帘", "Thunder Curtain: Curtain: Layered Falls",
                "雷幕之势化入叠帘，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_424", 9, 6,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandCloud", "HandThunder", 0x9F8FE8,
                2.22f, 3.46f, 4.2f,
                "stunned", 2.7f, 9.4f),

            // 雷幕 · 雷幕·合幕：雷幕之势化入合幕，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_424_5", "雷幕·合幕", "Thunder Curtain: Curtain: Close the Veil",
                "雷幕之势化入合幕，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_424", 10, 6,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandCloud", "HandThunder", 0x9F8FE8,
                2.28f, 3.46f, 4.3f,
                "dodge", 2.9f, 11.0f),
        };
    }
}
