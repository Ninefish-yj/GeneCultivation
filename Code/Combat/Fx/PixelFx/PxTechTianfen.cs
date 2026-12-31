// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。

using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>天焚·Sky Burn（px-tech-tianfen）：技巧配方薄类，规格见 <see cref="PxRecipeSpecTable.STianfen"/>。</summary>
    public sealed class PxTechTianfen : PxSkillRecipeWrapper
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-tianfen", "天焚·Sky Burn", 288, 190, 144, 160, 3.4f, 30, "ground");

        public PxTechTianfen() : base(PxRecipeSpecTable.STianfen) { }
    }
}
