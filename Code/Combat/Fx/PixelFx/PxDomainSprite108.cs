using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 热浪声域108·Blaze Howl Field（px-tech-dm_sprite_108）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「炎啸」（sprite_108）专属领域；主题：热浪带火星扑出前排后退：钟纹沿+声环纹+声波余烬。
    /// 色族 L；盘沿 Bell / 阵纹 Rings / 底纹 Scorch；气象 Ripples|Embers|Wind。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite108 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_108", "热浪声域·Blaze Howl Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#180606"), PxColor.Hex("#300C0A"), PxColor.Hex("#4C120E"), PxColor.Hex("#6C1A14"), PxColor.Hex("#8E221A"), PxColor.Hex("#B42C20"), PxColor.Hex("#D83828"),
            PxColor.Hex("#F54832"), PxColor.Hex("#FF6040"), PxColor.Hex("#FF7A50"), PxColor.Hex("#FF9668"), PxColor.Hex("#FFB486"), PxColor.Hex("#FFD6B0"), PxColor.Hex("#FFF8EA")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 524; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Bell; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Rings; } }
        protected override PxWeather Weather { get { return PxWeather.Ripples | PxWeather.Embers | PxWeather.Wind; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Scorch; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "...AAAAA.",
            "..A.....A",
            ".A..BBB..",
            ".A.B...B.",
            ".A.B.C.B.",
            ".A.B...B.",
            ".A..BBB..",
            "..A.....A",
            "...AAAAA.",
            ".........",
            "444444444",
        };
    }
}
