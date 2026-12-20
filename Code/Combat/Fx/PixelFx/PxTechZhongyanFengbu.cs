using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 终炎·封步（tq_zhongyan_fengbu）：sprite_134「终炎」的控制技。
    /// 母题 Cage#2；余白织成穹顶火笼罩落，封死上下逃路，笼中人半步也越不过这道尽头。
    /// </summary>
    public sealed class PxTechZhongyanFengbu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-zhongyan_fengbu", "终炎·封步", 252, 166, 126, 138, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Cage, 2, 2656,
            252f, 166f, 126f, 138f, 2.4f,
            0.4f, 56f, 0.5f, 0f, 6,
            new uint[] { PxColor.Hex("#FFF9E8"), PxColor.Hex("#FFF0CD"), PxColor.Hex("#FFF0C8"), PxColor.Hex("#D0AC88"), PxColor.Hex("#926D55"), PxColor.Hex("#533D30"), PxColor.Hex("#35251C"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF9E8"), PxColor.Hex("#FFE894"), PxColor.Hex("#FFF0C8"), PxColor.Hex("#DA916B") },
            1, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p) { _fx.Draw(p); }
    }
}
