// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。

using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>余烬电域·Lingering Ash Field（px-tech-dm_sprite_406）：领域场薄类，规格见 <see cref="PxDomainSpecTable.S406"/>。</summary>
    public sealed class PxDomainSprite406 : PxDomainSpriteBase
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_406", "余烬电域·Lingering Ash Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        public PxDomainSprite406() : base(PxDomainSpecTable.S406) { }
    }
}
