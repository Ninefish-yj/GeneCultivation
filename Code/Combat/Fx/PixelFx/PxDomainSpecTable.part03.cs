// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。


namespace Code.Combat.Fx.PixelFx
{
    /// <summary>领域规格表（第 3 批，55 条，生成产物勿手改）。</summary>
    internal static partial class PxDomainSpecTable
    {
        private static readonly string[] Emblem_S121 = { "A......A.", "AB....ABA", "ABA..ABBA", "ABBAABCA.", ".ABBCDBA.", "..ABCDA..", ".AABCDA..", "ABA.ABA..", "A....A...", "....4....", "...444..." };
        public static readonly PxDomainSpec S121 = new PxDomainSpec(
            "px-tech-dm_sprite_121", "逆鳞灼域·Dragon Wrath Field", 563, true, 14,
            PxRimStyle.Spike, PxMotifStyle.Scales, PxWeather.Embers | PxWeather.Tide | PxWeather.Ripples, PxGroundStyle.Crack,
            null, Emblem_S121, 6);

        private static readonly string[] Emblem_S122 = { "A......A.", "AB....ABA", "ABA..ABBA", "ABBAABCA.", ".ABBCDBA.", "..ABCDA..", ".AABCDA..", "ABA.ABA..", "A....A...", "....4....", "...444..." };
        public static readonly PxDomainSpec S122 = new PxDomainSpec(
            "px-tech-dm_sprite_122", "龙影焦域·Dragon Descent Field", 566, true, 14,
            PxRimStyle.Spike, PxMotifStyle.Scales, PxWeather.Embers | PxWeather.SkyRain | PxWeather.Tide, PxGroundStyle.Crack,
            null, Emblem_S122, 0);

        private static readonly string[] Emblem_S126 = { "....A....", "....A....", "...ABA...", "...ABA...", "..ABCBA..", "..ABCBA..", ".ABCDCBA.", ".ABCDCBA.", ".ABCDCBA.", "..ABABA..", "...AAA..." };
        public static readonly PxDomainSpec S126 = new PxDomainSpec(
            "px-tech-dm_sprite_126", "先天炉息域·Flame Embryo Field", 578, true, 14,
            PxRimStyle.Petal, PxMotifStyle.Lotus, PxWeather.Heart | PxWeather.Embers, PxGroundStyle.Soil,
            null, Emblem_S126, 1);

        private static readonly string[] Emblem_S127 = { "....A....", "....A....", "....B....", ".A..B..A.", "..ABABA..", "AABCCCBAA", "..ABABA..", ".A..B..A.", "....B....", "....A....", "....A...." };
        public static readonly PxDomainSpec S127 = new PxDomainSpec(
            "px-tech-dm_sprite_127", "金核火域·First Flame Field", 581, true, 14,
            PxRimStyle.Petal, PxMotifStyle.Star, PxWeather.Embers | PxWeather.Heart, PxGroundStyle.GoldDust,
            null, Emblem_S127, 9);

        private static readonly string[] Emblem_S128 = { "....A....", "...ABA...", "..ABCBA..", "..ABCBA..", ".ABCDCBA.", ".ABCDCBA.", "ABCDDCBAA", "ABCDCDBA.", ".ABCCBA..", ".AABA.A..", "..A......" };
        public static readonly PxDomainSpec S128 = new PxDomainSpec(
            "px-tech-dm_sprite_128", "檐上烧域·Roof Blaze Field", 584, true, 14,
            PxRimStyle.Spike, PxMotifStyle.Star, PxWeather.Embers | PxWeather.SkyRain | PxWeather.ChaseArcs, PxGroundStyle.Scorch,
            null, Emblem_S128, 0);

        private static readonly string[] Emblem_S129 = { ".........", "..AA..AA.", ".ABBA.AB.", "ABCCBABC.", "ABBBCBBB.", ".ABBAAB..", "..AA.AA..", ".........", ".AA..AA..", "AABBAABB.", ".ABBAAB.." };
        public static readonly PxDomainSpec S129 = new PxDomainSpec(
            "px-tech-dm_sprite_129", "奔流火河域·River of Flame Field", 587, true, 14,
            PxRimStyle.Wave, PxMotifStyle.Wave, PxWeather.Tide | PxWeather.Embers | PxWeather.Inward, PxGroundStyle.GoldDust,
            null, Emblem_S129, 9);

