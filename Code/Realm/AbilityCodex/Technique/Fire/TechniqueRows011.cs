namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 其余超能技巧行表（第 2 批，52 条）：纯数据，不引用 Unity；由 tools/gen_tech_126.py 生成。
    /// </summary>
    internal static class TechniqueRows011
    {
        internal static readonly TechniqueRow[] All =
        {
            // 特征技 · 旋焰·涡心火：身周三丈的火被带成一个圈，涡心看着最静，落进其中也最烫。
            new TechniqueRow(
                "tq_xuanyan_woxin", "旋焰·涡心火", "Whirl Flame: Vortex Core",
                "身周三丈的火被带成一个圈，涡心看着最静，落进其中也最烫。",
                TechniqueId.Ranged, "sprite_028", 4, 4,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "DetailedFireVortex", "HandScorch", 0xFF7A18,
                1.05f, 3.9f, 3.2f,
                "burning", 3f, 10f),

            // 控制技 · 旋焰·卷缠：火缎顺着来势缠上手腕腰侧，越收越紧，人被卷得站不稳脚。
            new TechniqueRow(
                "tq_xuanyan_juanchan", "旋焰·卷缠", "Whirl Flame: Coiling Bind",
                "火缎顺着来势缠上手腕腰侧，越收越紧，人被卷得站不稳脚。",
                TechniqueId.Hex, "sprite_028", 4, 4,
                AbilityCostKind.Blood, 0.035f,
                AbilityEffectKind.Control, AbilityFxPattern.Chain,
                "DetailedFireVortex", "HandScorch", 0xFF7412,
                0.85f, 3f, 2.6f,
                "slowness", 2.5f, 12f),

            // 身法技 · 旋焰·转身步：借着涡势斜身一转，残影留在原处，人已滑到涡边另一侧。
            new TechniqueRow(
                "tq_xuanyan_zhuanshenbu", "旋焰·转身步", "Whirl Flame: Turning Step",
                "借着涡势斜身一转，残影留在原处，人已滑到涡边另一侧。",
                TechniqueId.Mobility, "sprite_028", 4, 4,
                AbilityCostKind.Blood, 0.025f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "DetailedFireVortex", "HandScorch", 0xFF9A38,
                0.63f, 3.1f, 2f,
                "dodge", 2.5f, 13f),

            // 普攻起手 · 炽幕·掠幕：火幕未起，先甩三枚弹星掠向对面，擦着幕边先燎一层皮毛。
            new TechniqueRow(
                "tq_chimu_lvemu", "炽幕·掠幕", "Blaze Curtain: Skimming Volley",
                "火幕未起，先甩三枚弹星掠向对面，擦着幕边先燎一层皮毛。",
                TechniqueId.Ranged, "sprite_029", 5, 5,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandDivineCircle", "DetailedFireVortex", 0xFF7A20,
                1.15f, 4.2f, 1.6f,
                "burning", 2.5f, 4f),

            // 特征技 · 炽幕·横焰幕：一幕炽焰自地升起横在敌我之间，穿幕者先被燎一层皮，进退两难。
            new TechniqueRow(
                "tq_chimu_hengyanmu", "炽幕·横焰幕", "Blaze Curtain: Horizontal Wall",
                "一幕炽焰自地升起横在敌我之间，穿幕者先被燎一层皮，进退两难。",
                TechniqueId.Field, "sprite_029", 5, 5,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandDivineCircle", "DetailedFireVortex", 0xFF6600,
                1.2f, 5f, 4f,
                "burning", 3f, 11f),

            // 控制技 · 炽幕·封门墙：火墙顺着去路合拢成环，把出口封死，踏入的人只觉得四面都热。
            new TechniqueRow(
                "tq_chimu_fengmenqiang", "炽幕·封门墙", "Blaze Curtain: Sealing Rampart",
                "火墙顺着去路合拢成环，把出口封死，踏入的人只觉得四面都热。",
                TechniqueId.Hex, "sprite_029", 5, 5,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Control, AbilityFxPattern.Field,
                "HandDivineCircle", "DetailedFireVortex", 0xFF6000,
                0.95f, 4.4f, 2.8f,
                "slowness", 3f, 13f),

            // 护体技 · 炽幕·障火披风：把炽幕余焰收作一件回旋披风贴在身外，替人挡下迎面扑来的火舌。
            new TechniqueRow(
                "tq_chimu_zhanghuopifeng", "炽幕·障火披风", "Blaze Curtain: Fireward Cloak",
                "把炽幕余焰收作一件回旋披风贴在身外，替人挡下迎面扑来的火舌。",
                TechniqueId.Boon, "sprite_029", 5, 5,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "HandDivineCircle", "DetailedFireVortex", 0xFF8A30,
                0.85f, 4.1f, 3.5f,
                "shield", 3.5f, 14f),

            // 普攻起手 · 炽焰冠·灼击：冠上灼气随抬手斩落，一记直劈带着白热，碰着的兵刃都发红。
            new TechniqueRow(
                "tq_chiyanguan_zhuoji", "炽焰冠·灼击", "Corona of Blaze: Scorch Strike",
                "冠上灼气随抬手斩落，一记直劈带着白热，碰着的兵刃都发红。",
                TechniqueId.Melee, "sprite_030", 6, 6,
                AbilityCostKind.Lifespan, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "HandRuneGlow", "HandDivineCircle", 0xFFE07A,
                1.25f, 1.9f, 1.5f,
                "burning", 2.5f, 4f),

            // 特征技 · 炽焰冠·加冠怒：一圈炽焰凝成冠冕戴上，此后出手皆带灼气，怒意随冠焰一同涨起。
            new TechniqueRow(
                "tq_chiyanguan_jiaguan", "炽焰冠·加冠怒", "Corona of Blaze: Crowned Wrath",
                "一圈炽焰凝成冠冕戴上，此后出手皆带灼气，怒意随冠焰一同涨起。",
                TechniqueId.Boon, "sprite_030", 6, 6,
                AbilityCostKind.Lifespan, 0.04f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandDivineCircle", 0xFFD24A,
                1.1f, 1.8f, 3.5f,
                "rage", 5f, 10f),

            // 控制技 · 炽焰冠·威压：冠火压出一道目形印落在对面，气势先泄，力道也跟着弱了一截。
            new TechniqueRow(
                "tq_chiyanguan_weiya", "炽焰冠·威压", "Corona of Blaze: Dread Press",
                "冠火压出一道目形印落在对面，气势先泄，力道也跟着弱了一截。",
                TechniqueId.Hex, "sprite_030", 6, 6,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "HandRuneGlow", "HandDivineCircle", 0xFFCE40,
                1f, 2f, 2.4f,
                "weakened", 2.5f, 12f),

            // 护体技 · 炽焰冠·冕光护：冠冕浮光收成一圈护冕，贴在身外替人承住周遭尚未散尽的热浪。
            new TechniqueRow(
                "tq_chiyanguan_mianguanghu", "炽焰冠·冕光护", "Corona of Blaze: Crownlight Ward",
                "冠冕浮光收成一圈护冕，贴在身外替人承住周遭尚未散尽的热浪。",
                TechniqueId.Boon, "sprite_030", 6, 6,
                AbilityCostKind.Lifespan, 0.04f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "HandRuneGlow", "HandDivineCircle", 0xFFE89A,
                0.95f, 1.8f, 4f,
                "shield", 4f, 15f),

            // 普攻起手 · 火种·弹灰：指尖轻弹，灰里那点红跳出一颗，落在甲面上又亮了一次。
            new TechniqueRow(
                "tq_huozhong_tanhui", "火种·弹灰", "Kindling Seed: Tossed Cinder",
                "指尖轻弹，灰里那点红跳出一颗，落在甲面上又亮了一次。",
                TechniqueId.Ranged, "sprite_031", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandEmber", "HandAsh", 0xFFB040,
                0.52f, 1.2f, 1.2f,
                "burning", 2f, 3f),

            // 特征技 · 火种·埋灰复燃：火种埋进浮灰里伏着，一旦蹭到可燃之物，先把那层灰烧成新的火。
            new TechniqueRow(
                "tq_huozhong_maihuifuran", "火种·埋灰复燃", "Kindling Seed: Ashbed Rekindling",
                "火种埋进浮灰里伏着，一旦蹭到可燃之物，先把那层灰烧成新的火。",
                TechniqueId.Field, "sprite_031", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Dot, AbilityFxPattern.Field,
                "HandEmber", "HandAsh", 0xFFA020,
                0.55f, 1.9f, 3f,
                "burning", 3f, 9f),

            // 变化技 · 火种·引绒：一点火星沾在衣角绒屑上留下焦痕，看着弱，却已把人引向易燃处。
            new TechniqueRow(
                "tq_huozhong_yinrong", "火种·引绒", "Kindling Seed: Lint Cue",
                "一点火星沾在衣角绒屑上留下焦痕，看着弱，却已把人引向易燃处。",
                TechniqueId.Hex, "sprite_031", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Attach,
                "HandEmber", "HandAsh", 0xFFA830,
                0.45f, 1.2f, 2.2f,
                "weakened", 2f, 10f),

            // 终结技 · 火种·燎原一点：灰中一点红被彻底引燃，轰然炸开一小片，来日之焰皆自此而起。
            new TechniqueRow(
                "tq_huozhong_liaanyidian", "火种·燎原一点", "Kindling Seed: One Wild Spark",
                "灰中一点红被彻底引燃，轰然炸开一小片，来日之焰皆自此而起。",
                TechniqueId.Ranged, "sprite_031", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandEmber", "HandAsh", 0xFFC060,
                0.72f, 2.1f, 3.2f,
                "burning", 3.5f, 17f),

            // 普攻起手 · 燃点·爆芒：顺手甩出一枚热弹，未及近身便炸开一蓬亮芒，把周围都点到最易燃。
            new TechniqueRow(
                "tq_randian_baomang", "燃点·爆芒", "Flashpoint: Burst Gleam",
                "顺手甩出一枚热弹，未及近身便炸开一蓬亮芒，把周围都点到最易燃。",
                TechniqueId.Ranged, "sprite_032", 2, 2,
                AbilityCostKind.Health, 0.01f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandEmber", "HandScorch", 0xFFA830,
                0.68f, 1.7f, 1.2f,
                "burning", 2f, 3f),

            // 特征技 · 燃点·即着：话音未落，身周热浪爆开，光声同起，没想烫谁，只是全点到了燃点。
            new TechniqueRow(
                "tq_randian_jizhao", "燃点·即着", "Flashpoint: Immediate Ignition",
                "话音未落，身周热浪爆开，光声同起，没想烫谁，只是全点到了燃点。",
                TechniqueId.Ranged, "sprite_032", 2, 2,
                AbilityCostKind.Health, 0.015f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandEmber", "HandScorch", 0xFF9418,
                0.75f, 2.5f, 2.5f,
                "burning", 3f, 9f),

            // 控制技 · 燃点·惊灼：灼浪骤然扑面一冲，对面一怔，动作被惊得顿在原地半瞬。
            new TechniqueRow(
                "tq_randian_jingzhuo", "燃点·惊灼", "Flashpoint: Startling Scorch",
                "灼浪骤然扑面一冲，对面一怔，动作被惊得顿在原地半瞬。",
                TechniqueId.Hex, "sprite_032", 2, 2,
                AbilityCostKind.Health, 0.018f,
                AbilityEffectKind.Control, AbilityFxPattern.Burst,
                "HandEmber", "HandScorch", 0xFF9A20,
                0.58f, 1.8f, 2f,
                "stunned", 1.5f, 11f),

            // 终结技 · 燃点·满点爆：热势攒到最满才一并爆开，双响叠着震开，近处都被这一把点燃。
            new TechniqueRow(
                "tq_randian_mandianbao", "燃点·满点爆", "Flashpoint: Full Detonation",
                "热势攒到最满才一并爆开，双响叠着震开，近处都被这一把点燃。",
                TechniqueId.Ranged, "sprite_032", 2, 2,
                AbilityCostKind.Health, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandEmber", "HandScorch", 0xFFB850,
                0.98f, 2.7f, 3.2f,
                "burning", 3.5f, 18f),

            // 普攻起手 · 回燃·推火：先往前逼出一线火浪，看着只是逼退，退路却已被悄悄记下。
            new TechniqueRow(
                "tq_huituran_tuihuo", "回燃·推火", "Backburn: Forth Push",
                "先往前逼出一线火浪，看着只是逼退，退路却已被悄悄记下。",
                TechniqueId.Ranged, "sprite_033", 3, 3,
                AbilityCostKind.BodyHeat, 0.015f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandScorch", "HandEmbersFloat", 0xFF9220,
                0.8f, 2.5f, 1.4f,
                "burning", 2.5f, 4f),

            // 特征技 · 回燃·反烧退路：火顺着退路回头烧回，三重环依次亮起，先前避到侧面的人前后皆被围住。
            new TechniqueRow(
                "tq_huituran_fanshaolu", "回燃·反烧退路", "Backburn: Retreating Fire",
                "火顺着退路回头烧回，三重环依次亮起，先前避到侧面的人前后皆被围住。",
                TechniqueId.Field, "sprite_033", 3, 3,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "HandScorch", "HandEmbersFloat", 0xFF8614,
                0.85f, 3.3f, 3.2f,
                "burning", 3f, 10f),

            // 身法技 · 回燃·侧身回火：侧身贴着火线滑开半步，回火只烧在残影上，人已换到火隙之间。
            new TechniqueRow(
                "tq_huituran_ceishen", "回燃·侧身回火", "Backburn: Sideward Turn",
                "侧身贴着火线滑开半步，回火只烧在残影上，人已换到火隙之间。",
                TechniqueId.Mobility, "sprite_033", 3, 3,
                AbilityCostKind.BodyHeat, 0.015f,
                AbilityEffectKind.Move, AbilityFxPattern.Burst,
                "HandScorch", "HandEmbersFloat", 0xFF9A30,
                0.55f, 2.4f, 1.8f,
                "dodge", 2f, 12f),

            // 终结技 · 回燃·前后夹烧：前波未退后波已至，前后火浪夹着碾过，留在中间的无处可避。
            new TechniqueRow(
                "tq_huituran_qianhoujiashao", "回燃·前后夹烧", "Backburn: Pincer Flames",
                "前波未退后波已至，前后火浪夹着碾过，留在中间的无处可避。",
                TechniqueId.Ranged, "sprite_033", 3, 3,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "HandScorch", "HandEmbersFloat", 0xFFA840,
                1.12f, 3.6f, 3.6f,
                "burning", 3.5f, 19f),

            // 普攻起手 · 焰轮·辐扫：焰轮贴着身横旋一圈，轮辐扫过之处，近身兵刃与皮肉都被烫了一遍。
            new TechniqueRow(
                "tq_yanlun_fusao", "焰轮·辐扫", "Flame Wheel: Spoke Sweep",
                "焰轮贴着身横旋一圈，轮辐扫过之处，近身兵刃与皮肉都被烫了一遍。",
                TechniqueId.Melee, "sprite_034", 4, 4,
                AbilityCostKind.Blood, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "DetailedFireVortex", "HandScorch", 0xFF8820,
                0.98f, 2.9f, 1.4f,
                "burning", 2.5f, 4f),

            // 特征技 · 焰轮·碾火轮：火凝成一轮大轮推着往前碾，轮辐卷着火焰，碰到的先烫一圈再抛出。
            new TechniqueRow(
                "tq_yanlun_nianhuolun", "焰轮·碾火轮", "Flame Wheel: Grinding Wheel",
                "火凝成一轮大轮推着往前碾，轮辐卷着火焰，碰到的先烫一圈再抛出。",
                TechniqueId.Ranged, "sprite_034", 4, 4,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "DetailedFireVortex", "HandScorch", 0xFF780F,
                1.05f, 3.6f, 3.2f,
                "burning", 3f, 10f),

            // 控制技 · 焰轮·卷辐：长鞭似的火辐甩出缠上四肢，把人拴在轮边随轮转半圈。
            new TechniqueRow(
                "tq_yanlun_juanfu", "焰轮·卷辐", "Flame Wheel: Snaring Spoke",
                "长鞭似的火辐甩出缠上四肢，把人拴在轮边随轮转半圈。",
                TechniqueId.Hex, "sprite_034", 4, 4,
                AbilityCostKind.Blood, 0.035f,
                AbilityEffectKind.Control, AbilityFxPattern.Chain,
                "DetailedFireVortex", "HandScorch", 0xFF720C,
                0.85f, 2.8f, 2.6f,
                "ds_rooted", 2.5f, 12f),

            // 终结技 · 焰轮·千碾：火轮在场上兜转千遍，环环相压，路过的地面都被碾得发红发软。
            new TechniqueRow(
                "tq_yanlun_qiannian", "焰轮·千碾", "Flame Wheel: Thousand Grinds",
                "火轮在场上兜转千遍，环环相压，路过的地面都被碾得发红发软。",
                TechniqueId.Field, "sprite_034", 4, 4,
                AbilityCostKind.Blood, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "DetailedFireVortex", "HandScorch", 0xFF9838,
                1.42f, 4f, 4f,
                "burning", 3.5f, 20f),

            // 普攻起手 · 焚圈·圈芒：沿圈甩出弧状火芒，一圈扫过，先把圈边的人逼得再退几步。
            new TechniqueRow(
                "tq_fenquan_quanmang", "焚圈·圈芒", "Pyre Ring: Ring Gleam",
                "沿圈甩出弧状火芒，一圈扫过，先把圈边的人逼得再退几步。",
                TechniqueId.Ranged, "sprite_035", 5, 5,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandDivineCircle", "DetailedFireVortex", 0xFF7410,
                1.15f, 3.7f, 1.5f,
                "burning", 2.5f, 4f),

            // 特征技 · 焚圈·合围火圈：四面同时亮起一圈火，圈里的人这才发现脚下只剩一小块地。
            new TechniqueRow(
                "tq_fenquan_heihuquan", "焚圈·合围火圈", "Pyre Ring: Closing Ring",
                "四面同时亮起一圈火，圈里的人这才发现脚下只剩一小块地。",
                TechniqueId.Field, "sprite_035", 5, 5,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Field,
                "HandDivineCircle", "DetailedFireVortex", 0xFF6A0A,
                1.2f, 4.5f, 3.8f,
                "burning", 3f, 11f),

            // 控制技 · 焚圈·缩地：火柱立起成笼，圈面一寸寸内缩，圈内人只能越缩越小，无路外闯。
            new TechniqueRow(
                "tq_fenquan_suodi", "焚圈·缩地", "Pyre Ring: Ground Squeeze",
                "火柱立起成笼，圈面一寸寸内缩，圈内人只能越缩越小，无路外闯。",
                TechniqueId.Hex, "sprite_035", 5, 5,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Control, AbilityFxPattern.Field,
                "HandDivineCircle", "DetailedFireVortex", 0xFF6408,
                0.95f, 4f, 2.8f,
                "slowness", 3f, 13f),

            // 终结技 · 焚圈·圈闭焚尽：火圈缓缓合拢到极处，浮环一亮，圈内余波才真正落下。
            new TechniqueRow(
                "tq_fenquan_quanbifenjin", "焚圈·圈闭焚尽", "Pyre Ring: Sealed Burnout",
                "火圈缓缓合拢到极处，浮环一亮，圈内余波才真正落下。",
                TechniqueId.Field, "sprite_035", 5, 5,
                AbilityCostKind.Environment, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "HandDivineCircle", "DetailedFireVortex", 0xFF8828,
                1.62f, 4.8f, 4.2f,
                "burning", 3.5f, 21f),

            // 普攻起手 · 轮焰·轮刃：轮焰顺臂挥成交叉斩，一刃斜上一刃斜下，拦路的都被劈开一道焦口。
            new TechniqueRow(
                "tq_lunyan_lunren", "轮焰·轮刃", "Turning Blaze: Wheel Blade",
                "轮焰顺臂挥成交叉斩，一刃斜上一刃斜下，拦路的都被劈开一道焦口。",
                TechniqueId.Melee, "sprite_036", 6, 6,
                AbilityCostKind.Lifespan, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "DetailedFireVortex", "HandDivineCircle", 0xFF6A10,
                1.35f, 4.5f, 1.6f,
                "burning", 2.5f, 4f),

            // 特征技 · 轮焰·环内转：轮在圈里转，圈跟着轮收，轨道上的火一层层压向同一个方向。
            new TechniqueRow(
                "tq_lunyan_huanneizhuan", "轮焰·环内转", "Turning Blaze: Inner Orbit",
                "轮在圈里转，圈跟着轮收，轨道上的火一层层压向同一个方向。",
                TechniqueId.Field, "sprite_036", 6, 6,
                AbilityCostKind.Lifespan, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "DetailedFireVortex", "HandDivineCircle", 0xFF5C08,
                1.4f, 5.3f, 3.8f,
                "burning", 3f, 11f),

            // 控制技 · 轮焰·绞：折线火索来回绞紧，对面被缠得一滞，连脚步都跟不上轮转。
            new TechniqueRow(
                "tq_lunyan_jiao", "轮焰·绞", "Turning Blaze: Snare Twist",
                "折线火索来回绞紧，对面被缠得一滞，连脚步都跟不上轮转。",
                TechniqueId.Hex, "sprite_036", 6, 6,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Control, AbilityFxPattern.Chain,
                "DetailedFireVortex", "HandDivineCircle", 0xFF5606,
                1.15f, 4.2f, 2.8f,
                "stunned", 2f, 13f),

            // 终结技 · 轮焰·内外同炽：内外两层火同时挤向一处，三重晕光压下，进退之间皆是炽焰。
            new TechniqueRow(
                "tq_lunyan_neiwai_tongchi", "轮焰·内外同炽", "Turning Blaze: Twofold Inferno",
                "内外两层火同时挤向一处，三重晕光压下，进退之间皆是炽焰。",
                TechniqueId.Ranged, "sprite_036", 6, 6,
                AbilityCostKind.Lifespan, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "DetailedFireVortex", "HandDivineCircle", 0xFF7A20,
                1.95f, 5.6f, 4.4f,
                "burning", 3.5f, 22f),

            // 普攻起手 · 尽燃·余烬掷：把身上将熄的余烬一把掷出，火雨自天而落，近处先被点着。
            new TechniqueRow(
                "tq_jinran_yujinzhi", "尽燃·余烬掷", "Full Burn: Cinder Toss",
                "把身上将熄的余烬一把掷出，火雨自天而落，近处先被点着。",
                TechniqueId.Ranged, "sprite_037", 7, 6,
                AbilityCostKind.Soul, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "DetailedFireVortex", "HandDivineCircle", 0xFF5A10,
                1.55f, 5.2f, 1.8f,
                "burning", 3f, 5f),

            // 特征技 · 尽燃·燃身火柱：身上能烧的一次点燃，火柱冲天而起，天地之间只剩一片热。
            new TechniqueRow(
                "tq_jinran_ranshenhuozhu", "尽燃·燃身火柱", "Full Burn: Self-Igniting Pillar",
                "身上能烧的一次点燃，火柱冲天而起，天地之间只剩一片热。",
                TechniqueId.Field, "sprite_037", 7, 6,
                AbilityCostKind.Soul, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "DetailedFireVortex", "HandDivineCircle", 0xFF4800,
                1.65f, 6f, 4f,
                "burning", 3f, 12f),

            // 控制技 · 尽燃·白热浪：灼浪震地铺开，对面火气被冲得一泄，再硬的势头也软了三分。
            new TechniqueRow(
                "tq_jinran_bailangre", "尽燃·白热浪", "Full Burn: White Heat Surge",
                "灼浪震地铺开，对面火气被冲得一泄，再硬的势头也软了三分。",
                TechniqueId.Hex, "sprite_037", 7, 6,
                AbilityCostKind.Soul, 0.06f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Burst,
                "DetailedFireVortex", "HandDivineCircle", 0xFF5000,
                1.35f, 5f, 3f,
                "weakened", 3f, 14f),

            // 终结技 · 尽燃·一怒成灰：白亮天光压顶一坠，一怒成灰，余波落处再无半寸未燃之物。
            new TechniqueRow(
                "tq_jinran_yunuchenghui", "尽燃·一怒成灰", "Full Burn: Ire to Ash",
                "白亮天光压顶一坠，一怒成灰，余波落处再无半寸未燃之物。",
                TechniqueId.Field, "sprite_037", 7, 6,
                AbilityCostKind.Soul, 0.07f,
                AbilityEffectKind.Damage, AbilityFxPattern.Field,
                "DetailedFireVortex", "HandDivineCircle", 0xFF7030,
                2.3f, 6.4f, 4.6f,
                "burning", 3.5f, 23f),

            // 普攻起手 · 炉星·星照：一粒暗金火星随手弹出，钉在甲面上，尾痕拖出一道细细的烫白。
            new TechniqueRow(
                "tq_luxing_xingzhao", "炉星·星照", "Furnace Spark: Starlight",
                "一粒暗金火星随手弹出，钉在甲面上，尾痕拖出一道细细的烫白。",
                TechniqueId.Ranged, "sprite_038", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandRuneGlow", "HandEmber", 0xFFD9A0,
                0.6f, 1.2f, 1.2f,
                "burning", 3f, 4f),

            // 特征技 · 炉星·钻缝：火星不急于烧，先钻进甲缝衣褶里找能点着的东西，粘着擦不掉。
            new TechniqueRow(
                "tq_luxing_jiafeng", "炉星·钻缝", "Furnace Spark: Seam Drill",
                "火星不急于烧，先钻进甲缝衣褶里找能点着的东西，粘着擦不掉。",
                TechniqueId.Ranged, "sprite_038", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Dot, AbilityFxPattern.Attach,
                "HandRuneGlow", "HandEmber", 0xFFCF8A,
                0.62f, 2f, 3f,
                "burning", 3f, 10f),

            // 控制技 · 炉星·缠滞：火星钻入后缠在腕上，热力一抽一扯，叫人手脚迟滞抬不起步。
            new TechniqueRow(
                "tq_luxing_chanshi", "炉星·缠滞", "Furnace Spark: Tether",
                "火星钻入后缠在腕上，热力一抽一扯，叫人手脚迟滞抬不起步。",
                TechniqueId.Hex, "sprite_038", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Control, AbilityFxPattern.Chain,
                "HandRuneGlow", "HandEmber", 0xFFC270,
                0.52f, 1.8f, 2.2f,
                "slowness", 2.5f, 12f),

            // 身法技 · 炉星·残影：借一点火星的劲道贴地掠出，残影落在身后，位置已经换了。
            new TechniqueRow(
                "tq_luxing_canying", "炉星·残影", "Furnace Spark: Afterimage",
                "借一点火星的劲道贴地掠出，残影落在身后，位置已经换了。",
                TechniqueId.Mobility, "sprite_038", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "HandRuneGlow", "HandEmber", 0xFFE6BC,
                0.44f, 1.2f, 1.5f,
                "dodge", 1.5f, 13f),

            // 终结技 · 炉星·烬爆：掌心火星骤然爆开，一圈暗金余烬朝外荡开，近者衣甲先卷。
            new TechniqueRow(
                "tq_luxing_jinbao", "炉星·烬爆", "Furnace Spark: Ember Burst",
                "掌心火星骤然爆开，一圈暗金余烬朝外荡开，近者衣甲先卷。",
                TechniqueId.Ranged, "sprite_038", 1, 1,
                AbilityCostKind.None, 0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandRuneGlow", "HandEmber", 0xFFB860,
                0.82f, 2.1f, 3.5f,
                "burning", 3.5f, 20f),

            // 普攻起手 · 炉壁·推壁：抬手朝前一推，一道热壁压近身去，势沉而不烈，先把人顶退。
            new TechniqueRow(
                "tq_lubi_tuibi", "炉壁·推壁", "Furnace Wall: Push",
                "抬手朝前一推，一道热壁压近身去，势沉而不烈，先把人顶退。",
                TechniqueId.Melee, "sprite_039", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Slash,
                "HandDivineCircle", "HandRuneGlow", 0xFFC27A,
                0.74f, 2.3f, 1.4f,
                null, 0f, 4f),

            // 特征技 · 炉壁·红壁：身前立起一层烧红的壁，打上来的力被烫掉大半，穿不过这道界。
            new TechniqueRow(
                "tq_lubi_hongbi", "炉壁·红壁", "Furnace Wall: Red Barrier",
                "身前立起一层烧红的壁，打上来的力被烫掉大半，穿不过这道界。",
                TechniqueId.Boon, "sprite_039", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "HandDivineCircle", "HandRuneGlow", 0xFFB45E,
                0.78f, 3.1f, 4f,
                "shield", 4f, 10f),

            // 控制技 · 炉壁·夹路：两侧火壁斜斜收拢，把想穿墙而过的人夹在路中间，进退不得。
            new TechniqueRow(
                "tq_lubi_jialu", "炉壁·夹路", "Furnace Wall: Clamp",
                "两侧火壁斜斜收拢，把想穿墙而过的人夹在路中间，进退不得。",
                TechniqueId.Hex, "sprite_039", 2, 2,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Burst,
                "HandDivineCircle", "HandRuneGlow", 0xFFCE90,
                0.66f, 3f, 2.5f,
                "ds_rooted", 2.5f, 12f),

            // 护体技 · 炉壁·鳞甲：壁上的火鳞一片片叠到身外，替人挡住先来的热锋与钝击。
            new TechniqueRow(
                "tq_lubi_linjia", "炉壁·鳞甲", "Furnace Wall: Scale Plate",
                "壁上的火鳞一片片叠到身外，替人挡住先来的热锋与钝击。",
                TechniqueId.Boon, "sprite_039", 2, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "HandDivineCircle", "HandRuneGlow", 0xFFD8A8,
                0.58f, 2.2f, 4.5f,
                "shield", 4f, 14f),

            // 终结技 · 炉壁·合围：四面炉壁同时合围，红热的壁压向中央，壁下无处可绕。
            new TechniqueRow(
                "tq_lubi_hewei", "炉壁·合围", "Furnace Wall: Encircle",
                "四面炉壁同时合围，红热的壁压向中央，壁下无处可绕。",
                TechniqueId.Field, "sprite_039", 2, 2,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandDivineCircle", "HandRuneGlow", 0xFFA848,
                1.02f, 3.4f, 4f,
                "burning", 3.5f, 20f),

            // 普攻起手 · 炉喉·细吐：喉口一开，一道细白光直吐出去，快而短，沾着就带起一线烫意。
            new TechniqueRow(
                "tq_luhou_xisu", "炉喉·细吐", "Furnace Throat: Thin Jet",
                "喉口一开，一道细白光直吐出去，快而短，沾着就带起一线烫意。",
                TechniqueId.Ranged, "sprite_040", 3, 3,
                AbilityCostKind.Environment, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "AtomBeam", "HandRuneGlow", 0xFFAE52,
                0.9f, 2.1f, 1.2f,
                "burning", 2.8f, 4f),

            // 特征技 · 炉喉·喷喉：四方热气先往喉口倒灌，随即从喉间喷成一道锥形白亮热流。
            new TechniqueRow(
                "tq_luhou_jianpen", "炉喉·喷喉", "Furnace Throat: Cone Spout",
                "四方热气先往喉口倒灌，随即从喉间喷成一道锥形白亮热流。",
                TechniqueId.Ranged, "sprite_040", 3, 3,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "AtomBeam", "HandRuneGlow", 0xFF9E3E,
                0.96f, 2.9f, 3f,
                "burning", 3.5f, 10f),

            // 控制技 · 炉喉·吸力：喉口吸力一转，把近处的人朝里扯，脚底下像被热流拽住。
            new TechniqueRow(
                "tq_luhou_xili", "炉喉·吸力", "Furnace Throat: Suck",
                "喉口吸力一转，把近处的人朝里扯，脚底下像被热流拽住。",
                TechniqueId.Hex, "sprite_040", 3, 3,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Chain,
                "AtomBeam", "HandRuneGlow", 0xFFC070,
                0.8f, 2.7f, 2.2f,
                "ds_rooted", 2.2f, 12f),
        };
    }
}
