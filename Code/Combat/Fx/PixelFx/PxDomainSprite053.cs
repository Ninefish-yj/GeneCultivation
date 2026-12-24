using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 器物余温域053·Warm Stove Field（px-tech-dm_sprite_053）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「暖炉」（sprite_053）专属领域；主题：体温渡给冷铁如刚出炉：环沿+金纹+暖芯。
    /// 色族 H；盘沿 Ring / 阵纹 Gold / 底纹 Soil；气象 Embers|Heart。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite053 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_053", "器物余温域·Warm Stove Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#1C1712"), PxColor.Hex("#322A20"), PxColor.Hex("#4A3E30"), PxColor.Hex("#655644"), PxColor.Hex("#85735C"), PxColor.Hex("#A88460"), PxColor.Hex("#C8A478"),
            PxColor.Hex("#E6C494"), PxColor.Hex("#F5D8AC"), PxColor.Hex("#FFE4C0"), PxColor.Hex("#FFEED6"), PxColor.Hex("#FFF6E6"), PxColor.Hex("#FFFCF4"), PxColor.Hex("#FFFFFF")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 359; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Ring; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Gold; } }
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
