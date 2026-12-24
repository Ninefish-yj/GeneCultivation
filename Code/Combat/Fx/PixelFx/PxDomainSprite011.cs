using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 不灭暖光域011·Everlasting Glow Field（px-tech-dm_sprite_011）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「长明」（sprite_011）专属领域；主题：一室不灭暖光：莲瓣盘沿+金盏阵纹+向心暖光；离室即散。
    /// 色族 G；盘沿 Petal / 阵纹 Gold / 底纹 Soil；气象 Embers|ChaseArcs|Inward。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite011 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_011", "不灭暖光域·Everlasting Glow Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#1A0F04"), PxColor.Hex("#33200A"), PxColor.Hex("#4F3210"), PxColor.Hex("#6E4816"), PxColor.Hex("#8F5E1C"), PxColor.Hex("#B37822"), PxColor.Hex("#D4962A"),
            PxColor.Hex("#F0B436"), PxColor.Hex("#FFCC44"), PxColor.Hex("#FFD95E"), PxColor.Hex("#FFE47E"), PxColor.Hex("#FFEEA2"), PxColor.Hex("#FFF6CC"), PxColor.Hex("#FFFDEE")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 233; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Petal; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Gold; } }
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
