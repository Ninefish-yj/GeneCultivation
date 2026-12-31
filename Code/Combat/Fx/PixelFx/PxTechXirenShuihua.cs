// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。

using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>洗刃·水化（px-tech-xiren_shuihua）：技巧配方薄类，规格见 <see cref="PxRecipeSpecTable.SXirenShuihua"/>。</summary>
    public sealed class PxTechXirenShuihua : PxSkillRecipeWrapper
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-xiren_shuihua", "洗刃·水化", 180, 124, 90, 102, 1.5f, 30, "ground");

        public PxTechXirenShuihua() : base(PxRecipeSpecTable.SXirenShuihua) { }
    }
}
