using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 天炉降世·扣界（px-tech-tianlujiangshi_koujie）：六阶域技·纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 主题：天炉降世·扣界：炉铁底上方框火墙（四角高塔柱扣住四极），图腾阵纹 + 追逐亮弧；盘心炉穹。
    /// 共用骨架见 <see cref="PxTechDomainField"/>（三段生命 / 常驻语义 / 盘面底纹 / 盘沿 / 徽记 / 追逐亮弧）。
    /// </summary>
    public sealed class PxTechTianlujiangshiKoujie : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-tianlujiangshi_koujie", "天炉降世·扣界", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#120B08"),
            PxColor.Hex("#241710"),
            PxColor.Hex("#38241A"),
            PxColor.Hex("#503222"),
            PxColor.Hex("#6B4630"),
            PxColor.Hex("#8A2A14"),
            PxColor.Hex("#B43C18"),
            PxColor.Hex("#DA541E"),
            PxColor.Hex("#F26A24"),
            PxColor.Hex("#FF862E"),
            PxColor.Hex("#FFA840"),
            PxColor.Hex("#FFC65C"),
            PxColor.Hex("#FFE290"),
            PxColor.Hex("#FFFAD8")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 79; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Wall4; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Glyphs; } }
        protected override PxWeather Weather { get { return PxWeather.ChaseArcs | PxWeather.Embers; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Iron; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            ".7777777.",
            "7AAAAAAA7",
            "7ABCCCBA7",
            "68ABCBA86",
            ".67ABBA76",
            "..678876.",
            "...6776..",
            "567777765",
            "567898765",
            ".4567654.",
            "..44444.."
        };
    }
}
