using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 压盖闷火域066·Smothered Coal Field（px-tech-dm_sprite_066）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「闷炭」（sprite_066）专属领域；主题：炭压上盖火闷在下面：灰堆沿+涡纹+伏火环波。
    /// 色族 F；盘沿 Ash / 阵纹 Vortex / 底纹 Ash；气象 Hidden|Ripples|Embers。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite066 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_066", "压盖闷火域·Smothered Coal Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#141210"), PxColor.Hex("#262220"), PxColor.Hex("#3E3834"), PxColor.Hex("#58504A"), PxColor.Hex("#7A716A"), PxColor.Hex("#6E3A1E"), PxColor.Hex("#9C5228"),
            PxColor.Hex("#C46E34"), PxColor.Hex("#E08A44"), PxColor.Hex("#F2A658"), PxColor.Hex("#FFC070"), PxColor.Hex("#FFDA98"), PxColor.Hex("#FFF0C4"), PxColor.Hex("#FFFDF0")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 398; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Ash; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Vortex; } }
        protected override PxWeather Weather { get { return PxWeather.Hidden | PxWeather.Ripples | PxWeather.Embers; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Ash; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            ".4444444.",
            "4ABABABA4",
            "4A.CCC.A4",
            "4AB.C.BA4",
            "4A.CCC.A4",
            "4ABABABA4",
            "4A.CBC.A4",
            "4ABABABA4",
            ".4444444.",
            "..4...4..",
            ".4444444.",
        };
    }
}
