using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 定身铁焰域098·Cast Flame Field（px-tech-dm_sprite_098）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「铸铁焰」（sprite_098）专属领域；主题：淬焰压成实心铁焰定身：方墙沿+环纹+向心。
    /// 色族 E；盘沿 Wall4 / 阵纹 Rings / 底纹 Iron；气象 Embers|Inward。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite098 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_098", "定身铁焰域·Cast Flame Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#120B08"), PxColor.Hex("#241710"), PxColor.Hex("#38241A"), PxColor.Hex("#503222"), PxColor.Hex("#6B4630"), PxColor.Hex("#8A2A14"), PxColor.Hex("#B43C18"),
            PxColor.Hex("#DA541E"), PxColor.Hex("#F26A24"), PxColor.Hex("#FF862E"), PxColor.Hex("#FFA840"), PxColor.Hex("#FFC65C"), PxColor.Hex("#FFE290"), PxColor.Hex("#FFFAD8")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 494; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Wall4; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Rings; } }
        protected override PxWeather Weather { get { return PxWeather.Embers | PxWeather.Inward; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Iron; } }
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
