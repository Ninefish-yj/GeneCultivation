// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。


namespace Code.Combat.Fx.PixelFx
{
    /// <summary>领域规格表（第 5 批，55 条，生成产物勿手改）。</summary>
    internal static partial class PxDomainSpecTable
    {
        private static readonly string[] Emblem_S238 = { ".C...8...", "..7..79..", "8..5788A.", "..DADAA.7", ".BCD98CC.", "676CC99.6", ".6A86BAB7", "95ACA9D8A", "AA5B.5D8.", "..7..79..", "...8ABBC." };
        public static readonly PxDomainSpec S238 = new PxDomainSpec(
            "px-tech-dm_sprite_238", "渊海·渊潮域·Abyss Sea Field", 1138, true, 14,
            PxRimStyle.Ring, PxMotifStyle.Throne, PxWeather.Wind | PxWeather.Tide, PxGroundStyle.Water,
            null, Emblem_S238, 19);

        private static readonly string[] Emblem_S239 = { "DCCB.....", "BB6.6.8.A", "..678D9AB", "A5A88C696", ".5AC8CAB7", "88BDCD6D.", "..CDDA95.", "8D5A9C696", "BA98DB..8", "BB6.6.8.A", "...AB.CCD" };
        public static readonly PxDomainSpec S239 = new PxDomainSpec(
            "px-tech-dm_sprite_239", "归流·归流域·Homeflow Field", 1139, true, 14,
            PxRimStyle.Bell, PxMotifStyle.Wave, PxWeather.Pour | PxWeather.Ripples, PxGroundStyle.Water,
            null, Emblem_S239, 19);

        private static readonly string[] Emblem_S240 = { "...ABBC..", ".9....7..", "........8", "9976BDB7.", "..8B888..", "..865A589", "ADD9B99..", "7DA8889..", "..6788969", ".9....7..", "........." };
        public static readonly PxDomainSpec S240 = new PxDomainSpec(
            "px-tech-dm_sprite_240", "狂澜·海啸域·Raging Billow Field", 1140, true, 14,
            PxRimStyle.Rib, PxMotifStyle.Meander, PxWeather.Spiral | PxWeather.ChaseArcs, PxGroundStyle.Water,
            null, Emblem_S240, 20);

        private static readonly string[] Emblem_S241 = { "...8.9BCD", "C...696..", "AA5B.5...", "7D556675.", ".55A7B586", "..C756CC7", "986598859", "6.D56BA.7", "...5C68AB", "C...696..", ".C...8..." };
        public static readonly PxDomainSpec S241 = new PxDomainSpec(
            "px-tech-dm_sprite_241", "怒潮·海啸域·Angry Tide Field", 1141, true, 14,
            PxRimStyle.Bell, PxMotifStyle.Bone, PxWeather.Inward | PxWeather.Hidden, PxGroundStyle.Water,
            null, Emblem_S241, 20);

        private static readonly string[] Emblem_S242 = { "....9.A..", ".....7...", "899DB.D.8", ".7BDA9DD.", "..C977C7A", "5B886AA6D", "8C9B888.7", "..9C56C..", "..6C6C7..", ".....7...", ".BC......" };
        public static readonly PxDomainSpec S242 = new PxDomainSpec(
            "px-tech-dm_sprite_242", "啸浪·海啸域·Howling Wave Field", 1142, true, 14,
            PxRimStyle.Triple, PxMotifStyle.Meander, PxWeather.Tide | PxWeather.ChaseArcs, PxGroundStyle.Water,
            null, Emblem_S242, 20);

        private static readonly string[] Emblem_S243 = { ".......B.", "....6....", ".8D6C65..", "..9C5BA..", ".5A86BA6.", "7CD9668..", "77B86785.", "..DADA5D8", "......69.", "....6....", "...9.9..." };
        public static readonly PxDomainSpec S243 = new PxDomainSpec(
            "px-tech-dm_sprite_243", "海啸·海啸域·Tsunami Field", 1143, true, 14,
            PxRimStyle.Ash, PxMotifStyle.Pour, PxWeather.TriArcs | PxWeather.Tide, PxGroundStyle.Water,
            null, Emblem_S243, 20);

