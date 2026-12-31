// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。

using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>渊怒·回影（px-tech-yuannu_huiying）：技巧配方薄类，规格见 <see cref="PxRecipeSpecTable.SYuannuHuiying"/>。</summary>
    public sealed class PxTechYuannuHuiying : PxSkillRecipeWrapper
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yuannu_huiying", "渊怒·回影", 252, 166, 126, 138, 1.2f, 30, "ground");

        public PxTechYuannuHuiying() : base(PxRecipeSpecTable.SYuannuHuiying) { }
    }
}
