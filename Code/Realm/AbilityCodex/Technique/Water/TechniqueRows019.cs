namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 水篇 · 泉脉传承链（sprite_147~152，water_spring，链顶 Tier6 → A 级）技巧行表：24 条（每条超能 4 条，按 A 级品质配招密度）。
    /// 纯数据，不引用 Unity；事实源 verification/ability/tech_roster.json 的 water_spring。
    /// 注意：每条水系超能另挂 1 条合成领域 dm_sprite_147..152（不进本名册），单条 4+1=5 格，不超过 9 格上栏上限。
    /// 水主（sprite_146）除总揽全体水系超能之技巧（由 TechniqueLibrary 统辖关系自动涵盖）外，另持一组「御水」直控技巧 5 条（见 TechniqueRowsLordWater.cs）。
    /// </summary>
    internal static class TechniqueRows019
    {
        internal static readonly TechniqueRow[] All =
        {
            // ==================== 泉眼（Spring Eye · sprite_147）====================
            new TechniqueRow(
                "tq_quanyan_qinshi", "泉眼·沁石", "Spring Eye: Stone Seep",
                "石缝里沁出一线细泉，凝成一枚水珠弹向目标，落在衣角只洇开一小片凉痕，却叫人动作慢半拍。",
                TechniqueId.Ranged, "sprite_147", 1, 1,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterDew", "WaterNeedle", 0x8FD0F0,
                0.55f, 1.3f, 1.6f,
                "slowness", 2.5f, 4.0f),
            new TechniqueRow(
                "tq_quanyan_rungu", "泉眼·润骨", "Spring Eye: Bone Soak",
                "让泉水从伤口边上慢慢沁出来，把热毒与秽物一点点带净，伤处覆上一层薄薄的凉意。",
                TechniqueId.Boon, "sprite_147", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Heal, AbilityFxPattern.Buff,
                "WaterDew", "WaterRipple", 0x8FD0F0,
                0.55f, 1.4f, 3.0f,
                "shield", 3.0f, 8.0f),
            new TechniqueRow(
                "tq_quanyan_yinxi", "泉眼·引溪", "Spring Eye: Beckon Brook",
                "脚下湿痕一引，一道细泉顺着地势滑开，人踏着水线横移半步，落地时只剩一圈打转的水纹。",
                TechniqueId.Mobility, "sprite_147", 2, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterStream", "WaterMist", 0x7FC8F2,
                0.52f, 1.6f, 1.8f,
                "dodge", 2.5f, 7.0f),
            new TechniqueRow(
                "tq_quanyan_chunquan", "泉眼·蓄泉", "Spring Eye: Hoard Spring",
                "石缝里的泉眼被一点点掏深，在脚边蓄成一小汪清水，站在水里的人伤势慢慢收住，脚下也稳了。",
                TechniqueId.Field, "sprite_147", 3, 1,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Buff, AbilityFxPattern.Field,
                "WaterStream", "WaterRipple", 0x6FB7E8,
                0.56f, 2.2f, 4.0f,
                "shield", 3.5f, 10.0f),

            // ==================== 细涧（Thin Runnel · sprite_148）====================
            new TechniqueRow(
                "tq_xijian_raoshi", "细涧·绕石", "Thin Runnel: Round Stone",
                "一条细涧贴地游出，遇石便拐，从人侧后绕过去扫在脚踝上，凉意顺着裤脚往上爬。",
                TechniqueId.Ranged, "sprite_148", 2, 2,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterStream", "WaterNeedle", 0x6FB7E8,
                0.66f, 1.5f, 1.8f,
                "slowness", 3.0f, 4.0f),
            new TechniqueRow(
                "tq_xijian_tiegen", "细涧·贴根", "Thin Runnel: Root Hug",
                "细流贴着墙根与石根渗过去，把一片地面泡得又湿又滑，踩上去的人脚底先软了三分。",
                TechniqueId.Hex, "sprite_148", 2, 2,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "WaterStream", "WaterMist", 0x5FB4E6,
                0.64f, 1.8f, 3.0f,
                "slow", 3.2f, 8.0f),
            new TechniqueRow(
                "tq_xijian_chuanfeng", "细涧·穿缝", "Thin Runnel: Seam Seep",
                "细涧分成几股，顺着甲缝与墙缝接连渗进去，一股接着一股，缝里蓄满的水把甲片与力气一并泡软。",
                TechniqueId.Ranged, "sprite_148", 3, 2,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Chain,
                "WaterNeedle", "WaterStream", 0x4A96D2,
                0.72f, 2.0f, 2.2f,
                "weakened", 2.8f, 9.0f),
            new TechniqueRow(
                "tq_xijian_huihe", "细涧·汇河", "Thin Runnel: Join River",
                "几条细涧被引到一处，合成一片流动的浅水，水线一圈圈向外推，漫过之处脚步越来越沉。",
                TechniqueId.Field, "sprite_148", 4, 2,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Dot, AbilityFxPattern.Wave,
                "WaterStream", "WaterTide", 0x5FB4E6,
                0.68f, 2.6f, 4.5f,
                "slowness", 3.5f, 11.0f),

            // ==================== 深潭（Deep Pool · sprite_149）====================
            new TechniqueRow(
                "tq_shentan_yaqiao", "深潭·压桥", "Deep Pool: Press",
                "掌底聚出一团沉甸甸的潭水按在对方胸口，水面看着不动，压下去的却是整潭水的重量。",
                TechniqueId.Melee, "sprite_149", 3, 3,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterAbyss", "WaterRipple", 0x4A96D2,
                0.82f, 1.8f, 1.8f,
                "slow", 3.2f, 5.0f),
            new TechniqueRow(
                "tq_shentan_chenjiao", "深潭·沉脚", "Deep Pool: Sunken Feet",
                "脚下地面微微下陷，一层不见底的潭水从地底漫出，站在里面的人像被水草缠住脚踝，拔不动步。",
                TechniqueId.Hex, "sprite_149", 3, 3,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Field,
                "WaterAbyss", "WaterCurrent", 0x3375BF,
                0.78f, 2.6f, 4.0f,
                "slow", 3.8f, 10.0f),
            new TechniqueRow(
                "tq_shentan_qianya", "深潭·潜压", "Deep Pool: Under Pressure",
                "一线极深的水压从指尖贯出，不带声响也不起水花，落在护身甲上只压出一道浅浅的凹印。",
                TechniqueId.Ranged, "sprite_149", 4, 3,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "WaterNeedle", "WaterAbyss", 0x3375BF,
                0.92f, 2.2f, 2.0f,
                "weakened", 3.2f, 8.0f),
            new TechniqueRow(
                "tq_shentan_huwei", "深潭·护围", "Deep Pool: Basin Ward",
                "身周浮起一圈看不见的深水，来势越猛，撞上来时越像砸进一口深潭，劲道被吞掉大半。",
                TechniqueId.Boon, "sprite_149", 5, 3,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterAbyss", "WaterRipple", 0x4A96D2,
                0.86f, 2.0f, 5.0f,
                "shield", 5.0f, 12.0f),

            // ==================== 暗涌（Undercurrent · sprite_150）====================
            new TechniqueRow(
                "tq_anyong_tuolv", "暗涌·拖履", "Undercurrent: Cast Drag",
                "水从鞋底与衣摆缝隙里钻进去，暗暗往下拖着，人每迈一步都像踩着一条不肯放的暗流。",
                TechniqueId.Hex, "sprite_150", 4, 4,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "WaterCurrent", "WaterStream", 0x2C63A8,
                1.00f, 2.4f, 3.6f,
                "slowness", 4.0f, 10.0f),
            new TechniqueRow(
                "tq_anyong_juansha", "暗涌·卷沙", "Undercurrent: Drag Sand",
                "贴地推出一股表面看不出动静的暗流，所过之处沙石与脚步一并被卷偏，稳住的身形先被拽散了。",
                TechniqueId.Ranged, "sprite_150", 4, 4,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterCurrent", "WaterMist", 0x3375BF,
                1.05f, 2.2f, 2.2f,
                "weakened", 3.4f, 6.0f),
            new TechniqueRow(
                "tq_anyong_pokou", "暗涌·破口", "Undercurrent: Breach",
                "暗流在甲缝里转了一圈再回头一冲，表面无波，藏在水下的劲却把接缝冲开一道口子。",
                TechniqueId.Melee, "sprite_150", 5, 4,
                AbilityCostKind.Blood, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "WaterNeedle", "WaterCurrent", 0x245596,
                1.12f, 2.0f, 2.0f,
                "weakened", 3.4f, 8.0f),
            new TechniqueRow(
                "tq_anyong_fanyong", "暗涌·翻涌", "Undercurrent: Surge",
                "整片地面下的暗流被一起搅动，水从缝里一阵阵往上翻，站在上面的人被泡得越来越沉。",
                TechniqueId.Field, "sprite_150", 6, 4,
                AbilityCostKind.Environment, 0.05f,
                AbilityEffectKind.Dot, AbilityFxPattern.Wave,
                "WaterCurrent", "WaterTide", 0x2C63A8,
                1.08f, 3.2f, 5.0f,
                "slowness", 4.5f, 13.0f),

            // ==================== 江潮（River Tide · sprite_151）====================
            new TechniqueRow(
                "tq_jiangchao_paiang", "江潮·拍岸", "River Tide: Breach Wave",
                "一条江的潮头立起来拍在岸上，人被浪头推得后退几步，脚下的地也被拍得又软又滑。",
                TechniqueId.Ranged, "sprite_151", 5, 5,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterTide", "WaterCurrent", 0x2C63A8,
                1.28f, 3.0f, 2.4f,
                "slowness", 4.2f, 7.0f),
            new TechniqueRow(
                "tq_jiangchao_manan", "江潮·漫岸", "River Tide: Overbank",
                "江潮漫过堤岸铺成一片浊水，水下的泥把落脚处一点点掏空，走进来的人越走越慢。",
                TechniqueId.Hex, "sprite_151", 5, 5,
                AbilityCostKind.Environment, 0.05f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Field,
                "WaterTide", "WaterStream", 0x1E4A88,
                1.22f, 3.8f, 5.0f,
                "slowness", 3.8f, 12.0f),
            new TechniqueRow(
                "tq_jiangchao_huichao", "江潮·回潮", "River Tide: Ebb Return",
                "借着潮头退势一跃，人随潮线退开一段，等潮水再漫回来时，原地只剩一圈打转的泡沫。",
                TechniqueId.Mobility, "sprite_151", 6, 5,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterTide", "WaterRipple", 0x2C63A8,
                1.15f, 2.6f, 2.2f,
                "dodge", 4.0f, 9.0f),
            new TechniqueRow(
                "tq_jiangchao_chongdi", "江潮·冲堤", "River Tide: Dike Break",
                "把整条江的势收在掌前再一下推出，像决了口子的堤，撞上的人连甲带人一起被冲得倒退。",
                TechniqueId.Melee, "sprite_151", 7, 5,
                AbilityCostKind.Blood, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterTide", "WaterDeluge", 0x245596,
                1.42f, 3.2f, 2.2f,
                "weakened", 4.2f, 10.0f),

            // ==================== 沧海（Boundless Sea · sprite_152）====================
            new TechniqueRow(
                "tq_canghai_naichuan", "沧海·纳川", "Boundless Sea: Receive Streams",
                "四方水气一同往身上收拢，在体表积成一层深海般的沉重水膜，来势再猛，落上来也只是一声闷响。",
                TechniqueId.Boon, "sprite_152", 6, 6,
                AbilityCostKind.Lifespan, 0.04f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterDeluge", "WaterRipple", 0x1E4A88,
                1.50f, 3.0f, 6.0f,
                "shield", 6.0f, 14.0f),
            new TechniqueRow(
                "tq_canghai_chenluo", "沧海·沉落", "Boundless Sea: Sink",
                "一片海水的重量被凝在一点上落下，落地时才知不是一滴水，是整片海压了下来。",
                TechniqueId.Ranged, "sprite_152", 6, 6,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterDeluge", "WaterTide", 0x1E4A88,
                1.62f, 4.0f, 2.6f,
                "slowness", 5.0f, 10.0f),
            new TechniqueRow(
                "tq_canghai_zeyuan", "沧海·泽原", "Boundless Sea: Flood Plain",
                "海水漫过原野，把一整片地界化成泽国，水线一浪接一浪地推，泽中一切都被泡得沉了下去。",
                TechniqueId.Field, "sprite_152", 7, 6,
                AbilityCostKind.Environment, 0.06f,
                AbilityEffectKind.Dot, AbilityFxPattern.Wave,
                "WaterDeluge", "WaterTide", 0x245596,
                1.55f, 4.6f, 6.0f,
                "slowness", 5.2f, 14.0f),
            new TechniqueRow(
                "tq_canghai_guizhen", "沧海·归真", "Boundless Sea: Return",
                "万流归海之后，海水把身上所有的浊气与伤一并洗去，只留下沉静下来的一身完整。",
                TechniqueId.Boon, "sprite_152", 8, 6,
                AbilityCostKind.Lifespan, 0.06f,
                AbilityEffectKind.Utility, AbilityFxPattern.Buff,
                "WaterVoidsea", "WaterDeluge", 0x8FD0F0,
                1.45f, 3.0f, 5.0f,
                "shield", 5.0f, 16.0f),
        };
    }
}