        private static readonly string[] Emblem_S130 = { "....A....", ".A..B..A.", "..ABABA..", ".ABCBCBA.", "AABCCCBA.", ".ABCBCBA.", "..ABABA..", ".A..B..A.", "....A....", ".........", "444444444" };
        public static readonly PxDomainSpec S130 = new PxDomainSpec(
            "px-tech-dm_sprite_130", "火日环域·Wheel of Flame Field", 590, true, 14,
            PxRimStyle.Wheel, PxMotifStyle.Wheel, PxWeather.WheelSpin | PxWeather.Embers | PxWeather.ChaseArcs, PxGroundStyle.GoldDust,
            null, Emblem_S130, 9);

        private static readonly string[] Emblem_S133 = { "....A....", "....B....", "...BCB...", "..ABCDA..", "ABCDDCBAA", "..ABCDA..", "...BCB...", "....B....", "....A....", ".........", "444444444" };
        public static readonly PxDomainSpec S133 = new PxDomainSpec(
            "px-tech-dm_sprite_133", "四方归火域·Myriad Flames Return Field", 599, true, 14,
            PxRimStyle.GoldRay, PxMotifStyle.Star, PxWeather.Inward | PxWeather.LightRain | PxWeather.ChaseArcs | PxWeather.Embers, PxGroundStyle.GoldDust,
            null, Emblem_S133, 9);

        private static readonly string[] Emblem_S136 = { "A...A...A", "AB.A.A.BA", "ABABABABA", "ABBBBBBBA", "ABCDCDCBA", "ABBBBBBBA", "444444444", ".4444444.", "..44444..", ".........", "444444444" };
        public static readonly PxDomainSpec S136 = new PxDomainSpec(
            "px-tech-dm_sprite_136", "万火朝宗域·Fire Lord Sovereign Field", 608, true, 14,
            PxRimStyle.GoldRay, PxMotifStyle.Throne, PxWeather.ChaseArcs | PxWeather.Bow | PxWeather.Inward | PxWeather.Embers, PxGroundStyle.GoldDust,
            null, Emblem_S136, 10);

        private static readonly string[] Emblem_S137 = { "....5....", "...565...", "..56765..", ".5678B76.", ".567BCB6.", ".567BCB6.", ".5678B76.", "..567665.", "..566665.", "...565...", "....5...." };
        public static readonly PxDomainSpec S137 = new PxDomainSpec(
            "px-tech-dm_sprite_137", "凝露·Dew Bead", 701, true, 14,
            PxRimStyle.Ring, PxMotifStyle.Rings, PxWeather.Ripples | PxWeather.Inward, PxGroundStyle.Water,
            null, Emblem_S137, 14);

        private static readonly string[] Emblem_S138 = { "5...5...5", "55..5..55", ".55.6.55.", "..56765..", "...575...", "...5B5...", "..56765..", "..56665..", ".55.6.55.", ".5....5..", "5......5." };
        public static readonly PxDomainSpec S138 = new PxDomainSpec(
            "px-tech-dm_sprite_138", "聚流·Gathering Stream", 702, true, 14,
            PxRimStyle.Wave, PxMotifStyle.Wave, PxWeather.Tide | PxWeather.Ripples, PxGroundStyle.Water,
            null, Emblem_S138, 15);

        private static readonly string[] Emblem_S139 = { ".5555555.", ".5.....5.", ".5.666.5.", ".5.6..5..", ".5.6.666.", ".5.6.6...", ".5.6.666.", ".5.6..5..", ".5.666.5.", ".5.....5.", ".5555555." };
        public static readonly PxDomainSpec S139 = new PxDomainSpec(
            "px-tech-dm_sprite_139", "蚀流·Seeping Flow", 703, true, 14,
            PxRimStyle.Slash, PxMotifStyle.Meander, PxWeather.Wind | PxWeather.Ripples, PxGroundStyle.Crack,
            null, Emblem_S139, 16);

        private static readonly string[] Emblem_S140 = { "....5....", "....5....", "....5....", ".555B555.", "567BBB765", ".555B555.", "....5....", "....5....", "....5....", ".........", "........." };
        public static readonly PxDomainSpec S140 = new PxDomainSpec(
            "px-tech-dm_sprite_140", "一线潜流·Undertow Line", 704, true, 14,
            PxRimStyle.Slash, PxMotifStyle.Vortex, PxWeather.Spiral | PxWeather.ChaseArcs, PxGroundStyle.Water,
            null, Emblem_S140, 17);

