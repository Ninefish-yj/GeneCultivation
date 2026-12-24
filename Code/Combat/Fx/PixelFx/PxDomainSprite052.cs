using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 乍明一域052·Lamp Bloom Field（px-tech-dm_sprite_052）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「灯花」（sprite_052）专属领域；主题：灯芯结朵灯花贴额乍明：莲瓣沿+莲纹+心脉。
    /// 色族 G；盘沿 Petal / 阵纹 Lotus / 底纹 Soil；气象 Embers|Heart。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite052 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_052", "乍明一域·Lamp Bloom Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#1A0F04"), PxColor.Hex("#33200A"), PxColor.Hex("#4F3210"), PxColor.Hex("#6E4816"), PxColor.Hex("#8F5E1C"), PxColor.Hex("#B37822"), PxColor.Hex("#D4962A"),
            PxColor.Hex("#F0B436"), PxColor.Hex("#FFCC44"), PxColor.Hex("#FFD95E"), PxColor.Hex("#FFE47E"), PxColor.Hex("#FFEEA2"), PxColor.Hex("#FFF6CC"), PxColor.Hex("#FFFDEE")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 356; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Petal; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Lotus; } }
        protected override PxWeather Weather { get { return PxWeather.Embers | PxWeather.Heart; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Soil; } }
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
