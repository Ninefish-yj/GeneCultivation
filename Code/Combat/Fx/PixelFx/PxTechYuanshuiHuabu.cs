// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。

using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>原水·滑步（px-tech-yuanshui_huabu）：技巧配方薄类，规格见 <see cref="PxRecipeSpecTable.SYuanshuiHuabu"/>。</summary>
    public sealed class PxTechYuanshuiHuabu : PxSkillRecipeWrapper
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yuanshui_huabu", "原水·滑步", 252, 166, 126, 138, 1.3f, 30, "ground");

        public PxTechYuanshuiHuabu() : base(PxRecipeSpecTable.SYuanshuiHuabu) { }
    }
}
