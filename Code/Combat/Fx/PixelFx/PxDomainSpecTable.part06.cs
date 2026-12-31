// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。


namespace Code.Combat.Fx.PixelFx
{
    /// <summary>领域规格表（第 6 批，55 条，生成产物勿手改）。</summary>
    internal static partial class PxDomainSpecTable
    {
        private static readonly string[] Emblem_S293 = { "377D6D773", "B3166613B", "108626801", "AB65D56BA", "0333B3330", "DA52D25AD", "A605D506A", "AC1C7C1CA", "143424341", "CD21212DC", "4A85D58A4" };
        public static readonly PxDomainSpec S293 = new PxDomainSpec(
            "px-tech-dm_sprite_293", "驰霆域·Gale Thunder Field", 7051, true, 14,
            PxRimStyle.Crack, PxMotifStyle.Web, PxWeather.Pillars4 | PxWeather.Embers | PxWeather.ChaseArcs, PxGroundStyle.Iron,
            null, Emblem_S293, 23);

        private static readonly string[] Emblem_S294 = { "94A6B6A49", "02B939B20", "BB36663BB", "C88B9B88C", "268050862", "68C5D5C86", "B71ADA17B", "5D1A4A1D5", "57B202B75", "647161746", "9175B5719" };
        public static readonly PxDomainSpec S294 = new PxDomainSpec(
            "px-tech-dm_sprite_294", "穿骨域·Bone Piercer Field", 7058, true, 14,
            PxRimStyle.Slash, PxMotifStyle.Scales, PxWeather.Vortex, PxGroundStyle.Ash,
            null, Emblem_S294, 23);

        private static readonly string[] Emblem_S295 = { "1B34843B1", "026141620", "C2376732C", "2D00500D2", "297A1A792", "1B60D06B1", "C0BDADB0C", "91B272B19", "4D27472D4", "4B2D8D2B4", "40B575B04" };
        public static readonly PxDomainSpec S295 = new PxDomainSpec(
            "px-tech-dm_sprite_295", "霆原域·Thunder Prairie Field", 7065, true, 14,
            PxRimStyle.Petal, PxMotifStyle.Ash, PxWeather.TopFlash | PxWeather.Embers | PxWeather.ChaseArcs, PxGroundStyle.Scorch,
            null, Emblem_S295, 23);

        private static readonly string[] Emblem_S296 = { "1406C6041", "B7BA6AB7B", "D657D756D", "920B0B029", "52B232B25", "D57DDD75D", "068000860", "68A2D2A86", "45CBBBC54", "99CBCBC99", "C62D0D26C" };
        public static readonly PxDomainSpec S296 = new PxDomainSpec(
            "px-tech-dm_sprite_296", "心雷域·Heart Thunder Field", 7072, true, 14,
            PxRimStyle.GoldRay, PxMotifStyle.Lotus, PxWeather.Wind, PxGroundStyle.Crack,
            null, Emblem_S296, 23);

        private static readonly string[] Emblem_S297 = { "672797276", "420222024", "8B4CDC4B8", "8C22C22C8", "303C7C303", "3947D7493", "4056A6504", "923979329", "307555703", "A1A9B9A1A", "0691B1960" };
        public static readonly PxDomainSpec S297 = new PxDomainSpec(
            "px-tech-dm_sprite_297", "殛天域·Sky Thunderbolt Field", 7079, true, 14,
            PxRimStyle.Triple, PxMotifStyle.Bone, PxWeather.LightRain, PxGroundStyle.Ash,
            null, Emblem_S297, 23);

        private static readonly string[] Emblem_S298 = { "91A444A19", "A144D441A", "34D626D43", "552181255", "59D333D95", "6A52D25A6", "D8592958D", "454828454", "204BAB402", "8874B4788", "C12AAA21C" };
        public static readonly PxDomainSpec S298 = new PxDomainSpec(
            "px-tech-dm_sprite_298", "余电域·Lingering Current Field", 7086, true, 14,
            PxRimStyle.Pillar8, PxMotifStyle.Glyphs, PxWeather.SkyRain, PxGroundStyle.Iron,
            null, Emblem_S298, 23);

