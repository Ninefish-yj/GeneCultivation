using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉星·缠滞（tq_luxing_chanshi）：sprite_038「炉星」的控制技。
    /// 母题 Chain#2；火星钻入后缠在腕上，热力一抽一扯，叫人手脚迟滞抬不起步。
    /// </summary>
    public sealed class PxTechLuxingChanshi : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-luxing_chanshi", "炉星·缠滞", 252, 166, 126, 138, 2f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Chain, 2, 6135,
            252f, 166f, 126f, 138f, 2f,
            0.4f, 50f, 0.55f, 0f, 5,
            new uint[] { PxColor.Hex("#FFEFD3"), PxColor.Hex("#FFDDA8"), PxColor.Hex("#FFC270"), PxColor.Hex("#D08E4E"), PxColor.Hex("#925B32"), PxColor.Hex("#53321D"), PxColor.Hex("#351F12"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFEFD3"), PxColor.Hex("#FFD168"), PxColor.Hex("#FFC270"), PxColor.Hex("#DA7A3F") },
            1, false);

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
