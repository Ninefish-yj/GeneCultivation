using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 聚流138·Gathering Stream（px-tech-dm_sprite_138）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「汇流」（sprite_138）专属领域；主题：万流归聚：连波盘沿+水纹阵+浅潮外推；水往低处汇成一片
    /// 色族 P（湖蓝）；盘沿 Wave / 阵纹 Wave / 底纹 Water；气象 Tide|Ripples。水波纹/涡流题材。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite138 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_138", "聚流·Gathering Stream", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#0B1620"), PxColor.Hex("#122636"), PxColor.Hex("#1A384E"), PxColor.Hex("#264E66"), PxColor.Hex("#376377"), PxColor.Hex("#3E7E96"), PxColor.Hex("#4C96AC"),
            PxColor.Hex("#61AEBE"), PxColor.Hex("#7CC4D0"), PxColor.Hex("#9CD6DC"), PxColor.Hex("#BCE5E6"), PxColor.Hex("#D6F0F0"), PxColor.Hex("#ECF8F8"), PxColor.Hex("#FFFFFF")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 702; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Wave; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Wave; } }
        protected override PxWeather Weather { get { return PxWeather.Tide | PxWeather.Ripples; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Water; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "5...5...5",
            "55..5..55",
            ".55.6.55.",
            "..56765..",
            "...575...",
            "...5B5...",
            "..56765..",
            "..56665..",
            ".55.6.55.",
            ".5....5..",
            "5......5."
        };
    }
}
