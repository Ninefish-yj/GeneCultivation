// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。


namespace Code.Combat.Fx.PixelFx
{
    /// <summary>领域规格表（第 2 批，55 条，生成产物勿手改）。</summary>
    internal static partial class PxDomainSpecTable
    {
        private static readonly string[] Emblem_S066 = { ".4444444.", "4ABABABA4", "4A.CCC.A4", "4AB.C.BA4", "4A.CCC.A4", "4ABABABA4", "4A.CBC.A4", "4ABABABA4", ".4444444.", "..4...4..", ".4444444." };
        public static readonly PxDomainSpec S066 = new PxDomainSpec(
            "px-tech-dm_sprite_066", "压盖闷火域·Smothered Coal Field", 398, true, 14,
            PxRimStyle.Ash, PxMotifStyle.Vortex, PxWeather.Hidden | PxWeather.Ripples | PxWeather.Embers, PxGroundStyle.Ash,
            null, Emblem_S066, 12);

        private static readonly string[] Emblem_S067 = { "....A....", "...ABA...", "..AB.BA..", ".AB...BA.", "AB..B..BA", ".....B...", ".....B...", ".....B...", ".....B...", "....BBB..", "........." };
        public static readonly PxDomainSpec S067 = new PxDomainSpec(
            "px-tech-dm_sprite_067", "纸捻散火域·Lit Dispatch Field", 401, true, 14,
            PxRimStyle.Slash, PxMotifStyle.Star, PxWeather.Embers | PxWeather.ChaseArcs, PxGroundStyle.Soil,
            null, Emblem_S067, 0);

        private static readonly string[] Emblem_S068 = { "..AAAAA..", "..ABBBBA.", "..ABBBBA.", "..AAABBA.", "..ABBBBA.", "..AAABBA.", "..ABBBBA.", "..ABBBBA.", "..AAAAA..", ".........", "...444..." };
        public static readonly PxDomainSpec S068 = new PxDomainSpec(
            "px-tech-dm_sprite_068", "纸飞火随域·Paper Lure Field", 404, true, 14,
            PxRimStyle.Flame, PxMotifStyle.Rain, PxWeather.Embers | PxWeather.ChaseArcs | PxWeather.Inward, PxGroundStyle.Soil,
            null, Emblem_S068, 8);

        private static readonly string[] Emblem_S069 = { "..A.A.A..", ".ABABABA.", "..ABCDBA.", ".ABCDCBA.", "..ABCDA..", "...ABA...", "...4.4...", "..4.4.4..", ".4444444.", "444444444", "44.....44" };
        public static readonly PxDomainSpec S069 = new PxDomainSpec(
            "px-tech-dm_sprite_069", "一捧红心域·Stove Core Field", 407, true, 14,
            PxRimStyle.Ring, PxMotifStyle.Crater, PxWeather.Embers | PxWeather.Heart, PxGroundStyle.Crack,
            null, Emblem_S069, 4);

        private static readonly string[] Emblem_S070 = { ".........", ".AAAAAAA.", "ABBBBBBBA", "ABCCCCBBA", ".ABCDCBA.", "..ABCBA..", "...ABA...", "..44444..", ".4444444.", ".........", "444444444" };
        public static readonly PxDomainSpec S070 = new PxDomainSpec(
            "px-tech-dm_sprite_070", "膛口横焰域·Stove Chamber Field", 410, true, 14,
            PxRimStyle.Flame, PxMotifStyle.Crater, PxWeather.Embers | PxWeather.Tide, PxGroundStyle.Crack,
            null, Emblem_S070, 4);

        private static readonly string[] Emblem_S071 = { "....A....", "....A....", "...ABA...", "...ABA...", "..ABCBA..", "..ABCBA..", ".ABCDCBA.", ".ABCDCBA.", ".ABCDCBA.", "..ABABA..", "...AAA..." };
        public static readonly PxDomainSpec S071 = new PxDomainSpec(
            "px-tech-dm_sprite_071", "油迹火线域·Lamp Oil Field", 413, true, 14,
            PxRimStyle.Flame, PxMotifStyle.Pour, PxWeather.Embers | PxWeather.Pour, PxGroundStyle.Soil,
            null, Emblem_S071, 1);

