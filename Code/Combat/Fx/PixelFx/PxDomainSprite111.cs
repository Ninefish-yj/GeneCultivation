using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 绒光护域111·Fledgling Feather Field（px-tech-dm_sprite_111）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「雏羽」（sprite_111）专属领域；主题：肩胛透绒羽暖光挡寒风：羽沿+羽纹+飘羽。
    /// 色族 H；盘沿 Feather / 阵纹 Feathers / 底纹 Soil；气象 Embers|FeatherDrift。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite111 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_111", "绒光护域·Fledgling Feather Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#1C1712"), PxColor.Hex("#322A20"), PxColor.Hex("#4A3E30"), PxColor.Hex("#655644"), PxColor.Hex("#85735C"), PxColor.Hex("#A88460"), PxColor.Hex("#C8A478"),
            PxColor.Hex("#E6C494"), PxColor.Hex("#F5D8AC"), PxColor.Hex("#FFE4C0"), PxColor.Hex("#FFEED6"), PxColor.Hex("#FFF6E6"), PxColor.Hex("#FFFCF4"), PxColor.Hex("#FFFFFF")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 533; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Feather; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Feathers; } }
        protected override PxWeather Weather { get { return PxWeather.Embers | PxWeather.FeatherDrift; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Soil; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            ".....AA..",
            "....ABBA.",
            "...AB.CB.",
            "..AB.CBA.",
            ".AB.CBA..",
            ".AB.CBA..",
            "AB.CBA...",
            "AB.CB....",
            "A..BB....",
            "...4.....",
            ".........",
        };
    }
}
