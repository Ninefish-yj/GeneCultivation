using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 四面火墙域022·Hell Cage Field（px-tech-dm_sprite_022）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「炎牢」（sprite_022）专属领域；主题：四面火墙合围成牢：方墙盘沿+围网纹+环波。
    /// 色族 L；盘沿 Wall4 / 阵纹 Web / 底纹 Crack；气象 Embers|Ripples。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite022 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_022", "四面火墙域·Hell Cage Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#180606"), PxColor.Hex("#300C0A"), PxColor.Hex("#4C120E"), PxColor.Hex("#6C1A14"), PxColor.Hex("#8E221A"), PxColor.Hex("#B42C20"), PxColor.Hex("#D83828"),
            PxColor.Hex("#F54832"), PxColor.Hex("#FF6040"), PxColor.Hex("#FF7A50"), PxColor.Hex("#FF9668"), PxColor.Hex("#FFB486"), PxColor.Hex("#FFD6B0"), PxColor.Hex("#FFF8EA")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 266; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Wall4; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Web; } }
        protected override PxWeather Weather { get { return PxWeather.Embers | PxWeather.Ripples; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Crack; } }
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
