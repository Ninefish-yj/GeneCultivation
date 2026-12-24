using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 三晕炉底域024·Hell Descent Field（px-tech-dm_sprite_024）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「炎狱降临」（sprite_024）专属领域；主题：三重赤光叠起、炉底整片压住：三重环沿+层叠纹+热浪环波。
    /// 色族 L；盘沿 Triple / 阵纹 Strata / 底纹 Scorch；气象 Embers|Tide|Ripples。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite024 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_024", "三晕炉底域·Hell Descent Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#180606"), PxColor.Hex("#300C0A"), PxColor.Hex("#4C120E"), PxColor.Hex("#6C1A14"), PxColor.Hex("#8E221A"), PxColor.Hex("#B42C20"), PxColor.Hex("#D83828"),
            PxColor.Hex("#F54832"), PxColor.Hex("#FF6040"), PxColor.Hex("#FF7A50"), PxColor.Hex("#FF9668"), PxColor.Hex("#FFB486"), PxColor.Hex("#FFD6B0"), PxColor.Hex("#FFF8EA")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 272; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Triple; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Strata; } }
        protected override PxWeather Weather { get { return PxWeather.Embers | PxWeather.Tide | PxWeather.Ripples; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Scorch; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            ".4444444.",
            "4ABABABA4",
            "4A.CCC.A4",
            "4AB.C.BA4",
            "4A.CCC.A4",
            "4ABABABA4",
            "4A.CBC.A4",
            "4ABABABA4",
            ".4444444.",
            "..4...4..",
            ".4444444.",
        };
    }
}
