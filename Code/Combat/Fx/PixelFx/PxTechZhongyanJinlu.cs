using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 终炎·尽路（px-tech-zhongyan_jinlu）：六阶域技·纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 主题：终炎·尽路：盘沿三重层环，环带 12 白蚀珠 + 三道白蚀环（ρ0.74 / 0.545 / 0.355），三环各自追逐亮弧；盘心空尽之路。
    /// 共用骨架见 <see cref="PxTechDomainField"/>（三段生命 / 常驻语义 / 盘面底纹 / 盘沿 / 徽记 / 追逐亮弧）。
    /// </summary>
    public sealed class PxTechZhongyanJinlu : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-zhongyan_jinlu", "终炎·尽路", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#1C1712"),
            PxColor.Hex("#322A20"),
            PxColor.Hex("#4A3E30"),
            PxColor.Hex("#655644"),
            PxColor.Hex("#85735C"),
            PxColor.Hex("#A88460"),
            PxColor.Hex("#C8A478"),
            PxColor.Hex("#E6C494"),
            PxColor.Hex("#F5D8AC"),
            PxColor.Hex("#FFE4C0"),
            PxColor.Hex("#FFEED6"),
            PxColor.Hex("#FFF6E6"),
            PxColor.Hex("#FFFCF4"),
            PxColor.Hex("#FFFFFF")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 167; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Triple; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Voids; } }
        protected override PxWeather Weather { get { return PxWeather.TriArcs; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.GoldDust; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "..77777..",
            ".76A9A67.",
            "76AB9BA67",
            "7A9.8.9A7",
            "79..C..97",
            "7A9.8.9A7",
            "76AB9BA67",
            ".76A9A67.",
            "..77777..",
            ".4567654.",
            "..44444.."
        };
    }
}
