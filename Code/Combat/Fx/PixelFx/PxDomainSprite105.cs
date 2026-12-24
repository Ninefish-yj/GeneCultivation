using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 白蟒横域105·Blazing Python Field（px-tech-dm_sprite_105）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「炽蟒」（sprite_105）专属领域；主题：炎蟒转白只沿一个方向碾：斜切沿+鳞纹+热浪。
    /// 色族 L；盘沿 Slash / 阵纹 Scales / 底纹 Scorch；气象 Embers|ChaseArcs|Tide。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite105 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_105", "白蟒横域·Blazing Python Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#180606"), PxColor.Hex("#300C0A"), PxColor.Hex("#4C120E"), PxColor.Hex("#6C1A14"), PxColor.Hex("#8E221A"), PxColor.Hex("#B42C20"), PxColor.Hex("#D83828"),
            PxColor.Hex("#F54832"), PxColor.Hex("#FF6040"), PxColor.Hex("#FF7A50"), PxColor.Hex("#FF9668"), PxColor.Hex("#FFB486"), PxColor.Hex("#FFD6B0"), PxColor.Hex("#FFF8EA")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 515; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Slash; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Scales; } }
        protected override PxWeather Weather { get { return PxWeather.Embers | PxWeather.ChaseArcs | PxWeather.Tide; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Scorch; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "..AAA....",
            ".A...A...",
            ".A.C.A...",
            ".A..AA...",
            "..AAAA...",
            "....A....",
            "...AAA...",
            "..A...A..",
            "..A...A..",
            "..AAAAA..",
            ".........",
        };
    }
}
