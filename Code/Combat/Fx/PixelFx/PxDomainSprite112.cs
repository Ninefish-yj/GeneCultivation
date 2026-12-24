using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 短羽振域112·First Flap Field（px-tech-dm_sprite_112）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「振羽」（sprite_112）专属领域；主题：短羽一震扇开寒气火星：羽沿+羽纹+飘羽暗风。
    /// 色族 G；盘沿 Feather / 阵纹 Feathers / 底纹 Soil；气象 FeatherDrift|Wind。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite112 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_112", "短羽振域·First Flap Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#1A0F04"), PxColor.Hex("#33200A"), PxColor.Hex("#4F3210"), PxColor.Hex("#6E4816"), PxColor.Hex("#8F5E1C"), PxColor.Hex("#B37822"), PxColor.Hex("#D4962A"),
            PxColor.Hex("#F0B436"), PxColor.Hex("#FFCC44"), PxColor.Hex("#FFD95E"), PxColor.Hex("#FFE47E"), PxColor.Hex("#FFEEA2"), PxColor.Hex("#FFF6CC"), PxColor.Hex("#FFFDEE")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 536; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Feather; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Feathers; } }
        protected override PxWeather Weather { get { return PxWeather.FeatherDrift | PxWeather.Wind; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Soil; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "....AAA..",
            "..AABBA..",
            ".AABCCBA.",
            "AABCCDBA.",
            "ABBCCDBA.",
            ".ABCCBA..",
            "..ABBA...",
            "...AA....",
            "....A....",
            ".........",
            "..44444..",
        };
    }
}
