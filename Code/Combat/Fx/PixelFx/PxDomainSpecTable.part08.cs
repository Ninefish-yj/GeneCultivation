// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。


namespace Code.Combat.Fx.PixelFx
{
    /// <summary>领域规格表（第 8 批，33 条，生成产物勿手改）。</summary>
    internal static partial class PxDomainSpecTable
    {
        private static readonly string[] Emblem_S403 = { "6B8CBC8B6", "1D58685D1", "6CB383BC6", "C3511153C", "81D818D18", "D1B3D3B1D", "66AB4BA66", "610555016", "7B64846B7", "4367A7634", "374141473" };
        public static readonly PxDomainSpec S403 = new PxDomainSpec(
            "px-tech-dm_sprite_403", "忘川电域·Forgetful Flow Field", 7821, true, 14,
            PxRimStyle.Bell, PxMotifStyle.Slash, PxWeather.WheelSpin, PxGroundStyle.Scorch,
            null, Emblem_S403, 23);

        private static readonly string[] Emblem_S404 = { "AD58385DA", "885D1D588", "B0B3A3B0B", "8BBD6DBB8", "3A64446A3", "D937D739D", "9979C9799", "7460D0647", "157464751", "01B7D7B10", "93D9C9D39" };
        public static readonly PxDomainSpec S404 = new PxDomainSpec(
            "px-tech-dm_sprite_404", "炉心电域·Furnace Heart Field", 7828, true, 14,
            PxRimStyle.Ring, PxMotifStyle.Glyphs, PxWeather.TriArcs, PxGroundStyle.Iron,
            null, Emblem_S404, 23);

        private static readonly string[] Emblem_S405 = { "75B313B57", "8BA4B4AB8", "B5D989D5B", "38A535A83", "258BAB852", "0635D5360", "91AA2AA19", "C3138313C", "0B25852B0", "0351A1530", "19BB1BB91" };
        public static readonly PxDomainSpec S405 = new PxDomainSpec(
            "px-tech-dm_sprite_405", "炉鸣电域·Furnace Peal Field", 7835, true, 14,
            PxRimStyle.Crack, PxMotifStyle.Bell, PxWeather.ChaseArcs, PxGroundStyle.Ash,
            null, Emblem_S405, 23);

        private static readonly string[] Emblem_S406 = { "C1347431C", "5D50805D5", "D835A538D", "C33A7A33C", "693141396", "9997D7999", "DB1C0C1BD", "A9915199A", "7D8B9B8D7", "5CB404BC5", "492060294" };
        public static readonly PxDomainSpec S406 = new PxDomainSpec(
            "px-tech-dm_sprite_406", "余烬电域·Lingering Ash Field", 7842, true, 14,
            PxRimStyle.Slash, PxMotifStyle.Crater, PxWeather.Tide, PxGroundStyle.Iron,
            null, Emblem_S406, 23);

        private static readonly string[] Emblem_S407 = { "2D8B4B8D2", "638868836", "84A9D9A48", "428545824", "27AC4CA72", "A0ABDBA0A", "446121644", "2047D7402", "A9655569A", "C8153518C", "329969923" };
        public static readonly PxDomainSpec S407 = new PxDomainSpec(
            "px-tech-dm_sprite_407", "残雷域·Remnant Thunder Field", 7849, true, 14,
            PxRimStyle.Petal, PxMotifStyle.Throne, PxWeather.Bow, PxGroundStyle.Crack,
            null, Emblem_S407, 23);

        private static readonly string[] Emblem_S408 = { "07C505C70", "3ABD7DBA3", "C7856587C", "69D4C4D96", "6B5B5B5B6", "0527D7250", "835171538", "218212812", "D835B538D", "2627A7262", "526626625" };
        public static readonly PxDomainSpec S408 = new PxDomainSpec(
            "px-tech-dm_sprite_408", "原电域·Primordial Charge Field", 7856, true, 14,
            PxRimStyle.GoldRay, PxMotifStyle.Strata, PxWeather.Pillars4 | PxWeather.Embers | PxWeather.ChaseArcs, PxGroundStyle.Scorch,
            null, Emblem_S408, 23);

