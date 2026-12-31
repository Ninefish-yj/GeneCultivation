using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 续薪·Sustain the Hearth（px-tech-dm_sprite_002）：六阶域技·纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 主题：续薪：焦土盘面上 8 位回纹阵纹 + 8 支向心续火箭矢，余烬与向心亮块把外圈火往里续；盘心房前柴堆再燃新焰。
    /// 共用骨架见 <see cref="PxTechDomainField"/>（三段生命 / 常驻语义 / 盘面底纹 / 盘沿 / 徽记 / 追逐亮弧）。
    /// </summary>
    public sealed class PxTechXuxin : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_002", "续薪·Sustain the Hearth", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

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
        protected override int Seed { get { return 23; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Flame; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Meander; } }
        protected override PxWeather Weather { get { return PxWeather.Embers | PxWeather.ChaseArcs | PxWeather.Inward; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Soil; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "...77....",
            "..7887...",
            ".78AA87..",
            "..7BC7...",
            "56798A65.",
            "56666665.",
            "55666655.",
            ".45677654",
            "..456654.",
            "..444444."
        };
    }
}