        private static readonly string[] Emblem_S299 = { "52D2A2D25", "B47C7C74B", "909131909", "423878324", "DC6B7B6CD", "28C9D9C82", "8125C5218", "24B8D8B42", "968999869", "644747446", "4CC2D2CC4" };
        public static readonly PxDomainSpec S299 = new PxDomainSpec(
            "px-tech-dm_sprite_299", "归元域·Return to Origin Field", 7093, true, 14,
            PxRimStyle.Feather, PxMotifStyle.Bell, PxWeather.WheelSpin, PxGroundStyle.Crack,
            null, Emblem_S299, 23);

        private static readonly string[] Emblem_S300 = { "6368B8636", "218717812", "07D898D70", "265191562", "B972B279B", "0DA8D8AD0", "1D88A88D1", "49C999C94", "391333193", "C2A1A1A2C", "BB7D6D7BB" };
        public static readonly PxDomainSpec S300 = new PxDomainSpec(
            "px-tech-dm_sprite_300", "静电域·Static Jolt Field", 7100, true, 14,
            PxRimStyle.Wave, PxMotifStyle.Crater, PxWeather.TriArcs, PxGroundStyle.Scorch,
            null, Emblem_S300, 23);

        private static readonly string[] Emblem_S301 = { "525484525", "1B44C44B1", "A6BDBDB6A", "175515571", "072787270", "A707D707A", "D3711173D", "8AC747CA8", "193CCC391", "7D84248D7", "980282089" };
        public static readonly PxDomainSpec S301 = new PxDomainSpec(
            "px-tech-dm_sprite_301", "电毛域·Hair Trigger Field", 7107, true, 14,
            PxRimStyle.Ash, PxMotifStyle.Rain, PxWeather.ChaseArcs, PxGroundStyle.Iron,
            null, Emblem_S301, 23);

        private static readonly string[] Emblem_S302 = { "CA63436AC", "801A2A108", "872666278", "762A1A267", "981A9A189", "1A33D33A1", "B3C787C3B", "D3742473D", "3446D6443", "218B3B812", "B853D358B" };
        public static readonly PxDomainSpec S302 = new PxDomainSpec(
            "px-tech-dm_sprite_302", "蛰针域·Sting Needle Field", 7114, true, 14,
            PxRimStyle.Wheel, PxMotifStyle.Strata, PxWeather.Tide, PxGroundStyle.Ash,
            null, Emblem_S302, 23);

        private static readonly string[] Emblem_S303 = { "98B969B89", "7A5ACA5A7", "980111089", "908161809", "937D8D739", "CABBDBBAC", "8D4BAB4D8", "6B61116B6", "4AD0D0DA4", "770949077", "298A2A892" };
        public static readonly PxDomainSpec S303 = new PxDomainSpec(
            "px-tech-dm_sprite_303", "麻线域·Nerve Thread Field", 7121, true, 14,
            PxRimStyle.Wall4, PxMotifStyle.Feathers, PxWeather.Bow, PxGroundStyle.Scorch,
            null, Emblem_S303, 23);

        private static readonly string[] Emblem_S304 = { "D4BB4BB4D", "571D9D175", "C6D141D6C", "514A8A415", "491848194", "CD5BDB5DC", "C7C565C7C", "D8014108D", "9ADB4BDA9", "017484710", "3AAB2BAA3" };
        public static readonly PxDomainSpec S304 = new PxDomainSpec(
            "px-tech-dm_sprite_304", "电芒域·Faint Glimmer Field", 7128, true, 14,
            PxRimStyle.Flame, PxMotifStyle.Wheel, PxWeather.Pillars4 | PxWeather.Embers | PxWeather.ChaseArcs, PxGroundStyle.Crack,
            null, Emblem_S304, 23);

        private static readonly string[] Emblem_S305 = { "421C5C124", "587D6D785", "63AA6AA36", "D8D656D8D", "711030117", "1932D2391", "706BBB607", "3B6D9D6B3", "62A2D2A26", "7A22622A7", "BBB3D3BBB" };
        public static readonly PxDomainSpec S305 = new PxDomainSpec(
            "px-tech-dm_sprite_305", "电屑域·Spark Mote Field", 7135, true, 14,
            PxRimStyle.Rib, PxMotifStyle.Star, PxWeather.Vortex, PxGroundStyle.Ash,
            null, Emblem_S305, 23);