        private static readonly string[] Emblem_S409 = { "188CCC881", "AD88588DA", "10A575A01", "C3342433C", "B6360636B", "215BDB512", "0162D2610", "BA28D82AB", "A125D521A", "423D9D324", "926CDC629" };
        public static readonly PxDomainSpec S409 = new PxDomainSpec(
            "px-tech-dm_sprite_409", "万川电域·Ten Thousand Currents Field", 7863, true, 14,
            PxRimStyle.Triple, PxMotifStyle.Feathers, PxWeather.Vortex, PxGroundStyle.Iron,
            null, Emblem_S409, 23);

        private static readonly string[] Emblem_S410 = { "436090634", "92A828A29", "0C01610C0", "A4A757A4A", "6D5A9A5D6", "8757D7578", "97BA3AB79", "0042B2400", "0A16061A0", "19DBCBD91", "B564D465B" };
        public static readonly PxDomainSpec S410 = new PxDomainSpec(
            "px-tech-dm_sprite_410", "电祖域·Ancestral Current Field", 7870, true, 14,
            PxRimStyle.Pillar8, PxMotifStyle.Gold, PxWeather.TopFlash | PxWeather.Embers | PxWeather.ChaseArcs, PxGroundStyle.Ash,
            null, Emblem_S410, 23);

        private static readonly string[] Emblem_S411 = { "143353341", "7D9C7C9D7", "271232172", "2298B8922", "6C87178C6", "43A8D8A34", "D0610160D", "AD06660DA", "D39DAD93D", "A7939397A", "804434408" };
        public static readonly PxDomainSpec S411 = new PxDomainSpec(
            "px-tech-dm_sprite_411", "祖海域·Ancestral Sea Field", 7877, true, 14,
            PxRimStyle.Feather, PxMotifStyle.Star, PxWeather.Wind, PxGroundStyle.Scorch,
            null, Emblem_S411, 23);

        private static readonly string[] Emblem_S412 = { "985484589", "927A6A729", "A4740474A", "84B848B48", "74A393A47", "B3BDDDB3B", "472DAD274", "D7B5C5B7D", "455393554", "2014A4102", "941343149" };
        public static readonly PxDomainSpec S412 = new PxDomainSpec(
            "px-tech-dm_sprite_412", "太初域·Primordial One Field", 7884, true, 14,
            PxRimStyle.Wave, PxMotifStyle.Wave, PxWeather.LightRain, PxGroundStyle.Crack,
            null, Emblem_S412, 23);

        private static readonly string[] Emblem_S413 = { "D862B268D", "024505420", "445DAD544", "B6673766B", "590DAD095", "5537D7355", "264D8D462", "A4495944A", "9C4CAC4C9", "C634B436C", "CDDC4CDDC" };
        public static readonly PxDomainSpec S413 = new PxDomainSpec(
            "px-tech-dm_sprite_413", "无尽电域·Endless Current Field", 7891, true, 14,
            PxRimStyle.Ash, PxMotifStyle.Slash, PxWeather.SkyRain, PxGroundStyle.Ash,
            null, Emblem_S413, 23);

        private static readonly string[] Emblem_S414 = { "C71B1B17C", "A1C6B6C1A", "2C59D95C2", "074545470", "AC09D90CA", "034DDD430", "A5156515A", "ADC414CDA", "85B9A9B58", "C6090906C", "446595644" };
        public static readonly PxDomainSpec S414 = new PxDomainSpec(
            "px-tech-dm_sprite_414", "天威电域·Sky Majesty Field", 7898, true, 14,
            PxRimStyle.Wheel, PxMotifStyle.Vortex, PxWeather.Spiral, PxGroundStyle.Iron,
            null, Emblem_S414, 23);

        private static readonly string[] Emblem_S415 = { "1423C3241", "1C60D06C1", "125434521", "AB6BCB6BA", "991626199", "81C6D6C18", "AB46564BA", "275494572", "826070628", "7B9A9A9B7", "425919524" };
        public static readonly PxDomainSpec S415 = new PxDomainSpec(
            "px-tech-dm_sprite_415", "蛰龙电域·Slumbering Dragon Field", 7905, true, 14,
            PxRimStyle.Wall4, PxMotifStyle.Rings, PxWeather.Ripples, PxGroundStyle.Crack,
            null, Emblem_S415, 23);

