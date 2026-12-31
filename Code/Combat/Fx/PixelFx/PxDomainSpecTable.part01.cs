// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。


namespace Code.Combat.Fx.PixelFx
{
    /// <summary>领域规格表（第 1 批，55 条，生成产物勿手改）。</summary>
    internal static partial class PxDomainSpecTable
    {
        private static readonly string[] Emblem_S007 = { "..44444..", ".4555554.", "455555554", "45.4.4.54", "455555554", ".4444444.", "...A.A...", "..A.A.A..", ".A.A.A.A.", ".........", "444444444" };
        public static readonly PxDomainSpec S007 = new PxDomainSpec(
            "px-tech-dm_sprite_007", "天烬垂幕·Sky Ash Veil", 221, true, 14,
            PxRimStyle.Spike, PxMotifStyle.Rain, PxWeather.SkyRain | PxWeather.Embers | PxWeather.TopFlash, PxGroundStyle.Scorch,
            null, Emblem_S007, 0);

        private static readonly string[] Emblem_S010 = { "...AA....", "..ABBA...", ".A.CC.A..", ".ABCDCBA.", ".ABC.CBA.", ".ABCDCBA.", ".ABC.CBA.", ".ABCDCBA.", "..AAAAA..", ".4.....4.", "444444444" };
        public static readonly PxDomainSpec S010 = new PxDomainSpec(
            "px-tech-dm_sprite_010", "一豆灯域·Bean-Light Lamp Field", 230, true, 14,
            PxRimStyle.Ring, PxMotifStyle.Rings, PxWeather.Embers | PxWeather.Heart, PxGroundStyle.Soil,
            null, Emblem_S010, 1);

        private static readonly string[] Emblem_S011 = { "....A....", "...ABA...", "..ABCBA..", "..ABCDA..", "...ABA...", "....B....", "....B....", "....B....", "....B....", "...4B4...", "..44444.." };
        public static readonly PxDomainSpec S011 = new PxDomainSpec(
            "px-tech-dm_sprite_011", "不灭暖光域·Everlasting Glow Field", 233, true, 14,
            PxRimStyle.Petal, PxMotifStyle.Gold, PxWeather.Embers | PxWeather.ChaseArcs | PxWeather.Inward, PxGroundStyle.Soil,
            null, Emblem_S011, 1);

        private static readonly string[] Emblem_S012 = { ".4.4.4.4.", "445454544", ".4.4.4.4.", "...454...", "..45654..", ".4567654.", ".467A764.", "..45654..", "...454...", "....4....", "........." };
        public static readonly PxDomainSpec S012 = new PxDomainSpec(
            "px-tech-dm_sprite_012", "未死红痕域·Dying Ember Field", 236, true, 14,
            PxRimStyle.Ash, PxMotifStyle.Rings, PxWeather.Embers | PxWeather.Hidden, PxGroundStyle.Ash,
            null, Emblem_S012, 2);

        private static readonly string[] Emblem_S013 = { "....A....", "....A....", "....B....", ".A..B..A.", "..ABABA..", "AABCCCBAA", "..ABABA..", ".A..B..A.", "....B....", "....A....", "....A...." };
        public static readonly PxDomainSpec S013 = new PxDomainSpec(
            "px-tech-dm_sprite_013", "溅火星域·Flint Spark Field", 239, true, 14,
            PxRimStyle.Slash, PxMotifStyle.Star, PxWeather.Embers | PxWeather.ChaseArcs, PxGroundStyle.Crack,
            null, Emblem_S013, 3);

        private static readonly string[] Emblem_S014 = { "....A....", "...ABA...", "..ABCBA..", "..ABCDA..", "...ABA...", "....B....", "....B....", "....B....", "....B....", "...4B4...", "..44444.." };
        public static readonly PxDomainSpec S014 = new PxDomainSpec(
            "px-tech-dm_sprite_014", "沿线引火域·Kindle Trail Field", 242, true, 14,
            PxRimStyle.Flame, PxMotifStyle.Meander, PxWeather.Embers | PxWeather.Inward | PxWeather.ChaseArcs, PxGroundStyle.Soil,
            null, Emblem_S014, 1);

        private static readonly string[] Emblem_S015 = { ".AAAAAAA.", "..ABBBBA.", "..AB.BBA.", "..AB.BBA.", "...ABBA..", "...ABBA..", "..AB.BBA.", "..AB.BBA.", ".AB...BA.", ".A.....A.", "444444444" };
        public static readonly PxDomainSpec S015 = new PxDomainSpec(
            "px-tech-dm_sprite_015", "火星路域·Firepath Field", 245, true, 14,
            PxRimStyle.Flame, PxMotifStyle.Wave, PxWeather.Tide | PxWeather.Embers, PxGroundStyle.Soil,
            null, Emblem_S015, 3);