        private static readonly string[] Emblem_S072 = { "...AA....", "..ABBA...", ".A.CC.A..", ".ABCDCBA.", ".ABC.CBA.", ".ABCDCBA.", ".ABC.CBA.", ".ABCDCBA.", "..AAAAA..", ".4.....4.", "444444444" };
        public static readonly PxDomainSpec S072 = new PxDomainSpec(
            "px-tech-dm_sprite_072", "寿油灯域·Filling Lamp Field", 416, true, 14,
            PxRimStyle.Ring, PxMotifStyle.Gold, PxWeather.Embers | PxWeather.Heart | PxWeather.Inward, PxGroundStyle.Soil,
            null, Emblem_S072, 1);

        private static readonly string[] Emblem_S073 = { "..A.A.A..", ".ABABABA.", "..ABCDBA.", ".ABCDCBA.", "..ABCDA..", "...ABA...", "...4.4...", "..4.4.4..", ".4444444.", "444444444", "44.....44" };
        public static readonly PxDomainSpec S073 = new PxDomainSpec(
            "px-tech-dm_sprite_073", "围坐暖圈域·Brazier Field", 419, true, 14,
            PxRimStyle.Ring, PxMotifStyle.Rings, PxWeather.Embers | PxWeather.Heart, PxGroundStyle.Soil,
            null, Emblem_S073, 8);

        private static readonly string[] Emblem_S074 = { "....4....", "...454...", "..45654..", ".4567654.", ".467A764.", "4567A7654", "456789654", ".4567654.", "..44544..", ".4.444.4.", "444444444" };
        public static readonly PxDomainSpec S074 = new PxDomainSpec(
            "px-tech-dm_sprite_074", "散炭火点域·Brazier Coal Field", 422, true, 14,
            PxRimStyle.Spike, PxMotifStyle.Star, PxWeather.Embers | PxWeather.Ripples, PxGroundStyle.Ash,
            null, Emblem_S074, 8);

        private static readonly string[] Emblem_S075 = { "....444..", "...4554..", "..455.44.", "..45.554.", ".455.5.44", ".45.455.4", "455.45.54", "45.45..54", ".44.44.4.", ".........", "444444444" };
        public static readonly PxDomainSpec S075 = new PxDomainSpec(
            "px-tech-dm_sprite_075", "直烟域·Beacon Smoke Field", 425, true, 14,
            PxRimStyle.Pillar8, PxMotifStyle.Rain, PxWeather.Hidden | PxWeather.Wind, PxGroundStyle.Ash,
            null, Emblem_S075, 12);

        private static readonly string[] Emblem_S076 = { "....444..", "...4554..", "..455.44.", "..45.554.", ".455.5.44", ".45.455.4", "455.45.54", "45.45..54", ".44.44.4.", ".........", "444444444" };
        public static readonly PxDomainSpec S076 = new PxDomainSpec(
            "px-tech-dm_sprite_076", "贴地烟域·Wolf Smoke Field", 428, true, 14,
            PxRimStyle.Wave, PxMotifStyle.Web, PxWeather.Hidden | PxWeather.Wind | PxWeather.Ripples, PxGroundStyle.Ash,
            null, Emblem_S076, 12);

        private static readonly string[] Emblem_S077 = { "...AA....", "..ABBA...", ".A.CC.A..", ".ABCDCBA.", ".ABC.CBA.", ".ABCDCBA.", ".ABC.CBA.", ".ABCDCBA.", "..AAAAA..", ".4.....4.", "444444444" };
        public static readonly PxDomainSpec S077 = new PxDomainSpec(
            "px-tech-dm_sprite_077", "掌心暖意域·Lingering Warmth Field", 431, true, 14,
            PxRimStyle.Ring, PxMotifStyle.Lotus, PxWeather.Embers | PxWeather.Heart, PxGroundStyle.GoldDust,
            null, Emblem_S077, 10);

        private static readonly string[] Emblem_S078 = { "....444..", "...4554..", "..455.44.", "..45.554.", ".455.5.44", ".45.455.4", "455.45.54", "45.45..54", ".44.44.4.", ".........", "444444444" };
        public static readonly PxDomainSpec S078 = new PxDomainSpec(
            "px-tech-dm_sprite_078", "缕烟呛眼域·Light Smoke Field", 434, true, 14,
            PxRimStyle.Wave, PxMotifStyle.Rings, PxWeather.Hidden | PxWeather.Wind, PxGroundStyle.Ash,
            null, Emblem_S078, 2);

        private static readonly string[] Emblem_S079 = { "....444..", "...4554..", "..455.44.", "..45.554.", ".455.5.44", ".45.455.4", "455.45.54", "45.45..54", ".44.44.4.", ".........", "444444444" };
        public static readonly PxDomainSpec S079 = new PxDomainSpec(
            "px-tech-dm_sprite_079", "三步遮幕域·Smoke Screen Field", 437, true, 14,
            PxRimStyle.Wall4, PxMotifStyle.Web, PxWeather.Hidden | PxWeather.Ripples, PxGroundStyle.Ash,
            null, Emblem_S079, 11);

