using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 群萤绕身域082·Ember Swarm Field（px-tech-dm_sprite_082）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「火萤」（sprite_082）专属领域；主题：指头大火萤绕人打转：星芒沿+星点纹+螺旋。
    /// 色族 G；盘沿 Spike / 阵纹 Star / 底纹 Soil；气象 Embers|Spiral。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite082 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_082", "群萤绕身域·Ember Swarm Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#1A0F04"), PxColor.Hex("#33200A"), PxColor.Hex("#4F3210"), PxColor.Hex("#6E4816"), PxColor.Hex("#8F5E1C"), PxColor.Hex("#B37822"), PxColor.Hex("#D4962A"),
            PxColor.Hex("#F0B436"), PxColor.Hex("#FFCC44"), PxColor.Hex("#FFD95E"), PxColor.Hex("#FFE47E"), PxColor.Hex("#FFEEA2"), PxColor.Hex("#FFF6CC"), PxColor.Hex("#FFFDEE")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 446; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Spike; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Star; } }
        protected override PxWeather Weather { get { return PxWeather.Embers | PxWeather.Spiral; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Soil; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "....A....",
            "....A....",
            "....B....",
            ".A..B..A.",
            "..ABABA..",
            "AABCCCBAA",
            "..ABABA..",
            ".A..B..A.",
            "....B....",
            "....A....",
            "....A....",
        };
    }
}
