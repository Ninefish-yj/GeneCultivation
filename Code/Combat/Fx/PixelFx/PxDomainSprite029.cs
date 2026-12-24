using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 横焰幕域029·Blaze Curtain Field（px-tech-dm_sprite_029）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「炽幕」（sprite_029）专属领域；主题：一幕炽焰横在敌我之间：方墙沿+幕纹+环波。
    /// 色族 B；盘沿 Wall4 / 阵纹 Strata / 底纹 Scorch；气象 Embers|Tide|Ripples。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite029 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_029", "横焰幕域·Blaze Curtain Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#160404"), PxColor.Hex("#2E0806"), PxColor.Hex("#4A0D0A"), PxColor.Hex("#6A120E"), PxColor.Hex("#8F1A10"), PxColor.Hex("#B82214"), PxColor.Hex("#D9301A"),
            PxColor.Hex("#F0421E"), PxColor.Hex("#FF5A28"), PxColor.Hex("#FF7A34"), PxColor.Hex("#FF9E48"), PxColor.Hex("#FFC468"), PxColor.Hex("#FFE6A8"), PxColor.Hex("#FFFBE8")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 287; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Wall4; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Strata; } }
        protected override PxWeather Weather { get { return PxWeather.Embers | PxWeather.Tide | PxWeather.Ripples; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Scorch; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "ABABABABA",
            "ABABABABA",
            "BABABABAB",
            "444444444",
            "ABABABABA",
            "ABABABABA",
            "BABABABAB",
            "444444444",
            "ABABABABA",
            "ABABABABA",
            "BABABABAB",
        };
    }
}
