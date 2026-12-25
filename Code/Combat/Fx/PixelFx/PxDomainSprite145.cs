using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 归墟145·Return to the Deep（px-tech-dm_sprite_145）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「归墟」（sprite_145）专属领域；主题：万流归墟：莲瓣盘沿+莲阵+涡心归沉
    /// 色族 W（莲青）；盘沿 Petal / 阵纹 Lotus / 底纹 Water；气象 Vortex|Inward|Ripples。水波纹/涡流题材。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite145 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_145", "归墟·Return to the Deep", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#0D1120"), PxColor.Hex("#161C33"), PxColor.Hex("#202945"), PxColor.Hex("#2C3856"), PxColor.Hex("#3D4966"), PxColor.Hex("#4A5F84"), PxColor.Hex("#5C7898"),
            PxColor.Hex("#7591AC"), PxColor.Hex("#90AAC2"), PxColor.Hex("#ADC4D6"), PxColor.Hex("#CBD9E8"), PxColor.Hex("#E2EEF4"), PxColor.Hex("#F1F7F9"), PxColor.Hex("#FFFFFF")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 709; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Petal; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Lotus; } }
        protected override PxWeather Weather { get { return PxWeather.Vortex | PxWeather.Inward | PxWeather.Ripples; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Water; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "..55555..",
            ".5666665.",
            "567...765",
            "56.....65",
            "56.7B7.65",
            "56.....65",
            "567...765",
            ".5666665.",
            "..55555..",
            ".........",
            "........."
        };
    }
}
