using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 热潮涨落域041·Crucible Tide Field（px-tech-dm_sprite_041）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「炉潮」（sprite_041）专属领域；主题：炉里热潮一波接一波：连波沿+浪纹+涨落环波。
    /// 色族 K；盘沿 Wave / 阵纹 Wave / 底纹 Iron；气象 Tide|Ripples|Embers。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite041 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_041", "热潮涨落域·Crucible Tide Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#140E08"), PxColor.Hex("#2A1C10"), PxColor.Hex("#402A18"), PxColor.Hex("#583A22"), PxColor.Hex("#744C2C"), PxColor.Hex("#966238"), PxColor.Hex("#B87C44"),
            PxColor.Hex("#D89852"), PxColor.Hex("#F0B262"), PxColor.Hex("#FFC878"), PxColor.Hex("#FFDA90"), PxColor.Hex("#FFE8AC"), PxColor.Hex("#FFF4D0"), PxColor.Hex("#FFFDF0")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 323; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Wave; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Wave; } }
        protected override PxWeather Weather { get { return PxWeather.Tide | PxWeather.Ripples | PxWeather.Embers; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Iron; } }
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