        private static readonly string[] Emblem_S016 = { "....A....", "....A....", "...ABA...", "...ABA...", "..ABCBA..", "..ABCBA..", ".ABCDCBA.", ".ABCDCBA.", ".ABCDCBA.", "..ABABA..", "...AAA..." };
        public static readonly PxDomainSpec S016 = new PxDomainSpec(
            "px-tech-dm_sprite_016", "蚀甲滴熔域·Molten Drop Field", 248, true, 14,
            PxRimStyle.Crack, PxMotifStyle.Pour, PxWeather.Embers | PxWeather.Pour, PxGroundStyle.Iron,
            null, Emblem_S016, 4);

        private static readonly string[] Emblem_S017 = { ".........", "..AA..AA.", ".ABBA.AB.", "ABCCBABC.", "ABBBCBBB.", ".ABBAAB..", "..AA.AA..", ".........", ".AA..AA..", "AABBAABB.", ".ABBAAB.." };
        public static readonly PxDomainSpec S017 = new PxDomainSpec(
            "px-tech-dm_sprite_017", "甲缝流焰域·Flowing Flame Field", 251, true, 14,
            PxRimStyle.Slash, PxMotifStyle.Pour, PxWeather.Embers | PxWeather.ChaseArcs, PxGroundStyle.Iron,
            null, Emblem_S017, 4);

        private static readonly string[] Emblem_S018 = { ".........", "..AA..AA.", ".ABBA.AB.", "ABCCBABC.", "ABBBCBBB.", ".ABBAAB..", "..AA.AA..", ".........", ".AA..AA..", "AABBAABB.", ".ABBAAB.." };
        public static readonly PxDomainSpec S018 = new PxDomainSpec(
            "px-tech-dm_sprite_018", "赤河漫地域·Molten River Field", 254, true, 14,
            PxRimStyle.Wave, PxMotifStyle.Pour, PxWeather.Tide | PxWeather.Embers, PxGroundStyle.Crack,
            null, Emblem_S018, 5);

        private static readonly string[] Emblem_S019 = { "....A....", "...ABA...", "..AB.BA..", ".AB...BA.", "AB..B..BA", ".....B...", ".....B...", ".....B...", ".....B...", "....BBB..", "........." };
        public static readonly PxDomainSpec S019 = new PxDomainSpec(
            "px-tech-dm_sprite_019", "熔流一线域·Bonewarm Torrent Field", 257, true, 14,
            PxRimStyle.Rib, PxMotifStyle.Pour, PxWeather.Veins | PxWeather.Embers, PxGroundStyle.Iron,
            null, Emblem_S019, 5);

        private static readonly string[] Emblem_S020 = { "..AAAAA..", ".AB...BA.", ".AB...BA.", "AAAAAAAAA", "ABBBBBBBA", "ABBC.CBBA", "ABBC.CBBA", "ABBBBBBBA", "444444444", ".........", "........." };
        public static readonly PxDomainSpec S020 = new PxDomainSpec(
            "px-tech-dm_sprite_020", "暗焰压气域·Hell Ember Field", 260, true, 14,
            PxRimStyle.Flame, PxMotifStyle.Rings, PxWeather.Embers | PxWeather.Hidden, PxGroundStyle.Scorch,
            null, Emblem_S020, 6);

        private static readonly string[] Emblem_S021 = { "..AAAAA..", ".AB...BA.", ".AB...BA.", "AAAAAAAAA", "ABBBBBBBA", "ABBC.CBBA", "ABBC.CBBA", "ABBBBBBBA", "444444444", ".........", "........." };
        public static readonly PxDomainSpec S021 = new PxDomainSpec(
            "px-tech-dm_sprite_021", "收枷火环域·Shackle Flame Field", 263, true, 14,
            PxRimStyle.Ring, PxMotifStyle.Rings, PxWeather.ChaseArcs | PxWeather.Inward | PxWeather.Embers, PxGroundStyle.Soil,
            null, Emblem_S021, 7);