        private static readonly string[] Emblem_S244 = { "..AA.9...", "BBAA9AABC", "B677DB6.9", "955A9C69A", "A865D56D8", "8D9A7B5D7", ".BCDD568A", "A976BD65.", "8.77D6D.8", "BBAA9AABC", "D.AA....." };
        public static readonly PxDomainSpec S244 = new PxDomainSpec(
            "px-tech-dm_sprite_244", "倒海·海啸域·Sea Inversion Field", 1144, true, 14,
            PxRimStyle.Pillar8, PxMotifStyle.Bell, PxWeather.Pillars8 | PxWeather.Inward, PxGroundStyle.Water,
            null, Emblem_S244, 20);

        private static readonly string[] Emblem_S245 = { "...8A....", ".99A589B.", "9...577..", "78C9C5C79", "ADDDDADC.", ".55B77C75", ".55ABD6D8", "99CDA9969", "9..57D.7A", ".99A589B.", "....8AA.." };
        public static readonly PxDomainSpec S245 = new PxDomainSpec(
            "px-tech-dm_sprite_245", "吞天·海啸域·Sky Swallow Field", 1145, true, 14,
            PxRimStyle.Wheel, PxMotifStyle.Wave, PxWeather.Wind | PxWeather.Tide, PxGroundStyle.Water,
            null, Emblem_S245, 20);

        private static readonly string[] Emblem_S246 = { "..A......", ".89A968AC", "..6C6C869", "..9888969", "A8BCC5BB7", "D6AC8BAB.", "..87AD686", "887B9CB7.", "A67CB....", ".89A968AC", "....9.B.." };
        public static readonly PxDomainSpec S246 = new PxDomainSpec(
            "px-tech-dm_sprite_246", "倾海·海啸域·Sea Overturn Field", 1146, true, 14,
            PxRimStyle.GoldRay, PxMotifStyle.Wheel, PxWeather.Ripples, PxGroundStyle.Water,
            null, Emblem_S246, 20);

        private static readonly string[] Emblem_S247 = { "D...8AC..", "..895.7A.", "...57896.", ".666B9DD8", "9D9BCA9..", "676D87858", "AD9B8C5D.", "78C988D8A", "B6..5796.", "..895.7A.", "...8ABC.." };
        public static readonly PxDomainSpec S247 = new PxDomainSpec(
            "px-tech-dm_sprite_247", "星瀑·天河域·Starfall Cascade Field", 1147, true, 14,
            PxRimStyle.Wave, PxMotifStyle.Pour, PxWeather.Pillars4 | PxWeather.Tide, PxGroundStyle.Water,
            null, Emblem_S247, 20);

        private static readonly string[] Emblem_S248 = { "..BBB.AB.", "..799A69B", "BA567D.7A", "A9CD5BA.7", "986ABD686", "77B69C685", "87B86B58A", "67666B586", ".7888D79.", "..799A69B", "DC.9A...." };
        public static readonly PxDomainSpec S248 = new PxDomainSpec(
            "px-tech-dm_sprite_248", "云河·天河域·Cloud River Field", 1148, true, 14,
            PxRimStyle.Rib, PxMotifStyle.Bone, PxWeather.TopFlash | PxWeather.SkyRain, PxGroundStyle.Water,
            null, Emblem_S248, 20);

        private static readonly string[] Emblem_S249 = { "...9.....", "BB68D8.9.", "999888.7.", "8DACAD696", "8CD9B9D7A", "986798DC.", "7CDDDADC8", ".7BD5679A", ".7D6CB6.9", "BB68D8.9.", ".BCBBB..." };
        public static readonly PxDomainSpec S249 = new PxDomainSpec(
            "px-tech-dm_sprite_249", "银汉·天河域·Silver Stream Field", 1149, true, 14,
            PxRimStyle.Bell, PxMotifStyle.Wave, PxWeather.Spiral | PxWeather.ChaseArcs, PxGroundStyle.Water,
            null, Emblem_S249, 20);

        private static readonly string[] Emblem_S250 = { "..B.9A...", ".9.886.8B", ".8DB.5D8A", "676BD5C7.", "87B8ADB6.", "..C8ACB68", "665AB9D76", ".66BDAA.7", ".88D6758A", ".9.886.8B", ".....8..." };
        public static readonly PxDomainSpec S250 = new PxDomainSpec(
            "px-tech-dm_sprite_250", "星潮·天河域·Star Tide Field", 1150, true, 14,
            PxRimStyle.Triple, PxMotifStyle.Wheel, PxWeather.SkyRain | PxWeather.Tide, PxGroundStyle.Water,
            null, Emblem_S250, 20);

