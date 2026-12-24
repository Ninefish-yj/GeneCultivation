using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 三步遮幕域079·Smoke Screen Field（px-tech-dm_sprite_079）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「烟幕」（sprite_079）专属领域；主题：浓烟铺成幕三步不见人：方墙沿+烟网纹+环波。
    /// 色族 M；盘沿 Wall4 / 阵纹 Web / 底纹 Ash；气象 Hidden|Ripples。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite079 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_079", "三步遮幕域·Smoke Screen Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#1A140A"), PxColor.Hex("#332816"), PxColor.Hex("#4E3E22"), PxColor.Hex("#6B562E"), PxColor.Hex("#8A7040"), PxColor.Hex("#AA8A52"), PxColor.Hex("#C8A466"),
            PxColor.Hex("#E4BE7C"), PxColor.Hex("#FFD494"), PxColor.Hex("#FFE0A8"), PxColor.Hex("#FFEABC"), PxColor.Hex("#FFF2D0"), PxColor.Hex("#FFF8E2"), PxColor.Hex("#FFFDF2")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 437; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Wall4; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Web; } }
        protected override PxWeather Weather { get { return PxWeather.Hidden | PxWeather.Ripples; } }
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
