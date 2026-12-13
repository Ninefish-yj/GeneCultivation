using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 核爆（上游 src/fx/explosions/nuke.js 的移植）：先是一帧刺眼的白，然后火球沿细细的柱升起来，
    /// 胀成一张宽大翻滚的伞盖、内里透光；一圈白色的裙裾闪一下，尘浪扫过地面。400×320、原点 (200, 284)、时长 9s。
    /// 火团、火星与余烬改编自 Sprite Fusion 的开源爆炸（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxNuke : IPxEffect
    {
        public const int FrameW = 400;
        public const int FrameH = 320;
        public const int FrameOx = 200;
        public const int FrameOy = 284;
        public const float Duration = 9f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("nuke", "核爆",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private static readonly uint[] F =
        {
            PxColor.Hex("#4a1712"), PxColor.Hex("#c9281f"), PxColor.Hex("#f2561d"), PxColor.Hex("#ff8a2a"),
            PxColor.Hex("#ffc23d"), PxColor.Hex("#ffe26b"), PxColor.Hex("#fff3a6"), PxColor.Hex("#ffffff")
        };

        private static readonly uint[] Cap =
        {
            PxColor.Hex("#a0918c"), PxColor.Hex("#7c6f6e"), PxColor.Hex("#5f5458"),
            PxColor.Hex("#40373f"), PxColor.Hex("#271f27")
        };

        private const float Flash = 0.05f, Lift = 0.07f;

        private sealed class Veil { public float A, S, W, E, Dx, Dy; }
        private sealed class Skirt { public float Ph, V, S, W, E, Dx, Dy; }

        private readonly uint[] _fr;
        private readonly uint[] _dustRamp;
        private readonly uint _dust = PxColor.Hex("#8a7466");
        private readonly PxMath.Rng _r = new PxMath.Rng(5);
        private readonly PxParticles _ps;
        private readonly PxLights _lights = new PxLights();
        private readonly PxPlume _plume;
        private readonly PxColumn _column;
        private readonly Veil[] _veil = new Veil[72];
        private readonly Skirt[] _skirt = new Skirt[110];
        private readonly float _x0, _x1, _y0, _y1;
        private bool _boomed;
        private float _t;

        public PxNuke()
        {
            _fr = PxExplosionLib.FireRamp(F);
            _dustRamp = new[]
            {
                PxColor.Mix(_dust, PxColor.White, 0.22f), _dust,
                PxColor.Mix(_dust, PxColor.Hex("#3a3040"), 0.35f),
                PxColor.Mix(_dust, PxColor.Hex("#2a2330"), 0.6f),
                PxColor.Mix(_dust, PxColor.Hex("#1c1720"), 0.8f)
            };
            _x0 = -FrameOx + 3f; _x1 = FrameW - FrameOx - 3f;
            _y0 = -FrameOy + 3f; _y1 = FrameH - FrameOy - 3f;
            _ps = new PxParticles(5, x => 0f, new[] { F[6], F[5], F[3], F[2] });
            _plume = new PxPlume(_r, new PxPlumeOpts
            {
                X = 0f, Y = -26f, Rise = 152f, Tau = 1.7f, Drift = 3f, Tube = 14f, TubeEnd = 26f,
                Ring = 4f, RingEnd = 46f, Grow = 1.6f, N = 50, SizeMin = 9.5f, SizeMax = 14.5f, Swell = 0.45f,
                Spin = 2.4f, SpinTau = 2.4f, Heat = 1.25f, Cool = 0.42f, Under = 0.6f, Tilt = 0.16f,
                Squash = 0.48f, Fade0 = 6.0f, Fade1 = 8.3f, Spread = 26f, Style = 1,
                Inner = true, Hollow = true, HasFray = true, Fray0 = 4f, FrayRate = 1.6f, Fray1 = 6.4f
            });
            _plume.OnFray = (x, y, r, ux, uy) =>
                _ps.Spawn(PxKind.Smoke, x, y, ux * _r.Range(10f, 26f), uy * _r.Range(4f, 12f) - _r.Range(2f, 8f),
                    _r.Range(1f, 1.7f), Cap[_r.Int(0, 1)], r * _r.Range(0.3f, 0.45f));
            _column = new PxColumn(_r, new PxColumnOpts
            {
                W = 3.5f, Foot = 22f, Speed = 125f, SizeMin = 5.5f, SizeMax = 7f, N = 84, Sway = 1.4f, Style = 1
            });
            for (int i = 0; i < 72; i++)
                _veil[i] = new Veil
                {
                    A = -(float)Math.PI * ((i + _r.Range(0.2f, 0.8f)) / 72f), S = _r.Range(6f, 10f),
                    W = _r.Range(0.97f, 1.06f), E = _r.Range(0.6f, 1.3f), Dx = _r.Range(-1f, 1f), Dy = _r.Range(-1f, 0.2f)
                };
            for (int i = 0; i < 110; i++)
                _skirt[i] = new Skirt
                {
                    Ph = _r.Range(0f, PxMath.TAU), V = _r.Range(0f, 1f), S = _r.Range(5f, 9f),
                    W = _r.Range(0.9f, 1.06f), E = _r.Range(0.6f, 1.3f), Dx = _r.Range(-1f, 1f), Dy = _r.Range(-1f, 0.4f)
                };
        }

        private float Top()
        {
            var s = _plume.Shape();
            return s.Y + s.Tube * 0.3f;
        }

        private void Boom()
        {
            var R = _r;
            _lights.Add(0f, -60f, 150f, F[4], 0.7f, 1.6f);
            for (int i = 0; i < 26; i++)
            {
                float a = R.Range(-(float)Math.PI, 0f), d = R.Range(4f, 22f), sp = R.Range(40f, 160f);
                _ps.Spawn(PxKind.Fire, (float)Math.Cos(a) * d, -26f + (float)Math.Sin(a) * d,
                    (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp * 0.7f - 30f, R.Range(0.6f, 1.1f), 0u,
                    R.Range(7f, 12f), 0f, R.Chance(0.5f) ? PxFlag.Smokes | PxFlag.Big : PxFlag.None);
            }
            for (int i = 0; i < 90; i++)
            {
                float a = R.Range(-(float)Math.PI - 0.3f, 0.3f), sp = R.Range(200f, 420f);
                _ps.Spawn(PxKind.Spark, (float)Math.Cos(a) * 18f, -26f + (float)Math.Sin(a) * 18f,
                    (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 60f, R.Range(0.3f, 0.8f));
            }
            for (int i = 0; i < 50; i++)
            {
                float a = R.Range(-(float)Math.PI, 0f), sp = R.Range(30f, 140f);
                _ps.Spawn(PxKind.Ember, (float)Math.Cos(a) * 20f, -26f + (float)Math.Sin(a) * 20f,
                    (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 60f, R.Range(1.6f, 3.4f), F[3]);
            }
            for (int i = 0; i < 120; i++)
            {
                bool slow = i >= 92;
                float a = R.Range(0f, PxMath.TAU), c = (float)Math.Cos(a), s = (float)Math.Sin(a);
                float sp = slow ? R.Range(110f, 200f) : R.Range(240f, 440f);
                _ps.Spawn(PxKind.Smoke, c * 14f, s * 14f * 0.16f - R.Range(1f, 3f), c * sp,
                    s * sp * (s > 0f ? 0.06f : 0.14f) - R.Range(0f, slow ? 6f : 3f), R.Range(1.8f, 3f), _dust,
                    slow ? R.Range(8f, 11f) : R.Range(5f, 9f), R.Range(0.05f, 0.2f));
            }
            for (int i = 0; i < 40; i++)
            {
                float u = R.Range(-1f, 1f), a = -(float)Math.PI / 2f + u * 0.7f;
                float sp = R.Range(150f, 380f) * (1f - 0.4f * Math.Abs(u));
                _ps.Spawn(PxKind.Grit, u * 12f, -1f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                    R.Range(1.2f, 2f), R.Pick(new[] { _dustRamp[0], _dustRamp[1], _dustRamp[2] }), R.Chance(0.4f) ? 2f : 1f);
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            if (!_boomed && _t >= Lift) { _boomed = true; Boom(); }
            if (_t >= Lift) _plume.Update(dt);
            var S = _plume.Shape();
            float hot = _plume.Hot();
            _column.Update(dt, Top(), _t > 0.35f && _t < 4.9f ? 1f : 0f);
            if (_t > 0.9f && _t < 4.6f && _r.Chance(9f * dt))
            {
                float s = _r.Sign();
                _ps.Spawn(PxKind.Vapour, s * _r.Range(50f, 160f), -_r.Range(2f, 6f), -s * _r.Range(20f, 45f),
                    -_r.Range(0f, 6f), _r.Range(1.2f, 1.8f), _dustRamp[1], _r.Range(5f, 8f));
            }
            if (_t > 0.3f && _t < 3.4f && _r.Chance(14f * hot * dt))
            {
                float a = _r.Range(0f, PxMath.TAU);
                _ps.Spawn(PxKind.Ember, S.X + (float)Math.Cos(a) * (S.Ring + S.Tube), S.Y + (float)Math.Sin(a) * S.Tube * 0.5f,
                    (float)Math.Cos(a) * _r.Range(30f, 80f), -_r.Range(10f, 50f), _r.Range(1.4f, 2.6f), F[3]);
            }
            PxExplosionLib.Draft(_ps, dt, 0f, S.Y + S.Tube * 0.3f, 9f, 160f, 0f, 120f, 14f, 170f,
                1f - PxMath.Smooth(4.4f, 5.4f, _t));
            _ps.Update(dt);
            PxExplosionLib.Cull(_ps, _x0, _y0, _x1, _y1);
            PxExplosionLib.FadeEdges(_ps, _x0, _x1, 34f, _y1);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            if (_t < Flash) return;
            var S = _plume.Shape();
            float k = (_t - Lift) / 0.8f;
            if (k > 0f && k < 1f)
                PxExplosionLib.Band(p, 0f, 0.5f, 196f * PxMath.OutCubic(k), 0.16f, Math.Max(1f, 5f * (1f - k)),
                    1.15f - k, new[] { _dustRamp[2], _dustRamp[0], F[5], F[7] }, g => Math.Sin(g) < 0f);
            PxExplosionLib.DrawPs(p, _ps, "back", _fr);
            SkirtDraw(p, S, true);
            _plume.Draw(p, _fr, Cap);
            float E = _plume.Ember(), gone = PxMath.Smooth(_plume.O.Fade0, _plume.O.Fade1 - 0.6f, _t - Lift);
            if (gone < 1f)
            {
                float hy = S.Y + S.Tube * 0.42f, rx = S.Ring * 0.7f + 5f, ry = S.Tube * 0.28f + 2f;
                PxExplosionLib.Haze(p, 0f, hy, rx, ry,
                    d => d < 0.55f * E ? PxColor.Mix(Cap[4], _fr[d < 0.3f * E ? 5 : 6], 0.75f * E) : Cap[4],
                    d => (d < 0.6f ? 0.8f : d < 0.85f ? 0.5f : 0.22f) * (1f - gone));
            }
            _column.Draw(p, Top(), _fr, _dustRamp, PxMath.Clamp(1f - _t / 1.8f), E * 0.8f);
            SkirtDraw(p, S, false);
            PxExplosionLib.Pool(p, 0f, 1f, 140f, 16f, F[3], 0.3f * _plume.Hot());
        }

        public void Draw(PxPainter p)
        {
            if (_t < Flash)
            {
                Wash(p, 0f, -40f, PxColor.White, 1.6f);
                p.Circle(0f, -40f, 64f, PxColor.White);
                return;
            }
            float k = (_t - Lift) / 0.8f;
            if (k > 0f && k < 1f)
                PxExplosionLib.Band(p, 0f, 0.5f, 196f * PxMath.OutCubic(k), 0.16f, Math.Max(1f, 5f * (1f - k)),
                    1.15f - k, new[] { _dustRamp[2], _dustRamp[0], F[5], F[7] }, g => Math.Sin(g) >= 0f);
            float f = (_t - Flash) / 0.13f;
            if (f < 1f)
            {
                float r = 22f + 8f * f;
                p.Circle(0f, -26f, r + 1.5f, F[2]);
                p.Circle(0f, -26f, r, f < 0.5f ? F[6] : F[5]);
                p.Circle(0f, -26f, r * 0.62f, f < 0.5f ? PxColor.White : F[6]);
            }
            PxExplosionLib.DrawPs(p, _ps, "front", _fr);
            float u = (_t - Flash) / 0.7f;
            if (u < 1f)
            {
                float r = 30f + 250f * PxMath.OutCubic(u), cy = -26f;
                float ox = FrameOx, oy = FrameOy;
                PxExplosionLib.Ring(p, 0f, cy, r, Math.Max(1f, 2.5f * (1f - u)), u < 0.3f ? PxColor.White : F[6], 1f,
                    a =>
                    {
                        float sy = cy + (float)Math.Sin(a) * r, sx = (float)Math.Cos(a) * r;
                        bool outside = sy > 0f || Math.Abs(sx) > ox - 3f || sy < 3f - oy;
                        return outside ? 0f : 1.1f - u;
                    });
                PxExplosionLib.GlowDome(p, 0f, cy, r, 7f, F[5], 0.3f * (1f - u),
                    new[] { 3f - ox, 3f - oy, FrameW - ox - 4f, 0f });
            }
            float w = (float)Math.Exp(-(_t - Flash) / 0.13f);
            if (w > 0.02f) Wash(p, 0f, -40f, PxColor.White, 0.9f * w);
            _lights.Draw(p);
        }

        private static void Wash(PxPainter p, float cx, float cy, uint c, float k)
        {
            float ox = FrameOx, oy = FrameOy;
            float rx = Math.Min(ox + cx, FrameW - ox - cx) - 4f;
            float up = oy + cy - 4f, down = FrameH - oy - cy - 4f;
            p.Shade(-ox, -oy, FrameW - ox - 1f, FrameH - oy - 1f, (x, y, o) =>
            {
                float d = (float)Math.Sqrt(((x - cx) / rx) * ((x - cx) / rx)
                                           + ((y - cy) / (y < cy ? up : down)) * ((y - cy) / (y < cy ? up : down)));
                o.L = c;
                o.K = k * (1f - PxMath.Smooth(0f, 1f, d));
            });
        }

        private void SkirtDraw(PxPainter p, PxPlumeShape S, bool back)
        {
            float u = (_t - 0.55f) / (1.75f - 0.55f);
            if (u <= 0f || u >= 1f) return;
            float a = Math.Min(1f, u / 0.06f) * (float)Math.Pow(1f - u, 1.5) * 0.6f;
            float capR = (S.Ring + S.Tube) * 1.1f, y0 = S.Y + S.Tube * 0.3f, y1 = S.Y * 0.55f;
            if (!back)
                foreach (var q in _veil)
                {
                    float ev = u * u * q.E, rr = capR * q.W * (1f + ev * 0.2f);
                    p.Disc((float)Math.Cos(q.A) * rr + q.Dx * ev * 10f,
                        S.Y + (float)Math.Sin(q.A) * (S.Tube * 1.15f + 6f) * q.W + q.Dy * ev * 8f,
                        q.S * (1f - 0.5f * u), PxColor.White, a * 0.38f);
                }
            foreach (var q in _skirt)
            {
                float z = (float)Math.Sin(q.Ph);
                if ((z < 0f) != back) continue;
                float rr = PxMath.Lerp(capR * 0.82f, 13f, (float)Math.Pow(q.V, 0.6f)) * q.W, ev = u * u * q.E;
                float x = (float)Math.Cos(q.Ph) * rr * (1f + ev * 0.25f) + q.Dx * ev * 10f;
                float y = PxMath.Lerp(y0, y1, q.V) + z * rr * 0.18f + q.Dy * ev * 8f;
                p.Disc(x, y, q.S * (1f - 0.55f * u), PxColor.White, a * (back ? 0.3f : 0.55f) * (1f - q.V * 0.3f));
            }
            if (u < 0.7f)
            {
                float rr = 13f * 1.25f, k = 1f - u / 0.7f;
                for (int i = 0; i < 64; i++)
                {
                    float g = (i / 64f) * PxMath.TAU, z = (float)Math.Sin(g);
                    if ((z < 0f) != back) continue;
                    p.Dot((float)Math.Cos(g) * rr * (1f + u * 0.6f), y1 + 2f + z * rr * 0.22f, PxColor.White,
                        k * (back ? 0.6f : 1f));
                }
            }
        }
    }
}
