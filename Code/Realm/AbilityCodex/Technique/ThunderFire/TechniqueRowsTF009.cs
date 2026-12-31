namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 雷系全篇同源（291..417）/ 驭雷链（418..426）/ 驭火链（427..435）技巧行（第 9 批）：纯数据，由 tools/gen_thunder_fire_145.py 生成。
    /// </summary>
    internal static class TechniqueRowsTF009
    {
        internal static readonly TechniqueRow[] All =
        {
            // ==================== 雷牢（Thunder Prison · sprite_425）====================
            // 雷牢 · 雷牢·合围：雷牢之势化入合围，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_425_1", "雷牢·合围", "Thunder Prison: Prison: Encircle",
                "雷牢之势化入合围，先困其形再收其力；收势时余波不散。",
                TechniqueId.Ranged, "sprite_425", 8, 6,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Wave,
                "HandPillar", "HandArc", 0x9F8FE8,
                2.04f, 3.06f, 3.7f,
                "slowness", 2.4f, 3.0f),

            // 雷牢 · 雷牢·锁脉：雷牢之势化入锁脉，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_425_2", "雷牢·锁脉", "Thunder Prison: Prison: Seal Meridian",
                "雷牢之势化入锁脉，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_425", 9, 6,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Chain,
                "HandPillar", "HandArc", 0x9F8FE8,
                2.10f, 3.06f, 3.9f,
                "weakened", 2.5f, 4.6f),

            // 雷牢 · 雷牢·夺雷：雷牢之势化入夺雷，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_425_3", "雷牢·夺雷", "Thunder Prison: Prison: Siphon",
                "雷牢之势化入夺雷，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_425", 9, 6,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandPillar", "HandArc", 0x9F8FE8,
                2.16f, 3.06f, 4.0f,
                "stunned", 2.7f, 6.2f),

            // 雷牢 · 雷牢·麻痹：雷牢之势化入麻痹，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_425_4", "雷牢·麻痹", "Thunder Prison: Prison: Numb",
                "雷牢之势化入麻痹，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_425", 10, 6,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandPillar", "HandArc", 0x9F8FE8,
                2.22f, 3.06f, 4.2f,
                "stunned", 2.9f, 7.8f),

            // 雷牢 · 雷牢·封渊：雷牢之势化入封渊，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_425_5", "雷牢·封渊", "Thunder Prison: Prison: Abyss Seal",
                "雷牢之势化入封渊，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_425", 11, 6,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandPillar", "HandArc", 0x9F8FE8,
                2.28f, 3.06f, 4.3f,
                "dodge", 3.0f, 9.4f),

            // ==================== 万雷听令（All Thunders Obey · sprite_426）====================
            // 万雷听令 · 万雷听令·百雷来朝：万雷听令之势化入百雷来朝，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_426_1", "万雷听令·百雷来朝", "All Thunders Obey: All Thunders: Hundred Bolts Pay Court",
                "万雷听令之势化入百雷来朝，先困其形再收其力；收势时余波不散。",
                TechniqueId.Ranged, "sprite_426", 9, 6,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Wave,
                "HandThunder", "HandSpark", 0x9F8FE8,
                2.04f, 3.16f, 3.7f,
                "slowness", 2.5f, 3.4f),

            // 万雷听令 · 万雷听令·雷军成阵：万雷听令之势化入雷军成阵，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_426_2", "万雷听令·雷军成阵", "All Thunders Obey: All Thunders: Host of Thunders",
                "万雷听令之势化入雷军成阵，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_426", 10, 6,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Chain,
                "HandThunder", "HandSpark", 0x9F8FE8,
                2.10f, 3.16f, 3.9f,
                "weakened", 2.7f, 5.0f),

            // 万雷听令 · 万雷听令·万雷回卷：万雷听令之势化入万雷回卷，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_426_3", "万雷听令·万雷回卷", "All Thunders Obey: All Thunders: Bolts Roll Back",
                "万雷听令之势化入万雷回卷，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_426", 10, 6,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandThunder", "HandSpark", 0x9F8FE8,
                2.16f, 3.16f, 4.0f,
                "stunned", 2.8f, 6.6f),

            // 万雷听令 · 万雷听令·御雷当身：万雷听令之势化入御雷当身，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_426_4", "万雷听令·御雷当身", "All Thunders Obey: All Thunders: Thunder as Armor",
                "万雷听令之势化入御雷当身，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_426", 11, 6,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandThunder", "HandSpark", 0x9F8FE8,
                2.22f, 3.16f, 4.2f,
                "stunned", 3.0f, 8.2f),

            // 万雷听令 · 万雷听令·雷霆落定：万雷听令之势化入雷霆落定，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_426_5", "万雷听令·雷霆落定", "All Thunders Obey: All Thunders: Thunder Settles",
                "万雷听令之势化入雷霆落定，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_426", 12, 6,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandThunder", "HandSpark", 0x9F8FE8,
                2.28f, 3.16f, 4.3f,
                "dodge", 3.1f, 9.8f),

            // ==================== 火鞭（Fire Whip · sprite_427）====================
            // 火鞭 · 火鞭·抽焰：火鞭之势化入抽焰，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_427_1", "火鞭·抽焰", "Fire Whip: Whip: Lash",
                "火鞭之势化入抽焰，先困其形再收其力；收势时余波不散。",
                TechniqueId.Ranged, "sprite_427", 1, 1,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Wave,
                "DetailedFireVortex", "AtomBeam", 0xFF6A2B,
                0.94f, 1.96f, 1.6f,
                "slowness", 1.8f, 3.8f),

            // 火鞭 · 火鞭·缠腕：火鞭之势化入缠腕，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_427_2", "火鞭·缠腕", "Fire Whip: Whip: Bind Wrist",
                "火鞭之势化入缠腕，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_427", 2, 1,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Chain,
                "DetailedFireVortex", "AtomBeam", 0xFF8C42,
                1.00f, 1.96f, 1.8f,
                "weakened", 1.9f, 5.4f),

            // 火鞭 · 火鞭·连响：火鞭之势化入连响，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_427_3", "火鞭·连响", "Fire Whip: Whip: Crack",
                "火鞭之势化入连响，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_427", 2, 1,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "DetailedFireVortex", "AtomBeam", 0xE85A1A,
                1.06f, 1.96f, 1.9f,
                "stunned", 2.1f, 7.0f),

            // 火鞭 · 火鞭·回抽：火鞭之势化入回抽，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_427_4", "火鞭·回抽", "Fire Whip: Whip: Backlash",
                "火鞭之势化入回抽，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_427", 3, 1,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "DetailedFireVortex", "AtomBeam", 0xFF7A33,
                1.12f, 1.96f, 2.1f,
                "stunned", 2.2f, 8.6f),

            // 火鞭 · 火鞭·盘身护：火鞭之势化入盘身护，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_427_5", "火鞭·盘身护", "Fire Whip: Whip: Coil Guard",
                "火鞭之势化入盘身护，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_427", 4, 1,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "DetailedFireVortex", "AtomBeam", 0xFFA24D,
                1.18f, 1.96f, 2.2f,
                "dodge", 2.4f, 10.2f),

            // ==================== 焰蛇（Flame Serpent · sprite_428）====================
            // 焰蛇 · 焰蛇·吐信：焰蛇之势化入吐信，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_428_1", "焰蛇·吐信", "Flame Serpent: Serpent: Tongue Flick",
                "焰蛇之势化入吐信，先困其形再收其力；收势时余波不散。",
                TechniqueId.Ranged, "sprite_428", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Wave,
                "HandAsh", "RuneRing", 0xFF6A2B,
                1.16f, 2.32f, 2.0f,
                "slowness", 1.9f, 4.2f),

            // 焰蛇 · 焰蛇·绕足：焰蛇之势化入绕足，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_428_2", "焰蛇·绕足", "Flame Serpent: Serpent: Ankle Coil",
                "焰蛇之势化入绕足，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_428", 3, 2,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Chain,
                "HandAsh", "RuneRing", 0xFF8C42,
                1.22f, 2.32f, 2.2f,
                "weakened", 2.1f, 5.8f),

            // 焰蛇 · 焰蛇·环咬：焰蛇之势化入环咬，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_428_3", "焰蛇·环咬", "Flame Serpent: Serpent: Ring Bite",
                "焰蛇之势化入环咬，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_428", 3, 2,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandAsh", "RuneRing", 0xE85A1A,
                1.28f, 2.32f, 2.3f,
                "stunned", 2.2f, 7.4f),

            // 焰蛇 · 焰蛇·蜕皮：焰蛇之势化入蜕皮，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_428_4", "焰蛇·蜕皮", "Flame Serpent: Serpent: Shed Skin",
                "焰蛇之势化入蜕皮，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_428", 4, 2,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandAsh", "RuneRing", 0xFF7A33,
                1.34f, 2.32f, 2.5f,
                "stunned", 2.4f, 9.0f),

            // 焰蛇 · 焰蛇·缠颈：焰蛇之势化入缠颈，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_428_5", "焰蛇·缠颈", "Flame Serpent: Serpent: Throat Coil",
                "焰蛇之势化入缠颈，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_428", 5, 2,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandAsh", "RuneRing", 0xFFA24D,
                1.40f, 2.32f, 2.6f,
                "dodge", 2.5f, 10.6f),

            // ==================== 焚蟒（Inferno Python · sprite_429）====================
            // 焚蟒 · 焚蟒·盘落：焚蟒之势化入盘落，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_429_1", "焚蟒·盘落", "Inferno Python: Python: Coil Drop",
                "焚蟒之势化入盘落，先困其形再收其力；收势时余波不散。",
                TechniqueId.Ranged, "sprite_429", 3, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Wave,
                "AtomBeam", "HandRuneGlow", 0xFF6A2B,
                1.38f, 2.68f, 2.5f,
                "slowness", 2.0f, 4.6f),

            // 焚蟒 · 焚蟒·绞缠：焚蟒之势化入绞缠，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_429_2", "焚蟒·绞缠", "Inferno Python: Python: Constrict",
                "焚蟒之势化入绞缠，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_429", 4, 3,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Chain,
                "AtomBeam", "HandRuneGlow", 0xFF8C42,
                1.44f, 2.68f, 2.6f,
                "weakened", 2.2f, 6.2f),

            // 焚蟒 · 焚蟒·吞焰：焚蟒之势化入吞焰，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_429_3", "焚蟒·吞焰", "Inferno Python: Python: Swallow Flame",
                "焚蟒之势化入吞焰，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_429", 4, 3,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "AtomBeam", "HandRuneGlow", 0xE85A1A,
                1.50f, 2.68f, 2.8f,
                "stunned", 2.3f, 7.8f),

            // 焚蟒 · 焚蟒·潜行：焚蟒之势化入潜行，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_429_4", "焚蟒·潜行", "Inferno Python: Python: Slither Under",
                "焚蟒之势化入潜行，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_429", 5, 3,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "AtomBeam", "HandRuneGlow", 0xFF7A33,
                1.56f, 2.68f, 2.9f,
                "stunned", 2.5f, 9.4f),

            // 焚蟒 · 焚蟒·盘牢：焚蟒之势化入盘牢，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_429_5", "焚蟒·盘牢", "Inferno Python: Python: Coil Prison",
                "焚蟒之势化入盘牢，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_429", 6, 3,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "AtomBeam", "HandRuneGlow", 0xFFA24D,
                1.62f, 2.68f, 3.1f,
                "dodge", 2.6f, 11.0f),

            // ==================== 炎蛟（Blaze Jiao · sprite_430）====================
            // 炎蛟 · 炎蛟·出水：炎蛟之势化入出水，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_430_1", "炎蛟·出水", "Blaze Jiao: Jiao: Rise",
                "炎蛟之势化入出水，先困其形再收其力；收势时余波不散。",
                TechniqueId.Ranged, "sprite_430", 4, 4,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Wave,
                "RuneRing", "HandEmber", 0xFF6A2B,
                1.60f, 2.54f, 2.9f,
                "slowness", 2.2f, 3.0f),

            // 炎蛟 · 炎蛟·扑爪：炎蛟之势化入扑爪，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_430_2", "炎蛟·扑爪", "Blaze Jiao: Jiao: Claw Dive",
                "炎蛟之势化入扑爪，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_430", 5, 4,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Chain,
                "RuneRing", "HandEmber", 0xFF8C42,
                1.66f, 2.54f, 3.0f,
                "weakened", 2.3f, 4.6f),

            // 炎蛟 · 炎蛟·盘云：炎蛟之势化入盘云，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_430_3", "炎蛟·盘云", "Blaze Jiao: Jiao: Coil Cloud",
                "炎蛟之势化入盘云，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_430", 5, 4,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "RuneRing", "HandEmber", 0xE85A1A,
                1.72f, 2.54f, 3.2f,
                "stunned", 2.5f, 6.2f),

            // 炎蛟 · 炎蛟·摆尾：炎蛟之势化入摆尾，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_430_4", "炎蛟·摆尾", "Blaze Jiao: Jiao: Tail Sweep",
                "炎蛟之势化入摆尾，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_430", 6, 4,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "RuneRing", "HandEmber", 0xFF7A33,
                1.78f, 2.54f, 3.3f,
                "stunned", 2.6f, 7.8f),

            // 炎蛟 · 炎蛟·翻江：炎蛟之势化入翻江，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_430_5", "炎蛟·翻江", "Blaze Jiao: Jiao: River Overturn",
                "炎蛟之势化入翻江，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_430", 7, 4,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "RuneRing", "HandEmber", 0xFFA24D,
                1.84f, 2.54f, 3.5f,
                "dodge", 2.8f, 9.4f),

            // ==================== 火轮（Fire Wheel · sprite_431）====================
            // 火轮 · 火轮·转缘：火轮之势化入转缘，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_431_1", "火轮·转缘", "Fire Wheel: Wheel: Spinning Rim",
                "火轮之势化入转缘，先困其形再收其力；收势时余波不散。",
                TechniqueId.Ranged, "sprite_431", 5, 5,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Wave,
                "HandRuneGlow", "HandScorch", 0xFF6A2B,
                1.82f, 2.90f, 3.3f,
                "slowness", 2.3f, 3.4f),

            // 火轮 · 火轮·磨身：火轮之势化入磨身，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_431_2", "火轮·磨身", "Fire Wheel: Wheel: Grinding Guard",
                "火轮之势化入磨身，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_431", 6, 5,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Chain,
                "HandRuneGlow", "HandScorch", 0xFF8C42,
                1.88f, 2.90f, 3.4f,
                "weakened", 2.4f, 5.0f),

            // 火轮 · 火轮·截腕：火轮之势化入截腕，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_431_3", "火轮·截腕", "Fire Wheel: Wheel: Rim Snare",
                "火轮之势化入截腕，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_431", 6, 5,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandRuneGlow", "HandScorch", 0xE85A1A,
                1.94f, 2.90f, 3.6f,
                "stunned", 2.6f, 6.6f),

            // 火轮 · 火轮·甩珠：火轮之势化入甩珠，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_431_4", "火轮·甩珠", "Fire Wheel: Wheel: Bead Barrage",
                "火轮之势化入甩珠，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_431", 7, 5,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandRuneGlow", "HandScorch", 0xFF7A33,
                2.00f, 2.90f, 3.8f,
                "stunned", 2.7f, 8.2f),

            // 火轮 · 火轮·回轮：火轮之势化入回轮，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_431_5", "火轮·回轮", "Fire Wheel: Wheel: Reverse Wheel",
                "火轮之势化入回轮，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_431", 8, 5,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandScorch", 0xFFA24D,
                2.06f, 2.90f, 3.9f,
                "dodge", 2.9f, 9.8f),

            // ==================== 焰翼（Flame Wing · sprite_432）====================
            // 焰翼 · 焰翼·初振：焰翼之势化入初振，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_432_1", "焰翼·初振", "Flame Wing: Wing: First Beat",
                "焰翼之势化入初振，先困其形再收其力；收势时余波不散。",
                TechniqueId.Ranged, "sprite_432", 6, 6,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Wave,
                "HandEmber", "HandEmbersFloat", 0xFF6A2B,
                2.04f, 3.26f, 3.7f,
                "slowness", 2.4f, 3.8f),

            // 焰翼 · 焰翼·翔空：焰翼之势化入翔空，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_432_2", "焰翼·翔空", "Flame Wing: Wing: Glide",
                "焰翼之势化入翔空，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_432", 7, 6,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Chain,
                "HandEmber", "HandEmbersFloat", 0xFF8C42,
                2.10f, 3.26f, 3.9f,
                "weakened", 2.5f, 5.4f),

            // 焰翼 · 焰翼·落羽：焰翼之势化入落羽，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_432_3", "焰翼·落羽", "Flame Wing: Wing: Falling Feathers",
                "焰翼之势化入落羽，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_432", 7, 6,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandEmber", "HandEmbersFloat", 0xE85A1A,
                2.16f, 3.26f, 4.0f,
                "stunned", 2.7f, 7.0f),

            // 焰翼 · 焰翼·垂翼护：焰翼之势化入垂翼护，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_432_4", "焰翼·垂翼护", "Flame Wing: Wing: Folded Guard",
                "焰翼之势化入垂翼护，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_432", 8, 6,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandEmber", "HandEmbersFloat", 0xFF7A33,
                2.22f, 3.26f, 4.2f,
                "stunned", 2.9f, 8.6f),

            // 焰翼 · 焰翼·翼斩：焰翼之势化入翼斩，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_432_5", "焰翼·翼斩", "Flame Wing: Wing: Wing Cleave",
                "焰翼之势化入翼斩，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_432", 9, 6,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandEmber", "HandEmbersFloat", 0xFFA24D,
                2.28f, 3.26f, 4.3f,
                "dodge", 3.0f, 10.2f),

            // ==================== 炎幕（Inferno Veil · sprite_433）====================
            // 炎幕 · 炎幕·垂帘：炎幕之势化入垂帘，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_433_1", "炎幕·垂帘", "Inferno Veil: Veil: Hanging Veil",
                "炎幕之势化入垂帘，先困其形再收其力；收势时余波不散。",
                TechniqueId.Ranged, "sprite_433", 7, 6,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Wave,
                "HandScorch", "DetailedFireVortex", 0xFF6A2B,
                2.04f, 3.36f, 3.7f,
                "slowness", 2.5f, 4.2f),

            // 炎幕 · 炎幕·障目：炎幕之势化入障目，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_433_2", "炎幕·障目", "Inferno Veil: Veil: Blinding Veil",
                "炎幕之势化入障目，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_433", 8, 6,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Chain,
                "HandScorch", "DetailedFireVortex", 0xFF8C42,
                2.10f, 3.36f, 3.9f,
                "weakened", 2.7f, 5.8f),

            // 炎幕 · 炎幕·隔影：炎幕之势化入隔影，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_433_3", "炎幕·隔影", "Inferno Veil: Veil: Shroud Screen",
                "炎幕之势化入隔影，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_433", 8, 6,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandScorch", "DetailedFireVortex", 0xE85A1A,
                2.16f, 3.36f, 4.0f,
                "stunned", 2.8f, 7.4f),

            // 炎幕 · 炎幕·叠帘：炎幕之势化入叠帘，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_433_4", "炎幕·叠帘", "Inferno Veil: Veil: Layered Falls",
                "炎幕之势化入叠帘，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_433", 9, 6,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandScorch", "DetailedFireVortex", 0xFF7A33,
                2.22f, 3.36f, 4.2f,
                "stunned", 3.0f, 9.0f),

            // 炎幕 · 炎幕·合幕：炎幕之势化入合幕，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_433_5", "炎幕·合幕", "Inferno Veil: Veil: Close the Veil",
                "炎幕之势化入合幕，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_433", 10, 6,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandScorch", "DetailedFireVortex", 0xFFA24D,
                2.28f, 3.36f, 4.3f,
                "dodge", 3.1f, 10.6f),

            // ==================== 火牢（Fire Prison · sprite_434）====================
            // 火牢 · 火牢·合围：火牢之势化入合围，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_434_1", "火牢·合围", "Fire Prison: Prison: Encircle",
                "火牢之势化入合围，先困其形再收其力；收势时余波不散。",
                TechniqueId.Ranged, "sprite_434", 8, 6,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Wave,
                "HandEmbersFloat", "HandAsh", 0xFF6A2B,
                2.04f, 3.46f, 3.7f,
                "slowness", 1.8f, 4.6f),

            // 火牢 · 火牢·锁脉：火牢之势化入锁脉，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_434_2", "火牢·锁脉", "Fire Prison: Prison: Seal Meridian",
                "火牢之势化入锁脉，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_434", 9, 6,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Chain,
                "HandEmbersFloat", "HandAsh", 0xFF8C42,
                2.10f, 3.46f, 3.9f,
                "weakened", 1.9f, 6.2f),

            // 火牢 · 火牢·夺火：火牢之势化入夺火，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_434_3", "火牢·夺火", "Fire Prison: Prison: Siphon",
                "火牢之势化入夺火，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_434", 9, 6,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandEmbersFloat", "HandAsh", 0xE85A1A,
                2.16f, 3.46f, 4.0f,
                "stunned", 2.1f, 7.8f),

            // 火牢 · 火牢·焚沉：火牢之势化入焚沉，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_434_4", "火牢·焚沉", "Fire Prison: Prison: Slow Burn",
                "火牢之势化入焚沉，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_434", 10, 6,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandEmbersFloat", "HandAsh", 0xFF7A33,
                2.22f, 3.46f, 4.2f,
                "stunned", 2.2f, 9.4f),

            // 火牢 · 火牢·封渊：火牢之势化入封渊，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_434_5", "火牢·封渊", "Fire Prison: Prison: Abyss Seal",
                "火牢之势化入封渊，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_434", 11, 6,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandEmbersFloat", "HandAsh", 0xFFA24D,
                2.28f, 3.46f, 4.3f,
                "dodge", 2.4f, 11.0f),

            // ==================== 万火听令（All Flames Obey · sprite_435）====================
            // 万火听令 · 万火听令·百火来朝：万火听令之势化入百火来朝，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_435_1", "万火听令·百火来朝", "All Flames Obey: All Flames: Hundred Flames Pay Court",
                "万火听令之势化入百火来朝，先困其形再收其力；收势时余波不散。",
                TechniqueId.Ranged, "sprite_435", 9, 6,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Wave,
                "DetailedFireVortex", "AtomBeam", 0xFF6A2B,
                2.04f, 3.06f, 3.7f,
                "slowness", 1.9f, 3.0f),

            // 万火听令 · 万火听令·火军成阵：万火听令之势化入火军成阵，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_435_2", "万火听令·火军成阵", "All Flames Obey: All Flames: Host of Flames",
                "万火听令之势化入火军成阵，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_435", 10, 6,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Chain,
                "DetailedFireVortex", "AtomBeam", 0xFF8C42,
                2.10f, 3.06f, 3.9f,
                "weakened", 2.1f, 4.6f),

            // 万火听令 · 万火听令·万火回卷：万火听令之势化入万火回卷，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_435_3", "万火听令·万火回卷", "All Flames Obey: All Flames: Flames Roll Back",
                "万火听令之势化入万火回卷，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_435", 10, 6,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "DetailedFireVortex", "AtomBeam", 0xE85A1A,
                2.16f, 3.06f, 4.0f,
                "stunned", 2.2f, 6.2f),

            // 万火听令 · 万火听令·御火当身：万火听令之势化入御火当身，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_435_4", "万火听令·御火当身", "All Flames Obey: All Flames: Flame as Armor",
                "万火听令之势化入御火当身，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_435", 11, 6,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "DetailedFireVortex", "AtomBeam", 0xFF7A33,
                2.22f, 3.06f, 4.2f,
                "stunned", 2.4f, 7.8f),

            // 万火听令 · 万火听令·烈焰落定：万火听令之势化入烈焰落定，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_435_5", "万火听令·烈焰落定", "All Flames Obey: All Flames: Blaze Settles",
                "万火听令之势化入烈焰落定，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_435", 12, 6,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "DetailedFireVortex", "AtomBeam", 0xFFA24D,
                2.28f, 3.06f, 4.3f,
                "dodge", 2.5f, 9.4f),
        };
    }
}