        private static readonly string[] Emblem_S080 = { "A..A..A..", ".A.A.A...", "..AAA....", "AAAABAAA.", "..AAABA..", ".A.A.BAA.", "A..A..BA.", "....A..A.", "...A.....", ".........", "444444444" };
        public static readonly PxDomainSpec S080 = new PxDomainSpec(
            "px-tech-dm_sprite_080", "烟网域·Smoke Weave Field", 440, true, 14,
            PxRimStyle.Crack, PxMotifStyle.Web, PxWeather.Hidden | PxWeather.Embers, PxGroundStyle.Ash,
            null, Emblem_S080, 7);

        private static readonly string[] Emblem_S081 = { "....A....", "....A....", "....B....", ".A..B..A.", "..ABABA..", "AABCCCBAA", "..ABABA..", ".A..B..A.", "....B....", "....A....", "....A...." };
        public static readonly PxDomainSpec S081 = new PxDomainSpec(
            "px-tech-dm_sprite_081", "流萤星域·Firefly Glow Field", 443, true, 14,
            PxRimStyle.Spike, PxMotifStyle.Star, PxWeather.Embers | PxWeather.ChaseArcs, PxGroundStyle.GoldDust,
            null, Emblem_S081, 9);

        private static readonly string[] Emblem_S082 = { "....A....", "....A....", "....B....", ".A..B..A.", "..ABABA..", "AABCCCBAA", "..ABABA..", ".A..B..A.", "....B....", "....A....", "....A...." };
        public static readonly PxDomainSpec S082 = new PxDomainSpec(
            "px-tech-dm_sprite_082", "群萤绕身域·Ember Swarm Field", 446, true, 14,
            PxRimStyle.Spike, PxMotifStyle.Star, PxWeather.Embers | PxWeather.Spiral, PxGroundStyle.Soil,
            null, Emblem_S082, 1);

        private static readonly string[] Emblem_S083 = { "..44444..", ".4555554.", "..4.4.4..", ".A.A.A.A.", "..B.B.B..", ".A.A.A.A.", "..B.B.B..", ".A.A.A.A.", "..B.B.B..", ".........", "444444444" };
        public static readonly PxDomainSpec S083 = new PxDomainSpec(
            "px-tech-dm_sprite_083", "满天花点域·Spark Shower Field", 449, true, 14,
            PxRimStyle.Spike, PxMotifStyle.Rain, PxWeather.SkyRain | PxWeather.Embers, PxGroundStyle.Scorch,
            null, Emblem_S083, 0);

        private static readonly string[] Emblem_S084 = { "....4....", "...454...", "..45654..", ".4567654.", ".467A764.", "4567A7654", "456789654", ".4567654.", "..44544..", ".4.444.4.", "444444444" };
        public static readonly PxDomainSpec S084 = new PxDomainSpec(
            "px-tech-dm_sprite_084", "闷烫炭域·Charcoal Fire Field", 452, true, 14,
            PxRimStyle.Ash, PxMotifStyle.Rings, PxWeather.Embers | PxWeather.Hidden, PxGroundStyle.Ash,
            null, Emblem_S084, 6);

        private static readonly string[] Emblem_S085 = { "....4....", "...454...", "..45654..", ".4567654.", ".467A764.", "4567A7654", "456789654", ".4567654.", "..44544..", ".4.444.4.", "444444444" };
        public static readonly PxDomainSpec S085 = new PxDomainSpec(
            "px-tech-dm_sprite_085", "围圈暗火域·Glowing Coal Field", 455, true, 14,
            PxRimStyle.Ring, PxMotifStyle.Rings, PxWeather.Embers | PxWeather.ChaseArcs, PxGroundStyle.Ash,
            null, Emblem_S085, 0);

        private static readonly string[] Emblem_S086 = { ".4.4.4.4.", "445454544", ".4.4.4.4.", "...454...", "..45654..", ".4567654.", ".467A764.", "..45654..", "...454...", "....4....", "........." };
        public static readonly PxDomainSpec S086 = new PxDomainSpec(
            "px-tech-dm_sprite_086", "踩裂红点域·Coal Burst Field", 458, true, 14,
            PxRimStyle.Spike, PxMotifStyle.Star, PxWeather.TopFlash | PxWeather.Embers | PxWeather.Ripples, PxGroundStyle.Scorch,
            null, Emblem_S086, 3);

