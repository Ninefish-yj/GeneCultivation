// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。

using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>落火小域·Charcoal Spark Field（px-tech-dm_sprite_048）：领域场薄类，规格见 <see cref="PxDomainSpecTable.S048"/>。</summary>
    public sealed class PxDomainSprite048 : PxDomainSpriteBase
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_048", "落火小域·Charcoal Spark Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        public PxDomainSprite048() : base(PxDomainSpecTable.S048) { }
    }
}
