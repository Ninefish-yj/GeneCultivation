using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 蚀甲滴熔域016·Molten Drop Field（px-tech-dm_sprite_016）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「熔滴」（sprite_016）专属领域；主题：暗红熔滴蚀甲成口：裂口盘沿+滴熔阵纹+铁底。
    /// 色族 E；盘沿 Crack / 阵纹 Pour / 底纹 Iron；气象 Embers|Pour。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite016 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_016", "蚀甲滴熔域·Molten Drop Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#120B08"), PxColor.Hex("#241710"), PxColor.Hex("#38241A"), PxColor.Hex("#503222"), PxColor.Hex("#6B4630"), PxColor.Hex("#8A2A14"), PxColor.Hex("#B43C18"),
            PxColor.Hex("#DA541E"), PxColor.Hex("#F26A24"), PxColor.Hex("#FF862E"), PxColor.Hex("#FFA840"), PxColor.Hex("#FFC65C"), PxColor.Hex("#FFE290"), PxColor.Hex("#FFFAD8")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 248; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Crack; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Pour; } }
        protected override PxWeather Weather { get { return PxWeather.Embers | PxWeather.Pour; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Iron; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "....A....",
            "....A....",
            "...ABA...",
            "...ABA...",
            "..ABCBA..",
            "..ABCBA..",
            ".ABCDCBA.",
            ".ABCDCBA.",
            ".ABCDCBA.",
            "..ABABA..",
            "...AAA...",
        };
    }
}