        private static readonly string[] Emblem_S141 = { ".........", ".5555555.", "566666665", ".5555555.", ".6666666.", "677777776", ".5555555.", ".6666666.", ".7777777.", ".........", "........." };
        public static readonly PxDomainSpec S141 = new PxDomainSpec(
            "px-tech-dm_sprite_141", "漫潮·Spreading Tide", 705, true, 14,
            PxRimStyle.Triple, PxMotifStyle.Wave, PxWeather.Tide | PxWeather.Ripples | PxWeather.Inward, PxGroundStyle.Water,
            null, Emblem_S141, 18);

        private static readonly string[] Emblem_S142 = { "..55555..", ".5666665.", ".56...65.", ".56.7.65.", "..56B65..", "..56765..", ".56.7.65.", ".56...65.", ".5666665.", "..55555..", "........." };
        public static readonly PxDomainSpec S142 = new PxDomainSpec(
            "px-tech-dm_sprite_142", "沉渊·Sunken Abyss", 706, true, 14,
            PxRimStyle.Ring, PxMotifStyle.Vortex, PxWeather.Inward | PxWeather.Vortex | PxWeather.Spiral, PxGroundStyle.Water,
            null, Emblem_S142, 19);

        private static readonly string[] Emblem_S143 = { ".5.5.5.5.", ".5.5.5.5.", ".5.5.5.5.", ".5.5.5.5.", ".5.5.5.5.", ".5.5.5.5.", "..5.5.5..", ".5566665.", "567777765", ".5555555.", "........." };
        public static readonly PxDomainSpec S143 = new PxDomainSpec(
            "px-tech-dm_sprite_143", "倾潮·Skyfall Tide", 707, true, 14,
            PxRimStyle.Spike, PxMotifStyle.Rain, PxWeather.SkyRain | PxWeather.Tide, PxGroundStyle.Water,
            null, Emblem_S143, 20);

        private static readonly string[] Emblem_S144 = { "......55.", ".....565.", "....5675.", "...5675..", ".556675..", "567665...", ".55555...", "....5....", "...5.....", "..5......", "........." };
        public static readonly PxDomainSpec S144 = new PxDomainSpec(
            "px-tech-dm_sprite_144", "回澜·Returning Wave", 708, true, 14,
            PxRimStyle.Petal, PxMotifStyle.Wheel, PxWeather.Spiral | PxWeather.Tide | PxWeather.ChaseArcs, PxGroundStyle.Water,
            null, Emblem_S144, 21);

        private static readonly string[] Emblem_S145 = { "..55555..", ".5666665.", "567...765", "56.....65", "56.7B7.65", "56.....65", "567...765", ".5666665.", "..55555..", ".........", "........." };
        public static readonly PxDomainSpec S145 = new PxDomainSpec(
            "px-tech-dm_sprite_145", "归墟·Return to the Deep", 709, true, 14,
            PxRimStyle.Petal, PxMotifStyle.Lotus, PxWeather.Vortex | PxWeather.Inward | PxWeather.Ripples, PxGroundStyle.Water,
            null, Emblem_S145, 22);

        private static readonly string[] Emblem_S146 = { "....6....", "...6B6...", "..6B6B6..", ".6B6...6.", "..6B6B6..", "...6B6...", "....6....", ".........", ".........", ".........", "........." };
        public static readonly PxDomainSpec S146 = new PxDomainSpec(
            "px-tech-dm_sprite_146", "万水朝宗·Water Lord Sovereign Field", 801, true, 14,
            PxRimStyle.GoldRay, PxMotifStyle.Throne, PxWeather.Bow | PxWeather.Inward | PxWeather.Tide, PxGroundStyle.Water,
            null, Emblem_S146, 22);

        private static readonly string[] Emblem_S147 = { "....6....", "....6....", "...6.6...", "....6....", "...6.6...", "....6....", "....6....", "..66666..", ".........", ".........", "........." };
        public static readonly PxDomainSpec S147 = new PxDomainSpec(
            "px-tech-dm_sprite_147", "泌泉·Seeping Spring", 802, true, 14,
            PxRimStyle.Ring, PxMotifStyle.Rings, PxWeather.Ripples | PxWeather.Inward, PxGroundStyle.Water,
            null, Emblem_S147, 14);

        private static readonly string[] Emblem_S148 = { "55555....", "5....5...", "5.666.5..", "5.6...5..", "5.666.5..", "5....5...", "55555....", ".........", ".........", ".........", "........." };
        public static readonly PxDomainSpec S148 = new PxDomainSpec(
            "px-tech-dm_sprite_148", "细涧·Thin Runnel", 803, true, 14,
            PxRimStyle.Wave, PxMotifStyle.Meander, PxWeather.Tide | PxWeather.ChaseArcs, PxGroundStyle.Water,
            null, Emblem_S148, 15);