        private static readonly string[] Emblem_S087 = { "..AAAAA..", "..ABBBBA.", "..ABBBBA.", "..AAABBA.", "..ABBBBA.", "..AAABBA.", "..ABBBBA.", "..ABBBBA.", "..AAAAA..", ".........", "...444..." };
        public static readonly PxDomainSpec S087 = new PxDomainSpec(
            "px-tech-dm_sprite_087", "飞火符域·Charm Paper Field", 461, true, 14,
            PxRimStyle.Ring, PxMotifStyle.Glyphs, PxWeather.Embers | PxWeather.ChaseArcs, PxGroundStyle.Soil,
            null, Emblem_S087, 9);

        private static readonly string[] Emblem_S088 = { ".AAAAAAA.", "ABBBBBBBA", "AB.CCC.BA", "AB.C.C.BA", "AB.CCC.BA", "ABBBBBBBA", "AB.CCC.BA", "ABBBBBBBA", ".4444444.", "..44444..", "...444..." };
        public static readonly PxDomainSpec S088 = new PxDomainSpec(
            "px-tech-dm_sprite_088", "追身符域·Burning Talisman Field", 464, true, 14,
            PxRimStyle.Flame, PxMotifStyle.Glyphs, PxWeather.Embers | PxWeather.ChaseArcs | PxWeather.Inward, PxGroundStyle.Soil,
            null, Emblem_S088, 9);

        private static readonly string[] Emblem_S089 = { "....A....", "...ABA...", "..ABCBA..", "..ABCBA..", ".ABCDCBA.", ".ABCDCBA.", "ABCDDCBAA", "ABCDCDBA.", ".ABCCBA..", ".AABA.A..", "..A......" };
        public static readonly PxDomainSpec S089 = new PxDomainSpec(
            "px-tech-dm_sprite_089", "半圆推焰域·Talisman Flame Field", 467, true, 14,
            PxRimStyle.GoldRay, PxMotifStyle.Glyphs, PxWeather.Embers | PxWeather.Tide, PxGroundStyle.GoldDust,
            null, Emblem_S089, 9);

        private static readonly string[] Emblem_S090 = { "....A....", "...ABA...", "..ABCBA..", "..ABCBA..", ".ABCDCBA.", ".ABCDCBA.", "ABCDDCBAA", "ABCDCDBA.", ".ABCCBA..", ".AABA.A..", "..A......" };
        public static readonly PxDomainSpec S090 = new PxDomainSpec(
            "px-tech-dm_sprite_090", "风里残红域·Fading Flame Field", 470, true, 14,
            PxRimStyle.Flame, PxMotifStyle.Rings, PxWeather.Embers | PxWeather.Wind, PxGroundStyle.Scorch,
            null, Emblem_S090, 13);

        private static readonly string[] Emblem_S091 = { ".AAAAAAA.", "ABBBBBBBA", "ABCCCCBBA", "ABCDCDCBA", "ABCCCCBBA", ".ABCCBBA.", "..AB.BA..", "..AB.BA..", "...ABA...", "...4.4...", "........." };
        public static readonly PxDomainSpec S091 = new PxDomainSpec(
            "px-tech-dm_sprite_091", "热膜护身域·Ember Cloak Field", 473, true, 14,
            PxRimStyle.Petal, PxMotifStyle.Scales, PxWeather.Embers | PxWeather.Hidden, PxGroundStyle.Soil,
            null, Emblem_S091, 8);

        private static readonly string[] Emblem_S092 = { ".AAAAAAA.", "ABBBBBBBA", "ABCCCCBBA", "ABCDCDCBA", "ABCCCCBBA", ".ABCCBBA.", "..AB.BA..", "..AB.BA..", "...ABA...", "...4.4...", "........." };
        public static readonly PxDomainSpec S092 = new PxDomainSpec(
            "px-tech-dm_sprite_092", "织丝成衣域·Weaving Flame Field", 476, true, 14,
            PxRimStyle.Feather, PxMotifStyle.Feathers, PxWeather.Embers | PxWeather.ChaseArcs, PxGroundStyle.Soil,
            null, Emblem_S092, 8);

        private static readonly string[] Emblem_S093 = { "....AAA..", "..AABBA..", ".AABCCBA.", "AABCCDBA.", "ABBCCDBA.", ".ABCCBA..", "..ABBA...", "...AA....", "....A....", ".........", "..44444.." };
        public static readonly PxDomainSpec S093 = new PxDomainSpec(
            "px-tech-dm_sprite_093", "流炎披域·Mantle of Flame Field", 479, true, 14,
            PxRimStyle.Flame, PxMotifStyle.Feathers, PxWeather.Embers | PxWeather.Tide, PxGroundStyle.Soil,
            null, Emblem_S093, 6);

