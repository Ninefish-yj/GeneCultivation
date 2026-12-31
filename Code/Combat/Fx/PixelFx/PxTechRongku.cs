using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 熔窟·Molten Hollow（px-tech-dm_sprite_004）：六阶域技·纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 主题：熔窟：裂土底上盘沿一圈骨脊，环带 12 骨节 + 6 对弯肋，6 条熔脉流光沿裂隙游走；盘心竖骨浸在熔脉里。
    /// 共用骨架见 <see cref="PxTechDomainField"/>（三段生命 / 常驻语义 / 盘面底纹 / 盘沿 / 徽记 / 追逐亮弧）。
    /// </summary>
    public sealed class PxTechRongku : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_004", "熔窟·Molten Hollow", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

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
        protected override int Seed { get { return 31; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Rib; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Bone; } }
        protected override PxWeather Weather { get { return PxWeather.Veins | PxWeather.Embers; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Crack; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "..6..6...",
            "..6AA6...",
            "..5AA5...",
            "..6AA6...",
            "..5AB6...",
            "5679B8765",
            "5666C6665",
            ".4567854.",
            "..45654..",
            "..44544.."
        };
    }
}