        private static readonly string[] Emblem_S416 = { "5DC656CD5", "844AAA448", "504414405", "78CA7AC87", "BA95159AB", "3AC8D8CA3", "C9391939C", "52C9D9C25", "800080008", "D51A0A15D", "011C9C110" };
        public static readonly PxDomainSpec S416 = new PxDomainSpec(
            "px-tech-dm_sprite_416", "灭世电域·World Devastator Field", 7912, true, 14,
            PxRimStyle.Flame, PxMotifStyle.Voids, PxWeather.ChaseArcs, PxGroundStyle.Scorch,
            null, Emblem_S416, 23);

        private static readonly string[] Emblem_S417 = { "50A8A8A05", "60BB4BB06", "1B97B79B1", "1D16861D1", "572323275", "8604D4068", "7803C3087", "62AD4DA26", "541D2D145", "D440C044D", "472565274" };
        public static readonly PxDomainSpec S417 = new PxDomainSpec(
            "px-tech-dm_sprite_417", "末雷域·Final Thunder Field", 7919, true, 14,
            PxRimStyle.Rib, PxMotifStyle.Pour, PxWeather.Tide, PxGroundStyle.Iron,
            null, Emblem_S417, 23);

        private static readonly string[] Emblem_S418 = { "0C92529C0", "06C4A4C60", "682DAD286", "0B45454B0", "838080838", "4362D2634", "D9313139D", "19A606A91", "783959387", "497747794", "856878658" };
        public static readonly PxDomainSpec S418 = new PxDomainSpec(
            "px-tech-dm_sprite_418", "雷鞭域·Thunder Whip Field", 7926, true, 14,
            PxRimStyle.Spike, PxMotifStyle.Web, PxWeather.Bow, PxGroundStyle.Ash,
            null, Emblem_S418, 23);

        private static readonly string[] Emblem_S419 = { "43C6A6C34", "1C4BDB4C1", "017CBC710", "669070966", "474505474", "19D6D6D91", "A3A050A3A", "7DDACADD7", "714323417", "3D4C1C4D3", "2441B1442" };
        public static readonly PxDomainSpec S419 = new PxDomainSpec(
            "px-tech-dm_sprite_419", "雷蛇域·Thunder Serpent Field", 7933, true, 14,
            PxRimStyle.Bell, PxMotifStyle.Scales, PxWeather.Pillars4 | PxWeather.Embers | PxWeather.ChaseArcs, PxGroundStyle.Scorch,
            null, Emblem_S419, 23);

        private static readonly string[] Emblem_S420 = { "B7869687B", "7AA7B7AA7", "3B53A35B3", "847141748", "8886B6888", "6ABCDCBA6", "D76B2B67D", "546636645", "334A0A433", "5091A1905", "C7B434B7C" };
        public static readonly PxDomainSpec S420 = new PxDomainSpec(
            "px-tech-dm_sprite_420", "雷蟒域·Thunder Python Field", 7940, true, 14,
            PxRimStyle.Ring, PxMotifStyle.Gold, PxWeather.Vortex, PxGroundStyle.Crack,
            null, Emblem_S420, 23);

        private static readonly string[] Emblem_S421 = { "D008D800D", "70CC6CC07", "A0A7A7A0A", "4AD020DA4", "5A04D40A5", "5474D4745", "852545258", "22CB5BC22", "5B36463B5", "8DB7A7BD8", "C3B2C2B3C" };
        public static readonly PxDomainSpec S421 = new PxDomainSpec(
            "px-tech-dm_sprite_421", "雷蛟域·Thunder Jiao Field", 7947, true, 14,
            PxRimStyle.Crack, PxMotifStyle.Lotus, PxWeather.TopFlash | PxWeather.Embers | PxWeather.ChaseArcs, PxGroundStyle.Ash,
            null, Emblem_S421, 23);

        private static readonly string[] Emblem_S422 = { "DD23D32DD", "9DBA6ABD9", "63B373B36", "B0D808D0B", "61A080A16", "B3A3D3A3B", "3B33A33B3", "D5032305D", "B10B7B01B", "B992C299B", "2A01610A2" };
        public static readonly PxDomainSpec S422 = new PxDomainSpec(
            "px-tech-dm_sprite_422", "雷轮域·Thunder Wheel Field", 7954, true, 14,
            PxRimStyle.Slash, PxMotifStyle.Bone, PxWeather.Wind, PxGroundStyle.Iron,
            null, Emblem_S422, 23);

