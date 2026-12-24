using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 吞焰喉域040·Furnace Throat Field（px-tech-dm_sprite_040）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「炉喉」（sprite_040）专属领域；主题：炉喉吸气再喷白亮光：环沿+涡纹+向心气流。
    /// 色族 E；盘沿 Ring / 阵纹 Vortex / 底纹 Iron；气象 Inward|Embers。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite040 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_040", "吞焰喉域·Furnace Throat Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#120B08"), PxColor.Hex("#241710"), PxColor.Hex("#38241A"), PxColor.Hex("#503222"), PxColor.Hex("#6B4630"), PxColor.Hex("#8A2A14"), PxColor.Hex("#B43C18"),
            PxColor.Hex("#DA541E"), PxColor.Hex("#F26A24"), PxColor.Hex("#FF862E"), PxColor.Hex("#FFA840"), PxColor.Hex("#FFC65C"), PxColor.Hex("#FFE290"), PxColor.Hex("#FFFAD8")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 320; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Ring; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Vortex; } }
        protected override PxWeather Weather { get { return PxWeather.Inward | PxWeather.Embers; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Iron; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "...AAAAA.",
            ".AA.....A",
            "A...AAA..",
            "A..A...A.",
            "A.A..CC.A",
            "A.A...A.A",
            ".A..A...A",
            "..A...A..",
            "...AAAA..",
            ".........",
            "444444444",
        };
    }
}
