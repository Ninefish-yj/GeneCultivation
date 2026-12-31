// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。

using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>造化水·润枯（px-tech-zaohuashui_runku）：技巧配方薄类，规格见 <see cref="PxRecipeSpecTable.SZaohuashuiRunku"/>。</summary>
    public sealed class PxTechZaohuashuiRunku : PxSkillRecipeWrapper
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-zaohuashui_runku", "造化水·润枯", 252, 166, 126, 138, 1.9f, 30, "ground");

        public PxTechZaohuashuiRunku() : base(PxRecipeSpecTable.SZaohuashuiRunku) { }
    }
}