        private static readonly string[] Emblem_S423 = { "944898449", "50D3B3D05", "9A6D3D6A9", "DD75357DD", "B9597959B", "D637D736D", "8572D2758", "477202774", "685393586", "11CD6DC11", "016919610" };
        public static readonly PxDomainSpec S423 = new PxDomainSpec(
            "px-tech-dm_sprite_423", "雷翼域·Thunder Wing Field", 7961, true, 14,
            PxRimStyle.Petal, PxMotifStyle.Meander, PxWeather.LightRain, PxGroundStyle.Crack,
            null, Emblem_S423, 23);

        private static readonly string[] Emblem_S424 = { "85AC8CA58", "63D848D36", "7A45C54A7", "4087C7804", "5C85D58C5", "8A8CDC8A8", "C92DDD29C", "D4DD2DD4D", "48A6A6A84", "49C9B9C94", "DB8A1A8BD" };
        public static readonly PxDomainSpec S424 = new PxDomainSpec(
            "px-tech-dm_sprite_424", "雷幕域·Thunder Curtain Field", 7968, true, 14,
            PxRimStyle.GoldRay, PxMotifStyle.Bell, PxWeather.SkyRain, PxGroundStyle.Scorch,
            null, Emblem_S424, 23);

        private static readonly string[] Emblem_S425 = { "9C46464C9", "DD93039DD", "564020465", "AD12621DA", "6C50705C6", "C32ADA23C", "2068C8602", "9DC393CD9", "5B5CAC5B5", "16B2B2B61", "CB99299BC" };
        public static readonly PxDomainSpec S425 = new PxDomainSpec(
            "px-tech-dm_sprite_425", "雷牢域·Thunder Prison Field", 7975, true, 14,
            PxRimStyle.Triple, PxMotifStyle.Crater, PxWeather.Spiral, PxGroundStyle.Iron,
            null, Emblem_S425, 23);

        private static readonly string[] Emblem_S426 = { "725313527", "8625D5268", "3D87278D3", "A6412146A", "B359B953B", "2842D2482", "5D4B7B4D5", "11A626A11", "887787788", "2C99C99C2", "910C1C019" };
        public static readonly PxDomainSpec S426 = new PxDomainSpec(
            "px-tech-dm_sprite_426", "万雷听令域·All Thunders Obey Field", 7982, true, 14,
            PxRimStyle.Pillar8, PxMotifStyle.Rain, PxWeather.Ripples, PxGroundStyle.Ash,
            null, Emblem_S426, 23);

        private static readonly string[] Emblem_S427 = { "C8A191A8C", "C1882881C", "204606402", "C4DB1BD4C", "DA8A7A8AD", "C891D198C", "494545494", "9096A6909", "250585052", "B7475747B", "797BBB797" };
        public static readonly PxDomainSpec S427 = new PxDomainSpec(
            "px-tech-dm_sprite_427", "火鞭域·Fire Whip Field", 7989, true, 14,
            PxRimStyle.Feather, PxMotifStyle.Pour, PxWeather.Embers, PxGroundStyle.Soil,
            null, Emblem_S427, 3);

        private static readonly string[] Emblem_S428 = { "D2991992D", "27D525D72", "23A020A32", "8C36563C8", "DC48084CD", "CBD5D5DBC", "3A71117A3", "A0B6B6B0A", "49C7B7C94", "5D02120D5", "6213D3126" };
        public static readonly PxDomainSpec S428 = new PxDomainSpec(
            "px-tech-dm_sprite_428", "焰蛇域·Flame Serpent Field", 7996, true, 14,
            PxRimStyle.Wave, PxMotifStyle.Feathers, PxWeather.Column, PxGroundStyle.Crack,
            null, Emblem_S428, 6);

