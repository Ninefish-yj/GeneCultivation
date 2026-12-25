using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 倾潮143·Skyfall Tide（px-tech-dm_sprite_143）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「倾天」（sprite_143）专属领域；主题：天亦倾潮：星芒盘沿+雨纹+天降潮线
    /// 色族 U（雨青）；盘沿 Spike / 阵纹 Rain / 底纹 Water；气象 SkyRain|Tide。水波纹/涡流题材。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite143 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_143", "倾潮·Skyfall Tide", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#0E151E"), PxColor.Hex("#16263A"), PxColor.Hex("#203A52"), PxColor.Hex("#2C506C"), PxColor.Hex("#38698A"), PxColor.Hex("#4484A6"), PxColor.Hex("#529DBE"),
            PxColor.Hex("#68B4D0"), PxColor.Hex("#82C9DE"), PxColor.Hex("#9FDCEA"), PxColor.Hex("#BCE8F1"), PxColor.Hex("#D6F2F7"), PxColor.Hex("#EAF9FB"), PxColor.Hex("#FFFFFF")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 707; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Spike; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Rain; } }
        protected override PxWeather Weather { get { return PxWeather.SkyRain | PxWeather.Tide; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Water; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            ".5.5.5.5.",
            ".5.5.5.5.",
            ".5.5.5.5.",
            ".5.5.5.5.",
            ".5.5.5.5.",
            ".5.5.5.5.",
            "..5.5.5..",
            ".5566665.",
            "567777765",
            ".5555555.",
            "........."
        };
    }
}
