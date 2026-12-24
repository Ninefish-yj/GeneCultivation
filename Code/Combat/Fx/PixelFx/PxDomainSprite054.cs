using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 袖中短舌域054·Fire Striker Field（px-tech-dm_sprite_054）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「火折」（sprite_054）专属领域；主题：袖里火折吹出一线短舌：斜切沿+环纹+余烬。
    /// 色族 A；盘沿 Slash / 阵纹 Rings / 底纹 Soil；气象 Embers|ChaseArcs。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite054 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_054", "袖中短舌域·Fire Striker Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#140806"), PxColor.Hex("#2B0F08"), PxColor.Hex("#45170B"), PxColor.Hex("#632010"), PxColor.Hex("#872B10"), PxColor.Hex("#B53A0E"), PxColor.Hex("#DE4E12"),
            PxColor.Hex("#FA6A16"), PxColor.Hex("#FF8A20"), PxColor.Hex("#FFAE2A"), PxColor.Hex("#FFC840"), PxColor.Hex("#FFE472"), PxColor.Hex("#FFF3B0"), PxColor.Hex("#FFFDF0")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 362; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Slash; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Rings; } }
        protected override PxWeather Weather { get { return PxWeather.Embers | PxWeather.ChaseArcs; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Soil; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "....A....",
            "...ABA...",
            "..ABCBA..",
            "..ABCDA..",
            "...ABA...",
            "....B....",
            "....B....",
            "....B....",
            "....B....",
            "...4B4...",
            "..44444..",
        };
    }
}
