using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 漫潮141·Spreading Tide（px-tech-dm_sprite_141）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「漫潮」（sprite_141）专属领域；主题：三重潮线层层漫开：三重盘沿+浪纹+外推潮
    /// 色族 S（深海）；盘沿 Triple / 阵纹 Wave / 底纹 Water；气象 Tide|Ripples|Inward。水波纹/涡流题材。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite141 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_141", "漫潮·Spreading Tide", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#0A121E"), PxColor.Hex("#102033"), PxColor.Hex("#17304A"), PxColor.Hex("#214460"), PxColor.Hex("#2E5870"), PxColor.Hex("#386E86"), PxColor.Hex("#45869C"),
            PxColor.Hex("#5A9FB2"), PxColor.Hex("#74B7C6"), PxColor.Hex("#93CDD8"), PxColor.Hex("#B4E0E6"), PxColor.Hex("#D2EFF0"), PxColor.Hex("#EAF7F7"), PxColor.Hex("#FFFFFF")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 705; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Triple; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Wave; } }
        protected override PxWeather Weather { get { return PxWeather.Tide | PxWeather.Ripples | PxWeather.Inward; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Water; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            ".........",
            ".5555555.",
            "566666665",
            ".5555555.",
            ".6666666.",
            "677777776",
            ".5555555.",
            ".6666666.",
            ".7777777.",
            ".........",
            "........."
        };
    }
}
