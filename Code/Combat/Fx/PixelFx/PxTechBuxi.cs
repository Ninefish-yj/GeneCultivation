using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 不熄·Unquenched（px-tech-dm_sprite_008）：六阶域技·纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 主题：不熄：灰烬底上盘沿一圈灰堆断环，环带 12 灰丘 + 8 伏火堆，灰片簌簌飘落、灰下伏火点明灭；盘心灰丘伏火不灭。
    /// 共用骨架见 <see cref="PxTechDomainField"/>（三段生命 / 常驻语义 / 盘面底纹 / 盘沿 / 徽记 / 追逐亮弧）。
    /// </summary>
    public sealed class PxTechBuxi : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_008", "不熄·Unquenched", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#14100E"),
            PxColor.Hex("#2A2320"),
            PxColor.Hex("#423A34"),
            PxColor.Hex("#5A5048"),
            PxColor.Hex("#766A60"),
            PxColor.Hex("#8E3A22"),
            PxColor.Hex("#B44E2A"),
            PxColor.Hex("#D8703C"),
            PxColor.Hex("#EF9250"),
            PxColor.Hex("#FFAE64"),
            PxColor.Hex("#FFC87E"),
            PxColor.Hex("#FFDCA0"),
            PxColor.Hex("#FFF0C8"),
            PxColor.Hex("#FFFCEC")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 47; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Ash; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Ash; } }
        protected override PxWeather Weather { get { return PxWeather.AshFall | PxWeather.Hidden | PxWeather.Embers; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Ash; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "..44544..",
            ".4567654.",
            "456878654",
            "456A9A654",
            ".56ABA65.",
            "..56C65..",
            "..45B54..",
            ".4567654.",
            "456777654",
            ".4567654.",
            "..44444.."
        };
    }
}
