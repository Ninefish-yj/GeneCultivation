using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 热灰拖步域056·Cinder Slag Field（px-tech-dm_sprite_056）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「炉渣」（sprite_056）专属领域；主题：烧剩炉渣撒地热灰贴脚：灰堆沿+层纹+灰落。
    /// 色族 M；盘沿 Ash / 阵纹 Strata / 底纹 Ash；气象 AshFall|Embers。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite056 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_056", "热灰拖步域·Cinder Slag Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#1A140A"), PxColor.Hex("#332816"), PxColor.Hex("#4E3E22"), PxColor.Hex("#6B562E"), PxColor.Hex("#8A7040"), PxColor.Hex("#AA8A52"), PxColor.Hex("#C8A466"),
            PxColor.Hex("#E4BE7C"), PxColor.Hex("#FFD494"), PxColor.Hex("#FFE0A8"), PxColor.Hex("#FFEABC"), PxColor.Hex("#FFF2D0"), PxColor.Hex("#FFF8E2"), PxColor.Hex("#FFFDF2")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 368; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Ash; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Strata; } }
        protected override PxWeather Weather { get { return PxWeather.AshFall | PxWeather.Embers; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Ash; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            ".4.4.4.4.",
            "445454544",
            ".4.4.4.4.",
            "...454...",
            "..45654..",
            ".4567654.",
            ".467A764.",
            "..45654..",
            "...454...",
            "....4....",
            ".........",
        };
    }
}
