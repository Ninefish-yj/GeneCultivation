// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。

using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>银汉·光尘（px-tech-yinhan_guangchen）：技巧配方薄类，规格见 <see cref="PxRecipeSpecTable.SYinhanGuangchen"/>。</summary>
    public sealed class PxTechYinhanGuangchen : PxSkillRecipeWrapper
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yinhan_guangchen", "银汉·光尘", 228, 150, 114, 124, 1.9f, 30, "ground");

        public PxTechYinhanGuangchen() : base(PxRecipeSpecTable.SYinhanGuangchen) { }
    }
}
