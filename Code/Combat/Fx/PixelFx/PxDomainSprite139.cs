using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 蚀流139·Seeping Flow（px-tech-dm_sprite_139）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「渗蚀」（sprite_139）专属领域；主题：水汽沿缝渗蚀：斜切盘沿+回纹渗路+湿风+蚀裂底
    /// 色族 Q（深靛）；盘沿 Slash / 阵纹 Meander / 底纹 Crack；气象 Wind|Ripples。水波纹/涡流题材。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite139 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_139", "蚀流·Seeping Flow", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#0C101C"), PxColor.Hex("#151B2E"), PxColor.Hex("#1E2740"), PxColor.Hex("#2A3552"), PxColor.Hex("#3A4462"), PxColor.Hex("#475A7C"), PxColor.Hex("#567290"),
            PxColor.Hex("#6E8CA4"), PxColor.Hex("#89A6BC"), PxColor.Hex("#A6C0D2"), PxColor.Hex("#C4D9E6"), PxColor.Hex("#DCEBF2"), PxColor.Hex("#EEF6F9"), PxColor.Hex("#FFFFFF")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 703; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Slash; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Meander; } }
        protected override PxWeather Weather { get { return PxWeather.Wind | PxWeather.Ripples; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Crack; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            ".5555555.",
            ".5.....5.",
            ".5.666.5.",
            ".5.6..5..",
            ".5.6.666.",
            ".5.6.6...",
            ".5.6.666.",
            ".5.6..5..",
            ".5.666.5.",
            ".5.....5.",
            ".5555555."
        };
    }
}
