// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。

using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>雏羽·绒光（px-tech-chuyu_rongguang）：技巧配方薄类，规格见 <see cref="PxRecipeSpecTable.SChuyuRongguang"/>。</summary>
    public sealed class PxTechChuyuRongguang : PxSkillRecipeWrapper
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-chuyu_rongguang", "雏羽·绒光", 228, 150, 114, 124, 2.4f, 30, "ground");

        public PxTechChuyuRongguang() : base(PxRecipeSpecTable.SChuyuRongguang) { }
    }
}
