using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 膛口横焰域070·Stove Chamber Field（px-tech-dm_sprite_070）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「灶膛」（sprite_070）专属领域；主题：灶膛一开火舌横卷三尺：焰沿+火口纹+热浪。
    /// 色族 E；盘沿 Flame / 阵纹 Crater / 底纹 Crack；气象 Embers|Tide。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite070 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_070", "膛口横焰域·Stove Chamber Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#120B08"), PxColor.Hex("#241710"), PxColor.Hex("#38241A"), PxColor.Hex("#503222"), PxColor.Hex("#6B4630"), PxColor.Hex("#8A2A14"), PxColor.Hex("#B43C18"),
            PxColor.Hex("#DA541E"), PxColor.Hex("#F26A24"), PxColor.Hex("#FF862E"), PxColor.Hex("#FFA840"), PxColor.Hex("#FFC65C"), PxColor.Hex("#FFE290"), PxColor.Hex("#FFFAD8")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 410; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Flame; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Crater; } }
        protected override PxWeather Weather { get { return PxWeather.Embers | PxWeather.Tide; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Crack; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            ".........",
            ".AAAAAAA.",
            "ABBBBBBBA",
            "ABCCCCBBA",
            ".ABCDCBA.",
            "..ABCBA..",
            "...ABA...",
            "..44444..",
            ".4444444.",
            ".........",
            "444444444",
        };
    }
}