        private static readonly string[] Emblem_S094 = { ".AAAAAAA.", "ABBBBBBBA", "ABCCCCBBA", "ABCDCDCBA", "ABCCCCBBA", ".ABCCBBA.", "..AB.BA..", "..AB.BA..", "...ABA...", "...4.4...", "........." };
        public static readonly PxDomainSpec S094 = new PxDomainSpec(
            "px-tech-dm_sprite_094", "自燃外袍域·Fire-Rinsed Robe Field", 482, true, 14,
            PxRimStyle.Wave, PxMotifStyle.Scales, PxWeather.Embers | PxWeather.ChaseArcs | PxWeather.Inward, PxGroundStyle.GoldDust,
            null, Emblem_S094, 10);

        private static readonly string[] Emblem_S095 = { "..44444..", ".4AAAAA4.", "4ABCDCBA4", "4AB.C.BA4", ".4AAAAA4.", "..4...4..", "..4...4..", ".44...44.", "444444444", ".........", "........." };
        public static readonly PxDomainSpec S095 = new PxDomainSpec(
            "px-tech-dm_sprite_095", "硬热传接域·Forge Heat Field", 485, true, 14,
            PxRimStyle.Spike, PxMotifStyle.Pour, PxWeather.Embers | PxWeather.Veins, PxGroundStyle.Iron,
            null, Emblem_S095, 4);

        private static readonly string[] Emblem_S096 = { ".........", ".AAAAAAA.", "ABBBBBBBA", "ABCCCCBBA", ".ABCDCBA.", "..ABCBA..", "...ABA...", "..44444..", ".4444444.", ".........", "444444444" };
        public static readonly PxDomainSpec S096 = new PxDomainSpec(
            "px-tech-dm_sprite_096", "白汽淬焰域·Quenching Flash Field", 488, true, 14,
            PxRimStyle.Slash, PxMotifStyle.Pour, PxWeather.Ripples | PxWeather.Embers, PxGroundStyle.Crack,
            null, Emblem_S096, 5);

        private static readonly string[] Emblem_S097 = { "....AA...", "....ABA..", "....ABBA.", "....ABBA.", "...ABCBA.", "...ABCBA.", "..AB.CBA.", "..AB..A..", ".AAB.....", "AAA......", ".4......." };
        public static readonly PxDomainSpec S097 = new PxDomainSpec(
            "px-tech-dm_sprite_097", "甲缝淬线域·Tempered Flame Field", 491, true, 14,
            PxRimStyle.Rib, PxMotifStyle.Pour, PxWeather.Embers | PxWeather.ChaseArcs, PxGroundStyle.Iron,
            null, Emblem_S097, 5);

        private static readonly string[] Emblem_S098 = { ".AAAAAAA.", "ABBBBBBBA", "AB.CCC.BA", "AB.C.C.BA", "AB.CCC.BA", "ABBBBBBBA", "AB.CCC.BA", "ABBBBBBBA", ".4444444.", "..44444..", "...444..." };
        public static readonly PxDomainSpec S098 = new PxDomainSpec(
            "px-tech-dm_sprite_098", "定身铁焰域·Cast Flame Field", 494, true, 14,
            PxRimStyle.Wall4, PxMotifStyle.Rings, PxWeather.Embers | PxWeather.Inward, PxGroundStyle.Iron,
            null, Emblem_S098, 4);

        private static readonly string[] Emblem_S099 = { "....A....", "...ABA...", "..ABCBA..", "..ABCBA..", ".ABCDCBA.", ".ABCDCBA.", "ABCDDCBAA", "ABCDCDBA.", ".ABCCBA..", ".AABA.A..", "..A......" };
        public static readonly PxDomainSpec S099 = new PxDomainSpec(
            "px-tech-dm_sprite_099", "皮面薄火域·Skin Ignite Field", 497, true, 14,
            PxRimStyle.Flame, PxMotifStyle.Scales, PxWeather.Embers | PxWeather.ChaseArcs, PxGroundStyle.Scorch,
            null, Emblem_S099, 6);