        private static readonly string[] Emblem_S149 = { ".........", "..55555..", ".56...65.", ".5.666.5.", ".5.6.6.5.", ".5.666.5.", ".5...6.5.", "..55555..", ".........", ".........", "........." };
        public static readonly PxDomainSpec S149 = new PxDomainSpec(
            "px-tech-dm_sprite_149", "沉潭·Deep Basin", 804, true, 14,
            PxRimStyle.Ring, PxMotifStyle.Vortex, PxWeather.Inward | PxWeather.Vortex | PxWeather.Spiral, PxGroundStyle.Water,
            null, Emblem_S149, 16);

        private static readonly string[] Emblem_S150 = { ".........", ".5.6.6.5.", "5.6...6.5", ".6.6.6.6.", "5...6...5", ".6.6.6.6.", "5.6...6.5", ".5.6.6.5.", ".........", ".........", "........." };
        public static readonly PxDomainSpec S150 = new PxDomainSpec(
            "px-tech-dm_sprite_150", "暗涌·Undercurrent Field", 805, true, 14,
            PxRimStyle.Wave, PxMotifStyle.Vortex, PxWeather.Spiral | PxWeather.ChaseArcs, PxGroundStyle.Water,
            null, Emblem_S150, 17);

        private static readonly string[] Emblem_S151 = { "......6..", ".....66..", "....666..", "..66666..", ".666666..", "6666666..", "5555555..", ".........", ".........", ".........", "........." };
        public static readonly PxDomainSpec S151 = new PxDomainSpec(
            "px-tech-dm_sprite_151", "江潮·River Tide Field", 806, true, 14,
            PxRimStyle.Triple, PxMotifStyle.Wave, PxWeather.Tide | PxWeather.Ripples | PxWeather.Inward, PxGroundStyle.Water,
            null, Emblem_S151, 18);

        private static readonly string[] Emblem_S152 = { ".........", "5..5..5..", "555555555", "..5..5...", "555555555", "..5..5...", "555555555", ".........", ".........", ".........", "........." };
        public static readonly PxDomainSpec S152 = new PxDomainSpec(
            "px-tech-dm_sprite_152", "沧海·Boundless Sea Field", 807, true, 14,
            PxRimStyle.Wave, PxMotifStyle.Strata, PxWeather.Tide | PxWeather.Ripples, PxGroundStyle.Water,
            null, Emblem_S152, 20);

        private static readonly string[] Emblem_S153 = { "....8A...", "AAA679AB.", ".7DB57.7.", ".66BDA58A", "6655DA95.", ".55798958", "66ACC5B69", "A9C9CAA69", ".7DB5758.", "AAA679AB.", "....8A..." };
        public static readonly PxDomainSpec S153 = new PxDomainSpec(
            "px-tech-dm_sprite_153", "露珠·露珠域·Dewdrop Field", 1053, true, 14,
            PxRimStyle.Wheel, PxMotifStyle.Voids, PxWeather.Spiral | PxWeather.ChaseArcs, PxGroundStyle.Water,
            null, Emblem_S153, 14);

        private static readonly string[] Emblem_S154 = { "..BBB....", ".996.79BC", "B67C6CD8A", "A9C98CB79", "6BCDD56D8", "D6A8AC685", "..C9BDBB7", "9976BDB7.", ".8888D..8", ".996.79BC", "D.A.9...." };
        public static readonly PxDomainSpec S154 = new PxDomainSpec(
            "px-tech-dm_sprite_154", "苔痕·苔痕域·Moss Trace Field", 1054, true, 14,
            PxRimStyle.GoldRay, PxMotifStyle.Throne, PxWeather.SkyRain | PxWeather.Tide, PxGroundStyle.Crack,
            null, Emblem_S154, 14);

        private static readonly string[] Emblem_S155 = { "...9.....", "C.8.7.8A.", "9..57858.", "8DA8C5758", ".6ACCADC.", "6769A8DC.", ".5559CA6.", "88CDA9D8A", ".8D6CB.7A", "C.8.7.8A.", "...8AB..." };
        public static readonly PxDomainSpec S155 = new PxDomainSpec(
            "px-tech-dm_sprite_155", "檐滴·檐滴域·Eave Drip Field", 1055, true, 14,
            PxRimStyle.Wave, PxMotifStyle.Lotus, PxWeather.Tide | PxWeather.ChaseArcs, PxGroundStyle.Water,
            null, Emblem_S155, 14);

