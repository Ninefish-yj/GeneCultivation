using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 不熄心火域042·Crucible Heart Field（px-tech-dm_sprite_042）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「炉心」（sprite_042）专属领域；主题：胸口安一颗不灭炉心：环沿+环纹+心脉。
    /// 色族 E；盘沿 Ring / 阵纹 Rings / 底纹 Iron；气象 Heart|Embers。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite042 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_042", "不熄心火域·Crucible Heart Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#120B08"), PxColor.Hex("#241710"), PxColor.Hex("#38241A"), PxColor.Hex("#503222"), PxColor.Hex("#6B4630"), PxColor.Hex("#8A2A14"), PxColor.Hex("#B43C18"),
            PxColor.Hex("#DA541E"), PxColor.Hex("#F26A24"), PxColor.Hex("#FF862E"), PxColor.Hex("#FFA840"), PxColor.Hex("#FFC65C"), PxColor.Hex("#FFE290"), PxColor.Hex("#FFFAD8")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 326; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Ring; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Rings; } }
        protected override PxWeather Weather { get { return PxWeather.Heart | PxWeather.Embers; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Iron; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "..AA.AA..",
            ".ABBAABA.",
            "ABCCCBBBA",
            "ABCDCCCBA",
            "ABCDCCCBA",
            ".ABCCBBA.",
            "..ABCBA..",
            "...ABA...",
            "....A....",
            ".........",
            "..44444..",
        };
    }
}
