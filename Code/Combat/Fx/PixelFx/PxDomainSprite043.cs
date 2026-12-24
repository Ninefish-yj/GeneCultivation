using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 沉钟余震域043·Furnace Roar Field（px-tech-dm_sprite_043）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「炉鸣」（sprite_043）专属领域；主题：沉钟声在炉域里回荡成常震：钟纹沿+声纹阵+环波（断力 Hex 控制阵不入域）。
    /// 色族 E；盘沿 Bell / 阵纹 Bell / 底纹 Iron；气象 Ripples|Embers。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite043 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_043", "沉钟余震域·Furnace Roar Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#120B08"), PxColor.Hex("#241710"), PxColor.Hex("#38241A"), PxColor.Hex("#503222"), PxColor.Hex("#6B4630"), PxColor.Hex("#8A2A14"), PxColor.Hex("#B43C18"),
            PxColor.Hex("#DA541E"), PxColor.Hex("#F26A24"), PxColor.Hex("#FF862E"), PxColor.Hex("#FFA840"), PxColor.Hex("#FFC65C"), PxColor.Hex("#FFE290"), PxColor.Hex("#FFFAD8")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 329; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Bell; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Bell; } }
        protected override PxWeather Weather { get { return PxWeather.Ripples | PxWeather.Embers; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Iron; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "....AA...",
            "...ABBA..",
            "..ABCBA..",
            "..ABCDA..",
            ".ABCDCBA.",
            ".ABCCCBA.",
            ".ABCDCBA.",
            "ABCDDCBAA",
            "444444444",
            ".......4.",
            "........4",
        };
    }
}
