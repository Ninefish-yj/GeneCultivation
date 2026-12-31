// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。

using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>忘川·散忆（px-tech-wangchuan_sanyi）：技巧配方薄类，规格见 <see cref="PxRecipeSpecTable.SWangchuanSanyi"/>。</summary>
    public sealed class PxTechWangchuanSanyi : PxSkillRecipeWrapper
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-wangchuan_sanyi", "忘川·散忆", 252, 166, 126, 138, 2.8f, 30, "ground");

        public PxTechWangchuanSanyi() : base(PxRecipeSpecTable.SWangchuanSanyi) { }
    }
}
