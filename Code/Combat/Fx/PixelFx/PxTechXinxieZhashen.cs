// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。

using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>薪屑·扎身（px-tech-xinxie_zhashen）：技巧配方薄类，规格见 <see cref="PxRecipeSpecTable.SXinxieZhashen"/>。</summary>
    public sealed class PxTechXinxieZhashen : PxSkillRecipeWrapper
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-xinxie_zhashen", "薪屑·扎身", 180, 124, 90, 102, 2.4f, 30, "ground");

        public PxTechXinxieZhashen() : base(PxRecipeSpecTable.SXinxieZhashen) { }
    }
}
