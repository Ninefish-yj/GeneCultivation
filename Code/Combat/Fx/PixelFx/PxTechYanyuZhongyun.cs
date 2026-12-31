// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。

using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>炎狱降临·三重晕（px-tech-yanyu_zhongyun）：技巧配方薄类，规格见 <see cref="PxRecipeSpecTable.SYanyuZhongyun"/>。</summary>
    public sealed class PxTechYanyuZhongyun : PxSkillRecipeWrapper
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanyu_zhongyun", "炎狱降临·三重晕", 204, 136, 102, 112, 3f, 30, "ground");

        public PxTechYanyuZhongyun() : base(PxRecipeSpecTable.SYanyuZhongyun) { }
    }
}
