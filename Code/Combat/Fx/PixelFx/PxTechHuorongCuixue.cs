using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火绒·催血（tq_huorong_cuixue）：sprite_057「火绒」的特征技。
    /// 母题 BuffAura#0；火绒在衣襟里搓出一团红，余烬升腾催起一时血气，气短而尽，难负大风。
    /// </summary>
    public sealed class PxTechHuorongCuixue : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-huorong_cuixue", "火绒·催血", 180, 124, 90, 102, 2.6f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.BuffAura, 0, 8550,
            180f, 124f, 90f, 102f, 2.6f,
            0.38f, 52f, 0.6f, 0f, 6,
            new uint[] { PxColor.Hex("#FAE8D0"), PxColor.Hex("#F5CEA0"), PxColor.Hex("#E89E5E"), PxColor.Hex("#C17642"), PxColor.Hex("#894C2A"), PxColor.Hex("#4E2B19"), PxColor.Hex("#331B10"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FAE8D0"), PxColor.Hex("#F4BF5F"), PxColor.Hex("#E89E5E"), PxColor.Hex("#CE6836") },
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
