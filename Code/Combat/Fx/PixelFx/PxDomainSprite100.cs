using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 骨缝炭响域100·Bone Burn Field（px-tech-dm_sprite_100）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「燃骨」（sprite_100）专属领域；主题：热气顺骨缝钻骨头里像炭响：骨脊沿+骨纹+熔脉。
    /// 色族 H；盘沿 Rib / 阵纹 Bone / 底纹 Scorch；气象 Embers|Veins。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite100 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_100", "骨缝炭响域·Bone Burn Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#1C1712"), PxColor.Hex("#322A20"), PxColor.Hex("#4A3E30"), PxColor.Hex("#655644"), PxColor.Hex("#85735C"), PxColor.Hex("#A88460"), PxColor.Hex("#C8A478"),
            PxColor.Hex("#E6C494"), PxColor.Hex("#F5D8AC"), PxColor.Hex("#FFE4C0"), PxColor.Hex("#FFEED6"), PxColor.Hex("#FFF6E6"), PxColor.Hex("#FFFCF4"), PxColor.Hex("#FFFFFF")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 500; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Rib; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Bone; } }
        protected override PxWeather Weather { get { return PxWeather.Embers | PxWeather.Veins; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Scorch; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "..AA.AA..",
            ".ABBAABA.",
            ".ABBBBB..",
            "..ABBBBA.",
            "...ABBB..",
            "..ABBB...",
            ".ABBBBA..",
            ".ABBBABA.",
            "..AA.ABA.",
            ".....AA..",
            ".........",
        };
    }
}