        private static readonly string[] Emblem_S306 = { "8008C8008", "836484638", "420CAC024", "73B6C6B37", "7BCB5BCB7", "5080D0805", "A6AD6DA6A", "3AAD3DAA3", "8B83838B8", "743131347", "D5858585D" };
        public static readonly PxDomainSpec S306 = new PxDomainSpec(
            "px-tech-dm_sprite_306", "磁屑域·Magnetic Dust Field", 7142, true, 14,
            PxRimStyle.Spike, PxMotifStyle.Wave, PxWeather.TopFlash | PxWeather.Embers | PxWeather.ChaseArcs, PxGroundStyle.Iron,
            null, Emblem_S306, 23);

        private static readonly string[] Emblem_S307 = { "653272356", "319111913", "573999375", "22C828C22", "C81ABA18C", "C447D744C", "B1CC4CC1B", "3CB343BC3", "07A9B9A70", "10C727C01", "D6733376D" };
        public static readonly PxDomainSpec S307 = new PxDomainSpec(
            "px-tech-dm_sprite_307", "磁石域·Lodestone Field", 7149, true, 14,
            PxRimStyle.Bell, PxMotifStyle.Slash, PxWeather.Wind, PxGroundStyle.Crack,
            null, Emblem_S307, 23);

        private static readonly string[] Emblem_S308 = { "D6528256D", "470333074", "034292430", "BA9B8B9AB", "736181637", "D3C7D7C3D", "CB3A1A3BC", "626C8C626", "9856B6589", "2395A5932", "78AA8AA87" };
        public static readonly PxDomainSpec S308 = new PxDomainSpec(
            "px-tech-dm_sprite_308", "鸣丝域·Humming Wire Field", 7156, true, 14,
            PxRimStyle.Ring, PxMotifStyle.Glyphs, PxWeather.LightRain, PxGroundStyle.Scorch,
            null, Emblem_S308, 23);

        private static readonly string[] Emblem_S309 = { "9B7C2C7B9", "884C4C488", "8B54045B8", "8C12021C8", "37A010A73", "6C68D86C6", "456727654", "482383284", "7591B1957", "264C7C462", "534777435" };
        public static readonly PxDomainSpec S309 = new PxDomainSpec(
            "px-tech-dm_sprite_309", "余麻域·Lingering Tingle Field", 7163, true, 14,
            PxRimStyle.Crack, PxMotifStyle.Rings, PxWeather.SkyRain, PxGroundStyle.Iron,
            null, Emblem_S309, 23);

        private static readonly string[] Emblem_S310 = { "384505483", "2BC5B5CB2", "A841B148A", "8339A9338", "A8D797D8A", "788BDB887", "BB9D2D9BB", "D9A040A9D", "631757136", "379151973", "D6B303B6D" };
        public static readonly PxDomainSpec S310 = new PxDomainSpec(
            "px-tech-dm_sprite_310", "弧光域·Arc Glow Field", 7170, true, 14,
            PxRimStyle.Slash, PxMotifStyle.Voids, PxWeather.Spiral, PxGroundStyle.Ash,
            null, Emblem_S310, 23);

        private static readonly string[] Emblem_S311 = { "98A8C8A89", "0D9A8A9D0", "A298A892A", "B0470740B", "45AB5BA54", "2B25D52B2", "AA8C8C8AA", "DC9A7A9CD", "4B47974B4", "567171765", "654DDD456" };
        public static readonly PxDomainSpec S311 = new PxDomainSpec(
            "px-tech-dm_sprite_311", "闪粉域·Glitter Fleck Field", 7177, true, 14,
            PxRimStyle.Petal, PxMotifStyle.Throne, PxWeather.Ripples, PxGroundStyle.Scorch,
            null, Emblem_S311, 23);

        private static readonly string[] Emblem_S312 = { "A5426245A", "7B5CDC5B7", "1371D1731", "87A2B2A78", "136646631", "9562D2659", "DC1AAA1CD", "7131D1317", "866BDB668", "D4104014D", "403909304" };
        public static readonly PxDomainSpec S312 = new PxDomainSpec(
            "px-tech-dm_sprite_312", "电絮域·Downy Charge Field", 7184, true, 14,
            PxRimStyle.GoldRay, PxMotifStyle.Web, PxWeather.ChaseArcs, PxGroundStyle.Crack,
            null, Emblem_S312, 23);

