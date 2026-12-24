using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 天烬垂幕007·Sky Ash Veil（px-tech-dm_sprite_007）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「焚天」（sprite_007）专属领域；主题：天幕被烧裂后垂落的余烬长幕（不是一次性天降火雨）：星芒盘沿+天雨阵纹+垂烬气象；天焚本行的火雨属于大范围 AoE，故另立真领域。
    /// 色族 L；盘沿 Spike / 阵纹 Rain / 底纹 Scorch；气象 SkyRain|Embers|TopFlash。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite007 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_007", "天烬垂幕·Sky Ash Veil", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#180606"), PxColor.Hex("#300C0A"), PxColor.Hex("#4C120E"), PxColor.Hex("#6C1A14"), PxColor.Hex("#8E221A"), PxColor.Hex("#B42C20"), PxColor.Hex("#D83828"),
            PxColor.Hex("#F54832"), PxColor.Hex("#FF6040"), PxColor.Hex("#FF7A50"), PxColor.Hex("#FF9668"), PxColor.Hex("#FFB486"), PxColor.Hex("#FFD6B0"), PxColor.Hex("#FFF8EA")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 221; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Spike; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Rain; } }
        protected override PxWeather Weather { get { return PxWeather.SkyRain | PxWeather.Embers | PxWeather.TopFlash; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Scorch; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "..44444..",
            ".4555554.",
            "455555554",
            "45.4.4.54",
            "455555554",
            ".4444444.",
            "...A.A...",
            "..A.A.A..",
            ".A.A.A.A.",
            ".........",
            "444444444",
        };
    }
}
