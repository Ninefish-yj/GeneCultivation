using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 短炬稳光域064·Wax Torch Field（px-tech-dm_sprite_064）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「蜡炬」（sprite_064）专属领域；主题：一截黄蜡立地火苗笔直：环沿+金纹+心脉。
    /// 色族 G；盘沿 Ring / 阵纹 Gold / 底纹 Soil；气象 Embers|ChaseArcs|Heart。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite064 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_064", "短炬稳光域·Wax Torch Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#1A0F04"), PxColor.Hex("#33200A"), PxColor.Hex("#4F3210"), PxColor.Hex("#6E4816"), PxColor.Hex("#8F5E1C"), PxColor.Hex("#B37822"), PxColor.Hex("#D4962A"),
            PxColor.Hex("#F0B436"), PxColor.Hex("#FFCC44"), PxColor.Hex("#FFD95E"), PxColor.Hex("#FFE47E"), PxColor.Hex("#FFEEA2"), PxColor.Hex("#FFF6CC"), PxColor.Hex("#FFFDEE")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 392; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Ring; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Gold; } }
        protected override PxWeather Weather { get { return PxWeather.Embers | PxWeather.ChaseArcs | PxWeather.Heart; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Soil; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "....A....",
            "...ABA...",
            "...ABA...",
            "..ABCDA..",
            "...ABA...",
            "...ABA...",
            "...ABA...",
            "...ABA...",
            "...ABA...",
            "..AAAAA..",
            ".4444444.",
        };
    }
}
