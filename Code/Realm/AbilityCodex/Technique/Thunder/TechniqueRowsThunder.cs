namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 雷系样板 · 技巧行表（sprite_282..290，thunder_ 前缀，样板 9 条各 2 条，雷主另持 2 条直控；本轮再补 3 条雷主直控（聚雷/驱雷/万雷），共 21 条）。
    /// 纯数据，不引用 Unity；口径同火/水名册：门槛 1~13、阶位 1~6、半径 1.2~7、状态全在白名单内。
    /// 每条雷系超能另挂 1 条合成领域 dm_sprite_282..290（不进本名册），单条 2+1=3 格，不超过 9 格上栏上限。
    /// </summary>
    internal static class TechniqueRowsThunder
    {
        internal static readonly TechniqueRow[] All =
        {
            // ==================== 电弧指（Arc Touch · sprite_282）====================
            new TechniqueRow(
                "tq_arc_slash", "电弧指·触筋", "Arc Touch: Nerve Jab",
                "贴身一指点出，细电顺着指节麻上对方手臂，被触中的人半边身子一僵。",
                TechniqueId.Melee, "sprite_282", 1, 1,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "HandThunder", "HandArc", 0xC9B8FF,
                0.85f, 1.5f, 0.8f,
                "stunned", 1.5f, 3.0f),
            new TechniqueRow(
                "tq_arc_shot", "电弧指·弹指", "Arc Touch: Flick",
                "指缝一弹，一小团电芒脱手射向目标，落点炸开一圈麻意，叫人脚步发沉。",
                TechniqueId.Ranged, "sprite_282", 1, 1,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandThunder", "HandSpark", 0xC9B8FF,
                0.90f, 1.8f, 1.0f,
                "stunned", 1.2f, 4.0f),

            // ==================== 落雷（Thunder Drop · sprite_283）====================
            new TechniqueRow(
                "tq_drop_launch", "落雷·坠下", "Thunder Drop: Fall",
                "掌心雷意一撒手，直坠向目标，落地一声轻响，麻意在身子里窜开一截。",
                TechniqueId.Ranged, "sprite_283", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandThunder", "HandSpark", 0x9FA8FF,
                1.05f, 2.2f, 1.2f,
                "stunned", 2.0f, 5.0f),
            new TechniqueRow(
                "tq_drop_beam", "落雷·贯殛", "Thunder Drop: Bolt",
                "雷意拉成一线光殛贯向目标，窄而快，中者肩背一麻、抬手慢半拍。",
                TechniqueId.Ranged, "sprite_283", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandThunder", "HandArc", 0x9FA8FF,
                1.00f, 2.0f, 1.0f,
                "stunned", 1.8f, 5.0f),

            // ==================== 连锁闪（Chain Spark · sprite_284）====================
            new TechniqueRow(
                "tq_chain_leap", "连锁闪·串跳", "Chain Spark: Leap",
                "电意不作单发，在近处几人之间一跳一跳地串，每跳一次麻意添一分，脚步随之发沉。",
                TechniqueId.Ranged, "sprite_284", 3, 3,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "HandArc", "HandSpark", 0x8FD8FF,
                0.90f, 2.8f, 3.0f,
                "slowness", 2.5f, 6.0f),
            new TechniqueRow(
                "tq_chain_dart", "连锁闪·窜身", "Chain Spark: Dart",
                "贴身电意顺着兵器窜出去，沿对方甲缝游走一圈，麻得人一时使不上力。",
                TechniqueId.Melee, "sprite_284", 3, 3,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "HandArc", "HandCage", 0x8FD8FF,
                0.85f, 1.8f, 2.5f,
                "slowness", 2.0f, 5.0f),

            // ==================== 麻索（Nerve Lash · sprite_285）====================
            new TechniqueRow(
                "tq_lash_wrap", "麻索·缠筋", "Nerve Lash: Bind",
                "细电甩出去像一根软索，缠上对方关节来回麻窜，被缠住的人手脚不听使唤。",
                TechniqueId.Hex, "sprite_285", 4, 3,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandThunder", "HandCage", 0xB08FE8,
                0.80f, 2.4f, 3.0f,
                "stunned", 3.0f, 7.0f),
            new TechniqueRow(
                "tq_lash_trip", "麻索·绊足", "Nerve Lash: Trip",
                "一道低电扫向脚踝，绊得人一个趔趄，脚下像被无形的索扣住，一时拔不起来。",
                TechniqueId.Ranged, "sprite_285", 4, 3,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandThunder", "HandCage", 0xB08FE8,
                0.75f, 2.2f, 2.5f,
                "ds_rooted", 2.5f, 7.0f),

            // ==================== 雷云覆顶（Storm Cloud Veil · sprite_286）====================
            new TechniqueRow(
                "tq_cloud_veil", "雷云·压顶", "Storm Cloud: Veil",
                "头顶压开一团低沉雷云，云下偶有细电游走，站在云底的人一直发麻、动作慢下半拍。",
                TechniqueId.Field, "sprite_286", 5, 4,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandCloud", "HandSpark", 0x7E86C9,
                0.95f, 4.2f, 5.0f,
                "slowness", 4.0f, 10.0f),
            new TechniqueRow(
                "tq_cloud_drizzle", "雷云·雨点", "Storm Cloud: Drizzle",
                "云底洒下几星细电，落在身上麻痒一片，叫人专注不起来、出手发飘。",
                TechniqueId.Hex, "sprite_286", 5, 4,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Wave,
                "HandCloud", "HandSpark", 0x7E86C9,
                0.70f, 2.8f, 3.0f,
                "slowness", 3.0f, 8.0f),

            // ==================== 雷躯（Lightning Veins · sprite_287）====================
            new TechniqueRow(
                "tq_veins_guard", "雷躯·护脉", "Lightning Veins: Guard",
                "电意顺着经络爬遍周身，皮下细光流转，外来的劲撞上来先被麻电导开卸去。",
                TechniqueId.Boon, "sprite_287", 6, 5,
                AbilityCostKind.Blood, 0.04f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandThunder", "HandArc", 0xD8C8FF,
                1.20f, 2.0f, 3.5f,
                "shield", 3.5f, 9.0f),
            new TechniqueRow(
                "tq_veins_charge", "雷躯·聚劲", "Lightning Veins: Charge",
                "雷意在经脉里越聚越足，气血一涌，出手都带起一阵麻人的劲。",
                TechniqueId.Boon, "sprite_287", 6, 5,
                AbilityCostKind.Blood, 0.04f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandThunder", "HandArc", 0xD8C8FF,
                1.10f, 1.8f, 3.0f,
                "rage", 3.0f, 9.0f),

            // ==================== 踏雷行（Thunderstep · sprite_288）====================
            new TechniqueRow(
                "tq_step_dash", "踏雷·窜步", "Thunderstep: Dash",
                "脚下一点电意，人贴着地面窜出一大截，落点残电未散，身形快过视线。",
                TechniqueId.Mobility, "sprite_288", 7, 5,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandSpark", "HandArc", 0xC8F0FF,
                0.70f, 3.0f, 3.0f,
                "dodge", 3.0f, 6.0f),
            new TechniqueRow(
                "tq_step_afterglow", "踏雷·残痕", "Thunderstep: Afterglow",
                "移位后落点留一道未熄的雷痕，追上来的人踩上去，先麻一下慢上半步。",
                TechniqueId.Boon, "sprite_288", 7, 5,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "HandSpark", "HandArc", 0xC8F0FF,
                0.60f, 2.6f, 2.0f,
                "dodge", 2.0f, 7.0f),

            // ==================== 雷柱镇（Pillar Suppression · sprite_289）====================
            new TechniqueRow(
                "tq_pillar_strike", "雷柱·贯顶", "Pillar: Strike",
                "一线粗雷自上贯下，砸成一根电柱，柱内雷力反复震打，压得里头的人半跪难起。",
                TechniqueId.Ranged, "sprite_289", 8, 6,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandThunder", "HandPillar", 0x9F8FE8,
                1.85f, 3.4f, 3.0f,
                "stunned", 3.5f, 12.0f),
            new TechniqueRow(
                "tq_pillar_pin", "雷柱·镇场", "Pillar: Pin",
                "电柱立起不散，柱内麻意一阵阵压住，被困的人挣不脱，只能站着挨震。",
                TechniqueId.Field, "sprite_289", 8, 6,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Control, AbilityFxPattern.Beam,
                "HandThunder", "HandPillar", 0x9F8FE8,
                1.50f, 3.0f, 3.0f,
                "stunned", 2.5f, 12.0f),

            // ==================== 雷主（Thunder Lord · sprite_290）直控 ====================
            new TechniqueRow(
                "tq_lord_command", "雷主·御雷", "Thunder Lord: Command",
                "雷主抬手一压，周身浮起一层雷光护持，远近窜动的电光都听他号令。",
                TechniqueId.Boon, "sprite_290", 9, 6,
                AbilityCostKind.Soul, 0.06f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandThunder", "HandCloud", 0xE8E0FF,
                1.60f, 3.0f, 3.0f,
                "shield", 3.0f, 10.0f),
            new TechniqueRow(
                "tq_lord_summon", "雷主·听雷", "Thunder Lord: Summon",
                "一声令下，几缕残雷自行窜出，在敌群之间来回串击，所过之处一片麻软。",
                TechniqueId.Ranged, "sprite_290", 9, 6,
                AbilityCostKind.Soul, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Chain,
                "HandThunder", "HandCloud", 0xE8E0FF,
                2.20f, 4.5f, 4.0f,
                "stunned", 4.0f, 12.0f),
            // <<T290_EXTRA_START>>
            // 雷主直控 · 雷主·聚雷
            // 雷主 · 雷主·聚雷：雷主直控之术：聚雷，以主宰之威收束雷霆，落处自有回响。
            new TechniqueRow(
                "tq_zhulei_julei", "雷主·聚雷", "Thunder Lord: Gather Thunder",
                "雷主直控之术：聚雷，以主宰之威收束雷霆，落处自有回响。",
                TechniqueId.Ranged, "sprite_290", 10, 1,
                AbilityCostKind.Soul, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandSpark", "HandCloud", 0x9F8FE8,
                1.06f, 1.76f, 1.9f,
                "stunned", 2.5f, 6.2f),

            // 雷主直控 · 雷主·驱雷
            // 雷主 · 雷主·驱雷：雷主直控之术：驱雷，以主宰之威收束雷霆，落处自有回响。
            new TechniqueRow(
                "tq_zhulei_qulei", "雷主·驱雷", "Thunder Lord: Drive Thunder",
                "雷主直控之术：驱雷，以主宰之威收束雷霆，落处自有回响。",
                TechniqueId.Ranged, "sprite_290", 10, 1,
                AbilityCostKind.Soul, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandSpark", "HandCloud", 0x9F8FE8,
                1.12f, 1.76f, 2.1f,
                "slowness", 2.6f, 7.8f),

            // 雷主直控 · 雷主·万雷
            // 雷主 · 雷主·万雷：雷主直控之术：万雷，以主宰之威收束雷霆，落处自有回响。
            new TechniqueRow(
                "tq_zhulei_wanlei", "雷主·万雷", "Thunder Lord: Myriad Thunder",
                "雷主直控之术：万雷，以主宰之威收束雷霆，落处自有回响。",
                TechniqueId.Ranged, "sprite_290", 11, 1,
                AbilityCostKind.Soul, 0.10f,
                AbilityEffectKind.Damage, AbilityFxPattern.Summon,
                "HandSpark", "HandCloud", 0x9F8FE8,
                1.18f, 1.76f, 2.2f,
                "stunned", 2.8f, 9.4f),
            // <<T290_EXTRA_END>>
        };
    }
}
