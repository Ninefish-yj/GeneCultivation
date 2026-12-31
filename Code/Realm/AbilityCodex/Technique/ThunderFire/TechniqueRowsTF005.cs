namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 雷系全篇同源（291..417）/ 驭雷链（418..426）/ 驭火链（427..435）技巧行（第 5 批）：纯数据，由 tools/gen_thunder_fire_145.py 生成。
    /// </summary>
    internal static class TechniqueRowsTF005
    {
        internal static readonly TechniqueRow[] All =
        {
            // ==================== 游电（Roaming Current · sprite_378）====================
            // 游电 · 游电·起手：游电之势化入起手，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_378_1", "游电·起手", "Roaming Current: Start",
                "游电之势化入起手，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Ranged, "sprite_378", 6, 6,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandThunder", "HandSpark", 0x9F8FE8,
                2.04f, 3.36f, 3.7f,
                "shield", 1.8f, 4.2f),

            // 游电 · 游电·变招：游电之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_378_2", "游电·变招", "Roaming Current: Variation",
                "游电之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_378", 7, 6,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandThunder", "HandSpark", 0x9F8FE8,
                2.10f, 3.36f, 3.9f,
                "shield", 1.9f, 5.8f),

            // 游电 · 游电·接应：游电之势化入接应，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_378_3", "游电·接应", "Roaming Current: Answer",
                "游电之势化入接应，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Hex, "sprite_378", 7, 6,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandThunder", "HandSpark", 0x9F8FE8,
                2.16f, 3.36f, 4.0f,
                "shield", 2.1f, 7.4f),

            // 游电 · 游电·护身：游电之势化入护身，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_378_4", "游电·护身", "Roaming Current: Guard",
                "游电之势化入护身，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_378", 8, 6,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandThunder", "HandSpark", 0x9F8FE8,
                2.22f, 3.36f, 4.2f,
                "dodge", 2.2f, 9.0f),

            // ==================== 泉眼电（Spring Current · sprite_379）====================
            // 泉眼电 · 泉眼电·起手：泉眼电之势化入起手，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_379_1", "泉眼电·起手", "Spring Current: Start",
                "泉眼电之势化入起手，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Ranged, "sprite_379", 6, 6,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandArc", "HandCage", 0x9F8FE8,
                2.04f, 3.46f, 3.7f,
                "shield", 1.9f, 4.6f),

            // 泉眼电 · 泉眼电·变招：泉眼电之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_379_2", "泉眼电·变招", "Spring Current: Variation",
                "泉眼电之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_379", 7, 6,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandArc", "HandCage", 0x9F8FE8,
                2.10f, 3.46f, 3.9f,
                "shield", 2.1f, 6.2f),

            // 泉眼电 · 泉眼电·接应：泉眼电之势化入接应，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_379_3", "泉眼电·接应", "Spring Current: Answer",
                "泉眼电之势化入接应，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Hex, "sprite_379", 7, 6,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandArc", "HandCage", 0x9F8FE8,
                2.16f, 3.46f, 4.0f,
                "shield", 2.2f, 7.8f),

            // 泉眼电 · 泉眼电·护身：泉眼电之势化入护身，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_379_4", "泉眼电·护身", "Spring Current: Guard",
                "泉眼电之势化入护身，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_379", 8, 6,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandArc", "HandCage", 0x9F8FE8,
                2.22f, 3.46f, 4.2f,
                "dodge", 2.4f, 9.4f),

            // ==================== 细涧电（Brook Current · sprite_380）====================
            // 细涧电 · 细涧电·起手：细涧电之势化入起手，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_380_1", "细涧电·起手", "Brook Current: Start",
                "细涧电之势化入起手，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Ranged, "sprite_380", 6, 6,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandSpark", "HandCloud", 0x9F8FE8,
                2.04f, 3.06f, 3.7f,
                "shield", 2.0f, 3.0f),

            // 细涧电 · 细涧电·变招：细涧电之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_380_2", "细涧电·变招", "Brook Current: Variation",
                "细涧电之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_380", 7, 6,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandSpark", "HandCloud", 0x9F8FE8,
                2.10f, 3.06f, 3.9f,
                "shield", 2.2f, 4.6f),

            // 细涧电 · 细涧电·接应：细涧电之势化入接应，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_380_3", "细涧电·接应", "Brook Current: Answer",
                "细涧电之势化入接应，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Hex, "sprite_380", 7, 6,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandSpark", "HandCloud", 0x9F8FE8,
                2.16f, 3.06f, 4.0f,
                "shield", 2.3f, 6.2f),

            // 细涧电 · 细涧电·护身：细涧电之势化入护身，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_380_4", "细涧电·护身", "Brook Current: Guard",
                "细涧电之势化入护身，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_380", 8, 6,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandSpark", "HandCloud", 0x9F8FE8,
                2.22f, 3.06f, 4.2f,
                "dodge", 2.5f, 7.8f),

            // ==================== 深潭电（Still Pool · sprite_381）====================
            // 深潭电 · 深潭电·起手：深潭电之势化入起手，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_381_1", "深潭电·起手", "Still Pool: Start",
                "深潭电之势化入起手，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Ranged, "sprite_381", 6, 6,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.04f, 3.16f, 3.7f,
                "shield", 2.2f, 3.4f),

            // 深潭电 · 深潭电·变招：深潭电之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_381_2", "深潭电·变招", "Still Pool: Variation",
                "深潭电之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_381", 7, 6,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.10f, 3.16f, 3.9f,
                "shield", 2.3f, 5.0f),

            // 深潭电 · 深潭电·接应：深潭电之势化入接应，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_381_3", "深潭电·接应", "Still Pool: Answer",
                "深潭电之势化入接应，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Hex, "sprite_381", 7, 6,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.16f, 3.16f, 4.0f,
                "shield", 2.5f, 6.6f),

            // 深潭电 · 深潭电·护身：深潭电之势化入护身，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_381_4", "深潭电·护身", "Still Pool: Guard",
                "深潭电之势化入护身，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_381", 8, 6,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.22f, 3.16f, 4.2f,
                "dodge", 2.6f, 8.2f),

            // ==================== 暗涌电（Undertow · sprite_382）====================
            // 暗涌电 · 暗涌电·起手：暗涌电之势化入起手，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_382_1", "暗涌电·起手", "Undertow: Start",
                "暗涌电之势化入起手，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Ranged, "sprite_382", 6, 6,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandCloud", "HandThunder", 0x9F8FE8,
                2.04f, 3.26f, 3.7f,
                "shield", 2.3f, 3.8f),

            // 暗涌电 · 暗涌电·变招：暗涌电之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_382_2", "暗涌电·变招", "Undertow: Variation",
                "暗涌电之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_382", 7, 6,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandCloud", "HandThunder", 0x9F8FE8,
                2.10f, 3.26f, 3.9f,
                "shield", 2.4f, 5.4f),

            // 暗涌电 · 暗涌电·接应：暗涌电之势化入接应，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_382_3", "暗涌电·接应", "Undertow: Answer",
                "暗涌电之势化入接应，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Hex, "sprite_382", 7, 6,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandCloud", "HandThunder", 0x9F8FE8,
                2.16f, 3.26f, 4.0f,
                "shield", 2.6f, 7.0f),

            // 暗涌电 · 暗涌电·护身：暗涌电之势化入护身，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_382_4", "暗涌电·护身", "Undertow: Guard",
                "暗涌电之势化入护身，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_382", 8, 6,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandCloud", "HandThunder", 0x9F8FE8,
                2.22f, 3.26f, 4.2f,
                "dodge", 2.7f, 8.6f),

            // ==================== 江潮电（River Surge · sprite_383）====================
            // 江潮电 · 江潮电·起手：江潮电之势化入起手，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_383_1", "江潮电·起手", "River Surge: Start",
                "江潮电之势化入起手，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Ranged, "sprite_383", 6, 6,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandPillar", "HandArc", 0x9F8FE8,
                2.04f, 3.36f, 3.7f,
                "shield", 2.4f, 4.2f),

            // 江潮电 · 江潮电·变招：江潮电之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_383_2", "江潮电·变招", "River Surge: Variation",
                "江潮电之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_383", 7, 6,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandPillar", "HandArc", 0x9F8FE8,
                2.10f, 3.36f, 3.9f,
                "shield", 2.5f, 5.8f),

            // 江潮电 · 江潮电·接应：江潮电之势化入接应，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_383_3", "江潮电·接应", "River Surge: Answer",
                "江潮电之势化入接应，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Hex, "sprite_383", 7, 6,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandPillar", "HandArc", 0x9F8FE8,
                2.16f, 3.36f, 4.0f,
                "shield", 2.7f, 7.4f),

            // 江潮电 · 江潮电·护身：江潮电之势化入护身，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_383_4", "江潮电·护身", "River Surge: Guard",
                "江潮电之势化入护身，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_383", 8, 6,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandPillar", "HandArc", 0x9F8FE8,
                2.22f, 3.36f, 4.2f,
                "dodge", 2.9f, 9.0f),

            // ==================== 沧海电（Sea of Current · sprite_384）====================
            // 沧海电 · 沧海电·起手：沧海电之势化入起手，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_384_1", "沧海电·起手", "Sea of Current: Start",
                "沧海电之势化入起手，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Ranged, "sprite_384", 6, 6,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandThunder", "HandSpark", 0x9F8FE8,
                2.04f, 3.46f, 3.7f,
                "shield", 2.5f, 4.6f),

            // 沧海电 · 沧海电·变招：沧海电之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_384_2", "沧海电·变招", "Sea of Current: Variation",
                "沧海电之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_384", 7, 6,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandThunder", "HandSpark", 0x9F8FE8,
                2.10f, 3.46f, 3.9f,
                "shield", 2.7f, 6.2f),

            // 沧海电 · 沧海电·接应：沧海电之势化入接应，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_384_3", "沧海电·接应", "Sea of Current: Answer",
                "沧海电之势化入接应，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Hex, "sprite_384", 7, 6,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandThunder", "HandSpark", 0x9F8FE8,
                2.16f, 3.46f, 4.0f,
                "shield", 2.8f, 7.8f),

            // 沧海电 · 沧海电·护身：沧海电之势化入护身，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_384_4", "沧海电·护身", "Sea of Current: Guard",
                "沧海电之势化入护身，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_384", 8, 6,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandThunder", "HandSpark", 0x9F8FE8,
                2.22f, 3.46f, 4.2f,
                "dodge", 3.0f, 9.4f),

            // ==================== 山岚电（Mountain Mist · sprite_385）====================
            // 山岚电 · 山岚电·起手：山岚电之势化入起手，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_385_1", "山岚电·起手", "Mountain Mist: Start",
                "山岚电之势化入起手，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Ranged, "sprite_385", 6, 6,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandArc", "HandCage", 0x9F8FE8,
                2.04f, 3.06f, 3.7f,
                "shield", 1.8f, 3.0f),

            // 山岚电 · 山岚电·变招：山岚电之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_385_2", "山岚电·变招", "Mountain Mist: Variation",
                "山岚电之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_385", 7, 6,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandArc", "HandCage", 0x9F8FE8,
                2.10f, 3.06f, 3.9f,
                "shield", 1.9f, 4.6f),

            // 山岚电 · 山岚电·接应：山岚电之势化入接应，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_385_3", "山岚电·接应", "Mountain Mist: Answer",
                "山岚电之势化入接应，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Hex, "sprite_385", 7, 6,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandArc", "HandCage", 0x9F8FE8,
                2.16f, 3.06f, 4.0f,
                "shield", 2.1f, 6.2f),

            // 山岚电 · 山岚电·护身：山岚电之势化入护身，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_385_4", "山岚电·护身", "Mountain Mist: Guard",
                "山岚电之势化入护身，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_385", 8, 6,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandArc", "HandCage", 0x9F8FE8,
                2.22f, 3.06f, 4.2f,
                "dodge", 2.2f, 7.8f),

            // ==================== 雾隐电（Hidden Veil · sprite_386）====================
            // 雾隐电 · 雾隐电·起手：雾隐电之势化入起手，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_386_1", "雾隐电·起手", "Hidden Veil: Start",
                "雾隐电之势化入起手，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Ranged, "sprite_386", 6, 6,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandSpark", "HandCloud", 0x9F8FE8,
                2.04f, 3.16f, 3.7f,
                "shield", 1.9f, 3.4f),

            // 雾隐电 · 雾隐电·变招：雾隐电之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_386_2", "雾隐电·变招", "Hidden Veil: Variation",
                "雾隐电之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_386", 7, 6,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandSpark", "HandCloud", 0x9F8FE8,
                2.10f, 3.16f, 3.9f,
                "shield", 2.1f, 5.0f),

            // 雾隐电 · 雾隐电·接应：雾隐电之势化入接应，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_386_3", "雾隐电·接应", "Hidden Veil: Answer",
                "雾隐电之势化入接应，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Hex, "sprite_386", 7, 6,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandSpark", "HandCloud", 0x9F8FE8,
                2.16f, 3.16f, 4.0f,
                "shield", 2.2f, 6.6f),

            // 雾隐电 · 雾隐电·护身：雾隐电之势化入护身，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_386_4", "雾隐电·护身", "Hidden Veil: Guard",
                "雾隐电之势化入护身，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_386", 8, 6,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandSpark", "HandCloud", 0x9F8FE8,
                2.22f, 3.16f, 4.2f,
                "dodge", 2.4f, 8.2f),

            // ==================== 龙鳞电（Scale Charge · sprite_387）====================
            // 龙鳞电 · 龙鳞电·起手：龙鳞电之势化入起手，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_387_1", "龙鳞电·起手", "Scale Charge: Start",
                "龙鳞电之势化入起手，借电光挪身换位；收势时余波不散。",
                TechniqueId.Ranged, "sprite_387", 7, 6,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.04f, 3.26f, 3.7f,
                "dodge", 2.0f, 3.8f),

            // 龙鳞电 · 龙鳞电·变招：龙鳞电之势化入变招，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_387_2", "龙鳞电·变招", "Scale Charge: Variation",
                "龙鳞电之势化入变招，借电光挪身换位；收势时余波不散。",
                TechniqueId.Melee, "sprite_387", 8, 6,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.10f, 3.26f, 3.9f,
                "dodge", 2.2f, 5.4f),

            // 龙鳞电 · 龙鳞电·接应：龙鳞电之势化入接应，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_387_3", "龙鳞电·接应", "Scale Charge: Answer",
                "龙鳞电之势化入接应，借电光挪身换位；收势时余波不散。",
                TechniqueId.Hex, "sprite_387", 8, 6,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.16f, 3.26f, 4.0f,
                "dodge", 2.3f, 7.0f),

            // 龙鳞电 · 龙鳞电·护身：龙鳞电之势化入护身，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_387_4", "龙鳞电·护身", "Scale Charge: Guard",
                "龙鳞电之势化入护身，借电光挪身换位；收势时余波不散。",
                TechniqueId.Boon, "sprite_387", 9, 6,
                AbilityCostKind.BodyHeat, 0.06f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.22f, 3.26f, 4.2f,
                "dodge", 2.5f, 8.6f),

            // ==================== 龙息电（Dragon Zap · sprite_388）====================
            // 龙息电 · 龙息电·起手：龙息电之势化入起手，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_388_1", "龙息电·起手", "Dragon Zap: Start",
                "龙息电之势化入起手，借电光挪身换位；收势时余波不散。",
                TechniqueId.Ranged, "sprite_388", 7, 6,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandCloud", "HandThunder", 0x9F8FE8,
                2.04f, 3.36f, 3.7f,
                "dodge", 2.2f, 4.2f),

            // 龙息电 · 龙息电·变招：龙息电之势化入变招，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_388_2", "龙息电·变招", "Dragon Zap: Variation",
                "龙息电之势化入变招，借电光挪身换位；收势时余波不散。",
                TechniqueId.Melee, "sprite_388", 8, 6,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandCloud", "HandThunder", 0x9F8FE8,
                2.10f, 3.36f, 3.9f,
                "dodge", 2.3f, 5.8f),

            // 龙息电 · 龙息电·接应：龙息电之势化入接应，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_388_3", "龙息电·接应", "Dragon Zap: Answer",
                "龙息电之势化入接应，借电光挪身换位；收势时余波不散。",
                TechniqueId.Hex, "sprite_388", 8, 6,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandCloud", "HandThunder", 0x9F8FE8,
                2.16f, 3.36f, 4.0f,
                "dodge", 2.5f, 7.4f),

            // 龙息电 · 龙息电·护身：龙息电之势化入护身，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_388_4", "龙息电·护身", "Dragon Zap: Guard",
                "龙息电之势化入护身，借电光挪身换位；收势时余波不散。",
                TechniqueId.Boon, "sprite_388", 9, 6,
                AbilityCostKind.BodyHeat, 0.06f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandCloud", "HandThunder", 0x9F8FE8,
                2.22f, 3.36f, 4.2f,
                "dodge", 2.6f, 9.0f),

            // ==================== 种雷（Seed Bolt · sprite_389）====================
            // 种雷 · 种雷·起手：种雷之势化入起手，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_389_1", "种雷·起手", "Seed Bolt: Start",
                "种雷之势化入起手，借电光挪身换位；收势时余波不散。",
                TechniqueId.Ranged, "sprite_389", 7, 6,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandPillar", "HandArc", 0x9F8FE8,
                2.04f, 3.46f, 3.7f,
                "dodge", 2.3f, 4.6f),

            // 种雷 · 种雷·变招：种雷之势化入变招，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_389_2", "种雷·变招", "Seed Bolt: Variation",
                "种雷之势化入变招，借电光挪身换位；收势时余波不散。",
                TechniqueId.Melee, "sprite_389", 8, 6,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandPillar", "HandArc", 0x9F8FE8,
                2.10f, 3.46f, 3.9f,
                "dodge", 2.4f, 6.2f),

            // 种雷 · 种雷·接应：种雷之势化入接应，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_389_3", "种雷·接应", "Seed Bolt: Answer",
                "种雷之势化入接应，借电光挪身换位；收势时余波不散。",
                TechniqueId.Hex, "sprite_389", 8, 6,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandPillar", "HandArc", 0x9F8FE8,
                2.16f, 3.46f, 4.0f,
                "dodge", 2.6f, 7.8f),

            // 种雷 · 种雷·护身：种雷之势化入护身，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_389_4", "种雷·护身", "Seed Bolt: Guard",
                "种雷之势化入护身，借电光挪身换位；收势时余波不散。",
                TechniqueId.Boon, "sprite_389", 9, 6,
                AbilityCostKind.BodyHeat, 0.06f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandPillar", "HandArc", 0x9F8FE8,
                2.22f, 3.46f, 4.2f,
                "dodge", 2.7f, 9.4f),

            // ==================== 引雷（Kindling Bolt · sprite_390）====================
            // 引雷 · 引雷·起手：引雷之势化入起手，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_390_1", "引雷·起手", "Kindling Bolt: Start",
                "引雷之势化入起手，借电光挪身换位；收势时余波不散。",
                TechniqueId.Ranged, "sprite_390", 7, 6,
                AbilityCostKind.BodyHeat, 0.04f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandThunder", "HandSpark", 0x9F8FE8,
                2.04f, 3.06f, 3.7f,
                "dodge", 2.4f, 3.0f),

            // 引雷 · 引雷·变招：引雷之势化入变招，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_390_2", "引雷·变招", "Kindling Bolt: Variation",
                "引雷之势化入变招，借电光挪身换位；收势时余波不散。",
                TechniqueId.Melee, "sprite_390", 8, 6,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandThunder", "HandSpark", 0x9F8FE8,
                2.10f, 3.06f, 3.9f,
                "dodge", 2.5f, 4.6f),

            // 引雷 · 引雷·接应：引雷之势化入接应，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_390_3", "引雷·接应", "Kindling Bolt: Answer",
                "引雷之势化入接应，借电光挪身换位；收势时余波不散。",
                TechniqueId.Hex, "sprite_390", 8, 6,
                AbilityCostKind.BodyHeat, 0.05f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandThunder", "HandSpark", 0x9F8FE8,
                2.16f, 3.06f, 4.0f,
                "dodge", 2.7f, 6.2f),

            // 引雷 · 引雷·护身：引雷之势化入护身，借电光挪身换位；收势时余波不散。
            new TechniqueRow(
                "tq_tf_390_4", "引雷·护身", "Kindling Bolt: Guard",
                "引雷之势化入护身，借电光挪身换位；收势时余波不散。",
                TechniqueId.Boon, "sprite_390", 9, 6,
                AbilityCostKind.BodyHeat, 0.06f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandThunder", "HandSpark", 0x9F8FE8,
                2.22f, 3.06f, 4.2f,
                "dodge", 2.9f, 7.8f),
        };
    }
}
