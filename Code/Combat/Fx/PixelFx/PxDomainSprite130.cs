using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火日环域130·Wheel of Flame Field（px-tech-dm_sprite_130）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「炎轮」（sprite_130）专属领域；主题：焰河成环在身后缓缓转如一轮火日：轮齿轮沿+轮辐+轮转。
    /// 色族 C；盘沿 Wheel / 阵纹 Wheel / 底纹 GoldDust；气象 WheelSpin|Embers|ChaseArcs。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite130 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_130", "火日环域·Wheel of Flame Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#1A1206"), PxColor.Hex("#33240B"), PxColor.Hex("#4F3810"), PxColor.Hex("#6E5117"), PxColor.Hex("#8F6A1E"), PxColor.Hex("#B88A26"), PxColor.Hex("#D9A62E"),
            PxColor.Hex("#F0C13A"), PxColor.Hex("#FFD44A"), PxColor.Hex("#FFE06A"), PxColor.Hex("#FFEB8E"), PxColor.Hex("#FFF4B8"), PxColor.Hex("#FFFCE0"), PxColor.Hex("#FFFFFF")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 590; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Wheel; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Wheel; } }
        protected override PxWeather Weather { get { return PxWeather.WheelSpin | PxWeather.Embers | PxWeather.ChaseArcs; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.GoldDust; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "....A....",
            ".A..B..A.",
            "..ABABA..",
            ".ABCBCBA.",
            "AABCCCBA.",
            ".ABCBCBA.",
            "..ABABA..",
            ".A..B..A.",
            "....A....",
            ".........",
            "444444444",
        };
    }
}