        private static readonly string[] Emblem_S313 = { "7D45654D7", "AC04140CA", "AB55355BA", "DD94949DD", "6A31213A6", "8915D5198", "872A1A278", "0C48184C0", "54BDBDB45", "B1D292D1B", "9AB343BA9" };
        public static readonly PxDomainSpec S313 = new PxDomainSpec(
            "px-tech-dm_sprite_313", "星电域·Starlet Bolt Field", 7191, true, 14,
            PxRimStyle.Triple, PxMotifStyle.Scales, PxWeather.Tide, PxGroundStyle.Ash,
            null, Emblem_S313, 23);

        private static readonly string[] Emblem_S314 = { "15BC2CB51", "916121619", "10CCBCC01", "767929767", "AAA080AAA", "085DDD580", "D5822285D", "311A4A113", "34AA9AA43", "112121211", "31AD8DA13" };
        public static readonly PxDomainSpec S314 = new PxDomainSpec(
            "px-tech-dm_sprite_314", "麻酥域·Nerve Tingle Field", 7198, true, 14,
            PxRimStyle.Pillar8, PxMotifStyle.Gold, PxWeather.Bow, PxGroundStyle.Iron,
            null, Emblem_S314, 23);

        private static readonly string[] Emblem_S315 = { "22C414C22", "9803A3089", "70AD9DA07", "99CA6AC99", "C71D7D17C", "5D12D21D5", "A139A931A", "921515129", "7B60706B7", "2812B2182", "D92D7D29D" };
        public static readonly PxDomainSpec S315 = new PxDomainSpec(
            "px-tech-dm_sprite_315", "细丝电域·Fine Wire Field", 7205, true, 14,
            PxRimStyle.Feather, PxMotifStyle.Star, PxWeather.Pillars4 | PxWeather.Embers | PxWeather.ChaseArcs, PxGroundStyle.Crack,
            null, Emblem_S315, 23);

        private static readonly string[] Emblem_S316 = { "412DDD214", "726838627", "86BB9BB68", "C4052504C", "277818772", "1197D7911", "D4B131B4D", "1A04540A1", "C5B3D3B5C", "C3067603C", "5AAC9CAA5" };
        public static readonly PxDomainSpec S316 = new PxDomainSpec(
            "px-tech-dm_sprite_316", "铁粉域·Iron Powder Field", 7212, true, 14,
            PxRimStyle.Wave, PxMotifStyle.Bone, PxWeather.Vortex, PxGroundStyle.Scorch,
            null, Emblem_S316, 23);

        private static readonly string[] Emblem_S317 = { "834B2B438", "100606001", "341303143", "161A8A161", "91D7C7D19", "6CA5D5AC6", "5CBC7CBC5", "02D2B2D20", "2A14941A2", "252939252", "427A6A724" };
        public static readonly PxDomainSpec S317 = new PxDomainSpec(
            "px-tech-dm_sprite_317", "电流域·Faint Current Field", 7219, true, 14,
            PxRimStyle.Ash, PxMotifStyle.Meander, PxWeather.TopFlash | PxWeather.Embers | PxWeather.ChaseArcs, PxGroundStyle.Iron,
            null, Emblem_S317, 23);

        private static readonly string[] Emblem_S318 = { "7B3C7C3B7", "656BAB656", "5D92029D5", "C2D424D2C", "A7A4B4A7A", "DDC0D0CDD", "041CBC140", "533686335", "A0562650A", "925212529", "85D5A5D58" };
        public static readonly PxDomainSpec S318 = new PxDomainSpec(
            "px-tech-dm_sprite_318", "电弧域·Slim Arc Field", 7226, true, 14,
            PxRimStyle.Wheel, PxMotifStyle.Vortex, PxWeather.Wind, PxGroundStyle.Ash,
            null, Emblem_S318, 23);

        private static readonly string[] Emblem_S319 = { "272818272", "543838345", "935454539", "3305B5033", "1B16461B1", "7665D5667", "7D54245D7", "206030602", "C0745470C", "555A4A555", "AB83938BA" };
        public static readonly PxDomainSpec S319 = new PxDomainSpec(
            "px-tech-dm_sprite_319", "雨前闪域·Pre-Rain Gleam Field", 7233, true, 14,
            PxRimStyle.Wall4, PxMotifStyle.Crater, PxWeather.LightRain, PxGroundStyle.Iron,
            null, Emblem_S319, 23);

