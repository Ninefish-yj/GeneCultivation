using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 炉倾·锁链（tq_luqing_suolian）：sprite_044「炉倾」的控制技。
    /// 母题 Cage#3；火链自地上牵起成柱，把倾泻范围里的人钉在原地难挪。
    /// </summary>
    public sealed class PxTechLuqingSuolian : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-luqing_suolian", "炉倾·锁链", 252, 166, 126, 138, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Cage, 3, 6884,
            252f, 166f, 126f, 138f, 2.4f,
            0.4f, 56f, 0.5f, 0f, 5,
            new uint[] { PxColor.Hex("#FFECD4"), PxColor.Hex("#FFCB97"), PxColor.Hex("#FF8428"), PxColor.Hex("#D0651E"), PxColor.Hex("#924215"), PxColor.Hex("#53250D"), PxColor.Hex("#351809"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFECD4"), PxColor.Hex("#FFB244"), PxColor.Hex("#FF8428"), PxColor.Hex("#DA5B1B") },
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