        private static readonly string[] Emblem_S251 = { ".....8...", ".8.8D..8.", ".78DB.58.", "..DA9896.", "8C97A9959", "5B89A89.6", ".B87A9DC.", ".6B9C5C..", ".8DB.5D..", ".8.8D..8.", "..B......" };
        public static readonly PxDomainSpec S251 = new PxDomainSpec(
            "px-tech-dm_sprite_251", "天流·天河域·Celestial Flow Field", 1151, true, 14,
            PxRimStyle.GoldRay, PxMotifStyle.Rings, PxWeather.Spiral | PxWeather.Ripples, PxGroundStyle.Water,
            null, Emblem_S251, 20);

        private static readonly string[] Emblem_S252 = { ".BCB.....", "A..78AA.A", "A6.5C669B", "A5A8CA5D.", "77659C5D.", "6CDABD6D.", ".5AC88C7A", "A555B9DD8", "8998DB.7.", "A..78AA.A", "...8.9.BD" };
        public static readonly PxDomainSpec S252 = new PxDomainSpec(
            "px-tech-dm_sprite_252", "天渊·天渊域·Sky Abyss Field", 1152, true, 14,
            PxRimStyle.Spike, PxMotifStyle.Pour, PxWeather.Inward | PxWeather.Hidden, PxGroundStyle.Water,
            null, Emblem_S252, 21);

        private static readonly string[] Emblem_S253 = { ".B.9ABCC.", "...7D89..", "8.77DB79.", "88766BA..", "7CDD98CC8", "8D9BB9D79", "A8B867CC8", "95ACAD65.", "9956789A.", "...7D89..", "..AA..AB." };
        public static readonly PxDomainSpec S253 = new PxDomainSpec(
            "px-tech-dm_sprite_253", "渊门·天渊域·Abyss Gate Field", 1153, true, 14,
            PxRimStyle.Bell, PxMotifStyle.Throne, PxWeather.SkyRain | PxWeather.Ripples, PxGroundStyle.Water,
            null, Emblem_S253, 21);

        private static readonly string[] Emblem_S254 = { ".CC..8B..", "BBA67.8.A", "....578AB", "6.D5BD69A", "66AC8CAB.", ".55CCDBB6", "9DDDD5B6.", "8D5A98969", "AA9DB5869", "BBA67.8.A", "....8ABCD" };
        public static readonly PxDomainSpec S254 = new PxDomainSpec(
            "px-tech-dm_sprite_254", "天潮·天渊域·Sky Tide Field", 1154, true, 14,
            PxRimStyle.Ring, PxMotifStyle.Wave, PxWeather.Tide | PxWeather.Spiral, PxGroundStyle.Water,
            null, Emblem_S254, 21);

        private static readonly string[] Emblem_S255 = { "DC..8.ABD", ".996..7..", "..6C6C9A.", ".6BD56C79", "6B8B888.7", "D6ADC995D", "876ABDBB.", "7DA88CB7.", "BA5B5C79B", ".996..7..", "....9.CC." };
        public static readonly PxDomainSpec S255 = new PxDomainSpec(
            "px-tech-dm_sprite_255", "海立·天渊域·Standing Sea Field", 1155, true, 14,
            PxRimStyle.Slash, PxMotifStyle.Scales, PxWeather.Vortex | PxWeather.Ripples, PxGroundStyle.Water,
            null, Emblem_S255, 21);

        private static readonly string[] Emblem_S256 = { ".........", ".896796..", "AA9D67...", "..9CA9969", "665A7B58A", "5656568..", "7C97ADB69", "6.D566C79", "......6..", ".896796..", ".CC.9A..." };
        public static readonly PxDomainSpec S256 = new PxDomainSpec(
            "px-tech-dm_sprite_256", "渊怒·天渊域·Abyss Wrath Field", 1156, true, 14,
            PxRimStyle.Pillar8, PxMotifStyle.Gold, PxWeather.SkyRain | PxWeather.Ripples, PxGroundStyle.Water,
            null, Emblem_S256, 21);

        private static readonly string[] Emblem_S257 = { "...A.9...", "A.8..7...", "89567D..8", "955ADA5D8", ".BC977C76", "77B75A5D7", ".6AC8CAB7", "..9C5B586", "..67D6D8.", "A.8..7...", ".B.9A...." };
        public static readonly PxDomainSpec S257 = new PxDomainSpec(
            "px-tech-dm_sprite_257", "覆海·天渊域·Sea Cover Field", 1157, true, 14,
            PxRimStyle.Petal, PxMotifStyle.Throne, PxWeather.WheelSpin | PxWeather.Tide, PxGroundStyle.Water,
            null, Emblem_S257, 21);