        private static readonly string[] Emblem_S022 = { "..AAAAA..", ".AB...BA.", ".AB...BA.", "AAAAAAAAA", "ABBBBBBBA", "ABBC.CBBA", "ABBC.CBBA", "ABBBBBBBA", "444444444", ".........", "........." };
        public static readonly PxDomainSpec S022 = new PxDomainSpec(
            "px-tech-dm_sprite_022", "四面火墙域·Hell Cage Field", 266, true, 14,
            PxRimStyle.Wall4, PxMotifStyle.Web, PxWeather.Embers | PxWeather.Ripples, PxGroundStyle.Crack,
            null, Emblem_S022, 0);

        private static readonly string[] Emblem_S023 = { ".AAAAAAA.", ".AB...BA.", ".AB...BA.", ".AB...BA.", ".AB...BA.", ".AB...BA.", ".AB...BA.", ".AAB.BBA.", ".AAABAAA.", ".AAAAAAA.", "444444444" };
        public static readonly PxDomainSpec S023 = new PxDomainSpec(
            "px-tech-dm_sprite_023", "热浪门域·Gate of Thirst Field", 269, true, 14,
            PxRimStyle.Wall4, PxMotifStyle.Glyphs, PxWeather.Embers | PxWeather.ChaseArcs, PxGroundStyle.Scorch,
            null, Emblem_S023, 6);

        private static readonly string[] Emblem_S024 = { ".4444444.", "4ABABABA4", "4A.CCC.A4", "4AB.C.BA4", "4A.CCC.A4", "4ABABABA4", "4A.CBC.A4", "4ABABABA4", ".4444444.", "..4...4..", ".4444444." };
        public static readonly PxDomainSpec S024 = new PxDomainSpec(
            "px-tech-dm_sprite_024", "三晕炉底域·Hell Descent Field", 272, true, 14,
            PxRimStyle.Triple, PxMotifStyle.Strata, PxWeather.Embers | PxWeather.Tide | PxWeather.Ripples, PxGroundStyle.Scorch,
            null, Emblem_S024, 0);

        private static readonly string[] Emblem_S025 = { "....A....", "....A....", "....B....", ".A..B..A.", "..ABABA..", "AABCCCBAA", "..ABABA..", ".A..B..A.", "....B....", "....A....", "....A...." };
        public static readonly PxDomainSpec S025 = new PxDomainSpec(
            "px-tech-dm_sprite_025", "沾物引燃域·Bean Flame Field", 275, true, 14,
            PxRimStyle.Petal, PxMotifStyle.Rings, PxWeather.Embers | PxWeather.ChaseArcs, PxGroundStyle.Soil,
            null, Emblem_S025, 1);

        private static readonly string[] Emblem_S026 = { "....A....", "...ABA...", "..ABCBA..", "..ABCBA..", ".ABCDCBA.", ".ABCDCBA.", "ABCDDCBAA", "ABCDCDBA.", ".ABCCBA..", ".AABA.A..", "..A......" };
        public static readonly PxDomainSpec S026 = new PxDomainSpec(
            "px-tech-dm_sprite_026", "绕身游走域·Wandering Flame Field", 278, true, 14,
            PxRimStyle.Flame, PxMotifStyle.Rings, PxWeather.Embers | PxWeather.WheelSpin, PxGroundStyle.Soil,
            null, Emblem_S026, 8);

        private static readonly string[] Emblem_S027 = { "....A....", "...ABA...", "..ABCBA..", "..ABCBA..", ".ABCDCBA.", ".ABCDCBA.", "ABCDDCBAA", "ABCDCDBA.", ".ABCCBA..", ".AABA.A..", "..A......" };
        public static readonly PxDomainSpec S027 = new PxDomainSpec(
            "px-tech-dm_sprite_027", "三层叠压域·Stacking Flame Field", 281, true, 14,
            PxRimStyle.Triple, PxMotifStyle.Strata, PxWeather.Embers | PxWeather.Tide, PxGroundStyle.Soil,
            null, Emblem_S027, 0);

        private static readonly string[] Emblem_S028 = { "...AAAAA.", ".AA.....A", "A...AAA..", "A..A...A.", "A.A..CC.A", "A.A...A.A", ".A..A...A", "..A...A..", "...AAAA..", ".........", "444444444" };
        public static readonly PxDomainSpec S028 = new PxDomainSpec(
            "px-tech-dm_sprite_028", "火涡域·Whirl Flame Field", 284, true, 14,
            PxRimStyle.Wheel, PxMotifStyle.Vortex, PxWeather.Spiral | PxWeather.Embers, PxGroundStyle.Soil,
            null, Emblem_S028, 7);

