using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 悬日灼域110·Blazing Sun Field（px-tech-dm_sprite_110）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「烈阳」（sprite_110）专属领域；主题：身后悬一轮小烈阳照得睁不开眼：金芒沿+日星纹+顶闪。
    /// 色族 C；盘沿 GoldRay / 阵纹 Star / 底纹 GoldDust；气象 Embers|TopFlash|ChaseArcs。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite110 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_110", "悬日灼域·Blazing Sun Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#1A1206"), PxColor.Hex("#33240B"), PxColor.Hex("#4F3810"), PxColor.Hex("#6E5117"), PxColor.Hex("#8F6A1E"), PxColor.Hex("#B88A26"), PxColor.Hex("#D9A62E"),
            PxColor.Hex("#F0C13A"), PxColor.Hex("#FFD44A"), PxColor.Hex("#FFE06A"), PxColor.Hex("#FFEB8E"), PxColor.Hex("#FFF4B8"), PxColor.Hex("#FFFCE0"), PxColor.Hex("#FFFFFF")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 530; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.GoldRay; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Star; } }
        protected override PxWeather Weather { get { return PxWeather.Embers | PxWeather.TopFlash | PxWeather.ChaseArcs; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.GoldDust; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "....A....",
            ".A..B..A.",
            "..ABABA..",
            ".ABCBCBA.",
            "AABCCCBA.",
            ".ABCBCBA.",
            "..ABABA..",
            ".A..B..A.",
            "....A....",
            ".........",
            "444444444",
        };
    }
}
