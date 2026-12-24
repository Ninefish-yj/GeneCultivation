using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 逆鳞灼域121·Dragon Wrath Field（px-tech-dm_sprite_121）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「龙怒」（sprite_121）专属领域；主题：鳞片倒竖热意冲破皮肉成常燃逆鳞区：星芒沿+鳞纹+热浪环波。
    /// 色族 B；盘沿 Spike / 阵纹 Scales / 底纹 Crack；气象 Embers|Tide|Ripples。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite121 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_121", "逆鳞灼域·Dragon Wrath Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#160404"), PxColor.Hex("#2E0806"), PxColor.Hex("#4A0D0A"), PxColor.Hex("#6A120E"), PxColor.Hex("#8F1A10"), PxColor.Hex("#B82214"), PxColor.Hex("#D9301A"),
            PxColor.Hex("#F0421E"), PxColor.Hex("#FF5A28"), PxColor.Hex("#FF7A34"), PxColor.Hex("#FF9E48"), PxColor.Hex("#FFC468"), PxColor.Hex("#FFE6A8"), PxColor.Hex("#FFFBE8")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 563; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Spike; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Scales; } }
        protected override PxWeather Weather { get { return PxWeather.Embers | PxWeather.Tide | PxWeather.Ripples; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Crack; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "A......A.",
            "AB....ABA",
            "ABA..ABBA",
            "ABBAABCA.",
            ".ABBCDBA.",
            "..ABCDA..",
            ".AABCDA..",
            "ABA.ABA..",
            "A....A...",
            "....4....",
            "...444...",
        };
    }
}
