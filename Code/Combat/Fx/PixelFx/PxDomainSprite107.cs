using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 夺气声域107·Flame Howl Field（px-tech-dm_sprite_107）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「焰啸」（sprite_107）专属领域；主题：喉间冲出裹热浪长啸：钟纹沿+声环纹+声波暗风。
    /// 色族 J；盘沿 Bell / 阵纹 Rings / 底纹 Soil；气象 Ripples|Wind|Embers。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite107 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_107", "夺气声域·Flame Howl Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#1C0C0A"), PxColor.Hex("#361814"), PxColor.Hex("#522520"), PxColor.Hex("#70342C"), PxColor.Hex("#8F473A"), PxColor.Hex("#B45A48"), PxColor.Hex("#D4705A"),
            PxColor.Hex("#F0866C"), PxColor.Hex("#FF9C80"), PxColor.Hex("#FFB096"), PxColor.Hex("#FFC6AE"), PxColor.Hex("#FFDAC6"), PxColor.Hex("#FFECDE"), PxColor.Hex("#FFF9F2")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 521; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Bell; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Rings; } }
        protected override PxWeather Weather { get { return PxWeather.Ripples | PxWeather.Wind | PxWeather.Embers; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Soil; } }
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
