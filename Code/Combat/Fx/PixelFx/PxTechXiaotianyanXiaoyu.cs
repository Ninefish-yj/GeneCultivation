// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。

using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>啸天炎·啸雨（px-tech-xiaotianyan_xiaoyu）：技巧配方薄类，规格见 <see cref="PxRecipeSpecTable.SXiaotianyanXiaoyu"/>。</summary>
    public sealed class PxTechXiaotianyanXiaoyu : PxSkillRecipeWrapper
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-xiaotianyan_xiaoyu", "啸天炎·啸雨", 204, 136, 102, 112, 1.9f, 30, "ground");

        public PxTechXiaotianyanXiaoyu() : base(PxRecipeSpecTable.SXiaotianyanXiaoyu) { }
    }
}