        private static readonly string[] Emblem_S258 = { "...8A....", "..7.7....", ".88888D..", "78C98CB.7", ".6A86BA69", "986866C75", "..C97BA6.", "..DAD579A", "...57D..8", "..7.7....", "..BBBB..." };
        public static readonly PxDomainSpec S258 = new PxDomainSpec(
            "px-tech-dm_sprite_258", "天瀑·天渊域·Sky Fall Field", 1158, true, 14,
            PxRimStyle.Crack, PxMotifStyle.Strata, PxWeather.Pillars4 | PxWeather.Tide, PxGroundStyle.Water,
            null, Emblem_S258, 21);

        private static readonly string[] Emblem_S259 = { ".........", "CB6......", ".7DB.55.8", "..98C5796", "..876785.", "..C96AAB.", ".555DA9..", "..98CAA.7", "..6CB..7A", "CB6......", ".....8..." };
        public static readonly PxDomainSpec S259 = new PxDomainSpec(
            "px-tech-dm_sprite_259", "渊爆·天渊域·Abyss Burst Field", 1159, true, 14,
            PxRimStyle.Wave, PxMotifStyle.Voids, PxWeather.TopFlash | PxWeather.SkyRain, PxGroundStyle.Water,
            null, Emblem_S259, 21);

        private static readonly string[] Emblem_S260 = { "....8ACCD", ".9..69AB.", "9.7CB.6..", ".66666C7.", ".555DADC8", "DB8A77858", "A86AB9959", "A9CDADB..", "8...579AB", ".9..69AB.", "..A......" };
        public static readonly PxDomainSpec S260 = new PxDomainSpec(
            "px-tech-dm_sprite_260", "冥河·冥河域·Styx Field", 1160, true, 14,
            PxRimStyle.Spike, PxMotifStyle.Gold, PxWeather.Inward | PxWeather.Vortex, PxGroundStyle.Water,
            null, Emblem_S260, 21);

        private static readonly string[] Emblem_S261 = { "..AAB.A..", ".8...79BC", "...5C67.9", "99CDA996.", "..CDD5BB.", "6CDB7B585", "8C97A99.7", "997B98DD8", "9.778D7..", ".8...79BC", "...8.9A.." };
        public static readonly PxDomainSpec S261 = new PxDomainSpec(
            "px-tech-dm_sprite_261", "忘川·冥河域·Forgetting River Field", 1161, true, 14,
            PxRimStyle.Bell, PxMotifStyle.Lotus, PxWeather.Tide | PxWeather.Inward, PxGroundStyle.Water,
            null, Emblem_S261, 21);

        private static readonly string[] Emblem_S262 = { "...8...B.", "A...6.8A.", "..67DB86.", "7DAC5B5D.", ".5ACCA9.7", "8D9C87CC.", "77BC8885.", "88C98C65.", "A6.5CB69.", "A...6.8A.", "...A..B.." };
        public static readonly PxDomainSpec S262 = new PxDomainSpec(
            "px-tech-dm_sprite_262", "黄泉·冥河域·Underworld Spring Field", 1162, true, 14,
            PxRimStyle.Ring, PxMotifStyle.Gold, PxWeather.Tide | PxWeather.Ripples, PxGroundStyle.Water,
            null, Emblem_S262, 21);

        private static readonly string[] Emblem_S263 = { "D.A.9A...", "......7AC", "BA98D6969", ".76B9CB..", "..8BC568A", "9DDD8BA68", "6BC9778..", "787666758", "B67C675.8", "......7AC", "DCCB.9C.." };
        public static readonly PxDomainSpec S263 = new PxDomainSpec(
            "px-tech-dm_sprite_263", "原水·太一域·Primordial Water Field", 1163, true, 14,
            PxRimStyle.Triple, PxMotifStyle.Voids, PxWeather.Vortex | PxWeather.Spiral, PxGroundStyle.Water,
            null, Emblem_S263, 22);

        private static readonly string[] Emblem_S264 = { ".....8...", "CBAA58.9.", "995B5C.7.", "..DAD579A", "ADD9B9D76", ".5A6989.6", ".655D56D8", ".7BD5BA6.", ".7DB.5D8A", "CBAA58.9.", ".B..8...." };
        public static readonly PxDomainSpec S264 = new PxDomainSpec(
            "px-tech-dm_sprite_264", "万川·太一域·Myriad Streams Field", 1164, true, 14,
            PxRimStyle.Ash, PxMotifStyle.Feathers, PxWeather.TriArcs | PxWeather.Tide, PxGroundStyle.Water,
            null, Emblem_S264, 22);

