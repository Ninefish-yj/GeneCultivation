using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火星路域015·Firepath Field（px-tech-dm_sprite_015）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「燎薪」（sprite_015）专属领域；主题：先铺一道薄火星路，脚踩上去自己烧旺：焰沿+浪路阵纹+外推火势。
    /// 色族 A；盘沿 Flame / 阵纹 Wave / 底纹 Soil；气象 Tide|Embers。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite015 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_015", "火星路域·Firepath Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#140806"), PxColor.Hex("#2B0F08"), PxColor.Hex("#45170B"), PxColor.Hex("#632010"), PxColor.Hex("#872B10"), PxColor.Hex("#B53A0E"), PxColor.Hex("#DE4E12"),
            PxColor.Hex("#FA6A16"), PxColor.Hex("#FF8A20"), PxColor.Hex("#FFAE2A"), PxColor.Hex("#FFC840"), PxColor.Hex("#FFE472"), PxColor.Hex("#FFF3B0"), PxColor.Hex("#FFFDF0")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 245; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Flame; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Wave; } }
        protected override PxWeather Weather { get { return PxWeather.Tide | PxWeather.Embers; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Soil; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            ".AAAAAAA.",
            "..ABBBBA.",
            "..AB.BBA.",
            "..AB.BBA.",
            "...ABBA..",
            "...ABBA..",
            "..AB.BBA.",
            "..AB.BBA.",
            ".AB...BA.",
            ".A.....A.",
            "444444444",
        };
    }
}