        private static readonly string[] Emblem_S320 = { "09D353D90", "1D74547D1", "2341D1432", "6D82D28D6", "939B8B939", "4759D9574", "661121166", "32A8D8A23", "821323128", "200525002", "AAC191CAA" };
        public static readonly PxDomainSpec S320 = new PxDomainSpec(
            "px-tech-dm_sprite_320", "闷雷域·Distant Rumble Field", 7240, true, 14,
            PxRimStyle.Flame, PxMotifStyle.Rain, PxWeather.SkyRain, PxGroundStyle.Crack,
            null, Emblem_S320, 23);

        private static readonly string[] Emblem_S321 = { "8C2AAA2C8", "663D1D366", "6CC161CC6", "0D74D47D0", "D549A945D", "A634D436A", "81CA1AC18", "078B9B870", "96D0D0D69", "04DB8BD40", "798B0B897" };
        public static readonly PxDomainSpec S321 = new PxDomainSpec(
            "px-tech-dm_sprite_321", "灯芯电域·Wick Charge Field", 7247, true, 14,
            PxRimStyle.Rib, PxMotifStyle.Pour, PxWeather.Spiral, PxGroundStyle.Scorch,
            null, Emblem_S321, 23);

        private static readonly string[] Emblem_S322 = { "B0756570B", "968A5A869", "821C5C128", "B13CCC31B", "772353277", "D683D386D", "483060384", "931DBD139", "333989333", "AC62626CA", "091676190" };
        public static readonly PxDomainSpec S322 = new PxDomainSpec(
            "px-tech-dm_sprite_322", "续明域·Persistent Glow Field", 7254, true, 14,
            PxRimStyle.Spike, PxMotifStyle.Web, PxWeather.Ripples, PxGroundStyle.Iron,
            null, Emblem_S322, 23);

        private static readonly string[] Emblem_S323 = { "A3444443A", "066B4B660", "5C4ACA4C5", "0881B1880", "9A93439A9", "4420D0244", "584D0D485", "6B33033B6", "BAD898DAB", "2B00300B2", "67A3D3A76" };
        public static readonly PxDomainSpec S323 = new PxDomainSpec(
            "px-tech-dm_sprite_323", "燧石电域·Flint Zap Field", 7261, true, 14,
            PxRimStyle.Bell, PxMotifStyle.Wheel, PxWeather.Embers, PxGroundStyle.Ash,
            null, Emblem_S323, 23);

        private static readonly string[] Emblem_S324 = { "0114A4110", "5463B3645", "A7DC9CD7A", "93C747C39", "703D2D307", "BCA9D9ACB", "42B484B24", "D6560656D", "BBC898CBB", "DA6B4B6AD", "88C1B1C88" };
        public static readonly PxDomainSpec S324 = new PxDomainSpec(
            "px-tech-dm_sprite_324", "引薪电域·Kindling Spark Field", 7268, true, 14,
            PxRimStyle.Ring, PxMotifStyle.Ash, PxWeather.Column, PxGroundStyle.Scorch,
            null, Emblem_S324, 23);

        private static readonly string[] Emblem_S325 = { "91C2C2C19", "359050953", "8468B8648", "90D272D09", "5BB4B4BB5", "D183D381D", "C6485846C", "BCBB9BBCB", "467BDB764", "66DDCDD66", "B4DB4BD4B" };
        public static readonly PxDomainSpec S325 = new PxDomainSpec(
            "px-tech-dm_sprite_325", "电痕域·Scar Current Field", 7275, true, 14,
            PxRimStyle.Crack, PxMotifStyle.Lotus, PxWeather.Bow, PxGroundStyle.Crack,
            null, Emblem_S325, 23);

        private static readonly string[] Emblem_S326 = { "570B6B075", "178181871", "63D6B6D36", "816D9D618", "9225D5229", "2092D2902", "426141624", "A842A248A", "D0DC5CD0D", "7CD383DC7", "2A62526A2" };
        public static readonly PxDomainSpec S326 = new PxDomainSpec(
            "px-tech-dm_sprite_326", "残电域·Afterglow Spark Field", 7282, true, 14,
            PxRimStyle.Slash, PxMotifStyle.Slash, PxWeather.Pillars4 | PxWeather.Embers | PxWeather.ChaseArcs, PxGroundStyle.Ash,
            null, Emblem_S326, 23);

