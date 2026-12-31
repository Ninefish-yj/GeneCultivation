// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。

using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>天渊·天渊域·Sky Abyss Field（px-tech-dm_sprite_252）：领域场薄类，规格见 <see cref="PxDomainSpecTable.S252"/>。</summary>
    public sealed class PxDomainSprite252 : PxDomainSpriteBase
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_252", "天渊·天渊域·Sky Abyss Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        public PxDomainSprite252() : base(PxDomainSpecTable.S252) { }
    }
}
