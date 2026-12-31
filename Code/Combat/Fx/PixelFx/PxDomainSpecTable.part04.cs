// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。


namespace Code.Combat.Fx.PixelFx
{
    /// <summary>领域规格表（第 4 批，55 条，生成产物勿手改）。</summary>
    internal static partial class PxDomainSpecTable
    {
        private static readonly string[] Emblem_S183 = { "D....8B..", "BBAA9AAB.", ".7D67D96.", "..D5BD69A", "A865DA95.", "77BD878.6", "9DDDD568A", "A9C9CA586", "B6...5869", "BBAA9AAB.", "...9A.C.." };
        public static readonly PxDomainSpec S183 = new PxDomainSpec(
            "px-tech-dm_sprite_183", "濯足·濯洗域·Foot Rinse Field", 1083, true, 14,
            PxRimStyle.Bell, PxMotifStyle.Vortex, PxWeather.ChaseArcs | PxWeather.Inward, PxGroundStyle.Water,
            null, Emblem_S183, 15);

        private static readonly string[] Emblem_S184 = { "..BB...BD", ".99A589BC", "B67788.7A", "A5AC56C79", "ADDDD56D8", "88669C6D.", "776ABD6D8", "9976BD69A", ".788DB69B", ".99A589BC", "D.AABB..." };
        public static readonly PxDomainSpec S184 = new PxDomainSpec(
            "px-tech-dm_sprite_184", "洗刃·濯洗域·Blade Wash Field", 1084, true, 14,
            PxRimStyle.Rib, PxMotifStyle.Strata, PxWeather.ChaseArcs | PxWeather.Spiral, PxGroundStyle.Water,
            null, Emblem_S184, 15);

        private static readonly string[] Emblem_S185 = { "...9AB...", ".89A968A.", "9....5.7.", "887B98969", "A8BCCADC.", "..C798D79", "6B87AD686", "88CDA99.7", ".7D6785..", ".89A968A.", ".....8..." };
        public static readonly PxDomainSpec S185 = new PxDomainSpec(
            "px-tech-dm_sprite_185", "浸布·浸渍域·Soaked Cloth Field", 1085, true, 14,
            PxRimStyle.Slash, PxMotifStyle.Crater, PxWeather.Bow | PxWeather.Inward, PxGroundStyle.Water,
            null, Emblem_S185, 15);

        private static readonly string[] Emblem_S186 = { "..B..8...", "A.895.7AC", "..6CB.D8A", "6.DADA5D8", "9D9BC5BB7", "DB88ACBB6", ".6AC8C5D.", "787B9CB..", ".88DB5D8.", "A.895.7AC", "........." };
        public static readonly PxDomainSpec S186 = new PxDomainSpec(
            "px-tech-dm_sprite_186", "泡甲·浸渍域·Soaked Armor Field", 1086, true, 14,
            PxRimStyle.Triple, PxMotifStyle.Strata, PxWeather.Spiral | PxWeather.Ripples, PxGroundStyle.Water,
            null, Emblem_S186, 15);

        private static readonly string[] Emblem_S187 = { "....8....", "..799A69.", "...5C658.", ".6B98CB.7", "986AB99..", "6CD9A895D", "..C97B58A", "67B988DD8", ".8DB5C..8", "..799A69.", "...8.9..." };
        public static readonly PxDomainSpec S187 = new PxDomainSpec(
            "px-tech-dm_sprite_187", "溅浪·溅浪域·Splash Field", 1087, true, 14,
            PxRimStyle.Ash, PxMotifStyle.Crater, PxWeather.ChaseArcs | PxWeather.Spiral, PxGroundStyle.Water,
            null, Emblem_S187, 15);

        private static readonly string[] Emblem_S188 = { ".BCBBBC..", "BB68D8.9B", "BA56CB69B", "A976BD696", "8CD9BD686", "7C9ABD689", "ADDDDADC8", ".7666B5D.", "899888969", "BB68D8.9B", "DC.9...BD" };
        public static readonly PxDomainSpec S188 = new PxDomainSpec(
            "px-tech-dm_sprite_188", "激流·激流域·Rapid Field", 1088, true, 14,
            PxRimStyle.Wave, PxMotifStyle.Pour, PxWeather.Vortex | PxWeather.Spiral, PxGroundStyle.Water,
            null, Emblem_S188, 16);

