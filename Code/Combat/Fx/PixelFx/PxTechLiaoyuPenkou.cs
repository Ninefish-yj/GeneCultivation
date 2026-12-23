using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 燎宇·喷口（tq_liaoyu_penkou）：sprite_128「燎宇」的特征技。
    /// 母题 Field#5；火舌沿裂网攀上梁檐，喷口处处泛红，凡它够得着的高度都在变色，只是不肯落地。
    /// </summary>
    public sealed class PxTechLiaoyuPenkou : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-liaoyu_penkou", "燎宇·喷口", 252, 166, 126, 138, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 5, 1844,
            252f, 166f, 126f, 138f, 2.6f,
            0.38f, 56f, 0.65f, 0f, 9,
            new uint[] { PxColor.Hex("#FFEDCC"), PxColor.Hex("#FFD898"), PxColor.Hex("#FFB84A"), PxColor.Hex("#D08735"), PxColor.Hex("#925722"), PxColor.Hex("#533014"), PxColor.Hex("#351E0D"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFEDCC"), PxColor.Hex("#FFCC55"), PxColor.Hex("#FFB84A"), PxColor.Hex("#DA752C") },
            3, false);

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
