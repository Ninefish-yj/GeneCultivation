using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 流星（上游 src/fx/weather/shooting-stars.js 的移植）：星野上多条流星划过，白头拖金玫瑰尾迹，
    /// 大流星爆闪碎裂，留下扭转渐隐的发光 train。320×180、原点 (160,180)、时长 10s 循环。
    /// 星芒配方改编自 Sprite Fusion 开源 sparkle（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxShootingStars : IPxEffect
    {
        public const int FrameW = 320;
        public const int FrameH = 180;
        public const int FrameOx = 160;
        public const int FrameOy = 180;
        public const float Duration = 10f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("shooting-stars", "流星",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "sky");

        private const float D = Duration;
        private const float Train = 1.6f;

        private sealed class MeteorCfg
        {
            public float T0, X, Y, A, V, Life, S;
            public bool Flare;
        }

        private static readonly MeteorCfg[] Meteors =
        {
            new MeteorCfg { T0 = 0.5f, X = 60,  Y = -170, A = 2.45f, V = 260, Life = 0.55f, S = 0.6f },
            new MeteorCfg { T0 = 1.9f, X = -40, Y = -176, A = 2.2f,  V = 220, Life = 0.7f,  S = 0.8f },
            new MeteorCfg { T0 = 3.4f, X = 150, Y = -150, A = 2.62f, V = 300, Life = 0.45f, S = 0.5f },
            new MeteorCfg { T0 = 4.6f, X = 130, Y = -178, A = 2.35f, V = 240, Life = 1.05f, S = 1.4f, Flare = true },
            new MeteorCfg { T0 = 6.7f, X = -90, Y = -168, A = 2.05f, V = 200, Life = 0.6f,  S = 0.7f },
            new MeteorCfg { T0 = 7.9f, X = 20,  Y = -160, A = 2.5f,  V = 280, Life = 0.5f,  S = 0.6f },
            new MeteorCfg { T0 = 9.2f, X = -10, Y = -176, A = 2.28f, V = 230, Life = 0.8f,  S = 1f,   Flare = true },
        };

        private readonly uint[] _C, _K;
        private readonly int _s;
        private float _t;

        public PxShootingStars() : this(null, null, 4) { }

        public PxShootingStars(uint[] palette = null, uint[] sky = null, int seed = 4)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#3a1e5a"), PxColor.Hex("#7a3a8a"), PxColor.Hex("#e0607a"),
                PxColor.Hex("#ffa86a"), PxColor.Hex("#ffe6a8"), PxColor.Hex("#ffffff")
            };
            var sk = sky ?? new[]
            {
                PxColor.Hex("#141428"), PxColor.Hex("#2a2a4a"), PxColor.Hex("#4c4c7c"),
                PxColor.Hex("#8e8ec4"), PxColor.Hex("#dcdcff")
            };
            _C = PxColor.Fit(pal, 6);
            _K = PxColor.Fit(sk, 5);
            _s = seed;
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > D) _t -= D;
        }

        private static uint At(uint[] r, float t)
        {
            int i = (int)Math.Floor(t * r.Length);
            return r[PxMath.ClampInt(i, 0, r.Length - 1)];
        }

        private void Sky(PxPainter p)
        {
            var box = PxWeatherLib.MakeBox(FrameW, FrameOx, FrameOy, FrameH);
            PxWeatherLib.Rows(p, box, -180f, -1f, (y, R) =>
            {
                for (int i = 0; i < FrameW; i++)
                {
                    float x = i - 160f + 0.5f;
                    float d = Math.Abs((y + 110f) - x * -0.32f) / 36f;
                    if (d >= 1f) continue;
                    float k = (1f - d) * (1f - d);
                    R.L[i] = _K[2];
                    R.K[i] = 0.1f * k;
                    if (PxMath.Rand(i, (int)Math.Floor(y), _s, 5) < 0.05f * k)
                    {
                        R.C[i] = _K[2];
                        R.A[i] = 0.7f;
                    }
                }
            });
            for (int i = 0; i < 130; i++)
            {
                float x = -160f + PxMath.Rand(_s, i, 1) * 320f;
                float y = -180f + PxMath.Rand(_s, i, 2) * 178f;
                float r = PxMath.Rand(_s, i, 3);
                int c = 1 + (int)Math.Floor(PxMath.Rand(_s, i, 4) * 4);
                float tw = 0.5f + 0.5f * (float)Math.Sin(PxWeatherLib.Tau * c * _t / D + PxMath.Rand(_s, i, 5) * PxWeatherLib.Tau);
                if (r < 0.6f) p.Dot(x, y, _K[3], 0.35f + 0.5f * tw);
                else if (r < 0.94f)
                {
                    p.Px(x, y, r < 0.8f ? _K[4] : PxColor.White);
                    p.Glow(x + 0.5f, y + 0.5f, 3f, _K[3], 0.22f * tw);
                }
                else PxWeatherLib.Sparkle(p, x, y, 1 + (int)Math.Round(tw * 2), _K[4], _K[3], 0.3f * tw);
            }
        }

        private void Meteor(PxPainter p, float age, MeteorCfg m, int i)
        {
            float ca = (float)Math.Cos(m.A), sa = (float)Math.Sin(m.A);
            float end = m.Life + (m.Flare ? 0.5f : 0f) + Train;
            if (age > end) return;
            float Burn(float tt) => m.X + ca * m.V * tt;
            float Hx(float tt) => m.Y + sa * m.V * tt;
            float burn = Math.Min(age, m.Life);
            float hx = Burn(burn), hy = Hx(burn);

            float trainK = age < m.Life ? 1 : 1 - (age - m.Life) / (Train + (m.Flare ? 0.5f : 0f));
            if (trainK > 0)
            {
                float len = m.V * burn, nx = -sa, ny = ca;
                for (float d = 0; d < len; d += 1f)
                {
                    float passed = age - d / m.V;
                    if (passed < 0.08f) continue;
                    float g = trainK * Math.Min(1f, (passed - 0.08f) * 4f) * (0.35f + 0.65f * (float)Math.Sin(Math.PI * d / len)) * m.S;
                    float tw = (float)Math.Sin(d * 0.09f + passed * 1.7f) * Math.Min(4f, passed * 3f);
                    float x = m.X + ca * d + nx * tw + passed * 4f;
                    float y = m.Y + sa * d + ny * tw;
                    p.Dot(x, y, passed < 0.6f ? _C[2] : _C[1], g * 0.75f);
                    if (d % 6 == 0) p.Glow(x, y, 6f + passed * 4f, _C[1], 0.12f * g);
                }
            }
            if (age > m.Life + (m.Flare ? 0.5f : 0f)) return;

            float u = age / m.Life;
            float k = age < m.Life ? Math.Min(1f, u * 6f) * (u > 0.75f ? 1 - (u - 0.75f) / 0.25f : 1f) : 0f;
            if (k > 0)
            {
                float L = (24f + 40f * m.S) * Math.Min(1f, u * 3f);
                for (float d = 0; d <= L; d += 0.5f)
                {
                    float v = d / L;
                    float x = hx - ca * d, y = hy - sa * d;
                    p.Dot(x, y, v < 0.08f ? PxColor.White : At(_trailRamp(), v * 0.95f),
                        k * (v < 0.6f ? 1f : (1f - v) / 0.4f));
                    if (m.S > 0.9f && v < 0.4f)
                        p.Dot(x - sa * 0.9f, y + ca * 0.9f, v < 0.15f ? _C[4] : _C[3], k * (1f - v / 0.4f));
                }
                p.Px(hx, hy, PxColor.White);
                if (m.S > 0.9f)
                {
                    p.Px(hx + 1, hy, PxColor.White);
                    p.Px(hx, hy + 1, _C[4]);
                }
                p.Glow(hx, hy, 8f + 10f * m.S, _C[4], 0.45f * k);
                p.Glow(hx - ca * L * 0.3f, hy - sa * L * 0.3f, 10f + 8f * m.S, _C[3], 0.2f * k);
            }
            if (!m.Flare || age < m.Life * 0.82f) return;

            float f = (age - m.Life * 0.82f) / (m.Life * 0.18f + 0.5f);
            float fx = Burn(m.Life * 0.86f), fy = Hx(m.Life * 0.86f);
            if (f < 0.35f)
            {
                PxWeatherLib.Sparkle(p, fx, fy, (int)Math.Round(9f * (float)Math.Sin(Math.PI * f / 0.35f) + 2), _C[4], _C[3], 0.6f);
                p.Glow(fx, fy, 40f, _C[3], 0.5f * (1f - f / 0.35f));
            }
            for (int j = 0; j < 7; j++)
            {
                float ang = PxMath.Rand(_s, i, j, 5) * PxWeatherLib.Tau;
                float r = 5 + PxMath.Rand(_s, i, j, 6) * 16;
                float d0 = PxMath.Rand(_s, i, j, 7) * 0.3f;
                float g = (f - d0) / 0.45f;
                if (g <= 0 || g >= 1) continue;
                float sx = fx + (float)Math.Cos(ang) * r * (0.6f + g * 0.5f);
                float sy = fy + (float)Math.Sin(ang) * r * (0.6f + g * 0.5f) - g * 3f;
                int arm = (int)Math.Round(2.5f * (float)Math.Sin(Math.PI * g));
                if (arm >= 1) PxWeatherLib.Sparkle(p, sx, sy, arm, j % 3 != 0 ? _C[4] : PxColor.White, _C[3], 0.3f * (1f - g));
                else p.Px(sx, sy, _C[4]);
            }
            for (int j = 0; j < 4; j++)
            {
                float da = (PxMath.Rand(_s, i, j, 1) - 0.5f) * 0.5f;
                float sp = m.V * (0.5f + PxMath.Rand(_s, i, j, 2) * 0.4f);
                float tt = f * (m.Life * 0.18f + 0.5f);
                float g = 1 - f;
                float x = fx + (float)Math.Cos(m.A + da) * sp * tt;
                float y = fy + (float)Math.Sin(m.A + da) * sp * tt;
                if (g <= 0) continue;
                p.Line(x - (float)Math.Cos(m.A + da) * 5f * g, y - (float)Math.Sin(m.A + da) * 5f * g, x, y, _C[3], g);
                p.Px(x, y, g > 0.5f ? PxColor.White : _C[4]);
                p.Glow(x, y, 5f, _C[3], 0.35f * g);
            }
        }

        private uint[] _trailRamp()
        {
            return new[] { _C[5], _C[4], _C[3], _C[2], _C[1] };
        }

        public void Draw(PxPainter p)
        {
            Sky(p);
            for (int i = 0; i < Meteors.Length; i++)
                Meteor(p, PxMath.Wrap(_t - Meteors[i].T0, D), Meteors[i], i);
        }

        public void DrawBack(PxPainter p) { }
    }
}