        private static readonly string[] Emblem_S189 = { ".B.9.9BCD", ".9.886.8.", "9998D679.", "8D5566C7.", "87B8A9D7A", "9DDBB9DC7", "986AB9D76", ".6BD56758", "9956C68AB", ".9.886.8.", ".BCB.9AB." };
        public static readonly PxDomainSpec S189 = new PxDomainSpec(
            "px-tech-dm_sprite_189", "回旋·激流域·Backswirl Field", 1089, true, 14,
            PxRimStyle.GoldRay, PxMotifStyle.Ash, PxWeather.ChaseArcs | PxWeather.Inward, PxGroundStyle.Water,
            null, Emblem_S189, 16);

        private static readonly string[] Emblem_S190 = { ".CC.9.A..", ".8.8D..8B", ".8DB5C8AB", "67BDA996.", "8C97ADB6.", ".5ACCDB6D", "8C97A9DC.", ".66BDAA6.", "AA9D6C7..", ".8.8D..8B", "....8.BCD" };
        public static readonly PxDomainSpec S190 = new PxDomainSpec(
            "px-tech-dm_sprite_190", "跌水·激流域·Cascade Field", 1090, true, 14,
            PxRimStyle.Spike, PxMotifStyle.Wave, PxWeather.Inward | PxWeather.Hidden, PxGroundStyle.Water,
            null, Emblem_S190, 16);

        private static readonly string[] Emblem_S191 = { "DC.....B.", "A..78AA..", ".78D679A.", "..9C5B5D.", "776598859", "565DC99..", "77BC88C7A", "A5A8C5C79", "BA5B..69.", "A..78AA..", "..B.9ACC." };
        public static readonly PxDomainSpec S191 = new PxDomainSpec(
            "px-tech-dm_sprite_191", "骤雨·骤雨域·Cloudburst Field", 1091, true, 14,
            PxRimStyle.Triple, PxMotifStyle.Scales, PxWeather.Tide | PxWeather.ChaseArcs, PxGroundStyle.Water,
            null, Emblem_S191, 16);

        private static readonly string[] Emblem_S192 = { "....8A...", "...7D89.A", "A6.57D...", ".66B9CB..", "7CDD9C5D.", "67B656858", "6BC977CC8", "9555B9D86", "....575.8", "...7D89.A", "...8A...." };
        public static readonly PxDomainSpec S192 = new PxDomainSpec(
            "px-tech-dm_sprite_192", "雨幕·骤雨域·Rain Curtain Field", 1092, true, 14,
            PxRimStyle.Ring, PxMotifStyle.Voids, PxWeather.Pour | PxWeather.Ripples, PxGroundStyle.Water,
            null, Emblem_S192, 16);

        private static readonly string[] Emblem_S193 = { "...AB....", "CBA67.8..", "8.7788..8", "99C9C579A", "66AC88CC8", "88675A585", ".555D5B6.", "8DACAD69A", "..678D.7A", "CBA67.8..", "..AABB..." };
        public static readonly PxDomainSpec S193 = new PxDomainSpec(
            "px-tech-dm_sprite_193", "檐瀑·骤雨域·Eave Fall Field", 1093, true, 14,
            PxRimStyle.Slash, PxMotifStyle.Throne, PxWeather.Pillars8 | PxWeather.Inward, PxGroundStyle.Water,
            null, Emblem_S193, 16);

        private static readonly string[] Emblem_S194 = { "...8.....", ".AA6..7.A", ".....5D..", "7DA888D8A", "6B8B8CAB.", "..C866CC.", "..8BC5BB.", "7D5A989.7", "...5CB...", ".AA6..7.A", ".....8..." };
        public static readonly PxDomainSpec S194 = new PxDomainSpec(
            "px-tech-dm_sprite_194", "溺息·溺域·Drowning Breath Field", 1094, true, 14,
            PxRimStyle.Ash, PxMotifStyle.Lotus, PxWeather.Bow | PxWeather.Inward, PxGroundStyle.Water,
            null, Emblem_S194, 16);

        private static readonly string[] Emblem_S195 = { "....9AC..", ".896796..", "..6CB.5.8", ".766B9969", "665A778.7", "DB896AA68", "AD97ADB69", "6.988CB..", "..6C6796.", ".896796..", "........." };
        public static readonly PxDomainSpec S195 = new PxDomainSpec(
            "px-tech-dm_sprite_195", "呛水·溺域·Choke Water Field", 1095, true, 14,
            PxRimStyle.Petal, PxMotifStyle.Scales, PxWeather.WheelSpin | PxWeather.Tide, PxGroundStyle.Water,
            null, Emblem_S195, 16);