        private static readonly string[] Emblem_S156 = { ".BC.9ACCD", "..7...7AC", "..678D69B", "676666C.7", ".B8BC5BB7", "88BABDB68", "A86A7BAB.", "787B9C696", "899D679AB", "..7...7AC", "...AB..BD" };
        public static readonly PxDomainSpec S156 = new PxDomainSpec(
            "px-tech-dm_sprite_156", "水洼·水洼域·Puddle Field", 1056, true, 14,
            PxRimStyle.Rib, PxMotifStyle.Scales, PxWeather.Column | PxWeather.Ripples, PxGroundStyle.Water,
            null, Emblem_S156, 14);

        private static readonly string[] Emblem_S157 = { ".B...8B..", "..7.7969.", "......79.", "..D5B99.7", ".65AB99..", "..8BB99.6", "9D976BA69", "67B9889..", "995B.586.", "..7.7969.", "......AB." };
        public static readonly PxDomainSpec S157 = new PxDomainSpec(
            "px-tech-dm_sprite_157", "井水·井水域·Well Water Field", 1057, true, 14,
            PxRimStyle.Ring, PxMotifStyle.Gold, PxWeather.Spiral | PxWeather.Ripples, PxGroundStyle.Water,
            null, Emblem_S157, 14);

        private static readonly string[] Emblem_S158 = { ".CCB...B.", "AA6..7.9B", "BA5B.58AB", "A5AC5B586", "..C9BD686", "..CCCD6D.", "77BCCA9.7", ".7666BA.7", "AA98DB69.", "AA6..7.9B", "DC...8BCD" };
        public static readonly PxDomainSpec S158 = new PxDomainSpec(
            "px-tech-dm_sprite_158", "泡影·泡影域·Bubble Shade Field", 1058, true, 14,
            PxRimStyle.Triple, PxMotifStyle.Throne, PxWeather.TopFlash | PxWeather.SkyRain, PxGroundStyle.Water,
            null, Emblem_S158, 14);

        private static readonly string[] Emblem_S159 = { "DC.9AB...", ".9..6..8.", "999DB.9A.", "887B9CB7.", ".5A8A9D7A", "5B8DC9D79", "6BC9B995.", ".6BD56C..", "BA56785.8", ".9..6..8.", ".BC...CC." };
        public static readonly PxDomainSpec S159 = new PxDomainSpec(
            "px-tech-dm_sprite_159", "雨丝·雨丝域·Drizzle Field", 1059, true, 14,
            PxRimStyle.Ash, PxMotifStyle.Strata, PxWeather.ChaseArcs, PxGroundStyle.Water,
            null, Emblem_S159, 14);

        private static readonly string[] Emblem_S160 = { "...8.9...", "C......8B", ".8D6C6...", "7D5AD575.", "..87ADB6.", "7CD656CC7", ".655988..", ".66BDA5D8", "...5C6D8A", "C......8B", "...9.9..." };
        public static readonly PxDomainSpec S160 = new PxDomainSpec(
            "px-tech-dm_sprite_160", "砚池·砚池域·Inkstone Pool Field", 1060, true, 14,
            PxRimStyle.Pillar8, PxMotifStyle.Feathers, PxWeather.Pillars4 | PxWeather.Tide, PxGroundStyle.Crack,
            null, Emblem_S160, 14);

        private static readonly string[] Emblem_S161 = { "....9....", "....69A..", ".788DB..8", ".7B988DD.", ".55598859", "9D975AA6D", "..8B88859", "A5A8C575.", "..6C6C...", "....69A..", "..BB....." };
        public static readonly PxDomainSpec S161 = new PxDomainSpec(
            "px-tech-dm_sprite_161", "汗珠·汗珠域·Sweat Bead Field", 1061, true, 14,
            PxRimStyle.Wheel, PxMotifStyle.Gold, PxWeather.TopFlash | PxWeather.SkyRain, PxGroundStyle.Water,
            null, Emblem_S161, 14);

        private static readonly string[] Emblem_S162 = { ".........", ".....79.A", "A6..57D..", "..98CAA..", "..CD9C5D.", ".558668..", ".5A8678.7", "9555B9969", ".......7.", ".....79.A", "....8A..." };
        public static readonly PxDomainSpec S162 = new PxDomainSpec(
            "px-tech-dm_sprite_162", "泪痕·泪痕域·Tear Stain Field", 1062, true, 14,
            PxRimStyle.GoldRay, PxMotifStyle.Vortex, PxWeather.ChaseArcs, PxGroundStyle.Water,
            null, Emblem_S162, 14);