        private static readonly string[] Emblem_S100 = { "..AA.AA..", ".ABBAABA.", ".ABBBBB..", "..ABBBBA.", "...ABBB..", "..ABBB...", ".ABBBBA..", ".ABBBABA.", "..AA.ABA.", ".....AA..", "........." };
        public static readonly PxDomainSpec S100 = new PxDomainSpec(
            "px-tech-dm_sprite_100", "骨缝炭响域·Bone Burn Field", 500, true, 14,
            PxRimStyle.Rib, PxMotifStyle.Bone, PxWeather.Embers | PxWeather.Veins, PxGroundStyle.Scorch,
            null, Emblem_S100, 10);

        private static readonly string[] Emblem_S101 = { "....A....", "...ABA...", "..ABCBA..", "..ABCBA..", ".ABCDCBA.", ".ABCDCBA.", "ABCDDCBAA", "ABCDCDBA.", ".ABCCBA..", ".AABA.A..", "..A......" };
        public static readonly PxDomainSpec S101 = new PxDomainSpec(
            "px-tech-dm_sprite_101", "焦履域·Frame Ablaze Field", 503, true, 14,
            PxRimStyle.Wave, PxMotifStyle.Rings, PxWeather.Embers | PxWeather.Tide, PxGroundStyle.Scorch,
            null, Emblem_S101, 6);

        private static readonly string[] Emblem_S102 = { "..AAA....", ".A...A...", ".A.C.A...", ".A..AA...", "..AAAA...", "....A....", "...AAA...", "..A...A..", "..A...A..", "..AAAAA..", "........." };
        public static readonly PxDomainSpec S102 = new PxDomainSpec(
            "px-tech-dm_sprite_102", "臂纹游蛇域·Fire Serpent Field", 506, true, 14,
            PxRimStyle.Wave, PxMotifStyle.Scales, PxWeather.Embers | PxWeather.Spiral, PxGroundStyle.Soil,
            null, Emblem_S102, 3);

        private static readonly string[] Emblem_S103 = { "..AAA....", ".A...A...", ".A.C.A...", ".A..AA...", "..AAAA...", "....A....", "...AAA...", "..A...A..", "..A...A..", "..AAAAA..", "........." };
        public static readonly PxDomainSpec S103 = new PxDomainSpec(
            "px-tech-dm_sprite_103", "缠身赤绳域·Chain of Scarlet Field", 509, true, 14,
            PxRimStyle.Ring, PxMotifStyle.Scales, PxWeather.Embers | PxWeather.WheelSpin, PxGroundStyle.Soil,
            null, Emblem_S103, 0);

        private static readonly string[] Emblem_S104 = { "..AAA....", ".A...A...", ".A.C.A...", ".A..AA...", "..AAAA...", "....A....", "...AAA...", "..A...A..", "..A...A..", "..AAAAA..", "........." };
        public static readonly PxDomainSpec S104 = new PxDomainSpec(
            "px-tech-dm_sprite_104", "卷身蟒域·Flame Python Field", 512, true, 14,
            PxRimStyle.Wave, PxMotifStyle.Scales, PxWeather.Embers | PxWeather.Tide | PxWeather.Spiral, PxGroundStyle.Crack,
            null, Emblem_S104, 5);

        private static readonly string[] Emblem_S105 = { "..AAA....", ".A...A...", ".A.C.A...", ".A..AA...", "..AAAA...", "....A....", "...AAA...", "..A...A..", "..A...A..", "..AAAAA..", "........." };
        public static readonly PxDomainSpec S105 = new PxDomainSpec(
            "px-tech-dm_sprite_105", "白蟒横域·Blazing Python Field", 515, true, 14,
            PxRimStyle.Slash, PxMotifStyle.Scales, PxWeather.Embers | PxWeather.ChaseArcs | PxWeather.Tide, PxGroundStyle.Scorch,
            null, Emblem_S105, 0);

        private static readonly string[] Emblem_S106 = { "..AAA....", ".A...A...", ".A.C.A...", ".A..AA...", "..AAAA...", "....A....", "...AAA...", "..A...A..", "..A...A..", "..AAAAA..", "........." };
        public static readonly PxDomainSpec S106 = new PxDomainSpec(
            "px-tech-dm_sprite_106", "腹笼火域·Serpent Devour Field", 518, true, 14,
            PxRimStyle.Wall4, PxMotifStyle.Scales, PxWeather.Embers | PxWeather.Inward | PxWeather.Ripples, PxGroundStyle.Scorch,
            null, Emblem_S106, 6);

