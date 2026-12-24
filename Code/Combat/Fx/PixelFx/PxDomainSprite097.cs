using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 甲缝淬线域097·Tempered Flame Field（px-tech-dm_sprite_097）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「淬焰」（sprite_097）专属领域；主题：淬过的火凝成一线贴甲缝游：骨脊沿+流注纹+追逐。
    /// 色族 K；盘沿 Rib / 阵纹 Pour / 底纹 Iron；气象 Embers|ChaseArcs。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite097 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_097", "甲缝淬线域·Tempered Flame Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#140E08"), PxColor.Hex("#2A1C10"), PxColor.Hex("#402A18"), PxColor.Hex("#583A22"), PxColor.Hex("#744C2C"), PxColor.Hex("#966238"), PxColor.Hex("#B87C44"),
            PxColor.Hex("#D89852"), PxColor.Hex("#F0B262"), PxColor.Hex("#FFC878"), PxColor.Hex("#FFDA90"), PxColor.Hex("#FFE8AC"), PxColor.Hex("#FFF4D0"), PxColor.Hex("#FFFDF0")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 491; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Rib; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Pour; } }
        protected override PxWeather Weather { get { return PxWeather.Embers | PxWeather.ChaseArcs; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Iron; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "....AA...",
            "....ABA..",
            "....ABBA.",
            "....ABBA.",
            "...ABCBA.",
            "...ABCBA.",
            "..AB.CBA.",
            "..AB..A..",
            ".AAB.....",
            "AAA......",
            ".4.......",
        };
    }
}
