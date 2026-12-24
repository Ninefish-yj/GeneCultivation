using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 掌心暖意域077·Lingering Warmth Field（px-tech-dm_sprite_077）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「余温」（sprite_077）专属领域；主题：死灰最後余温暖伤：环沿+莲纹+金屑心脉。
    /// 色族 H；盘沿 Ring / 阵纹 Lotus / 底纹 GoldDust；气象 Embers|Heart。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite077 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_077", "掌心暖意域·Lingering Warmth Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#1C1712"), PxColor.Hex("#322A20"), PxColor.Hex("#4A3E30"), PxColor.Hex("#655644"), PxColor.Hex("#85735C"), PxColor.Hex("#A88460"), PxColor.Hex("#C8A478"),
            PxColor.Hex("#E6C494"), PxColor.Hex("#F5D8AC"), PxColor.Hex("#FFE4C0"), PxColor.Hex("#FFEED6"), PxColor.Hex("#FFF6E6"), PxColor.Hex("#FFFCF4"), PxColor.Hex("#FFFFFF")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 431; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Ring; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Lotus; } }
        protected override PxWeather Weather { get { return PxWeather.Embers | PxWeather.Heart; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.GoldDust; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "...AA....",
            "..ABBA...",
            ".A.CC.A..",
            ".ABCDCBA.",
            ".ABC.CBA.",
            ".ABCDCBA.",
            ".ABC.CBA.",
            ".ABCDCBA.",
            "..AAAAA..",
            ".4.....4.",
            "444444444",
        };
    }
}