        private static readonly string[] Emblem_S327 = { "7C16061C7", "409A2A904", "68D9A9D86", "C4B282B4C", "CB3A0A3BC", "6052D2506", "134DBD431", "082010280", "641CCC146", "CCC010CCC", "3841C1483" };
        public static readonly PxDomainSpec S327 = new PxDomainSpec(
            "px-tech-dm_sprite_327", "雾电域·Mist Charge Field", 7289, true, 14,
            PxRimStyle.Petal, PxMotifStyle.Glyphs, PxWeather.Vortex, PxGroundStyle.Iron,
            null, Emblem_S327, 23);

        private static readonly string[] Emblem_S328 = { "8388B8838", "0A7C2C7A0", "895585598", "CDBCBCBDC", "BDA080ADB", "B534D435B", "367404763", "8859A9588", "C4D8D8D4C", "A681B186A", "43DCBCD34" };
        public static readonly PxDomainSpec S328 = new PxDomainSpec(
            "px-tech-dm_sprite_328", "湿电域·Damp Current Field", 7296, true, 14,
            PxRimStyle.GoldRay, PxMotifStyle.Bell, PxWeather.TopFlash | PxWeather.Embers | PxWeather.ChaseArcs, PxGroundStyle.Crack,
            null, Emblem_S328, 23);

        private static readonly string[] Emblem_S329 = { "646161646", "67C050C76", "619333916", "B24A7A42B", "0C61C16C0", "832DDD238", "078DCD870", "02DBDBD20", "BD99899DB", "DB96169BD", "610686016" };
        public static readonly PxDomainSpec S329 = new PxDomainSpec(
            "px-tech-dm_sprite_329", "游丝电域·Gossamer Wire Field", 7303, true, 14,
            PxRimStyle.Triple, PxMotifStyle.Crater, PxWeather.Wind, PxGroundStyle.Scorch,
            null, Emblem_S329, 23);

        private static readonly string[] Emblem_S330 = { "5C01010C5", "391929193", "B8556558B", "317D8D713", "306242603", "31D6D6D13", "829868928", "4D13D31D4", "7539C9357", "704A6A407", "913373319" };
        public static readonly PxDomainSpec S330 = new PxDomainSpec(
            "px-tech-dm_sprite_330", "细线电域·Thread Wire Field", 7310, true, 14,
            PxRimStyle.Pillar8, PxMotifStyle.Throne, PxWeather.LightRain, PxGroundStyle.Iron,
            null, Emblem_S330, 23);

        private static readonly string[] Emblem_S331 = { "4C21B12C4", "8341A1438", "685848586", "CAA707AAC", "AC4D5D4CA", "B388D883B", "D14C9C41D", "906D0D609", "271707172", "C9A1D1A9C", "138888831" };
        public static readonly PxDomainSpec S331 = new PxDomainSpec(
            "px-tech-dm_sprite_331", "磁钱域·Lodestone Coin Field", 7317, true, 14,
            PxRimStyle.Feather, PxMotifStyle.Strata, PxWeather.SkyRain, PxGroundStyle.Ash,
            null, Emblem_S331, 23);

        private static readonly string[] Emblem_S332 = { "DA53835AD", "4C42724C4", "DB1C2C1BD", "03DACAD30", "C2B606B2C", "5435D5345", "A0CB5BC0A", "8A92029A8", "7907C7097", "6125D5216", "C415B514C" };
        public static readonly PxDomainSpec S332 = new PxDomainSpec(
            "px-tech-dm_sprite_332", "铁屑域·Iron Filing Field", 7324, true, 14,
            PxRimStyle.Wave, PxMotifStyle.Feathers, PxWeather.Spiral, PxGroundStyle.Scorch,
            null, Emblem_S332, 23);

        private static readonly string[] Emblem_S333 = { "0DD000DD0", "277252772", "A8392938A", "18A646A81", "670636076", "B30BDB03B", "B3259523B", "209B0B902", "9A46064A9", "D6A7B7A6D", "1D07B70D1" };
        public static readonly PxDomainSpec S333 = new PxDomainSpec(
            "px-tech-dm_sprite_333", "串电域·域·Chain Zap Field", 7331, true, 14,
            PxRimStyle.Ash, PxMotifStyle.Gold, PxWeather.Ripples, PxGroundStyle.Crack,
            null, Emblem_S333, 23);

