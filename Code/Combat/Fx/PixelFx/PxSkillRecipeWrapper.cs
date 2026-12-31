// 由 tools/gen_pxfx_specs.py 从 tools/pxfx_data/*.json 确定性生成，勿手改。
// 重构自 418 领域薄类 + 706 配方包装；数值 / 颜色 / 元数据与迁移前逐项一致，零行为变化。

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 技巧配方薄类共享基类：按规格构造 <see cref="PxSkillRecipe"/> 并转发 Update / DrawBack / Draw。
    /// 子类只保留 <see cref="PxEffectMeta"/> 与规格引用；母题绘制统一走 <see cref="PxSkillKit"/>，零行为变化。
    /// </summary>
    public abstract class PxSkillRecipeWrapper : IPxEffect
    {
        protected readonly PxSkillRecipe Fx;

        protected PxSkillRecipeWrapper(PxSkillRecipeSpec spec)
        {
            RecipeSpec = spec;
            Fx = new PxSkillRecipe(
                spec.Motif, spec.Variant, spec.Seed,
                spec.W, spec.H, spec.Ox, spec.Oy, spec.Dur,
                spec.HitU, spec.Radius, spec.Spread, spec.Tilt, spec.Count,
                PxRecipePalettes.Pal[spec.PalIndex], PxRecipePalettes.Spark[spec.SparkIndex],
                spec.Accent, spec.Alt);
        }

        public PxSkillRecipeSpec RecipeSpec { get; private set; }
        public PxSkillRecipe Recipe { get { return Fx; } }

        public void Update(float dt) { Fx.Update(dt); }
        public void DrawBack(PxPainter p) { Fx.DrawBack(p); }
        public void Draw(PxPainter p) { Fx.Draw(p); }
    }
}
