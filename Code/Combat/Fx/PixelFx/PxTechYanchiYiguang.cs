using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焰翅·翼光（tq_yanchi_yiguang）：sprite_114「焰翅」的护体技。
    /// 母题 BuffAura#5；焰翅收拢时翼光贴着身周铺开，热风裹着人浮沉其间，闪避间觉出轻了几分，翅尖尚不能持久。
    /// </summary>
    public sealed class PxTechYanchiYiguang : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "px-tech-yanchi_yiguang", "焰翅·翼光", 228, 150, 114, 124, 2.9f, 30, "ground");

        private readonly PxSkillRecipe _fx = new PxSkillRecipe(
            PxMotif.BuffAura, 5, 8070,
            228f, 150f, 114f, 124f, 2.9f,
            0.36f, 52f, 0.55f, 0f, 7,
            new uint[] { PxColor.Hex("#FFDFC2"), PxColor.Hex("#FFBB84"), PxColor.Hex("#FF721C"), PxColor.Hex("#D05917"), PxColor.Hex("#923B10"), PxColor.Hex("#53210A"), PxColor.Hex("#351608"), PxColor.Hex("#100402") },
            new uint[] { PxColor.Hex("#FFDFC2"), PxColor.Hex("#FFA93E"), PxColor.Hex("#FF721C"), PxColor.Hex("#DA5215") },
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
