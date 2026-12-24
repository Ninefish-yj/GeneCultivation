using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 烟网域080·Smoke Weave Field（px-tech-dm_sprite_080）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「烟罗」（sprite_080）专属领域；主题：浓烟搓成罗网网眼藏火屑：裂口沿+网纹+伏火。
    /// 色族 I；盘沿 Crack / 阵纹 Web / 底纹 Ash；气象 Hidden|Embers。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite080 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_080", "烟网域·Smoke Weave Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#16070E"), PxColor.Hex("#2C0D18"), PxColor.Hex("#451226"), PxColor.Hex("#631934"), PxColor.Hex("#852344"), PxColor.Hex("#AB2C52"), PxColor.Hex("#D03862"),
            PxColor.Hex("#F0486E"), PxColor.Hex("#FF6078"), PxColor.Hex("#FF7C88"), PxColor.Hex("#FF9898"), PxColor.Hex("#FFB8B0"), PxColor.Hex("#FFD8CC"), PxColor.Hex("#FFF2EA")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 440; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Crack; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Web; } }
        protected override PxWeather Weather { get { return PxWeather.Hidden | PxWeather.Embers; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Ash; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "A..A..A..",
            ".A.A.A...",
            "..AAA....",
            "AAAABAAA.",
            "..AAABA..",
            ".A.A.BAA.",
            "A..A..BA.",
            "....A..A.",
            "...A.....",
            ".........",
            "444444444",
        };
    }
}
