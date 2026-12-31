// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。

using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>回燃·推火（px-tech-huituran_tuihuo）：技巧配方薄类，规格见 <see cref="PxRecipeSpecTable.SHuituranTuihuo"/>。</summary>
    public sealed class PxTechHuituranTuihuo : PxSkillRecipeWrapper
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huituran_tuihuo", "回燃·推火", 228, 150, 114, 124, 1.7f, 30, "ground");

        public PxTechHuituranTuihuo() : base(PxRecipeSpecTable.SHuituranTuihuo) { }
    }
}