        private static readonly string[] Emblem_S334 = { "538A8A835", "1067A7601", "45C4A4C54", "911050119", "DD45554DD", "C144D441C", "551262155", "D89A5A98D", "428040824", "1880A0881", "0DCC1CCD0" };
        public static readonly PxDomainSpec S334 = new PxDomainSpec(
            "px-tech-dm_sprite_334", "跳电域·Leap Spark Field", 7338, true, 14,
            PxRimStyle.Wheel, PxMotifStyle.Star, PxWeather.Embers, PxGroundStyle.Ash,
            null, Emblem_S334, 23);

        private static readonly string[] Emblem_S335 = { "930A3A039", "09AA8AA90", "4D8C1C8D4", "0669C9660", "151D0D151", "98A4D4A89", "D684B486D", "693575396", "5D57D75D5", "50B898B05", "D9260629D" };
        public static readonly PxDomainSpec S335 = new PxDomainSpec(
            "px-tech-dm_sprite_335", "电萤域·Glow Spark Field", 7345, true, 14,
            PxRimStyle.Wall4, PxMotifStyle.Wave, PxWeather.Column, PxGroundStyle.Iron,
            null, Emblem_S335, 23);

        private static readonly string[] Emblem_S336 = { "6C68D86C6", "2BC424CB2", "542444245", "54C868C45", "69B121B96", "17A7D7A71", "A6D3D3D6A", "125A3A521", "939606939", "B52D6D25B", "687CDC786" };
        public static readonly PxDomainSpec S336 = new PxDomainSpec(
            "px-tech-dm_sprite_336", "电雨域·Shower Spark Field", 7352, true, 14,
            PxRimStyle.Flame, PxMotifStyle.Slash, PxWeather.Inward, PxGroundStyle.Crack,
            null, Emblem_S336, 23);

        private static readonly string[] Emblem_S337 = { "132C1C231", "001636100", "43B181B34", "6D67D76D6", "C7B6B6B7C", "13A9D9A31", "345010543", "B5017105B", "588C3C885", "47BA6AB74", "1C14441C1" };
        public static readonly PxDomainSpec S337 = new PxDomainSpec(
            "px-tech-dm_sprite_337", "电罗域·Wire Snare Field", 7359, true, 14,
            PxRimStyle.Rib, PxMotifStyle.Vortex, PxWeather.WheelSpin, PxGroundStyle.Scorch,
            null, Emblem_S337, 23);

        private static readonly string[] Emblem_S338 = { "B6184816B", "76DC6CD67", "B14B2B41B", "D8237328D", "CCABBBACC", "D6A5D5A6D", "8D1B9B1D8", "178ADA871", "A35B3B53A", "994B7B499", "310D7D013" };
        public static readonly PxDomainSpec S338 = new PxDomainSpec(
            "px-tech-dm_sprite_338", "网丝域·Web Current Field", 7366, true, 14,
            PxRimStyle.Spike, PxMotifStyle.Rings, PxWeather.Vortex, PxGroundStyle.Iron,
            null, Emblem_S338, 23);

        private static readonly string[] Emblem_S339 = { "C1B3B3B1C", "161B4B161", "A4529254A", "746242647", "9C5A0A5C9", "5202D2025", "02D232D20", "091D0D190", "090292090", "3051D1503", "3C24542C3" };
        public static readonly PxDomainSpec S339 = new PxDomainSpec(
            "px-tech-dm_sprite_339", "符纸电域·Talisman Charge Field", 7373, true, 14,
            PxRimStyle.Bell, PxMotifStyle.Voids, PxWeather.TopFlash | PxWeather.Embers | PxWeather.ChaseArcs, PxGroundStyle.Ash,
            null, Emblem_S339, 23);

        private static readonly string[] Emblem_S340 = { "0333B3330", "414525414", "C2517152C", "314A0A413", "6A69996A6", "8A9CDC9A8", "C7D111D7C", "515060515", "371929173", "0BC999CB0", "1B91C19B1" };
        public static readonly PxDomainSpec S340 = new PxDomainSpec(
            "px-tech-dm_sprite_340", "燃符电域·Ignited Sigil Field", 7380, true, 14,
            PxRimStyle.Ring, PxMotifStyle.Pour, PxWeather.Wind, PxGroundStyle.Scorch,
            null, Emblem_S340, 23);