        private static readonly string[] Emblem_S163 = { "...A.9BC.", "AAAA5.7..", "8.7C6C5.8", "95556B58A", "AD9B88CC8", "D6A96A5D7", "98BCC56D.", "7DACADB7.", "..67D68A.", "AAAA5.7..", "..A.9...." };
        public static readonly PxDomainSpec S163 = new PxDomainSpec(
            "px-tech-dm_sprite_163", "泥浆·泥浆域·Mud Slurry Field", 1063, true, 14,
            PxRimStyle.Wave, PxMotifStyle.Gold, PxWeather.Tide | PxWeather.Inward, PxGroundStyle.Soil,
            null, Emblem_S163, 14);

        private static readonly string[] Emblem_S164 = { "...8A.A..", ".99A9A6..", "...5786..", "78CDADB79", "A86A7BAB.", "676A77C75", "8CD9BD68A", "6.DA98D8A", "8..57D7.9", ".99A9A6..", "...8AB..." };
        public static readonly PxDomainSpec S164 = new PxDomainSpec(
            "px-tech-dm_sprite_164", "雾纱·雾纱域·Mist Veil Field", 1064, true, 14,
            PxRimStyle.Rib, PxMotifStyle.Crater, PxWeather.Hidden | PxWeather.Inward, PxGroundStyle.Water,
            null, Emblem_S164, 14);

        private static readonly string[] Emblem_S165 = { "..A....BD", "C.8958...", "..678D7.9", "..9C56758", "9DD9778.7", "88BB7BAB.", "77659C5D8", "..988C696", "9.7CB.69B", "C.8958...", "...AB.A.." };
        public static readonly PxDomainSpec S165 = new PxDomainSpec(
            "px-tech-dm_sprite_165", "洗尘·洗尘域·Dust Wash Field", 1065, true, 14,
            PxRimStyle.Bell, PxMotifStyle.Strata, PxWeather.Column | PxWeather.Ripples, PxGroundStyle.Water,
            null, Emblem_S165, 14);

        private static readonly string[] Emblem_S166 = { "....8A...", "..8996...", "AA988886.", ".66B98DD8", "98B86B58A", "986C87858", "6B8B8C586", "..D56679A", "A6..575..", "..8996...", ".CCBBBB.." };
        public static readonly PxDomainSpec S166 = new PxDomainSpec(
            "px-tech-dm_sprite_166", "壶汽·壶汽域·Kettle Steam Field", 1066, true, 14,
            PxRimStyle.Triple, PxMotifStyle.Crater, PxWeather.Spiral | PxWeather.Ripples, PxGroundStyle.Water,
            null, Emblem_S166, 14);

        private static readonly string[] Emblem_S167 = { "D.AAB....", "..795....", "895B.5969", "99C9CAA.7", "9D9767C76", "..CD8B585", ".5A86B5D.", "..9C5BA.7", "B6778D.7.", "..795....", ".B...8C.." };
        public static readonly PxDomainSpec S167 = new PxDomainSpec(
            "px-tech-dm_sprite_167", "茶沫·茶沫域·Tea Froth Field", 1067, true, 14,
            PxRimStyle.Ash, PxMotifStyle.Glyphs, PxWeather.ChaseArcs | PxWeather.Spiral, PxGroundStyle.Water,
            null, Emblem_S167, 14);

        private static readonly string[] Emblem_S168 = { "...9.....", "BB688AAB.", ".78DB..7.", "8DA88C696", "8765DA959", "5B8698DC.", "..CDDAD7A", "A9C9C5C..", ".7D6CB..8", "BB688AAB.", "..B......" };
        public static readonly PxDomainSpec S168 = new PxDomainSpec(
            "px-tech-dm_sprite_168", "溪石·溪石域·Stream Stone Field", 1068, true, 14,
            PxRimStyle.Pillar8, PxMotifStyle.Vortex, PxWeather.Column | PxWeather.Ripples, PxGroundStyle.Water,
            null, Emblem_S168, 14);

