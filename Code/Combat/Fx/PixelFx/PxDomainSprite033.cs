using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 退路回烧域033·Backburn Field（px-tech-dm_sprite_033）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「回燃」（sprite_033）专属领域；主题：三重环依次亮起、火顺着退路回头烧：三重环沿+环纹+追逐弧。
    /// 色族 A；盘沿 Triple / 阵纹 Rings / 底纹 Soil；气象 ChaseArcs|Embers。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite033 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_033", "退路回烧域·Backburn Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#140806"), PxColor.Hex("#2B0F08"), PxColor.Hex("#45170B"), PxColor.Hex("#632010"), PxColor.Hex("#872B10"), PxColor.Hex("#B53A0E"), PxColor.Hex("#DE4E12"),
            PxColor.Hex("#FA6A16"), PxColor.Hex("#FF8A20"), PxColor.Hex("#FFAE2A"), PxColor.Hex("#FFC840"), PxColor.Hex("#FFE472"), PxColor.Hex("#FFF3B0"), PxColor.Hex("#FFFDF0")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 299; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Triple; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Rings; } }
        protected override PxWeather Weather { get { return PxWeather.ChaseArcs | PxWeather.Embers; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Soil; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "....A....",
            "...ABA...",
            "..AB.BA..",
            ".AB...BA.",
            "AB..B..BA",
            ".....B...",
            ".....B...",
            ".....B...",
            ".....B...",
            "....BBB..",
            ".........",
        };
    }
}
