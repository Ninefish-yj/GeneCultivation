// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。

using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>油灯·添焰（px-tech-youdeng_tianyan）：技巧配方薄类，规格见 <see cref="PxRecipeSpecTable.SYoudengTianyan"/>。</summary>
    public sealed class PxTechYoudengTianyan : PxSkillRecipeWrapper
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-youdeng_tianyan", "油灯·添焰", 180, 124, 90, 102, 2.8f, 30, "ground");

        public PxTechYoudengTianyan() : base(PxRecipeSpecTable.SYoudengTianyan) { }
    }
}