        private static readonly string[] Emblem_S169 = { "..B.9AC..", ".9.8D89BC", "B6.5C6.7A", "6766BDB7.", "8CDDD56D.", "6CD79CB68", "ADD9B9DC8", "9976B9DD8", ".78D67969", ".9.8D89BC", "D..8.9..." };
        public static readonly PxDomainSpec S169 = new PxDomainSpec(
            "px-tech-dm_sprite_169", "湿烟·湿烟域·Damp Smoke Field", 1069, true, 14,
            PxRimStyle.Wheel, PxMotifStyle.Feathers, PxWeather.Ripples, PxGroundStyle.Water,
            null, Emblem_S169, 14);

        private static readonly string[] Emblem_S170 = { ".....8BCD", "C..7868A.", "9.77DBD8.", "..D56675.", "77BCCADC8", "8D98A89.6", "986598C76", "88CDAD65.", ".8DB.58AB", "C..7868A.", "..AA....." };
        public static readonly PxDomainSpec S170 = new PxDomainSpec(
            "px-tech-dm_sprite_170", "水纹·水纹域·Ripple Mark Field", 1070, true, 14,
            PxRimStyle.GoldRay, PxMotifStyle.Slash, PxWeather.ChaseArcs | PxWeather.Tide, PxGroundStyle.Water,
            null, Emblem_S170, 14);

        private static readonly string[] Emblem_S171 = { "..BB.....", "...7D.7AC", "....5758A", "A5ACA9DD.", "7C9BC5BB.", ".559AC6D.", "7C9B88CC.", "787B98969", ".888DB6..", "...7D.7AC", "....8A..." };
        public static readonly PxDomainSpec S171 = new PxDomainSpec(
            "px-tech-dm_sprite_171", "浅溪·浅溪域·Shallow Brook Field", 1071, true, 14,
            PxRimStyle.Petal, PxMotifStyle.Star, PxWeather.SkyRain | PxWeather.Tide, PxGroundStyle.Water,
            null, Emblem_S171, 15);

        private static readonly string[] Emblem_S172 = { ".B.9AB...", "...78A69.", "..6C6C69.", "887BDAA..", "776AB99.7", "D6AAB9D79", "66A867C7A", "67B98CB7.", "89567858.", "...78A69.", "....9..B." };
        public static readonly PxDomainSpec S172 = new PxDomainSpec(
            "px-tech-dm_sprite_172", "绕石·浅溪域·Eddy Stone Field", 1072, true, 14,
            PxRimStyle.Crack, PxMotifStyle.Voids, PxWeather.Ripples | PxWeather.ChaseArcs, PxGroundStyle.Water,
            null, Emblem_S172, 15);

        private static readonly string[] Emblem_S173 = { ".BC..8...", "BBA6.7.9B", "BA9D6779B", "6.DA9C69A", "6BC9BD68A", "565BBDBB6", ".BCDD5BB7", ".76666C79", "999DB5D.8", "BBA6.7.9B", "DCC.9AABD" };
        public static readonly PxDomainSpec S173 = new PxDomainSpec(
            "px-tech-dm_sprite_173", "细雨·细雨域·Fine Rain Field", 1073, true, 14,
            PxRimStyle.GoldRay, PxMotifStyle.Star, PxWeather.TriArcs | PxWeather.Tide, PxGroundStyle.Water,
            null, Emblem_S173, 15);

        private static readonly string[] Emblem_S174 = { ".C..8....", ".9967..8.", "99567D8A.", ".6B9C5C79", "66A8A9D76", "77BCC995D", ".55ABDB6.", ".6BD5B586", "AA5B5C.7A", ".9967..8.", ".B.9A.BC." };
        public static readonly PxDomainSpec S174 = new PxDomainSpec(
            "px-tech-dm_sprite_174", "檐帘·细雨域·Eave Curtain Field", 1074, true, 14,
            PxRimStyle.Spike, PxMotifStyle.Lotus, PxWeather.Ripples | PxWeather.Inward | PxWeather.Tide, PxGroundStyle.Water,
            null, Emblem_S174, 15);

        private static readonly string[] Emblem_S175 = { "DCCBBBCCD", "C.8....8B", ".888889AB", "A97666758", ".B87ADB69", "986DCD689", "A8659CAB.", ".66BD579A", "BA98889AB", "C.8....8B", "..BBBBCCD" };
        public static readonly PxDomainSpec S175 = new PxDomainSpec(
            "px-tech-dm_sprite_175", "古井·古井域·Old Well Field", 1075, true, 14,
            PxRimStyle.Bell, PxMotifStyle.Scales, PxWeather.ChaseArcs | PxWeather.Spiral, PxGroundStyle.Water,
            null, Emblem_S175, 15);

