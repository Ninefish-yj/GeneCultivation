using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 贴地烟域076·Wolf Smoke Field（px-tech-dm_sprite_076）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「狼烟」（sprite_076）专属领域；主题：狼烟压低贴地一卷：连波沿+烟网纹+暗烟风缚。
    /// 色族 F；盘沿 Wave / 阵纹 Web / 底纹 Ash；气象 Hidden|Wind|Ripples。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite076 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_076", "贴地烟域·Wolf Smoke Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#141210"), PxColor.Hex("#262220"), PxColor.Hex("#3E3834"), PxColor.Hex("#58504A"), PxColor.Hex("#7A716A"), PxColor.Hex("#6E3A1E"), PxColor.Hex("#9C5228"),
            PxColor.Hex("#C46E34"), PxColor.Hex("#E08A44"), PxColor.Hex("#F2A658"), PxColor.Hex("#FFC070"), PxColor.Hex("#FFDA98"), PxColor.Hex("#FFF0C4"), PxColor.Hex("#FFFDF0")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 428; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Wave; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Web; } }
        protected override PxWeather Weather { get { return PxWeather.Hidden | PxWeather.Wind | PxWeather.Ripples; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Ash; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "....444..",
            "...4554..",
            "..455.44.",
            "..45.554.",
            ".455.5.44",
            ".45.455.4",
            "455.45.54",
            "45.45..54",
            ".44.44.4.",
            ".........",
            "444444444",
        };
    }
}
