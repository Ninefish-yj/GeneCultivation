// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。

using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>焦痕·旧创（px-tech-jiaohen_jiuchuang）：技巧配方薄类，规格见 <see cref="PxRecipeSpecTable.SJiaohenJiuchuang"/>。</summary>
    public sealed class PxTechJiaohenJiuchuang : PxSkillRecipeWrapper
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-jiaohen_jiuchuang", "焦痕·旧创", 180, 124, 90, 102, 2.6f, 30, "ground");

        public PxTechJiaohenJiuchuang() : base(PxRecipeSpecTable.SJiaohenJiuchuang) { }
    }
}
