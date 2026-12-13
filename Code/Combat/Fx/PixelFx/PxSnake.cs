using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 蛇（上游 src/fx/critters/snake.js 的移植）：贴地滑行，脊背隆起的波峰滚向尾侧，
    /// 抬头吐信，落地处扬起薄尘。136×56、原点 (68,48)、时长 2.4s 循环，地面底色。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxSnake : IPxEffect
    {
        public const int FrameW = 136;
        public const int FrameH = 56;
        public const int FrameOx = 68;
        public const int FrameOy = 48;
        public const float Duration = 2.4f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("snake", "蛇",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float D = Duration;
        private const float HEAD = 30f, LEN = 70f;
        private const float K = PxMath.TAU / 30f;
        private static readonly float W = (PxMath.TAU * 2f) / D;

        private static readonly uint Tongue = PxColor.Hex("#e8304a");
        private static readonly uint Dust = PxColor.Hex("#8a7f92");

        private readonly uint[] _C;
        private readonly uint[] _B;
        private readonly int _seed;
        private readonly PxCritterGrid _g = new PxCritterGrid(-44, -24, 88, 26);
        private readonly PxParticles _ps = new PxParticles(1);
        private float _t;

        public PxSnake() : this(null, null, 1) { }

        public PxSnake(uint[] palette = null, uint[] belly = null, int seed = 1)
        {
            _C = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#081410"), PxColor.Hex("#123a1e"), PxColor.Hex("#1d5e2a"), PxColor.Hex("#2f8a36"),
                PxColor.Hex("#5cb848"), PxColor.Hex("#a8e070"), PxColor.Hex("#e8ffc0")
            }, 7);
            _B = PxColor.Fit(belly ?? new[]
            {
                PxColor.Hex("#4a3a14"), PxColor.Hex("#b08a34"), PxColor.Hex("#f0d878")
            }, 3);
            _seed = seed;
        }

        /// <summary>u 为头部后方的距离（px）：隆起波峰滚向尾侧，颈部抬起托住头部。</summary>
        private float Lift(float u, float t)
        {
            float wave = (float)Math.Pow(Math.Max(0f, (float)Math.Sin(K * u - W * t)), 0.85f);
            float env = PxMath.Smooth(8f, 18f, u) * (1f - PxMath.Smooth(LEN - 14f, LEN - 2f, u));
            float neck = u < 12f ? 6f * (float)Math.Pow(1f - u / 12f, 2f) : 0f;
            return 7f * wave * env + neck;
        }

        private float Radius(float u)
        {
            if (u < 6f) return 3.3f;
            return PxMath.Lerp(3.4f, 0.6f, (float)Math.Pow((u - 6f) / (LEN - 6f), 1.3f));
        }

        private static float Bob(float t) => 0.8f * (float)Math.Sin(W * t);

        private static float TongueAt(float t)
        {
            foreach (float t0 in new[] { 0.3f, 1.5f })
            {
                float k = (t - t0) / 0.5f;
                if (k >= 0f && k < 1f) return (float)Math.Pow(Math.Max(0f, (float)Math.Sin(k * Math.PI * 3f)), 0.6f);
            }
            return 0f;
        }

        private void SnakeBody(float t)
        {
            var g = _g;
            g.Clear();
            float hb = Bob(t);

            // 尾→颈逐节上色：脊背受光、金腹、菱形暗斑、波峰高光
            for (float u = LEN; u >= 2f; u -= 0.5f)
            {
                float x = HEAD - u;
                float r0 = Radius(u);
                float cy = -r0 - Lift(u, t) + (u < 12f ? hb * (1f - u / 12f) : 0f);
                float hump = Lift(u, t);
                float slope = Lift(u + 0.5f, t) - Lift(u - 0.5f, t);
                float r = r0 * (float)Math.Sqrt(1f + slope * slope);
                for (int y = (int)Math.Floor(cy - r); y <= (int)Math.Ceiling(cy + r); y++)
                {
                    float v = (y + 0.5f - cy) / r;
                    if (Math.Abs(v) > 1f) continue;
                    uint c = v < -0.5f ? _C[4] : v < 0.1f ? _C[3] : v < 0.45f ? _C[2] : v < 0.8f ? _B[1] : _B[0];
                    float dm = Math.Abs(((u + 2f) % 7f) - 3.5f) / 3.5f + Math.Abs(v + 0.25f) / 0.55f;
                    if (dm < 0.85f && v < 0.35f && u > 4f) c = dm < 0.5f ? _C[1] : _C[2];
                    if (v < -0.62f && hump > 4.5f && dm >= 0.85f) c = hump > 6f ? _C[6] : _C[5];
                    if (v > 0.45f && v < 0.8f && (int)Math.Floor(u) % 3 == 0) c = _B[2];
                    g.Set(x, y, c);
                }
            }

            // 头部：钝楔形抬离地面，顶面受光、竖瞳、鼻孔、嘴线
            float hx = HEAD + 2f, hy = -9.5f + hb;
            g.Shade(hx - 5f, hy - 4f, hx + 6f, hy + 4f, (x, y, o) =>
            {
                float dx = (x - hx) / (x > hx ? 5.6f : 4.6f);
                float dy = (y - hy) / (3.6f - Math.Max(0f, x - hx) * 0.18f);
                if (dx * dx + dy * dy > 1f) return 0u;
                if (dy > 0.55f) return _B[1];
                return dy < -0.3f ? (dx < 0.3f ? _C[5] : _C[4]) : _C[3];
            });
            g.Line(hx - 1f, hy + 1.5f, hx + 5f, hy + 1.2f, _C[1]);
            g.Set(hx + 1, hy - 2f, _C[0]); g.Set(hx + 2, hy - 2f, _B[2]);
            g.Set(hx + 1, hy - 1f, _B[2]); g.Set(hx + 2, hy - 1f, _C[0]);
            g.Set(hx + 1, hy - 3f, _C[6]);
            g.Set(hx + 5, hy - 1f, _C[1]);
            g.Outline(_C[0]);
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > D) _t -= D;
        }

        public void DrawBack(PxPainter p)
        {
            float t = PxCritterShared.Shift(_t, D, _seed);
            for (float u = 2f; u <= LEN; u += 2f)
            {
                float h = Lift(u, t), r = Radius(u);
                PxCritterShared.Shadow(p, HEAD - u, -0.2f, 2.2f + r * 0.4f, 1.2f, _C[0],
                    0.5f * (1f - PxMath.Clamp(h / 10f)) + 0.1f);
            }
            PxCritterShared.Shadow(p, HEAD + 2f, -0.2f, 5f, 1.2f, _C[0], 0.35f);
        }

        public void Draw(PxPainter p)
        {
            float t = PxCritterShared.Shift(_t, D, _seed);
            float hb = Bob(t);

            // 分叉信子探出又收回
            float e = TongueAt(t);
            float tx = HEAD + 7.5f, ty = -8.2f + hb;
            if (e > 0.05f)
            {
                float L = 7f * e, wig = (float)Math.Sin(t * 60f) * 0.6f * e;
                p.Line(tx, ty, tx + L, ty + wig, Tongue);
                if (L > 3f)
                {
                    p.Px(tx + L + 1, ty + wig - 1f, Tongue);
                    p.Px(tx + L + 1, ty + wig + 1f, Tongue);
                }
            }

            SnakeBody(t);
            _g.Draw(p);

            // 每道波峰压回地面时蹭起的薄尘，贴着地面低矮飘散
            _ps.List.Clear();
            _ps.SetSimTime(t);
            PxCritterShared.Cycle(t, D, 26, _seed * 7 + 1, r => r.Range(0.6f, 1.1f), (age, L, r, i) =>
            {
                float born = PxMath.Wrap(t - age, D);
                int m = (int)Math.Floor(r.Next() * 3f);
                float u = (float)(Math.PI + W * born + m * PxMath.TAU) / K;
                if (u < 18f || u > LEN - 10f) return;
                float x = HEAD - u + r.Range(-2f, 2f) - r.Range(6f, 16f) * age;
                var q = _ps.Spawn(PxKind.Smoke, x, -0.5f - age * r.Range(3f, 8f), 0f, 0f, L, Dust,
                    r.Range(1.8f, 3.4f), 0f, PxFlag.None);
                q.Life = L - age;
            });
            _ps.Draw(p);

            p.Glow(HEAD + 3.5f, -11f + hb, 4f, _B[2], 0.35f);
        }
    }
}
