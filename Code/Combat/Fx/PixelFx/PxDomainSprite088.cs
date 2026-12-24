using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 追身符域088·Burning Talisman Field（px-tech-dm_sprite_088）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「燃符」（sprite_088）专属领域；主题：符尾点寿火贴地追人：焰沿+符纹+向心。
    /// 色族 C；盘沿 Flame / 阵纹 Glyphs / 底纹 Soil；气象 Embers|ChaseArcs|Inward。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite088 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_088", "追身符域·Burning Talisman Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#1A1206"), PxColor.Hex("#33240B"), PxColor.Hex("#4F3810"), PxColor.Hex("#6E5117"), PxColor.Hex("#8F6A1E"), PxColor.Hex("#B88A26"), PxColor.Hex("#D9A62E"),
            PxColor.Hex("#F0C13A"), PxColor.Hex("#FFD44A"), PxColor.Hex("#FFE06A"), PxColor.Hex("#FFEB8E"), PxColor.Hex("#FFF4B8"), PxColor.Hex("#FFFCE0"), PxColor.Hex("#FFFFFF")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 464; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Flame; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Glyphs; } }
        protected override PxWeather Weather { get { return PxWeather.Embers | PxWeather.ChaseArcs | PxWeather.Inward; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Soil; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            ".AAAAAAA.",
            "ABBBBBBBA",
            "AB.CCC.BA",
            "AB.C.C.BA",
            "AB.CCC.BA",
            "ABBBBBBBA",
            "AB.CCC.BA",
            "ABBBBBBBA",
            ".4444444.",
            "..44444..",
            "...444...",
        };
    }
}