        private static readonly string[] Emblem_S196 = { ".....8BC.", "A.8..7...", "AA9DB56..", "..D56B5D8", ".BC97B58A", "5BCA778.6", "98BC8CAB7", "..D566C.7", "8....58A.", "A.8..7...", ".CC..8..." };
        public static readonly PxDomainSpec S196 = new PxDomainSpec(
            "px-tech-dm_sprite_196", "沉足·溺域·Sinking Feet Field", 1096, true, 14,
            PxRimStyle.Crack, PxMotifStyle.Gold, PxWeather.SkyRain | PxWeather.Tide, PxGroundStyle.Water,
            null, Emblem_S196, 16);

        private static readonly string[] Emblem_S197 = { "..AA.....", "..7.7....", "8956CB7.9", "95ACADB.7", ".6A867C76", "7C9B7B5D.", "7CD97BA6.", "..9C5B5D.", "9.77DB6.9", "..7.7....", ".B.9..A.." };
        public static readonly PxDomainSpec S197 = new PxDomainSpec(
            "px-tech-dm_sprite_197", "泥沼·泥沼域·Mire Field", 1097, true, 14,
            PxRimStyle.GoldRay, PxMotifStyle.Scales, PxWeather.Vortex | PxWeather.Spiral, PxGroundStyle.Soil,
            null, Emblem_S197, 16);

        private static readonly string[] Emblem_S198 = { "...8AB...", "CB6......", ".888D686.", "787BD5796", "..876BA69", "9DDC87C79", "6655DA9..", "..DAD5758", "A6.57858A", "CB6......", "..BB.9B.." };
        public static readonly PxDomainSpec S198 = new PxDomainSpec(
            "px-tech-dm_sprite_198", "陷足·泥沼域·Sinking Step Field", 1098, true, 14,
            PxRimStyle.Spike, PxMotifStyle.Gold, PxWeather.Spiral | PxWeather.ChaseArcs, PxGroundStyle.Soil,
            null, Emblem_S198, 16);

        private static readonly string[] Emblem_S199 = { "D.A..8...", ".A6.69ABC", "B6..5C969", "..DA98D86", ".555D56D.", ".5AD8BAB6", ".B8BCA959", "A976B996.", "B67CB5D..", ".A6.69ABC", "D...8.C.." };
        public static readonly PxDomainSpec S199 = new PxDomainSpec(
            "px-tech-dm_sprite_199", "淤积·泥沼域·Silt Field", 1099, true, 14,
            PxRimStyle.Rib, PxMotifStyle.Throne, PxWeather.Inward | PxWeather.Hidden, PxGroundStyle.Soil,
            null, Emblem_S199, 16);

        private static readonly string[] Emblem_S200 = { "....8....", ".8...79B.", "9.7C67.7.", ".6B9CAA6.", "..CDDADC8", "D6569895D", ".5A8A99.7", "99CDADB79", ".7DB5C.7.", ".8...79B.", "..A.9A..." };
        public static readonly PxDomainSpec S200 = new PxDomainSpec(
            "px-tech-dm_sprite_200", "雾障·雾障域·Fog Bank Field", 1100, true, 14,
            PxRimStyle.Ring, PxMotifStyle.Strata, PxWeather.Tide | PxWeather.ChaseArcs, PxGroundStyle.Water,
            null, Emblem_S200, 16);

        private static readonly string[] Emblem_S201 = { "..BBBBCC.", "A...6.8AC", "...57D.7A", "A9766B5D.", ".5ACC5BB.", "67B79C689", "A8BC8885.", "887B98D86", ".788889A.", "A...6.8AC", "...8A...." };
        public static readonly PxDomainSpec S201 = new PxDomainSpec(
            "px-tech-dm_sprite_201", "迷津·雾障域·Lost Ford Field", 1101, true, 14,
            PxRimStyle.Slash, PxMotifStyle.Voids, PxWeather.Column | PxWeather.Ripples, PxGroundStyle.Water,
            null, Emblem_S201, 16);

        private static readonly string[] Emblem_S202 = { "...9.9B..", "......7A.", "..6788D8.", "8D55BDB..", "..8BCA9.7", "8868A8DC7", "9DD9778..", "78C98C69A", ".8D6C6869", "......7A.", "...ABB..." };
        public static readonly PxDomainSpec S202 = new PxDomainSpec(
            "px-tech-dm_sprite_202", "水汽·雾障域·Vapor Field", 1102, true, 14,
            PxRimStyle.Ash, PxMotifStyle.Gold, PxWeather.Vortex | PxWeather.Ripples, PxGroundStyle.Water,
            null, Emblem_S202, 16);

