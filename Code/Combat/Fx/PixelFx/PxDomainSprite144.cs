using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 回澜144·Returning Wave（px-tech-dm_sprite_144）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「回澜」（sprite_144）专属领域；主题：潮退复回：莲瓣盘沿+轮纹+回旋潮弧
    /// 色族 V（碧澜）；盘沿 Petal / 阵纹 Wheel / 底纹 Water；气象 Spiral|Tide|ChaseArcs。水波纹/涡流题材。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite144 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_144", "回澜·Returning Wave", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#0B1417"), PxColor.Hex("#132529"), PxColor.Hex("#1D393D"), PxColor.Hex("#2A5052"), PxColor.Hex("#3B6562"), PxColor.Hex("#448276"), PxColor.Hex("#549C8C"),
            PxColor.Hex("#6DB6A2"), PxColor.Hex("#89CCB6"), PxColor.Hex("#A9DFCB"), PxColor.Hex("#C8ECD9"), PxColor.Hex("#DDF5E7"), PxColor.Hex("#EEFAF2"), PxColor.Hex("#FFFFFF")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 708; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Petal; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Wheel; } }
        protected override PxWeather Weather { get { return PxWeather.Spiral | PxWeather.Tide | PxWeather.ChaseArcs; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Water; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "......55.",
            ".....565.",
            "....5675.",
            "...5675..",
            ".556675..",
            "567665...",
            ".55555...",
            "....5....",
            "...5.....",
            "..5......",
            "........."
        };
    }
}
