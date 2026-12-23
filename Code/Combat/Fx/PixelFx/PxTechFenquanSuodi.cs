using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焚圈·缩地（tq_fenquan_suodi）：sprite_035「焚圈」的控制技。
    /// 母题 Cage#0；火柱立起成笼，圈面一寸寸内缩，圈内人只能越缩越小，无路外闯。
    /// </summary>
    public sealed class PxTechFenquanSuodi : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-fenquan_suodi", "焚圈·缩地", 228, 150, 114, 124, 2.4f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.Cage, 0, 5691,
            228f, 150f, 114f, 124f, 2.4f,
            0.4f, 56f, 0.55f, 0f, 6,
            new uint[] { PxColor.Hex("#FFDCBE"), PxColor.Hex("#FFB57C"), PxColor.Hex("#FF6408"), PxColor.Hex("#D05009"), PxColor.Hex("#923508"), PxColor.Hex("#531E06"), PxColor.Hex("#351405"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDCBE"), PxColor.Hex("#FFA234"), PxColor.Hex("#FF6408"), PxColor.Hex("#DA4B0B") },
            1, false);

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
