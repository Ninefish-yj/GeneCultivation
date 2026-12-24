using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 热锋一线域049·Flint Strike Field（px-tech-dm_sprite_049）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「火镰」（sprite_049）专属领域；主题：两片火镰磕出一线热锋：斜切沿+斜切纹+石裂。
    /// 色族 L；盘沿 Slash / 阵纹 Slash / 底纹 Crack；气象 ChaseArcs|Embers。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite049 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_049", "热锋一线域·Flint Strike Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#180606"), PxColor.Hex("#300C0A"), PxColor.Hex("#4C120E"), PxColor.Hex("#6C1A14"), PxColor.Hex("#8E221A"), PxColor.Hex("#B42C20"), PxColor.Hex("#D83828"),
            PxColor.Hex("#F54832"), PxColor.Hex("#FF6040"), PxColor.Hex("#FF7A50"), PxColor.Hex("#FF9668"), PxColor.Hex("#FFB486"), PxColor.Hex("#FFD6B0"), PxColor.Hex("#FFF8EA")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 347; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Slash; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Slash; } }
        protected override PxWeather Weather { get { return PxWeather.ChaseArcs | PxWeather.Embers; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Crack; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "....AA...",
            "....ABA..",
            "....ABBA.",
            "....ABBA.",
            "...ABCBA.",
            "...ABCBA.",
            "..AB.CBA.",
            "..AB..A..",
            ".AAB.....",
            "AAA......",
            ".4.......",
        };
    }
}
