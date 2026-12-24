using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 凤羽垂天域116·Phoenix Descends Field（px-tech-dm_sprite_116）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「火凤临」（sprite_116）专属领域；主题：火凤临后凤羽仍垂天覆地：羽沿+羽纹+飘羽俯首（封柱 Hex 不入域）。
    /// 色族 A；盘沿 Feather / 阵纹 Feathers / 底纹 Scorch；气象 FeatherDrift|Embers|Bow。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite116 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_116", "凤羽垂天域·Phoenix Descends Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#140806"), PxColor.Hex("#2B0F08"), PxColor.Hex("#45170B"), PxColor.Hex("#632010"), PxColor.Hex("#872B10"), PxColor.Hex("#B53A0E"), PxColor.Hex("#DE4E12"),
            PxColor.Hex("#FA6A16"), PxColor.Hex("#FF8A20"), PxColor.Hex("#FFAE2A"), PxColor.Hex("#FFC840"), PxColor.Hex("#FFE472"), PxColor.Hex("#FFF3B0"), PxColor.Hex("#FFFDF0")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 548; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Feather; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Feathers; } }
        protected override PxWeather Weather { get { return PxWeather.FeatherDrift | PxWeather.Embers | PxWeather.Bow; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Scorch; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "A.......A",
            "AA.....AA",
            "ABA...ABA",
            "ABBA.ABBA",
            ".ABCCBA..",
            "..ABCDA..",
            ".ABCDCBA.",
            "..ABABA..",
            "...A.A...",
            "..A...A..",
            ".4.....4.",
        };
    }
}
