using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炎皇·万火俯首（px-tech-yanhuang_wanfu）：六阶域技·纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 主题：炎皇·万火俯首：金尘底上盘沿金芒 + 金珠，环带 12 小冠符 + 三道云浪环 + 8 道俯火，内场 8 撮小火朝盘心仰伏；盘心皇冠。
    /// 共用骨架见 <see cref="PxTechDomainField"/>（三段生命 / 常驻语义 / 盘面底纹 / 盘沿 / 徽记 / 追逐亮弧）。
    /// </summary>
    public sealed class PxTechYanhuangWanfu : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanhuang_wanfu", "炎皇·万火俯首", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#1A1206"),
            PxColor.Hex("#33240B"),
            PxColor.Hex("#4F3810"),
            PxColor.Hex("#6E5117"),
            PxColor.Hex("#8F6A1E"),
            PxColor.Hex("#B88A26"),
            PxColor.Hex("#D9A62E"),
            PxColor.Hex("#F0C13A"),
            PxColor.Hex("#FFD44A"),
            PxColor.Hex("#FFE06A"),
            PxColor.Hex("#FFEB8E"),
            PxColor.Hex("#FFF4B8"),
            PxColor.Hex("#FFFCE0"),
            PxColor.Hex("#FFFFFF")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 157; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.GoldRay; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Throne; } }
        protected override PxWeather Weather { get { return PxWeather.ChaseArcs | PxWeather.Bow; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.GoldDust; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "A.A.A.A.A",
            "AAA9A9AAA",
            "AB9ABA9BA",
            "69ABCBA96",
            ".6789A76.",
            "5678A8765",
            "56789A765",
            ".4567654.",
            "..45654..",
            "..44444.."
        };
    }
}
