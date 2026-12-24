using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 环照光域050·Pine Torch Field（px-tech-dm_sprite_050）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「松明」（sprite_050）专属领域；主题：松脂一爆亮开一圈黄光：焰沿+环纹+向心光。
    /// 色族 G；盘沿 Flame / 阵纹 Rings / 底纹 Soil；气象 Embers|ChaseArcs|Inward。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite050 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_050", "环照光域·Pine Torch Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#1A0F04"), PxColor.Hex("#33200A"), PxColor.Hex("#4F3210"), PxColor.Hex("#6E4816"), PxColor.Hex("#8F5E1C"), PxColor.Hex("#B37822"), PxColor.Hex("#D4962A"),
            PxColor.Hex("#F0B436"), PxColor.Hex("#FFCC44"), PxColor.Hex("#FFD95E"), PxColor.Hex("#FFE47E"), PxColor.Hex("#FFEEA2"), PxColor.Hex("#FFF6CC"), PxColor.Hex("#FFFDEE")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 350; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Flame; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Rings; } }
        protected override PxWeather Weather { get { return PxWeather.Embers | PxWeather.ChaseArcs | PxWeather.Inward; } }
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
