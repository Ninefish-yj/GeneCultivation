namespace Code.Realm.AbilityCodex
{
    public static partial class AbilityCodexDb
    {
        // 雷系样板（《雷系样板_设计与验收》最小样板：数据/技巧/图标/领域场/像素特效/单测齐备，供风/土/光/本源篇章等后续系照同模板铺开）。
        // 编号 sprite_282..290（现役 001..281 已被火 136 + 水 145 占满，新系连续顺延）；分支前缀 thunder_，归元素系雷分支。
        // 九条覆盖：低/中/高阶梯次，Damage/Burst、连锁 Dot、Control(麻痹/眩晕)、Field、Boon、Mobility、Beam，另含雷主 1 条（thunder_lord_01，主宰档）。
        // 自进化口径同火/水：每条超能永久独立，品质显式落在条目上，同 ChainId 仅作同源并列分组；本样板普通条目各占单链，品质随初始阶位对应 F..SSS。
        internal static readonly AbilityCodexEntry[] ElementThunder =
        {
            new AbilityCodexEntry(
                "sprite_282", "电弧指", "Arc Touch", AbilitySeries.Element, 1,
                AbilityCostKind.None, 0.00f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandThunder", "HandArc", 0xC9B8FF,
                0.85f, 1.6f, 2.0f,
                "stunned", 1.5f, false,
                "指节一绷，一线细电自指尖弹出，点在皮肉上麻酥一跳；被点中的人手臂一僵，半息之内抬不起来。",
                "他抬指一点，对方肩头像被蜂蛰了一下，整条胳膊垂了下去。",
                "无",
                "绝缘之物、厚甲、间隔远",
                "电弧只走一线，不窜向旁人",
                "一指点电，麻不及心；然电光所触，筋骨先失了主张。", "F", "thunder_arc"),

            new AbilityCodexEntry(
                "sprite_283", "落雷", "Thunder Drop", AbilitySeries.Element, 2,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "HandThunder", "HandSpark", 0x9FA8FF,
                1.05f, 2.2f, 2.5f,
                "stunned", 2.0f, false,
                "把一线雷意攥在掌心，撒手时它直直坠向目标；落地一声轻响，麻意在身子里窜开一截。",
                "他掌光一松，天上像掉下一颗小雷，正砸在那人脚边。",
                "体温",
                "避雷针、潮湿洼地、高处遮挡",
                "落雷单点直线，落点之外不波及",
                "惊雷一缕，下坠成点；其势虽直，尚未能成雷雨之威。", "E", "thunder_drop"),

            new AbilityCodexEntry(
                "sprite_284", "连锁闪", "Chain Spark", AbilitySeries.Element, 3,
                AbilityCostKind.Blood, 0.03f,
                AbilityEffectKind.Dot, AbilityFxPattern.Chain,
                "HandThunder", "HandArc", 0x8FD8FF,
                0.90f, 2.8f, 4.0f,
                "slowness", 2.5f, false,
                "电意不作单发，在近处几个人之间一跳一跳地串；每跳一次麻意添一分，脚步随之发沉。",
                "一道电蛇在两人肩背之间来回穿，谁也没躲开，只觉得腿脚越来越沉。",
                "血（引电之耗）",
                "彼此隔绝、散开间隔、绝缘体隔开",
                "连锁只挑近处活物，不串死物",
                "电走连枝，一脉相牵；跳得越多，麻意越难斩断。", "D", "thunder_chain"),

            new AbilityCodexEntry(
                "sprite_285", "麻索", "Nerve Lash", AbilitySeries.Element, 4,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Control, AbilityFxPattern.Attach,
                "HandThunder", "HandCage", 0xB08FE8,
                0.80f, 2.4f, 3.5f,
                "stunned", 3.0f, false,
                "细电甩出去像一根软索，缠上对方关节便来回麻窜；被缠住的人手脚不听使唤，挣一下麻一下。",
                "那条电光一绕，套住他的手腕，他挣了两挣，整个人反倒定在原地。",
                "环境：燥气与电意",
                "快位移、断索脱身、强抗麻痹",
                "麻索贴身成束，离身即散",
                "以电为索，缚筋锁脉；索虽柔软，中者难动。", "C", "thunder_lash"),

            new AbilityCodexEntry(
                "sprite_286", "雷云覆顶", "Storm Cloud Veil", AbilitySeries.Element, 5,
                AbilityCostKind.Environment, 0.04f,
                AbilityEffectKind.Terrain, AbilityFxPattern.Field,
                "HandThunder", "HandCloud", 0x7E86C9,
                0.95f, 4.2f, 6.0f,
                "slowness", 4.0f, false,
                "头顶压开一团低沉雷云，云下偶有细电游走；站在云底的人一直发麻，动作慢下半拍。",
                "天色忽然暗了一截，一团灰云罩在场上，云底下时不时窜起几丝蓝白电光。",
                "环境：一片地界的湿燥之气",
                "大风吹散、离场、天晴无云处",
                "雷云定点，人走云不散",
                "云压顶而雷未坠；蓄势待发之间，已使场中人不敢轻动。", "B", "thunder_cloud"),

            new AbilityCodexEntry(
                "sprite_287", "雷躯", "Lightning Veins", AbilitySeries.Element, 6,
                AbilityCostKind.Blood, 0.04f,
                AbilityEffectKind.Buff, AbilityFxPattern.Buff,
                "HandThunder", "HandArc", 0xD8C8FF,
                1.20f, 2.0f, 4.0f,
                "shield", 3.5f, false,
                "电意顺着经络爬遍周身，皮下隐隐有细光流转；外来的劲撞上来，先被这层麻电导开卸去。",
                "他周身浮起一层淡淡电纹，挨了一拳，拳面先麻了半截。",
                "血（养电之耗）",
                "持续打断、缺水润燥、强压内息",
                "雷躯只护身，不添杀伐",
                "电入筋骸，外劲难侵；躯壳既成，尚待雷霆外放。", "A", "thunder_veins"),

            new AbilityCodexEntry(
                "sprite_288", "踏雷行", "Thunderstep", AbilitySeries.Element, 7,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Move, AbilityFxPattern.Buff,
                "HandThunder", "HandSpark", 0xC8F0FF,
                0.70f, 3.0f, 5.0f,
                "dodge", 3.0f, false,
                "脚下一点电意，人贴着地面窜出一大截，落点残电未散；身形快过视线，旁人追不上脚步。",
                "电光一闪，他已在十几步外，原地只留下一缕未熄的麻光。",
                "体温（逐步之耗）",
                "重缚、滞足之地、迎面硬压",
                "踏雷只短距移位，不能久悬",
                "借电而行，步若流火；足下一滑，已越人前。", "S", "thunder_step"),

            new AbilityCodexEntry(
                "sprite_289", "雷柱镇", "Pillar Suppression", AbilitySeries.Element, 8,
                AbilityCostKind.Lifespan, 0.05f,
                AbilityEffectKind.Damage, AbilityFxPattern.Beam,
                "HandThunder", "HandPillar", 0x9F8FE8,
                1.85f, 3.4f, 3.0f,
                "stunned", 3.5f, false,
                "一线粗雷自上贯下，砸成一根顶天立地的电柱；柱内雷力反复震打，压得里头的人半跪难起。",
                "一道粗雷直直砸落，立成一根光柱，柱中人被震得跪倒在地。",
                "寿数（按年计）",
                "侧移脱柱、破柱而出、高处避雷",
                "雷柱一线贯地，柱外不波及",
                "雷柱镇场，一柱压群；锋虽一线，势已沉重。", "SS", "thunder_pillar"),

            new AbilityCodexEntry(
                "sprite_290", "雷主", "Thunder Lord", AbilitySeries.Element, 9,
                AbilityCostKind.Soul, 0.10f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "HandThunder", "HandCloud", 0xE8E0FF,
                3.30f, 6.0f, 6.0f,
                "stunned", 5.0f, false,
                "万雷之主：一切雷系超能皆归其统辖，觉醒时品质自行显化（F级至SSS级、九律或主宰），总揽全部雷系超能的技巧为己所用；举手之间，云电同临，远近皆麻。",
                "他不执一缕雷，而众雷自随；抬手一压，天地间先起一片低雷。",
                "魂（统领万雷，耗神最巨）",
                "无物可克，唯以高境压制",
                "雷主不增新技巧，其库即全体雷系超能之技巧；品质落定后随单位存档。",
                "万雷归宗，一主临之；雷道之巅，电光所至皆为号令。", "主宰", "thunder_lord_01"),
        };
    }
}
