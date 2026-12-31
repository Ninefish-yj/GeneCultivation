// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。

using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>缠筋域·Bind Lash Field（px-tech-dm_sprite_359）：领域场薄类，规格见 <see cref="PxDomainSpecTable.S359"/>。</summary>
    public sealed class PxDomainSprite359 : PxDomainSpriteBase
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dm_sprite_359", "缠筋域·Bind Lash Field", CanvasW, CanvasH, CenterX, CenterY, NominalDuration, Fps, "ground");

        public PxDomainSprite359() : base(PxDomainSpecTable.S359) { }
    }
}
