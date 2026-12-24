using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焚世·劫余焦土（px-tech-fenshi_jiaotu）：六阶域技·纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 主题：焚世·劫余焦土：焦土底上盘沿一圈裂口火口，环带 10 火口符 + 8 内场火口 + 8 道短裂纹，余烬 + 伏火 + 冲击环波；盘心余烬火口。
    /// 共用骨架见 <see cref="PxTechDomainField"/>（三段生命 / 常驻语义 / 盘面底纹 / 盘沿 / 徽记 / 追逐亮弧）。
    /// </summary>
    public sealed class PxTechFenshiJiaotu : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fenshi_jiaotu", "焚世·劫余焦土", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#141210"),
            PxColor.Hex("#262220"),
            PxColor.Hex("#3E3834"),
            PxColor.Hex("#58504A"),
            PxColor.Hex("#7A716A"),
            PxColor.Hex("#6E3A1E"),
            PxColor.Hex("#9C5228"),
            PxColor.Hex("#C46E34"),
            PxColor.Hex("#E08A44"),
            PxColor.Hex("#F2A658"),
            PxColor.Hex("#FFC070"),
            PxColor.Hex("#FFDA98"),
            PxColor.Hex("#FFF0C4"),
            PxColor.Hex("#FFFDF0")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 179; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Crack; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Crater; } }
        protected override PxWeather Weather { get { return PxWeather.Embers | PxWeather.Hidden | PxWeather.Ripples; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Scorch; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "..44444..",
            ".4567654.",
            "456878654",
            "4589A9854",
            "458AB9854",
            "4589C9854",
            "4568A8654",
            ".4567654.",
            "..45654..",
            "..4...4..",
            "..4...4.."
        };
    }
}
