using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 灰下红炭域065·Buried Ember Field（px-tech-dm_sprite_065）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「埋炭」（sprite_065）专属领域；主题：红炭埋灰面冷脚烫：灰堆沿+环纹+伏火。
    /// 色族 F；盘沿 Ash / 阵纹 Rings / 底纹 Ash；气象 Hidden|Embers。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite065 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_065", "灰下红炭域·Buried Ember Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#141210"), PxColor.Hex("#262220"), PxColor.Hex("#3E3834"), PxColor.Hex("#58504A"), PxColor.Hex("#7A716A"), PxColor.Hex("#6E3A1E"), PxColor.Hex("#9C5228"),
            PxColor.Hex("#C46E34"), PxColor.Hex("#E08A44"), PxColor.Hex("#F2A658"), PxColor.Hex("#FFC070"), PxColor.Hex("#FFDA98"), PxColor.Hex("#FFF0C4"), PxColor.Hex("#FFFDF0")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 395; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Ash; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Rings; } }
        protected override PxWeather Weather { get { return PxWeather.Hidden | PxWeather.Embers; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Ash; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "....4....",
            "...454...",
            "..45654..",
            ".4567654.",
            ".467A764.",
            "4567A7654",
            "456789654",
            ".4567654.",
            "..44544..",
            ".4.444.4.",
            "444444444",
        };
    }
}
