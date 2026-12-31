// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。

using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>倾盆·覆舟域·Downpour Field（px-tech-dm_sprite_225）：领域场薄类，规格见 <see cref="PxDomainSpecTable.S225"/>。</summary>
    public sealed class PxDomainSprite225 : PxDomainSpriteBase
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_225", "倾盆·覆舟域·Downpour Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        public PxDomainSprite225() : base(PxDomainSpecTable.S225) { }
    }
}
