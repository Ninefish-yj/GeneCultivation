using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 轮焰·环内转（px-tech-lunyan_huanneizhuan）：六阶域技·纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 主题：轮焰·环内转：盘沿轮齿一圈，环带 12 轮齿符 + 轮毂双环，8 根亮辐绕轮毂旋转；盘心轮毂轴心。
    /// 共用骨架见 <see cref="PxTechDomainField"/>（三段生命 / 常驻语义 / 盘面底纹 / 盘沿 / 徽记 / 追逐亮弧）。
    /// </summary>
    public sealed class PxTechLunyanHuanneizhuan : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-lunyan_huanneizhuan", "轮焰·环内转", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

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
        protected override int Seed { get { return 59; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Wheel; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Wheel; } }
        protected override PxWeather Weather { get { return PxWeather.WheelSpin | PxWeather.ChaseArcs; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Soil; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "..67876..",
            ".67A8A76.",
            "67AB9BA76",
            "6789C9876",
            "679BCB976",
            "6789C9876",
            "67AB9BA76",
            ".67A8A76.",
            "..67876..",
            ".4567654.",
            "..44444.."
        };
    }
}