        private static readonly string[] Emblem_S203 = { "..B.9.ABD", "CBAA58.9B", "BA988D58A", "67BD5679A", "ADD9BD68A", "98B9ACB6D", "8765D56D8", ".76666796", ".88D6C79B", "CBAA58.9B", "DCCBB...." };
        public static readonly PxDomainSpec S203 = new PxDomainSpec(
            "px-tech-dm_sprite_203", "漏雨·漏雨域·Leak Rain Field", 1103, true, 14,
            PxRimStyle.Petal, PxMotifStyle.Lotus, PxWeather.TopFlash | PxWeather.SkyRain, PxGroundStyle.Water,
            null, Emblem_S203, 16);

        private static readonly string[] Emblem_S204 = { ".B.......", ".AAA96.8.", "995B..69.", "..9CA9D8A", "A8B8A9D76", "..8AB99..", "7C9BC5686", ".6BD5BA..", "895B..6..", ".AAA96.8.", ".B.....B." };
        public static readonly PxDomainSpec S204 = new PxDomainSpec(
            "px-tech-dm_sprite_204", "江河·江河域·Great River Field", 1104, true, 14,
            PxRimStyle.Slash, PxMotifStyle.Wheel, PxWeather.Inward | PxWeather.Hidden, PxGroundStyle.Water,
            null, Emblem_S204, 17);

        private static readonly string[] Emblem_S205 = { ".BCB.9...", ".89A5..8B", ".88DB579B", "A55ADAA69", "AD97ADB69", "5BCBBD6D7", ".6A8AD6D.", ".66BD5C.7", "9998D6D8.", ".89A5..8B", "..B..8ABD" };
        public static readonly PxDomainSpec S205 = new PxDomainSpec(
            "px-tech-dm_sprite_205", "河湾·江河域·River Bend Field", 1105, true, 14,
            PxRimStyle.Ash, PxMotifStyle.Web, PxWeather.Wind | PxWeather.Ripples, PxGroundStyle.Water,
            null, Emblem_S205, 17);

        private static readonly string[] Emblem_S206 = { ".C.9A....", "B.899AA..", ".7D6CB8A.", "88C98C658", "98659885.", "7C9CC9D75", "..CD9C58A", "A5A8CA5D.", "AA567D..8", "B.899AA..", "...9..BC." };
        public static readonly PxDomainSpec S206 = new PxDomainSpec(
            "px-tech-dm_sprite_206", "回水·江河域·Backwater Field", 1106, true, 14,
            PxRimStyle.Petal, PxMotifStyle.Bone, PxWeather.ChaseArcs | PxWeather.Inward, PxGroundStyle.Water,
            null, Emblem_S206, 17);

        private static readonly string[] Emblem_S207 = { "DCC......", "..79589.A", "A677D69AB", "6.98C5C.7", "9DDD9C5D8", "8DDDCDBB.", ".55A7B5D8", "9555BD658", "BA9DB..7A", "..79589.A", "..AA.9CCD" };
        public static readonly PxDomainSpec S207 = new PxDomainSpec(
            "px-tech-dm_sprite_207", "渡口·江河域·Ferry Crossing Field", 1107, true, 14,
            PxRimStyle.Wheel, PxMotifStyle.Web, PxWeather.ChaseArcs | PxWeather.Spiral, PxGroundStyle.Water,
            null, Emblem_S207, 17);

        private static readonly string[] Emblem_S208 = { "....9ACCD", "CB68868..", "8...5C..8", ".76666796", "87BC88CC.", ".5A65AA68", "A865DAD76", "8DACA996.", "..6C679AB", "CB68868..", "....8...." };
        public static readonly PxDomainSpec S208 = new PxDomainSpec(
            "px-tech-dm_sprite_208", "飞瀑·飞瀑域·Plunge Fall Field", 1108, true, 14,
            PxRimStyle.GoldRay, PxMotifStyle.Bone, PxWeather.LightRain | PxWeather.Ripples, PxGroundStyle.Water,
            null, Emblem_S208, 17);

        private static readonly string[] Emblem_S209 = { ".....8B..", ".A68D.7.A", "..6C67...", "..D5B9D86", "8C9B8CAB7", "D657568.6", "9D9BCADC.", "7D5A9CB79", ".....586.", ".A68D.7.A", "....9A..." };
        public static readonly PxDomainSpec S209 = new PxDomainSpec(
            "px-tech-dm_sprite_209", "水帘·飞瀑域·Water Curtain Field", 1109, true, 14,
            PxRimStyle.Spike, PxMotifStyle.Ash, PxWeather.WheelSpin | PxWeather.Tide, PxGroundStyle.Water,
            null, Emblem_S209, 17);