        private static readonly string[] Emblem_S265 = { "..BB.....", ".AAA96.8B", ".88D67.7A", "A5A888D8A", "A8B8ADB69", "56579C6D.", "..8BC5686", ".66BD5C79", ".788DB...", ".AAA96.8B", "..B.9A..." };
        public static readonly PxDomainSpec S265 = new PxDomainSpec(
            "px-tech-dm_sprite_265", "归海·太一域·Sea Return Field", 1165, true, 14,
            PxRimStyle.Pillar8, PxMotifStyle.Lotus, PxWeather.Inward | PxWeather.Hidden, PxGroundStyle.Water,
            null, Emblem_S265, 22);

        private static readonly string[] Emblem_S266 = { "...9ABC..", ".89A5..8.", ".7D67DD8.", "8876B9969", "AD97A995.", "77B8A8D79", "AD97AD6D.", ".6B9CA586", ".8D67896.", ".89A5..8.", "...9A...." };
        public static readonly PxDomainSpec S266 = new PxDomainSpec(
            "px-tech-dm_sprite_266", "造化水·太一域·Creative Water Field", 1166, true, 14,
            PxRimStyle.Wheel, PxMotifStyle.Feathers, PxWeather.SkyRain | PxWeather.Ripples, PxGroundStyle.Water,
            null, Emblem_S266, 22);

        private static readonly string[] Emblem_S267 = { "..B..8BC.", "A.899AA.A", "A6778858A", "6.D56B5D8", "98659C5D8", "8869ACBB6", "98BC8C58A", "A555BD69A", ".88DB58A.", "A.899AA.A", "..AABB..." };
        public static readonly PxDomainSpec S267 = new PxDomainSpec(
            "px-tech-dm_sprite_267", "先天水·太一域·Innate Water Field", 1167, true, 14,
            PxRimStyle.GoldRay, PxMotifStyle.Gold, PxWeather.Column | PxWeather.Ripples, PxGroundStyle.Water,
            null, Emblem_S267, 22);

        private static readonly string[] Emblem_S268 = { ".B..8.A..", "..79589..", "8....569.", ".6BDADB.7", "9DDD98CC.", "..CAB995D", "8CD97B5D8", "95ACA99.7", "895B5C7.9", "..79589..", ".....8.B." };
        public static readonly PxDomainSpec S268 = new PxDomainSpec(
            "px-tech-dm_sprite_268", "万象流·太一域·All-Form Flow Field", 1168, true, 14,
            PxRimStyle.Wave, PxMotifStyle.Glyphs, PxWeather.Pillars4 | PxWeather.Tide, PxGroundStyle.Water,
            null, Emblem_S268, 22);

        private static readonly string[] Emblem_S269 = { ".BCBBB...", "CB68868.A", "..6CB.79B", "A97BD5796", "87BC8CAB7", "DB8BBD689", "6655DAD76", "8D5A9CB..", "99988858A", "CB68868.A", "......ABD" };
        public static readonly PxDomainSpec S269 = new PxDomainSpec(
            "px-tech-dm_sprite_269", "水祖·太一域·Water Ancestor Field", 1169, true, 14,
            PxRimStyle.Rib, PxMotifStyle.Strata, PxWeather.TopFlash | PxWeather.SkyRain, PxGroundStyle.Water,
            null, Emblem_S269, 22);

        private static readonly string[] Emblem_S270 = { ".C.9.9...", ".A68D.7..", "...5C68A.", "8D5A98D86", "8C9B888..", "6CDCC9DC7", ".B8BCADC.", "7DA888DD8", "AA56C6D..", ".A68D.7..", "...8.9BC." };
        public static readonly PxDomainSpec S270 = new PxDomainSpec(
            "px-tech-dm_sprite_270", "源海·太一域·Sea of Origin Field", 1170, true, 14,
            PxRimStyle.Bell, PxMotifStyle.Feathers, PxWeather.WheelSpin | PxWeather.Tide, PxGroundStyle.Water,
            null, Emblem_S270, 22);

