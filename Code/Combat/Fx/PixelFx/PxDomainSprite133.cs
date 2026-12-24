using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 四方归火域133·Myriad Flames Return Field（px-tech-dm_sprite_133）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「万炎」（sprite_133）专属领域；主题：万点星火自四方归来落成无声光雨常润之场（归雨一击属 AoE，不入域）。
    /// 色族 C；盘沿 GoldRay / 阵纹 Star / 底纹 GoldDust；气象 Inward|LightRain|ChaseArcs|Embers。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite133 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_133", "四方归火域·Myriad Flames Return Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#1A1206"), PxColor.Hex("#33240B"), PxColor.Hex("#4F3810"), PxColor.Hex("#6E5117"), PxColor.Hex("#8F6A1E"), PxColor.Hex("#B88A26"), PxColor.Hex("#D9A62E"),
            PxColor.Hex("#F0C13A"), PxColor.Hex("#FFD44A"), PxColor.Hex("#FFE06A"), PxColor.Hex("#FFEB8E"), PxColor.Hex("#FFF4B8"), PxColor.Hex("#FFFCE0"), PxColor.Hex("#FFFFFF")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 599; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.GoldRay; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Star; } }
        protected override PxWeather Weather { get { return PxWeather.Inward | PxWeather.LightRain | PxWeather.ChaseArcs | PxWeather.Embers; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.GoldDust; } }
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
