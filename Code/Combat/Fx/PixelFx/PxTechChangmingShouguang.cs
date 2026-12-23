using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 长明·守光（tq_changming_shouguang）：sprite_011「长明」的特征技。
    /// 母题 Field#1；守住一室暖光不散，光里的人不易倒，光只在四壁之内，绝不漫到屋外去。
    /// </summary>
    public sealed class PxTechChangmingShouguang : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-changming_shouguang", "长明·守光", 180, 124, 90, 102, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Field, 1, 2505,
            180f, 124f, 90f, 102f, 2.6f,
            0.34f, 48f, 0.6f, 0f, 8,
            new uint[] { PxColor.Hex("#FFF6E0"), PxColor.Hex("#FFEDC3"), PxColor.Hex("#FFE8B0"), PxColor.Hex("#D0A778"), PxColor.Hex("#926A4B"), PxColor.Hex("#533B2B"), PxColor.Hex("#35241A"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFF6E0"), PxColor.Hex("#FFE488"), PxColor.Hex("#FFE8B0"), PxColor.Hex("#DA8D5F") },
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
            if (t < _fx.Dur - 0.12f) return;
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
