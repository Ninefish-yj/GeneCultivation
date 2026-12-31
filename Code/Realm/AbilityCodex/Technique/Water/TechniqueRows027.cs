namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 水篇 · 同源超能扩展技巧行（第 8 批，36 条）：纯数据，不引用 Unity；由 tools/gen_water_126.py 生成。
    /// </summary>
    internal static class TechniqueRows027
    {
        internal static readonly TechniqueRow[] All =
        {
            // 终结技 · 云河·河顶：云河一整段从高处压落，白雾凝成实压扑向目标，雾气裹着肩背一沉，对方攒着的劲力被雾气压得散开。
            new TechniqueRow(
                "tq_yunhe_heding", "云河·河顶", "Cloud River: Crest",
                "云河一整段从高处压落，白雾凝成实压扑向目标，雾气裹着肩背一沉，对方攒着的劲力被雾气压得散开。",
                TechniqueId.Melee, "sprite_248", 6, 4,
                AbilityCostKind.Emotion, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterMist", "WaterRipple", 0x3A4462,
                1.7f, 2.9f, 2.4f,
                "weakened", 3.0f, 12.0f),

            // 普攻起手 · 银汉·斜贯：一道银白流光斜贯而出，清寒水色贴着目标掠过去，光尘沾在臂上，凉意沉下，脚步随之放轻放慢。
            new TechniqueRow(
                "tq_yinhan_xieguan", "银汉·斜贯", "Silver Stream: Cross",
                "一道银白流光斜贯而出，清寒水色贴着目标掠过去，光尘沾在臂上，凉意沉下，脚步随之放轻放慢。",
                TechniqueId.Ranged, "sprite_249", 5, 5,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "WaterStream", "WaterMist", 0x475A7C,
                1.25f, 2.3f, 2.0f,
                "slowness", 2.6f, 5.0f),

            // 控制技 · 银汉·光尘：流中浮动的光尘缠上对方周身，一层凉膜裹住四肢，出招时关节像浸过夜露，转动比平时滞涩几分。
            new TechniqueRow(
                "tq_yinhan_guangchen", "银汉·光尘", "Silver Stream: Star Dust",
                "流中浮动的光尘缠上对方周身，一层凉膜裹住四肢，出招时关节像浸过夜露，转动比平时滞涩几分。",
                TechniqueId.Hex, "sprite_249", 6, 5,
                AbilityCostKind.Memory, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Chain,
                "WaterStream", "WaterMist", 0x567290,
                1.2f, 2.2f, 3.0f,
                "slow", 3.0f, 8.0f),

            // 护体技 · 银汉·寒帷：银汉余光在身前垂成一道薄帷，清凉水气隔在甲外，替主人挡住正面打来的击撞，帷子受光一洗便散。
            new TechniqueRow(
                "tq_yinhan_hanwei", "银汉·寒帷", "Silver Stream: Cold Veil",
                "银汉余光在身前垂成一道薄帷，清凉水气隔在甲外，替主人挡住正面打来的击撞，帷子受光一洗便散。",
                TechniqueId.Boon, "sprite_249", 5, 5,
                AbilityCostKind.Emotion, 0.02f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterStream", "WaterMist", 0x89A6BC,
                1.25f, 1.8f, 3.2f,
                "shield", 3.2f, 9.0f),

            // 终结技 · 银汉·河倒：整条银汉在目标身前倾下，银亮水幕压成一片清寒重压，对方肩背一沉，护身的劲气被凉水浸得松软。
            new TechniqueRow(
                "tq_yinhan_hedao", "银汉·河倒", "Silver Stream: Pour",
                "整条银汉在目标身前倾下，银亮水幕压成一片清寒重压，对方肩背一沉，护身的劲气被凉水浸得松软。",
                TechniqueId.Melee, "sprite_249", 7, 5,
                AbilityCostKind.Memory, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterStream", "WaterMist", 0x2A3552,
                1.8f, 3.1f, 2.6f,
                "weakened", 3.2f, 12.0f),

            // 普攻起手 · 星潮·涨际：一片星光水气推着潮头漫向前方，光尘随潮铺开，扫到目标时湿凉扑面，脚步不由自主跟着慢下来。
            new TechniqueRow(
                "tq_xingchao_zhangji", "星潮·涨际", "Star Tide: Rise",
                "一片星光水气推着潮头漫向前方，光尘随潮铺开，扫到目标时湿凉扑面，脚步不由自主跟着慢下来。",
                TechniqueId.Ranged, "sprite_250", 6, 6,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterTide", "WaterStream", 0x3A4462,
                1.4f, 2.6f, 2.2f,
                "slowness", 2.8f, 5.0f),

            // 控制技 · 星潮·匝丝：潮头光丝在目标周遭兜成一圈，水压四面轻挤，震得对方心神一晃，招式在半空停了片刻，脚步也钉住。
            new TechniqueRow(
                "tq_xingchao_zhousi", "星潮·匝丝", "Star Tide: Bind",
                "潮头光丝在目标周遭兜成一圈，水压四面轻挤，震得对方心神一晃，招式在半空停了片刻，脚步也钉住。",
                TechniqueId.Hex, "sprite_250", 7, 6,
                AbilityCostKind.Soul, 0.04f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterTide", "WaterStream", 0x2A3552,
                1.3f, 2.5f, 2.6f,
                "stunned", 2.4f, 9.0f),

            // 身法技 · 星潮·乘潮：顺着潮势退落的方向滑出半步，身子贴着流面掠开，敌手的扑击落进潮线空处，自身借潮势卸力远移。
            new TechniqueRow(
                "tq_xingchao_chengyu", "星潮·乘潮", "Star Tide: Ride Tide",
                "顺着潮势退落的方向滑出半步，身子贴着流面掠开，敌手的扑击落进潮线空处，自身借潮势卸力远移。",
                TechniqueId.Mobility, "sprite_250", 6, 6,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterTide", "WaterStream", 0x475A7C,
                1.25f, 1.9f, 1.6f,
                "dodge", 1.6f, 7.0f),

            // 终结技 · 星潮·卷明：星潮在目标脚下收成旋涡，光尘随涡心回卷，一股沉力往下拽扯，对方气血翻涌，护身气数被潮势卷散。
            new TechniqueRow(
                "tq_xingchao_juanming", "星潮·卷明", "Star Tide: Sweep",
                "星潮在目标脚下收成旋涡，光尘随涡心回卷，一股沉力往下拽扯，对方气血翻涌，护身气数被潮势卷散。",
                TechniqueId.Melee, "sprite_250", 8, 6,
                AbilityCostKind.Soul, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterTide", "WaterStream", 0x1E2740,
                1.95f, 3.6f, 2.8f,
                "weakened", 3.2f, 13.0f),

            // 普攻起手 · 天流·贯下：一道清光长流自高处贯下，凉白水气漫过前方，扫到目标时湿沉坠步，对方抬臂遮光，跟进迟了半拍。
            new TechniqueRow(
                "tq_tianliu_guanxia", "天流·贯下", "Celestial Flow: Descend",
                "一道清光长流自高处贯下，凉白水气漫过前方，扫到目标时湿沉坠步，对方抬臂遮光，跟进迟了半拍。",
                TechniqueId.Ranged, "sprite_251", 7, 6,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "WaterAbyss", "WaterStream", 0x2A3552,
                1.5f, 2.8f, 2.2f,
                "slowness", 2.8f, 5.0f),

            // 控制技 · 天流·流丝：长流分出几缕细丝缠上对方四肢，清凉之气顺着经脉沉压，关节转动像被夜露浸住，出招衔接滞涩几分。
            new TechniqueRow(
                "tq_tianliu_liusi", "天流·流丝", "Celestial Flow: Threads",
                "长流分出几缕细丝缠上对方四肢，清凉之气顺着经脉沉压，关节转动像被夜露浸住，出招衔接滞涩几分。",
                TechniqueId.Hex, "sprite_251", 8, 6,
                AbilityCostKind.Soul, 0.04f,
                AbilityEffectKind.Control, AbilityFxPattern.Chain,
                "WaterAbyss", "WaterStream", 0x3A4462,
                1.4f, 2.6f, 3.0f,
                "slow", 3.0f, 9.0f),

            // 护体技 · 天流·撑川：抬手导天流余势在身前架起一道水川，清凉水气隔在正面，替主人兜住上方与两侧落下来的击撞，川流不散。
            new TechniqueRow(
                "tq_tianliu_chengchuan", "天流·撑川", "Celestial Flow: Prop",
                "抬手导天流余势在身前架起一道水川，清凉水气隔在正面，替主人兜住上方与两侧落下来的击撞，川流不散。",
                TechniqueId.Boon, "sprite_251", 7, 6,
                AbilityCostKind.Emotion, 0.03f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterAbyss", "WaterStream", 0x567290,
                1.45f, 2.0f, 3.4f,
                "shield", 3.4f, 9.0f),

            // 终结技 · 天流·浩涣：整段天流在目标身前涣然铺开，清寒重压漫成一圈，对方膝弯受不住流势分量，护身劲气被凉水化去大半。
            new TechniqueRow(
                "tq_tianliu_haohuan", "天流·浩涣", "Celestial Flow: Wide Release",
                "整段天流在目标身前涣然铺开，清寒重压漫成一圈，对方膝弯受不住流势分量，护身劲气被凉水化去大半。",
                TechniqueId.Melee, "sprite_251", 9, 6,
                AbilityCostKind.Soul, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterAbyss", "WaterStream", 0x151B2E,
                2.1f, 4.0f, 3.0f,
                "weakened", 3.5f, 13.0f),

            // 普攻起手 · 天渊·沉线：掌心里坠出一线深蓝，贴着气劲直射出去，落点处留下一摊不肯散的湿意，沾到的人脚步先沉了半步。
            new TechniqueRow(
                "tq_tianyuan_chenxian", "天渊·沉线", "Sky Abyss: Sinking Line",
                "掌心里坠出一线深蓝，贴着气劲直射出去，落点处留下一摊不肯散的湿意，沾到的人脚步先沉了半步。",
                TechniqueId.Ranged, "sprite_252", 1, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterAbyss", "WaterRipple", 0x3E7E96,
                1.75f, 1.6f, 1.6f,
                "slowness", 2.0f, 4.0f),

            // 控制技 · 天渊·坠步：一线深水在脚下铺开，像坠进了看不见底的渊，脚步被这股沉劲往后拽，抬步都比旁人慢上一截。
            new TechniqueRow(
                "tq_tianyuan_zhuibu", "天渊·坠步", "Sky Abyss: Sinking Step",
                "一线深水在脚下铺开，像坠进了看不见底的渊，脚步被这股沉劲往后拽，抬步都比旁人慢上一截。",
                TechniqueId.Hex, "sprite_252", 1, 1,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterAbyss", "WaterRipple", 0x3E7E96,
                1.7f, 1.8f, 2.5f,
                "slow", 2.5f, 7.0f),

            // 护体技 · 天渊·玄膜：沉在掌心的凉水化开，在身周拢成一层发暗的水膜，膜贴着皮肉，替人挡下擦碰的一两分力道。
            new TechniqueRow(
                "tq_tianyuan_xuanmo", "天渊·玄膜", "Sky Abyss: Dark Film",
                "沉在掌心的凉水化开，在身周拢成一层发暗的水膜，膜贴着皮肉，替人挡下擦碰的一两分力道。",
                TechniqueId.Boon, "sprite_252", 1, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterAbyss", "WaterRipple", 0x3E7E96,
                1.7f, 1.5f, 3.0f,
                "shield", 3.0f, 9.0f),

            // 身法技 · 天渊·滑影：足下一滑，借水的沉势斜着错开半步，身形贴着凉意掠出，掠开的路上只留下一道浅浅水痕。
            new TechniqueRow(
                "tq_tianyuan_huaying", "天渊·滑影", "Sky Abyss: Gliding Shadow",
                "足下一滑，借水的沉势斜着错开半步，身形贴着凉意掠出，掠开的路上只留下一道浅浅水痕。",
                TechniqueId.Mobility, "sprite_252", 2, 1,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterAbyss", "WaterRipple", 0x3E7E96,
                1.7f, 1.4f, 1.8f,
                "dodge", 2.0f, 8.0f),

            // 终结技 · 天渊·压顶：掌心攒着的沉劲整片按下，深水在头顶压成一团坠落，正面撞上的人先被这股重量顶得退后半步。
            new TechniqueRow(
                "tq_tianyuan_yading", "天渊·压顶", "Sky Abyss: Down Press",
                "掌心攒着的沉劲整片按下，深水在头顶压成一团坠落，正面撞上的人先被这股重量顶得退后半步。",
                TechniqueId.Melee, "sprite_252", 2, 1,
                AbilityCostKind.Blood, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterAbyss", "WaterRipple", 0x3E7E96,
                2.05f, 2.4f, 2.5f,
                "weakened", 2.5f, 12.0f),

            // 普攻起手 · 渊门·门缝：水在身前竖成一道细缝，缝里透出暗蓝的光，随手一推便把一线吸力送向目标，沾缝的人被往门里带了半步。
            new TechniqueRow(
                "tq_yuanmen_mengfeng", "渊门·门缝", "Abyss Gate: Gate Crack",
                "水在身前竖成一道细缝，缝里透出暗蓝的光，随手一推便把一线吸力送向目标，沾缝的人被往门里带了半步。",
                TechniqueId.Ranged, "sprite_253", 2, 2,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterVoidsea", "WaterAbyss", 0x3A4462,
                1.8f, 1.6f, 1.6f,
                "slowness", 2.0f, 4.0f),

            // 控制技 · 渊门·曳魂：门缝里的吸力缠上对方，连脚步带兵刃一并往门内曳，被曳住的人僵在原地，一时拔不回身。
            new TechniqueRow(
                "tq_yuanmen_yehun", "渊门·曳魂", "Abyss Gate: Drawn Soul",
                "门缝里的吸力缠上对方，连脚步带兵刃一并往门内曳，被曳住的人僵在原地，一时拔不回身。",
                TechniqueId.Hex, "sprite_253", 2, 2,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Chain,
                "WaterVoidsea", "WaterAbyss", 0x3A4462,
                1.75f, 1.8f, 2.5f,
                "ds_rooted", 2.5f, 7.0f),

            // 护体技 · 渊门·水障：门沿的凉水翻卷出来，在身周结成一圈半透明的水障，障门一立，斜里打来的兵刃先被这层水挡偏。
            new TechniqueRow(
                "tq_yuanmen_shuizhang", "渊门·水障", "Abyss Gate: Water Barrier",
                "门沿的凉水翻卷出来，在身周结成一圈半透明的水障，障门一立，斜里打来的兵刃先被这层水挡偏。",
                TechniqueId.Boon, "sprite_253", 2, 2,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterVoidsea", "WaterAbyss", 0x3A4462,
                1.75f, 1.5f, 3.0f,
                "shield", 3.0f, 9.0f),

            // 身法技 · 渊门·闪身：借着门缝透出的凉劲侧身一滑，人影贴着水障掠开半步，错开后门缝在身后慢慢合拢。
            new TechniqueRow(
                "tq_yuanmen_shanshen", "渊门·闪身", "Abyss Gate: Slip Aside",
                "借着门缝透出的凉劲侧身一滑，人影贴着水障掠开半步，错开后门缝在身后慢慢合拢。",
                TechniqueId.Mobility, "sprite_253", 3, 2,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterVoidsea", "WaterAbyss", 0x3A4462,
                1.75f, 1.4f, 1.8f,
                "dodge", 2.0f, 8.0f),

            // 终结技 · 渊门·合门：两扇水门应声合拢，门内沉劲顺着门缝整片挤出，被挤在门前的人先被一股重压顶得退了出去。
            new TechniqueRow(
                "tq_yuanmen_hemen", "渊门·合门", "Abyss Gate: Gate Close",
                "两扇水门应声合拢，门内沉劲顺着门缝整片挤出，被挤在门前的人先被一股重压顶得退了出去。",
                TechniqueId.Melee, "sprite_253", 3, 2,
                AbilityCostKind.Blood, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterVoidsea", "WaterAbyss", 0x3A4462,
                2.15f, 2.4f, 2.5f,
                "stunned", 2.5f, 12.0f),

            // 普攻起手 · 天潮·漫头：高处漫下一线潮头，贴着空气压向目标，潮意扫过衣领，沾到的人先被推得晃了一晃。
            new TechniqueRow(
                "tq_tianchao_mantou", "天潮·漫头", "Sky Tide: Overhead Swell",
                "高处漫下一线潮头，贴着空气压向目标，潮意扫过衣领，沾到的人先被推得晃了一晃。",
                TechniqueId.Ranged, "sprite_254", 3, 3,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterTide", "WaterCurrent", 0x3375BF,
                1.85f, 1.7f, 1.7f,
                "slowness", 2.0f, 4.0f),

            // 控制技 · 天潮·滞足：潮水在脚边洇开一片，泥意渗进鞋底，抬步便觉发沉，被这片潮拖住的人一时挪不快脚。
            new TechniqueRow(
                "tq_tianchao_zizu", "天潮·滞足", "Sky Tide: Clogged Feet",
                "潮水在脚边洇开一片，泥意渗进鞋底，抬步便觉发沉，被这片潮拖住的人一时挪不快脚。",
                TechniqueId.Hex, "sprite_254", 3, 3,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterTide", "WaterCurrent", 0x3375BF,
                1.8f, 1.9f, 2.6f,
                "slowness", 3.0f, 7.0f),

            // 护体技 · 天潮·潮膜：漫下的潮意收在身周，拢成一层带潮意的水膜，膜面微微起伏，替人兜住斜里撞来的力道。
            new TechniqueRow(
                "tq_tianchao_chaomo", "天潮·潮膜", "Sky Tide: Tide Film",
                "漫下的潮意收在身周，拢成一层带潮意的水膜，膜面微微起伏，替人兜住斜里撞来的力道。",
                TechniqueId.Boon, "sprite_254", 3, 3,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterTide", "WaterCurrent", 0x3375BF,
                1.8f, 1.5f, 3.0f,
                "shield", 3.0f, 9.0f),

            // 身法技 · 天潮·借势：脚下潮意一托，身形顺着漫下的水势斜掠出去，掠过的水痕在身后拖成一道长尾。
            new TechniqueRow(
                "tq_tianchao_jieshi", "天潮·借势", "Sky Tide: Ride the Swell",
                "脚下潮意一托，身形顺着漫下的水势斜掠出去，掠过的水痕在身后拖成一道长尾。",
                TechniqueId.Mobility, "sprite_254", 4, 3,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterTide", "WaterCurrent", 0x3375BF,
                1.8f, 1.5f, 1.8f,
                "dodge", 2.0f, 8.0f),

            // 终结技 · 天潮·压岸：压到头顶的潮头整片推下，水浪在身前叠成一道弧，正面撞上的人连人带兵刃被这股潮力推退。
            new TechniqueRow(
                "tq_tianchao_yaan", "天潮·压岸", "Sky Tide: Pressing Shore",
                "压到头顶的潮头整片推下，水浪在身前叠成一道弧，正面撞上的人连人带兵刃被这股潮力推退。",
                TechniqueId.Melee, "sprite_254", 4, 3,
                AbilityCostKind.Blood, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterTide", "WaterCurrent", 0x3375BF,
                2.25f, 2.6f, 2.6f,
                "slowness", 3.0f, 12.0f),

            // 普攻起手 · 海立·墙影：立起的海面投出一道墙影，一线窄水贴着墙影贯向目标，水光过处，对方被拔起的力道带得一个趔趄。
            new TechniqueRow(
                "tq_haili_qiangying", "海立·墙影", "Standing Sea: Wall Shadow",
                "立起的海面投出一道墙影，一线窄水贴着墙影贯向目标，水光过处，对方被拔起的力道带得一个趔趄。",
                TechniqueId.Ranged, "sprite_255", 4, 4,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "WaterDeluge", "WaterTide", 0x3375BF,
                1.95f, 1.7f, 1.7f,
                "slowness", 2.0f, 4.0f),

            // 控制技 · 海立·拔步：墙根的水压在对方腿上，像把人从地面往上拔着走，脚下发软，护身的劲也跟着松了一分。
            new TechniqueRow(
                "tq_haili_babu", "海立·拔步", "Standing Sea: Uplifted Step",
                "墙根的水压在对方腿上，像把人从地面往上拔着走，脚下发软，护身的劲也跟着松了一分。",
                TechniqueId.Hex, "sprite_255", 4, 4,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Chain,
                "WaterDeluge", "WaterTide", 0x3375BF,
                1.9f, 1.9f, 2.6f,
                "weakened", 2.5f, 7.0f),

            // 护体技 · 海立·立壁：身侧的凉水立成一堵窄壁，壁面贴着肩背，斜里打来的力道先撞在这堵立壁上，被卸去大半。
            new TechniqueRow(
                "tq_haili_libei", "海立·立壁", "Standing Sea: Upright Wall",
                "身侧的凉水立成一堵窄壁，壁面贴着肩背，斜里打来的力道先撞在这堵立壁上，被卸去大半。",
                TechniqueId.Boon, "sprite_255", 4, 4,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterDeluge", "WaterTide", 0x3375BF,
                1.9f, 1.6f, 3.0f,
                "shield", 3.0f, 9.0f),

            // 身法技 · 海立·踏浪：踏着立起的浪脊斜步而出，身形贴着凉墙掠开，浪脊在身后重新合拢成墙。
            new TechniqueRow(
                "tq_haili_talang", "海立·踏浪", "Standing Sea: Step the Swell",
                "踏着立起的浪脊斜步而出，身形贴着凉墙掠开，浪脊在身后重新合拢成墙。",
                TechniqueId.Mobility, "sprite_255", 5, 4,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Move, AbilityFxPattern.Wave,
                "WaterDeluge", "WaterTide", 0x3375BF,
                1.9f, 1.5f, 1.8f,
                "dodge", 2.0f, 8.0f),

            // 终结技 · 海立·倾墙：整堵水墙向前一倾，墙身的重量连带着浪头整片压下，被正面顶住的人先觉胸口一沉，退都退不利索。
            new TechniqueRow(
                "tq_haili_qingqiang", "海立·倾墙", "Standing Sea: Leaning Wall",
                "整堵水墙向前一倾，墙身的重量连带着浪头整片压下，被正面顶住的人先觉胸口一沉，退都退不利索。",
                TechniqueId.Melee, "sprite_255", 5, 4,
                AbilityCostKind.Blood, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterDeluge", "WaterTide", 0x3375BF,
                2.35f, 2.6f, 2.6f,
                "weakened", 2.5f, 12.0f),

            // 普攻起手 · 渊怒·浊涌：渊底翻起一股浊浪，贴着沉劲撞向目标，水色发浑，撞上的人先被这股怒浪顶得偏了半步。
            new TechniqueRow(
                "tq_yuannu_zhuyong", "渊怒·浊涌", "Abyss Wrath: Turbid Surge",
                "渊底翻起一股浊浪，贴着沉劲撞向目标，水色发浑，撞上的人先被这股怒浪顶得偏了半步。",
                TechniqueId.Ranged, "sprite_256", 5, 5,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterUndertow", "WaterAbyss", 0x2C63A8,
                2.05f, 1.7f, 1.7f,
                "slowness", 2.0f, 4.0f),

            // 控制技 · 渊怒·撞身：怒浪贴着对方反复冲撞，一下下撞在护身劲上，撞过的地方力气松了一层，人也被撞得连连晃身。
            new TechniqueRow(
                "tq_yuannu_zhuangshen", "渊怒·撞身", "Abyss Wrath: Ram Body",
                "怒浪贴着对方反复冲撞，一下下撞在护身劲上，撞过的地方力气松了一层，人也被撞得连连晃身。",
                TechniqueId.Hex, "sprite_256", 5, 5,
                AbilityCostKind.Blood, 0.04f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "WaterUndertow", "WaterAbyss", 0x2C63A8,
                2.0f, 1.9f, 2.6f,
                "weakened", 3.0f, 7.0f),

            // 护体技 · 渊怒·怒膜：翻涌的怒浪收在身周，拢成一层发浊的水膜，膜面带着一股乱劲，替人兜住接连撞来的力道。
            new TechniqueRow(
                "tq_yuannu_numo", "渊怒·怒膜", "Abyss Wrath: Wrath Film",
                "翻涌的怒浪收在身周，拢成一层发浊的水膜，膜面带着一股乱劲，替人兜住接连撞来的力道。",
                TechniqueId.Boon, "sprite_256", 5, 5,
                AbilityCostKind.None, 0.0f,
                AbilityEffectKind.Shield, AbilityFxPattern.Buff,
                "WaterUndertow", "WaterAbyss", 0x2C63A8,
                2.0f, 1.6f, 3.0f,
                "shield", 3.0f, 9.0f),
        };
    }
}
