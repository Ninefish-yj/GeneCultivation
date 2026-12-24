using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 赤河漫地域018·Molten River Field（px-tech-dm_sprite_018）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「熔河」（sprite_018）专属领域；主题：赤红熔河慢慢淌开：连波盘沿+流注阵纹+裂地底。
    /// 色族 K；盘沿 Wave / 阵纹 Pour / 底纹 Crack；气象 Tide|Embers。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite018 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_018", "赤河漫地域·Molten River Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#140E08"), PxColor.Hex("#2A1C10"), PxColor.Hex("#402A18"), PxColor.Hex("#583A22"), PxColor.Hex("#744C2C"), PxColor.Hex("#966238"), PxColor.Hex("#B87C44"),
            PxColor.Hex("#D89852"), PxColor.Hex("#F0B262"), PxColor.Hex("#FFC878"), PxColor.Hex("#FFDA90"), PxColor.Hex("#FFE8AC"), PxColor.Hex("#FFF4D0"), PxColor.Hex("#FFFDF0")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 254; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Wave; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Pour; } }
        protected override PxWeather Weather { get { return PxWeather.Tide | PxWeather.Embers; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Crack; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            ".........",
            "..AA..AA.",
            ".ABBA.AB.",
            "ABCCBABC.",
            "ABBBCBBB.",
            ".ABBAAB..",
            "..AA.AA..",
            ".........",
            ".AA..AA..",
            "AABBAABB.",
            ".ABBAAB..",
        };
    }
}