        private static readonly string[] Emblem_S271 = { "DCC.9....", ".8.88A6..", "AA56CB9AB", "67B9CAA6.", "876A7B586", "7C9DCDB6D", ".5A8A9D7A", "6.D56B5D.", "BA9D6C.7.", ".8.88A6..", ".C.9..CCD" };
        public static readonly PxDomainSpec S271 = new PxDomainSpec(
            "px-tech-dm_sprite_271", "太一·太一域·Taiyi Field", 1171, true, 14,
            PxRimStyle.Triple, PxMotifStyle.Gold, PxWeather.SkyRain | PxWeather.Tide, PxGroundStyle.Water,
            null, Emblem_S271, 22);

        private static readonly string[] Emblem_S272 = { ".........", "B..7D8...", "8998D6..8", "..988C65.", "7CD977C7A", "9DD65AAB.", "..CD98CC8", "..9C56758", "..6CB...8", "B..7D8...", ".BCB.9..." };
        public static readonly PxDomainSpec S272 = new PxDomainSpec(
            "px-tech-dm_sprite_272", "无尽海·无尽海域·Endless Sea Field", 1172, true, 14,
            PxRimStyle.Ash, PxMotifStyle.Vortex, PxWeather.Ripples | PxWeather.ChaseArcs, PxGroundStyle.Water,
            null, Emblem_S272, 22);

        private static readonly string[] Emblem_S273 = { "....8AC..", "...786...", ".8DB5C...", ".666BDB..", "77B86BA6.", ".5A756858", "ADD977C76", "..DADAA6.", "....57969", "...786...", "....8...." };
        public static readonly PxDomainSpec S273 = new PxDomainSpec(
            "px-tech-dm_sprite_273", "水鞭域·Water Whip Field", 1173, true, 14,
            PxRimStyle.GoldRay, PxMotifStyle.Meander, PxWeather.Ripples, PxGroundStyle.Water,
            null, Emblem_S273, 22);

        private static readonly string[] Emblem_S274 = { "...AB.ABD", "CBA6.....", ".78D67D.8", "99CD5679A", "6B8767859", "56586A585", "8765D5BB.", "..98C5C79", "..678D79B", "CBA6.....", "..B.9A..." };
        public static readonly PxDomainSpec S274 = new PxDomainSpec(
            "px-tech-dm_sprite_274", "水蛇域·Water Serpent Field", 1174, true, 14,
            PxRimStyle.Spike, PxMotifStyle.Web, PxWeather.ChaseArcs | PxWeather.Tide, PxGroundStyle.Water,
            null, Emblem_S274, 22);

        private static readonly string[] Emblem_S275 = { "...8.....", ".AA679AB.", "9..57D5..", "7DACA9D8A", "6655DADC.", "67B966CC.", "7C9BC5B69", "A9CDA9D86", "...5CB6..", ".AA679AB.", "...8A...." };
        public static readonly PxDomainSpec S275 = new PxDomainSpec(
            "px-tech-dm_sprite_275", "水蟒域·Water Python Field", 1175, true, 14,
            PxRimStyle.Wave, PxMotifStyle.Meander, PxWeather.Wind | PxWeather.Ripples, PxGroundStyle.Water,
            null, Emblem_S275, 22);

        private static readonly string[] Emblem_S276 = { "..A.9A...", ".896.79BC", "..67886.9", ".76BDAA69", "6BCDD5BB7", "886A7BA68", "66A8ADBB7", "997B9C69A", "8.7C6758.", ".896.79BC", "...ABB..." };
        public static readonly PxDomainSpec S276 = new PxDomainSpec(
            "px-tech-dm_sprite_276", "水蛟域·Water Jiao Field", 1176, true, 14,
            PxRimStyle.Ring, PxMotifStyle.Web, PxWeather.ChaseArcs | PxWeather.Inward, PxGroundStyle.Water,
            null, Emblem_S276, 22);

        private static readonly string[] Emblem_S277 = { ".....8...", "B.8.7.8A.", ".....57..", "..DA9C658", ".6ACCA9..", "..CB778.6", ".BCD9CA6.", "88C9889.7", "9....5D.8", "B.8.7.8A.", ".....8A.." };
        public static readonly PxDomainSpec S277 = new PxDomainSpec(
            "px-tech-dm_sprite_277", "水轮域·Water Wheel Field", 1177, true, 14,
            PxRimStyle.Slash, PxMotifStyle.Bone, PxWeather.Inward | PxWeather.Hidden, PxGroundStyle.Water,
            null, Emblem_S277, 22);

