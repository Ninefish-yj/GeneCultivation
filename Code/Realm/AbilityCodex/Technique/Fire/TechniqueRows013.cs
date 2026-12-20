namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 其余超能技巧行表（第 4 批，52 条）：纯数据，不引用 Unity；由 tools/gen_tech_126.py 生成。
    /// </summary>
    internal static class TechniqueRows013
    {
        internal static readonly TechniqueRow[] All =
        {
            // 特征技 · 薪屑·扎身：碎木屑带着火星如连刺雨般扑面扎来，挠人最痒也最轻，拍不干净那点余烫。
            new TechniqueRow(
                "tq_xinxie_zhashen", "薪屑·扎身", "Splinter: Prickle",
                "碎木屑带着火星如连刺雨般扑面扎来，挠人最痒也最轻，拍不干净那点余烫。",
                TechniqueId.Melee, "sprite_058", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandEmber", "HandScorch", 0xF2A862,
                0.5f, 1.9f, 3f,
                "burning", 2.5f, 10f),

            // 普攻起手 · 烟煤·黑烟：往火里添半块没烧透的烟煤，黑烟在半空滚成一团，顺着风往人脸上扑过去。
            new TechniqueRow(
                "tq_yanmei_heiyan", "烟煤·黑烟", "Coal Smoke: Black Smoke",
                "往火里添半块没烧透的烟煤，黑烟在半空滚成一团，顺着风往人脸上扑过去。",
                TechniqueId.Hex, "sprite_059", 1, 1,
                AbilityCostKind.Environment, 0.01f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Burst,
                "HandAsh", "HandEmber", 0x9C7A58,
                0.45f, 1.3f, 1.6f,
                "weakened", 2.5f, 4f),

            // 特征技 · 烟煤·呛人：黑烟摊成一道烟幕呛得人退、咳、眼淌泪，烟散了也就完了，成不了气候。
            new TechniqueRow(
                "tq_yanmei_qiangren", "烟煤·呛人", "Coal Smoke: Choke",
                "黑烟摊成一道烟幕呛得人退、咳、眼淌泪，烟散了也就完了，成不了气候。",
                TechniqueId.Hex, "sprite_059", 1, 1,
                AbilityCostKind.Environment, 0.01f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Burst,
                "HandAsh", "HandEmber", 0xAC8A66,
                0.47f, 2.1f, 3f,
                "weakened", 3f, 10f),

            // 普攻起手 · 焦痕·摁痕：在木石或皮肉上摁下一道焦痕，焦烙般的印记贴着对方，从此那块地方一碰就疼。
            new TechniqueRow(
                "tq_jiaohen_anxia", "焦痕·摁痕", "Scorch Mark: Press Mark",
                "在木石或皮肉上摁下一道焦痕，焦烙般的印记贴着对方，从此那块地方一碰就疼。",
                TechniqueId.Hex, "sprite_060", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "HandScorch", "HandAsh", 0x8E6A4A,
                0.42f, 1.2f, 2f,
                "burning", 2.5f, 4f),

            // 特征技 · 焦痕·旧创：焦痕不灭也不长，锁标记般压在旧伤上，一暖就烫，新皮再生之前都消不掉。
            new TechniqueRow(
                "tq_jiaohen_jiuchuang", "焦痕·旧创", "Scorch Mark: Old Wound",
                "焦痕不灭也不长，锁标记般压在旧伤上，一暖就烫，新皮再生之前都消不掉。",
                TechniqueId.Hex, "sprite_060", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "HandScorch", "HandAsh", 0x9E7A56,
                0.44f, 1.6f, 4f,
                "burning", 3f, 10f),

            // 普攻起手 · 星火·搓窜：指腹一搓，一颗星火划着短弧落在干草里，慢慢亮、慢慢暗，点不亮多大的地方。
            new TechniqueRow(
                "tq_xinghuo_cuocuan", "星火·搓窜", "Tiny Spark: Rub",
                "指腹一搓，一颗星火划着短弧落在干草里，慢慢亮、慢慢暗，点不亮多大的地方。",
                TechniqueId.Ranged, "sprite_061", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandEmber", "HandEmber", 0xEFAE4E,
                0.47f, 1.2f, 1.5f,
                "burning", 2.5f, 4f),

            // 特征技 · 星火·落垛：星火落进草垛摊成一圈小火，沿环火舌细细起伏，风一过亮一下，终究不成燎原。
            new TechniqueRow(
                "tq_xinghuo_luoduo", "星火·落垛", "Tiny Spark: Hay Drop",
                "星火落进草垛摊成一圈小火，沿环火舌细细起伏，风一过亮一下，终究不成燎原。",
                TechniqueId.Field, "sprite_061", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Dot, AbilityFxPattern.Field,
                "HandEmber", "HandEmber", 0xFBC060,
                0.48f, 1.8f, 3f,
                "burning", 3f, 10f),

            // 普攻起手 · 热灰·扬灰：扬一把尚有余温的热灰罩向对方，灰浪兜头扑下，那人咳着往后退了半步。
            new TechniqueRow(
                "tq_rehui_yanghui", "热灰·扬灰", "Warm Ash: Ash Puff",
                "扬一把尚有余温的热灰罩向对方，灰浪兜头扑下，那人咳着往后退了半步。",
                TechniqueId.Ranged, "sprite_062", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandAsh", "HandEmber", 0xB98B62,
                0.43f, 1.5f, 1.6f,
                "burning", 2.5f, 4f),

            // 特征技 · 热灰·闷烫：热灰贴皮摊成一片闷烫火池，抖得掉大半，抖不掉那一阵燥，须臾便冷再无余力。
            new TechniqueRow(
                "tq_rehui_mentang", "热灰·闷烫", "Warm Ash: Smother",
                "热灰贴皮摊成一片闷烫火池，抖得掉大半，抖不掉那一阵燥，须臾便冷再无余力。",
                TechniqueId.Field, "sprite_062", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Dot, AbilityFxPattern.Field,
                "HandAsh", "HandEmber", 0xC99B72,
                0.45f, 2.2f, 4f,
                "burning", 3f, 10f),

            // 普攻起手 · 蜂蜡·软蜡：体温化成一团软蜡裹在掌心，泡罩般拢住一只手，先抵得住迎面吹来的冷风。
            new TechniqueRow(
                "tq_fengla_roula", "蜂蜡·软蜡", "Beeswax Glow: Soft Wax",
                "体温化成一团软蜡裹在掌心，泡罩般拢住一只手，先抵得住迎面吹来的冷风。",
                TechniqueId.Boon, "sprite_063", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandEmber", 0xE9B45A,
                0.44f, 1.2f, 2f,
                "shield", 3f, 4f),

            // 特征技 · 蜂蜡·避风：软蜡揉开抹在手背，旋环屏障护住周身，抵得住小火，蜡一硬暖也就停了。
            new TechniqueRow(
                "tq_fengla_difeng", "蜂蜡·避风", "Beeswax Glow: Wind Shield",
                "软蜡揉开抹在手背，旋环屏障护住周身，抵得住小火，蜡一硬暖也就停了。",
                TechniqueId.Boon, "sprite_063", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandEmber", 0xF6C46A,
                0.46f, 1.8f, 4f,
                "shield", 3f, 10f),

            // 普攻起手 · 蜡炬·立炬：蜂蜡凝成一支短炬立在脚边，冠形光环拢住方寸，火不大，却稳稳燃着不晃。
            new TechniqueRow(
                "tq_laju_litu", "蜡炬·立炬", "Wax Torch: Stand",
                "蜂蜡凝成一支短炬立在脚边，冠形光环拢住方寸，火不大，却稳稳燃着不晃。",
                TechniqueId.Boon, "sprite_064", 2, 2,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandEmber", 0xF0C068,
                0.54f, 1.7f, 2f,
                "shield", 3f, 4f),

            // 特征技 · 蜡炬·稳心：短炬火光铺成三层暖场，光里的人多一分胆气也多一分安稳，离炬太远便守不住。
            new TechniqueRow(
                "tq_laju_wengxin", "蜡炬·稳心", "Wax Torch: Steady Hearth",
                "短炬火光铺成三层暖场，光里的人多一分胆气也多一分安稳，离炬太远便守不住。",
                TechniqueId.Boon, "sprite_064", 2, 2,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Buff, AbilityFxPattern.Field,
                "HandRuneGlow", "HandEmber", 0xFFD080,
                0.56f, 2.5f, 5f,
                "shield", 4f, 10f),

            // 普攻起手 · 埋炭·藏红：把一块红炭埋进灰里，地上先炸起一小撮暗红火头，面上看着冷，底下还留着红。
            new TechniqueRow(
                "tq_maitan_yincang", "埋炭·藏红", "Buried Ember: Hidden Red",
                "把一块红炭埋进灰里，地上先炸起一小撮暗红火头，面上看着冷，底下还留着红。",
                TechniqueId.Hex, "sprite_065", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Dot, AbilityFxPattern.Burst,
                "HandAsh", "HandEmber", 0xC97A3A,
                0.45f, 1.2f, 1.8f,
                "burning", 2.5f, 4f),

            // 特征技 · 埋炭·烫脚：红炭埋进灰中摊成一片温火池，灰薄的地方一脚踩进去就陷住，烫得人缩脚。
            new TechniqueRow(
                "tq_maitan_tangjiao", "埋炭·烫脚", "Buried Ember: Burned Foot",
                "红炭埋进灰中摊成一片温火池，灰薄的地方一脚踩进去就陷住，烫得人缩脚。",
                TechniqueId.Field, "sprite_065", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Dot, AbilityFxPattern.Field,
                "HandAsh", "HandEmber", 0xD98A48,
                0.47f, 2f, 4f,
                "burning", 3f, 10f),

            // 普攻起手 · 闷炭·压盖：炭压上盖，火全被闷在下面，三重热环压着烟气越积越浓，只等盖子一掀。
            new TechniqueRow(
                "tq_mentan_mengai", "闷炭·压盖", "Smothered Coal: Lid Press",
                "炭压上盖，火全被闷在下面，三重热环压着烟气越积越浓，只等盖子一掀。",
                TechniqueId.Hex, "sprite_066", 2, 2,
                AbilityCostKind.Environment, 0.01f,
                AbilityEffectKind.Dot, AbilityFxPattern.Field,
                "HandScorch", "HandAsh", 0xD57A2E,
                0.59f, 2.1f, 1.8f,
                "burning", 3f, 4f),

            // 特征技 · 闷炭·热浪：炉盖掀开一条缝，热浪裹着火星成洪流粗束扑出，憋了一时的热全在这一口。
            new TechniqueRow(
                "tq_mentan_relang", "闷炭·热浪", "Smothered Coal: Heat Surge",
                "炉盖掀开一条缝，热浪裹着火星成洪流粗束扑出，憋了一时的热全在这一口。",
                TechniqueId.Ranged, "sprite_066", 2, 2,
                AbilityCostKind.Environment, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandScorch", "HandAsh", 0xE58A3E,
                0.61f, 2.8f, 5f,
                "burning", 4f, 10f),

            // 普攻起手 · 火引·弹捻：纸捻火引往空中一弹，一道直火线送出去，像一封送出去的信，落谁身上谁拆。
            new TechniqueRow(
                "tq_huoyin_tanlian", "火引·弹捻", "Lit Dispatch: Twirl",
                "纸捻火引往空中一弹，一道直火线送出去，像一封送出去的信，落谁身上谁拆。",
                TechniqueId.Ranged, "sprite_067", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandEmber", "HandScorch", 0xF2A44A,
                0.48f, 1.2f, 1.5f,
                "burning", 2.5f, 4f),

            // 特征技 · 火引·散点：火引半路散成几粒火点，三颗一簇落向前方，点不着大窑，也成不了大器。
            new TechniqueRow(
                "tq_huoyin_sandian", "火引·散点", "Lit Dispatch: Scatter Dots",
                "火引半路散成几粒火点，三颗一簇落向前方，点不着大窑，也成不了大器。",
                TechniqueId.Ranged, "sprite_067", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandEmber", "HandScorch", 0xFFB45A,
                0.5f, 1.9f, 3f,
                "burning", 2.5f, 10f),

            // 普攻起手 · 引纸·纸飞：纸片一飞，三重火浪跟着纸去找下家，纸燃成灰，火就扑到灰落的地方。
            new TechniqueRow(
                "tq_yinzhi_zhifei", "引纸·纸飞", "Paper Lure: Paper Fly",
                "纸片一飞，三重火浪跟着纸去找下家，纸燃成灰，火就扑到灰落的地方。",
                TechniqueId.Ranged, "sprite_068", 2, 2,
                AbilityCostKind.Environment, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandEmbersFloat", "HandEmber", 0xF09A3C,
                0.6f, 1.9f, 1.8f,
                "burning", 3f, 4f),

            // 特征技 · 引纸·连片：纸屑落地带着蓝火，折线连锁一片连着另一片，纸尽火休，仍是行走江湖的小手段。
            new TechniqueRow(
                "tq_yinzhi_lianpian", "引纸·连片", "Paper Lure: Chain Sheet",
                "纸屑落地带着蓝火，折线连锁一片连着另一片，纸尽火休，仍是行走江湖的小手段。",
                TechniqueId.Hex, "sprite_068", 2, 2,
                AbilityCostKind.Environment, 0.01f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "HandEmbersFloat", "HandEmber", 0xFFAA4C,
                0.62f, 2.6f, 5f,
                "burning", 4f, 10f),

            // 普攻起手 · 灶心·掏红：从灶膛最中心夹出那块红，隔着手帕一按拍出去，一块不大的热，逼得人退一步。
            new TechniqueRow(
                "tq_zaoxin_taohong", "灶心·掏红", "Stove Core: Pull Red",
                "从灶膛最中心夹出那块红，隔着手帕一按拍出去，一块不大的热，逼得人退一步。",
                TechniqueId.Melee, "sprite_069", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandEmber", "HandAsh", 0xDE8F42,
                0.47f, 1.2f, 1.5f,
                "burning", 2.5f, 4f),

            // 特征技 · 灶心·拍出：掌心红炭拍出后双响爆开，热势一圈荡开，够逼开一人，也就只能逼开这一人。
            new TechniqueRow(
                "tq_zaoxin_paichu", "灶心·拍出", "Stove Core: Palm Slam",
                "掌心红炭拍出后双响爆开，热势一圈荡开，够逼开一人，也就只能逼开这一人。",
                TechniqueId.Melee, "sprite_069", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandEmber", "HandAsh", 0xEC9E52,
                0.49f, 1.9f, 3f,
                "burning", 2.5f, 10f),

            // 普攻起手 · 灶膛·膛门：膛门一拉开，火幕贴着地皮扑出三尺，卷得着门口的，卷不着院子里的。
            new TechniqueRow(
                "tq_zhaotang_tangmen", "灶膛·膛门", "Stove Chamber: Door Open",
                "膛门一拉开，火幕贴着地皮扑出三尺，卷得着门口的，卷不着院子里的。",
                TechniqueId.Ranged, "sprite_070", 2, 2,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandScorch", "HandEmber", 0xE88636,
                0.66f, 2.3f, 1.8f,
                "burning", 3f, 4f),

            // 特征技 · 灶膛·火舌：灶膛火舌从膛口横卷而出，裂网喷口贴地蔓延，院墙之外，就只余烟了。
            new TechniqueRow(
                "tq_zhaotang_huoshe", "灶膛·火舌", "Stove Chamber: Flame Tongue",
                "灶膛火舌从膛口横卷而出，裂网喷口贴地蔓延，院墙之外，就只余烟了。",
                TechniqueId.Field, "sprite_070", 2, 2,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "HandScorch", "HandEmber", 0xF89646,
                0.68f, 3f, 5f,
                "burning", 4f, 10f),

            // 普攻起手 · 灯油·滴线：指尖一弹，一滴油落向脚边，火苗顺着油迹拖出一条细细的亮线。
            new TechniqueRow(
                "tq_dengyou_di", "灯油·滴线", "Lamp Oil: Drip Line",
                "指尖一弹，一滴油落向脚边，火苗顺着油迹拖出一条细细的亮线。",
                TechniqueId.Ranged, "sprite_071", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandEmbersFloat", "HandEmber", 0xE6A54A,
                0.45f, 1.2f, 1.8f,
                "burning", 2.8f, 4f),

            // 特征技 · 灯油·走线：油迹贴着地面蜿蜒爬开，火丝一节节往前烧，只走得出这么一条路。
            new TechniqueRow(
                "tq_dengyou_huoxian", "灯油·走线", "Lamp Oil: Creeping Trail",
                "油迹贴着地面蜿蜒爬开，火丝一节节往前烧，只走得出这么一条路。",
                TechniqueId.Ranged, "sprite_071", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "HandEmbersFloat", "HandEmber", 0xE6A54A,
                0.48f, 1.8f, 2.8f,
                "burning", 3f, 10f),

            // 普攻起手 · 油灯·拨焰：灯芯被拨得一跳，挑出一撮短焰撩向对面，焰头一晃便收了回去。
            new TechniqueRow(
                "tq_youdeng_boyan", "油灯·拨焰", "Filling Lamp: Wick Touch",
                "灯芯被拨得一跳，挑出一撮短焰撩向对面，焰头一晃便收了回去。",
                TechniqueId.Ranged, "sprite_072", 2, 2,
                AbilityCostKind.Lifespan, 0.006f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandRuneGlow", "HandEmbersFloat", 0xF2B458,
                0.54f, 1.9f, 1.5f,
                null, 0f, 4f),

            // 特征技 · 油灯·添焰：往灯里添一勺寿油，灯焰立时拔高一圈，灯下的人暖亮安稳，影子都缩了回去。
            new TechniqueRow(
                "tq_youdeng_tianyan", "油灯·添焰", "Filling Lamp: Fed Flame",
                "往灯里添一勺寿油，灯焰立时拔高一圈，灯下的人暖亮安稳，影子都缩了回去。",
                TechniqueId.Boon, "sprite_072", 2, 2,
                AbilityCostKind.Lifespan, 0.007f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandEmbersFloat", 0xF2B458,
                0.58f, 1.8f, 4.5f,
                "shield", 5f, 10f),

            // 普攻起手 · 火盆·搁盆：怀里的热气倒进一只盆里，盆沿腾起一小圈红火，只够围坐两三个人。
            new TechniqueRow(
                "tq_huopen_pen", "火盆·搁盆", "Brazier: Set Down",
                "怀里的热气倒进一只盆里，盆沿腾起一小圈红火，只够围坐两三个人。",
                TechniqueId.Field, "sprite_073", 1, 1,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "HandDivineCircle", "HandEmber", 0xE08036,
                0.45f, 1.2f, 1.8f,
                "burning", 2.8f, 4f),

            // 特征技 · 火盆·围暖：红炭在盆里沉沉烧着，一圈热意拢在身周，圈外的人便只管站着看。
            new TechniqueRow(
                "tq_huopen_wei", "火盆·围暖", "Brazier: Ring Warmth",
                "红炭在盆里沉沉烧着，一圈热意拢在身周，圈外的人便只管站着看。",
                TechniqueId.Field, "sprite_073", 1, 1,
                AbilityCostKind.BodyHeat, 0.014f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandDivineCircle", "HandEmber", 0xE08036,
                0.48f, 1.9f, 3.5f,
                "burning", 3f, 10f),

            // 普攻起手 · 盆炭·撒炭：一盆红炭拨散着泼出去，地上星星点点全是烫人的红点，踩上去就得跳。
            new TechniqueRow(
                "tq_pentan_sa", "盆炭·撒炭", "Brazier Coal: Scatter",
                "一盆红炭拨散着泼出去，地上星星点点全是烫人的红点，踩上去就得跳。",
                TechniqueId.Field, "sprite_074", 2, 2,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "HandScorch", "HandScorch", 0xE8762A,
                0.62f, 2.1f, 1.8f,
                "burning", 3f, 4f),

            // 特征技 · 盆炭·踏炭：炭块一颗颗埋进土里暗烧，每一步落下都烫得缩脚，踩灭了也就那一阵。
            new TechniqueRow(
                "tq_pentan_tan", "盆炭·踏炭", "Brazier Coal: Hot Coals",
                "炭块一颗颗埋进土里暗烧，每一步落下都烫得缩脚，踩灭了也就那一阵。",
                TechniqueId.Field, "sprite_074", 2, 2,
                AbilityCostKind.BodyHeat, 0.014f,
                AbilityEffectKind.Dot, AbilityFxPattern.Field,
                "HandScorch", "HandScorch", 0xE8762A,
                0.7f, 2.8f, 3.5f,
                "burning", 4f, 10f),

            // 普攻起手 · 烽烟·起烟：湿柴点起，一股黑烟直直升上半空，近处的人被熏得眯起了眼。
            new TechniqueRow(
                "tq_fengyan_chong", "烽烟·起烟", "Beacon Smoke: First Puff",
                "湿柴点起，一股黑烟直直升上半空，近处的人被熏得眯起了眼。",
                TechniqueId.Hex, "sprite_075", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Burst,
                "HandAsh", "HandEmber", 0xA08260,
                0.44f, 1.2f, 1.6f,
                "weakened", 2.8f, 4f),

            // 特征技 · 烽烟·直烟：一道浓烟压得笔直翻上高处，四野皆可望见，烟里的人却喘不匀、睁不开眼。
            new TechniqueRow(
                "tq_fengyan_shen", "烽烟·直烟", "Beacon Smoke: Straight Column",
                "一道浓烟压得笔直翻上高处，四野皆可望见，烟里的人却喘不匀、睁不开眼。",
                TechniqueId.Hex, "sprite_075", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Field,
                "HandAsh", "HandEmber", 0xA08260,
                0.46f, 1.9f, 3.2f,
                "weakened", 3f, 10f),

            // 普攻起手 · 狼烟·卷地：烟加了油渣压得很低，贴着地皮一卷，迎面扑来裹住下盘，叫人脚步发沉。
            new TechniqueRow(
                "tq_langyan_juan", "狼烟·卷地", "Wolf Smoke: Ground Roll",
                "烟加了油渣压得很低，贴着地皮一卷，迎面扑来裹住下盘，叫人脚步发沉。",
                TechniqueId.Hex, "sprite_076", 2, 2,
                AbilityCostKind.BodyHeat, 0.015f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Burst,
                "HandAsh", "HandScorch", 0x9C7248,
                0.59f, 2.5f, 1.8f,
                "weakened", 3f, 4f),

            // 特征技 · 狼烟·裹身：黑烟顺着沟渠漫开，把人裹在烟团里看不清前路，散得慢，一时也挣不出去。
            new TechniqueRow(
                "tq_langyan_man", "狼烟·裹身", "Wolf Smoke: Engulf",
                "黑烟顺着沟渠漫开，把人裹在烟团里看不清前路，散得慢，一时也挣不出去。",
                TechniqueId.Hex, "sprite_076", 2, 2,
                AbilityCostKind.BodyHeat, 0.021f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Field,
                "HandAsh", "HandScorch", 0x9C7248,
                0.66f, 3.2f, 3.6f,
                "weakened", 4f, 10f),

            // 普攻起手 · 余温·拢温：死灰里最后一点热被拢进掌心，按在旧伤上，一线疼意随着暖意散开。
            new TechniqueRow(
                "tq_yuwen_long", "余温·拢温", "Lingering Warmth: Gather",
                "死灰里最后一点热被拢进掌心，按在旧伤上，一线疼意随着暖意散开。",
                TechniqueId.Boon, "sprite_077", 2, 2,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Heal, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandAsh", 0xE2B06A,
                0.5f, 1.2f, 2f,
                "shield", 3f, 4f),

            // 特征技 · 余温·按伤：掌底那点热贴着伤口轻轻一按，护住将散的气力，断骨重伤却暖不开。
            new TechniqueRow(
                "tq_yuwen_anshang", "余温·按伤", "Lingering Warmth: Press Wound",
                "掌底那点热贴着伤口轻轻一按，护住将散的气力，断骨重伤却暖不开。",
                TechniqueId.Boon, "sprite_077", 2, 2,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandAsh", 0xE2B06A,
                0.56f, 1.6f, 3.6f,
                "shield", 4f, 10f),

            // 普攻起手 · 轻烟·送烟：掌心冒出一缕灰白烟，贴着地皮游过去，迎面便是一股呛人的酸。
            new TechniqueRow(
                "tq_qingyan_song", "轻烟·送烟", "Light Smoke: Puff",
                "掌心冒出一缕灰白烟，贴着地皮游过去，迎面便是一股呛人的酸。",
                TechniqueId.Hex, "sprite_078", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Burst,
                "HandAsh", "HandEmber", 0xA88866,
                0.47f, 1.2f, 1.5f,
                "weakened", 2.8f, 4f),

            // 特征技 · 轻烟·熏面：轻烟缠到眼前不散，呛得人红了眼眶，退上两步，这缕烟也就随风散了。
            new TechniqueRow(
                "tq_qingyan_xunmian", "轻烟·熏面", "Light Smoke: Sting Eyes",
                "轻烟缠到眼前不散，呛得人红了眼眶，退上两步，这缕烟也就随风散了。",
                TechniqueId.Hex, "sprite_078", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "HandAsh", "HandEmber", 0xA88866,
                0.5f, 1.8f, 3f,
                "weakened", 3f, 10f),

            // 普攻起手 · 烟幕·铺幕：浓烟压出来铺开成一片幕，三步之内人影模糊，谁都辨不清对面是谁。
            new TechniqueRow(
                "tq_yanmu_pu", "烟幕·铺幕", "Smoke Screen: Unfurl",
                "浓烟压出来铺开成一片幕，三步之内人影模糊，谁都辨不清对面是谁。",
                TechniqueId.Hex, "sprite_079", 2, 2,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Field,
                "HandAsh", "HandScorch", 0x927A5E,
                0.62f, 2.5f, 1.8f,
                "slow", 3f, 4f),

            // 特征技 · 烟幕·障眼：三层浓烟漫成厚幕，幕里伸手不见指尖，步子在雾里也一寸寸慢下来。
            new TechniqueRow(
                "tq_yanmu_zhang", "烟幕·障眼", "Smoke Screen: Blanket",
                "三层浓烟漫成厚幕，幕里伸手不见指尖，步子在雾里也一寸寸慢下来。",
                TechniqueId.Hex, "sprite_079", 2, 2,
                AbilityCostKind.BodyHeat, 0.014f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Field,
                "HandAsh", "HandScorch", 0x927A5E,
                0.7f, 3.2f, 3.5f,
                "slow", 4f, 10f),

            // 普攻起手 · 烟罗·牵网：十指一牵，半空浮起一张灰红的罗网，网眼里火屑细如飞尘。
            new TechniqueRow(
                "tq_yanluo_qian", "烟罗·牵网", "Smoke Weave: Draw Web",
                "十指一牵，半空浮起一张灰红的罗网，网眼里火屑细如飞尘。",
                TechniqueId.Ranged, "sprite_080", 3, 3,
                AbilityCostKind.Health, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandAsh", "HandRuneGlow", 0x7E6A54,
                0.79f, 2.9f, 1.8f,
                "burning", 3f, 4f),

            // 特征技 · 烟罗·缠网：烟丝顺着身缠一圈圈收紧，火屑磨出满身红痕，人一挣便烫得更深。
            new TechniqueRow(
                "tq_yanluo_shou", "烟罗·缠网", "Smoke Weave: Tighten",
                "烟丝顺着身缠一圈圈收紧，火屑磨出满身红痕，人一挣便烫得更深。",
                TechniqueId.Hex, "sprite_080", 3, 3,
                AbilityCostKind.Health, 0.028f,
                AbilityEffectKind.Damage, AbilityFxPattern.Chain,
                "HandAsh", "HandRuneGlow", 0x7E6A54,
                0.89f, 3.6f, 3.2f,
                "burning", 4f, 10f),

            // 普攻起手 · 萤火·点萤：捏出一点黄绿萤光抛出去，忽明忽暗地飘，专挑没遮住的缝隙往里钻。
            new TechniqueRow(
                "tq_yinghuo_dian", "萤火·点萤", "Firefly Glow: Spark",
                "捏出一点黄绿萤光抛出去，忽明忽暗地飘，专挑没遮住的缝隙往里钻。",
                TechniqueId.Ranged, "sprite_081", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandEmber", "HandEmbersFloat", 0xE9C45E,
                0.5f, 1.2f, 1.5f,
                "burning", 2f, 4f),

            // 特征技 · 萤火·钻隙：那点光绕过袖子贴臂弯钻进去，扎一下细小却清楚，拍掉时只余一点焦味。
            new TechniqueRow(
                "tq_yinghuo_zuanxi", "萤火·钻隙", "Firefly Glow: Slip In",
                "那点光绕过袖子贴臂弯钻进去，扎一下细小却清楚，拍掉时只余一点焦味。",
                TechniqueId.Ranged, "sprite_081", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Dot, AbilityFxPattern.Projectile,
                "HandEmber", "HandEmbersFloat", 0xE9C45E,
                0.55f, 1.7f, 2.6f,
                "burning", 2.5f, 10f),

            // 普攻起手 · 火萤·撒群：一哄撒出指头大的火萤，亮成一片往对面飘去，领头几只先撞进人前。
            new TechniqueRow(
                "tq_huoying_san", "火萤·撒群", "Ember Swarm: Release",
                "一哄撒出指头大的火萤，亮成一片往对面飘去，领头几只先撞进人前。",
                TechniqueId.Ranged, "sprite_082", 2, 2,
                AbilityCostKind.BodyHeat, 0.01f,
                AbilityEffectKind.Dot, AbilityFxPattern.Wave,
                "HandEmbersFloat", "HandEmber", 0xEFB24A,
                0.65f, 2.3f, 1.8f,
                "burning", 2.8f, 4f),

            // 特征技 · 火萤·围旋：群萤围着人打转，袖口领口都被钻遍，拍得死一只，拍不死一层。
            new TechniqueRow(
                "tq_huoying_rao", "火萤·围旋", "Ember Swarm: Whirl",
                "群萤围着人打转，袖口领口都被钻遍，拍得死一只，拍不死一层。",
                TechniqueId.Summon, "sprite_082", 2, 2,
                AbilityCostKind.BodyHeat, 0.014f,
                AbilityEffectKind.Dot, AbilityFxPattern.Summon,
                "HandEmbersFloat", "HandEmber", 0xEFB24A,
                0.73f, 3f, 3.6f,
                "burning", 4f, 10f),

            // 普攻起手 · 火雨·落雨：大片火星扬上天空再纷纷落下，红点子砸在檐上噼啪作响，躲开一处也躲不开满空。
            new TechniqueRow(
                "tq_huoyu_luo", "火雨·落雨", "Spark Shower: Fall",
                "大片火星扬上天空再纷纷落下，红点子砸在檐上噼啪作响，躲开一处也躲不开满空。",
                TechniqueId.Field, "sprite_083", 3, 3,
                AbilityCostKind.BodyHeat, 0.015f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "HandEmbersFloat", "HandScorch", 0xF09A36,
                0.84f, 3.3f, 1.8f,
                "burning", 3f, 4f),

            // 特征技 · 火雨·滂落：火屑密得连成一场雨，铺头盖面往下压，三五丈内无处不沾着红点。
            new TechniqueRow(
                "tq_huoyu_pang", "火雨·滂落", "Spark Shower: Downpour",
                "火屑密得连成一场雨，铺头盖面往下压，三五丈内无处不沾着红点。",
                TechniqueId.Field, "sprite_083", 3, 3,
                AbilityCostKind.BodyHeat, 0.021f,
                AbilityEffectKind.Dot, AbilityFxPattern.Field,
                "HandEmbersFloat", "HandScorch", 0xF09A36,
                0.95f, 4f, 3.4f,
                "burning", 4f, 10f),

            // 普攻起手 · 炭火·按烙：攥着烧透的炭块往衣襟上一按，炭不冒火只闷着烫，一缕焦味腾起。
            new TechniqueRow(
                "tq_tanhuo_an", "炭火·按烙", "Charcoal Fire: Press",
                "攥着烧透的炭块往衣襟上一按，炭不冒火只闷着烫，一缕焦味腾起。",
                TechniqueId.Melee, "sprite_084", 1, 1,
                AbilityCostKind.BodyHeat, 0.005f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandEmber", "HandAsh", 0xD87A38,
                0.5f, 1.2f, 1.5f,
                "burning", 2.8f, 4f),
        };
    }
}
