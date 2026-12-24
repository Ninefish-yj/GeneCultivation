using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 劫灰·叠场（px-tech-jiehui_diechang）：六阶域技·纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 主题：劫灰·叠场：盘沿三重层环，环带 12 叠层短弧 + 两圈层环 + 8 灰丘，灰片飘落、冲击环波叠次扩散、伏火明灭；盘心叠层灰台。
    /// 共用骨架见 <see cref="PxTechDomainField"/>（三段生命 / 常驻语义 / 盘面底纹 / 盘沿 / 徽记 / 追逐亮弧）。
    /// </summary>
    public sealed class PxTechJiehuiDiechang : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-jiehui_diechang", "劫灰·叠场", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#14100E"),
            PxColor.Hex("#2A2320"),
            PxColor.Hex("#423A34"),
            PxColor.Hex("#5A5048"),
            PxColor.Hex("#766A60"),
            PxColor.Hex("#8E3A22"),
            PxColor.Hex("#B44E2A"),
            PxColor.Hex("#D8703C"),
            PxColor.Hex("#EF9250"),
            PxColor.Hex("#FFAE64"),
            PxColor.Hex("#FFC87E"),
            PxColor.Hex("#FFDCA0"),
            PxColor.Hex("#FFF0C8"),
            PxColor.Hex("#FFFCEC")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 113; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Triple; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Strata; } }
        protected override PxWeather Weather { get { return PxWeather.AshFall | PxWeather.Ripples | PxWeather.Hidden; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Ash; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            ".7777777.",
            "7AAAAAAA7",
            ".6666666.",
            "6789A9876",
            ".5555555.",
            "67ACBCA76",
            ".6666666.",
            "6789A9876",
            ".5555555.",
            "..44444..",
            "...444..."
        };
    }
}
