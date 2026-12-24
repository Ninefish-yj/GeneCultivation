using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 赤鳞护体域118·Dragon Scales Field（px-tech-dm_sprite_118）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「龙鳞」（sprite_118）专属领域；主题：皮肉下浮细密赤鳞硬过铁：骨脊沿+鳞纹+伏火。
    /// 色族 B；盘沿 Rib / 阵纹 Scales / 底纹 Crack；气象 Embers|Hidden。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite118 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_118", "赤鳞护体域·Dragon Scales Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#160404"), PxColor.Hex("#2E0806"), PxColor.Hex("#4A0D0A"), PxColor.Hex("#6A120E"), PxColor.Hex("#8F1A10"), PxColor.Hex("#B82214"), PxColor.Hex("#D9301A"),
            PxColor.Hex("#F0421E"), PxColor.Hex("#FF5A28"), PxColor.Hex("#FF7A34"), PxColor.Hex("#FF9E48"), PxColor.Hex("#FFC468"), PxColor.Hex("#FFE6A8"), PxColor.Hex("#FFFBE8")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 554; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Rib; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Scales; } }
        protected override PxWeather Weather { get { return PxWeather.Embers | PxWeather.Hidden; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Crack; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            ".AAAAAAA.",
            "ABBBBBBBA",
            "AB45654BA",
            "ABBBBBBBA",
            "AB45A54BA",
            "ABBBBBBBA",
            "AB45654BA",
            "ABBBBBBBA",
            ".4444444.",
            "..4...4..",
            ".4444444.",
        };
    }
}
