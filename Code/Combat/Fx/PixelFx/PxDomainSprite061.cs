using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 一点明灭域061·Tiny Spark Field（px-tech-dm_sprite_061）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「星火」（sprite_061）专属领域；主题：指腹一搓一颗星火慢慢亮暗：星芒沿+星点纹+金底。
    /// 色族 C；盘沿 Spike / 阵纹 Star / 底纹 Soil；气象 Embers|ChaseArcs。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite061 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_061", "一点明灭域·Tiny Spark Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#1A1206"), PxColor.Hex("#33240B"), PxColor.Hex("#4F3810"), PxColor.Hex("#6E5117"), PxColor.Hex("#8F6A1E"), PxColor.Hex("#B88A26"), PxColor.Hex("#D9A62E"),
            PxColor.Hex("#F0C13A"), PxColor.Hex("#FFD44A"), PxColor.Hex("#FFE06A"), PxColor.Hex("#FFEB8E"), PxColor.Hex("#FFF4B8"), PxColor.Hex("#FFFCE0"), PxColor.Hex("#FFFFFF")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 383; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Spike; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Star; } }
        protected override PxWeather Weather { get { return PxWeather.Embers | PxWeather.ChaseArcs; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Soil; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "....A....",
            "....B....",
            "...BCB...",
            "..ABCDA..",
            "ABCDDCBAA",
            "..ABCDA..",
            "...BCB...",
            "....B....",
            "....A....",
            ".........",
            "444444444",
        };
    }
}
