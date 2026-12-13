using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 烟花绽放（上游 src/fx/explosions/firework-burst.js 的移植）：一枚弹丸升起、减速、炸成一个球形——
    /// 彩色拖尾星围着一颗金色的芯，它们垂下来、噼啪成白点、淡去，留下闪屑。240×248、原点 (120, 100)、时长 3.6s。
    /// 耀光、十字闪与闪屑改编自 Sprite Fusion 的开源闪光（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxFireworkBurst : IPxEffect
    {
        public const int FrameW = 240;
        public const int FrameH = 248;
        public const int FrameOx = 120;
        public const int FrameOy = 100;
        public const float Duration = 3.6f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("firework-burst", "烟花绽放",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "sky");

        private static readonly uint[] C =
        {
            PxColor.Hex("#3d0a33"), PxColor.Hex("#701560"), PxColor.Hex("#b0228f"), PxColor.Hex("#f53cd1"),
            PxColor.Hex("#ff86e6"), PxColor.Hex("#ffd2f6"), PxColor.Hex("#ffffff")
        };

        private static readonly uint[] K =
        {
            PxColor.Hex("#4a2c08"), PxColor.Hex("#86520c"), PxColor.Hex("#c48412"), PxColor.Hex("#f0b424"),
            PxColor.Hex("#ffe066"), PxColor.Hex("#fff6c4"), PxColor.Hex("#ffffff")
        };

        private const float Rise = 0.42f, Y0 = 72f, Drag = 2.6f, G = 88f, TrailLife = 0.34f, Turn = 0.22f;

        private sealed class Star
        {
            public float X, Y, Vx, Vy, Life, Age, Acc, Seed;
            public uint[] Ramp, First;
            public bool Big;
            public readonly List<float[]> Pts = new List<float[]>();
        }

        private struct Pop { public float X, Y, T0, Life; public uint C; }

        private readonly PxMath.Rng _r = new PxMath.Rng(9);
        private readonly PxParticles _ps;
        private readonly PxLights _lights = new PxLights();
        private readonly List<Star> _stars = new List<Star>();
        private readonly List<Pop> _pops = new List<Pop>();
        private bool _burst;
        private float _t;

        public PxFireworkBurst()
        {
            _ps = new PxParticles(9, null, new[] { K[6], K[5], K[4], K[3] });
        }

        private void Shell(int n, float speed, uint[] ramp, float life0, float life1, uint[] first)
        {
            for (int i = 0; i < n; i++)
            {
                float z = _r.Range(-1f, 1f), a = _r.Range(0f, PxMath.TAU), s = (float)Math.Sqrt(1f - z * z);
                float v = speed * _r.Range(0.93f, 1.05f);
                _stars.Add(new Star
                {
                    Vx = (float)Math.Cos(a) * s * v, Vy = (float)Math.Sin(a) * s * v,
                    Life = _r.Range(life0, life1), Ramp = ramp, First = first, Big = _r.Chance(0.2f),
                    Acc = _r.Next(), Seed = _r.Range(0f, 100f)
                });
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t < Rise)
            {
                float y = Y0 * (1f - PxMath.OutCubic(_t / Rise));
                if (_r.Chance(50f * dt))
                    _ps.Spawn(PxKind.Spark, _r.Range(-0.5f, 0.5f), y + 2f, _r.Range(-25f, 25f), _r.Range(20f, 70f), _r.Range(0.15f, 0.35f));
                if (_r.Chance(14f * dt))
                    _ps.Spawn(PxKind.Vapour, _r.Range(-1f, 1f), y + 3f, _r.Range(-3f, 3f), _r.Range(5f, 15f), _r.Range(0.5f, 0.8f),
                        PxColor.Hex("#4a4458"), _r.Range(1.5f, 2.5f));
            }
            if (!_burst && _t >= Rise)
            {
                _burst = true;
                _lights.Add(0f, 0f, 110f, C[4], 0.6f, 1.5f);
                _lights.Add(0f, 0f, 30f, PxColor.White, 0.5f, 0.07f);
                Shell(66, 236f, C, 1.35f, 1.9f, K);
                Shell(26, 120f, K, 1.0f, 1.4f, K);
                for (int i = 0; i < 7; i++)
                {
                    float a = _r.Range(0f, PxMath.TAU), d = _r.Range(0f, 8f);
                    _ps.Spawn(PxKind.Vapour, (float)Math.Cos(a) * d, (float)Math.Sin(a) * d,
                        (float)Math.Cos(a) * _r.Range(10f, 30f), (float)Math.Sin(a) * _r.Range(10f, 30f),
                        _r.Range(2.2f, 3f), PxColor.Hex("#4a4458"), _r.Range(6f, 11f));
                }
                for (int i = 0; i < 24; i++)
                {
                    float a = _r.Range(0f, PxMath.TAU), sp = _r.Range(40f, 140f);
                    _ps.Spawn(PxKind.Spark, 0f, 0f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, _r.Range(0.15f, 0.35f));
                }
            }
            for (int i = _stars.Count - 1; i >= 0; i--)
            {
                var s = _stars[i];
                s.Age += dt;
                float k = s.Age / s.Life;
                if (k >= 1f)
                {
                    for (int j = 0; j < 2 + (s.Big ? 1 : 0); j++)
                        _pops.Add(new Pop
                        {
                            X = s.X + _r.Range(-3f, 3f), Y = s.Y + _r.Range(-3f, 3f), T0 = _t + _r.Range(0f, 0.18f),
                            Life = _r.Range(0.06f, 0.12f), C = _r.Chance(0.6f) ? PxColor.White : s.Ramp[5]
                        });
                    _stars.RemoveAt(i);
                    continue;
                }
                s.Vx -= s.Vx * Drag * dt;
                s.Vy -= s.Vy * Drag * dt - G * dt;
                s.X += s.Vx * dt;
                s.Y += s.Vy * dt;
                s.Pts.Add(new[] { s.X, s.Y, _t });
                while (s.Pts.Count > 3 && _t - s.Pts[0][2] > TrailLife) s.Pts.RemoveAt(0);
                for (s.Acc += dt * (k < 0.25f ? 4f : 11f); s.Acc > 1f; s.Acc--)
                    _ps.Spawn(PxKind.Star, s.X, s.Y, s.Vx * 0.15f + _r.Range(-6f, 6f), s.Vy * 0.15f + _r.Range(0f, 10f),
                        _r.Range(0.35f, 0.8f), _r.Chance(0.5f) ? K[5] : PxColor.White, _r.Chance(0.15f) ? _r.Range(1f, 1.6f) : 0.5f);
            }
            for (int i = _pops.Count - 1; i >= 0; i--)
                if (_t > _pops[i].T0 + _pops[i].Life) _pops.RemoveAt(i);
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            if (_t < Rise)
            {
                float u = _t / Rise, y = Y0 * (1f - PxMath.OutCubic(u));
                p.Line(0f, y, 0f, y + 3f + 6f * (1f - u), q => q < 0.3f ? K[5] : K[3]);
                p.Px(0f, y, PxColor.White);
                p.Glow(0f, y, 7f, K[4], 0.5f);
            }
            foreach (var s in _stars)
            {
                float k = s.Age / s.Life;
                var P = s.Pts;
                for (int j = P.Count - 1; j > 0; j--)
                {
                    float u = (_t - P[j][2]) / TrailLife;
                    if (u >= 1f) break;
                    var ramp = s.Age - (_t - P[j][2]) < Turn ? s.First : s.Ramp;
                    uint c = u < 0.3f ? ramp[5] : u < 0.6f ? ramp[4] : ramp[3];
                    p.Line(P[j][0], P[j][1], P[j - 1][0], P[j - 1][1], c, (float)Math.Pow(1f - u, 0.8f) * (1.3f - k * 0.6f));
                }
                if (k > 0.72f && Math.Sin(_t * 60f + s.Seed) < -0.2f) continue;
                var rp = s.Age < Turn ? s.First : s.Ramp;
                uint head = s.Age < 0.04f ? PxColor.White : k < 0.55f ? rp[s.Age < Turn ? 5 : 6] : rp[5];
                p.Px(s.X, s.Y, head);
                if (s.Big && k < 0.6f && s.Age > 0.06f)
                    foreach (var o in new[] { new[] { 1f, 0f }, new[] { -1f, 0f }, new[] { 0f, 1f }, new[] { 0f, -1f } })
                        p.Px(s.X + o[0], s.Y + o[1], rp[5]);
                p.Glow(s.X, s.Y, s.Big ? 7f : 5f, rp[4], (s.Big ? 0.7f : 0.5f) * (1f - k * 0.6f) * Math.Min(1f, s.Age / 0.2f));
            }
            foreach (var q in _pops)
            {
                float u = (_t - q.T0) / q.Life;
                if (u < 0f || u > 1f) continue;
                PxSim.Sparkle(p, q.X, q.Y, 2.6f * (float)Math.Sin(Math.PI * u), q.C, PxColor.Mix(q.C, C[3], 0.5f), 0.5f);
            }
            float b = _t - Rise;
            if (b >= 0f && b < 0.28f)
            {
                float u = b / 0.28f, L = 32f * (float)Math.Pow(1f - u, 1.3);
                FlareRays(p, 0f, 0f, L, u * 0.6f);
                if (b < 0.07f) p.Circle(0f, 0f, 2.6f - b * 20f, PxColor.White);
            }
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }

        private static void FlareRays(PxPainter p, float x, float y, float L, float ang)
        {
            if (L < 1f) return;
            for (int i = 0; i < 8; i++)
            {
                bool diag = i % 2 == 1;
                float an = ang + i * PxMath.TAU / 8f, len = diag ? L * 0.42f : L;
                float ca = (float)Math.Cos(an), sa = (float)Math.Sin(an);
                for (float d = 0f; d <= len; d += 0.5f)
                {
                    float u = d / len;
                    p.Dot(x + ca * d, y + sa * d,
                        diag ? (u < 0.5f ? K[5] : K[4]) : u < 0.3f ? PxColor.White : u < 0.65f ? C[5] : C[4],
                        u < 0.7f ? 1f : 1f - (u - 0.7f) / 0.35f);
                }
            }
            p.Glow(x, y, 4f + L * 1.2f, C[4], 0.3f);
            p.Glow(x, y, 2f + L * 0.3f, PxColor.White, 0.25f);
        }
    }
}
