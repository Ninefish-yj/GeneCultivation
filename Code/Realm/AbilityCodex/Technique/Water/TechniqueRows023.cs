namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 水篇 · 同源超能扩展技巧行（第 4 批，36 条）：纯数据，不引用 Unity；由 tools/gen_water_126.py 生成。
    /// </summary>
    internal static class TechniqueRows023
    {
        internal static readonly TechniqueRow[] All =
        {
            // 普攻起手 · 回水·倒卷：一股贴底的倒流往回卷去，扯住目标下盘，把人向后带得一个趔趄。
            new TechniqueRow(
                "tq_huisui_daojuan", "回水·倒卷", "Backwater: Reverse Sweep",
                "一股贴底的倒流往回卷去，扯住目标下盘，把人向后带得一个趔趄。",
                TechniqueId.Ranged, "sprite_206", 3, 3,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterUndertow", "WaterCurrent", 0x5FA8D8,
                0.85f, 1.9f, 1.8f,
                "slow", 2.5f, 4.0f),

            // 控制技 · 回水·拖底：暗潮贴着泥地往回流，绊住目标双足，抬脚时像被湿泥拽住，难以拔步。
            new TechniqueRow(
                "tq_huisui_tuodi", "回水·拖底", "Backwater: Drag Bottom",
                "暗潮贴着泥地往回流，绊住目标双足，抬脚时像被湿泥拽住，难以拔步。",
                TechniqueId.Hex, "sprite_206", 4, 3,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterUndertow", "WaterCurrent", 0x4E93C6,
                0.82f, 2.1f, 3.0f,
                "ds_rooted", 3.0f, 8.0f),

            // 护体技 · 回水·沉势：回流水意沉在身周，压稳身形，替人卸去一两分冲推，脚下不致被带走。
            new TechniqueRow(
                "tq_huisui_chenshi", "回水·沉势", "Backwater: Sinking Guard",
                "回流水意沉在身周，压稳身形，替人卸去一两分冲推，脚下不致被带走。",
                TechniqueId.Boon, "sprite_206", 4, 3,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterUndertow", "WaterCurrent", 0x7FC2E8,
                0.8f, 1.7f, 2.8f,
                "shield", 2.8f, 8.0f),

            // 普攻起手 · 渡口·牵流：两岸水势牵成一线，一线斜射目标，把对面的来力顺势牵向一旁。
            new TechniqueRow(
                "tq_dukou_qianliu", "渡口·牵流", "Ferry Crossing: Linked Flow",
                "两岸水势牵成一线，一线斜射目标，把对面的来力顺势牵向一旁。",
                TechniqueId.Ranged, "sprite_207", 4, 4,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "WaterStream", "WaterTide", 0x6FBEE8,
                0.9f, 2.0f, 1.8f,
                "slowness", 2.0f, 4.0f),

            // 身法技 · 渡口·接引：踏水滑向对岸似的一步闪出，借渡流把身形送到侧方，避开正面来击。
            new TechniqueRow(
                "tq_dukou_jieyin", "渡口·接引", "Ferry Crossing: Receive Step",
                "踏水滑向对岸似的一步闪出，借渡流把身形送到侧方，避开正面来击。",
                TechniqueId.Mobility, "sprite_207", 5, 4,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterStream", "WaterTide", 0x8FD0F0,
                0.78f, 1.8f, 1.5f,
                "dodge", 2.0f, 6.0f),

            // 控制技 · 渡口·横水：一道横水拦在目标身前，把去路截住，水流横推，迫得对方脚步一滞。
            new TechniqueRow(
                "tq_dukou_hengshui", "渡口·横水", "Ferry Crossing: Cross Water",
                "一道横水拦在目标身前，把去路截住，水流横推，迫得对方脚步一滞。",
                TechniqueId.Hex, "sprite_207", 5, 4,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterStream", "WaterTide", 0x5FA8D8,
                0.86f, 2.2f, 2.8f,
                "slow", 2.8f, 8.0f),

            // 普攻起手 · 飞瀑·垂落：一线水从掌前高处垂落，直砸目标身前，珠粒扑面，压得对方肩一沉。
            new TechniqueRow(
                "tq_feipu_chuiluo", "飞瀑·垂落", "Plunge Fall: Down Pour",
                "一线水从掌前高处垂落，直砸目标身前，珠粒扑面，压得对方肩一沉。",
                TechniqueId.Ranged, "sprite_208", 1, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterCurrent", "WaterMist", 0x7FC8F2,
                0.68f, 1.5f, 1.5f,
                "slowness", 2.0f, 4.0f),

            // 特征技 · 飞瀑·砸雾：落点炸开一片白雾，水雾扑上目标，沾湿衣甲，皮肉泡软，力道散了两分。
            new TechniqueRow(
                "tq_feipu_zhawu", "飞瀑·砸雾", "Plunge Fall: Splash Mist",
                "落点炸开一片白雾，水雾扑上目标，沾湿衣甲，皮肉泡软，力道散了两分。",
                TechniqueId.Hex, "sprite_208", 2, 1,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "WaterCurrent", "WaterMist", 0x6FB6E8,
                0.7f, 1.7f, 2.2f,
                "weakened", 2.5f, 7.0f),

            // 护体技 · 飞瀑·帘护：一道薄水垂在身前成帘，替人隔开迎面溅落，帘后可略作喘息。
            new TechniqueRow(
                "tq_feipu_lianhu", "飞瀑·帘护", "Plunge Fall: Curtain Guard",
                "一道薄水垂在身前成帘，替人隔开迎面溅落，帘后可略作喘息。",
                TechniqueId.Boon, "sprite_208", 2, 1,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterCurrent", "WaterMist", 0x8FD0F0,
                0.7f, 1.5f, 2.4f,
                "shield", 2.5f, 8.0f),

            // 普攻起手 · 水帘·垂幕：水在前方铺成一道薄幕，顺着幕面推一股水浪，把正面来势挡得一偏。
            new TechniqueRow(
                "tq_shuilian_chuimu", "水帘·垂幕", "Water Curtain: Hang Veil",
                "水在前方铺成一道薄幕，顺着幕面推一股水浪，把正面来势挡得一偏。",
                TechniqueId.Ranged, "sprite_209", 2, 2,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterMist", "WaterRipple", 0x8FD0F0,
                0.74f, 1.7f, 1.7f,
                "slowness", 2.0f, 4.0f),

            // 身法技 · 水帘·隔影：借水幕遮住身形，脚步一滑隐到帘后，来击落空，视线也辨不准方位。
            new TechniqueRow(
                "tq_shuilian_geying", "水帘·隔影", "Water Curtain: Screen Figure",
                "借水幕遮住身形，脚步一滑隐到帘后，来击落空，视线也辨不准方位。",
                TechniqueId.Mobility, "sprite_209", 3, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "WaterMist", "WaterRipple", 0x7FC2E8,
                0.68f, 1.5f, 2.0f,
                "dodge", 2.5f, 6.0f),

            // 控制技 · 水帘·溅珠：帘上水珠簌簌溅出，落向目标脚边，水迹滑腻，步子踩上去发飘发滞。
            new TechniqueRow(
                "tq_shuilian_jianzhu", "水帘·溅珠", "Water Curtain: Bead Spit",
                "帘上水珠簌簌溅出，落向目标脚边，水迹滑腻，步子踩上去发飘发滞。",
                TechniqueId.Hex, "sprite_209", 3, 2,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterMist", "WaterRipple", 0x6FB6E8,
                0.76f, 1.9f, 2.4f,
                "slow", 2.5f, 8.0f),

            // 普攻起手 · 断崖瀑·悬坠：水在半空一顿再重重砸落，正砸目标头顶一带，寒气透衣，压得人一矮。
            new TechniqueRow(
                "tq_duanya_panxuan", "断崖瀑·悬坠", "Cliff Fall: Hanging Drop",
                "水在半空一顿再重重砸落，正砸目标头顶一带，寒气透衣，压得人一矮。",
                TechniqueId.Ranged, "sprite_210", 3, 3,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "WaterCurrent", "WaterDeluge", 0x5FA8D8,
                0.88f, 1.9f, 1.8f,
                "frozen", 2.0f, 4.0f),

            // 控制技 · 断崖瀑·冲压：落点水势冲压一片，溅起的水柱逼退周围，立足处被冲得抬不起脚。
            new TechniqueRow(
                "tq_duanya_chongya", "断崖瀑·冲压", "Cliff Fall: Ground Slam",
                "落点水势冲压一片，溅起的水柱逼退周围，立足处被冲得抬不起脚。",
                TechniqueId.Hex, "sprite_210", 4, 3,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterCurrent", "WaterDeluge", 0x4E93C6,
                0.84f, 2.1f, 2.8f,
                "slowness", 2.8f, 8.0f),

            // 特征技 · 断崖瀑·劈流：一线瀑水贴着身侧劈出，像刀光一带，削开近身之物，力道沉直。
            new TechniqueRow(
                "tq_duanya_piliu", "断崖瀑·劈流", "Cliff Fall: Cleaving Stream",
                "一线瀑水贴着身侧劈出，像刀光一带，削开近身之物，力道沉直。",
                TechniqueId.Melee, "sprite_210", 4, 3,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "WaterCurrent", "WaterDeluge", 0x6FB6E8,
                0.8f, 1.4f, 1.2f,
                "weakened", 2.0f, 5.0f),

            // 普攻起手 · 瀑声·震耳：一声水响贴着水面推到目标耳边，声浪一震，耳中发闷，身形顿在原地。
            new TechniqueRow(
                "tq_pusheng_zhener", "瀑声·震耳", "Falls Roar: Ear Drum",
                "一声水响贴着水面推到目标耳边，声浪一震，耳中发闷，身形顿在原地。",
                TechniqueId.Ranged, "sprite_211", 4, 4,
                AbilityCostKind.Emotion, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Chain,
                "WaterMist", "WaterCurrent", 0x6FB6E8,
                0.9f, 2.0f, 1.8f,
                "stunned", 2.0f, 4.0f),

            // 控制技 · 瀑声·闷潮：低闷声浪贴着地皮铺开，裹住目标胸腹，脚步发飘，使不上半分沉劲。
            new TechniqueRow(
                "tq_pusheng_menchao", "瀑声·闷潮", "Falls Roar: Dull Tide",
                "低闷声浪贴着地皮铺开，裹住目标胸腹，脚步发飘，使不上半分沉劲。",
                TechniqueId.Hex, "sprite_211", 5, 4,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterMist", "WaterCurrent", 0x5FA8D8,
                0.85f, 2.2f, 2.8f,
                "slow", 2.8f, 8.0f),

            // 护体技 · 瀑声·稳息：把瀑声听成一次呼吸，心息沉定，身周凝一层薄水膜，替人稳住阵脚。
            new TechniqueRow(
                "tq_pusheng_wenxi", "瀑声·稳息", "Falls Roar: Steady Breath",
                "把瀑声听成一次呼吸，心息沉定，身周凝一层薄水膜，替人稳住阵脚。",
                TechniqueId.Boon, "sprite_211", 5, 4,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "WaterMist", "WaterCurrent", 0x8FD0F0,
                0.8f, 1.7f, 2.6f,
                "shield", 2.5f, 8.0f),

            // 普攻起手 · 涡流·轻旋：脚边水纹拧出一个小旋，带起一股水势撞向目标，擦着膝边，绊得半步。
            new TechniqueRow(
                "tq_guoliu_qingxuan", "涡流·轻旋", "Swirl: Light Turn",
                "脚边水纹拧出一个小旋，带起一股水势撞向目标，擦着膝边，绊得半步。",
                TechniqueId.Ranged, "sprite_212", 1, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterUndertow", "WaterRipple", 0x7FC2E8,
                0.66f, 1.5f, 1.5f,
                "slowness", 2.0f, 4.0f),

            // 控制技 · 涡流·绊足：旋纹贴着地面缠上目标足踝，水面回卷，脚步一沉，落步便慢了下来。
            new TechniqueRow(
                "tq_guoliu_banzu", "涡流·绊足", "Swirl: Trip Foot",
                "旋纹贴着地面缠上目标足踝，水面回卷，脚步一沉，落步便慢了下来。",
                TechniqueId.Hex, "sprite_212", 2, 1,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "WaterUndertow", "WaterRipple", 0x5FA8D8,
                0.7f, 1.7f, 2.2f,
                "slow", 2.5f, 7.0f),

            // 身法技 · 涡流·回身：借小旋一拧，身形跟着回身滑开，顺着旋力让出正面，避开这一击。
            new TechniqueRow(
                "tq_guoliu_huishen", "涡流·回身", "Swirl: Turn Back",
                "借小旋一拧，身形跟着回身滑开，顺着旋力让出正面，避开这一击。",
                TechniqueId.Mobility, "sprite_212", 2, 1,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterUndertow", "WaterRipple", 0x8FD0F0,
                0.66f, 1.5f, 1.4f,
                "dodge", 2.0f, 6.0f),

            // 普攻起手 · 潜涡·暗拽：水面下一股细流暗暗回拽，扯向目标下盘，力道藏得深，人只觉脚下一沉。
            new TechniqueRow(
                "tq_qianwo_anzhuai", "潜涡·暗拽", "Underwhirl: Hidden Drag",
                "水面下一股细流暗暗回拽，扯向目标下盘，力道藏得深，人只觉脚下一沉。",
                TechniqueId.Ranged, "sprite_213", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterUndertow", "WaterVoidsea", 0x579FCF,
                0.75f, 1.8f, 1.8f,
                "slow", 2.5f, 4.0f),

            // 控制技 · 潜涡·陷足：潜涡在足下转出深旋，足踝像陷进湿泥，动弹不得片刻，挣开才拔得起。
            new TechniqueRow(
                "tq_qianwo_xianzu", "潜涡·陷足", "Underwhirl: Sinking Feet",
                "潜涡在足下转出深旋，足踝像陷进湿泥，动弹不得片刻，挣开才拔得起。",
                TechniqueId.Hex, "sprite_213", 3, 2,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterUndertow", "WaterVoidsea", 0x4E93C6,
                0.78f, 2.0f, 2.6f,
                "ds_rooted", 3.0f, 8.0f),

            // 护体技 · 潜涡·藏身：借着水面下的暗流掩住身形，水纹一圈圈隔开视线，身周浮一层浅隐水意。
            new TechniqueRow(
                "tq_qianwo_cangshen", "潜涡·藏身", "Underwhirl: Conceal",
                "借着水面下的暗流掩住身形，水纹一圈圈隔开视线，身周浮一层浅隐水意。",
                TechniqueId.Boon, "sprite_213", 3, 2,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterUndertow", "WaterVoidsea", 0x7FC2E8,
                0.7f, 1.6f, 2.2f,
                "dodge", 2.5f, 8.0f),

            // 特征技 · 绞水·拧绳：两道水交拧成绳，贴着近身绞向目标，勒得衣帛收紧，皮肉被挤得发酥。
            new TechniqueRow(
                "tq_jiaoshui_ningsheng", "绞水·拧绳", "Twisting Water: Rope Twist",
                "两道水交拧成绳，贴着近身绞向目标，勒得衣帛收紧，皮肉被挤得发酥。",
                TechniqueId.Melee, "sprite_214", 3, 3,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "WaterUndertow", "WaterStream", 0x6FB6E8,
                0.84f, 1.5f, 1.3f,
                "weakened", 2.0f, 5.0f),

            // 控制技 · 绞水·束身：绞成的水绳缠住目标周身，往两边分紧，手脚束住，半晌挣不开这一绞。
            new TechniqueRow(
                "tq_jiaoshui_shushen", "绞水·束身", "Twisting Water: Bind",
                "绞成的水绳缠住目标周身，往两边分紧，手脚束住，半晌挣不开这一绞。",
                TechniqueId.Hex, "sprite_214", 4, 3,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterUndertow", "WaterStream", 0x5FA8D8,
                0.8f, 1.9f, 2.8f,
                "ds_rooted", 3.0f, 8.0f),

            // 身法技 · 绞水·回卷：借着绞拧的反劲回卷半步，身形随绳势一收一让，脱出近身缠斗的空当。
            new TechniqueRow(
                "tq_jiaoshui_huijuan", "绞水·回卷", "Twisting Water: Reel Back",
                "借着绞拧的反劲回卷半步，身形随绳势一收一让，脱出近身缠斗的空当。",
                TechniqueId.Mobility, "sprite_214", 4, 3,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterUndertow", "WaterStream", 0x8FD0F0,
                0.74f, 1.7f, 1.5f,
                "dodge", 2.0f, 6.0f),

            // 普攻起手 · 涡轮·轮转：一轮浑水绕身转出，轮缘水势扫向目标，把近前之物带得斜飞出去。
            new TechniqueRow(
                "tq_lunlun_lunzhuan", "涡轮·轮转", "Vortex Wheel: Wheel Spin",
                "一轮浑水绕身转出，轮缘水势扫向目标，把近前之物带得斜飞出去。",
                TechniqueId.Ranged, "sprite_215", 4, 4,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Chain,
                "WaterUndertow", "WaterRipple", 0x5FA8D8,
                0.9f, 2.0f, 1.8f,
                "slowness", 2.5f, 4.0f),

            // 身法技 · 涡轮·甩开：水轮一旋把近身来力甩开，身形顺势滑到侧方，轮缘护住肩头，不留贴身处。
            new TechniqueRow(
                "tq_lunlun_shuikai", "涡轮·甩开", "Vortex Wheel: Fling Aside",
                "水轮一旋把近身来力甩开，身形顺势滑到侧方，轮缘护住肩头，不留贴身处。",
                TechniqueId.Mobility, "sprite_215", 5, 4,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterUndertow", "WaterRipple", 0x8FD0F0,
                0.78f, 1.8f, 1.6f,
                "dodge", 2.0f, 6.0f),

            // 控制技 · 涡轮·绞边：轮缘一带绞住目标足边，水纹一圈圈收紧，步子被缠得发沉，难以挪步。
            new TechniqueRow(
                "tq_lunlun_jiaobian", "涡轮·绞边", "Vortex Wheel: Rim Twist",
                "轮缘一带绞住目标足边，水纹一圈圈收紧，步子被缠得发沉，难以挪步。",
                TechniqueId.Hex, "sprite_215", 5, 4,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterUndertow", "WaterRipple", 0x4E93C6,
                0.85f, 2.1f, 2.6f,
                "slow", 2.8f, 8.0f),

            // 特征技 · 潮信·听候：静下心听水势一吐一纳，辨出涨落的节律，身周浮起一层待发的水意。
            new TechniqueRow(
                "tq_chaoxin_tinghou", "潮信·听候", "Tide Signal: Heed",
                "静下心听水势一吐一纳，辨出涨落的节律，身周浮起一层待发的水意。",
                TechniqueId.Oracle, "sprite_216", 2, 2,
                AbilityCostKind.Sense, 0.02f,
                AbilityEffectKind.Utility, AbilityFxPattern.Attach,
                "WaterTide", "WaterRipple", 0x8FD0F0,
                0.7f, 1.6f, 2.0f,
                null, 0f, 7.0f),

            // 普攻起手 · 潮信·趁势：顺着潮候将涨未涨的一瞬，一股水势抢先推出，撞向目标，借势省力两分。
            new TechniqueRow(
                "tq_chaoxin_chengshi", "潮信·趁势", "Tide Signal: Ride The Moment",
                "顺着潮候将涨未涨的一瞬，一股水势抢先推出，撞向目标，借势省力两分。",
                TechniqueId.Ranged, "sprite_216", 3, 2,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterTide", "WaterRipple", 0x6FBEE8,
                0.76f, 1.8f, 1.7f,
                "slowness", 2.0f, 4.0f),

            // 护体技 · 潮信·蓄息：按潮候把气息蓄住，水意在身周养成薄膜，护住内息，替人兜住几分损耗。
            new TechniqueRow(
                "tq_chaoxin_xuxi", "潮信·蓄息", "Tide Signal: Hold Breath",
                "按潮候把气息蓄住，水意在身周养成薄膜，护住内息，替人兜住几分损耗。",
                TechniqueId.Boon, "sprite_216", 3, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "WaterTide", "WaterRipple", 0x7FC2E8,
                0.72f, 1.6f, 2.4f,
                "shield", 2.5f, 8.0f),

            // 普攻起手 · 涨潮·漫滩：水位缓缓漫过脚滩，浑水一片向前推去，没过目标下盘，把人往高处逼。
            new TechniqueRow(
                "tq_zhangchao_mantan", "涨潮·漫滩", "Rising Tide: Spread Shore",
                "水位缓缓漫过脚滩，浑水一片向前推去，没过目标下盘，把人往高处逼。",
                TechniqueId.Ranged, "sprite_217", 3, 3,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterTide", "WaterDeluge", 0x6FBEE8,
                0.86f, 2.1f, 2.0f,
                "slowness", 2.5f, 4.0f),

            // 控制技 · 涨潮·逼高：潮水一截截往上漫，裹住目标小腿腰腹，迫得对方只能抬高足尖避让。
            new TechniqueRow(
                "tq_zhangchao_bigao", "涨潮·逼高", "Rising Tide: Force Up",
                "潮水一截截往上漫，裹住目标小腿腰腹，迫得对方只能抬高足尖避让。",
                TechniqueId.Hex, "sprite_217", 4, 3,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterTide", "WaterDeluge", 0x5FA8D8,
                0.82f, 2.2f, 2.8f,
                "slow", 2.8f, 8.0f),

            // 护体技 · 涨潮·托身：涨起的水意托在身下，浮起身形半寸，替人卸去下坠与冲推，落步更稳。
            new TechniqueRow(
                "tq_zhangchao_tuoshen", "涨潮·托身", "Rising Tide: Lift Body",
                "涨起的水意托在身下，浮起身形半寸，替人卸去下坠与冲推，落步更稳。",
                TechniqueId.Boon, "sprite_217", 4, 3,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterTide", "WaterDeluge", 0x8FD0F0,
                0.8f, 1.8f, 2.6f,
                "shield", 2.8f, 8.0f),
        };
    }
}