        private static readonly string[] Emblem_S029 = { "ABABABABA", "ABABABABA", "BABABABAB", "444444444", "ABABABABA", "ABABABABA", "BABABABAB", "444444444", "ABABABABA", "ABABABABA", "BABABABAB" };
        public static readonly PxDomainSpec S029 = new PxDomainSpec(
            "px-tech-dm_sprite_029", "横焰幕域·Blaze Curtain Field", 287, true, 14,
            PxRimStyle.Wall4, PxMotifStyle.Strata, PxWeather.Embers | PxWeather.Tide | PxWeather.Ripples, PxGroundStyle.Scorch,
            null, Emblem_S029, 6);

        private static readonly string[] Emblem_S030 = { "A...A...A", "AB.A.A.BA", "ABABABABA", "ABBBBBBBA", "ABCDCDCBA", "ABBBBBBBA", "444444444", ".4444444.", "..44444..", ".........", "444444444" };
        public static readonly PxDomainSpec S030 = new PxDomainSpec(
            "px-tech-dm_sprite_030", "灼冕加身域·Corona of Blaze Field", 290, true, 14,
            PxRimStyle.GoldRay, PxMotifStyle.Gold, PxWeather.Embers | PxWeather.ChaseArcs | PxWeather.Bow, PxGroundStyle.GoldDust,
            null, Emblem_S030, 9);

        private static readonly string[] Emblem_S031 = { ".4.4.4.4.", "445454544", ".4.4.4.4.", "...454...", "..45654..", ".4567654.", ".467A764.", "..45654..", "...454...", "....4....", "........." };
        public static readonly PxDomainSpec S031 = new PxDomainSpec(
            "px-tech-dm_sprite_031", "埋灰伏火域·Kindling Seed Field", 293, true, 14,
            PxRimStyle.Ash, PxMotifStyle.Ash, PxWeather.Embers | PxWeather.Hidden, PxGroundStyle.Ash,
            null, Emblem_S031, 2);

        private static readonly string[] Emblem_S032 = { "....A....", "....A....", "....B....", ".A..B..A.", "..ABABA..", "AABCCCBAA", "..ABABA..", ".A..B..A.", "....B....", "....A....", "....A...." };
        public static readonly PxDomainSpec S032 = new PxDomainSpec(
            "px-tech-dm_sprite_032", "一触即燃域·Flashpoint Field", 296, true, 14,
            PxRimStyle.Spike, PxMotifStyle.Star, PxWeather.TopFlash | PxWeather.Embers, PxGroundStyle.Scorch,
            null, Emblem_S032, 0);

        private static readonly string[] Emblem_S033 = { "....A....", "...ABA...", "..AB.BA..", ".AB...BA.", "AB..B..BA", ".....B...", ".....B...", ".....B...", ".....B...", "....BBB..", "........." };
        public static readonly PxDomainSpec S033 = new PxDomainSpec(
            "px-tech-dm_sprite_033", "退路回烧域·Backburn Field", 299, true, 14,
            PxRimStyle.Triple, PxMotifStyle.Rings, PxWeather.ChaseArcs | PxWeather.Embers, PxGroundStyle.Soil,
            null, Emblem_S033, 3);

        private static readonly string[] Emblem_S034 = { "...AAAAA.", "..AB...A.", ".AB.444.A", ".AB.4A4.A", "AB..ACA..", ".AB.4A4.A", ".AB.444.A", "..AB...A.", "...AAAAA.", "....4....", "444444444" };
        public static readonly PxDomainSpec S034 = new PxDomainSpec(
            "px-tech-dm_sprite_034", "滚轮碾场域·Flame Wheel Field", 302, true, 14,
            PxRimStyle.Wheel, PxMotifStyle.Wheel, PxWeather.WheelSpin | PxWeather.Embers, PxGroundStyle.Soil,
            null, Emblem_S034, 3);

        private static readonly string[] Emblem_S035 = { "...AAAAA.", "..A.....A", ".A..BBB..", ".A.B...B.", ".A.B.C.B.", ".A.B...B.", ".A..BBB..", "..A.....A", "...AAAAA.", ".........", "444444444" };
        public static readonly PxDomainSpec S035 = new PxDomainSpec(
            "px-tech-dm_sprite_035", "内收火圈域·Pyre Ring Field", 305, true, 14,
            PxRimStyle.Triple, PxMotifStyle.Rings, PxWeather.ChaseArcs | PxWeather.Inward | PxWeather.Embers, PxGroundStyle.Soil,
            null, Emblem_S035, 0);

