// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。

using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>叠焰·三叠焚场（px-tech-dieyan_sandiefenchang）：技巧配方薄类，规格见 <see cref="PxRecipeSpecTable.SDieyanSandiefenchang"/>。</summary>
    public sealed class PxTechDieyanSandiefenchang : PxSkillRecipeWrapper
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-dieyan_sandiefenchang", "叠焰·三叠焚场", 228, 150, 114, 124, 3f, 30, "ground");

        public PxTechDieyanSandiefenchang() : base(PxRecipeSpecTable.SDieyanSandiefenchang) { }
    }
}
