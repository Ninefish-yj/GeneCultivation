using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 满天花点域083·Spark Shower Field（px-tech-dm_sprite_083）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「火雨」（sprite_083）专属领域；主题：大片火星扬天纷纷落下：星芒沿+雨纹+焦底。
    /// 色族 L；盘沿 Spike / 阵纹 Rain / 底纹 Scorch；气象 SkyRain|Embers。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite083 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_083", "满天花点域·Spark Shower Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#180606"), PxColor.Hex("#300C0A"), PxColor.Hex("#4C120E"), PxColor.Hex("#6C1A14"), PxColor.Hex("#8E221A"), PxColor.Hex("#B42C20"), PxColor.Hex("#D83828"),
            PxColor.Hex("#F54832"), PxColor.Hex("#FF6040"), PxColor.Hex("#FF7A50"), PxColor.Hex("#FF9668"), PxColor.Hex("#FFB486"), PxColor.Hex("#FFD6B0"), PxColor.Hex("#FFF8EA")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 449; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Spike; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Rain; } }
        protected override PxWeather Weather { get { return PxWeather.SkyRain | PxWeather.Embers; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Scorch; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "..44444..",
            ".4555554.",
            "..4.4.4..",
            ".A.A.A.A.",
            "..B.B.B..",
            ".A.A.A.A.",
            "..B.B.B..",
            ".A.A.A.A.",
            "..B.B.B..",
            ".........",
            "444444444",
        };
    }
}
