namespace Code.Realm.AbilityCodex
{
    public static partial class AbilityCodexDb
    {
        // 水之本源论篇章 · 样板扩展（《水本源论篇章》最小样板，数据/源质/品质/技巧/图标/领域场/像素特效/单测齐备）。
        // 水之九律（sprite_137..145）彼此并列独立、各为独立单条目链，Tier 只是当前强度档位，不构成进阶链；
        // 本条表落：① 水主 1 条（sprite_146，water_lord_01，统辖全水系，觉醒品质随机 F..SSS/九律/主宰）；
        // ② 第一组同源超能「泉脉」（water_spring，sprite_147..152，六条并列独立，各自自带品质 A 级，封顶 6 阶）。
        // 其余 120 条水系超能待按同源组分批补齐。
        internal static readonly AbilityCodexEntry[] ElementWaterSample =
        {
            new AbilityCodexEntry(
                "sprite_146", "水主", "Water Lord", AbilitySeries.Element, 9,
                AbilityCostKind.Soul, 0.10f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterVoidsea", "WaterDeluge", 0x8FD0F0,
                3.30f, 6.5f, 6.0f,
                "slowness", 10.0f, false,
                "万水之主：一切水系超能皆归其统辖，觉醒时品质自行显化（F级至SSS级、九律或主宰），并总揽全部水系超能的技巧为己所用；另自持一组「御水」直控技巧：聚水、驱水、夺水、水牢、万水听令。",
                "他不执一水，而万水自归；举手之间，百川同赴，如百川归海，尽奉一主。",
                "魂（统领万水，耗神最巨）",
                "无物可克，唯以高境压制",
                "水主不增新技巧，其库即全体水系超能之技巧；品质落定后随单位存档。",
                "万水归宗，一主临之；水道之巅，唯其独尊。", "主宰", "water_lord_01"),

            // ---- 水篇第一同源组·泉脉（water_spring）：泉眼/细涧/深潭/暗涌/江潮/沧海 六条并列独立，各自自带品质 A 级，可自进化至封顶 6 阶 ----
            new AbilityCodexEntry(
                "sprite_147", "泉眼", "Spring Eye", AbilitySeries.Element, 1,
                AbilityCostKind.BodyHeat, 0.02f,
                AbilityEffectKind.Heal, AbilityFxPattern.Buff,
                "WaterDew", "WaterRipple", 0x8FD0F0,
                0.62f, 1.4f, 3.0f,
                "shield", 4.0f, false,
                "石缝里渗出一眼细泉，水不大却从不断；承用者伤口边上会沁出清水，把热毒与秽物慢慢带出来。",
                "他手上的口子没结痂，先沁出一层清水，洗过之后竟不红了。",
                "体温",
                "燥地、久涸、封脉",
                "泉眼只自润本体，不外放伤人",
                "泉眼初泌，涓涓不绝；它不急着成流，只先把根润住。", "A", "water_spring"),
            new AbilityCodexEntry(
                "sprite_148", "细涧", "Thin Runnel", AbilitySeries.Element, 2,
                AbilityCostKind.BodyHeat, 0.03f,
                AbilityEffectKind.Damage, AbilityFxPattern.Projectile,
                "WaterStream", "WaterNeedle", 0x6FB7E8,
                0.72f, 1.8f, 3.5f,
                "slowness", 3.0f, false,
                "细泉积成一条窄涧，顺着地势贴脚绕行，遇石便拐，遇缝便钻；被它扫过的地方凉意久久不退。",
                "他伸手一指，脚边那道细流便拐了个弯，贴着墙根绕了过去。",
                "体温",
                "断流、封地、灼干",
                "细涧只走一线，不漫成片",
                "细涧一线，看似柔弱；水既认了路，便再无墙能拦它多久。", "A", "water_spring"),
            new AbilityCodexEntry(
                "sprite_149", "深潭", "Deep Pool", AbilitySeries.Element, 3,
                AbilityCostKind.Environment, 0.03f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Field,
                "WaterAbyss", "WaterCurrent", 0x4A96D2,
                0.86f, 2.6f, 5.0f,
                "slow", 3.5f, false,
                "细涧流到低处便不再走，沉成一潭；潭水看着不动，底下越积越深，压得人迈不开步。",
                "他站在潭边，水面平得像一面镜子，落进去的叶子却半天没浮上来。",
                "环境：一片低地的干实",
                "干旱、蒸腾、热泉",
                "深潭只落在一处低地，不追人",
                "深潭不语，其下已深；沉得住多少，便压得住多少。", "A", "water_spring"),
            new AbilityCodexEntry(
                "sprite_150", "暗涌", "Undercurrent", AbilitySeries.Element, 4,
                AbilityCostKind.Blood, 0.04f,
                AbilityEffectKind.Damage, AbilityFxPattern.Wave,
                "WaterCurrent", "WaterNeedle", 0x3375BF,
                1.15f, 2.2f, 4.0f,
                "weakened", 3.0f, false,
                "潭底的水走的是另一条路：表面纹丝不动，底下却贴着石根把东西一点点卷走，连护身的甲片也给磨松。",
                "他踩着浅水往前走，脚下忽然一空，人已被水拽得偏了半步。",
                "血",
                "浅滩、冻水、远离水脉",
                "暗涌只在水底走，不出水面",
                "暗涌无声，其力已至；看得见的水不可怕，看不见的才卷人。", "A", "water_spring"),
            new AbilityCodexEntry(
                "sprite_151", "江潮", "River Tide", AbilitySeries.Element, 5,
                AbilityCostKind.Environment, 0.05f,
                AbilityEffectKind.Debuff, AbilityFxPattern.Wave,
                "WaterTide", "WaterCurrent", 0x2C63A8,
                1.45f, 4.2f, 6.0f,
                "slowness", 5.0f, false,
                "百条细流汇成一条江，潮头一旦立起便漫过两岸；被潮头扫过的人先被推退，脚下的地也被泡得又软又滑。",
                "远处江面忽然抬高了一线，下一刻，岸上的人已经退了三步。",
                "环境：沿岸地界的干实",
                "高地、堤坝、分洪",
                "江潮要有江道，干地难起潮头",
                "江潮既起，其势已成；再往前一步，便是海。", "A", "water_spring"),
            new AbilityCodexEntry(
                "sprite_152", "沧海", "Boundless Sea", AbilitySeries.Element, 6,
                AbilityCostKind.Lifespan, 0.06f,
                AbilityEffectKind.Damage, AbilityFxPattern.Burst,
                "WaterDeluge", "WaterTide", 0x1E4A88,
                1.85f, 5.6f, 6.0f,
                "slowness", 5.5f, false,
                "江潮入海便再无岸可拦：四方水气同往一处沉落，落地成泽，泽中一切都被海水的重量压住。",
                "他立在原野中央，天边却起了潮声，一层深蓝从那头一直漫到了脚边。",
                "寿数（按年计）",
                "极高处、深井、断绝水脉之地",
                "沧海只落一次，海水退去后才见其重",
                "沧海一临，万流皆归；此链至此已成，再上便是主位。", "A", "water_spring"),
        };
    }
}