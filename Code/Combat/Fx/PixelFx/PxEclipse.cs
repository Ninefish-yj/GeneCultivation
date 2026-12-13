using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 日蚀（上游 shadow/eclipse）：黑月遮住太阳——呼吸的珍珠色日冕拖出长日冕丝，一圈细白边缘，
    /// 边缘一颗钻石焰珠 blazing。160×144、原点 (80,72)、时长 4s 循环、夜空背景。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxEclipse : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("eclipse", "日蚀", 160, 144, 80, 72, 4f, 30, "sky");

        private const float R = 19f;
        private const float D = 4f;
        private const float BEAD = -0.72f;

        private sealed class Stream
        {
            public float A, Len, Curl, K, Ph, W;
        }

        private readonly Stream[] _streams;
        private readonly uint[] _C;
        private readonly uint[] _Q;
        private float _t;

        public PxEclipse()
        {
            _C = PxColor.Fit(PxShadowLib.Ramp(PxShadowLib.VOID), 8);
            _Q = PxColor.Fit(PxShadowLib.Ramp(new[] { "#5a4f8a", "#a99be0", "#e6defa", "#fffaf2" }), 4);
            _streams = new Stream[30];
            for (int i = 0; i < 30; i++)
            {
                float side = i % 2 != 0 ? 0f : (float)Math.PI;
                float spread = (PxMath.Rand(i, 1) - 0.5f) * (PxMath.Rand(i, 2) < 0.7f ? 1.3f : 3.1f);
                float a = side + spread, eq = Math.Abs((float)Math.Cos(a));
                _streams[i] = new Stream
                {
                    A = a,
                    Len = (10f + PxMath.Rand(i, 3) * 28f) * (0.45f + 0.75f * eq),
                    Curl = (PxMath.Rand(i, 4) - 0.5f) * 0.00018f,
                    K = 1f + (i % 3),
                    Ph = PxMath.Rand(i, 5) * PxMath.TAU,
                    W = PxMath.Rand(i, 6)
                };
            }
        }

        public void Update(float dt) { _t += dt; }

        private static float Breathe(float t, float k, float ph)
        {
            return (float)Math.Sin((PxMath.TAU * k * t) / D + ph);
        }

        public void DrawBack(PxPainter p)
        {
            float t = _t % Meta.Duration;
            // 暗空里闪烁的星
            PxShadowLib.Cycle(t, D, 26, 3, r => r.Range(1.2f, 2.6f), (age, L, r) =>
            {
                float x = r.Range(-78f, 78f), y = r.Range(-70f, 70f);
                if (Math.Sqrt(x * x + y * y) < R + 22f) return;
                float k = (float)Math.Sin((Math.PI * age) / L);
                p.Dot(x, y, k > 0.7f ? PxColor.White : _Q[1], k * 1.2f);
                if (k > 0.85f && r.Next() < 0.4f)
                {
                    p.Dot(x - 1f, y, _Q[0], 0.8f);
                    p.Dot(x + 1f, y, _Q[0], 0.8f);
                }
            });
            // 外层日冕：一片呼吸的珍珠色辉光
            float b = 1f + 0.08f * Breathe(t, 1f, 0f);
            p.Glow(0, 0, 72f * b, _C[4], 0.38f);
            p.Glow(0, 0, 46f * b, _Q[1], 0.34f);
            // 日冕丝：细珍珠射线，根白、退到紫，边出边卷
            foreach (var s in _streams)
            {
                float L = s.Len * (1f + 0.18f * Breathe(t, s.K, s.Ph));
                for (float d = 4f; d <= L; d += 0.5f)
                {
                    float u = d / L, a = s.A + s.Curl * d * d, rr = R + 1f + d;
                    float x = (float)Math.Cos(a) * rr, y = (float)Math.Sin(a) * rr;
                    p.Dot(x, y, u < 0.3f ? _Q[2] : u < 0.65f ? _Q[1] : _C[5], u < 0.75f ? 1f : (1f - u) * 4f);
                }
                p.GlowLine((float)Math.Cos(s.A) * (R + 4f), (float)Math.Sin(s.A) * (R + 4f),
                    (float)Math.Cos(s.A) * (R + L * 0.6f), (float)Math.Sin(s.A) * (R + L * 0.6f), 3f, _Q[1], 0.12f);
            }
        }

        public void Draw(PxPainter p)
        {
            float t = _t % Meta.Duration;
            float b = 1f + 0.08f * Breathe(t, 1f, 0f);
            // 内层日冕：贴着月亮的亮领，细条纹，经珍珠退到紫
            float W = R + 10f;
            p.Shade(-W, -W, W, W, (x, y, o) =>
            {
                float r = (float)Math.Sqrt(x * x + y * y);
                if (r < R - 0.5f || r > R + 9f * b) return;
                float a = (float)Math.Atan2(y, x), e = (r - R) / (9f * b);
                float streak = 0.55f + 0.3f * (float)Math.Cos(a * 23f + (float)Math.Sin(a * 5f) * 2f)
                    + 0.15f * (float)Math.Cos(a * 41f - (PxMath.TAU * t) / D);
                float I = (float)Math.Pow(1f - e, 2.2f) * streak * (0.75f + 0.4f * Math.Abs((float)Math.Cos(a)));
                if (r < R + 0.9f) { o.C = _Q[3]; return; }
                if (I < 0.1f) return;
                if (I > 0.45f && (((int)Math.Floor(x) + (int)Math.Floor(y)) & 1) == 0) o.K = 0.2f * I;
                o.C = I > 0.72f ? _Q[2] : I > 0.42f ? _Q[1] : I > 0.22f ? _C[5] : _C[4];
            });
            // 月亮：黑，左缘一丝地球反照
            p.Shade(-R, -R, R, R, (x, y, o) =>
            {
                float r = (float)Math.Sqrt(x * x + y * y);
                if (r >= R - 0.5f) return;
                o.C = r > R - 2.2f && x < -R * 0.45f ? _C[1] : _C[0];
            });
            // 钻石焰珠：边缘一颗 blazing 点，射线外伸、呼吸
            float bx = (float)Math.Cos(BEAD) * (R + 0.4f);
            float by = (float)Math.Sin(BEAD) * (R + 0.4f);
            float k = 0.75f + 0.25f * Breathe(t, 2f, 1f);
            for (int i = 0; i < 8; i++)
            {
                float a = (i * (float)Math.PI) / 4f + 0.12f;
                float len = (i % 2 != 0 ? 7f : 22f) * k * (i == 1 || i == 5 ? 1.6f : 1f);
                for (float d = 1f; d <= len; d += 0.5f)
                {
                    float u = d / len, x = bx + (float)Math.Cos(a) * d, y = by + (float)Math.Sin(a) * d;
                    if (x * x + y * y < (R - 0.5f) * (R - 0.5f)) break;
                    p.Dot(x, y, u < 0.35f ? PxColor.White : u < 0.7f ? _Q[2] : _Q[1], u < 0.5f ? 1f : (1f - u) * 2.2f);
                }
            }
            p.Circle(bx, by, 3f * k, _Q[2]);
            p.Circle(bx, by, 2.2f * k, _Q[3]);
            p.Circle(bx, by, 1.4f, PxColor.White);
            p.Glow(bx, by, 46f * k, _Q[2], 0.8f * k);
            p.Glow(bx, by, 14f, PxColor.White, 0.8f);
            PxShadowLib.Halo(p, 0, 0, R - 0.5f, R + 16f, _Q[2], 0.35f * b);
            PxShadowLib.Unlight(p, -R, -R, R, R, (x, y) => x * x + y * y < (R - 0.6f) * (R - 0.6f));
        }
    }
}
