using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 织丝成衣域092·Weaving Flame Field（px-tech-dm_sprite_092）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「织焰」（sprite_092）专属领域；主题：火衣丝随心跳织进衣料：羽沿+丝羽纹+余烬。
    /// 色族 J；盘沿 Feather / 阵纹 Feathers / 底纹 Soil；气象 Embers|ChaseArcs。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite092 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_092", "织丝成衣域·Weaving Flame Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#1C0C0A"), PxColor.Hex("#361814"), PxColor.Hex("#522520"), PxColor.Hex("#70342C"), PxColor.Hex("#8F473A"), PxColor.Hex("#B45A48"), PxColor.Hex("#D4705A"),
            PxColor.Hex("#F0866C"), PxColor.Hex("#FF9C80"), PxColor.Hex("#FFB096"), PxColor.Hex("#FFC6AE"), PxColor.Hex("#FFDAC6"), PxColor.Hex("#FFECDE"), PxColor.Hex("#FFF9F2")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 476; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Feather; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Feathers; } }
        protected override PxWeather Weather { get { return PxWeather.Embers | PxWeather.ChaseArcs; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Soil; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            ".AAAAAAA.",
            "ABBBBBBBA",
            "ABCCCCBBA",
            "ABCDCDCBA",
            "ABCCCCBBA",
            ".ABCCBBA.",
            "..AB.BA..",
            "..AB.BA..",
            "...ABA...",
            "...4.4...",
            ".........",
        };
    }
}
