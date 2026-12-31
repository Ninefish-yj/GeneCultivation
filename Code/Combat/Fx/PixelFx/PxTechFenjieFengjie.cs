// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。

using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>焚界·封界（px-tech-fenjie_fengjie）：技巧配方薄类，规格见 <see cref="PxRecipeSpecTable.SFenjieFengjie"/>。</summary>
    public sealed class PxTechFenjieFengjie : PxSkillRecipeWrapper
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fenjie_fengjie", "焚界·封界", 252, 166, 126, 138, 2.4f, 30, "ground");

        public PxTechFenjieFengjie() : base(PxRecipeSpecTable.SFenjieFengjie) { }
    }
}
