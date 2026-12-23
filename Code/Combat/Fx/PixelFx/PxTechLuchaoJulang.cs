using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉潮·巨浪（tq_luchao_julang）：sprite_041「炉潮」的终结技。
    /// 母题 Wave#5；整炉热潮翻成一道巨浪压境，排开处地面都跟着发软下陷。
    /// </summary>
    public sealed class PxTechLuchaoJulang : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-luchao_julang", "炉潮·巨浪", 252, 166, 126, 138, 3.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Wave, 5, 6608,
            252f, 166f, 126f, 138f, 3.4f,
            0.5f, 55f, 1.1f, 0f, 12,
            new uint[] { PxColor.Hex("#FFEDCE"), PxColor.Hex("#FFD89E"), PxColor.Hex("#FFB858"), PxColor.Hex("#D0873E"), PxColor.Hex("#925728"), PxColor.Hex("#533017"), PxColor.Hex("#351E0F"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFEDCE"), PxColor.Hex("#FFCC5C"), PxColor.Hex("#FFB858"), PxColor.Hex("#DA7533") },
            3, false);

        public void Update(float dt) { _fx.Update(dt); }

        public void DrawBack(PxPainter p) { _fx.DrawBack(p); }

        public void Draw(PxPainter p)
        {
            _fx.Draw(p);
            DrawGroundResidue(p);
            DrawTailResidue(p);
        }

        /// <summary>贴地暗阶过渡：脚下一圈暖褐残火薄垫，全程维持薄体量，避免中位密度偏低。</summary>
        private void DrawGroundResidue(PxPainter p)
        {
            float R = _fx.Radius;
            p.Ellipse(0f, 0.6f, R * 0.55f, 3.0f, _fx.Pal[5], 0.55f);
            for (int i = 0; i < 9; i++)
            {
                float x = PxStick.HS(_fx.Seed, i, 71) * R * 0.50f;
                float y = -0.5f - 1.5f * PxStick.H(_fx.Seed, i, 72);
                p.Dot(x, y, _fx.Pal[6], 1f);
            }
        }

        /// <summary>收尾余烬：主母题淡出后，贴地留几点暖色残火，避免末段连续空帧。</summary>
        private void DrawTailResidue(PxPainter p)
        {
            float t = _fx.T;
            if (t < _fx.Dur - 0.14f) return;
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
