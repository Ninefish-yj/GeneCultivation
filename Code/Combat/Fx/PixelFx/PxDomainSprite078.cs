using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 缕烟呛眼域078·Light Smoke Field（px-tech-dm_sprite_078）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「轻烟」（sprite_078）专属领域；主题：一撮烟火拢成轻烟：连波沿+环纹+暗烟风。
    /// 色族 D；盘沿 Wave / 阵纹 Rings / 底纹 Ash；气象 Hidden|Wind。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite078 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_078", "缕烟呛眼域·Light Smoke Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#14100E"), PxColor.Hex("#2A2320"), PxColor.Hex("#423A34"), PxColor.Hex("#5A5048"), PxColor.Hex("#766A60"), PxColor.Hex("#8E3A22"), PxColor.Hex("#B44E2A"),
            PxColor.Hex("#D8703C"), PxColor.Hex("#EF9250"), PxColor.Hex("#FFAE64"), PxColor.Hex("#FFC87E"), PxColor.Hex("#FFDCA0"), PxColor.Hex("#FFF0C8"), PxColor.Hex("#FFFCEC")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 434; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Wave; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Rings; } }
        protected override PxWeather Weather { get { return PxWeather.Hidden | PxWeather.Wind; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Ash; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "....444..",
            "...4554..",
            "..455.44.",
            "..45.554.",
            ".455.5.44",
            ".45.455.4",
            "455.45.54",
            "45.45..54",
            ".44.44.4.",
            ".........",
            "444444444",
        };
    }
}
