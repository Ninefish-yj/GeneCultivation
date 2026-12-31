// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。

using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>火引·散点（px-tech-huoyin_sandian）：技巧配方薄类，规格见 <see cref="PxRecipeSpecTable.SHuoyinSandian"/>。</summary>
    public sealed class PxTechHuoyinSandian : PxSkillRecipeWrapper
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huoyin_sandian", "火引·散点", 180, 124, 90, 102, 2.2f, 30, "ground");

        public PxTechHuoyinSandian() : base(PxRecipeSpecTable.SHuoyinSandian) { }
    }
}