        private static readonly string[] Emblem_S429 = { "2DD969DD2", "2D2A2A2D2", "79A070A97", "746C0C647", "A765D567A", "6820D0286", "D467D764D", "5D76A67D5", "818999818", "0A61116A0", "3B08880B3" };
        public static readonly PxDomainSpec S429 = new PxDomainSpec(
            "px-tech-dm_sprite_429", "焚蟒域·Inferno Python Field", 8003, true, 14,
            PxRimStyle.Ash, PxMotifStyle.Wheel, PxWeather.Bow, PxGroundStyle.Crack,
            null, Emblem_S429, 9);

        private static readonly string[] Emblem_S430 = { "0D32B23D0", "359B7B953", "2161B1612", "244C2C442", "A2290922A", "720BDB027", "12B484B21", "5DA2B2AD5", "383D8D383", "764545467", "8AA292AA8" };
        public static readonly PxDomainSpec S430 = new PxDomainSpec(
            "px-tech-dm_sprite_430", "炎蛟域·Blaze Jiao Field", 8010, true, 14,
            PxRimStyle.Wheel, PxMotifStyle.Ash, PxWeather.Pillars4 | PxWeather.Embers | PxWeather.ChaseArcs, PxGroundStyle.Scorch,
            null, Emblem_S430, 2);

        private static readonly string[] Emblem_S431 = { "5A86068A5", "B4904094B", "190D1D091", "4CC1B1CC4", "09A2D2A90", "1244D4421", "84A010A48", "D57ACA75D", "827ABA728", "81CC5CC18", "D285A582D" };
        public static readonly PxDomainSpec S431 = new PxDomainSpec(
            "px-tech-dm_sprite_431", "火轮域·Fire Wheel Field", 8017, true, 14,
            PxRimStyle.Wall4, PxMotifStyle.Wave, PxWeather.Vortex, PxGroundStyle.Scorch,
            null, Emblem_S431, 4);

        private static readonly string[] Emblem_S432 = { "44A858A44", "C9394939C", "6646D6466", "D2939392D", "A84A0A48A", "1590D0951", "39B696B93", "41A656A14", "462909264", "3CD363DC3", "095D4D590" };
        public static readonly PxDomainSpec S432 = new PxDomainSpec(
            "px-tech-dm_sprite_432", "焰翼域·Flame Wing Field", 8024, true, 14,
            PxRimStyle.Flame, PxMotifStyle.Slash, PxWeather.TopFlash | PxWeather.Embers | PxWeather.ChaseArcs, PxGroundStyle.Ash,
            null, Emblem_S432, 12);

        private static readonly string[] Emblem_S433 = { "A6D373D6A", "426D5D624", "B40DCD04B", "857DBD758", "C52A1A25C", "526BDB625", "4BC575CB4", "606888606", "2B76C67B2", "D0535350D", "CAD0C0DAC" };
        public static readonly PxDomainSpec S433 = new PxDomainSpec(
            "px-tech-dm_sprite_433", "炎幕域·Inferno Veil Field", 8031, true, 14,
            PxRimStyle.Rib, PxMotifStyle.Glyphs, PxWeather.Wind, PxGroundStyle.Ash,
            null, Emblem_S433, 1);

        private static readonly string[] Emblem_S434 = { "14BBCBB41", "B5144415B", "BD34443DB", "DC64646CD", "468575864", "C776D677C", "8D9A7A9D8", "78BCCCB87", "DD91219DD", "377C7C773", "13C8C8C31" };
        public static readonly PxDomainSpec S434 = new PxDomainSpec(
            "px-tech-dm_sprite_434", "火牢域·Fire Prison Field", 8038, true, 14,
            PxRimStyle.Spike, PxMotifStyle.Bell, PxWeather.LightRain, PxGroundStyle.Iron,
            null, Emblem_S434, 10);

        private static readonly string[] Emblem_S435 = { "692717296", "380232083", "765B7B567", "422949224", "A57B2B75A", "6A3BDB3A6", "062373260", "9A7B4B7A9", "79A202A97", "431C1C134", "451373154" };
        public static readonly PxDomainSpec S435 = new PxDomainSpec(
            "px-tech-dm_sprite_435", "万火听令域·All Flames Obey Field", 8045, true, 14,
            PxRimStyle.Bell, PxMotifStyle.Voids, PxWeather.SkyRain, PxGroundStyle.Soil,
            null, Emblem_S435, 7);
    }
}
