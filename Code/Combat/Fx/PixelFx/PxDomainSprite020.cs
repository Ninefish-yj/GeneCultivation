using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 暗焰压气域020·Hell Ember Field（px-tech-dm_sprite_020）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「狱火」（sprite_020）专属领域；主题：暗焰压气力不烧皮肉：焰沿+环扣纹+焦底。
    /// 色族 B；盘沿 Flame / 阵纹 Rings / 底纹 Scorch；气象 Embers|Hidden。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite020 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_020", "暗焰压气域·Hell Ember Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#160404"), PxColor.Hex("#2E0806"), PxColor.Hex("#4A0D0A"), PxColor.Hex("#6A120E"), PxColor.Hex("#8F1A10"), PxColor.Hex("#B82214"), PxColor.Hex("#D9301A"),
            PxColor.Hex("#F0421E"), PxColor.Hex("#FF5A28"), PxColor.Hex("#FF7A34"), PxColor.Hex("#FF9E48"), PxColor.Hex("#FFC468"), PxColor.Hex("#FFE6A8"), PxColor.Hex("#FFFBE8")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 260; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Flame; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Rings; } }
        protected override PxWeather Weather { get { return PxWeather.Embers | PxWeather.Hidden; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Scorch; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "..AAAAA..",
            ".AB...BA.",
            ".AB...BA.",
            "AAAAAAAAA",
            "ABBBBBBBA",
            "ABBC.CBBA",
            "ABBC.CBBA",
            "ABBBBBBBA",
            "444444444",
            ".........",
            ".........",
        };
    }
}