        private static readonly string[] Emblem_S210 = { "...A...B.", ".8.88A6..", "...57DD.8", "95AC5BA6.", "876A778..", "67B86A5D.", "77B8A9D7A", "6.9888D86", "..67DB69.", ".8.88A6..", "...8A...." };
        public static readonly PxDomainSpec S210 = new PxDomainSpec(
            "px-tech-dm_sprite_210", "断崖瀑·飞瀑域·Cliff Fall Field", 1110, true, 14,
            PxRimStyle.Rib, PxMotifStyle.Wheel, PxWeather.ChaseArcs | PxWeather.Tide, PxGroundStyle.Water,
            null, Emblem_S210, 17);

        private static readonly string[] Emblem_S211 = { "...8AB...", "B..7D8...", "AA56785..", "787B9C65.", "7CD97B586", "776966C79", "6BCD98CC8", "..D56B58A", "...5785.8", "B..7D8...", ".C.9AB..." };
        public static readonly PxDomainSpec S211 = new PxDomainSpec(
            "px-tech-dm_sprite_211", "瀑声·飞瀑域·Falls Roar Field", 1111, true, 14,
            PxRimStyle.Ring, PxMotifStyle.Ash, PxWeather.Vortex | PxWeather.Spiral, PxGroundStyle.Water,
            null, Emblem_S211, 17);

        private static readonly string[] Emblem_S212 = { "..A..8...", "...786...", "89988D6.9", "..DAD5C..", "77B867C7A", "98BA7BAB6", ".65A77C76", "..9C56796", "8.7CB5D8A", "...786...", ".BCBB...." };
        public static readonly PxDomainSpec S212 = new PxDomainSpec(
            "px-tech-dm_sprite_212", "涡流·涡流域·Swirl Field", 1112, true, 14,
            PxRimStyle.Slash, PxMotifStyle.Wave, PxWeather.Spiral | PxWeather.ChaseArcs, PxGroundStyle.Water,
            null, Emblem_S212, 17);

        private static readonly string[] Emblem_S213 = { "....8....", "...7D....", ".8DB..7..", ".6B9889..", "7C976BA6.", "..8B7785D", "..8767CC.", "..DADAA..", "9...5C...", "...7D....", "......A.." };
        public static readonly PxDomainSpec S213 = new PxDomainSpec(
            "px-tech-dm_sprite_213", "潜涡·涡流域·Underwhirl Field", 1113, true, 14,
            PxRimStyle.Ash, PxMotifStyle.Star, PxWeather.ChaseArcs | PxWeather.Tide, PxGroundStyle.Water,
            null, Emblem_S213, 17);

        private static readonly string[] Emblem_S214 = { "..AABBC..", ".AA679ABC", "B67CB5869", "9976B9D8A", "6655D56D8", "DBCC8B589", "AD9BC5B69", "A976BDB.7", "A6778896.", ".AA679ABC", "D.A..8B.." };
        public static readonly PxDomainSpec S214 = new PxDomainSpec(
            "px-tech-dm_sprite_214", "绞水·涡流域·Twisting Water Field", 1114, true, 14,
            PxRimStyle.Petal, PxMotifStyle.Pour, PxWeather.Tide | PxWeather.Ripples, PxGroundStyle.Water,
            null, Emblem_S214, 17);

        private static readonly string[] Emblem_S215 = { "D..8.9BC.", ".896.79B.", "9..5CB96.", "7D556BA69", "6BCDDADC.", "6C9D87CC7", "98B8ADBB7", "99CDA9DD.", "B6.5C68A.", ".896.79B.", "...8..C.." };
        public static readonly PxDomainSpec S215 = new PxDomainSpec(
            "px-tech-dm_sprite_215", "涡轮·涡流域·Vortex Wheel Field", 1115, true, 14,
            PxRimStyle.Wheel, PxMotifStyle.Ash, PxWeather.Tide | PxWeather.Spiral, PxGroundStyle.Water,
            null, Emblem_S215, 17);

        private static readonly string[] Emblem_S216 = { "..B.9.A..", "B.8.7.8AC", "..67D6.7A", "67BDAD658", ".6ACC5BB7", "8DD69CB6D", "8CDD9CA6.", "887B9C658", ".78D6C7.9", "B.8.7.8AC", "...A.9..." };
        public static readonly PxDomainSpec S216 = new PxDomainSpec(
            "px-tech-dm_sprite_216", "潮信·潮汐域·Tide Signal Field", 1116, true, 14,
            PxRimStyle.GoldRay, PxMotifStyle.Wave, PxWeather.Vortex | PxWeather.Ripples, PxGroundStyle.Water,
            null, Emblem_S216, 17);

