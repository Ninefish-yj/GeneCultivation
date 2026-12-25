using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 凝露137·Dew Bead（px-tech-dm_sprite_137）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「引露」（sprite_137）专属领域；主题：一指点处凝露成珠：细环盘沿+水纹环阵+凝露向心；露珠聚成盘，滴落即散
    /// 色族 O（冰蓝）；盘沿 Ring / 阵纹 Rings / 底纹 Water；气象 Ripples|Inward。水波纹/涡流题材。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite137 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_137", "凝露·Dew Bead", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#0D141B"), PxColor.Hex("#17242F"), PxColor.Hex("#213644"), PxColor.Hex("#2F4C5E"), PxColor.Hex("#436373"), PxColor.Hex("#4E7E96"), PxColor.Hex("#5E97B0"),
            PxColor.Hex("#75B1C8"), PxColor.Hex("#8FC9DC"), PxColor.Hex("#A9DCEB"), PxColor.Hex("#C6ECF4"), PxColor.Hex("#DDF4F9"), PxColor.Hex("#EEFAFC"), PxColor.Hex("#FFFFFF")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 701; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Ring; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Rings; } }
        protected override PxWeather Weather { get { return PxWeather.Ripples | PxWeather.Inward; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Water; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "....5....",
            "...565...",
            "..56765..",
            ".5678B76.",
            ".567BCB6.",
            ".567BCB6.",
            ".5678B76.",
            "..567665.",
            "..566665.",
            "...565...",
            "....5...."
        };
    }
}
