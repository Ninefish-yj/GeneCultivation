using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 绕身游走域026·Wandering Flame Field（px-tech-dm_sprite_026）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「游焰」（sprite_026）专属领域；主题：一点火绕着人打转：焰沿+游环纹+旋走气象。
    /// 色族 J；盘沿 Flame / 阵纹 Rings / 底纹 Soil；气象 Embers|WheelSpin。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite026 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_026", "绕身游走域·Wandering Flame Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#1C0C0A"), PxColor.Hex("#361814"), PxColor.Hex("#522520"), PxColor.Hex("#70342C"), PxColor.Hex("#8F473A"), PxColor.Hex("#B45A48"), PxColor.Hex("#D4705A"),
            PxColor.Hex("#F0866C"), PxColor.Hex("#FF9C80"), PxColor.Hex("#FFB096"), PxColor.Hex("#FFC6AE"), PxColor.Hex("#FFDAC6"), PxColor.Hex("#FFECDE"), PxColor.Hex("#FFF9F2")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 278; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Flame; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Rings; } }
        protected override PxWeather Weather { get { return PxWeather.Embers | PxWeather.WheelSpin; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Soil; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "....A....",
            "...ABA...",
            "..ABCBA..",
            "..ABCBA..",
            ".ABCDCBA.",
            ".ABCDCBA.",
            "ABCDDCBAA",
            "ABCDCDBA.",
            ".ABCCBA..",
            ".AABA.A..",
            "..A......",
        };
    }
}
