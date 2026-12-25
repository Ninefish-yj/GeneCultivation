using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 水袖·Water Sleeve（px-tech-shuixi）：纯特效形状层。
    /// 手臂一甩，一道水袖般的薄水横抽过去；薄水甩成弧形，掠过后在半空断成几截水珠，留下一道凉透的水痕。
    /// 136×100、原点 (100,40)、1.2s、30fps、目标锚点。
    /// </summary>
    public sealed class PxTechShuixi : IPxEffect
    {
        public const int FrameW = 136;
        public const int FrameH = 100;
        public const int FrameOx = 100;
        public const int FrameOy = 40;
        public const float Duration = 1.20f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-shuixi", "水袖·Water Sleeve",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "target");

        private const float GatherEnd = 0.20f;
        private const float SweepEnd = 0.52f;
        private const float Settle = 0.95f;
        private const float TX = -14f, TY = -14f;

        private readonly uint[] _c;
        private readonly uint[] _drop;
        private readonly int _seed;
        private float _t;

        public PxTechShuixi() : this(null, 97) { }

        public PxTechShuixi(uint[] palette = null, int seed = 97)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#05131E"), PxColor.Hex("#0A2638"), PxColor.Hex("#123F5A"), PxColor.Hex("#1F5C82"),
                PxColor.Hex("#3683AC"), PxColor.Hex("#63ADD0"), PxColor.Hex("#A9DCEF"), PxColor.White
            }, 8);
            _drop = new[] { _c[7], _c[6], _c[4], _c[2] };
            _seed = seed * 19 + 7;
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            if (_t < SweepEnd) return;
            float fade = 1f - PxMath.Smooth(Settle, Duration, _t);
            // 抽过之后留在目标身前的一道扁冷水痕
            p.Ellipse(TX, TY + 3f, 8f, 3f, _c[1], 0.24f * fade);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;

            // 1) 拢袖：臂前薄水抿成一束
            if (t < GatherEnd)
            {
                float k = PxMath.Smooth(0f, GatherEnd, t);
                p.Glow(6f, -10f, 5f, _c[4], 0.28f * k);
                p.Disc(6f, -10f, 2.6f, _c[3], 0.40f * k);
                p.Circle(6f, -10f, 1.6f, _c[6], 0.85f * k);
            }

            // 2) 横扫：水袖弧带掠目标身前，袖锋一道白棱
            if (t >= GatherEnd && t < SweepEnd + 0.05f)
            {
                float u = PxMath.Seg(t, GatherEnd, SweepEnd);
                // 弧带随扫动转过小半圈，两端收尖
                float rot = 0.5f - 1.0f * u;
                float a0 = -0.30f + rot, a1 = 1.30f + rot;
                PxStick.Crescent(p, TX + 2f, TY, 17f, a0, a1, 4.2f, 0.85f,
                    PxColor.White, _c[6], _c[3], 0.85f * u, 2, 0.10f);
                // 袖锋亮线
                PxStick.Arc(p, TX + 2f, TY, 15.5f, a0 + 0.15f, a1 - 0.15f,
                    _c[7], 0.55f * u, 0.85f, 1);
            }

            // 3) 命中定格：袖锋一抽，白闪小爆
            PxStick.Impact(p, TX, TY, t, SweepEnd, 10f, 0.7f,
                PxColor.White, _c[4], _c[3], _seed + 31, 8, 0.20f);

            // 4) 断袖：袖身断成几截水珠，纷纷飘落
            PxStick.Sparks(p, TX, TY, t, SweepEnd + 0.04f, 0.55f, 12,
                -2.8f, -0.3f, 18f, 60f, 120f, _seed + 41, _drop, 0.55f, 1.2f, -1f);

            // 收尾保底：目标身前留一点残水，末帧非空
            if (t > Settle)
            {
                float k = Math.Max(0.30f, 1f - PxMath.Smooth(Settle, Duration, t));
                p.Dot(TX, TY, _c[6], 0.50f * k);
                p.Dot(TX - 0.3f, TY - 0.3f, PxColor.White, 0.40f * k);
            }

            // 余韵：半空悬着的几截残水，收尾渐隐
            if (t > Settle - 0.12f)
            {
                float k = Math.Max(0.35f, 1f - PxMath.Smooth(Settle, Duration, t));
                for (int i = 0; i < 4; i++)
                {
                    float bx = TX + PxStick.HS(_seed, i, 61) * 10f;
                    float by = TY - 3f - 5f * PxStick.H(_seed, i, 62)
                               + 5f * PxMath.Noise(t * 3f + i * 1.7f, _seed + 63);
                    p.Dot(bx, by, _c[6], 0.55f * k);
                }
            }
        }
    }
}
