using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 不灭印域060·Scorch Mark Field（px-tech-dm_sprite_060）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「焦痕」（sprite_060）专属领域；主题：在木石皮肉摁下一道焦痕：裂口沿+层纹+伏火。
    /// 色族 F；盘沿 Crack / 阵纹 Strata / 底纹 Scorch；气象 Embers|Hidden。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite060 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_060", "不灭印域·Scorch Mark Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#141210"), PxColor.Hex("#262220"), PxColor.Hex("#3E3834"), PxColor.Hex("#58504A"), PxColor.Hex("#7A716A"), PxColor.Hex("#6E3A1E"), PxColor.Hex("#9C5228"),
            PxColor.Hex("#C46E34"), PxColor.Hex("#E08A44"), PxColor.Hex("#F2A658"), PxColor.Hex("#FFC070"), PxColor.Hex("#FFDA98"), PxColor.Hex("#FFF0C4"), PxColor.Hex("#FFFDF0")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 380; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Crack; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Strata; } }
        protected override PxWeather Weather { get { return PxWeather.Embers | PxWeather.Hidden; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Scorch; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            ".AAAAAAA.",
            "ABBBBBBBA",
            "AB.CCC.BA",
            "AB.C.C.BA",
            "AB.CCC.BA",
            "ABBBBBBBA",
            "AB.CCC.BA",
            "ABBBBBBBA",
            ".4444444.",
            "..44444..",
            "...444...",
        };
    }
}