        private static readonly string[] Emblem_S341 = { "363ABA363", "845898548", "C43CDC34C", "61B878B16", "662C8C266", "2A3ADA3A2", "6C16461C6", "936B1B639", "980343089", "24B515B42", "969121969" };
        public static readonly PxDomainSpec S341 = new PxDomainSpec(
            "px-tech-dm_sprite_341", "炭红电域·Ember Current Field", 7387, true, 14,
            PxRimStyle.Crack, PxMotifStyle.Web, PxWeather.LightRain, PxGroundStyle.Crack,
            null, Emblem_S341, 23);

        private static readonly string[] Emblem_S342 = { "926DBD629", "B3529253B", "238ACA832", "770949077", "D9457549D", "7241D1427", "514676415", "963494369", "0C9A4A9C0", "119C7C911", "A4D3A3D4A" };
        public static readonly PxDomainSpec S342 = new PxDomainSpec(
            "px-tech-dm_sprite_342", "炭爆电域·Crack Zap Field", 7394, true, 14,
            PxRimStyle.Slash, PxMotifStyle.Scales, PxWeather.SkyRain, PxGroundStyle.Ash,
            null, Emblem_S342, 23);

        private static readonly string[] Emblem_S343 = { "A3A333A3A", "B3876783B", "6940C0496", "6DCB0BCD6", "9BC626CB9", "0A3CDC3A0", "08A848A80", "7AC727CA7", "5231A1325", "BD7D0D7DB", "9082A2809" };
        public static readonly PxDomainSpec S343 = new PxDomainSpec(
            "px-tech-dm_sprite_343", "轻烟电域·Haze Current Field", 7401, true, 14,
            PxRimStyle.Petal, PxMotifStyle.Gold, PxWeather.Spiral, PxGroundStyle.Iron,
            null, Emblem_S343, 23);

        private static readonly string[] Emblem_S344 = { "8373D3738", "42C959C24", "A6B212B6A", "4579D9754", "3A2C9C2A3", "DD6ADA6DD", "82D131D28", "8B34D43B8", "155B6B551", "B9625269B", "7D39A93D7" };
        public static readonly PxDomainSpec S344 = new PxDomainSpec(
            "px-tech-dm_sprite_344", "烟幕电域·Veil Spark Field", 7408, true, 14,
            PxRimStyle.GoldRay, PxMotifStyle.Lotus, PxWeather.Ripples, PxGroundStyle.Crack,
            null, Emblem_S344, 23);

        private static readonly string[] Emblem_S345 = { "AC51015CA", "BD52425DB", "2AC818CA2", "BDB101BDB", "4C40704C4", "BB5BDB5BB", "39C3A3C93", "1B46164B1", "74A171A47", "CA81218AC", "4D6DDD6D4" };
        public static readonly PxDomainSpec S345 = new PxDomainSpec(
            "px-tech-dm_sprite_345", "蛰针雨域·Sting Barrage Field", 7415, true, 14,
            PxRimStyle.Triple, PxMotifStyle.Bone, PxWeather.Embers, PxGroundStyle.Scorch,
            null, Emblem_S345, 23);

        private static readonly string[] Emblem_S346 = { "5C8CBC8C5", "1867D7681", "818161818", "A1A373A1A", "9117B7119", "7B41D14B7", "8DABCBAD8", "6592B2956", "9CD363DC9", "32D101D23", "5BA6C6AB5" };
        public static readonly PxDomainSpec S346 = new PxDomainSpec(
            "px-tech-dm_sprite_346", "电毛团域·Puff Charge Field", 7422, true, 14,
            PxRimStyle.Pillar8, PxMotifStyle.Meander, PxWeather.Column, PxGroundStyle.Iron,
            null, Emblem_S346, 23);

        private static readonly string[] Emblem_S347 = { "531CAC135", "801B2B108", "4C8C6C8C4", "7075B5707", "702A3A207", "8209D9028", "21A252A12", "5DA333AD5", "191373191", "769505967", "905313509" };
        public static readonly PxDomainSpec S347 = new PxDomainSpec(
            "px-tech-dm_sprite_347", "溜电域·Sliding Spark Field", 7429, true, 14,
            PxRimStyle.Feather, PxMotifStyle.Bell, PxWeather.Inward, PxGroundStyle.Ash,
            null, Emblem_S347, 23);
    }
}
