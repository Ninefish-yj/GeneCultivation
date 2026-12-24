using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 万火朝宗域136·Fire Lord Sovereign Field（px-tech-dm_sprite_136）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「火主」（sprite_136）专属领域；主题：万火之主：金芒盘沿+王座阵纹+万火俯首弯弧向心归朝，涵盖全体下位火系。
    /// 色族 H；盘沿 GoldRay / 阵纹 Throne / 底纹 GoldDust；气象 ChaseArcs|Bow|Inward|Embers。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite136 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_136", "万火朝宗域·Fire Lord Sovereign Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#1C1712"), PxColor.Hex("#322A20"), PxColor.Hex("#4A3E30"), PxColor.Hex("#655644"), PxColor.Hex("#85735C"), PxColor.Hex("#A88460"), PxColor.Hex("#C8A478"),
            PxColor.Hex("#E6C494"), PxColor.Hex("#F5D8AC"), PxColor.Hex("#FFE4C0"), PxColor.Hex("#FFEED6"), PxColor.Hex("#FFF6E6"), PxColor.Hex("#FFFCF4"), PxColor.Hex("#FFFFFF")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 608; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.GoldRay; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Throne; } }
        protected override PxWeather Weather { get { return PxWeather.ChaseArcs | PxWeather.Bow | PxWeather.Inward | PxWeather.Embers; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.GoldDust; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "A...A...A",
            "AB.A.A.BA",
            "ABABABABA",
            "ABBBBBBBA",
            "ABCDCDCBA",
            "ABBBBBBBA",
            "444444444",
            ".4444444.",
            "..44444..",
            ".........",
            "444444444",
        };
    }
}
