using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焚世·劫余焦土（tq_fenshi_jiaotu）：sprite_135「焚世」的特征技。
    /// 母题 Field#5；把余温按进地面，焦土裂开一圈火口，踩上去的都要替这轮火世再烧一遍。
    /// </summary>
    public sealed class PxTechFenshiJiaotu : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fenshi_jiaotu", "焚世·劫余焦土", 252, 166, 126, 138, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 5, 2808,
            252f, 166f, 126f, 138f, 2.6f,
            0.34f, 62f, 0.5f, 0f, 8,
            new uint[] { PxColor.Hex("#FFF2DC"), PxColor.Hex("#FFDDAD"), PxColor.Hex("#FFB868"), PxColor.Hex("#D08749"), PxColor.Hex("#92572E"), PxColor.Hex("#53301B"), PxColor.Hex("#351E11"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF2DC"), PxColor.Hex("#FFCC64"), PxColor.Hex("#FFB868"), PxColor.Hex("#DA753B") },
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
