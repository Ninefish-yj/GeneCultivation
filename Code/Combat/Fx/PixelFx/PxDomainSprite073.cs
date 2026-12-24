using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 围坐暖圈域073·Brazier Field（px-tech-dm_sprite_073）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「火盆」（sprite_073）专属领域；主题：盆沿一圈红火围坐两三人：环沿+环纹+心脉。
    /// 色族 J；盘沿 Ring / 阵纹 Rings / 底纹 Soil；气象 Embers|Heart。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite073 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_073", "围坐暖圈域·Brazier Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#1C0C0A"), PxColor.Hex("#361814"), PxColor.Hex("#522520"), PxColor.Hex("#70342C"), PxColor.Hex("#8F473A"), PxColor.Hex("#B45A48"), PxColor.Hex("#D4705A"),
            PxColor.Hex("#F0866C"), PxColor.Hex("#FF9C80"), PxColor.Hex("#FFB096"), PxColor.Hex("#FFC6AE"), PxColor.Hex("#FFDAC6"), PxColor.Hex("#FFECDE"), PxColor.Hex("#FFF9F2")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 419; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Ring; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Rings; } }
        protected override PxWeather Weather { get { return PxWeather.Embers | PxWeather.Heart; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Soil; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "..A.A.A..",
            ".ABABABA.",
            "..ABCDBA.",
            ".ABCDCBA.",
            "..ABCDA..",
            "...ABA...",
            "...4.4...",
            "..4.4.4..",
            ".4444444.",
            "444444444",
            "44.....44",
        };
    }
}
