namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 雷系全篇同源（291..417）/ 驭雷链（418..426）/ 驭火链（427..435）技巧行（第 2 批）：纯数据，由 tools/gen_thunder_fire_145.py 生成。
    /// </summary>
    internal static class TechniqueRowsTF002
    {
        internal static readonly TechniqueRow[] All =
        {
            // ==================== 麻酥（Nerve Tingle · sprite_314）====================
            // 麻酥 · 麻酥·起手：麻酥之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_314_1", "麻酥·起手", "Nerve Tingle: Start",
                "麻酥之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_314", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandSpark", "HandCloud", 0x9F8FE8,
                0.94f, 2.16f, 1.6f,
                "stunned", 2.5f, 4.6f),

            // 麻酥 · 麻酥·变招：麻酥之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_314_2", "麻酥·变招", "Nerve Tingle: Variation",
                "麻酥之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_314", 2, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandSpark", "HandCloud", 0x9F8FE8,
                1.00f, 2.16f, 1.8f,
                "stunned", 2.7f, 6.2f),

            // ==================== 细丝电（Fine Wire · sprite_315）====================
            // 细丝电 · 细丝电·起手：细丝电之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_315_1", "细丝电·起手", "Fine Wire: Start",
                "细丝电之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_315", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandCage", "HandPillar", 0x9F8FE8,
                0.94f, 1.76f, 1.6f,
                "stunned", 1.8f, 3.0f),

            // 细丝电 · 细丝电·变招：细丝电之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_315_2", "细丝电·变招", "Fine Wire: Variation",
                "细丝电之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_315", 2, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandCage", "HandPillar", 0x9F8FE8,
                1.00f, 1.76f, 1.8f,
                "stunned", 1.9f, 4.6f),

            // ==================== 铁粉（Iron Powder · sprite_316）====================
            // 铁粉 · 铁粉·起手：铁粉之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_316_1", "铁粉·起手", "Iron Powder: Start",
                "铁粉之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_316", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandCloud", "HandThunder", 0x9F8FE8,
                0.94f, 1.86f, 1.6f,
                "stunned", 1.9f, 3.4f),

            // 铁粉 · 铁粉·变招：铁粉之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_316_2", "铁粉·变招", "Iron Powder: Variation",
                "铁粉之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_316", 2, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandCloud", "HandThunder", 0x9F8FE8,
                1.00f, 1.86f, 1.8f,
                "stunned", 2.1f, 5.0f),

            // ==================== 电流（Faint Current · sprite_317）====================
            // 电流 · 电流·起手：电流之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_317_1", "电流·起手", "Faint Current: Start",
                "电流之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_317", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandPillar", "HandArc", 0x9F8FE8,
                1.16f, 2.22f, 2.0f,
                "stunned", 2.0f, 3.8f),

            // 电流 · 电流·变招：电流之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_317_2", "电流·变招", "Faint Current: Variation",
                "电流之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_317", 3, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandPillar", "HandArc", 0x9F8FE8,
                1.22f, 2.22f, 2.2f,
                "stunned", 2.2f, 5.4f),

            // ==================== 电弧（Slim Arc · sprite_318）====================
            // 电弧 · 电弧·起手：电弧之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_318_1", "电弧·起手", "Slim Arc: Start",
                "电弧之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_318", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandThunder", "HandSpark", 0x9F8FE8,
                1.16f, 2.32f, 2.0f,
                "stunned", 2.2f, 4.2f),

            // 电弧 · 电弧·变招：电弧之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_318_2", "电弧·变招", "Slim Arc: Variation",
                "电弧之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_318", 3, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandThunder", "HandSpark", 0x9F8FE8,
                1.22f, 2.32f, 2.2f,
                "stunned", 2.3f, 5.8f),

            // ==================== 雨前闪（Pre-Rain Gleam · sprite_319）====================
            // 雨前闪 · 雨前闪·起手：雨前闪之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_319_1", "雨前闪·起手", "Pre-Rain Gleam: Start",
                "雨前闪之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_319", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandArc", "HandCage", 0x9F8FE8,
                1.16f, 2.42f, 2.0f,
                "stunned", 2.3f, 4.6f),

            // 雨前闪 · 雨前闪·变招：雨前闪之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_319_2", "雨前闪·变招", "Pre-Rain Gleam: Variation",
                "雨前闪之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_319", 3, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandArc", "HandCage", 0x9F8FE8,
                1.22f, 2.42f, 2.2f,
                "stunned", 2.4f, 6.2f),

            // ==================== 闷雷（Distant Rumble · sprite_320）====================
            // 闷雷 · 闷雷·起手：闷雷之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_320_1", "闷雷·起手", "Distant Rumble: Start",
                "闷雷之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_320", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandSpark", "HandCloud", 0x9F8FE8,
                1.16f, 2.02f, 2.0f,
                "stunned", 2.4f, 3.0f),

            // 闷雷 · 闷雷·变招：闷雷之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_320_2", "闷雷·变招", "Distant Rumble: Variation",
                "闷雷之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_320", 3, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandSpark", "HandCloud", 0x9F8FE8,
                1.22f, 2.02f, 2.2f,
                "stunned", 2.5f, 4.6f),

            // ==================== 灯芯电（Wick Charge · sprite_321）====================
            // 灯芯电 · 灯芯电·起手：灯芯电之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_321_1", "灯芯电·起手", "Wick Charge: Start",
                "灯芯电之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_321", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandCage", "HandPillar", 0x9F8FE8,
                1.16f, 2.12f, 2.0f,
                "stunned", 2.5f, 3.4f),

            // 灯芯电 · 灯芯电·变招：灯芯电之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_321_2", "灯芯电·变招", "Wick Charge: Variation",
                "灯芯电之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_321", 3, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandCage", "HandPillar", 0x9F8FE8,
                1.22f, 2.12f, 2.2f,
                "stunned", 2.7f, 5.0f),

            // ==================== 续明（Persistent Glow · sprite_322）====================
            // 续明 · 续明·起手：续明之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_322_1", "续明·起手", "Persistent Glow: Start",
                "续明之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_322", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandCloud", "HandThunder", 0x9F8FE8,
                1.16f, 2.22f, 2.0f,
                "stunned", 1.8f, 3.8f),

            // 续明 · 续明·变招：续明之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_322_2", "续明·变招", "Persistent Glow: Variation",
                "续明之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_322", 3, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandCloud", "HandThunder", 0x9F8FE8,
                1.22f, 2.22f, 2.2f,
                "stunned", 1.9f, 5.4f),

            // ==================== 燧石电（Flint Zap · sprite_323）====================
            // 燧石电 · 燧石电·起手：燧石电之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_323_1", "燧石电·起手", "Flint Zap: Start",
                "燧石电之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_323", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandPillar", "HandArc", 0x9F8FE8,
                1.16f, 2.32f, 2.0f,
                "stunned", 1.9f, 4.2f),

            // 燧石电 · 燧石电·变招：燧石电之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_323_2", "燧石电·变招", "Flint Zap: Variation",
                "燧石电之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_323", 3, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandPillar", "HandArc", 0x9F8FE8,
                1.22f, 2.32f, 2.2f,
                "stunned", 2.1f, 5.8f),

            // ==================== 引薪电（Kindling Spark · sprite_324）====================
            // 引薪电 · 引薪电·起手：引薪电之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_324_1", "引薪电·起手", "Kindling Spark: Start",
                "引薪电之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_324", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandThunder", "HandSpark", 0x9F8FE8,
                1.16f, 2.42f, 2.0f,
                "stunned", 2.0f, 4.6f),

            // 引薪电 · 引薪电·变招：引薪电之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_324_2", "引薪电·变招", "Kindling Spark: Variation",
                "引薪电之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_324", 3, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandThunder", "HandSpark", 0x9F8FE8,
                1.22f, 2.42f, 2.2f,
                "stunned", 2.2f, 6.2f),

            // ==================== 电痕（Scar Current · sprite_325）====================
            // 电痕 · 电痕·起手：电痕之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_325_1", "电痕·起手", "Scar Current: Start",
                "电痕之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_325", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandArc", "HandCage", 0x9F8FE8,
                1.16f, 2.02f, 2.0f,
                "stunned", 2.2f, 3.0f),

            // 电痕 · 电痕·变招：电痕之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_325_2", "电痕·变招", "Scar Current: Variation",
                "电痕之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_325", 3, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandArc", "HandCage", 0x9F8FE8,
                1.22f, 2.02f, 2.2f,
                "stunned", 2.3f, 4.6f),

            // ==================== 残电（Afterglow Spark · sprite_326）====================
            // 残电 · 残电·起手：残电之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_326_1", "残电·起手", "Afterglow Spark: Start",
                "残电之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_326", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandSpark", "HandCloud", 0x9F8FE8,
                1.16f, 2.12f, 2.0f,
                "stunned", 2.3f, 3.4f),

            // 残电 · 残电·变招：残电之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_326_2", "残电·变招", "Afterglow Spark: Variation",
                "残电之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_326", 3, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandSpark", "HandCloud", 0x9F8FE8,
                1.22f, 2.12f, 2.2f,
                "stunned", 2.4f, 5.0f),

            // ==================== 雾电（Mist Charge · sprite_327）====================
            // 雾电 · 雾电·起手：雾电之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_327_1", "雾电·起手", "Mist Charge: Start",
                "雾电之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_327", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandCage", "HandPillar", 0x9F8FE8,
                1.16f, 2.22f, 2.0f,
                "stunned", 2.4f, 3.8f),

            // 雾电 · 雾电·变招：雾电之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_327_2", "雾电·变招", "Mist Charge: Variation",
                "雾电之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_327", 3, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandCage", "HandPillar", 0x9F8FE8,
                1.22f, 2.22f, 2.2f,
                "stunned", 2.5f, 5.4f),

            // ==================== 湿电（Damp Current · sprite_328）====================
            // 湿电 · 湿电·起手：湿电之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_328_1", "湿电·起手", "Damp Current: Start",
                "湿电之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_328", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandCloud", "HandThunder", 0x9F8FE8,
                1.16f, 2.32f, 2.0f,
                "stunned", 2.5f, 4.2f),

            // 湿电 · 湿电·变招：湿电之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_328_2", "湿电·变招", "Damp Current: Variation",
                "湿电之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_328", 3, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandCloud", "HandThunder", 0x9F8FE8,
                1.22f, 2.32f, 2.2f,
                "stunned", 2.7f, 5.8f),

            // ==================== 游丝电（Gossamer Wire · sprite_329）====================
            // 游丝电 · 游丝电·起手：游丝电之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_329_1", "游丝电·起手", "Gossamer Wire: Start",
                "游丝电之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_329", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandPillar", "HandArc", 0x9F8FE8,
                1.16f, 2.42f, 2.0f,
                "stunned", 1.8f, 4.6f),

            // 游丝电 · 游丝电·变招：游丝电之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_329_2", "游丝电·变招", "Gossamer Wire: Variation",
                "游丝电之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_329", 3, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandPillar", "HandArc", 0x9F8FE8,
                1.22f, 2.42f, 2.2f,
                "stunned", 1.9f, 6.2f),

            // ==================== 细线电（Thread Wire · sprite_330）====================
            // 细线电 · 细线电·起手：细线电之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_330_1", "细线电·起手", "Thread Wire: Start",
                "细线电之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_330", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandThunder", "HandSpark", 0x9F8FE8,
                1.16f, 2.02f, 2.0f,
                "stunned", 1.9f, 3.0f),

            // 细线电 · 细线电·变招：细线电之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_330_2", "细线电·变招", "Thread Wire: Variation",
                "细线电之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_330", 3, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandThunder", "HandSpark", 0x9F8FE8,
                1.22f, 2.02f, 2.2f,
                "stunned", 2.1f, 4.6f),

            // ==================== 磁钱（Lodestone Coin · sprite_331）====================
            // 磁钱 · 磁钱·起手：磁钱之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_331_1", "磁钱·起手", "Lodestone Coin: Start",
                "磁钱之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_331", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandArc", "HandCage", 0x9F8FE8,
                1.16f, 2.12f, 2.0f,
                "stunned", 2.0f, 3.4f),

            // 磁钱 · 磁钱·变招：磁钱之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_331_2", "磁钱·变招", "Lodestone Coin: Variation",
                "磁钱之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_331", 3, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandArc", "HandCage", 0x9F8FE8,
                1.22f, 2.12f, 2.2f,
                "stunned", 2.2f, 5.0f),

            // ==================== 铁屑（Iron Filing · sprite_332）====================
            // 铁屑 · 铁屑·起手：铁屑之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_332_1", "铁屑·起手", "Iron Filing: Start",
                "铁屑之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_332", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandSpark", "HandCloud", 0x9F8FE8,
                1.16f, 2.22f, 2.0f,
                "stunned", 2.2f, 3.8f),

            // 铁屑 · 铁屑·变招：铁屑之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_332_2", "铁屑·变招", "Iron Filing: Variation",
                "铁屑之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_332", 3, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandSpark", "HandCloud", 0x9F8FE8,
                1.22f, 2.22f, 2.2f,
                "stunned", 2.3f, 5.4f),

            // ==================== 串电（Chain Zap · sprite_333）====================
            // 串电 · 串电·起手：串电之势化入起手，伤处久久发麻；收势时余波不散。
            new TechniqueRow(
                "tq_tf_333_1", "串电·起手", "Chain Zap: Start",
                "串电之势化入起手，伤处久久发麻；收势时余波不散。",
                TechniqueId.Ranged, "sprite_333", 3, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "HandCage", "HandPillar", 0x9F8FE8,
                1.38f, 2.58f, 2.5f,
                "slowness", 2.3f, 4.2f),

            // 串电 · 串电·变招：串电之势化入变招，伤处久久发麻；收势时余波不散。
            new TechniqueRow(
                "tq_tf_333_2", "串电·变招", "Chain Zap: Variation",
                "串电之势化入变招，伤处久久发麻；收势时余波不散。",
                TechniqueId.Melee, "sprite_333", 4, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "HandCage", "HandPillar", 0x9F8FE8,
                1.44f, 2.58f, 2.6f,
                "slowness", 2.4f, 5.8f),

            // ==================== 跳电（Leap Spark · sprite_334）====================
            // 跳电 · 跳电·起手：跳电之势化入起手，伤处久久发麻；收势时余波不散。
            new TechniqueRow(
                "tq_tf_334_1", "跳电·起手", "Leap Spark: Start",
                "跳电之势化入起手，伤处久久发麻；收势时余波不散。",
                TechniqueId.Ranged, "sprite_334", 3, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "HandCloud", "HandThunder", 0x9F8FE8,
                1.38f, 2.68f, 2.5f,
                "slowness", 2.4f, 4.6f),

            // 跳电 · 跳电·变招：跳电之势化入变招，伤处久久发麻；收势时余波不散。
            new TechniqueRow(
                "tq_tf_334_2", "跳电·变招", "Leap Spark: Variation",
                "跳电之势化入变招，伤处久久发麻；收势时余波不散。",
                TechniqueId.Melee, "sprite_334", 4, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "HandCloud", "HandThunder", 0x9F8FE8,
                1.44f, 2.68f, 2.6f,
                "slowness", 2.5f, 6.2f),

            // ==================== 电萤（Glow Spark · sprite_335）====================
            // 电萤 · 电萤·起手：电萤之势化入起手，伤处久久发麻；收势时余波不散。
            new TechniqueRow(
                "tq_tf_335_1", "电萤·起手", "Glow Spark: Start",
                "电萤之势化入起手，伤处久久发麻；收势时余波不散。",
                TechniqueId.Ranged, "sprite_335", 3, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "HandPillar", "HandArc", 0x9F8FE8,
                1.38f, 2.28f, 2.5f,
                "slowness", 2.5f, 3.0f),

            // 电萤 · 电萤·变招：电萤之势化入变招，伤处久久发麻；收势时余波不散。
            new TechniqueRow(
                "tq_tf_335_2", "电萤·变招", "Glow Spark: Variation",
                "电萤之势化入变招，伤处久久发麻；收势时余波不散。",
                TechniqueId.Melee, "sprite_335", 4, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "HandPillar", "HandArc", 0x9F8FE8,
                1.44f, 2.28f, 2.6f,
                "slowness", 2.7f, 4.6f),

            // ==================== 电雨（Shower Spark · sprite_336）====================
            // 电雨 · 电雨·起手：电雨之势化入起手，伤处久久发麻；收势时余波不散。
            new TechniqueRow(
                "tq_tf_336_1", "电雨·起手", "Shower Spark: Start",
                "电雨之势化入起手，伤处久久发麻；收势时余波不散。",
                TechniqueId.Ranged, "sprite_336", 3, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "HandThunder", "HandSpark", 0x9F8FE8,
                1.38f, 2.38f, 2.5f,
                "slowness", 1.8f, 3.4f),

            // 电雨 · 电雨·变招：电雨之势化入变招，伤处久久发麻；收势时余波不散。
            new TechniqueRow(
                "tq_tf_336_2", "电雨·变招", "Shower Spark: Variation",
                "电雨之势化入变招，伤处久久发麻；收势时余波不散。",
                TechniqueId.Melee, "sprite_336", 4, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "HandThunder", "HandSpark", 0x9F8FE8,
                1.44f, 2.38f, 2.6f,
                "slowness", 1.9f, 5.0f),

            // ==================== 电罗（Wire Snare · sprite_337）====================
            // 电罗 · 电罗·起手：电罗之势化入起手，伤处久久发麻；收势时余波不散。
            new TechniqueRow(
                "tq_tf_337_1", "电罗·起手", "Wire Snare: Start",
                "电罗之势化入起手，伤处久久发麻；收势时余波不散。",
                TechniqueId.Ranged, "sprite_337", 3, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "HandArc", "HandCage", 0x9F8FE8,
                1.38f, 2.48f, 2.5f,
                "slowness", 1.9f, 3.8f),

            // 电罗 · 电罗·变招：电罗之势化入变招，伤处久久发麻；收势时余波不散。
            new TechniqueRow(
                "tq_tf_337_2", "电罗·变招", "Wire Snare: Variation",
                "电罗之势化入变招，伤处久久发麻；收势时余波不散。",
                TechniqueId.Melee, "sprite_337", 4, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "HandArc", "HandCage", 0x9F8FE8,
                1.44f, 2.48f, 2.6f,
                "slowness", 2.1f, 5.4f),

            // ==================== 网丝（Web Current · sprite_338）====================
            // 网丝 · 网丝·起手：网丝之势化入起手，伤处久久发麻；收势时余波不散。
            new TechniqueRow(
                "tq_tf_338_1", "网丝·起手", "Web Current: Start",
                "网丝之势化入起手，伤处久久发麻；收势时余波不散。",
                TechniqueId.Ranged, "sprite_338", 3, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "HandSpark", "HandCloud", 0x9F8FE8,
                1.38f, 2.58f, 2.5f,
                "slowness", 2.0f, 4.2f),

            // 网丝 · 网丝·变招：网丝之势化入变招，伤处久久发麻；收势时余波不散。
            new TechniqueRow(
                "tq_tf_338_2", "网丝·变招", "Web Current: Variation",
                "网丝之势化入变招，伤处久久发麻；收势时余波不散。",
                TechniqueId.Melee, "sprite_338", 4, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "HandSpark", "HandCloud", 0x9F8FE8,
                1.44f, 2.58f, 2.6f,
                "slowness", 2.2f, 5.8f),

            // ==================== 符纸电（Talisman Charge · sprite_339）====================
            // 符纸电 · 符纸电·起手：符纸电之势化入起手，伤处久久发麻；收势时余波不散。
            new TechniqueRow(
                "tq_tf_339_1", "符纸电·起手", "Talisman Charge: Start",
                "符纸电之势化入起手，伤处久久发麻；收势时余波不散。",
                TechniqueId.Ranged, "sprite_339", 3, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "HandCage", "HandPillar", 0x9F8FE8,
                1.38f, 2.68f, 2.5f,
                "slowness", 2.2f, 4.6f),

            // 符纸电 · 符纸电·变招：符纸电之势化入变招，伤处久久发麻；收势时余波不散。
            new TechniqueRow(
                "tq_tf_339_2", "符纸电·变招", "Talisman Charge: Variation",
                "符纸电之势化入变招，伤处久久发麻；收势时余波不散。",
                TechniqueId.Melee, "sprite_339", 4, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "HandCage", "HandPillar", 0x9F8FE8,
                1.44f, 2.68f, 2.6f,
                "slowness", 2.3f, 6.2f),

            // ==================== 燃符电（Ignited Sigil · sprite_340）====================
            // 燃符电 · 燃符电·起手：燃符电之势化入起手，伤处久久发麻；收势时余波不散。
            new TechniqueRow(
                "tq_tf_340_1", "燃符电·起手", "Ignited Sigil: Start",
                "燃符电之势化入起手，伤处久久发麻；收势时余波不散。",
                TechniqueId.Ranged, "sprite_340", 3, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "HandCloud", "HandThunder", 0x9F8FE8,
                1.38f, 2.28f, 2.5f,
                "slowness", 2.3f, 3.0f),

            // 燃符电 · 燃符电·变招：燃符电之势化入变招，伤处久久发麻；收势时余波不散。
            new TechniqueRow(
                "tq_tf_340_2", "燃符电·变招", "Ignited Sigil: Variation",
                "燃符电之势化入变招，伤处久久发麻；收势时余波不散。",
                TechniqueId.Melee, "sprite_340", 4, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "HandCloud", "HandThunder", 0x9F8FE8,
                1.44f, 2.28f, 2.6f,
                "slowness", 2.4f, 4.6f),
        };
    }
}
