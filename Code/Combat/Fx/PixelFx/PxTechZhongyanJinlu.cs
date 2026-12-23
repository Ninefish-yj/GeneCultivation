using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 终炎·尽路（tq_zhongyan_jinlu）：sprite_134「终炎」的特征技。
    /// 母题 Field#2；余白铺成一片尽路之场，三重环光一层层压过，场中可烧之物皆已烧到尽头。
    /// </summary>
    public sealed class PxTechZhongyanJinlu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-zhongyan_jinlu", "终炎·尽路", 252, 166, 126, 138, 2.8f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 2, 2620,
            252f, 166f, 126f, 138f, 2.8f,
            0.34f, 60f, 0.6f, 0f, 9,
            new uint[] { PxColor.Hex("#FFFAEC"), PxColor.Hex("#FFF3D8"), PxColor.Hex("#FFF8E8"), PxColor.Hex("#D0B19D"), PxColor.Hex("#927062"), PxColor.Hex("#533E37"), PxColor.Hex("#352620"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFFAEC"), PxColor.Hex("#FFECA4"), PxColor.Hex("#FFF8E8"), PxColor.Hex("#DA957B") },
            2, false);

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
