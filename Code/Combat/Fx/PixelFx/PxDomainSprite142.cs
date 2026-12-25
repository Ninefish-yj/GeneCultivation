using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 沉渊142·Sunken Abyss（px-tech-dm_sprite_142）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「沉渊」（sprite_142）专属领域；主题：沉渊压在盘心：环沿收束+涡纹+向心深压
    /// 色族 T（墨渊）；盘沿 Ring / 阵纹 Vortex / 底纹 Water；气象 Inward|Vortex|Spiral。水波纹/涡流题材。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite142 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_142", "沉渊·Sunken Abyss", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#080D16"), PxColor.Hex("#0F1726"), PxColor.Hex("#162438"), PxColor.Hex("#1F3348"), PxColor.Hex("#2C4256"), PxColor.Hex("#365568"), PxColor.Hex("#456B7C"),
            PxColor.Hex("#5A8494"), PxColor.Hex("#769EB0"), PxColor.Hex("#96BAC8"), PxColor.Hex("#B7D6DE"), PxColor.Hex("#D3EAEE"), PxColor.Hex("#ECF6F7"), PxColor.Hex("#FFFFFF")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 706; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Ring; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Vortex; } }
        protected override PxWeather Weather { get { return PxWeather.Inward | PxWeather.Vortex | PxWeather.Spiral; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Water; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "..55555..",
            ".5666665.",
            ".56...65.",
            ".56.7.65.",
            "..56B65..",
            "..56765..",
            ".56.7.65.",
            ".56...65.",
            ".5666665.",
            "..55555..",
            "........."
        };
    }
}
