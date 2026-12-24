using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 白烬焚身域037·Full Burn White Ash Field（px-tech-dm_sprite_037）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「尽燃」（sprite_037）专属领域；主题：尽燃之后余烬长冷：白热余烬叠层铺开（燃身火柱/一怒成灰属一次性 AoE，另立常燃白烬场）。
    /// 色族 H；盘沿 Flame / 阵纹 Strata / 底纹 Scorch；气象 Embers|Hidden|TopFlash。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite037 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_037", "白烬焚身域·Full Burn White Ash Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#1C1712"), PxColor.Hex("#322A20"), PxColor.Hex("#4A3E30"), PxColor.Hex("#655644"), PxColor.Hex("#85735C"), PxColor.Hex("#A88460"), PxColor.Hex("#C8A478"),
            PxColor.Hex("#E6C494"), PxColor.Hex("#F5D8AC"), PxColor.Hex("#FFE4C0"), PxColor.Hex("#FFEED6"), PxColor.Hex("#FFF6E6"), PxColor.Hex("#FFFCF4"), PxColor.Hex("#FFFFFF")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 311; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Flame; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Strata; } }
        protected override PxWeather Weather { get { return PxWeather.Embers | PxWeather.Hidden | PxWeather.TopFlash; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Scorch; } }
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
