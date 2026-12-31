// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。

using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>渊爆·震身（px-tech-yuanbao_zhenshen）：技巧配方薄类，规格见 <see cref="PxRecipeSpecTable.SYuanbaoZhenshen"/>。</summary>
    public sealed class PxTechYuanbaoZhenshen : PxSkillRecipeWrapper
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yuanbao_zhenshen", "渊爆·震身", 252, 166, 126, 138, 1.8f, 30, "ground");

        public PxTechYuanbaoZhenshen() : base(PxRecipeSpecTable.SYuanbaoZhenshen) { }
    }
}
