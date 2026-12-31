using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 心炉·Heart Furnace（px-tech-dm_sprite_006）：六阶域技·纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 主题：心炉：盘沿莲瓣环，环带 12 莲瓣符 + 8 大莲瓣向心合拢，心灯脉环双拍向外扩散；盘心莲心灯盏。
    /// 共用骨架见 <see cref="PxTechDomainField"/>（三段生命 / 常驻语义 / 盘面底纹 / 盘沿 / 徽记 / 追逐亮弧）。
    /// </summary>
    public sealed class PxTechXinlu : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_006", "心炉·Heart Furnace", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#160404"),
            PxColor.Hex("#2E0806"),
            PxColor.Hex("#4A0D0A"),
            PxColor.Hex("#6A120E"),
            PxColor.Hex("#8F1A10"),
            PxColor.Hex("#B82214"),
            PxColor.Hex("#D9301A"),
            PxColor.Hex("#F0421E"),
            PxColor.Hex("#FF5A28"),
            PxColor.Hex("#FF7A34"),
            PxColor.Hex("#FF9E48"),
            PxColor.Hex("#FFC468"),
            PxColor.Hex("#FFE6A8"),
            PxColor.Hex("#FFFBE8")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 41; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Petal; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Lotus; } }
        protected override PxWeather Weather { get { return PxWeather.Heart | PxWeather.Embers; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Soil; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "...6A6...",
            "..6A6A6..",
            ".678A876.",
            "67A9B9A76",
            "67A9C9A76",
            "6789C9876",
            ".678A876.",
            "..67876..",
            ".5678765.",
            "567676765",
            ".4567654."
        };
    }
}
