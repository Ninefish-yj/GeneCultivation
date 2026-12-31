// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。

using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>回水·拖底（px-tech-huisui_tuodi）：技巧配方薄类，规格见 <see cref="PxRecipeSpecTable.SHuisuiTuodi"/>。</summary>
    public sealed class PxTechHuisuiTuodi : PxSkillRecipeWrapper
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huisui_tuodi", "回水·拖底", 204, 136, 102, 112, 1.8f, 30, "ground");

        public PxTechHuisuiTuodi() : base(PxRecipeSpecTable.SHuisuiTuodi) { }
    }
}