        private static readonly string[] Emblem_S217 = { ".......BD", "..7...7A.", "....5C.7.", "..9C56C.7", ".B8BCA9..", ".5A7989..", "776A7BAB.", "78C98896.", ".7DB..69B", "..7...7A.", "....8...." };
        public static readonly PxDomainSpec S217 = new PxDomainSpec(
            "px-tech-dm_sprite_217", "涨潮·潮汐域·Rising Tide Field", 1117, true, 14,
            PxRimStyle.Spike, PxMotifStyle.Scales, PxWeather.SkyRain | PxWeather.Ripples, PxGroundStyle.Water,
            null, Emblem_S217, 17);

        private static readonly string[] Emblem_S218 = { "..BB.9...", "..7.7969B", "BA5B57D8A", "A55A989.7", ".65ABD686", ".558AC6D7", ".B876BA69", "67666BA69", ".888D6D..", "..7.7969B", "DC..8A..." };
        public static readonly PxDomainSpec S218 = new PxDomainSpec(
            "px-tech-dm_sprite_218", "落潮·潮汐域·Ebb Field", 1118, true, 14,
            PxRimStyle.Rib, PxMotifStyle.Wave, PxWeather.WheelSpin | PxWeather.Tide, PxGroundStyle.Water,
            null, Emblem_S218, 17);

        private static readonly string[] Emblem_S219 = { "...9A....", "AA6..7.9.", "999D6C58.", "88C9CA586", "..C9B9D7A", "56A9A8D75", ".5ACCA9.7", ".7BD56C7.", ".8D67D.7.", "AA6..7.9.", ".BC.9...." };
        public static readonly PxDomainSpec S219 = new PxDomainSpec(
            "px-tech-dm_sprite_219", "浪涌·海浪域·Swell Field", 1119, true, 14,
            PxRimStyle.Triple, PxMotifStyle.Vortex, PxWeather.Vortex | PxWeather.Ripples, PxGroundStyle.Water,
            null, Emblem_S219, 18);

        private static readonly string[] Emblem_S220 = { ".BC......", ".9..6..8B", ".8D67869B", "6.988CB7.", ".5A8ADB6.", "776ABDBB.", "..C9B995.", ".66BDA58A", "899DB...8", ".9..6..8B", "...9AB.BD" };
        public static readonly PxDomainSpec S220 = new PxDomainSpec(
            "px-tech-dm_sprite_220", "浪峰·海浪域·Wave Crest Field", 1120, true, 14,
            PxRimStyle.Slash, PxMotifStyle.Gold, PxWeather.Ripples | PxWeather.ChaseArcs, PxGroundStyle.Water,
            null, Emblem_S220, 18);

        private static readonly string[] Emblem_S221 = { ".B..8AC..", "B......8.", ".7888D79.", ".666BD65.", "..87A9959", "98BBB9958", "ADDD988..", ".6B9C5796", "995B57969", "B......8.", "..BBB.AB." };
        public static readonly PxDomainSpec S221 = new PxDomainSpec(
            "px-tech-dm_sprite_221", "拍岸·海浪域·Shore Break Field", 1121, true, 14,
            PxRimStyle.Pillar8, PxMotifStyle.Vortex, PxWeather.Wind | PxWeather.Ripples, PxGroundStyle.Water,
            null, Emblem_S221, 18);

        private static readonly string[] Emblem_S222 = { ".CCBB.ABD", "....69A.A", "A6....8AB", "A9CD56C..", ".5559C5D.", "..8CCD685", "876A77859", "A555B99..", "AA988D79B", "....69A.A", "......BCD" };
        public static readonly PxDomainSpec S222 = new PxDomainSpec(
            "px-tech-dm_sprite_222", "暗礁·海浪域·Reef Surge Field", 1122, true, 14,
            PxRimStyle.Wheel, PxMotifStyle.Feathers, PxWeather.ChaseArcs | PxWeather.Inward, PxGroundStyle.Water,
            null, Emblem_S222, 18);

        private static readonly string[] Emblem_S223 = { "DC.9.....", ".....79..", "8.7CB59A.", "8DACA99..", "..CD98CC8", "DBCDC9DC.", "7C97678.7", "95ACADB.7", "BA56CB6..", ".....79..", "..A..8CC." };
        public static readonly PxDomainSpec S223 = new PxDomainSpec(
            "px-tech-dm_sprite_223", "碎浪·海浪域·Breaking Wave Field", 1123, true, 14,
            PxRimStyle.Crack, PxMotifStyle.Crater, PxWeather.ChaseArcs | PxWeather.Spiral, PxGroundStyle.Water,
            null, Emblem_S223, 18);

