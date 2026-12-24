using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 骨鸣压域120·Dragon Croon Field（px-tech-dm_sprite_120）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「龙吟」（sprite_120）专属领域；主题：龙鳞龙息齐鸣骨里长吟：钟纹沿+鳞纹+声波。
    /// 色族 I；盘沿 Bell / 阵纹 Scales / 底纹 Crack；气象 Ripples|Embers。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite120 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_120", "骨鸣压域·Dragon Croon Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#16070E"), PxColor.Hex("#2C0D18"), PxColor.Hex("#451226"), PxColor.Hex("#631934"), PxColor.Hex("#852344"), PxColor.Hex("#AB2C52"), PxColor.Hex("#D03862"),
            PxColor.Hex("#F0486E"), PxColor.Hex("#FF6078"), PxColor.Hex("#FF7C88"), PxColor.Hex("#FF9898"), PxColor.Hex("#FFB8B0"), PxColor.Hex("#FFD8CC"), PxColor.Hex("#FFF2EA")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 560; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Bell; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Scales; } }
        protected override PxWeather Weather { get { return PxWeather.Ripples | PxWeather.Embers; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Crack; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "A......A.",
            "AB....ABA",
            "ABA..ABBA",
            "ABBAABCA.",
            ".ABBCDBA.",
            "..ABCDA..",
            ".AABCDA..",
            "ABA.ABA..",
            "A....A...",
            "....4....",
            "...444...",
        };
    }
}
