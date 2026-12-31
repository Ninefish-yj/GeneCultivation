namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 雷系全篇同源（291..417）/ 驭雷链（418..426）/ 驭火链（427..435）技巧行（第 1 批）：纯数据，由 tools/gen_thunder_fire_145.py 生成。
    /// </summary>
    internal static class TechniqueRowsTF001
    {
        internal static readonly TechniqueRow[] All =
        {
            // ==================== 引电（Spark Touch · sprite_291）====================
            // 认指 · 认指：引电之势化入认指，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_291_1", "认指", "Touch",
                "引电之势化入认指，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_291", 1, 1,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandCage", "HandPillar", 0x9F8FE8,
                0.94f, 1.86f, 1.6f,
                "stunned", 2.3f, 3.4f),

            // 电痕 · 电痕：引电之势化入电痕，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_291_2", "电痕", "Mark",
                "引电之势化入电痕，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_291", 1, 1,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandCage", "HandPillar", 0x9F8FE8,
                1.00f, 1.86f, 1.8f,
                "stunned", 2.4f, 5.0f),

            // 再触 · 再触：引电之势化入再触，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_291_3", "再触", "Relay",
                "引电之势化入再触，重在破势；收势时余波不散。",
                TechniqueId.Boon, "sprite_291", 2, 1,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandCage", "HandPillar", 0x9F8FE8,
                1.06f, 1.86f, 1.9f,
                null, 0.0f, 6.6f),

            // ==================== 蓄雷（Charge Kindling · sprite_292）====================
            // 引身 · 引身：蓄雷之势化入引身，伤处久久发麻；收势时余波不散。
            new TechniqueRow(
                "tq_tf_292_1", "引身", "Kindle",
                "蓄雷之势化入引身，伤处久久发麻；收势时余波不散。",
                TechniqueId.Ranged, "sprite_292", 2, 2,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Dot, AbilityFxPattern.Field,
                "HandCloud", "HandThunder", 0x9F8FE8,
                1.16f, 2.22f, 2.0f,
                "stunned", 1.4f, 3.8f),

            // 蓄势 · 蓄势：蓄雷之势化入蓄势，伤处久久发麻；收势时余波不散。
            new TechniqueRow(
                "tq_tf_292_2", "蓄势", "Charge",
                "蓄雷之势化入蓄势，伤处久久发麻；收势时余波不散。",
                TechniqueId.Hex, "sprite_292", 2, 2,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Dot, AbilityFxPattern.Field,
                "HandCloud", "HandThunder", 0x9F8FE8,
                1.22f, 2.22f, 2.2f,
                "stunned", 1.8f, 5.4f),

            // 跟身 · 跟身：蓄雷之势化入跟身，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_292_3", "跟身", "Aura",
                "蓄雷之势化入跟身，先困其形再收其力；收势时余波不散。",
                TechniqueId.Boon, "sprite_292", 3, 2,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Field,
                "HandCloud", "HandThunder", 0x9F8FE8,
                1.28f, 2.22f, 2.3f,
                null, 0.0f, 7.0f),

            // ==================== 驰霆（Gale Thunder · sprite_293）====================
            // 推浪 · 推浪：驰霆之势化入推浪，令其处处受制；收势时余波不散。
            new TechniqueRow(
                "tq_tf_293_1", "推浪", "Surge",
                "驰霆之势化入推浪，令其处处受制；收势时余波不散。",
                TechniqueId.Ranged, "sprite_293", 3, 3,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Wave,
                "HandPillar", "HandArc", 0x9F8FE8,
                1.38f, 2.58f, 2.5f,
                "weakened", 2.5f, 4.2f),

            // 散力 · 散力：驰霆之势化入散力，令其处处受制；收势时余波不散。
            new TechniqueRow(
                "tq_tf_293_2", "散力", "Weaken",
                "驰霆之势化入散力，令其处处受制；收势时余波不散。",
                TechniqueId.Hex, "sprite_293", 3, 3,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Wave,
                "HandPillar", "HandArc", 0x9F8FE8,
                1.44f, 2.58f, 2.6f,
                "weakened", 2.7f, 5.8f),

            // 驰过 · 驰过：驰霆之势化入驰过，令其处处受制；收势时余波不散。
            new TechniqueRow(
                "tq_tf_293_3", "驰过", "Pass",
                "驰霆之势化入驰过，令其处处受制；收势时余波不散。",
                TechniqueId.Boon, "sprite_293", 4, 3,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Wave,
                "HandPillar", "HandArc", 0x9F8FE8,
                1.50f, 2.58f, 2.8f,
                null, 0.0f, 7.4f),

            // ==================== 穿骨（Bone Piercer · sprite_294）====================
            // 贯线 · 贯线：穿骨之势化入贯线，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_294_1", "贯线", "Pierce",
                "穿骨之势化入贯线，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_294", 4, 4,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandThunder", "HandSpark", 0x9F8FE8,
                1.60f, 2.94f, 2.9f,
                "stunned", 1.8f, 4.6f),

            // 透甲 · 透甲：穿骨之势化入透甲，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_294_2", "透甲", "Break",
                "穿骨之势化入透甲，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_294", 4, 4,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandThunder", "HandSpark", 0x9F8FE8,
                1.66f, 2.94f, 3.0f,
                "stunned", 1.9f, 6.2f),

            // 裂骨 · 裂骨：穿骨之势化入裂骨，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_294_3", "裂骨", "Bone",
                "穿骨之势化入裂骨，重在破势；收势时余波不散。",
                TechniqueId.Boon, "sprite_294", 5, 4,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandThunder", "HandSpark", 0x9F8FE8,
                1.72f, 2.94f, 3.2f,
                null, 0.0f, 7.8f),

            // ==================== 霆原（Thunder Prairie · sprite_295）====================
            // 铺野 · 铺野：霆原之势化入铺野，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_295_1", "铺野", "Spread",
                "霆原之势化入铺野，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Ranged, "sprite_295", 5, 5,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandArc", "HandCage", 0x9F8FE8,
                1.82f, 2.80f, 3.3f,
                "stunned", 1.4f, 8.0f),

            // 走雷 · 走雷：霆原之势化入走雷，把脚下之地改写成雷场；收势时余波不散。
            new TechniqueRow(
                "tq_tf_295_2", "走雷", "Roam",
                "霆原之势化入走雷，把脚下之地改写成雷场；收势时余波不散。",
                TechniqueId.Hex, "sprite_295", 5, 5,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandArc", "HandCage", 0x9F8FE8,
                1.88f, 2.80f, 3.4f,
                "stunned", 1.8f, 8.0f),

            // 留麻地 · 留麻地：霆原之势化入留麻地，先困其形再收其力；收势时余波不散。
            new TechniqueRow(
                "tq_tf_295_3", "留麻地", "Mark",
                "霆原之势化入留麻地，先困其形再收其力；收势时余波不散。",
                TechniqueId.Boon, "sprite_295", 6, 5,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Field,
                "HandArc", "HandCage", 0x9F8FE8,
                1.94f, 2.80f, 3.6f,
                null, 0.0f, 6.2f),

            // ==================== 心雷（Heart Thunder · sprite_296）====================
            // 内蓄 · 内蓄：心雷之势化入内蓄，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_296_1", "内蓄", "Inner",
                "心雷之势化入内蓄，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Ranged, "sprite_296", 6, 6,
                AbilityCostKind.Lifespan, 0.04f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandSpark", "HandCloud", 0x9F8FE8,
                2.04f, 3.16f, 3.7f,
                "stunned", 2.0f, 3.4f),

            // 出手带电 · 出手带电：心雷之势化入出手带电，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_296_2", "出手带电", "Empower",
                "心雷之势化入出手带电，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Hex, "sprite_296", 6, 6,
                AbilityCostKind.Lifespan, 0.04f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandSpark", "HandCloud", 0x9F8FE8,
                2.10f, 3.16f, 3.9f,
                "stunned", 2.2f, 5.0f),

            // 寂期 · 寂期：心雷之势化入寂期，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_296_3", "寂期", "Drought",
                "心雷之势化入寂期，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_296", 7, 6,
                AbilityCostKind.Lifespan, 0.04f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandSpark", "HandCloud", 0x9F8FE8,
                2.16f, 3.16f, 4.0f,
                null, 0.0f, 6.6f),

            // ==================== 殛天（Sky Thunderbolt · sprite_297）====================
            // 殛落 · 殛落：殛天之势化入殛落，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_297_1", "殛落", "Bolts",
                "殛天之势化入殛落，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_297", 7, 6,
                AbilityCostKind.Blood, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.04f, 3.26f, 3.7f,
                "stunned", 2.2f, 3.8f),

            // 压顶 · 压顶：殛天之势化入压顶，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_297_2", "压顶", "Borne",
                "殛天之势化入压顶，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_297", 7, 6,
                AbilityCostKind.Blood, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.10f, 3.26f, 3.9f,
                "stunned", 2.3f, 5.4f),

            // 天威 · 天威：殛天之势化入天威，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_297_3", "天威", "Wrath",
                "殛天之势化入天威，重在破势；收势时余波不散。",
                TechniqueId.Boon, "sprite_297", 8, 6,
                AbilityCostKind.Blood, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandCage", "HandPillar", 0x9F8FE8,
                2.16f, 3.26f, 4.0f,
                null, 0.0f, 7.0f),

            // ==================== 余电不熄（Lingering Current · sprite_298）====================
            // 折电 · 折电：余电不熄之势化入折电，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_298_1", "折电", "Shift",
                "余电不熄之势化入折电，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Ranged, "sprite_298", 8, 6,
                AbilityCostKind.Soul, 0.05f,
                AbilityEffectKind.Buff, AbilityFxPattern.Burst,
                "HandCloud", "HandThunder", 0x9F8FE8,
                2.04f, 3.36f, 3.7f,
                "shield", 2.3f, 4.2f),

            // 免死 · 免死：余电不熄之势化入免死，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_298_2", "免死", "Cheat",
                "余电不熄之势化入免死，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Hex, "sprite_298", 8, 6,
                AbilityCostKind.Soul, 0.05f,
                AbilityEffectKind.Buff, AbilityFxPattern.Burst,
                "HandCloud", "HandThunder", 0x9F8FE8,
                2.10f, 3.36f, 3.9f,
                "shield", 2.4f, 5.8f),

            // 残息 · 残息：余电不熄之势化入残息，把余力收在周身备用；收势时余波不散。
            new TechniqueRow(
                "tq_tf_298_3", "残息", "Remnant",
                "余电不熄之势化入残息，把余力收在周身备用；收势时余波不散。",
                TechniqueId.Boon, "sprite_298", 9, 6,
                AbilityCostKind.Soul, 0.05f,
                AbilityEffectKind.Buff, AbilityFxPattern.Burst,
                "HandCloud", "HandThunder", 0x9F8FE8,
                2.16f, 3.36f, 4.0f,
                null, 0.0f, 7.4f),

            // ==================== 归元（Return to Origin · sprite_299）====================
            // 复归 · 复归：归元之势化入复归，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_299_1", "复归", "Return",
                "归元之势化入复归，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_299", 9, 6,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Summon,
                "HandPillar", "HandArc", 0x9F8FE8,
                2.04f, 3.46f, 3.7f,
                "stunned", 2.4f, 4.6f),

            // 全场 · 全场：归元之势化入全场，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_299_2", "全场", "Field",
                "归元之势化入全场，重在破势；收势时余波不散。",
                TechniqueId.Hex, "sprite_299", 9, 6,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Summon,
                "HandPillar", "HandArc", 0x9F8FE8,
                2.10f, 3.46f, 3.9f,
                "stunned", 2.5f, 6.2f),

            // 复原 · 复原：归元之势化入复原，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_299_3", "复原", "Renew",
                "归元之势化入复原，重在破势；收势时余波不散。",
                TechniqueId.Boon, "sprite_299", 10, 6,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Summon,
                "HandPillar", "HandArc", 0x9F8FE8,
                2.16f, 3.46f, 4.0f,
                null, 0.0f, 7.8f),

            // ==================== 静电（Static Jolt · sprite_300）====================
            // 静电 · 静电·起手：静电之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_300_1", "静电·起手", "Static Jolt: Start",
                "静电之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_300", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandThunder", "HandSpark", 0x9F8FE8,
                0.94f, 1.76f, 1.6f,
                "stunned", 2.5f, 3.0f),

            // 静电 · 静电·变招：静电之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_300_2", "静电·变招", "Static Jolt: Variation",
                "静电之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_300", 2, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandThunder", "HandSpark", 0x9F8FE8,
                1.00f, 1.76f, 1.8f,
                "stunned", 2.7f, 4.6f),

            // ==================== 电毛（Hair Trigger · sprite_301）====================
            // 电毛 · 电毛·起手：电毛之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_301_1", "电毛·起手", "Hair Trigger: Start",
                "电毛之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_301", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandArc", "HandCage", 0x9F8FE8,
                0.94f, 1.86f, 1.6f,
                "stunned", 1.8f, 3.4f),

            // 电毛 · 电毛·变招：电毛之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_301_2", "电毛·变招", "Hair Trigger: Variation",
                "电毛之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_301", 2, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandArc", "HandCage", 0x9F8FE8,
                1.00f, 1.86f, 1.8f,
                "stunned", 1.9f, 5.0f),

            // ==================== 蛰针（Sting Needle · sprite_302）====================
            // 蛰针 · 蛰针·起手：蛰针之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_302_1", "蛰针·起手", "Sting Needle: Start",
                "蛰针之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_302", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandSpark", "HandCloud", 0x9F8FE8,
                0.94f, 1.96f, 1.6f,
                "stunned", 1.9f, 3.8f),

            // 蛰针 · 蛰针·变招：蛰针之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_302_2", "蛰针·变招", "Sting Needle: Variation",
                "蛰针之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_302", 2, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandSpark", "HandCloud", 0x9F8FE8,
                1.00f, 1.96f, 1.8f,
                "stunned", 2.1f, 5.4f),

            // ==================== 麻线（Nerve Thread · sprite_303）====================
            // 麻线 · 麻线·起手：麻线之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_303_1", "麻线·起手", "Nerve Thread: Start",
                "麻线之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_303", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandCage", "HandPillar", 0x9F8FE8,
                0.94f, 2.06f, 1.6f,
                "stunned", 2.0f, 4.2f),

            // 麻线 · 麻线·变招：麻线之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_303_2", "麻线·变招", "Nerve Thread: Variation",
                "麻线之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_303", 2, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandCage", "HandPillar", 0x9F8FE8,
                1.00f, 2.06f, 1.8f,
                "stunned", 2.2f, 5.8f),

            // ==================== 电芒（Faint Glimmer · sprite_304）====================
            // 电芒 · 电芒·起手：电芒之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_304_1", "电芒·起手", "Faint Glimmer: Start",
                "电芒之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_304", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandCloud", "HandThunder", 0x9F8FE8,
                0.94f, 2.16f, 1.6f,
                "stunned", 2.2f, 4.6f),

            // 电芒 · 电芒·变招：电芒之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_304_2", "电芒·变招", "Faint Glimmer: Variation",
                "电芒之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_304", 2, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandCloud", "HandThunder", 0x9F8FE8,
                1.00f, 2.16f, 1.8f,
                "stunned", 2.3f, 6.2f),

            // ==================== 电屑（Spark Mote · sprite_305）====================
            // 电屑 · 电屑·起手：电屑之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_305_1", "电屑·起手", "Spark Mote: Start",
                "电屑之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_305", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandPillar", "HandArc", 0x9F8FE8,
                0.94f, 1.76f, 1.6f,
                "stunned", 2.3f, 3.0f),

            // 电屑 · 电屑·变招：电屑之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_305_2", "电屑·变招", "Spark Mote: Variation",
                "电屑之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_305", 2, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandPillar", "HandArc", 0x9F8FE8,
                1.00f, 1.76f, 1.8f,
                "stunned", 2.4f, 4.6f),

            // ==================== 磁屑（Magnetic Dust · sprite_306）====================
            // 磁屑 · 磁屑·起手：磁屑之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_306_1", "磁屑·起手", "Magnetic Dust: Start",
                "磁屑之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_306", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandThunder", "HandSpark", 0x9F8FE8,
                0.94f, 1.86f, 1.6f,
                "stunned", 2.4f, 3.4f),

            // 磁屑 · 磁屑·变招：磁屑之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_306_2", "磁屑·变招", "Magnetic Dust: Variation",
                "磁屑之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_306", 2, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandThunder", "HandSpark", 0x9F8FE8,
                1.00f, 1.86f, 1.8f,
                "stunned", 2.5f, 5.0f),

            // ==================== 磁石（Lodestone · sprite_307）====================
            // 磁石 · 磁石·起手：磁石之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_307_1", "磁石·起手", "Lodestone: Start",
                "磁石之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_307", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandArc", "HandCage", 0x9F8FE8,
                0.94f, 1.96f, 1.6f,
                "stunned", 2.5f, 3.8f),

            // 磁石 · 磁石·变招：磁石之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_307_2", "磁石·变招", "Lodestone: Variation",
                "磁石之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_307", 2, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandArc", "HandCage", 0x9F8FE8,
                1.00f, 1.96f, 1.8f,
                "stunned", 2.7f, 5.4f),

            // ==================== 鸣丝（Humming Wire · sprite_308）====================
            // 鸣丝 · 鸣丝·起手：鸣丝之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_308_1", "鸣丝·起手", "Humming Wire: Start",
                "鸣丝之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_308", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandSpark", "HandCloud", 0x9F8FE8,
                0.94f, 2.06f, 1.6f,
                "stunned", 1.8f, 4.2f),

            // 鸣丝 · 鸣丝·变招：鸣丝之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_308_2", "鸣丝·变招", "Humming Wire: Variation",
                "鸣丝之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_308", 2, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandSpark", "HandCloud", 0x9F8FE8,
                1.00f, 2.06f, 1.8f,
                "stunned", 1.9f, 5.8f),

            // ==================== 余麻（Lingering Tingle · sprite_309）====================
            // 余麻 · 余麻·起手：余麻之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_309_1", "余麻·起手", "Lingering Tingle: Start",
                "余麻之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_309", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandCage", "HandPillar", 0x9F8FE8,
                0.94f, 2.16f, 1.6f,
                "stunned", 1.9f, 4.6f),

            // 余麻 · 余麻·变招：余麻之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_309_2", "余麻·变招", "Lingering Tingle: Variation",
                "余麻之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_309", 2, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandCage", "HandPillar", 0x9F8FE8,
                1.00f, 2.16f, 1.8f,
                "stunned", 2.1f, 6.2f),

            // ==================== 弧光（Arc Glow · sprite_310）====================
            // 弧光 · 弧光·起手：弧光之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_310_1", "弧光·起手", "Arc Glow: Start",
                "弧光之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_310", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandCloud", "HandThunder", 0x9F8FE8,
                0.94f, 1.76f, 1.6f,
                "stunned", 2.0f, 3.0f),

            // 弧光 · 弧光·变招：弧光之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_310_2", "弧光·变招", "Arc Glow: Variation",
                "弧光之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_310", 2, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandCloud", "HandThunder", 0x9F8FE8,
                1.00f, 1.76f, 1.8f,
                "stunned", 2.2f, 4.6f),

            // ==================== 闪粉（Glitter Fleck · sprite_311）====================
            // 闪粉 · 闪粉·起手：闪粉之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_311_1", "闪粉·起手", "Glitter Fleck: Start",
                "闪粉之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_311", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandPillar", "HandArc", 0x9F8FE8,
                0.94f, 1.86f, 1.6f,
                "stunned", 2.2f, 3.4f),

            // 闪粉 · 闪粉·变招：闪粉之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_311_2", "闪粉·变招", "Glitter Fleck: Variation",
                "闪粉之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_311", 2, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandPillar", "HandArc", 0x9F8FE8,
                1.00f, 1.86f, 1.8f,
                "stunned", 2.3f, 5.0f),

            // ==================== 电絮（Downy Charge · sprite_312）====================
            // 电絮 · 电絮·起手：电絮之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_312_1", "电絮·起手", "Downy Charge: Start",
                "电絮之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_312", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandThunder", "HandSpark", 0x9F8FE8,
                0.94f, 1.96f, 1.6f,
                "stunned", 2.3f, 3.8f),

            // 电絮 · 电絮·变招：电絮之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_312_2", "电絮·变招", "Downy Charge: Variation",
                "电絮之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_312", 2, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandThunder", "HandSpark", 0x9F8FE8,
                1.00f, 1.96f, 1.8f,
                "stunned", 2.4f, 5.4f),

            // ==================== 星电（Starlet Bolt · sprite_313）====================
            // 星电 · 星电·起手：星电之势化入起手，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_313_1", "星电·起手", "Starlet Bolt: Start",
                "星电之势化入起手，重在破势；收势时余波不散。",
                TechniqueId.Ranged, "sprite_313", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandArc", "HandCage", 0x9F8FE8,
                0.94f, 2.06f, 1.6f,
                "stunned", 2.4f, 4.2f),

            // 星电 · 星电·变招：星电之势化入变招，重在破势；收势时余波不散。
            new TechniqueRow(
                "tq_tf_313_2", "星电·变招", "Starlet Bolt: Variation",
                "星电之势化入变招，重在破势；收势时余波不散。",
                TechniqueId.Melee, "sprite_313", 2, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandArc", "HandCage", 0x9F8FE8,
                1.00f, 2.06f, 1.8f,
                "stunned", 2.5f, 5.8f),
        };
    }
}
