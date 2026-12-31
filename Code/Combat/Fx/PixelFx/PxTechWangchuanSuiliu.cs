// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。

using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>忘川·随流（px-tech-wangchuan_suiliu）：技巧配方薄类，规格见 <see cref="PxRecipeSpecTable.SWangchuanSuiliu"/>。</summary>
    public sealed class PxTechWangchuanSuiliu : PxSkillRecipeWrapper
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-wangchuan_suiliu", "忘川·随流", 252, 166, 126, 138, 1.2f, 30, "ground");

        public PxTechWangchuanSuiliu() : base(PxRecipeSpecTable.SWangchuanSuiliu) { }
    }
}
