using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 一线潜流140·Undertow Line（px-tech-dm_sprite_140）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「潜针」（sprite_140）专属领域；主题：一线极窄水刃贴地潜行：斜切盘沿+涡纹+旋潜气象
    /// 色族 R（青碧）；盘沿 Slash / 阵纹 Vortex / 底纹 Water；气象 Spiral|ChaseArcs。水波纹/涡流题材。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite140 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_140", "一线潜流·Undertow Line", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#0A1515"), PxColor.Hex("#112424"), PxColor.Hex("#183533"), PxColor.Hex("#224B46"), PxColor.Hex("#325F57"), PxColor.Hex("#3A7A6C"), PxColor.Hex("#499382"),
            PxColor.Hex("#61AE9A"), PxColor.Hex("#7CC6AC"), PxColor.Hex("#9CDCC2"), PxColor.Hex("#BCECD8"), PxColor.Hex("#D9F4E8"), PxColor.Hex("#EDFAF3"), PxColor.Hex("#FFFFFF")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 704; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Slash; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Vortex; } }
        protected override PxWeather Weather { get { return PxWeather.Spiral | PxWeather.ChaseArcs; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Water; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "....5....",
            "....5....",
            "....5....",
            ".555B555.",
            "567BBB765",
            ".555B555.",
            "....5....",
            "....5....",
            "....5....",
            ".........",
            "........."
        };
    }
}
