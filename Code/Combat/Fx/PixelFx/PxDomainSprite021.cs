using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 收枷火环域021·Shackle Flame Field（px-tech-dm_sprite_021）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「枷焰」（sprite_021）专属领域；主题：火落地成环一点点收紧：细环沿+环阵+向心收枷。
    /// 色族 I；盘沿 Ring / 阵纹 Rings / 底纹 Soil；气象 ChaseArcs|Inward|Embers。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite021 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_021", "收枷火环域·Shackle Flame Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#16070E"), PxColor.Hex("#2C0D18"), PxColor.Hex("#451226"), PxColor.Hex("#631934"), PxColor.Hex("#852344"), PxColor.Hex("#AB2C52"), PxColor.Hex("#D03862"),
            PxColor.Hex("#F0486E"), PxColor.Hex("#FF6078"), PxColor.Hex("#FF7C88"), PxColor.Hex("#FF9898"), PxColor.Hex("#FFB8B0"), PxColor.Hex("#FFD8CC"), PxColor.Hex("#FFF2EA")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 263; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Ring; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Rings; } }
        protected override PxWeather Weather { get { return PxWeather.ChaseArcs | PxWeather.Inward | PxWeather.Embers; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Soil; } }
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
