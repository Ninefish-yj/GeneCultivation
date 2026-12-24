using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 溅火星域013·Flint Spark Field（px-tech-dm_sprite_013）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「燧石」（sprite_013）专属领域；主题：两指一错溅火星：斜切盘沿+星点阵纹+石裂底。
    /// 色族 A；盘沿 Slash / 阵纹 Star / 底纹 Crack；气象 Embers|ChaseArcs。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite013 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_013", "溅火星域·Flint Spark Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#140806"), PxColor.Hex("#2B0F08"), PxColor.Hex("#45170B"), PxColor.Hex("#632010"), PxColor.Hex("#872B10"), PxColor.Hex("#B53A0E"), PxColor.Hex("#DE4E12"),
            PxColor.Hex("#FA6A16"), PxColor.Hex("#FF8A20"), PxColor.Hex("#FFAE2A"), PxColor.Hex("#FFC840"), PxColor.Hex("#FFE472"), PxColor.Hex("#FFF3B0"), PxColor.Hex("#FFFDF0")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 239; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Slash; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Star; } }
        protected override PxWeather Weather { get { return PxWeather.Embers | PxWeather.ChaseArcs; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Crack; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "....A....",
            "....A....",
            "....B....",
            ".A..B..A.",
            "..ABABA..",
            "AABCCCBAA",
            "..ABABA..",
            ".A..B..A.",
            "....B....",
            "....A....",
            "....A....",
        };
    }
}
