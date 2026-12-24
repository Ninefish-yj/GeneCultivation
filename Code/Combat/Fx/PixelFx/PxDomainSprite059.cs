using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 黑烟呛域059·Coal Smoke Field（px-tech-dm_sprite_059）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「烟煤」（sprite_059）专属领域；主题：半块烟煤黑烟滚呛：灰堆沿+烟网纹+暗烟风。
    /// 色族 F；盘沿 Ash / 阵纹 Web / 底纹 Ash；气象 Hidden|Wind。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite059 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_059", "黑烟呛域·Coal Smoke Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#141210"), PxColor.Hex("#262220"), PxColor.Hex("#3E3834"), PxColor.Hex("#58504A"), PxColor.Hex("#7A716A"), PxColor.Hex("#6E3A1E"), PxColor.Hex("#9C5228"),
            PxColor.Hex("#C46E34"), PxColor.Hex("#E08A44"), PxColor.Hex("#F2A658"), PxColor.Hex("#FFC070"), PxColor.Hex("#FFDA98"), PxColor.Hex("#FFF0C4"), PxColor.Hex("#FFFDF0")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 377; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Ash; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Web; } }
        protected override PxWeather Weather { get { return PxWeather.Hidden | PxWeather.Wind; } }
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