        private static readonly string[] Emblem_S278 = { "..AA.....", "..7...7AC", "BA5B..869", "95A8C5C.7", ".B8BC5686", "..8C8B5D.", ".55A7BAB.", "78766BA..", "A677DB.7A", "..7...7AC", "DC....B.." };
        public static readonly PxDomainSpec S278 = new PxDomainSpec(
            "px-tech-dm_sprite_278", "水翼域·Water Wing Field", 1178, true, 14,
            PxRimStyle.Triple, PxMotifStyle.Rings, PxWeather.Bow | PxWeather.Inward, PxGroundStyle.Water,
            null, Emblem_S278, 22);

        private static readonly string[] Emblem_S279 = { "D..8ABCCD", "CB6.6969.", "999DB596.", "787666796", ".55AB9D7A", "5BCD87C79", "A865DA959", "67BD56C.7", "B6.5789AB", "CB6.6969.", ".BC..8C.." };
        public static readonly PxDomainSpec S279 = new PxDomainSpec(
            "px-tech-dm_sprite_279", "水幕域·Water Curtain Field", 1179, true, 14,
            PxRimStyle.Petal, PxMotifStyle.Wheel, PxWeather.WheelSpin | PxWeather.Tide, PxGroundStyle.Water,
            null, Emblem_S279, 22);

        private static readonly string[] Emblem_S280 = { "..B..8B..", ".A6..7.9B", ".8D6CB.7A", "6.D5B9D86", "..C9BDB6.", "7C969CBB6", "9D9BCA9.7", ".76BDA5D.", ".78DB586.", ".A6..7.9B", "...9....." };
        public static readonly PxDomainSpec S280 = new PxDomainSpec(
            "px-tech-dm_sprite_280", "水牢域·Water Prison Field", 1180, true, 14,
            PxRimStyle.Crack, PxMotifStyle.Bell, PxWeather.Pillars4 | PxWeather.Tide, PxGroundStyle.Water,
            null, Emblem_S280, 22);

        private static readonly string[] Emblem_S281 = { "....8.AB.", ".8..6..8.", ".788D6.7.", ".6BD5BA6.", ".5A8A9959", "9DD79895D", "87B8A995.", ".6B9C5758", ".7DB5C79.", ".8..6..8.", "..BB.9..." };
        public static readonly PxDomainSpec S281 = new PxDomainSpec(
            "px-tech-dm_sprite_281", "万水听令域·All Waters Obey Field", 1181, true, 14,
            PxRimStyle.Wheel, PxMotifStyle.Bone, PxWeather.LightRain | PxWeather.Ripples, PxGroundStyle.Water,
            null, Emblem_S281, 22);

        private static readonly string[] Emblem_S282 = { ".....7.....", "....798....", "...679A....", "...6679A...", "..6679AA8..", "..679A8....", ".6679A8....", ".679A......", "679A8......" };
        public static readonly PxDomainSpec S282 = new PxDomainSpec(
            "px-tech-dm_sprite_282", "麻光小域·Arc Nerve Field", 2282, true, 14,
            PxRimStyle.Spike, PxMotifStyle.Star, PxWeather.TopFlash | PxWeather.ChaseArcs, PxGroundStyle.Iron,
            0, Emblem_S282, 23);

        private static readonly string[] Emblem_S283 = { ".....7.....", "....79A....", "....679....", "....679A...", "....6679A..", "....679A...", "..6.679.6..", ".6...6...6.", ".....7....." };
        public static readonly PxDomainSpec S283 = new PxDomainSpec(
            "px-tech-dm_sprite_283", "坠雷域·Thunder Drop Field", 2283, true, 14,
            PxRimStyle.Slash, PxMotifStyle.Rain, PxWeather.SkyRain | PxWeather.ChaseArcs, PxGroundStyle.Crack,
            1, Emblem_S283, 23);

        private static readonly string[] Emblem_S284 = { "...........", ".7...7...7.", "79A.79A.79A", ".7...7...7.", "...........", "..........." };
        public static readonly PxDomainSpec S284 = new PxDomainSpec(
            "px-tech-dm_sprite_284", "串电域·Chain Spark Field", 2284, true, 14,
            PxRimStyle.Triple, PxMotifStyle.Web, PxWeather.TriArcs | PxWeather.ChaseArcs, PxGroundStyle.Iron,
            2, Emblem_S284, 23);

