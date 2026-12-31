// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。

using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>萤火·钻隙（px-tech-yinghuo_zuanxi）：技巧配方薄类，规格见 <see cref="PxRecipeSpecTable.SYinghuoZuanxi"/>。</summary>
    public sealed class PxTechYinghuoZuanxi : PxSkillRecipeWrapper
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yinghuo_zuanxi", "萤火·钻隙", 180, 124, 90, 102, 2.2f, 30, "ground");

        public PxTechYinghuoZuanxi() : base(PxRecipeSpecTable.SYinghuoZuanxi) { }
    }
}
