using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 赤羽贴臂域113·Scarlet Plumes Field（px-tech-dm_sprite_113）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「赤羽」（sprite_113）专属领域；主题：短羽烧赤贴臂与脊：羽沿+羽纹+飘羽追逐。
    /// 色族 B；盘沿 Feather / 阵纹 Feathers / 底纹 Soil；气象 Embers|FeatherDrift|ChaseArcs。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite113 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_113", "赤羽贴臂域·Scarlet Plumes Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#160404"), PxColor.Hex("#2E0806"), PxColor.Hex("#4A0D0A"), PxColor.Hex("#6A120E"), PxColor.Hex("#8F1A10"), PxColor.Hex("#B82214"), PxColor.Hex("#D9301A"),
            PxColor.Hex("#F0421E"), PxColor.Hex("#FF5A28"), PxColor.Hex("#FF7A34"), PxColor.Hex("#FF9E48"), PxColor.Hex("#FFC468"), PxColor.Hex("#FFE6A8"), PxColor.Hex("#FFFBE8")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 539; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Feather; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Feathers; } }
        protected override PxWeather Weather { get { return PxWeather.Embers | PxWeather.FeatherDrift | PxWeather.ChaseArcs; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Soil; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            ".....AA..",
            "....ABBA.",
            "...AB.CB.",
            "..AB.CBA.",
            ".AB.CBA..",
            ".AB.CBA..",
            "AB.CBA...",
            "AB.CB....",
            "A..BB....",
            "...4.....",
            ".........",
        };
    }
}
