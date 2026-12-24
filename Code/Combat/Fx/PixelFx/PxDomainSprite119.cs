using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 滚烫雾池域119·Dragon Breath Field（px-tech-dm_sprite_119）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「龙息」（sprite_119）专属领域；主题：鳞缝热气凝长息罩下滚烫雾池：连波沿+鳞纹+热浪伏火。
    /// 色族 K；盘沿 Wave / 阵纹 Scales / 底纹 Crack；气象 Embers|Tide|Hidden。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite119 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_119", "滚烫雾池域·Dragon Breath Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#140E08"), PxColor.Hex("#2A1C10"), PxColor.Hex("#402A18"), PxColor.Hex("#583A22"), PxColor.Hex("#744C2C"), PxColor.Hex("#966238"), PxColor.Hex("#B87C44"),
            PxColor.Hex("#D89852"), PxColor.Hex("#F0B262"), PxColor.Hex("#FFC878"), PxColor.Hex("#FFDA90"), PxColor.Hex("#FFE8AC"), PxColor.Hex("#FFF4D0"), PxColor.Hex("#FFFDF0")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 557; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Wave; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Scales; } }
        protected override PxWeather Weather { get { return PxWeather.Embers | PxWeather.Tide | PxWeather.Hidden; } }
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
