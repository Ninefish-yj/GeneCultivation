using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 风里残红域090·Fading Flame Field（px-tech-dm_sprite_090）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「残焰」（sprite_090）专属领域；主题：不知哪场大火剩的残焰忽明忽暗：焰沿+环纹+暗风。
    /// 色族 N；盘沿 Flame / 阵纹 Rings / 底纹 Scorch；气象 Embers|Wind。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite090 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_090", "风里残红域·Fading Flame Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#120D12"), PxColor.Hex("#241A22"), PxColor.Hex("#3A2A34"), PxColor.Hex("#523A46"), PxColor.Hex("#6C4C5A"), PxColor.Hex("#7E3A3E"), PxColor.Hex("#A04A48"),
            PxColor.Hex("#C45C54"), PxColor.Hex("#E4766A"), PxColor.Hex("#FF9080"), PxColor.Hex("#FFAA9A"), PxColor.Hex("#FFC8B8"), PxColor.Hex("#FFE0D4"), PxColor.Hex("#FFF6EE")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 470; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Flame; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Rings; } }
        protected override PxWeather Weather { get { return PxWeather.Embers | PxWeather.Wind; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Scorch; } }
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
