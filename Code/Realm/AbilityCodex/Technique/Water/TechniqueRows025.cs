namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 水篇 · 同源超能扩展技巧行（第 6 批，36 条）：纯数据，不引用 Unity；由 tools/gen_water_126.py 生成。
    /// </summary>
    internal static class TechniqueRows025
    {
        internal static readonly TechniqueRow[] All =
        {
            // 特征技 · 决堤·溃口：岸线撕开一道缺口，积存的黑水顺着缺口一涌而下，水头带着泥团撞向目标，来势又急又沉。
            new TechniqueRow(
                "tq_juedi_pukou", "决堤·溃口", "Levee Break: Breach",
                "岸线撕开一道缺口，积存的黑水顺着缺口一涌而下，水头带着泥团撞向目标，来势又急又沉。",
                TechniqueId.Ranged, "sprite_230", 4, 4,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterDeluge", "WaterTide", 0x3375BF,
                1.25f, 2.8f, 2.0f,
                "weakened", 2.5f, 5.5f),

            // 控制技 · 决堤·溃拦：跟进的水势一程撞一程，把对方拦在身前的阻碍逐道冲开，人被水头拦腰撞偏。
            new TechniqueRow(
                "tq_juedi_kuailan", "决堤·溃拦", "Levee Break: Sweep",
                "跟进的水势一程撞一程，把对方拦在身前的阻碍逐道冲开，人被水头拦腰撞偏。",
                TechniqueId.Hex, "sprite_230", 4, 4,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Chain,
                "WaterDeluge", "WaterTide", 0x4E97C4,
                1.15f, 2.2f, 2.2f,
                "stunned", 2.5f, 8.0f),

            // 终结技 · 决堤·劈横：溃水收成一道横劈的水脊，从侧面扫过近身的人，把对方逼出缺口一侧。
            new TechniqueRow(
                "tq_juedi_piheng", "决堤·劈横", "Levee Break: Cross Slash",
                "溃水收成一道横劈的水脊，从侧面扫过近身的人，把对方逼出缺口一侧。",
                TechniqueId.Melee, "sprite_230", 5, 4,
                AbilityCostKind.Soul, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "WaterDeluge", "WaterTide", 0x2C63A8,
                1.3f, 2.1f, 1.6f,
                "slowness", 2.5f, 10.0f),

            // 普攻起手 · 洪峰·压顶：一道最高的水头压着碎木泥草推过来，正面顶住目标，对方连退数步，脚下被水冲得站不住。
            new TechniqueRow(
                "tq_hongfeng_yading", "洪峰·压顶", "Flood Crest: Weighted Peak",
                "一道最高的水头压着碎木泥草推过来，正面顶住目标，对方连退数步，脚下被水冲得站不住。",
                TechniqueId.Ranged, "sprite_231", 5, 5,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterDeluge", "WaterAbyss", 0x2C63A8,
                1.5f, 2.8f, 2.2f,
                "weakened", 3.0f, 6.0f),

            // 控制技 · 洪峰·裹绕：峰头两侧的水沫裹住对方，一圈缠着一圈，把护身的水气冲得七零八落，手脚被水意绊住。
            new TechniqueRow(
                "tq_hongfeng_guoniao", "洪峰·裹绕", "Flood Crest: Enclose",
                "峰头两侧的水沫裹住对方，一圈缠着一圈，把护身的水气冲得七零八落，手脚被水意绊住。",
                TechniqueId.Hex, "sprite_231", 5, 5,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "WaterDeluge", "WaterAbyss", 0x3375BF,
                1.4f, 2.1f, 2.4f,
                "slowness", 3.0f, 8.5f),

            // 终结技 · 洪峰·泄注：峰头攒下的余力化作一道水注泼出，把挡在前头的最后一层水气冲散，余势未尽。
            new TechniqueRow(
                "tq_hongfeng_xiezhu", "洪峰·泄注", "Flood Crest: Discharge",
                "峰头攒下的余力化作一道水注泼出，把挡在前头的最后一层水气冲散，余势未尽。",
                TechniqueId.Summon, "sprite_231", 6, 5,
                AbilityCostKind.Lifespan, 0.03f,
                AbilityEffectKind.Summon, AbilityFxPattern.Summon,
                "WaterDeluge", "WaterAbyss", 0x1E4A88,
                1.55f, 2.2f, 2.0f,
                null, 0f, 11.0f),

            // 特征技 · 涡眼·转搅：水面旋成一圈同心纹，涡势卷着近身的水打转，被扫中的人跟着偏了步子，脚下踩不稳。
            new TechniqueRow(
                "tq_woyan_zhuanjiao", "涡眼·转搅", "Whirl Eye: Churn",
                "水面旋成一圈同心纹，涡势卷着近身的水打转，被扫中的人跟着偏了步子，脚下踩不稳。",
                TechniqueId.Ranged, "sprite_232", 5, 5,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterAbyss", "WaterUndertow", 0x1E4A88,
                1.5f, 2.4f, 2.2f,
                "slow", 2.5f, 5.5f),

            // 控制技 · 涡眼·吸边：涡边一股收势把对方往眼心一带，腿脚被旋力拽住，越靠近越收不住脚步。
            new TechniqueRow(
                "tq_woyan_xiandiao", "涡眼·吸边", "Whirl Eye: Draw In",
                "涡边一股收势把对方往眼心一带，腿脚被旋力拽住，越靠近越收不住脚步。",
                TechniqueId.Hex, "sprite_232", 5, 5,
                AbilityCostKind.Memory, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterAbyss", "WaterUndertow", 0x2C63A8,
                1.4f, 2.0f, 2.4f,
                "ds_rooted", 3.0f, 8.5f),

            // 终结技 · 涡眼·目识：涡心那点黑寂定定对着目标，像在静静看过来，对方心神一滞，动作跟着慢了半拍。
            new TechniqueRow(
                "tq_woyan_mushi", "涡眼·目识", "Whirl Eye: Gaze",
                "涡心那点黑寂定定对着目标，像在静静看过来，对方心神一滞，动作跟着慢了半拍。",
                TechniqueId.Oracle, "sprite_232", 6, 5,
                AbilityCostKind.Soul, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Beam,
                "WaterAbyss", "WaterUndertow", 0x3375BF,
                1.5f, 1.8f, 1.8f,
                "stunned", 2.0f, 10.0f),

            // 普攻起手 · 渊口·开缝：指前一引，水面裂开细黑一线，暗水弹珠般直射目标，擦过衣摆时带走一步迟缓。
            new TechniqueRow(
                "tq_yuankou_kaifeng", "渊口·开缝", "Abyss Mouth: Crack",
                "指前一引，水面裂开细黑一线，暗水弹珠般直射目标，擦过衣摆时带走一步迟缓。",
                TechniqueId.Ranged, "sprite_233", 1, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterAbyss", "WaterUndertow", 0x4E7E96,
                0.8f, 1.3f, 1.5f,
                "slowness", 2.0f, 4.0f),

            // 控制技 · 渊口·衔流：裂口贴着目标脚踝一含，细流缠上足胫，把人脚步衔住，越挣越难拔腿。
            new TechniqueRow(
                "tq_yuankou_xianliu", "渊口·衔流", "Abyss Mouth: Hold Current",
                "裂口贴着目标脚踝一含，细流缠上足胫，把人脚步衔住，越挣越难拔腿。",
                TechniqueId.Hex, "sprite_233", 3, 1,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterAbyss", "WaterUndertow", 0x436373,
                0.85f, 1.4f, 2.0f,
                "slowness", 2.5f, 8.0f),

            // 护体技 · 渊口·含潮：周身水意收成一层薄膜，像被深渊含在口中，替人兜住迎面袭来的一两分力道。
            new TechniqueRow(
                "tq_yuankou_hanchao", "渊口·含潮", "Abyss Mouth: Hold Tide",
                "周身水意收成一层薄膜，像被深渊含在口中，替人兜住迎面袭来的一两分力道。",
                TechniqueId.Boon, "sprite_233", 1, 1,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterAbyss", "WaterUndertow", 0x5E97B0,
                0.9f, 1.3f, 2.2f,
                "shield", 2.5f, 8.0f),

            // 身法技 · 渊口·遁隙：身形顺着裂口的暗隙滑出半步，借回流之势挪到侧旁，避开正面扑来的势头。
            new TechniqueRow(
                "tq_yuankou_dunxi", "渊口·遁隙", "Abyss Mouth: Slip Gap",
                "身形顺着裂口的暗隙滑出半步，借回流之势挪到侧旁，避开正面扑来的势头。",
                TechniqueId.Mobility, "sprite_233", 5, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterAbyss", "WaterUndertow", 0x75B1C8,
                1.0f, 1.5f, 1.4f,
                null, 0f, 10.0f),

            // 普攻起手 · 渊流·贴底：一道潜流贴底射出，沿地面直趋目标，触手便拖慢对方出招的节奏。
            new TechniqueRow(
                "tq_yuanliu_tiedi", "渊流·贴底", "Abyss Current: Along Bottom",
                "一道潜流贴底射出，沿地面直趋目标，触手便拖慢对方出招的节奏。",
                TechniqueId.Ranged, "sprite_234", 2, 2,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "WaterCurrent", "WaterUndertow", 0x4E7E96,
                0.85f, 1.4f, 1.6f,
                "slowness", 2.0f, 4.0f),

            // 特征技 · 渊流·绕踝：潜流绕上对方脚踝，一圈圈缠紧，让手脚发软、使力发飘，攻势也跟着散。
            new TechniqueRow(
                "tq_yuanliu_raohuai", "渊流·绕踝", "Abyss Current: Around Ankle",
                "潜流绕上对方脚踝，一圈圈缠紧，让手脚发软、使力发飘，攻势也跟着散。",
                TechniqueId.Hex, "sprite_234", 4, 2,
                AbilityCostKind.Memory, 0.04f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Chain,
                "WaterCurrent", "WaterUndertow", 0x436373,
                0.95f, 1.5f, 2.4f,
                "weakened", 3.0f, 8.0f),

            // 护体技 · 渊流·裹身：暗流裹住自身，像深水围在身侧，替人隔开半丈内的碰撞，脚步仍可进退。
            new TechniqueRow(
                "tq_yuanliu_guoshen", "渊流·裹身", "Abyss Current: Wrap Body",
                "暗流裹住自身，像深水围在身侧，替人隔开半丈内的碰撞，脚步仍可进退。",
                TechniqueId.Boon, "sprite_234", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterCurrent", "WaterUndertow", 0x5E97B0,
                0.95f, 1.4f, 2.3f,
                "shield", 2.5f, 8.0f),

            // 终结技 · 渊流·截流：潜流自侧方截断去路，水线成刃横斩而过，趁对方滞涩时收束这一技。
            new TechniqueRow(
                "tq_yuanliu_jieliu", "渊流·截流", "Abyss Current: Cut Flow",
                "潜流自侧方截断去路，水线成刃横斩而过，趁对方滞涩时收束这一技。",
                TechniqueId.Melee, "sprite_234", 6, 2,
                AbilityCostKind.Blood, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "WaterCurrent", "WaterUndertow", 0x75B1C8,
                1.15f, 1.6f, 1.6f,
                null, 0f, 12.0f),

            // 控制技 · 渊压·沉肩：四周水压骤然下沉，压得近处众人肩头一沉，脚步齐齐慢下半拍。
            new TechniqueRow(
                "tq_yuanya_chenjian", "渊压·沉肩", "Abyss Pressure: Sink Shoulder",
                "四周水压骤然下沉，压得近处众人肩头一沉，脚步齐齐慢下半拍。",
                TechniqueId.Hex, "sprite_235", 3, 3,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Control, AbilityFxPattern.Wave,
                "WaterVoidsea", "WaterAbyss", 0x4E7E96,
                0.95f, 1.8f, 2.2f,
                "slowness", 3.0f, 8.0f),

            // 特征技 · 渊压·挫骨：一道重压直点目标，顺着肩骨往下压，令其皮肉发软、力道提不起来。
            new TechniqueRow(
                "tq_yuanya_cuogu", "渊压·挫骨", "Abyss Pressure: Grind Bone",
                "一道重压直点目标，顺着肩骨往下压，令其皮肉发软、力道提不起来。",
                TechniqueId.Ranged, "sprite_235", 5, 3,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Projectile,
                "WaterVoidsea", "WaterAbyss", 0x436373,
                1.0f, 1.5f, 2.0f,
                "weakened", 2.5f, 8.0f),

            // 护体技 · 渊压·承压：自身沉下心神承接水压，身外覆一层承压的水膜，硬接正面冲撞时不易散架。
            new TechniqueRow(
                "tq_yuanya_chengya", "渊压·承压", "Abyss Pressure: Bear Weight",
                "自身沉下心神承接水压，身外覆一层承压的水膜，硬接正面冲撞时不易散架。",
                TechniqueId.Boon, "sprite_235", 3, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterVoidsea", "WaterAbyss", 0x5E97B0,
                1.0f, 1.5f, 2.5f,
                "shield", 3.0f, 8.0f),

            // 终结技 · 渊压·压顶：水压自头顶整片压下，成一团沉力砸向目标，趁对方被压得俯身时收势。
            new TechniqueRow(
                "tq_yuanya_yading", "渊压·压顶", "Abyss Pressure: Overhead",
                "水压自头顶整片压下，成一团沉力砸向目标，趁对方被压得俯身时收势。",
                TechniqueId.Melee, "sprite_235", 7, 3,
                AbilityCostKind.Blood, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterVoidsea", "WaterAbyss", 0x75B1C8,
                1.25f, 1.7f, 1.8f,
                null, 0f, 12.0f),

            // 控制技 · 渊涡·卷足：脚下暗涡旋起，卷住近处来人的脚踝往中心拖，足下一步被绊住挪不开。
            new TechniqueRow(
                "tq_yuanwo_juanzu", "渊涡·卷足", "Abyss Whirl: Drag Feet",
                "脚下暗涡旋起，卷住近处来人的脚踝往中心拖，足下一步被绊住挪不开。",
                TechniqueId.Hex, "sprite_236", 4, 4,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Control, AbilityFxPattern.Chain,
                "WaterUndertow", "WaterVoidsea", 0x4E7E96,
                1.0f, 1.8f, 2.4f,
                "ds_rooted", 3.0f, 8.0f),

            // 特征技 · 渊涡·旋刺：涡中甩出一道旋流水刺，直取目标，落点带着涡旋的韧劲，擦过即滞足。
            new TechniqueRow(
                "tq_yuanwo_xuanci", "渊涡·旋刺", "Abyss Whirl: Spun Sting",
                "涡中甩出一道旋流水刺，直取目标，落点带着涡旋的韧劲，擦过即滞足。",
                TechniqueId.Ranged, "sprite_236", 6, 4,
                AbilityCostKind.Memory, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterUndertow", "WaterVoidsea", 0x436373,
                1.05f, 1.5f, 1.6f,
                "slowness", 2.0f, 6.0f),

            // 身法技 · 渊涡·借旋：借暗涡的回转之势转身挪步，顺着旋力滑到侧后，脱出正面绞缠。
            new TechniqueRow(
                "tq_yuanwo_jiexuan", "渊涡·借旋", "Abyss Whirl: Ride Spin",
                "借暗涡的回转之势转身挪步，顺着旋力滑到侧后，脱出正面绞缠。",
                TechniqueId.Mobility, "sprite_236", 4, 4,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterUndertow", "WaterVoidsea", 0x5E97B0,
                1.05f, 1.6f, 1.5f,
                null, 0f, 10.0f),

            // 终结技 · 渊涡·绞心：暗涡收紧成绞，把围困处的水一同拧向中心，趁人被拖偏时结出这一击。
            new TechniqueRow(
                "tq_yuanwo_jiaoxin", "渊涡·绞心", "Abyss Whirl: Twist Core",
                "暗涡收紧成绞，把围困处的水一同拧向中心，趁人被拖偏时结出这一击。",
                TechniqueId.Melee, "sprite_236", 8, 4,
                AbilityCostKind.Blood, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "WaterUndertow", "WaterVoidsea", 0x75B1C8,
                1.3f, 1.7f, 1.8f,
                null, 0f, 12.0f),

            // 普攻起手 · 渊潮·倒卷：黑潮自低处倒卷上来，成排浪头推向目标，浪过处脚步散乱，步履迟滞。
            new TechniqueRow(
                "tq_yuanchao_daojuan", "渊潮·倒卷", "Abyss Tide: Roll Back",
                "黑潮自低处倒卷上来，成排浪头推向目标，浪过处脚步散乱，步履迟滞。",
                TechniqueId.Ranged, "sprite_237", 5, 5,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterTide", "WaterAbyss", 0x4E7E96,
                1.15f, 2.0f, 2.0f,
                "slowness", 2.5f, 5.0f),

            // 控制技 · 渊潮·拍懵：潮头正面撞向目标，水浪拍在身上，令其短暂失神，动作一滞。
            new TechniqueRow(
                "tq_yuanchao_paimeng", "渊潮·拍懵", "Abyss Tide: Stun Strike",
                "潮头正面撞向目标，水浪拍在身上，令其短暂失神，动作一滞。",
                TechniqueId.Hex, "sprite_237", 6, 5,
                AbilityCostKind.Blood, 0.05f,
                AbilityEffectKind.Control, AbilityFxPattern.Beam,
                "WaterTide", "WaterAbyss", 0x436373,
                1.2f, 1.6f, 1.8f,
                "stunned", 1.5f, 9.0f),

            // 护体技 · 渊潮·裹浪：身外卷起一层回浪，像潮水裹住身躯，替人兜住袭来的攻势，浪膜不散。
            new TechniqueRow(
                "tq_yuanchao_gulang", "渊潮·裹浪", "Abyss Tide: Swell Wrap",
                "身外卷起一层回浪，像潮水裹住身躯，替人兜住袭来的攻势，浪膜不散。",
                TechniqueId.Boon, "sprite_237", 5, 5,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterTide", "WaterAbyss", 0x5E97B0,
                1.15f, 1.6f, 2.6f,
                "shield", 3.0f, 8.0f),

            // 终结技 · 渊潮·没顶：层层黑潮涌上，罩向目标头顶，余浪漫过肩背，在收势时把人按在潮里。
            new TechniqueRow(
                "tq_yuanchao_moding", "渊潮·没顶", "Abyss Tide: Overhead",
                "层层黑潮涌上，罩向目标头顶，余浪漫过肩背，在收势时把人按在潮里。",
                TechniqueId.Melee, "sprite_237", 8, 5,
                AbilityCostKind.Lifespan, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterTide", "WaterAbyss", 0x75B1C8,
                1.45f, 1.9f, 2.2f,
                "slowness", 2.5f, 13.0f),

            // 特征技 · 渊海·沉身：心念往下一沉，周身覆起深海般的水壳，把自家护住，外界冲击先撞上这层海。
            new TechniqueRow(
                "tq_yuanhai_chenshen", "渊海·沉身", "Abyss Sea: Sink Body",
                "心念往下一沉，周身覆起深海般的水壳，把自家护住，外界冲击先撞上这层海。",
                TechniqueId.Boon, "sprite_238", 6, 6,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterVoidsea", "WaterTide", 0x5E97B0,
                1.2f, 1.7f, 2.8f,
                "shield", 3.5f, 8.0f),

            // 控制技 · 渊海·压域：深海威压向外铺开，近处水面一齐压低，把环伺的人压得脚步放缓、不敢靠近。
            new TechniqueRow(
                "tq_yuanhai_yayu", "渊海·压域", "Abyss Sea: Press Field",
                "深海威压向外铺开，近处水面一齐压低，把环伺的人压得脚步放缓、不敢靠近。",
                TechniqueId.Hex, "sprite_238", 7, 6,
                AbilityCostKind.Soul, 0.04f,
                AbilityEffectKind.Control, AbilityFxPattern.Wave,
                "WaterVoidsea", "WaterTide", 0x436373,
                1.25f, 2.2f, 2.6f,
                "slowness", 3.0f, 10.0f),

            // 身法技 · 渊海·潜渡：身形贴着深水潜走一段，顺着暗流横移到另一侧，水面只留下一道浅痕。
            new TechniqueRow(
                "tq_yuanhai_qiandu", "渊海·潜渡", "Abyss Sea: Underwater Cross",
                "身形贴着深水潜走一段，顺着暗流横移到另一侧，水面只留下一道浅痕。",
                TechniqueId.Mobility, "sprite_238", 6, 6,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Move, AbilityFxPattern.Burst,
                "WaterVoidsea", "WaterTide", 0x75B1C8,
                1.2f, 1.8f, 1.8f,
                null, 0f, 10.0f),

            // 终结技 · 渊海·倾压：整片深海的重量倾压而下，砸向目标，收势时四周水压一并收拢。
            new TechniqueRow(
                "tq_yuanhai_qingya", "渊海·倾压", "Abyss Sea: Pour Weight",
                "整片深海的重量倾压而下，砸向目标，收势时四周水压一并收拢。",
                TechniqueId.Melee, "sprite_238", 8, 6,
                AbilityCostKind.Blood, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterVoidsea", "WaterTide", 0x8FC9DC,
                1.5f, 2.0f, 2.2f,
                null, 0f, 14.0f),

            // 特征技 · 归流·回源：散出的水意折回自身，顺着来路回流，润养耗损的气力，让人缓过一口气。
            new TechniqueRow(
                "tq_guiliu_huiyuan", "归流·回源", "Homeflow: Return Source",
                "散出的水意折回自身，顺着来路回流，润养耗损的气力，让人缓过一口气。",
                TechniqueId.Boon, "sprite_239", 6, 6,
                AbilityCostKind.Memory, 0.03f,
                AbilityEffectKind.Heal, AbilityFxPattern.Buff,
                "WaterStream", "WaterRipple", 0x8FC9DC,
                1.1f, 1.5f, 2.6f,
                null, 0f, 8.0f),

            // 变化技 · 归流·绕身：回流绕着自身盘成一圈，水痕贴身游走，令来招擦着身侧滑开，不易沾身。
            new TechniqueRow(
                "tq_guiliu_raoshen", "归流·绕身", "Homeflow: Circle Body",
                "回流绕着自身盘成一圈，水痕贴身游走，令来招擦着身侧滑开，不易沾身。",
                TechniqueId.Hex, "sprite_239", 7, 6,
                AbilityCostKind.Emotion, 0.03f,
                AbilityEffectKind.Utility, AbilityFxPattern.Attach,
                "WaterStream", "WaterRipple", 0x75B1C8,
                1.15f, 1.6f, 2.4f,
                "dodge", 2.5f, 9.0f),

            // 身法技 · 归流·折道：身形随回流折向来路，顺着熟悉的水道滑出一段，脱开被困的位置。
            new TechniqueRow(
                "tq_guiliu_zhedao", "归流·折道", "Homeflow: Bend Path",
                "身形随回流折向来路，顺着熟悉的水道滑出一段，脱开被困的位置。",
                TechniqueId.Mobility, "sprite_239", 6, 6,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterStream", "WaterRipple", 0x9FDCEA,
                1.1f, 1.7f, 1.6f,
                null, 0f, 10.0f),
        };
    }
}
