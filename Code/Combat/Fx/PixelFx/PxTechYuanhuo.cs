using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 原火·Prairie Flame（px-tech-dm_sprite_005）：六阶域技·纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 主题：原火：盘沿连波火浪，环带锯齿波纹 + 三道波浪环，火浪一圈圈向外推；盘心三道叠浪连焰。
    /// 共用骨架见 <see cref="PxTechDomainField"/>（三段生命 / 常驻语义 / 盘面底纹 / 盘沿 / 徽记 / 追逐亮弧）。
    /// </summary>
    public sealed class PxTechYuanhuo : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_005", "原火·Prairie Flame", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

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
        protected override int Seed { get { return 37; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Wave; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Wave; } }
        protected override PxWeather Weather { get { return PxWeather.Embers | PxWeather.Tide | PxWeather.ChaseArcs; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Soil; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            ".77..77..",
            "78A778A7.",
            "7ABCA9A7.",
            "5678A9A7.",
            ".5678A76.",
            "..567876.",
            ".56789A7.",
            "5678AA87.",
            "45678976.",
            ".4567654.",
            "..44444.."
        };
    }
}