        private static readonly string[] Emblem_S107 = { "...AAAAA.", "..A.....A", ".A..BBB..", ".A.B...B.", ".A.B.C.B.", ".A.B...B.", ".A..BBB..", "..A.....A", "...AAAAA.", ".........", "444444444" };
        public static readonly PxDomainSpec S107 = new PxDomainSpec(
            "px-tech-dm_sprite_107", "夺气声域·Flame Howl Field", 521, true, 14,
            PxRimStyle.Bell, PxMotifStyle.Rings, PxWeather.Ripples | PxWeather.Wind | PxWeather.Embers, PxGroundStyle.Soil,
            null, Emblem_S107, 8);

        private static readonly string[] Emblem_S108 = { "...AAAAA.", "..A.....A", ".A..BBB..", ".A.B...B.", ".A.B.C.B.", ".A.B...B.", ".A..BBB..", "..A.....A", "...AAAAA.", ".........", "444444444" };
        public static readonly PxDomainSpec S108 = new PxDomainSpec(
            "px-tech-dm_sprite_108", "热浪声域·Blaze Howl Field", 524, true, 14,
            PxRimStyle.Bell, PxMotifStyle.Rings, PxWeather.Ripples | PxWeather.Embers | PxWeather.Wind, PxGroundStyle.Scorch,
            null, Emblem_S108, 0);

        private static readonly string[] Emblem_S109 = { "..44444..", ".4555554.", "455555554", "45.4.4.54", "455555554", ".4444444.", "...A.A...", "..A.A.A..", ".A.A.A.A.", ".........", "444444444" };
        public static readonly PxDomainSpec S109 = new PxDomainSpec(
            "px-tech-dm_sprite_109", "天压热域·Skyhowl Flame Field", 527, true, 14,
            PxRimStyle.Spike, PxMotifStyle.Vortex, PxWeather.Embers | PxWeather.Ripples | PxWeather.Tide, PxGroundStyle.Soil,
            null, Emblem_S109, 0);

        private static readonly string[] Emblem_S110 = { "....A....", ".A..B..A.", "..ABABA..", ".ABCBCBA.", "AABCCCBA.", ".ABCBCBA.", "..ABABA..", ".A..B..A.", "....A....", ".........", "444444444" };
        public static readonly PxDomainSpec S110 = new PxDomainSpec(
            "px-tech-dm_sprite_110", "悬日灼域·Blazing Sun Field", 530, true, 14,
            PxRimStyle.GoldRay, PxMotifStyle.Star, PxWeather.Embers | PxWeather.TopFlash | PxWeather.ChaseArcs, PxGroundStyle.GoldDust,
            null, Emblem_S110, 9);

        private static readonly string[] Emblem_S111 = { ".....AA..", "....ABBA.", "...AB.CB.", "..AB.CBA.", ".AB.CBA..", ".AB.CBA..", "AB.CBA...", "AB.CB....", "A..BB....", "...4.....", "........." };
        public static readonly PxDomainSpec S111 = new PxDomainSpec(
            "px-tech-dm_sprite_111", "绒光护域·Fledgling Feather Field", 533, true, 14,
            PxRimStyle.Feather, PxMotifStyle.Feathers, PxWeather.Embers | PxWeather.FeatherDrift, PxGroundStyle.Soil,
            null, Emblem_S111, 10);

        private static readonly string[] Emblem_S112 = { "....AAA..", "..AABBA..", ".AABCCBA.", "AABCCDBA.", "ABBCCDBA.", ".ABCCBA..", "..ABBA...", "...AA....", "....A....", ".........", "..44444.." };
        public static readonly PxDomainSpec S112 = new PxDomainSpec(
            "px-tech-dm_sprite_112", "短羽振域·First Flap Field", 536, true, 14,
            PxRimStyle.Feather, PxMotifStyle.Feathers, PxWeather.FeatherDrift | PxWeather.Wind, PxGroundStyle.Soil,
            null, Emblem_S112, 1);

        private static readonly string[] Emblem_S113 = { ".....AA..", "....ABBA.", "...AB.CB.", "..AB.CBA.", ".AB.CBA..", ".AB.CBA..", "AB.CBA...", "AB.CB....", "A..BB....", "...4.....", "........." };
        public static readonly PxDomainSpec S113 = new PxDomainSpec(
            "px-tech-dm_sprite_113", "赤羽贴臂域·Scarlet Plumes Field", 539, true, 14,
            PxRimStyle.Feather, PxMotifStyle.Feathers, PxWeather.Embers | PxWeather.FeatherDrift | PxWeather.ChaseArcs, PxGroundStyle.Soil,
            null, Emblem_S113, 6);

