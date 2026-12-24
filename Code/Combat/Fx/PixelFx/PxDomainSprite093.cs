using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 流炎披域093·Mantle of Flame Field（px-tech-dm_sprite_093）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「披炎」（sprite_093）专属领域；主题：肩背披一层流动的炎色：焰沿+流羽纹+热浪。
    /// 色族 B；盘沿 Flame / 阵纹 Feathers / 底纹 Soil；气象 Embers|Tide。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite093 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_093", "流炎披域·Mantle of Flame Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#160404"), PxColor.Hex("#2E0806"), PxColor.Hex("#4A0D0A"), PxColor.Hex("#6A120E"), PxColor.Hex("#8F1A10"), PxColor.Hex("#B82214"), PxColor.Hex("#D9301A"),
            PxColor.Hex("#F0421E"), PxColor.Hex("#FF5A28"), PxColor.Hex("#FF7A34"), PxColor.Hex("#FF9E48"), PxColor.Hex("#FFC468"), PxColor.Hex("#FFE6A8"), PxColor.Hex("#FFFBE8")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 479; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Flame; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Feathers; } }
        protected override PxWeather Weather { get { return PxWeather.Embers | PxWeather.Tide; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Soil; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "....AAA..",
            "..AABBA..",
            ".AABCCBA.",
            "AABCCDBA.",
            "ABBCCDBA.",
            ".ABCCBA..",
            "..ABBA...",
            "...AA....",
            "....A....",
            ".........",
            "..44444..",
        };
    }
}