        private static readonly string[] Emblem_S037 = { ".4.4.4.4.", "445454544", ".4.4.4.4.", "...454...", "..45654..", ".4567654.", ".467A764.", "..45654..", "...454...", "....4....", "........." };
        public static readonly PxDomainSpec S037 = new PxDomainSpec(
            "px-tech-dm_sprite_037", "白烬焚身域·Full Burn White Ash Field", 311, true, 14,
            PxRimStyle.Flame, PxMotifStyle.Strata, PxWeather.Embers | PxWeather.Hidden | PxWeather.TopFlash, PxGroundStyle.Scorch,
            null, Emblem_S037, 10);

        private static readonly string[] Emblem_S038 = { "....A....", "....A....", "....B....", ".A..B..A.", "..ABABA..", "AABCCCBAA", "..ABABA..", ".A..B..A.", "....B....", "....A....", "....A...." };
        public static readonly PxDomainSpec S038 = new PxDomainSpec(
            "px-tech-dm_sprite_038", "钻缝星火域·Furnace Spark Field", 314, true, 14,
            PxRimStyle.Spike, PxMotifStyle.Star, PxWeather.Embers | PxWeather.ChaseArcs, PxGroundStyle.Iron,
            null, Emblem_S038, 4);

        private static readonly string[] Emblem_S039 = { "ABABABABA", "ABABABABA", "BABABABAB", "444444444", "ABABABABA", "ABABABABA", "BABABABAB", "444444444", "ABABABABA", "ABABABABA", "BABABABAB" };
        public static readonly PxDomainSpec S039 = new PxDomainSpec(
            "px-tech-dm_sprite_039", "烧红壁域·Furnace Wall Field", 317, true, 14,
            PxRimStyle.Wall4, PxMotifStyle.Strata, PxWeather.ChaseArcs | PxWeather.Embers, PxGroundStyle.Iron,
            null, Emblem_S039, 4);

        private static readonly string[] Emblem_S040 = { "...AAAAA.", ".AA.....A", "A...AAA..", "A..A...A.", "A.A..CC.A", "A.A...A.A", ".A..A...A", "..A...A..", "...AAAA..", ".........", "444444444" };
        public static readonly PxDomainSpec S040 = new PxDomainSpec(
            "px-tech-dm_sprite_040", "吞焰喉域·Furnace Throat Field", 320, true, 14,
            PxRimStyle.Ring, PxMotifStyle.Vortex, PxWeather.Inward | PxWeather.Embers, PxGroundStyle.Iron,
            null, Emblem_S040, 4);

        private static readonly string[] Emblem_S041 = { ".........", "..AA..AA.", ".ABBA.AB.", "ABCCBABC.", "ABBBCBBB.", ".ABBAAB..", "..AA.AA..", ".........", ".AA..AA..", "AABBAABB.", ".ABBAAB.." };
        public static readonly PxDomainSpec S041 = new PxDomainSpec(
            "px-tech-dm_sprite_041", "热潮涨落域·Crucible Tide Field", 323, true, 14,
            PxRimStyle.Wave, PxMotifStyle.Wave, PxWeather.Tide | PxWeather.Ripples | PxWeather.Embers, PxGroundStyle.Iron,
            null, Emblem_S041, 5);

        private static readonly string[] Emblem_S042 = { "..AA.AA..", ".ABBAABA.", "ABCCCBBBA", "ABCDCCCBA", "ABCDCCCBA", ".ABCCBBA.", "..ABCBA..", "...ABA...", "....A....", ".........", "..44444.." };
        public static readonly PxDomainSpec S042 = new PxDomainSpec(
            "px-tech-dm_sprite_042", "不熄心火域·Crucible Heart Field", 326, true, 14,
            PxRimStyle.Ring, PxMotifStyle.Rings, PxWeather.Heart | PxWeather.Embers, PxGroundStyle.Iron,
            null, Emblem_S042, 4);

        private static readonly string[] Emblem_S043 = { "....AA...", "...ABBA..", "..ABCBA..", "..ABCDA..", ".ABCDCBA.", ".ABCCCBA.", ".ABCDCBA.", "ABCDDCBAA", "444444444", ".......4.", "........4" };
        public static readonly PxDomainSpec S043 = new PxDomainSpec(
            "px-tech-dm_sprite_043", "沉钟余震域·Furnace Roar Field", 329, true, 14,
            PxRimStyle.Bell, PxMotifStyle.Bell, PxWeather.Ripples | PxWeather.Embers, PxGroundStyle.Iron,
            null, Emblem_S043, 4);

