// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。

using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>熔滴·沉甲（px-tech-rongdi_chenjia）：技巧配方薄类，规格见 <see cref="PxRecipeSpecTable.SRongdiChenjia"/>。</summary>
    public sealed class PxTechRongdiChenjia : PxSkillRecipeWrapper
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-rongdi_chenjia", "熔滴·沉甲", 204, 136, 102, 112, 2.2f, 30, "ground");

        public PxTechRongdiChenjia() : base(PxRecipeSpecTable.SRongdiChenjia) { }
    }
}
