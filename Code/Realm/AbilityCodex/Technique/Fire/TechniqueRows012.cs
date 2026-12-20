namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 其余超能技巧行表（第 3 批，52 条）：纯数据，不引用 Unity；由 tools/gen_tech_126.py 生成。
    /// </summary>
    internal static class TechniqueRows012
    {
        internal static readonly TechniqueRow[] All =
        {
            // 身法技 · 炉喉·闪现：借热流一托，身形一闪换到另一侧，原地只留一缕白汽。
            new TechniqueRow(
                "tq_luhou_shanxian", "炉喉·闪现", "Furnace Throat: Blink",
                "借热流一托，身形一闪换到另一侧，原地只留一缕白汽。",
                TechniqueId.Mobility, "sprite_040", 3, 3,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "AtomBeam", "HandRuneGlow", 0xFF8E28,
                0.66f, 2f, 1.5f,
                "dodge", 1.5f, 13f),

            // 终结技 · 炉喉·洪流：炉喉彻底张开，粗重热潮成束压出，来得慢，落得快。
            new TechniqueRow(
                "tq_luhou_hongliu", "炉喉·洪流", "Furnace Throat: Flood Beam",
                "炉喉彻底张开，粗重热潮成束压出，来得慢，落得快。",
                TechniqueId.Ranged, "sprite_040", 3, 3,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "AtomBeam", "HandRuneGlow", 0xFFD08A,
                1.26f, 3.2f, 4f,
                "burning", 4f, 20f),

            // 普攻起手 · 炉潮·月波：一波热潮从炉底翻出，月牙般贴着地推过去，近者先被顶得一晃。
            new TechniqueRow(
                "tq_luchao_yuebo", "炉潮·月波", "Crucible Tide: Crescent Wave",
                "一波热潮从炉底翻出，月牙般贴着地推过去，近者先被顶得一晃。",
                TechniqueId.Ranged, "sprite_041", 4, 4,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "DetailedFireVortex", "HandScorch", 0xFF9832,
                1.1f, 3.5f, 1.4f,
                "burning", 3f, 4f),

            // 特征技 · 炉潮·三涌：热潮一波接一波往外涌，推得人站不稳，潮过处衣甲都发软。
            new TechniqueRow(
                "tq_luchao_sanyong", "炉潮·三涌", "Crucible Tide: Triple Surge",
                "热潮一波接一波往外涌，推得人站不稳，潮过处衣甲都发软。",
                TechniqueId.Field, "sprite_041", 4, 4,
                AbilityCostKind.Blood, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "DetailedFireVortex", "HandScorch", 0xFF8A22,
                1.18f, 4.3f, 3.5f,
                "burning", 4f, 10f),

            // 控制技 · 炉潮·滞水：贴地波纹一层层漫开，热气裹住腿脚，越挣越觉迟重难行。
            new TechniqueRow(
                "tq_luchao_zhoushui", "炉潮·滞水", "Crucible Tide: Slow Flood",
                "贴地波纹一层层漫开，热气裹住腿脚，越挣越觉迟重难行。",
                TechniqueId.Hex, "sprite_041", 4, 4,
                AbilityCostKind.Blood, 0.04f,
                AbilityEffectKind.Control, AbilityFxPattern.Field,
                "DetailedFireVortex", "HandScorch", 0xFFA848,
                1f, 4.2f, 2.5f,
                "slowness", 3f, 12f),

            // 护体技 · 炉潮·披风：热浪在身侧卷成一件回旋披风，把扑面的潮头挡在外面。
            new TechniqueRow(
                "tq_luchao_pifeng", "炉潮·披风", "Crucible Tide: Spinner Wrap",
                "热浪在身侧卷成一件回旋披风，把扑面的潮头挡在外面。",
                TechniqueId.Boon, "sprite_041", 4, 4,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "DetailedFireVortex", "HandScorch", 0xFF7A18,
                0.86f, 3.4f, 4f,
                "shield", 4f, 14f),

            // 终结技 · 炉潮·巨浪：整炉热潮翻成一道巨浪压境，排开处地面都跟着发软下陷。
            new TechniqueRow(
                "tq_luchao_julang", "炉潮·巨浪", "Crucible Tide: Grand Breaker",
                "整炉热潮翻成一道巨浪压境，排开处地面都跟着发软下陷。",
                TechniqueId.Field, "sprite_041", 4, 4,
                AbilityCostKind.Blood, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "DetailedFireVortex", "HandScorch", 0xFFB858,
                1.52f, 4.6f, 4.5f,
                "burning", 4f, 21f),

            // 普攻起手 · 炉心·心斩：心口炉火一沉，贴身一掌斩出，出手稳而沉，带起一圈暖热。
            new TechniqueRow(
                "tq_luxin_xinzhan", "炉心·心斩", "Crucible Heart: Heart Cut",
                "心口炉火一沉，贴身一掌斩出，出手稳而沉，带起一圈暖热。",
                TechniqueId.Melee, "sprite_042", 5, 5,
                AbilityCostKind.Lifespan, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "HandRuneGlow", "HandDivineCircle", 0xFFD86A,
                1.28f, 2.1f, 1.4f,
                "rage", 3f, 4f),

            // 特征技 · 炉心·安炉：胸口安一颗小小炉心，外面风再大，内里那团火也不见散。
            new TechniqueRow(
                "tq_luxin_anlu", "炉心·安炉", "Crucible Heart: Set Hearth",
                "胸口安一颗小小炉心，外面风再大，内里那团火也不见散。",
                TechniqueId.Boon, "sprite_042", 5, 5,
                AbilityCostKind.Lifespan, 0.04f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandDivineCircle", 0xFFCE50,
                1.36f, 2.9f, 5f,
                "rage", 5f, 10f),

            // 控制技 · 炉心·震脉：心脉骤然一震，热意顺着对手腕脉折过去，叫人一时力滞。
            new TechniqueRow(
                "tq_luxin_zhendong", "炉心·震脉", "Crucible Heart: Pulse Shack",
                "心脉骤然一震，热意顺着对手腕脉折过去，叫人一时力滞。",
                TechniqueId.Hex, "sprite_042", 5, 5,
                AbilityCostKind.Lifespan, 0.04f,
                AbilityEffectKind.Control, AbilityFxPattern.Chain,
                "HandRuneGlow", "HandDivineCircle", 0xFFE48A,
                1.12f, 2.6f, 2.2f,
                "stunned", 2.2f, 12f),

            // 护体技 · 炉心·旋环：炉心旋出一圈环屏障，把四下袭来的热与钝力卸在环外。
            new TechniqueRow(
                "tq_luxin_xuanhuan", "炉心·旋环", "Crucible Heart: Ring Barrier",
                "炉心旋出一圈环屏障，把四下袭来的热与钝力卸在环外。",
                TechniqueId.Boon, "sprite_042", 5, 5,
                AbilityCostKind.Lifespan, 0.03f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandDivineCircle", 0xFFC040,
                0.96f, 2f, 4.5f,
                "shield", 4.5f, 14f),

            // 终结技 · 炉心·烈盘：炉心越烧越亮，一轮烈日般的光在身前压开，心火尽数外放。
            new TechniqueRow(
                "tq_luxin_liepan", "炉心·烈盘", "Crucible Heart: Solar Disk",
                "炉心越烧越亮，一轮烈日般的光在身前压开，心火尽数外放。",
                TechniqueId.Field, "sprite_042", 5, 5,
                AbilityCostKind.Lifespan, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandRuneGlow", "HandDivineCircle", 0xFFEEA8,
                1.72f, 3.2f, 4f,
                "rage", 4f, 21f),

            // 普攻起手 · 炉鸣·低鸣：喉间滚出一声低鸣，近前震得胸口发闷，跟着一记近身热推。
            new TechniqueRow(
                "tq_luming_diming", "炉鸣·低鸣", "Furnace Roar: Low Hum",
                "喉间滚出一声低鸣，近前震得胸口发闷，跟着一记近身热推。",
                TechniqueId.Melee, "sprite_043", 6, 6,
                AbilityCostKind.Soul, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "HandDivineCircle", "HandEmber", 0xFF8C1A,
                1.44f, 3.9f, 1.4f,
                "weakened", 2.5f, 4f),

            // 特征技 · 炉鸣·钟鸣：炉心一声轰鸣如敲巨钟，方圆之人胸口一闷，气力先被抽走。
            new TechniqueRow(
                "tq_luming_zhongming", "炉鸣·钟鸣", "Furnace Roar: Bell Knell",
                "炉心一声轰鸣如敲巨钟，方圆之人胸口一闷，气力先被抽走。",
                TechniqueId.Hex, "sprite_043", 6, 6,
                AbilityCostKind.Soul, 0.04f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Burst,
                "HandDivineCircle", "HandEmber", 0xFF7E0E,
                1.5f, 4.7f, 3.5f,
                "weakened", 4f, 10f),

            // 控制技 · 炉鸣·断力：一声沉钟荡开，近处的人被震得弯下腰，一时定神不得。
            new TechniqueRow(
                "tq_luming_duanli", "炉鸣·断力", "Furnace Roar: Stun Chime",
                "一声沉钟荡开，近处的人被震得弯下腰，一时定神不得。",
                TechniqueId.Hex, "sprite_043", 6, 6,
                AbilityCostKind.Soul, 0.04f,
                AbilityEffectKind.Control, AbilityFxPattern.Field,
                "HandDivineCircle", "HandEmber", 0xFFA038,
                1.26f, 4.5f, 2.5f,
                "stunned", 2.5f, 12f),

            // 护体技 · 炉鸣·心脉：鸣音在身侧化成双拍心脉的热层，护住心口不受回音所伤。
            new TechniqueRow(
                "tq_luming_xinmai", "炉鸣·心脉", "Furnace Roar: Twin Pulse",
                "鸣音在身侧化成双拍心脉的热层，护住心口不受回音所伤。",
                TechniqueId.Boon, "sprite_043", 6, 6,
                AbilityCostKind.Soul, 0.03f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandDivineCircle", "HandEmber", 0xFF6E00,
                1.08f, 3.8f, 4f,
                "shield", 4f, 14f),

            // 终结技 · 炉鸣·震地：一声震地咆哮滚过地面，闷响所及，人皆弯腰气力难提。
            new TechniqueRow(
                "tq_luming_zhendi", "炉鸣·震地", "Furnace Roar: Ground Shout",
                "一声震地咆哮滚过地面，闷响所及，人皆弯腰气力难提。",
                TechniqueId.Field, "sprite_043", 6, 6,
                AbilityCostKind.Soul, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandDivineCircle", "HandEmber", 0xFFB458,
                1.96f, 5f, 4f,
                "weakened", 4f, 22f),

            // 普攻起手 · 炉倾·侧热：身子侧倾，一道热浪跟着斜压过来，把近旁的人带得一晃。
            new TechniqueRow(
                "tq_luqing_cengre", "炉倾·侧热", "Furnace Tilt: Side Heat",
                "身子侧倾，一道热浪跟着斜压过来，把近旁的人带得一晃。",
                TechniqueId.Ranged, "sprite_044", 7, 6,
                AbilityCostKind.Environment, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "DetailedFireVortex", "HandDivineCircle", 0xFF6E0A,
                1.68f, 4.9f, 1.5f,
                "burning", 3f, 4f),

            // 特征技 · 炉倾·泻釜：整座天炉往侧里一倾，炉底火、炉壁灰、炉心光一齐泻下。
            new TechniqueRow(
                "tq_luqing_xiefu", "炉倾·泻釜", "Furnace Tilt: Pouring Crucible",
                "整座天炉往侧里一倾，炉底火、炉壁灰、炉心光一齐泻下。",
                TechniqueId.Field, "sprite_044", 7, 6,
                AbilityCostKind.Environment, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "DetailedFireVortex", "HandDivineCircle", 0xFF6200,
                1.78f, 5.7f, 3.5f,
                "burning", 3.5f, 10f),

            // 控制技 · 炉倾·锁链：火链自地上牵起成柱，把倾泻范围里的人钉在原地难挪。
            new TechniqueRow(
                "tq_luqing_suolian", "炉倾·锁链", "Furnace Tilt: Chain Lock",
                "火链自地上牵起成柱，把倾泻范围里的人钉在原地难挪。",
                TechniqueId.Hex, "sprite_044", 7, 6,
                AbilityCostKind.Environment, 0.06f,
                AbilityEffectKind.Control, AbilityFxPattern.Burst,
                "DetailedFireVortex", "HandDivineCircle", 0xFF8428,
                1.5f, 5.4f, 2.5f,
                "ds_rooted", 2.5f, 12f),

            // 身法技 · 炉倾·斜步：随炉倾之势斜步错身，贴着热浪边缘掠开，残影留在原处。
            new TechniqueRow(
                "tq_luqing_xiebu", "炉倾·斜步", "Furnace Tilt: Sidestep",
                "随炉倾之势斜步错身，贴着热浪边缘掠开，残影留在原处。",
                TechniqueId.Mobility, "sprite_044", 7, 6,
                AbilityCostKind.Environment, 0.05f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "DetailedFireVortex", "HandDivineCircle", 0xFF5600,
                1.26f, 4.8f, 1.6f,
                "dodge", 1.6f, 14f),

            // 终结技 · 炉倾·倒灌：天炉彻底倾覆，满天火光朝同一个方向倒灌，地上无处可站。
            new TechniqueRow(
                "tq_luqing_daoguan", "炉倾·倒灌", "Furnace Tilt: Inpour",
                "天炉彻底倾覆，满天火光朝同一个方向倒灌，地上无处可站。",
                TechniqueId.Field, "sprite_044", 7, 6,
                AbilityCostKind.Environment, 0.08f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "DetailedFireVortex", "HandDivineCircle", 0xFF9840,
                2.3f, 6f, 4.5f,
                "burning", 4f, 22f),

            // 普攻起手 · 天炉降世·炉光：头顶炉影压下，一粒炉光自天落向敌手，砸起一小蓬火星。
            new TechniqueRow(
                "tq_tianlujiangshi_luoguang", "天炉降世·炉光", "Descent of the Sky Furnace: Hearth Light",
                "头顶炉影压下，一粒炉光自天落向敌手，砸起一小蓬火星。",
                TechniqueId.Ranged, "sprite_045", 8, 6,
                AbilityCostKind.Soul, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandDivineCircle", "DetailedFireVortex", 0xFF4E00,
                2f, 6.2f, 1.5f,
                "burning", 3f, 5f),

            // 特征技 · 天炉降世·扣界：一座无形天炉自天上扣下，炉身即为边界，炉内自成火界。
            new TechniqueRow(
                "tq_tianlujiangshi_koujie", "天炉降世·扣界", "Descent of the Sky Furnace: Bound Dome",
                "一座无形天炉自天上扣下，炉身即为边界，炉内自成火界。",
                TechniqueId.Field, "sprite_045", 8, 6,
                AbilityCostKind.Soul, 0.08f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "HandDivineCircle", "DetailedFireVortex", 0xFF4400,
                2.12f, 6.9f, 4f,
                "burning", 3.5f, 11f),

            // 控制技 · 天炉降世·封路：炉柱环立成圈，把围住的人封在炉底，无路可穿出这一圈。
            new TechniqueRow(
                "tq_tianlujiangshi_fenglu", "天炉降世·封路", "Descent of the Sky Furnace: Seal Ring",
                "炉柱环立成圈，把围住的人封在炉底，无路可穿出这一圈。",
                TechniqueId.Hex, "sprite_045", 8, 6,
                AbilityCostKind.Soul, 0.08f,
                AbilityEffectKind.Control, AbilityFxPattern.Field,
                "HandDivineCircle", "DetailedFireVortex", 0xFF6618,
                1.76f, 6.6f, 2.5f,
                "ds_rooted", 3f, 13f),

            // 护体技 · 天炉降世·双层：炉壁热壳分两层贴到身外，把炉内灼人的热气隔在壳外。
            new TechniqueRow(
                "tq_tianlujiangshi_shuangceng", "天炉降世·双层", "Descent of the Sky Furnace: Double Shell",
                "炉壁热壳分两层贴到身外，把炉内灼人的热气隔在壳外。",
                TechniqueId.Boon, "sprite_045", 8, 6,
                AbilityCostKind.Soul, 0.06f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "HandDivineCircle", "DetailedFireVortex", 0xFF3A00,
                1.52f, 6.1f, 4.5f,
                "shield", 4.5f, 15f),

            // 终结技 · 天炉降世·为薪：炉内炉火齐燃，天炉压到最底，围在炉中的人只能等火慢下来。
            new TechniqueRow(
                "tq_tianlujiangshi_weiwei", "天炉降世·为薪", "Descent of the Sky Furnace: Fuel All",
                "炉内炉火齐燃，天炉压到最底，围在炉中的人只能等火慢下来。",
                TechniqueId.Field, "sprite_045", 8, 6,
                AbilityCostKind.Soul, 0.1f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandDivineCircle", "DetailedFireVortex", 0xFF7A2E,
                2.76f, 7f, 5f,
                "burning", 4f, 23f),

            // 普攻起手 · 灶火·点红：灶膛一点红轻轻弹起，燎过锅底，留下一星安分的暖烫。
            new TechniqueRow(
                "tq_zaohuo_dianhong", "灶火·点红", "Hearth Ember: Red Glow",
                "灶膛一点红轻轻弹起，燎过锅底，留下一星安分的暖烫。",
                TechniqueId.Ranged, "sprite_046", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandEmber", "HandAsh", 0xD98A4A,
                0.45f, 1.2f, 1.2f,
                "burning", 2f, 3f),

            // 特征技 · 灶火·温暖：把那点红拢到掌心，冷饭寒手都被焐暖，再多的火它不肯给。
            new TechniqueRow(
                "tq_zaohuo_wennuan", "灶火·温暖", "Hearth Ember: Warmth",
                "把那点红拢到掌心，冷饭寒手都被焐暖，再多的火它不肯给。",
                TechniqueId.Boon, "sprite_046", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Heal, AbilityFxPattern.Buff,
                "HandEmber", "HandAsh", 0xE8A05C,
                0.4f, 1.5f, 3f,
                null, 0f, 9f),

            // 普攻起手 · 烛泪·弹泪：体温逼成一滴滚烫蜡泪弹出，勾出一道弧，落在敌手衣角上。
            new TechniqueRow(
                "tq_zhulei_danlei", "烛泪·弹泪", "Candle Tears: Tear Flick",
                "体温逼成一滴滚烫蜡泪弹出，勾出一道弧，落在敌手衣角上。",
                TechniqueId.Ranged, "sprite_047", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandEmber", "HandAsh", 0xE8B86A,
                0.48f, 1.2f, 1.2f,
                "burning", 2f, 3f),

            // 特征技 · 烛泪·粘着：蜡泪粘着衣角甩不脱，越甩越烫，缠着人迟迟不肯落下。
            new TechniqueRow(
                "tq_zhulei_zhanjiao", "烛泪·粘着", "Candle Tears: Sticking Wax",
                "蜡泪粘着衣角甩不脱，越甩越烫，缠着人迟迟不肯落下。",
                TechniqueId.Hex, "sprite_047", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Attach,
                "HandEmber", "HandAsh", 0xF0C880,
                0.49f, 1.6f, 2.5f,
                "burning", 3f, 9f),

            // 普攻起手 · 炭星·抖星：从袖口里抖出一粒炭星，划着短弧落向脚边，只炸得开一小撮眨眼下的火星。
            new TechniqueRow(
                "tq_tanxing_douxing", "炭星·抖星", "Charcoal Spark: Toss",
                "从袖口里抖出一粒炭星，划着短弧落向脚边，只炸得开一小撮眨眼下的火星。",
                TechniqueId.Ranged, "sprite_048", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandEmber", "HandScorch", 0xD67B3A,
                0.45f, 1.2f, 1.5f,
                "burning", 2.5f, 4f),

            // 特征技 · 炭星·落火：炭星落在干草枯叶间摊开一小片火池，够点着引火之物，风一过才舍得亮起来。
            new TechniqueRow(
                "tq_tanxing_xinghuo", "炭星·落火", "Charcoal Spark: Embers",
                "炭星落在干草枯叶间摊开一小片火池，够点着引火之物，风一过才舍得亮起来。",
                TechniqueId.Field, "sprite_048", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Dot, AbilityFxPattern.Field,
                "HandEmber", "HandScorch", 0xE88A44,
                0.45f, 1.8f, 3f,
                "burning", 3f, 10f),

            // 普攻起手 · 火镰·相错：两片火镰在掌边一错，磕出一道平直热锋，擦过皮肉只留一道发白的红痕。
            new TechniqueRow(
                "tq_huolian_yicuo", "火镰·相错", "Flint Strike: Clash",
                "两片火镰在掌边一错，磕出一道平直热锋，擦过皮肉只留一道发白的红痕。",
                TechniqueId.Melee, "sprite_049", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "HandScorch", "HandEmber", 0xF0A050,
                0.46f, 1.2f, 1.5f,
                "burning", 2.5f, 4f),

            // 特征技 · 火镰·热锋：双镰交错成一道交叉热弧，白痕叠着白痕，人还没看清，手背先红了一线。
            new TechniqueRow(
                "tq_huolian_refeng", "火镰·热锋", "Flint Strike: Hot Edge",
                "双镰交错成一道交叉热弧，白痕叠着白痕，人还没看清，手背先红了一线。",
                TechniqueId.Melee, "sprite_049", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "HandScorch", "HandEmber", 0xFFB060,
                0.48f, 1.7f, 3f,
                "burning", 2.5f, 10f),

            // 普攻起手 · 松明·举照：把体温喂给一截松脂举在手里，一点火光直送向前方，照得见近处三步的路。
            new TechniqueRow(
                "tq_songming_juzhao", "松明·举照", "Pine Torch: Raise",
                "把体温喂给一截松脂举在手里，一点火光直送向前方，照得见近处三步的路。",
                TechniqueId.Ranged, "sprite_050", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandRuneGlow", "HandEmber", 0xE7A145,
                0.49f, 1.5f, 1.6f,
                "burning", 2.5f, 4f),

            // 特征技 · 松明·环照：掌心松脂一爆，黑夜里亮开一圈黄光沿环火舌起伏，举久了烧的是自己的手臂。
            new TechniqueRow(
                "tq_songming_sanzhao", "松明·环照", "Pine Torch: Ring Light",
                "掌心松脂一爆，黑夜里亮开一圈黄光沿环火舌起伏，举久了烧的是自己的手臂。",
                TechniqueId.Field, "sprite_050", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandRuneGlow", "HandEmber", 0xF2B055,
                0.5f, 2.2f, 4f,
                "burning", 3f, 10f),

            // 普攻起手 · 纸烬·扬灰：写满字的纸烧成带火星的灰，往人脸前一扬，灰浪扑过去先迷了对面的眼。
            new TechniqueRow(
                "tq_zhijin_yanghui", "纸烬·扬灰", "Paper Ash: Ash Puff",
                "写满字的纸烧成带火星的灰，往人脸前一扬，灰浪扑过去先迷了对面的眼。",
                TechniqueId.Ranged, "sprite_051", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandAsh", "HandEmber", 0xC9A46A,
                0.41f, 1.2f, 1.5f,
                "burning", 2.5f, 4f),

            // 特征技 · 纸烬·迷眼：纸灰在半空炸开一团暖尘，呛了肺也烫了脸，风一吹便散，只剩满脸灰意。
            new TechniqueRow(
                "tq_zhijin_miyan", "纸烬·迷眼", "Paper Ash: Daze",
                "纸灰在半空炸开一团暖尘，呛了肺也烫了脸，风一吹便散，只剩满脸灰意。",
                TechniqueId.Hex, "sprite_051", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Burst,
                "HandAsh", "HandEmber", 0xD8B47A,
                0.42f, 2f, 3f,
                "burning", 2.5f, 10f),

            // 普攻起手 · 灯花·结花：灯芯烧到尽头结出一朵灯花，余烬在掌心升腾，贴上来时耳清目亮片刻。
            new TechniqueRow(
                "tq_denghua_jiehua", "灯花·结花", "Lamp Bloom: Bloom",
                "灯芯烧到尽头结出一朵灯花，余烬在掌心升腾，贴上来时耳清目亮片刻。",
                TechniqueId.Boon, "sprite_052", 1, 1,
                AbilityCostKind.Lifespan, 0.01f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandEmber", 0xF2B84B,
                0.45f, 1.2f, 2f,
                "shield", 3f, 4f),

            // 特征技 · 灯花·贴眉：接住毕剥一响的灯花按在眉心，冠形光环拢住一身，亮到极处便是这朵花的末路。
            new TechniqueRow(
                "tq_denghua_tiemei", "灯花·贴眉", "Lamp Bloom: Brow Press",
                "接住毕剥一响的灯花按在眉心，冠形光环拢住一身，亮到极处便是这朵花的末路。",
                TechniqueId.Boon, "sprite_052", 1, 1,
                AbilityCostKind.Lifespan, 0.01f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandEmber", 0xFFD070,
                0.48f, 1.6f, 4f,
                "shield", 4f, 10f),

            // 普攻起手 · 暖炉·贴壁：掌心贴在冷铁上渡过去一点体温，泡罩似的暖意在手边化开，先护住自己不僵。
            new TechniqueRow(
                "tq_nuanlu_tiebi", "暖炉·贴壁", "Warm Stove: Palm Press",
                "掌心贴在冷铁上渡过去一点体温，泡罩似的暖意在手边化开，先护住自己不僵。",
                TechniqueId.Boon, "sprite_053", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandAsh", 0xE09A4C,
                0.46f, 1.2f, 2f,
                "shield", 3f, 4f),

            // 特征技 · 暖炉·炉壁：体温渡透之后冷铁像刚出炉的炉壁，鳞甲般的暖片叠在身外，暖得了手暖不了甲。
            new TechniqueRow(
                "tq_nuanlu_lubi", "暖炉·炉壁", "Warm Stove: Furnace Wall",
                "体温渡透之后冷铁像刚出炉的炉壁，鳞甲般的暖片叠在身外，暖得了手暖不了甲。",
                TechniqueId.Boon, "sprite_053", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandAsh", 0xEEA85C,
                0.5f, 1.9f, 4f,
                "shield", 4f, 10f),

            // 普攻起手 · 火折·开焰：袖里火折子掐开一头，手腕一抖，袖口吐出一道平直短红，快、准，也只够这一口。
            new TechniqueRow(
                "tq_huozhe_kaiyan", "火折·开焰", "Fire Striker: Strike",
                "袖里火折子掐开一头，手腕一抖，袖口吐出一道平直短红，快、准，也只够这一口。",
                TechniqueId.Ranged, "sprite_054", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandEmber", "HandScorch", 0xEAA048,
                0.5f, 1.2f, 1.4f,
                "burning", 2.5f, 4f),

            // 特征技 · 火折·短吹：对着火折吹一口气，短火舌成锥形喷出一线，压近身前的敌手，风一吹便压不住。
            new TechniqueRow(
                "tq_huozhe_danchui", "火折·短吹", "Fire Striker: Short Breath",
                "对着火折吹一口气，短火舌成锥形喷出一线，压近身前的敌手，风一吹便压不住。",
                TechniqueId.Ranged, "sprite_054", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandEmber", "HandScorch", 0xF8B058,
                0.52f, 1.9f, 3f,
                "burning", 2.5f, 10f),

            // 普攻起手 · 香头·暗按：一截燃着的香头按进衣里不见明火，烙印般贴在皮肉上，无声地先烫出一个红点。
            new TechniqueRow(
                "tq_xiangtou_anyan", "香头·暗按", "Incense Tip: Hidden Press",
                "一截燃着的香头按进衣里不见明火，烙印般贴在皮肉上，无声地先烫出一个红点。",
                TechniqueId.Hex, "sprite_055", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Dot, AbilityFxPattern.Attach,
                "HandRuneGlow", "HandAsh", 0xDE8B4B,
                0.41f, 1.2f, 2f,
                "burning", 2.5f, 4f),

            // 特征技 · 香头·透洞：香头暗烫的痕迹锁住衣料，由一点往里烧透，等对方察觉，已经晚了半寸。
            new TechniqueRow(
                "tq_xiangtou_toudong", "香头·透洞", "Incense Tip: Burn Through",
                "香头暗烫的痕迹锁住衣料，由一点往里烧透，等对方察觉，已经晚了半寸。",
                TechniqueId.Hex, "sprite_055", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Dot, AbilityFxPattern.Attach,
                "HandRuneGlow", "HandAsh", 0xEC9A58,
                0.43f, 1.7f, 4f,
                "burning", 3f, 10f),

            // 普攻起手 · 炉渣·撒渣：抬脚把烧剩的炉渣扫成一片地面波纹，热灰贴脚，踩上去的人步子先慢半拍。
            new TechniqueRow(
                "tq_luzha_sazha", "炉渣·撒渣", "Cinder Slag: Scatter",
                "抬脚把烧剩的炉渣扫成一片地面波纹，热灰贴脚，踩上去的人步子先慢半拍。",
                TechniqueId.Hex, "sprite_056", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Wave,
                "HandAsh", "HandEmber", 0xB07A4A,
                0.45f, 1.5f, 1.6f,
                "slow", 2.5f, 4f),

            // 特征技 · 炉渣·拖步：炉渣在脚下铺成三重热环，灰屑黏着鞋底，拖得了脚步，却拦不住去路。
            new TechniqueRow(
                "tq_luzha_tuobu", "炉渣·拖步", "Cinder Slag: Slow Step",
                "炉渣在脚下铺成三重热环，灰屑黏着鞋底，拖得了脚步，却拦不住去路。",
                TechniqueId.Hex, "sprite_056", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Field,
                "HandAsh", "HandEmber", 0xBE8856,
                0.47f, 2.2f, 3f,
                "slow", 3f, 10f),

            // 普攻起手 · 火绒·贴肉：最冷的时候把怀里火绒贴肉一按，心脉双拍，这一下子血就热了，热完也退得干净。
            new TechniqueRow(
                "tq_huorong_tierou", "火绒·贴肉", "Char Cloth: Skin Press",
                "最冷的时候把怀里火绒贴肉一按，心脉双拍，这一下子血就热了，热完也退得干净。",
                TechniqueId.Boon, "sprite_057", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandAsh", "HandEmber", 0xD88F50,
                0.44f, 1.2f, 2f,
                "rage", 3f, 4f),

            // 特征技 · 火绒·催血：火绒在衣襟里搓出一团红，余烬升腾催起一时血气，气短而尽，难负大风。
            new TechniqueRow(
                "tq_huorong_cuixue", "火绒·催血", "Char Cloth: Blood Rush",
                "火绒在衣襟里搓出一团红，余烬升腾催起一时血气，气短而尽，难负大风。",
                TechniqueId.Boon, "sprite_057", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandAsh", "HandEmber", 0xE89E5E,
                0.46f, 1.8f, 4f,
                "rage", 3f, 10f),

            // 普攻起手 · 薪屑·攥星：柴屑在掌心一攥攥出火星子，散成三颗细点弹出去，细小扎人，落在衣缝里。
            new TechniqueRow(
                "tq_xinxie_zuanxing", "薪屑·攥星", "Splinter: Grasp Spark",
                "柴屑在掌心一攥攥出火星子，散成三颗细点弹出去，细小扎人，落在衣缝里。",
                TechniqueId.Ranged, "sprite_058", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandEmber", "HandScorch", 0xE59B55,
                0.48f, 1.2f, 1.5f,
                "burning", 2f, 4f),
        };
    }
}
