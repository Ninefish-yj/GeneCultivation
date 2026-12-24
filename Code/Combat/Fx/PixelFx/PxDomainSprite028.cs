using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火涡域028·Whirl Flame Field（px-tech-dm_sprite_028）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「旋焰」（sprite_028）专属领域；主题：火随旋转成涡、涡心最烫：轮齿轮沿+涡纹+螺旋臂。
    /// 色族 I；盘沿 Wheel / 阵纹 Vortex / 底纹 Soil；气象 Spiral|Embers。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite028 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_028", "火涡域·Whirl Flame Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#16070E"), PxColor.Hex("#2C0D18"), PxColor.Hex("#451226"), PxColor.Hex("#631934"), PxColor.Hex("#852344"), PxColor.Hex("#AB2C52"), PxColor.Hex("#D03862"),
            PxColor.Hex("#F0486E"), PxColor.Hex("#FF6078"), PxColor.Hex("#FF7C88"), PxColor.Hex("#FF9898"), PxColor.Hex("#FFB8B0"), PxColor.Hex("#FFD8CC"), PxColor.Hex("#FFF2EA")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 284; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Wheel; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Vortex; } }
        protected override PxWeather Weather { get { return PxWeather.Spiral | PxWeather.Embers; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Soil; } }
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