        private static readonly string[] Emblem_S224 = { "...8AB...", "AAAA5.7.A", "...5CB...", "787BDA58A", "AD9B8CAB.", "6C9656C79", "66ACC56D.", "7D5A98DD.", "...57858.", "AAAA5.7.A", "...8....." };
        public static readonly PxDomainSpec S224 = new PxDomainSpec(
            "px-tech-dm_sprite_224", "覆舟·覆舟域·Capsized Boat Field", 1124, true, 14,
            PxRimStyle.Wave, PxMotifStyle.Rings, PxWeather.Bow | PxWeather.Inward, PxGroundStyle.Water,
            null, Emblem_S224, 18);

        private static readonly string[] Emblem_S225 = { ".....8...", ".99A9A6..", "..67D6..8", "..DA9CB79", "A86A778.7", "8DD75AAB6", ".BC9BD68A", "6.988C658", "..6CB5D.8", ".99A9A6..", "...A.9..." };
        public static readonly PxDomainSpec S225 = new PxDomainSpec(
            "px-tech-dm_sprite_225", "倾盆·覆舟域·Downpour Field", 1125, true, 14,
            PxRimStyle.Rib, PxMotifStyle.Rain, PxWeather.Pour | PxWeather.Ripples, PxGroundStyle.Water,
            null, Emblem_S225, 18);

        private static readonly string[] Emblem_S226 = { "....8....", "C.8958...", "AA98DBD..", ".6B9C5758", "9DD97B58A", "9D986685D", ".5559C5D8", "..D56675.", "....5C.7A", "C.8958...", ".CCB....." };
        public static readonly PxDomainSpec S226 = new PxDomainSpec(
            "px-tech-dm_sprite_226", "水漫·覆舟域·Rising Water Field", 1126, true, 14,
            PxRimStyle.Bell, PxMotifStyle.Web, PxWeather.Tide | PxWeather.Ripples, PxGroundStyle.Water,
            null, Emblem_S226, 18);

        private static readonly string[] Emblem_S227 = { "...ABBCCD", "..7996...", "895B575.8", "997666C.7", "98B867C76", ".5596A589", "A86A7B586", "..9C5BA69", "..67889AB", "..7996...", ".B..8A..." };
        public static readonly PxDomainSpec S227 = new PxDomainSpec(
            "px-tech-dm_sprite_227", "没顶·覆舟域·Overhead Field", 1127, true, 14,
            PxRimStyle.Triple, PxMotifStyle.Slash, PxWeather.Vortex | PxWeather.Spiral, PxGroundStyle.Water,
            null, Emblem_S227, 18);

        private static readonly string[] Emblem_S228 = { "...8.9B..", "..795....", ".88D6C6..", "7D55B99.7", "9D976BA69", "56AA77CC7", "9D976B5D.", "..DAD5C7.", "8..5C686.", "..795....", "..B.9...." };
        public static readonly PxDomainSpec S228 = new PxDomainSpec(
            "px-tech-dm_sprite_228", "沉船·覆舟域·Sunken Hull Field", 1128, true, 14,
            PxRimStyle.Ring, PxMotifStyle.Rings, PxWeather.Ripples, PxGroundStyle.Water,
            null, Emblem_S228, 18);

        private static readonly string[] Emblem_S229 = { "..A.9.AB.", "AA688AABC", "B6.5787.9", ".7BD5B586", "8765D56D.", "676B7BA6D", "87BCCAD7A", "A976B9D8A", "9.7C6C79.", "AA688AABC", "D..8ABA.." };
        public static readonly PxDomainSpec S229 = new PxDomainSpec(
            "px-tech-dm_sprite_229", "洪水·洪域·Flood Field", 1129, true, 14,
            PxRimStyle.Pillar8, PxMotifStyle.Rain, PxWeather.ChaseArcs | PxWeather.Tide, PxGroundStyle.Water,
            null, Emblem_S229, 18);

        private static readonly string[] Emblem_S230 = { ".........", ".9.8D89B.", "9.778D86.", "..9CADB7.", "8CDDDADC8", "88BC878..", "7CD9B9DC8", "99CDAD696", "A6....6.9", ".9.8D89B.", "..AAB.B.." };
        public static readonly PxDomainSpec S230 = new PxDomainSpec(
            "px-tech-dm_sprite_230", "决堤·洪域·Levee Break Field", 1130, true, 14,
            PxRimStyle.Wheel, PxMotifStyle.Bell, PxWeather.Tide | PxWeather.ChaseArcs, PxGroundStyle.Water,
            null, Emblem_S230, 18);

