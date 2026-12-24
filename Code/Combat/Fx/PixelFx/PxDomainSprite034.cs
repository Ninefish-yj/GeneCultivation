using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 滚轮碾场域034·Flame Wheel Field（px-tech-dm_sprite_034）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「焰轮」（sprite_034）专属领域；主题：火凝成滚轮在场上碾：轮齿轮沿+轮辐阵+轮转。
    /// 色族 A；盘沿 Wheel / 阵纹 Wheel / 底纹 Soil；气象 WheelSpin|Embers。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite034 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_034", "滚轮碾场域·Flame Wheel Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#140806"), PxColor.Hex("#2B0F08"), PxColor.Hex("#45170B"), PxColor.Hex("#632010"), PxColor.Hex("#872B10"), PxColor.Hex("#B53A0E"), PxColor.Hex("#DE4E12"),
            PxColor.Hex("#FA6A16"), PxColor.Hex("#FF8A20"), PxColor.Hex("#FFAE2A"), PxColor.Hex("#FFC840"), PxColor.Hex("#FFE472"), PxColor.Hex("#FFF3B0"), PxColor.Hex("#FFFDF0")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 302; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Wheel; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Wheel; } }
        protected override PxWeather Weather { get { return PxWeather.WheelSpin | PxWeather.Embers; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Soil; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "...AAAAA.",
            "..AB...A.",
            ".AB.444.A",
            ".AB.4A4.A",
            "AB..ACA..",
            ".AB.4A4.A",
            ".AB.444.A",
            "..AB...A.",
            "...AAAAA.",
            "....4....",
            "444444444",
        };
    }
}