        private static readonly string[] Emblem_S044 = { ".........", ".AAAAAAA.", "ABBBBBBBA", "ABCCCCBBA", ".ABCDCBA.", "..ABCBA..", "...ABA...", "..44444..", ".4444444.", ".........", "444444444" };
        public static readonly PxDomainSpec S044 = new PxDomainSpec(
            "px-tech-dm_sprite_044", "熔泻余温域·Furnace Tilt Field", 332, true, 14,
            PxRimStyle.Crack, PxMotifStyle.Pour, PxWeather.Pour | PxWeather.Embers, PxGroundStyle.Iron,
            null, Emblem_S044, 5);

        private static readonly string[] Emblem_S046 = { "..A.A.A..", ".ABABABA.", "..ABCDBA.", ".ABCDCBA.", "..ABCDA..", "...ABA...", "...4.4...", "..4.4.4..", ".4444444.", "444444444", "44.....44" };
        public static readonly PxDomainSpec S046 = new PxDomainSpec(
            "px-tech-dm_sprite_046", "灶膛温火域·Hearth Ember Field", 338, true, 14,
            PxRimStyle.Petal, PxMotifStyle.Rings, PxWeather.Embers | PxWeather.Heart, PxGroundStyle.Soil,
            null, Emblem_S046, 1);

        private static readonly string[] Emblem_S047 = { "....A....", "...ABA...", "...ABA...", "..ABCDA..", "...ABA...", "...ABA...", "...ABA...", "...ABA...", "...ABA...", "..AAAAA..", ".4444444." };
        public static readonly PxDomainSpec S047 = new PxDomainSpec(
            "px-tech-dm_sprite_047", "黏焰滴蜡域·Candle Tears Field", 341, true, 14,
            PxRimStyle.Petal, PxMotifStyle.Pour, PxWeather.Embers | PxWeather.Pour, PxGroundStyle.Soil,
            null, Emblem_S047, 1);

        private static readonly string[] Emblem_S048 = { "....A....", "....A....", "....B....", ".A..B..A.", "..ABABA..", "AABCCCBAA", "..ABABA..", ".A..B..A.", "....B....", "....A....", "....A...." };
        public static readonly PxDomainSpec S048 = new PxDomainSpec(
            "px-tech-dm_sprite_048", "落火小域·Charcoal Spark Field", 344, true, 14,
            PxRimStyle.Spike, PxMotifStyle.Star, PxWeather.Embers | PxWeather.ChaseArcs, PxGroundStyle.Ash,
            null, Emblem_S048, 3);

        private static readonly string[] Emblem_S049 = { "....AA...", "....ABA..", "....ABBA.", "....ABBA.", "...ABCBA.", "...ABCBA.", "..AB.CBA.", "..AB..A..", ".AAB.....", "AAA......", ".4......." };
        public static readonly PxDomainSpec S049 = new PxDomainSpec(
            "px-tech-dm_sprite_049", "热锋一线域·Flint Strike Field", 347, true, 14,
            PxRimStyle.Slash, PxMotifStyle.Slash, PxWeather.ChaseArcs | PxWeather.Embers, PxGroundStyle.Crack,
            null, Emblem_S049, 0);

        private static readonly string[] Emblem_S050 = { "....A....", "...ABA...", "..ABCBA..", "..ABCDA..", "...ABA...", "....B....", "....B....", "....B....", "....B....", "...4B4...", "..44444.." };
        public static readonly PxDomainSpec S050 = new PxDomainSpec(
            "px-tech-dm_sprite_050", "环照光域·Pine Torch Field", 350, true, 14,
            PxRimStyle.Flame, PxMotifStyle.Rings, PxWeather.Embers | PxWeather.ChaseArcs | PxWeather.Inward, PxGroundStyle.Soil,
            null, Emblem_S050, 1);

        private static readonly string[] Emblem_S051 = { "..AAAAA..", "..ABBBBA.", "..ABBBBA.", "..AAABBA.", "..ABBBBA.", "..AAABBA.", "..ABBBBA.", "..ABBBBA.", "..AAAAA..", ".........", "...444..." };
        public static readonly PxDomainSpec S051 = new PxDomainSpec(
            "px-tech-dm_sprite_051", "火星纸灰域·Paper Ash Field", 353, true, 14,
            PxRimStyle.Ash, PxMotifStyle.Ash, PxWeather.AshFall | PxWeather.Hidden, PxGroundStyle.Ash,
            null, Emblem_S051, 2);

