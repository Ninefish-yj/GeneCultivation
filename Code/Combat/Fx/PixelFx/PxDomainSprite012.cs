using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 未死红痕域012·Dying Ember Field（px-tech-dm_sprite_012）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「残烬」（sprite_012）专属领域；主题：冷灰下藏一星未死红：灰堆盘沿+环状暗痕+灰下伏火。
    /// 色族 D；盘沿 Ash / 阵纹 Rings / 底纹 Ash；气象 Embers|Hidden。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite012 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_012", "未死红痕域·Dying Ember Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#14100E"), PxColor.Hex("#2A2320"), PxColor.Hex("#423A34"), PxColor.Hex("#5A5048"), PxColor.Hex("#766A60"), PxColor.Hex("#8E3A22"), PxColor.Hex("#B44E2A"),
            PxColor.Hex("#D8703C"), PxColor.Hex("#EF9250"), PxColor.Hex("#FFAE64"), PxColor.Hex("#FFC87E"), PxColor.Hex("#FFDCA0"), PxColor.Hex("#FFF0C8"), PxColor.Hex("#FFFCEC")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 236; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Ash; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Rings; } }
        protected override PxWeather Weather { get { return PxWeather.Embers | PxWeather.Hidden; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Ash; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            ".4.4.4.4.",
            "445454544",
            ".4.4.4.4.",
            "...454...",
            "..45654..",
            ".4567654.",
            ".467A764.",
            "..45654..",
            "...454...",
            "....4....",
            ".........",
        };
    }
}