        private static readonly string[] Emblem_S231 = { "D.AA.9...", "C..7868AC", "......969", "955AD575.", "77BCC5BB.", "..8D8B5D7", ".65598C76", "887B989..", "B677D6D8A", "C..7868AC", "......C.." };
        public static readonly PxDomainSpec S231 = new PxDomainSpec(
            "px-tech-dm_sprite_231", "洪峰·洪域·Flood Crest Field", 1131, true, 14,
            PxRimStyle.Petal, PxMotifStyle.Rain, PxWeather.ChaseArcs | PxWeather.Inward, PxGroundStyle.Water,
            null, Emblem_S231, 18);

        private static readonly string[] Emblem_S232 = { "...9A....", "...7D.7A.", "..6CB5.7.", "88C988DD.", "7C9BCA9.7", "DBC698D75", "..8B88CC.", "78C98CB.7", ".7D67D...", "...7D.7A.", ".....8..." };
        public static readonly PxDomainSpec S232 = new PxDomainSpec(
            "px-tech-dm_sprite_232", "涡眼·涡眼域·Whirl Eye Field", 1132, true, 14,
            PxRimStyle.Wave, PxMotifStyle.Bell, PxWeather.Inward | PxWeather.Hidden, PxGroundStyle.Water,
            null, Emblem_S232, 18);

        private static readonly string[] Emblem_S233 = { "..B......", "...78A69B", "BA9DB..7A", "6.98CAA..", "776ABD68A", "5B879CBB.", ".5A867C7A", "676666C..", ".78DB..7.", "...78A69B", "DCC......" };
        public static readonly PxDomainSpec S233 = new PxDomainSpec(
            "px-tech-dm_sprite_233", "渊口·渊潮域·Abyss Mouth Field", 1133, true, 14,
            PxRimStyle.Petal, PxMotifStyle.Pour, PxWeather.Tide | PxWeather.Inward, PxGroundStyle.Water,
            null, Emblem_S233, 19);

        private static readonly string[] Emblem_S234 = { "....8ACC.", "AAA6.7.9.", "9956C6D8.", ".6666B58A", "6BC9B9D76", "7CD8A8958", "A8BCC5BB7", ".7BD5B5D8", ".8DB579A.", "AAA6.7.9.", ".B.9.9..." };
        public static readonly PxDomainSpec S234 = new PxDomainSpec(
            "px-tech-dm_sprite_234", "渊流·渊潮域·Abyss Current Field", 1134, true, 14,
            PxRimStyle.Pillar8, PxMotifStyle.Ash, PxWeather.Inward | PxWeather.Hidden, PxGroundStyle.Water,
            null, Emblem_S234, 19);

        private static readonly string[] Emblem_S235 = { "..BBB.A..", ".9967..8B", ".888DB58A", "A9CDADB79", "66A8ADB69", "9D99AC685", "8CD9BDB6.", ".66BD575.", ".8888D7.9", ".9967..8B", "..BB....." };
        public static readonly PxDomainSpec S235 = new PxDomainSpec(
            "px-tech-dm_sprite_235", "渊压·渊潮域·Abyss Pressure Field", 1135, true, 14,
            PxRimStyle.GoldRay, PxMotifStyle.Wave, PxWeather.Tide | PxWeather.ChaseArcs, PxGroundStyle.Water,
            null, Emblem_S235, 19);

        private static readonly string[] Emblem_S236 = { ".B.9...BD", "C.8....8.", ".7DB5769.", "8DAC56758", ".B87A995.", ".55AB9DC.", "77659CAB.", ".6B9CAA69", "8956CB69B", "C.8....8.", "....8A.B." };
        public static readonly PxDomainSpec S236 = new PxDomainSpec(
            "px-tech-dm_sprite_236", "渊涡·渊潮域·Abyss Whirl Field", 1136, true, 14,
            PxRimStyle.Crack, PxMotifStyle.Star, PxWeather.ChaseArcs | PxWeather.Inward, PxGroundStyle.Water,
            null, Emblem_S236, 19);

        private static readonly string[] Emblem_S237 = { ".BC.9A...", "..8.79A.A", "A67C6C79B", "676B98DD8", ".6559C5D8", "D6ABBDB68", "6B8B8CA69", "A555BDB7.", "999D675..", "..8.79A.A", "..A.9.ABD" };
        public static readonly PxDomainSpec S237 = new PxDomainSpec(
            "px-tech-dm_sprite_237", "渊潮·渊潮域·Abyss Tide Field", 1137, true, 14,
            PxRimStyle.Wave, PxMotifStyle.Pour, PxWeather.Pillars8 | PxWeather.Inward, PxGroundStyle.Water,
            null, Emblem_S237, 19);
    }
}
