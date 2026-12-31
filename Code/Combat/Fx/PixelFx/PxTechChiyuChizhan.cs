// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。

using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>赤羽·赤斩（px-tech-chiyu_chizhan）：技巧配方薄类，规格见 <see cref="PxRecipeSpecTable.SChiyuChizhan"/>。</summary>
    public sealed class PxTechChiyuChizhan : PxSkillRecipeWrapper
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-chiyu_chizhan", "赤羽·赤斩", 228, 150, 114, 124, 1.5f, 30, "ground");

        public PxTechChiyuChizhan() : base(PxRecipeSpecTable.SChiyuChizhan) { }
    }
}
