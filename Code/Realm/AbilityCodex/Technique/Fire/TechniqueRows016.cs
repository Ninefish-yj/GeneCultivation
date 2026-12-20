namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 其余超能技巧行表（第 7 批，52 条）：纯数据，不引用 Unity；由 tools/gen_tech_126.py 生成。
    /// </summary>
    internal static class TechniqueRows016
    {
        internal static readonly TechniqueRow[] All =
        {
            // 护体技 · 龙鳞·双壳：赤鳞在身外叠成双层硬壳，前后两面护住皮肉，火与锋芒落在壳上弹开，鳞未尽覆，也还不是龙。
            new TechniqueRow(
                "tq_longlin_shuangke", "龙鳞·双壳", "Dragon Scales: Double Shell",
                "赤鳞在身外叠成双层硬壳，前后两面护住皮肉，火与锋芒落在壳上弹开，鳞未尽覆，也还不是龙。",
                TechniqueId.Boon, "sprite_118", 3, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandScorch", 0xFF7E2E,
                0.68f, 1.8f, 4f,
                "shield", 4.5f, 13f),

            // 普攻起手 · 龙息·初息：胸前凝出一口灼热长息，俯身先吐出一小股锥形热汽，前面数步的空气被烘得弯了一下。
            new TechniqueRow(
                "tq_longxi_chuxi", "龙息·初息", "Dragon Breath: First Puff",
                "胸前凝出一口灼热长息，俯身先吐出一小股锥形热汽，前面数步的空气被烘得弯了一下。",
                TechniqueId.Ranged, "sprite_119", 4, 4,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandScorch", "DetailedFireVortex", 0xFF5E12,
                1.07f, 3.3f, 1.7f,
                "burning", 2.5f, 4f),

            // 特征技 · 龙息·息雾：长息缓缓罩下一片滚烫雾池，热汽贴着地皮铺开，雾中之人衣甲渐烫，火气慢慢舔上皮肉。
            new TechniqueRow(
                "tq_longxi_xixi", "龙息·息雾", "Dragon Breath: Breath Haze",
                "长息缓缓罩下一片滚烫雾池，热汽贴着地皮铺开，雾中之人衣甲渐烫，火气慢慢舔上皮肉。",
                TechniqueId.Field, "sprite_119", 4, 4,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Dot, AbilityFxPattern.Field,
                "HandScorch", "DetailedFireVortex", 0xFF6C20,
                1.14f, 4.2f, 3.5f,
                "burning", 3.8f, 9f),

            // 控制技 · 龙息·热障：热汽在身前立成一道热屏障，滚烫的雾墙慢慢压过去，来敌脚步被热汽拖滞，一时近不得身。
            new TechniqueRow(
                "tq_longxi_rezhang", "龙息·热障", "Dragon Breath: Heat Barrier",
                "热汽在身前立成一道热屏障，滚烫的雾墙慢慢压过去，来敌脚步被热汽拖滞，一时近不得身。",
                TechniqueId.Hex, "sprite_119", 4, 4,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Control, AbilityFxPattern.Field,
                "HandScorch", "DetailedFireVortex", 0xFF560C,
                0.95f, 4f, 2.4f,
                "slow", 2.5f, 12f),

            // 护体技 · 龙息·鳞纹：鳞缝热意顺着双臂浮出热浪竖纹，热纹贴在皮肉下渐次铺开，气力随热意回升，护住下半身边际。
            new TechniqueRow(
                "tq_longxi_linwen", "龙息·鳞纹", "Dragon Breath: Scale Pattern",
                "鳞缝热意顺着双臂浮出热浪竖纹，热纹贴在皮肉下渐次铺开，气力随热意回升，护住下半身边际。",
                TechniqueId.Boon, "sprite_119", 4, 4,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandScorch", "DetailedFireVortex", 0xFF6418,
                0.88f, 2.6f, 3.5f,
                "rage", 3.5f, 13f),

            // 普攻起手 · 龙吟·震胸：喉间滚出一声低沉长吟，声浪不响在耳边，直震得对面胸口发闷，心气不稳者先软了腿。
            new TechniqueRow(
                "tq_longyin_zhenxiong", "龙吟·震胸", "Dragon Croon: Chest Thrum",
                "喉间滚出一声低沉长吟，声浪不响在耳边，直震得对面胸口发闷，心气不稳者先软了腿。",
                TechniqueId.Ranged, "sprite_120", 5, 5,
                AbilityCostKind.Soul, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandDivineCircle", "HandScorch", 0xFF5A1A,
                1.36f, 3.7f, 1.6f,
                "weakened", 3f, 4f),

            // 特征技 · 龙吟·环吟：龙吟贴着周身荡开一圈环形声浪，远近之人都按住胸口，像被无形之手按住了血气。
            new TechniqueRow(
                "tq_longyin_huanyin", "龙吟·环吟", "Dragon Croon: Ringing Wave",
                "龙吟贴着周身荡开一圈环形声浪，远近之人都按住胸口，像被无形之手按住了血气。",
                TechniqueId.Hex, "sprite_120", 5, 5,
                AbilityCostKind.Soul, 0.05f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Wave,
                "HandDivineCircle", "HandScorch", 0xFF4A0A,
                1.33f, 4.5f, 3f,
                "weakened", 4f, 10f),

            // 控制技 · 龙吟·镇足：一声沉啸压落，四面如笼顶合围，脚步钉在原地抬不起，只觉胸口那口气越压越沉。
            new TechniqueRow(
                "tq_longyin_zhenzu", "龙吟·镇足", "Dragon Croon: Rooted Step",
                "一声沉啸压落，四面如笼顶合围，脚步钉在原地抬不起，只觉胸口那口气越压越沉。",
                TechniqueId.Hex, "sprite_120", 5, 5,
                AbilityCostKind.Soul, 0.05f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandDivineCircle", "HandScorch", 0xE83E06,
                1.2f, 4.2f, 2.5f,
                "stunned", 3f, 12f),

            // 护体技 · 龙吟·鳞护：长吟反过来护住自身，鳞甲般的暖片叠在身外，闻声而退的冲击，一时近不得身。
            new TechniqueRow(
                "tq_longyin_linhu", "龙吟·鳞护", "Dragon Croon: Scale Ward",
                "长吟反过来护住自身，鳞甲般的暖片叠在身外，闻声而退的冲击，一时近不得身。",
                TechniqueId.Boon, "sprite_120", 5, 5,
                AbilityCostKind.Soul, 0.04f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "HandDivineCircle", "HandScorch", 0xFF6A2A,
                1f, 3.6f, 3.5f,
                "shield", 3f, 14f),

            // 普攻起手 · 龙怒·尾扫：鳞片倒竖，侧身一记回旋扫出，鳞锋夹着热浪撩近身侧，像被龙尾狠狠抽了一记。
            new TechniqueRow(
                "tq_longnu_weisao", "龙怒·尾扫", "Dragon Wrath: Tail Sweep",
                "鳞片倒竖，侧身一记回旋扫出，鳞锋夹着热浪撩近身侧，像被龙尾狠狠抽了一记。",
                TechniqueId.Melee, "sprite_121", 6, 6,
                AbilityCostKind.Lifespan, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "DetailedFireVortex", "HandDivineCircle", 0xFF4614,
                1.59f, 4.5f, 1.5f,
                null, 0f, 4f),

            // 特征技 · 龙怒·地裂：热意冲破皮肉炸成一片赤红，脚下石板先裂开一圈，近身者被鳞锋热浪一齐扫开。
            new TechniqueRow(
                "tq_longnu_dilie", "龙怒·地裂", "Dragon Wrath: Cracked Ground",
                "热意冲破皮肉炸成一片赤红，脚下石板先裂开一圈，近身者被鳞锋热浪一齐扫开。",
                TechniqueId.Melee, "sprite_121", 6, 6,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "DetailedFireVortex", "HandDivineCircle", 0xFF3604,
                1.55f, 5.3f, 3f,
                "rage", 4f, 10f),

            // 控制技 · 龙怒·封锋：怒火收拢成一道火墙把敌手圈在当中，封住前后进退，逼得人退无可退，只能硬扛。
            new TechniqueRow(
                "tq_longnu_fengfeng", "龙怒·封锋", "Dragon Wrath: Flame Wall",
                "怒火收拢成一道火墙把敌手圈在当中，封住前后进退，逼得人退无可退，只能硬扛。",
                TechniqueId.Hex, "sprite_121", 6, 6,
                AbilityCostKind.Lifespan, 0.06f,
                AbilityEffectKind.Control, AbilityFxPattern.Field,
                "DetailedFireVortex", "HandDivineCircle", 0xE82A00,
                1.4f, 5f, 2.5f,
                "stunned", 3f, 12f),

            // 终结技 · 龙怒·贯卷：怒意冲顶压出一圈炽冠，周身红浪层层卷过，扫得开一圈人，鳞落之后余怒也便散了。
            new TechniqueRow(
                "tq_longnu_guanjuan", "龙怒·贯卷", "Dragon Wrath: Crown Roll",
                "怒意冲顶压出一圈炽冠，周身红浪层层卷过，扫得开一圈人，鳞落之后余怒也便散了。",
                TechniqueId.Ranged, "sprite_121", 6, 6,
                AbilityCostKind.Lifespan, 0.07f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "DetailedFireVortex", "HandDivineCircle", 0xFF4A10,
                2.13f, 5.4f, 4f,
                "rage", 4f, 20f),

            // 普攻起手 · 炎龙降·坠影：一道赤红长影自高处垂落，快直砸向目标，龙身未至，先把地上影子烫得缩了一圈。
            new TechniqueRow(
                "tq_yanlongjiang_zhuiying", "炎龙降·坠影", "Dragon Descent: Falling Shadow",
                "一道赤红长影自高处垂落，快直砸向目标，龙身未至，先把地上影子烫得缩了一圈。",
                TechniqueId.Ranged, "sprite_122", 7, 6,
                AbilityCostKind.Soul, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandDivineCircle", "DetailedFireVortex", 0xFF3410,
                1.89f, 5.7f, 1.6f,
                "burning", 3f, 4f),

            // 特征技 · 炎龙降·天柱：炎龙化作一根赤红天柱压下，龙鳞龙息一并收束，所过之处万物被碾成温热的灰。
            new TechniqueRow(
                "tq_yanlongjiang_tianzhu", "炎龙降·天柱", "Dragon Descent: Sky Pillar",
                "炎龙化作一根赤红天柱压下，龙鳞龙息一并收束，所过之处万物被碾成温热的灰。",
                TechniqueId.Field, "sprite_122", 7, 6,
                AbilityCostKind.Soul, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "HandDivineCircle", "DetailedFireVortex", 0xFF2400,
                1.84f, 6.5f, 3.5f,
                "burning", 3.5f, 10f),

            // 控制技 · 炎龙降·锁穹：龙影落定前先竖起四柱顶环，把方圆困在龙身阴影里，逃得慢的便被一并压进火中。
            new TechniqueRow(
                "tq_yanlongjiang_suoqiong", "炎龙降·锁穹", "Dragon Descent: Vault Cage",
                "龙影落定前先竖起四柱顶环，把方圆困在龙身阴影里，逃得慢的便被一并压进火中。",
                TechniqueId.Hex, "sprite_122", 7, 6,
                AbilityCostKind.Soul, 0.07f,
                AbilityEffectKind.Control, AbilityFxPattern.Field,
                "HandDivineCircle", "DetailedFireVortex", 0xE01E00,
                1.66f, 6.2f, 2.5f,
                "stunned", 3f, 12f),

            // 终结技 · 炎龙降·龙口：完整炎龙自高空压下，龙口一张吞尽身前一切，落定后龙影缓缓散入满地赤红火光。
            new TechniqueRow(
                "tq_yanlongjiang_longkou", "炎龙降·龙口", "Dragon Descent: Dragon Maw",
                "完整炎龙自高空压下，龙口一张吞尽身前一切，落定后龙影缓缓散入满地赤红火光。",
                TechniqueId.Summon, "sprite_122", 7, 6,
                AbilityCostKind.Soul, 0.09f,
                AbilityEffectKind.Damage, AbilityFxPattern.Summon,
                "HandDivineCircle", "DetailedFireVortex", 0xFF3000,
                2.53f, 6.6f, 4f,
                "burning", 4f, 20f),

            // 普攻起手 · 劫灰·飘灰：灰白劫灰簌簌自天飘落，落在哪里便让哪里先老一步，草木触灰便微微发枯。
            new TechniqueRow(
                "tq_jiehui_piaohui", "劫灰·飘灰", "Kalpa Ash: Drift Ash",
                "灰白劫灰簌簌自天飘落，落在哪里便让哪里先老一步，草木触灰便微微发枯。",
                TechniqueId.Field, "sprite_123", 6, 6,
                AbilityCostKind.Lifespan, 0.04f,
                AbilityEffectKind.Dot, AbilityFxPattern.Field,
                "HandAsh", "DetailedFireVortex", 0xC99474,
                1.48f, 4.1f, 1.8f,
                "burning", 3f, 4f),

            // 特征技 · 劫灰·叠场：热意摊成三层叠场，灰薄一层压一层，地上的人像过了许多年，旧皮旧甲一同崩离。
            new TechniqueRow(
                "tq_jiehui_diechang", "劫灰·叠场", "Kalpa Ash: Layered Field",
                "热意摊成三层叠场，灰薄一层压一层，地上的人像过了许多年，旧皮旧甲一同崩离。",
                TechniqueId.Field, "sprite_123", 6, 6,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandAsh", "DetailedFireVortex", 0xC08A6A,
                1.44f, 4.9f, 4f,
                "burning", 3.5f, 10f),

            // 控制技 · 劫灰·笼顶：劫灰收拢成穹顶网格罩住敌手，灰屑黏身，步子沉得迈不动，像被岁月慢慢压住。
            new TechniqueRow(
                "tq_jiehui_longding", "劫灰·笼顶", "Kalpa Ash: Mesh Dome",
                "劫灰收拢成穹顶网格罩住敌手，灰屑黏身，步子沉得迈不动，像被岁月慢慢压住。",
                TechniqueId.Hex, "sprite_123", 6, 6,
                AbilityCostKind.Lifespan, 0.06f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandAsh", "DetailedFireVortex", 0xB07A5C,
                1.3f, 4.6f, 2.5f,
                "ds_rooted", 3f, 12f),

            // 身法技 · 劫灰·化灰：身形化作一缕灰雾闪开，残影留在原地被散灰盖过，再凝立时已换了一处落脚。
            new TechniqueRow(
                "tq_jiehui_huahui", "劫灰·化灰", "Kalpa Ash: Ash Blink",
                "身形化作一缕灰雾闪开，残影留在原地被散灰盖过，再凝立时已换了一处落脚。",
                TechniqueId.Mobility, "sprite_123", 6, 6,
                AbilityCostKind.Lifespan, 0.04f,
                AbilityEffectKind.Move, AbilityFxPattern.Burst,
                "HandAsh", "DetailedFireVortex", 0xD0A080,
                1.08f, 4f, 1.8f,
                "dodge", 3f, 14f),

            // 终结技 · 劫灰·裂网：劫灰满地裂开网纹，喷口一齐翻起，一场终局模样铺展开来，灰散之后只余残土。
            new TechniqueRow(
                "tq_jiehui_liewang", "劫灰·裂网", "Kalpa Ash: Crack Net",
                "劫灰满地裂开网纹，喷口一齐翻起，一场终局模样铺展开来，灰散之后只余残土。",
                TechniqueId.Field, "sprite_123", 6, 6,
                AbilityCostKind.Lifespan, 0.07f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "HandAsh", "DetailedFireVortex", 0xC98A62,
                1.98f, 4.9f, 4f,
                "burning", 3.5f, 20f),

            // 普攻起手 · 劫焰·矢焰：一缕劫焰平直射出，火色发白不暖，擦过衣料不留焦痕，只把那一段时光往前赶了寸许。
            new TechniqueRow(
                "tq_jieyan_shiyan", "劫焰·矢焰", "Kalpa Flame: Flame Arrow",
                "一缕劫焰平直射出，火色发白不暖，擦过衣料不留焦痕，只把那一段时光往前赶了寸许。",
                TechniqueId.Ranged, "sprite_124", 7, 6,
                AbilityCostKind.Soul, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "DetailedFireVortex", "HandDivineCircle", 0xE8763A,
                1.72f, 4.9f, 1.5f,
                "burning", 3f, 4f),

            // 特征技 · 劫焰·环火：劫焰摊成外环火舌，不分昼夜地烧着，焰里的人和物都在褪色，火不见旺，柴却在尽。
            new TechniqueRow(
                "tq_jieyan_huohuo", "劫焰·环火", "Kalpa Flame: Ring Blaze",
                "劫焰摊成外环火舌，不分昼夜地烧着，焰里的人和物都在褪色，火不见旺，柴却在尽。",
                TechniqueId.Field, "sprite_124", 7, 6,
                AbilityCostKind.Soul, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "DetailedFireVortex", "HandDivineCircle", 0xE06A2A,
                1.68f, 5.7f, 3.5f,
                "burning", 3.5f, 10f),

            // 控制技 · 劫焰·缠时：焰蛇般缠上敌手，收束间把对方的动作往快里催，闪转腾挪都被这火赶着走。
            new TechniqueRow(
                "tq_jieyan_chanshi", "劫焰·缠时", "Kalpa Flame: Time Bind",
                "焰蛇般缠上敌手，收束间把对方的动作往快里催，闪转腾挪都被这火赶着走。",
                TechniqueId.Hex, "sprite_124", 7, 6,
                AbilityCostKind.Soul, 0.07f,
                AbilityEffectKind.Control, AbilityFxPattern.Chain,
                "DetailedFireVortex", "HandDivineCircle", 0xCC5A20,
                1.51f, 5.4f, 2.5f,
                "slow", 3f, 12f),

            // 护体技 · 劫焰·披风：焰气翻成披风回旋护住周身，白焰余韵裹住自身，焰里褪色的冲势一时侵不进来。
            new TechniqueRow(
                "tq_jieyan_pifeng", "劫焰·披风", "Kalpa Flame: Cloak Ward",
                "焰气翻成披风回旋护住周身，白焰余韵裹住自身，焰里褪色的冲势一时侵不进来。",
                TechniqueId.Boon, "sprite_124", 7, 6,
                AbilityCostKind.Soul, 0.05f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "DetailedFireVortex", "HandDivineCircle", 0xEE7A3A,
                1.26f, 4.8f, 3.5f,
                "shield", 3f, 14f),

            // 终结技 · 劫焰·白盘：一片没有温度的白亮盘轮压落，年月在火里烧成薄灰，烧完这段光阴，这火也就没了柴。
            new TechniqueRow(
                "tq_jieyan_baipan", "劫焰·白盘", "Kalpa Flame: White Disk",
                "一片没有温度的白亮盘轮压落，年月在火里烧成薄灰，烧完这段光阴，这火也就没了柴。",
                TechniqueId.Field, "sprite_124", 7, 6,
                AbilityCostKind.Soul, 0.08f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "DetailedFireVortex", "HandDivineCircle", 0xF08A4A,
                2.31f, 5.7f, 4f,
                "burning", 3.5f, 20f),

            // 普攻起手 · 劫炎临世·细束：所有光先收成一道细束沉向目标，安静得出奇，束过之处连烟气都来不及冒起。
            new TechniqueRow(
                "tq_jieyanlinshi_xishu", "劫炎临世·细束", "Kalpa Descends: Thin Beam",
                "所有光先收成一道细束沉向目标，安静得出奇，束过之处连烟气都来不及冒起。",
                TechniqueId.Ranged, "sprite_125", 8, 6,
                AbilityCostKind.Soul, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandDivineCircle", "DetailedFireVortex", 0xFF4E10,
                2.05f, 5.9f, 1.6f,
                "burning", 3f, 4f),

            // 特征技 · 劫炎临世·三环：一整个纪元浓缩成三重赤红环场，环环相压，光里万物都被推着往终局那边走。
            new TechniqueRow(
                "tq_jieyanlinshi_sanhuan", "劫炎临世·三环", "Kalpa Descends: Triple Ring",
                "一整个纪元浓缩成三重赤红环场，环环相压，光里万物都被推着往终局那边走。",
                TechniqueId.Field, "sprite_125", 8, 6,
                AbilityCostKind.Soul, 0.07f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "HandDivineCircle", "DetailedFireVortex", 0xFF3E00,
                2f, 6.7f, 3.5f,
                "burning", 3.5f, 10f),

            // 控制技 · 劫炎临世·沉点：光往一个点沉落，锁链柱般把敌手钉在原地，周遭一切都在向那点聚拢靠拢。
            new TechniqueRow(
                "tq_jieyanlinshi_chendian", "劫炎临世·沉点", "Kalpa Descends: Sinking Point",
                "光往一个点沉落，锁链柱般把敌手钉在原地，周遭一切都在向那点聚拢靠拢。",
                TechniqueId.Hex, "sprite_125", 8, 6,
                AbilityCostKind.Soul, 0.08f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandDivineCircle", "DetailedFireVortex", 0xE03200,
                1.8f, 6.4f, 2.5f,
                "ds_rooted", 3f, 12f),

            // 身法技 · 劫炎临世·拔起：自身借着劫势拔身跃起，残影折线留在原处，避开从天而压的那一整页天地。
            new TechniqueRow(
                "tq_jieyanlinshi_baqi", "劫炎临世·拔起", "Kalpa Descends: Leap Up",
                "自身借着劫势拔身跃起，残影折线留在原处，避开从天而压的那一整页天地。",
                TechniqueId.Mobility, "sprite_125", 8, 6,
                AbilityCostKind.Soul, 0.05f,
                AbilityEffectKind.Move, AbilityFxPattern.Burst,
                "HandDivineCircle", "DetailedFireVortex", 0xFF5A20,
                1.5f, 5.8f, 1.8f,
                "dodge", 3f, 14f),

            // 终结技 · 劫炎临世·天炉：天色未变，天炉巨柱轰然压落，大地翻过一页，落定之后赤红劫火缓缓自敛。
            new TechniqueRow(
                "tq_jieyanlinshi_tianlu", "劫炎临世·天炉", "Kalpa Descends: Sky Furnace",
                "天色未变，天炉巨柱轰然压落，大地翻过一页，落定之后赤红劫火缓缓自敛。",
                TechniqueId.Field, "sprite_125", 8, 6,
                AbilityCostKind.Soul, 0.1f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "HandDivineCircle", "DetailedFireVortex", 0xFF4800,
                2.75f, 6.7f, 4f,
                "burning", 4f, 22f),

            // 普攻起手 · 焰胚·弹胚：丹田焰胚自转一息，一点暖红弹向前方，不烫人，只在皮肉上留一粒温温的红点。
            new TechniqueRow(
                "tq_yanpei_danpei", "焰胚·弹胚", "Flame Embryo: Toss",
                "丹田焰胚自转一息，一点暖红弹向前方，不烫人，只在皮肉上留一粒温温的红点。",
                TechniqueId.Ranged, "sprite_126", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandRuneGlow", "HandEmber", 0xFFE8B0,
                0.69f, 1.3f, 1.4f,
                "burning", 2.5f, 4f),

            // 特征技 · 焰胚·聚烬：焰胚散出暖光聚拢周身，受伤之处像烧出一点新肉，气色比旁人更暖，伤口收得也快。
            new TechniqueRow(
                "tq_yanpei_jujin", "焰胚·聚烬", "Flame Embryo: Gather Cinder",
                "焰胚散出暖光聚拢周身，受伤之处像烧出一点新肉，气色比旁人更暖，伤口收得也快。",
                TechniqueId.Boon, "sprite_126", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Heal, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandEmber", 0xFFE0A0,
                0.59f, 1.9f, 3f,
                null, 0f, 10f),

            // 控制技 · 焰胚·缠胚：细火折线缠上敌手，牵绊间令其动作迟缓，焰胚尚小，拖得一时便拖不住第二时。
            new TechniqueRow(
                "tq_yanpei_chanpei", "焰胚·缠胚", "Flame Embryo: Bind",
                "细火折线缠上敌手，牵绊间令其动作迟缓，焰胚尚小，拖得一时便拖不住第二时。",
                TechniqueId.Hex, "sprite_126", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Control, AbilityFxPattern.Chain,
                "HandRuneGlow", "HandEmber", 0xF5D088,
                0.6f, 1.8f, 2.2f,
                "slow", 3f, 12f),

            // 护体技 · 焰胚·泡罩：焰胚一暖，泡罩般的壳拢住自身，炉火呼吸般一起一伏，先护住这具尚未长开的身子。
            new TechniqueRow(
                "tq_yanpei_paozhao", "焰胚·泡罩", "Flame Embryo: Bubble Ward",
                "焰胚一暖，泡罩般的壳拢住自身，炉火呼吸般一起一伏，先护住这具尚未长开的身子。",
                TechniqueId.Boon, "sprite_126", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandEmber", 0xFFE8B8,
                0.5f, 1.2f, 3f,
                "shield", 3f, 14f),

            // 终结技 · 焰胚·空爆：焰胚向外一鼓，半空爆出一小撮金黄星火，亮得干净，也就只够这一爆的光景。
            new TechniqueRow(
                "tq_yanpei_kongbao", "焰胚·空爆", "Flame Embryo: Air Burst",
                "焰胚向外一鼓，半空爆出一小撮金黄星火，亮得干净，也就只够这一爆的光景。",
                TechniqueId.Melee, "sprite_126", 1, 1,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandRuneGlow", "HandEmber", 0xFFF0C8,
                0.92f, 1.9f, 2.5f,
                "burning", 3f, 18f),

            // 普攻起手 · 初炎·快矢：掌心初炎化成一道快直金焰送出，不烈却极纯，落点干净，只在衣上留一颗火核。
            new TechniqueRow(
                "tq_chuyan_kuaishi", "初炎·快矢", "First Flame: Quick Dart",
                "掌心初炎化成一道快直金焰送出，不烈却极纯，落点干净，只在衣上留一颗火核。",
                TechniqueId.Ranged, "sprite_127", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandEmber", "HandRuneGlow", 0xFFD888,
                0.84f, 1.7f, 1.5f,
                "burning", 3f, 4f),

            // 特征技 · 初炎·火池：金焰落处摊成一小池火，烧不尽的核埋在池底，风过复燃，别处却难得蔓延开去。
            new TechniqueRow(
                "tq_chuyan_huochi", "初炎·火池", "First Flame: Fire Pool",
                "金焰落处摊成一小池火，烧不尽的核埋在池底，风过复燃，别处却难得蔓延开去。",
                TechniqueId.Field, "sprite_127", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "HandEmber", "HandRuneGlow", 0xFFD27A,
                0.82f, 2.4f, 3f,
                "burning", 3f, 10f),

            // 控制技 · 初炎·锁核：火核烙印般锁住敌手旧创，一碰便温烫，新皮未生之前那点金黄始终消不掉。
            new TechniqueRow(
                "tq_chuyan_suohe", "初炎·锁核", "First Flame: Locked Core",
                "火核烙印般锁住敌手旧创，一碰便温烫，新皮未生之前那点金黄始终消不掉。",
                TechniqueId.Hex, "sprite_127", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "HandEmber", "HandRuneGlow", 0xF2C266,
                0.73f, 2.1f, 2.2f,
                "weakened", 3f, 12f),

            // 护体技 · 初炎·旋障：初炎旋成环障护住周身，金黄光片缓缓转动，挡得住小火，焰一离心便也散了。
            new TechniqueRow(
                "tq_chuyan_xuanzhang", "初炎·旋障", "First Flame: Spin Ward",
                "初炎旋成环障护住周身，金黄光片缓缓转动，挡得住小火，焰一离心便也散了。",
                TechniqueId.Boon, "sprite_127", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "HandEmber", "HandRuneGlow", 0xFFDC90,
                0.61f, 1.6f, 3f,
                "shield", 3f, 14f),

            // 终结技 · 初炎·金冠：掌心金焰绽成一圈小冠，纯净得像一颗种子压轴亮起，往后九重之路还一步未走。
            new TechniqueRow(
                "tq_chuyan_jinguang", "初炎·金冠", "First Flame: Gold Crown",
                "掌心金焰绽成一圈小冠，纯净得像一颗种子压轴亮起，往后九重之路还一步未走。",
                TechniqueId.Ranged, "sprite_127", 2, 2,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandEmber", "HandRuneGlow", 0xFFE4A0,
                1.12f, 2.4f, 3.5f,
                "burning", 3f, 18f),

            // 普攻起手 · 燎宇·波纹：初炎抬头往檐上长，一道热波贴着地皮荡开，走过的地方瓦面一片片先温了起来。
            new TechniqueRow(
                "tq_liaoyu_bowen", "燎宇·波纹", "Roof Blaze: Ground Ripple",
                "初炎抬头往檐上长，一道热波贴着地皮荡开，走过的地方瓦面一片片先温了起来。",
                TechniqueId.Ranged, "sprite_128", 3, 3,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandScorch", "DetailedFireVortex", 0xFFC25A,
                1.03f, 2.9f, 1.6f,
                "burning", 3f, 4f),

            // 特征技 · 燎宇·喷口：火舌沿裂网攀上梁檐，喷口处处泛红，凡它够得着的高度都在变色，只是不肯落地。
            new TechniqueRow(
                "tq_liaoyu_penkou", "燎宇·喷口", "Roof Blaze: Spout Vents",
                "火舌沿裂网攀上梁檐，喷口处处泛红，凡它够得着的高度都在变色，只是不肯落地。",
                TechniqueId.Field, "sprite_128", 3, 3,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "HandScorch", "DetailedFireVortex", 0xFFB84A,
                1.01f, 3.6f, 3.5f,
                "burning", 3.5f, 10f),

            // 控制技 · 燎宇·火墙：沿檐收拢一道火墙把敌手逼在屋角，热浪压得人抬步艰难，墙一去，风也跟着散。
            new TechniqueRow(
                "tq_liaoyu_huoqiang", "燎宇·火墙", "Roof Blaze: Fire Barrier",
                "沿檐收拢一道火墙把敌手逼在屋角，热浪压得人抬步艰难，墙一去，风也跟着散。",
                TechniqueId.Hex, "sprite_128", 3, 3,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Field,
                "HandScorch", "DetailedFireVortex", 0xF0A838,
                0.91f, 3.3f, 2.5f,
                "slowness", 3f, 12f),

            // 身法技 · 燎宇·高跃：身形借火势拔起，顺着向上的焰势掠到高处，落地时脚下余热还未散尽。
            new TechniqueRow(
                "tq_liaoyu_gaoyue", "燎宇·高跃", "Roof Blaze: High Leap",
                "身形借火势拔起，顺着向上的焰势掠到高处，落地时脚下余热还未散尽。",
                TechniqueId.Mobility, "sprite_128", 3, 3,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Move, AbilityFxPattern.Burst,
                "HandScorch", "DetailedFireVortex", 0xFFC868,
                0.76f, 2.8f, 1.8f,
                "dodge", 3f, 14f),

            // 终结技 · 燎宇·雨瓦：火雨疏疏洒落屋瓦之间，半面天被照红，焰只知向上，忘了脚下的路也还长。
            new TechniqueRow(
                "tq_liaoyu_yuwa", "燎宇·雨瓦", "Roof Blaze: Tile Rain",
                "火雨疏疏洒落屋瓦之间，半面天被照红，焰只知向上，忘了脚下的路也还长。",
                TechniqueId.Field, "sprite_128", 3, 3,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "HandScorch", "DetailedFireVortex", 0xFFBE54,
                1.39f, 3.6f, 3.5f,
                "burning", 3f, 18f),

            // 普攻起手 · 焰河·月牙：火河自经脉漫出，一道月牙般的火浪推向前方，温火过处旧伤被一层层换去。
            new TechniqueRow(
                "tq_yanhe_yueya", "焰河·月牙", "River of Flame: Crescent Wave",
                "火河自经脉漫出，一道月牙般的火浪推向前方，温火过处旧伤被一层层换去。",
                TechniqueId.Ranged, "sprite_129", 4, 4,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "DetailedFireVortex", "HandScorch", 0xFFA63E,
                1.25f, 3.7f, 1.6f,
                "burning", 3f, 4f),

            // 特征技 · 焰河·滚轮：焰河在周身滚轮般流转，走遍四肢百骸，血在午后泛着暖金，伤口结痂总比旁人快。
            new TechniqueRow(
                "tq_yanhe_gunlun", "焰河·滚轮", "River of Flame: Roller",
                "焰河在周身滚轮般流转，走遍四肢百骸，血在午后泛着暖金，伤口结痂总比旁人快。",
                TechniqueId.Field, "sprite_129", 4, 4,
                AbilityCostKind.Blood, 0.04f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "DetailedFireVortex", "HandScorch", 0xFF9A2E,
                1.22f, 4.4f, 3.5f,
                "burning", 3.5f, 10f),

            // 控制技 · 焰河·缠脉：火蛇缎带般缠上敌手脉路，拖慢其进退腾挪，河水缠身，一时半刻竟挣不脱。
            new TechniqueRow(
                "tq_yanhe_chanmai", "焰河·缠脉", "River of Flame: Vein Bind",
                "火蛇缎带般缠上敌手脉路，拖慢其进退腾挪，河水缠身，一时半刻竟挣不脱。",
                TechniqueId.Hex, "sprite_129", 4, 4,
                AbilityCostKind.Blood, 0.04f,
                AbilityEffectKind.Control, AbilityFxPattern.Chain,
                "DetailedFireVortex", "HandScorch", 0xEC8A1E,
                1.09f, 4.1f, 2.5f,
                "slow", 3f, 12f),

            // 护体技 · 焰河·暖生：温火收成暖光护住自身，旧伤在暖里慢慢收口，痂起得快，散起来也同样快。
            new TechniqueRow(
                "tq_yanhe_nuansheng", "焰河·暖生", "River of Flame: Warm Mending",
                "温火收成暖光护住自身，旧伤在暖里慢慢收口，痂起得快，散起来也同样快。",
                TechniqueId.Boon, "sprite_129", 4, 4,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Heal, AbilityFxPattern.Buff,
                "DetailedFireVortex", "HandScorch", 0xFFAE4E,
                0.91f, 3.6f, 3f,
                null, 0f, 14f),

            // 终结技 · 焰河·浪涌：焰河暴涨成滔天火浪奔流而下，一池一脉都卷入浪中，它知道前面还有几重门。
            new TechniqueRow(
                "tq_yanhe_langyong", "焰河·浪涌", "River of Flame: Surge Wave",
                "焰河暴涨成滔天火浪奔流而下，一池一脉都卷入浪中，它知道前面还有几重门。",
                TechniqueId.Field, "sprite_129", 4, 4,
                AbilityCostKind.Blood, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "DetailedFireVortex", "HandScorch", 0xFF9A2E,
                1.67f, 4.4f, 4f,
                "burning", 3.5f, 18f),
        };
    }
}
