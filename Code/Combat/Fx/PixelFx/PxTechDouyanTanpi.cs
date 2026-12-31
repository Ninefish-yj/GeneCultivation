// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。

using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>豆焰·弹皮（px-tech-douyan_tanpi）：技巧配方薄类，规格见 <see cref="PxRecipeSpecTable.SDouyanTanpi"/>。</summary>
    public sealed class PxTechDouyanTanpi : PxSkillRecipeWrapper
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-douyan_tanpi", "豆焰·弹皮", 228, 150, 114, 124, 1.5f, 30, "ground");

        public PxTechDouyanTanpi() : base(PxRecipeSpecTable.SDouyanTanpi) { }
    }
}