        private static readonly string[] Emblem_S052 = { "...AA....", "..ABBA...", ".A.CC.A..", ".ABCDCBA.", ".ABC.CBA.", ".ABCDCBA.", ".ABC.CBA.", ".ABCDCBA.", "..AAAAA..", ".4.....4.", "444444444" };
        public static readonly PxDomainSpec S052 = new PxDomainSpec(
            "px-tech-dm_sprite_052", "乍明一域·Lamp Bloom Field", 356, true, 14,
            PxRimStyle.Petal, PxMotifStyle.Lotus, PxWeather.Embers | PxWeather.Heart, PxGroundStyle.Soil,
            null, Emblem_S052, 1);

        private static readonly string[] Emblem_S053 = { "..A.A.A..", ".ABABABA.", "..ABCDBA.", ".ABCDCBA.", "..ABCDA..", "...ABA...", "...4.4...", "..4.4.4..", ".4444444.", "444444444", "44.....44" };
        public static readonly PxDomainSpec S053 = new PxDomainSpec(
            "px-tech-dm_sprite_053", "器物余温域·Warm Stove Field", 359, true, 14,
            PxRimStyle.Ring, PxMotifStyle.Gold, PxWeather.Embers | PxWeather.Heart, PxGroundStyle.Soil,
            null, Emblem_S053, 10);

        private static readonly string[] Emblem_S054 = { "....A....", "...ABA...", "..ABCBA..", "..ABCDA..", "...ABA...", "....B....", "....B....", "....B....", "....B....", "...4B4...", "..44444.." };
        public static readonly PxDomainSpec S054 = new PxDomainSpec(
            "px-tech-dm_sprite_054", "袖中短舌域·Fire Striker Field", 362, true, 14,
            PxRimStyle.Slash, PxMotifStyle.Rings, PxWeather.Embers | PxWeather.ChaseArcs, PxGroundStyle.Soil,
            null, Emblem_S054, 3);

        private static readonly string[] Emblem_S055 = { "....A....", "....A....", "....B....", ".A..B..A.", "..ABABA..", "AABCCCBAA", "..ABABA..", ".A..B..A.", "....B....", "....A....", "....A...." };
        public static readonly PxDomainSpec S055 = new PxDomainSpec(
            "px-tech-dm_sprite_055", "暗火烫痕域·Incense Tip Field", 365, true, 14,
            PxRimStyle.Ring, PxMotifStyle.Rings, PxWeather.Embers | PxWeather.Hidden, PxGroundStyle.Ash,
            null, Emblem_S055, 8);

        private static readonly string[] Emblem_S056 = { ".4.4.4.4.", "445454544", ".4.4.4.4.", "...454...", "..45654..", ".4567654.", ".467A764.", "..45654..", "...454...", "....4....", "........." };
        public static readonly PxDomainSpec S056 = new PxDomainSpec(
            "px-tech-dm_sprite_056", "热灰拖步域·Cinder Slag Field", 368, true, 14,
            PxRimStyle.Ash, PxMotifStyle.Strata, PxWeather.AshFall | PxWeather.Embers, PxGroundStyle.Ash,
            null, Emblem_S056, 11);

        private static readonly string[] Emblem_S057 = { "....A....", "....A....", "....B....", ".A..B..A.", "..ABABA..", "AABCCCBAA", "..ABABA..", ".A..B..A.", "....B....", "....A....", "....A...." };
        public static readonly PxDomainSpec S057 = new PxDomainSpec(
            "px-tech-dm_sprite_057", "贴身暖意域·Char Cloth Field", 371, true, 14,
            PxRimStyle.Petal, PxMotifStyle.Rings, PxWeather.Embers | PxWeather.Heart, PxGroundStyle.Soil,
            null, Emblem_S057, 8);

        private static readonly string[] Emblem_S058 = { "....A....", "....A....", "....B....", ".A..B..A.", "..ABABA..", "AABCCCBAA", "..ABABA..", ".A..B..A.", "....B....", "....A....", "....A...." };
        public static readonly PxDomainSpec S058 = new PxDomainSpec(
            "px-tech-dm_sprite_058", "碎火星域·Splinter Field", 374, true, 14,
            PxRimStyle.Spike, PxMotifStyle.Star, PxWeather.Embers | PxWeather.ChaseArcs, PxGroundStyle.Soil,
            null, Emblem_S058, 1);

