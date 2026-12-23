using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焚世·烬笼（tq_fenshi_jinlong）：sprite_135「焚世」的控制技。
    /// 母题 Cage#5；四角火柱拔地而起，把逃路钉死成一座还在发红的笼子。
    /// </summary>
    public sealed class PxTechFenshiJinlong : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fenshi_jinlong", "焚世·烬笼", 252, 166, 126, 138, 2.2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Cage, 5, 2810,
            252f, 166f, 126f, 138f, 2.2f,
            0.4f, 56f, 0.5f, 0f, 4,
            new uint[] { PxColor.Hex("#FFF3DE"), PxColor.Hex("#FFE0B2"), PxColor.Hex("#FFC078"), PxColor.Hex("#D08C53"), PxColor.Hex("#925A35"), PxColor.Hex("#53321E"), PxColor.Hex("#351F13"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF3DE"), PxColor.Hex("#FFD06C"), PxColor.Hex("#FFC078"), PxColor.Hex("#DA7943") },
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
