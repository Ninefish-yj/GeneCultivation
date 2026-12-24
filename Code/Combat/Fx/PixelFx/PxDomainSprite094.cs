using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 自燃外袍域094·Fire-Rinsed Robe Field（px-tech-dm_sprite_094）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「火浣衣」（sprite_094）专属领域；主题：披炎洗进衣料成自燃外袍：连波沿+鳞衣纹+向心。
    /// 色族 H；盘沿 Wave / 阵纹 Scales / 底纹 GoldDust；气象 Embers|ChaseArcs|Inward。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite094 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_094", "自燃外袍域·Fire-Rinsed Robe Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#1C1712"), PxColor.Hex("#322A20"), PxColor.Hex("#4A3E30"), PxColor.Hex("#655644"), PxColor.Hex("#85735C"), PxColor.Hex("#A88460"), PxColor.Hex("#C8A478"),
            PxColor.Hex("#E6C494"), PxColor.Hex("#F5D8AC"), PxColor.Hex("#FFE4C0"), PxColor.Hex("#FFEED6"), PxColor.Hex("#FFF6E6"), PxColor.Hex("#FFFCF4"), PxColor.Hex("#FFFFFF")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 482; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Wave; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Scales; } }
        protected override PxWeather Weather { get { return PxWeather.Embers | PxWeather.ChaseArcs | PxWeather.Inward; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.GoldDust; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            ".AAAAAAA.",
            "ABBBBBBBA",
            "ABCCCCBBA",
            "ABCDCDCBA",
            "ABCCCCBBA",
            ".ABCCBBA.",
            "..AB.BA..",
            "..AB.BA..",
            "...ABA...",
            "...4.4...",
            ".........",
        };
    }
}