        private static readonly string[] Emblem_S176 = { "...A.9B..", "..8.79A..", ".7DB.5..8", "9555B9DD8", ".6559885.", "..C65A5D7", "9D9B8CA69", "A5A8CAA.7", "..67D686.", "..8.79A..", ".....8..." };
        public static readonly PxDomainSpec S176 = new PxDomainSpec(
            "px-tech-dm_sprite_176", "辘轳·古井域·Windlass Field", 1076, true, 14,
            PxRimStyle.Ring, PxMotifStyle.Lotus, PxWeather.ChaseArcs, PxGroundStyle.Water,
            null, Emblem_S176, 15);

        private static readonly string[] Emblem_S177 = { "...8A.AB.", "..7..79.A", "A67CB....", "78CD5BA.7", ".BCD9C5D8", "DB8756C75", "87B86BAB7", "9555BDB..", "...57D79.", "..7..79.A", "..A......" };
        public static readonly PxDomainSpec S177 = new PxDomainSpec(
            "px-tech-dm_sprite_177", "荷塘·荷塘域·Lotus Pond Field", 1077, true, 14,
            PxRimStyle.Slash, PxMotifStyle.Feathers, PxWeather.Ripples | PxWeather.Inward, PxGroundStyle.Water,
            null, Emblem_S177, 15);

        private static readonly string[] Emblem_S178 = { ".........", "BB6.6.8..", "8..5C6D.8", "..9CAD696", ".5AC88CC.", "6CD86AAB.", "7CDDDA95.", "8DACA9DD8", "..6CB.6.9", "BB6.6.8..", "...8.9..." };
        public static readonly PxDomainSpec S178 = new PxDomainSpec(
            "px-tech-dm_sprite_178", "浮萍·荷塘域·Duckweed Field", 1078, true, 14,
            PxRimStyle.Pillar8, PxMotifStyle.Gold, PxWeather.Tide | PxWeather.Ripples, PxGroundStyle.Water,
            null, Emblem_S178, 15);

        private static readonly string[] Emblem_S179 = { "....8A...", ".9....7.A", "..67DB5..", ".66BD5C7.", "..8B8CAB7", "8D9966858", "665AB99..", "7D5A9C65.", "....5758A", ".9....7.A", "...A....." };
        public static readonly PxDomainSpec S179 = new PxDomainSpec(
            "px-tech-dm_sprite_179", "山岚·岚雾域·Mountain Haze Field", 1079, true, 14,
            PxRimStyle.Petal, PxMotifStyle.Glyphs, PxWeather.ChaseArcs, PxGroundStyle.Water,
            null, Emblem_S179, 15);

        private static readonly string[] Emblem_S180 = { "..AAB....", ".8..696..", "....576.9", "99C98896.", ".55A778..", ".55A7B585", "..87A9959", "6.9888969", "8.778D...", ".8..696..", "....8A..." };
        public static readonly PxDomainSpec S180 = new PxDomainSpec(
            "px-tech-dm_sprite_180", "雾隐·岚雾域·Mist Step Field", 1080, true, 14,
            PxRimStyle.Crack, PxMotifStyle.Strata, PxWeather.Ripples | PxWeather.Inward, PxGroundStyle.Water,
            null, Emblem_S180, 15);

        private static readonly string[] Emblem_S181 = { "...8.....", "A....7...", "AA5B5C7..", "7DA8CA5D.", "..C97B586", ".5AB77CC.", ".5AC888.7", "..D56BA6.", "9..5CB.7.", "A....7...", ".C..8.A.." };
        public static readonly PxDomainSpec S181 = new PxDomainSpec(
            "px-tech-dm_sprite_181", "山泉·山泉域·Hill Spring Field", 1081, true, 14,
            PxRimStyle.Wheel, PxMotifStyle.Feathers, PxWeather.Ripples | PxWeather.ChaseArcs, PxGroundStyle.Water,
            null, Emblem_S181, 15);

        private static readonly string[] Emblem_S182 = { "..A.9ACC.", "....6....", "899D67869", ".7666BA..", ".5A867C7A", "565C8BA68", "A8B86785.", "..9C56C79", "A67C679A.", "....6....", ".BC.9AB.." };
        public static readonly PxDomainSpec S182 = new PxDomainSpec(
            "px-tech-dm_sprite_182", "石罅·山泉域·Rock Crevice Field", 1082, true, 14,
            PxRimStyle.Spike, PxMotifStyle.Gold, PxWeather.Wind | PxWeather.Ripples, PxGroundStyle.Water,
            null, Emblem_S182, 15);
    }
}
