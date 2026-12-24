using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 熔泻余温域044·Furnace Tilt Field（px-tech-dm_sprite_044）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「炉倾」（sprite_044）专属领域；主题：倾炉之后熔流漫地成常热场：裂口沿+流注纹+倾泻（泻釜一次性 AoE 不入域）。
    /// 色族 K；盘沿 Crack / 阵纹 Pour / 底纹 Iron；气象 Pour|Embers。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite044 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_044", "熔泻余温域·Furnace Tilt Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#140E08"), PxColor.Hex("#2A1C10"), PxColor.Hex("#402A18"), PxColor.Hex("#583A22"), PxColor.Hex("#744C2C"), PxColor.Hex("#966238"), PxColor.Hex("#B87C44"),
            PxColor.Hex("#D89852"), PxColor.Hex("#F0B262"), PxColor.Hex("#FFC878"), PxColor.Hex("#FFDA90"), PxColor.Hex("#FFE8AC"), PxColor.Hex("#FFF4D0"), PxColor.Hex("#FFFDF0")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 332; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Crack; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Pour; } }
        protected override PxWeather Weather { get { return PxWeather.Pour | PxWeather.Embers; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Iron; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            ".........",
            ".AAAAAAA.",
            "ABBBBBBBA",
            "ABCCCCBBA",
            ".ABCDCBA.",
            "..ABCBA..",
            "...ABA...",
            "..44444..",
            ".4444444.",
            ".........",
            "444444444",
        };
    }
}
