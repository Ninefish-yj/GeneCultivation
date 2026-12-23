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

        private float _t;

        public void Update(float dt) { _t += dt; _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p)
        {
            _fx.Draw(p);
            // 收尾贴地残火：母题尾段淡出后，末段补一层暗阶余烬，避免尾帧全空
            if (_t < Meta.Duration - 0.28f) return;
            p.Ellipse(0f, 1.6f, 10f, 2.2f, _fx.Pal[5], 1f);
            p.Ellipse(-3f, 1.2f, 4.5f, 1.4f, _fx.Pal[6], 1f);
            p.Ellipse(4f, 1.4f, 4f, 1.3f, _fx.Pal[6], 1f);
            p.Dot(-6f, -1.6f, _fx.Spark[2], 1f);
            p.Dot(6f, -2.2f, _fx.Spark[2], 1f);
        }
    }
}
