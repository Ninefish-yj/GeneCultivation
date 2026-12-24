using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 清啸压气域115·Phoenix Cry Field（px-tech-dm_sprite_115）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「凤鸣」（sprite_115）专属领域；主题：清越长啸压人勇气：羽沿+羽纹+环波俯首。
    /// 色族 C；盘沿 Feather / 阵纹 Feathers / 底纹 GoldDust；气象 Ripples|Bow|Embers。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite115 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_115", "清啸压气域·Phoenix Cry Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#1A1206"), PxColor.Hex("#33240B"), PxColor.Hex("#4F3810"), PxColor.Hex("#6E5117"), PxColor.Hex("#8F6A1E"), PxColor.Hex("#B88A26"), PxColor.Hex("#D9A62E"),
            PxColor.Hex("#F0C13A"), PxColor.Hex("#FFD44A"), PxColor.Hex("#FFE06A"), PxColor.Hex("#FFEB8E"), PxColor.Hex("#FFF4B8"), PxColor.Hex("#FFFCE0"), PxColor.Hex("#FFFFFF")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 545; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Feather; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Feathers; } }
        protected override PxWeather Weather { get { return PxWeather.Ripples | PxWeather.Bow | PxWeather.Embers; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.GoldDust; } }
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
