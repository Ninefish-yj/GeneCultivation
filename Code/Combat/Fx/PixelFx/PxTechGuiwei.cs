using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 归位·Return to Place（px-tech-dm_sprite_009）：六阶域技·纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 主题：归位：金尘底上盘沿一圈金芒 + 8 金珠，环带 12 金珠 + 8 根金辐 + 轮毂环，向心亮块把金火归拢；盘心金轮归位。
    /// 共用骨架见 <see cref="PxTechDomainField"/>（三段生命 / 常驻语义 / 盘面底纹 / 盘沿 / 徽记 / 追逐亮弧）。
    /// </summary>
    public sealed class PxTechGuiwei : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_009", "归位·Return to Place", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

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
        protected override int Seed { get { return 53; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.GoldRay; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Gold; } }
        protected override PxWeather Weather { get { return PxWeather.ChaseArcs | PxWeather.Inward; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.GoldDust; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "....B....",
            "..8.B.8..",
            ".67ABA76.",
            "67ABCBA76",
            "6AB9C9BA6",
            "67ABCBA76",
            ".67ABA76.",
            "..8.A.8..",
            "....B....",
            "..45654..",
            ".4567654."
        };
    }
}
