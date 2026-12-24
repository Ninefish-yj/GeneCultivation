using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 熔流一线域019·Bonewarm Torrent Field（px-tech-dm_sprite_019）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「销骨熔流」（sprite_019）专属领域；主题：整条熔河收束为一束贯骨：骨脊沿+流注纹+铁底。
    /// 色族 K；盘沿 Rib / 阵纹 Pour / 底纹 Iron；气象 Veins|Embers。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite019 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_019", "熔流一线域·Bonewarm Torrent Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#140E08"), PxColor.Hex("#2A1C10"), PxColor.Hex("#402A18"), PxColor.Hex("#583A22"), PxColor.Hex("#744C2C"), PxColor.Hex("#966238"), PxColor.Hex("#B87C44"),
            PxColor.Hex("#D89852"), PxColor.Hex("#F0B262"), PxColor.Hex("#FFC878"), PxColor.Hex("#FFDA90"), PxColor.Hex("#FFE8AC"), PxColor.Hex("#FFF4D0"), PxColor.Hex("#FFFDF0")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 257; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Rib; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Pour; } }
        protected override PxWeather Weather { get { return PxWeather.Veins | PxWeather.Embers; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Iron; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "....A....",
            "...ABA...",
            "..AB.BA..",
            ".AB...BA.",
            "AB..B..BA",
            ".....B...",
            ".....B...",
            ".....B...",
            ".....B...",
            "....BBB..",
            ".........",
        };
    }
}
