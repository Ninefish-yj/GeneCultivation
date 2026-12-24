using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 灼冕加身域030·Corona of Blaze Field（px-tech-dm_sprite_030）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「炽焰冠」（sprite_030）专属领域；主题：一圈炽焰凝成冠冕：金芒沿+金珠纹+俯首弯弧。
    /// 色族 C；盘沿 GoldRay / 阵纹 Gold / 底纹 GoldDust；气象 Embers|ChaseArcs|Bow。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite030 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_030", "灼冕加身域·Corona of Blaze Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#1A1206"), PxColor.Hex("#33240B"), PxColor.Hex("#4F3810"), PxColor.Hex("#6E5117"), PxColor.Hex("#8F6A1E"), PxColor.Hex("#B88A26"), PxColor.Hex("#D9A62E"),
            PxColor.Hex("#F0C13A"), PxColor.Hex("#FFD44A"), PxColor.Hex("#FFE06A"), PxColor.Hex("#FFEB8E"), PxColor.Hex("#FFF4B8"), PxColor.Hex("#FFFCE0"), PxColor.Hex("#FFFFFF")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 290; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.GoldRay; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Gold; } }
        protected override PxWeather Weather { get { return PxWeather.Embers | PxWeather.ChaseArcs | PxWeather.Bow; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.GoldDust; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "A...A...A",
            "AB.A.A.BA",
            "ABABABABA",
            "ABBBBBBBA",
            "ABCDCDCBA",
            "ABBBBBBBA",
            "444444444",
            ".4444444.",
            "..44444..",
            ".........",
            "444444444",
        };
    }
}
