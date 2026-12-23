using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 初炎·火池（tq_chuyan_huochi）：sprite_127「初炎」的特征技。
    /// 母题 Field#1；金焰落处摊成一小池火，烧不尽的核埋在池底，风过复燃，别处却难得蔓延开去。
    /// </summary>
    public sealed class PxTechChuyanHuochi : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-chuyan_huochi", "初炎·火池", 252, 166, 126, 138, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 1, 1690,
            252f, 166f, 126f, 138f, 2.4f,
            0.38f, 52f, 0.6f, 0f, 7,
            new uint[] { PxColor.Hex("#FFF2D5"), PxColor.Hex("#FFE3AC"), PxColor.Hex("#FFD27A"), PxColor.Hex("#D09855"), PxColor.Hex("#926136"), PxColor.Hex("#53361F"), PxColor.Hex("#352113"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF2D5"), PxColor.Hex("#FFD96D"), PxColor.Hex("#FFD27A"), PxColor.Hex("#DA8244") },
            2, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p)
        {
            _fx.Draw(p);
            DrawTailResidue(p);
        }

        /// <summary>收尾余烬：主母题淡出后，贴地留几点暖色残火，避免末段连续空帧。</summary>
        private void DrawTailResidue(PxPainter p)
        {
            float t = _fx.T;
            if (t < _fx.Dur - 0.16f) return;
            float R = _fx.Radius;
            p.Ellipse(0f, 0.6f, R * 0.28f, R * 0.15f, _fx.Pal[5], 0.85f);
            for (int i = 0; i < 4; i++)
            {
                float x = PxStick.HS(_fx.Seed, i, 61) * R * 0.30f;
                float y = -1f - 2f * PxStick.H(_fx.Seed, i, 62);
                p.Dot(x, y, i % 2 == 0 ? _fx.Spark[3] : _fx.Pal[5], 1f);
            }
        }
    }
}
