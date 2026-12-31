// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。

using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>销骨熔流·穿骨（px-tech-xiaogu_guanchuan）：技巧配方薄类，规格见 <see cref="PxRecipeSpecTable.SXiaoguGuanchuan"/>。</summary>
    public sealed class PxTechXiaoguGuanchuan : PxSkillRecipeWrapper
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-xiaogu_guanchuan", "销骨熔流·穿骨", 204, 136, 102, 112, 2.4f, 30, "ground");

        public PxTechXiaoguGuanchuan() : base(PxRecipeSpecTable.SXiaoguGuanchuan) { }
    }
}
