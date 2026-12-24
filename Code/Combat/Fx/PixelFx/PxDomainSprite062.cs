using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 闷烫灰域062·Warm Ash Field（px-tech-dm_sprite_062）：六阶纯领域场（WorldBox 像素画风，384×288，96×72 逻辑格 ×4px）。
    /// 超能「热灰」（sprite_062）专属领域；主题：热灰罩身闷着烫：灰堆沿+层纹+灰落伏火。
    /// 色族 N；盘沿 Ash / 阵纹 Strata / 底纹 Ash；气象 AshFall|Hidden|Embers。共用骨架见 <see cref="PxTechDomainField"/>。
    /// </summary>
    public sealed class PxDomainSprite062 : PxTechDomainField
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_062", "闷烫灰域·Warm Ash Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        private static readonly uint[] Pal14 =
        {
            PxColor.Hex("#120D12"), PxColor.Hex("#241A22"), PxColor.Hex("#3A2A34"), PxColor.Hex("#523A46"), PxColor.Hex("#6C4C5A"), PxColor.Hex("#7E3A3E"), PxColor.Hex("#A04A48"),
            PxColor.Hex("#C45C54"), PxColor.Hex("#E4766A"), PxColor.Hex("#FF9080"), PxColor.Hex("#FFAA9A"), PxColor.Hex("#FFC8B8"), PxColor.Hex("#FFE0D4"), PxColor.Hex("#FFF6EE")
        };

        protected override uint[] Pal { get { return Pal14; } }
        protected override int Seed { get { return 386; } }
        protected override bool PeakGlow { get { return true; } }
        protected override int SkyClip { get { return 14; } }
        protected override PxRimStyle Rim { get { return PxRimStyle.Ash; } }
        protected override PxMotifStyle Motif { get { return PxMotifStyle.Strata; } }
        protected override PxWeather Weather { get { return PxWeather.AshFall | PxWeather.Hidden | PxWeather.Embers; } }
        protected override PxGroundStyle GroundStyle { get { return PxGroundStyle.Ash; } }
        protected override string[] Emblem { get { return EmblemRows; } }

        private static readonly string[] EmblemRows =
        {
            "..4.4.4..",
            ".4445444.",
            "445656544",
            "456767654",
            "456767654",
            ".4565654.",
            "..44544..",
            ".4.444.4.",
            "..4.4.4..",
            ".........",
            "444444444",
        };
    }
}
