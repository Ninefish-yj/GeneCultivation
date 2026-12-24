using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 热涡灼域117·Zenith Blaze Field（px-tech-dm_sprite_117）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「天炽」（sprite_117）专属领域；主题：天炽白光退后地面留下热涡：轮齿轮沿+涡纹+螺旋。
    /// 色族 L；盘沿 Wheel / 阵纹 Vortex / 底纹 Scorch；气象 Spiral|Embers。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite117 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_117", "热涡灼域·Zenith Blaze Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#180606"), PxColor.Hex("#300C0A"), PxColor.Hex("#4C120E"), PxColor.Hex("#6C1A14"), PxColor.Hex("#8E221A"), PxColor.Hex("#B42C20"), PxColor.Hex("#D83828"),
            PxColor.Hex("#F54832"), PxColor.Hex("#FF6040"), PxColor.Hex("#FF7A50"), PxColor.Hex("#FF9668"), PxColor.Hex("#FFB486"), PxColor.Hex("#FFD6B0"), PxColor.Hex("#FFF8EA")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 551; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Wheel; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Vortex; } }
        protected override PxWeather Weather { get { return PxWeather.Spiral | PxWeather.Embers; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Scorch; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "....A....",
            ".A..B..A.",
            "..ABABA..",
            ".ABCBCBA.",
            "AABCCCBA.",
            ".ABCBCBA.",
            "..ABABA..",
            ".A..B..A.",
            "....A....",
            ".........",
            "444444444",
        };
    }
}
