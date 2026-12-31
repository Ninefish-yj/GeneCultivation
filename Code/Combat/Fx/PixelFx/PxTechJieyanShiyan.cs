// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。

using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>劫焰·矢焰（px-tech-jieyan_shiyan）：技巧配方薄类，规格见 <see cref="PxRecipeSpecTable.SJieyanShiyan"/>。</summary>
    public sealed class PxTechJieyanShiyan : PxSkillRecipeWrapper
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-jieyan_shiyan", "劫焰·矢焰", 252, 166, 126, 138, 1.5f, 30, "ground");

        public PxTechJieyanShiyan() : base(PxRecipeSpecTable.SJieyanShiyan) { }
    }
}