        private static readonly string[] Emblem_S114 = { "....AAA..", "..AABBA..", ".AABCCBA.", "AABCCDBA.", "ABBCCDBA.", ".ABCCBA..", "..ABBA...", "...AA....", "....A....", ".........", "..44444.." };
        public static readonly PxDomainSpec S114 = new PxDomainSpec(
            "px-tech-dm_sprite_114", "滑翔火翼域·Flame Wings Field", 542, true, 14,
            PxRimStyle.Feather, PxMotifStyle.Feathers, PxWeather.FeatherDrift | PxWeather.Embers | PxWeather.Wind, PxGroundStyle.Soil,
            null, Emblem_S114, 3);

        private static readonly string[] Emblem_S115 = { "A.......A", "AA.....AA", "ABA...ABA", "ABBA.ABBA", ".ABCCBA..", "..ABCDA..", ".ABCDCBA.", "..ABABA..", "...A.A...", "..A...A..", ".4.....4." };
        public static readonly PxDomainSpec S115 = new PxDomainSpec(
            "px-tech-dm_sprite_115", "清啸压气域·Phoenix Cry Field", 545, true, 14,
            PxRimStyle.Feather, PxMotifStyle.Feathers, PxWeather.Ripples | PxWeather.Bow | PxWeather.Embers, PxGroundStyle.GoldDust,
            null, Emblem_S115, 9);

        private static readonly string[] Emblem_S116 = { "A.......A", "AA.....AA", "ABA...ABA", "ABBA.ABBA", ".ABCCBA..", "..ABCDA..", ".ABCDCBA.", "..ABABA..", "...A.A...", "..A...A..", ".4.....4." };
        public static readonly PxDomainSpec S116 = new PxDomainSpec(
            "px-tech-dm_sprite_116", "凤羽垂天域·Phoenix Descends Field", 548, true, 14,
            PxRimStyle.Feather, PxMotifStyle.Feathers, PxWeather.FeatherDrift | PxWeather.Embers | PxWeather.Bow, PxGroundStyle.Scorch,
            null, Emblem_S116, 3);

        private static readonly string[] Emblem_S117 = { "....A....", ".A..B..A.", "..ABABA..", ".ABCBCBA.", "AABCCCBA.", ".ABCBCBA.", "..ABABA..", ".A..B..A.", "....A....", ".........", "444444444" };
        public static readonly PxDomainSpec S117 = new PxDomainSpec(
            "px-tech-dm_sprite_117", "热涡灼域·Zenith Blaze Field", 551, true, 14,
            PxRimStyle.Wheel, PxMotifStyle.Vortex, PxWeather.Spiral | PxWeather.Embers, PxGroundStyle.Scorch,
            null, Emblem_S117, 0);

        private static readonly string[] Emblem_S118 = { ".AAAAAAA.", "ABBBBBBBA", "AB45654BA", "ABBBBBBBA", "AB45A54BA", "ABBBBBBBA", "AB45654BA", "ABBBBBBBA", ".4444444.", "..4...4..", ".4444444." };
        public static readonly PxDomainSpec S118 = new PxDomainSpec(
            "px-tech-dm_sprite_118", "赤鳞护体域·Dragon Scales Field", 554, true, 14,
            PxRimStyle.Rib, PxMotifStyle.Scales, PxWeather.Embers | PxWeather.Hidden, PxGroundStyle.Crack,
            null, Emblem_S118, 6);

        private static readonly string[] Emblem_S119 = { "A......A.", "AB....ABA", "ABA..ABBA", "ABBAABCA.", ".ABBCDBA.", "..ABCDA..", ".AABCDA..", "ABA.ABA..", "A....A...", "....4....", "...444..." };
        public static readonly PxDomainSpec S119 = new PxDomainSpec(
            "px-tech-dm_sprite_119", "滚烫雾池域·Dragon Breath Field", 557, true, 14,
            PxRimStyle.Wave, PxMotifStyle.Scales, PxWeather.Embers | PxWeather.Tide | PxWeather.Hidden, PxGroundStyle.Crack,
            null, Emblem_S119, 5);

        private static readonly string[] Emblem_S120 = { "A......A.", "AB....ABA", "ABA..ABBA", "ABBAABCA.", ".ABBCDBA.", "..ABCDA..", ".AABCDA..", "ABA.ABA..", "A....A...", "....4....", "...444..." };
        public static readonly PxDomainSpec S120 = new PxDomainSpec(
            "px-tech-dm_sprite_120", "骨鸣压域·Dragon Croon Field", 560, true, 14,
            PxRimStyle.Bell, PxMotifStyle.Scales, PxWeather.Ripples | PxWeather.Embers, PxGroundStyle.Crack,
            null, Emblem_S120, 7);
    }
}