        private static readonly string[] Emblem_S059 = { "....444..", "...4554..", "..455.44.", "..45.554.", ".455.5.44", ".45.455.4", "455.45.54", "45.45..54", ".44.44.4.", ".........", "444444444" };
        public static readonly PxDomainSpec S059 = new PxDomainSpec(
            "px-tech-dm_sprite_059", "黑烟呛域·Coal Smoke Field", 377, true, 14,
            PxRimStyle.Ash, PxMotifStyle.Web, PxWeather.Hidden | PxWeather.Wind, PxGroundStyle.Ash,
            null, Emblem_S059, 12);

        private static readonly string[] Emblem_S060 = { ".AAAAAAA.", "ABBBBBBBA", "AB.CCC.BA", "AB.C.C.BA", "AB.CCC.BA", "ABBBBBBBA", "AB.CCC.BA", "ABBBBBBBA", ".4444444.", "..44444..", "...444..." };
        public static readonly PxDomainSpec S060 = new PxDomainSpec(
            "px-tech-dm_sprite_060", "不灭印域·Scorch Mark Field", 380, true, 14,
            PxRimStyle.Crack, PxMotifStyle.Strata, PxWeather.Embers | PxWeather.Hidden, PxGroundStyle.Scorch,
            null, Emblem_S060, 12);

        private static readonly string[] Emblem_S061 = { "....A....", "....B....", "...BCB...", "..ABCDA..", "ABCDDCBAA", "..ABCDA..", "...BCB...", "....B....", "....A....", ".........", "444444444" };
        public static readonly PxDomainSpec S061 = new PxDomainSpec(
            "px-tech-dm_sprite_061", "一点明灭域·Tiny Spark Field", 383, true, 14,
            PxRimStyle.Spike, PxMotifStyle.Star, PxWeather.Embers | PxWeather.ChaseArcs, PxGroundStyle.Soil,
            null, Emblem_S061, 9);

        private static readonly string[] Emblem_S062 = { "..4.4.4..", ".4445444.", "445656544", "456767654", "456767654", ".4565654.", "..44544..", ".4.444.4.", "..4.4.4..", ".........", "444444444" };
        public static readonly PxDomainSpec S062 = new PxDomainSpec(
            "px-tech-dm_sprite_062", "闷烫灰域·Warm Ash Field", 386, true, 14,
            PxRimStyle.Ash, PxMotifStyle.Strata, PxWeather.AshFall | PxWeather.Hidden | PxWeather.Embers, PxGroundStyle.Ash,
            null, Emblem_S062, 13);

        private static readonly string[] Emblem_S063 = { "....A....", "....A....", "...ABA...", "...ABA...", "..ABCBA..", "..ABCBA..", ".ABCDCBA.", ".ABCDCBA.", ".ABCDCBA.", "..ABABA..", "...AAA..." };
        public static readonly PxDomainSpec S063 = new PxDomainSpec(
            "px-tech-dm_sprite_063", "软蜡裹掌域·Beeswax Glow Field", 389, true, 14,
            PxRimStyle.Petal, PxMotifStyle.Gold, PxWeather.Embers | PxWeather.Heart | PxWeather.Inward, PxGroundStyle.Soil,
            null, Emblem_S063, 1);

        private static readonly string[] Emblem_S064 = { "....A....", "...ABA...", "...ABA...", "..ABCDA..", "...ABA...", "...ABA...", "...ABA...", "...ABA...", "...ABA...", "..AAAAA..", ".4444444." };
        public static readonly PxDomainSpec S064 = new PxDomainSpec(
            "px-tech-dm_sprite_064", "短炬稳光域·Wax Torch Field", 392, true, 14,
            PxRimStyle.Ring, PxMotifStyle.Gold, PxWeather.Embers | PxWeather.ChaseArcs | PxWeather.Heart, PxGroundStyle.Soil,
            null, Emblem_S064, 1);

        private static readonly string[] Emblem_S065 = { "....4....", "...454...", "..45654..", ".4567654.", ".467A764.", "4567A7654", "456789654", ".4567654.", "..44544..", ".4.444.4.", "444444444" };
        public static readonly PxDomainSpec S065 = new PxDomainSpec(
            "px-tech-dm_sprite_065", "灰下红炭域·Buried Ember Field", 395, true, 14,
            PxRimStyle.Ash, PxMotifStyle.Rings, PxWeather.Hidden | PxWeather.Embers, PxGroundStyle.Ash,
            null, Emblem_S065, 12);
    }
}
