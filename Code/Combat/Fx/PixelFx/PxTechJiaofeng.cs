using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焦风·Scorch Wind（px-tech-dm_sprite_003）：六阶域技·纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 主题：焦风：盘沿一圈斜切锐焰，环带 12 道斜切风符 + 6 对斜风短划，6 条斜风束自左向右掠过盘面；盘心三道交错的斜切风刃。
    /// 共用骨架见 <see cref="PxTechDomainField"/>（三段生命 / 常驻语义 / 盘面底纹 / 盘沿 / 徽记 / 追逐亮弧）。
    /// </summary>
    public sealed class PxTechJiaofeng : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_003", "焦风·Scorch Wind", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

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
        protected override int Seed { get { return 29; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Slash; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Slash; } }
        protected override PxWeather Weather { get { return PxWeather.Wind | PxWeather.ChaseArcs; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Soil; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            ".....7BC.",
            "....78A7.",
            "...789A7.",
            "..678AA7.",
            ".4567887.",
            "4567777..",
            ".4567887.",
            "..5678A7.",
            "...678A7.",
            "..567876.",
            "...4567.."
        };
    }
}
