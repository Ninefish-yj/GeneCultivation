using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 劫炎临世·三环（px-tech-jieyanlinshi_sanhuan）：六阶域技·纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 主题：劫炎临世·三环：盘沿三重层环，三环（ρ1.0 / 0.78 / 0.56）各自追逐亮弧；盘心三环同心核。
    /// 共用骨架见 <see cref="PxTechDomainField"/>（三段生命 / 常驻语义 / 盘面底纹 / 盘沿 / 徽记 / 追逐亮弧）。
    /// </summary>
    public sealed class PxTechJieyanlinshiSanhuan : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-jieyanlinshi_sanhuan", "劫炎临世·三环", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#140806"),
            PxColor.Hex("#2B0F08"),
            PxColor.Hex("#45170B"),
            PxColor.Hex("#632010"),
            PxColor.Hex("#872B10"),
            PxColor.Hex("#B53A0E"),
            PxColor.Hex("#DE4E12"),
            PxColor.Hex("#FA6A16"),
            PxColor.Hex("#FF8A20"),
            PxColor.Hex("#FFAE2A"),
            PxColor.Hex("#FFC840"),
            PxColor.Hex("#FFE472"),
            PxColor.Hex("#FFF3B0"),
            PxColor.Hex("#FFFDF0")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 137; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Triple; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Rings; } }
        protected override PxWeather Weather { get { return PxWeather.TriArcs | PxWeather.Embers; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Soil; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "..77777..",
            ".7A...A7.",
            "7A.888.A7",
            "7..8B8..7",
            "7A.8C8.A7",
            "7..8B8..7",
            "7A.898.A7",
            ".7A...A7.",
            "..77777..",
            ".4567654.",
            "..44444.."
        };
    }
}