        private static readonly string[] Emblem_S285 = { "7.........7", ".7..7.7..7.", "..7.7.7.7..", "...7.7.7...", "..7.7.7.7..", ".7..7.7..7.", "7.........7" };
        public static readonly PxDomainSpec S285 = new PxDomainSpec(
            "px-tech-dm_sprite_285", "缚索域·Nerve Bind Field", 2285, true, 14,
            PxRimStyle.Ring, PxMotifStyle.Scales, PxWeather.ChaseArcs | PxWeather.Inward, PxGroundStyle.Iron,
            3, Emblem_S285, 23);

        private static readonly string[] Emblem_S286 = { "...77777...", "..7999997..", ".799999997.", "..6666666..", "...6.6.6...", "...6.6.6..." };
        public static readonly PxDomainSpec S286 = new PxDomainSpec(
            "px-tech-dm_sprite_286", "雷云域·Storm Cloud Field", 2286, true, 14,
            PxRimStyle.Wave, PxMotifStyle.Ash, PxWeather.SkyRain | PxWeather.Vortex, PxGroundStyle.Crack,
            4, Emblem_S286, 23);

        private static readonly string[] Emblem_S287 = { ".....7.....", "....797....", "..7.797.7..", "...7.7.7...", "..7.7.7.7..", "...7.7.7...", ".....7....." };
        public static readonly PxDomainSpec S287 = new PxDomainSpec(
            "px-tech-dm_sprite_287", "雷脉域·Lightning Vein Field", 2287, true, 14,
            PxRimStyle.Bell, PxMotifStyle.Rings, PxWeather.Heart | PxWeather.ChaseArcs, PxGroundStyle.Iron,
            5, Emblem_S287, 23);

        private static readonly string[] Emblem_S288 = { "...........", "....6......", "...6.6.....", "..6...6....", ".6..6..6...", "6...6...6.." };
        public static readonly PxDomainSpec S288 = new PxDomainSpec(
            "px-tech-dm_sprite_288", "雷痕域·Thunderstep Field", 2288, true, 14,
            PxRimStyle.Wheel, PxMotifStyle.Voids, PxWeather.WheelSpin | PxWeather.ChaseArcs, PxGroundStyle.Crack,
            6, Emblem_S288, 23);

        private static readonly string[] Emblem_S289 = { "....777....", "....797....", "....797....", "...67976...", "....797....", "....797....", "....777...." };
        public static readonly PxDomainSpec S289 = new PxDomainSpec(
            "px-tech-dm_sprite_289", "雷柱域·Pillar Suppression Field", 2289, true, 14,
            PxRimStyle.Pillar8, PxMotifStyle.Strata, PxWeather.Column | PxWeather.Ripples, PxGroundStyle.Iron,
            7, Emblem_S289, 23);

        private static readonly string[] Emblem_S290 = { "....7.7....", ".....7.....", "..7.797.7..", "....79A....", "..7.797.7..", ".....7.....", "....7.7...." };
        public static readonly PxDomainSpec S290 = new PxDomainSpec(
            "px-tech-dm_sprite_290", "万雷朝宗域·Thunder Lord Sovereign Field", 2290, true, 14,
            PxRimStyle.GoldRay, PxMotifStyle.Throne, PxWeather.ChaseArcs | PxWeather.Bow | PxWeather.Inward | PxWeather.TopFlash, PxGroundStyle.Iron,
            8, Emblem_S290, 23);

        private static readonly string[] Emblem_S291 = { "3C6D8D6C3", "21A090A12", "CB04A40BC", "8B8A6A8B8", "35C3A3C53", "AA11D11AA", "035838530", "8B52425B8", "653999356", "812838218", "426212624" };
        public static readonly PxDomainSpec S291 = new PxDomainSpec(
            "px-tech-dm_sprite_291", "引电域·Spark Touch Field", 7037, true, 14,
            PxRimStyle.Bell, PxMotifStyle.Rain, PxWeather.Tide, PxGroundStyle.Crack,
            null, Emblem_S291, 23);

        private static readonly string[] Emblem_S292 = { "4C62526C4", "A3A393A3A", "4C06560C4", "CC14A41CC", "78C737C87", "5188D8815", "613ADA316", "159ABA951", "BA6D7D6AB", "620606026", "6DB070BD6" };
        public static readonly PxDomainSpec S292 = new PxDomainSpec(
            "px-tech-dm_sprite_292", "蓄雷域·Charge Kindling Field", 7044, true, 14,
            PxRimStyle.Ring, PxMotifStyle.Pour, PxWeather.Bow, PxGroundStyle.Scorch,
            null, Emblem_S292, 23);
    }
}
