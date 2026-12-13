using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 烟雾弹（上游 src/fx/explosions/smoke-bomb.js 的移植）：一颗圆罐叮当落地、引信嘶嘶，然后炸开——
    /// 灰紫浓烟从罐口涌出、贴地翻滚、鼓成一大团把一切遮住，最后稀成几缕。260×176、原点 (130, 156)、时长 5s。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxSmokeBomb : IPxEffect
    {
        public const int FrameW = 260;
        public const int FrameH = 176;
        public const int FrameOx = 130;
        public const int FrameOy = 156;
        public const float Duration = 5f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("smoke-bomb", "烟雾弹",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private static readonly uint[] C =
        {
            PxColor.Hex("#0e0b14"), PxColor.Hex("#1e1828"), PxColor.Hex("#30283e"), PxColor.Hex("#463c58"),
            PxColor.Hex("#62567a"), PxColor.Hex("#867a9e"), PxColor.Hex("#aea4c4")
        };

        private static readonly uint[] K =
        {
            PxColor.Hex("#16121e"), PxColor.Hex("#2a2434"), PxColor.Hex("#443c52"),
            PxColor.Hex("#686078"), PxColor.Hex("#9c94ac")
        };

        private static readonly uint[] SparkCols =
        {
            PxColor.Hex("#fff3a6"), PxColor.Hex("#ffe26b"), PxColor.Hex("#ff8a2a"), PxColor.Hex("#f2561d")
        };

        private static readonly uint[] Band =
        {
            PxColor.Hex("#3a1418"), PxColor.Hex("#7a2a24"), PxColor.Hex("#b84a34")
        };

        private static readonly uint[] Grit =
        {
            PxColor.Hex("#5a4f6b"), PxColor.Hex("#3e3650"), PxColor.Hex("#776c88")
        };

        private const float Pop = 0.95f, R0 = 4f;

        private sealed class Can
        {
            public float X, Y, Vx, Vy, A, Va;
            public bool Rest;
        }

        private sealed class Lobe
        {
            public int Kind;
            public float T0, Vx, Vh, D, R0, R1, F, Wob, X, H, Age;
            public bool On;
        }

        private readonly uint[] _sm;
        private readonly PxMath.Rng _r = new PxMath.Rng(3);
        private readonly PxParticles _ps;
        private readonly PxLights _lights = new PxLights();
        private readonly Lobe[] _lobes = new Lobe[52];
        private readonly Can _can;
        private readonly float _x0, _x1, _y0, _y1;
        private bool _popped;
        private float _t;

        public PxSmokeBomb()
        {
            _sm = new[] { C[5], C[4], C[3], C[2], C[1] };
            _x0 = -FrameOx + 3f; _x1 = FrameW - FrameOx - 3f;
            _y0 = -FrameOy + 3f; _y1 = FrameH - FrameOy - 3f;
            _ps = new PxParticles(3, x => 0f, SparkCols);
            var start = new Can { X = -70f, Y = -60f, Vx = 125f, Vy = -80f, Va = 7f };
            var sim = new Can { X = start.X, Y = start.Y, Vx = start.Vx, Vy = start.Vy, Va = start.Va };
            for (int i = 0; i < 2400 && !sim.Rest; i++) Step(sim, 1f / 240f, null);
            _can = new Can { X = start.X - sim.X, Y = start.Y, Vx = start.Vx, Vy = start.Vy, Va = start.Va };
            var R = _r;
            for (int i = 0; i < 52; i++)
            {
                int kind = new[] { 0, 0, 1, 1, 2, 3 }[i % 6];
                float side = R.Sign();
                float ang = kind == 0 || kind == 3
                    ? (side > 0 ? -R.Range(0f, 0.25f) : (float)Math.PI + R.Range(0f, 0.25f))
                    : -(float)Math.PI / 2f + R.Range(-0.6f, 0.6f);
                float sp = new[] { R.Range(70f, 170f), R.Range(0f, 25f), R.Range(45f, 95f), R.Range(20f, 60f) }[kind];
                float r1 = new[] { R.Range(12f, 17f), R.Range(16f, 22f), R.Range(13f, 18f), R.Range(14f, 19f) }[kind];
                float t0 = kind == 3 ? Pop + R.Range(0.45f, 1.5f)
                    : Pop + 0.6f * (float)Math.Pow(i / 51.0, 1.6) + R.Range(0f, 0.03f);
                _lobes[i] = new Lobe
                {
                    Kind = kind, T0 = t0, Vx = (float)Math.Cos(ang) * sp, Vh = -(float)Math.Sin(ang) * sp,
                    D = R.Range(-1f, 1f), R0 = R.Range(5f, 8f), R1 = r1, F = R.Range(-0.45f, 0.4f),
                    Wob = R.Range(0f, PxMath.TAU)
                };
            }
        }

        private static void Step(Can c, float dt, Action<float, float> hit)
        {
            if (c.Rest) return;
            c.Vy += 900f * dt;
            c.X += c.Vx * dt;
            c.Y += c.Vy * dt;
            if (c.Y >= -R0 && c.Vy > 0f)
            {
                c.Y = -R0;
                if (c.Vy > 80f)
                {
                    hit?.Invoke(c.X, c.Vy);
                    c.Vy = -c.Vy * 0.38f;
                    c.Vx *= 0.78f;
                }
                else c.Vy = 0f;
            }
            if (c.Vy == 0f && c.Y >= -R0 - 0.01f)
            {
                c.Vx -= c.Vx * 3f * dt;
                if (Math.Abs(c.Vx) < 2f) { c.Vx = 0f; c.Rest = true; }
            }
            c.A += (c.Vy == 0f ? c.Vx / R0 : c.Va) * dt;
        }

        private float[] FuseTip()
        {
            return new[] { _can.X + (float)Math.Sin(_can.A) * (R0 + 2.5f), _can.Y - (float)Math.Cos(_can.A) * (R0 + 2.5f) };
        }

        private float Thin(Lobe b)
        {
            return PxMath.Smooth(2.5f + b.F, 3.9f + b.F * 0.6f, _t);
        }

        private float Radius(Lobe b)
        {
            float r = (b.R0 + (b.R1 - b.R0) * (1f - (float)Math.Exp(-b.Age / 0.28f)))
                     * (1f + 0.05f * (float)Math.Sin(_t * 3f + b.Wob)) * (1f + 0.35f * Thin(b));
            return r;
        }

        public void Update(float dt)
        {
            _t += dt;
            Step(_can, dt, (x, sp) =>
            {
                for (int i = 0; i < 3; i++)
                    _ps.Spawn(PxKind.Spark, x, -1f, _r.Range(-70f, 70f), -_r.Range(40f, 110f), _r.Range(0.06f, 0.14f));
                for (int i = 0; i < 3; i++)
                    _ps.Spawn(PxKind.Dust, x + _r.Range(-2f, 2f), -0.5f, _r.Sign() * _r.Range(10f, 40f),
                        -_r.Range(4f, 14f), _r.Range(0.3f, 0.55f), Grit[2], _r.Range(1.4f, 2.4f));
            });
            if (_t < Pop)
            {
                var f = FuseTip();
                float hurry = PxMath.Smooth(Pop - 0.4f, Pop, _t);
                if (_r.Chance((26f + 50f * hurry) * dt))
                    _ps.Spawn(PxKind.Spark, f[0], f[1], _r.Range(-50f, 50f), -_r.Range(30f, 100f), _r.Range(0.08f, 0.18f));
                if (_r.Chance(8f * dt))
                    _ps.Spawn(PxKind.Vapour, f[0], f[1] - 1f, _r.Range(-4f, 4f), -_r.Range(10f, 18f), _r.Range(0.5f, 0.8f), C[5], _r.Range(1f, 1.8f));
            }
            else if (!_popped)
            {
                _popped = true;
                _lights.Add(_can.X, -9f, 64f, C[6], 0.75f, 0.22f);
                _lights.Add(_can.X, -5f, 22f, PxColor.White, 0.7f, 0.06f);
                for (int i = 0; i < 30; i++)
                {
                    float a = _r.Range(-(float)Math.PI - 0.35f, 0.35f), sp = _r.Range(120f, 300f);
                    _ps.Spawn(PxKind.Spark, _can.X, -5f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 40f, _r.Range(0.15f, 0.4f));
                }
                for (int i = 0; i < 26; i++)
                {
                    float u = _r.Range(-1f, 1f), a = -(float)Math.PI / 2f + u * 0.9f;
                    float sp = _r.Range(80f, 220f) * (1f - 0.35f * Math.Abs(u));
                    _ps.Spawn(PxKind.Grit, _can.X + u * 4f, -1f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                        _r.Range(0.9f, 1.6f), _r.Pick(Grit), _r.Chance(0.35f) ? 2f : 1f);
                }
                _can.Vy = -95f; _can.Vx = _r.Range(-25f, 25f); _can.Va = _r.Sign() * 9f; _can.Rest = false;
            }
            float wind = 6f * PxMath.Smooth(1.8f, 3.2f, _t);
            foreach (var b in _lobes)
            {
                if (!b.On)
                {
                    if (_t < b.T0) continue;
                    b.On = true; b.X = _can.X + _r.Range(-2f, 2f); b.H = 1f;
                }
                b.Age += dt;
                b.Vx -= b.Vx * 2.4f * dt;
                float[] lift = { 14f * PxMath.Smooth(0.7f, 1.6f, b.Age), 3f + 9f * PxMath.Smooth(0.8f, 1.8f, b.Age),
                    6f + 12f * PxMath.Smooth(0.3f, 1.4f, b.Age), 10f * PxMath.Smooth(0.8f, 1.6f, b.Age) };
                b.Vh += lift[b.Kind] * dt;
                b.Vh -= b.Vh * 1.6f * dt;
                b.X += (b.Vx + wind) * dt;
                b.H = Math.Max(0f, b.H + b.Vh * dt);
                float k = Thin(b);
                if (k > 0.12f && k < 0.85f && _r.Chance(1.8f * dt))
                {
                    float r = Radius(b), life = Math.Min(_r.Range(1f, 1.6f), Duration - 0.15f - _t);
                    if (life > 0.3f)
                        _ps.Spawn(PxKind.Vapour, b.X + _r.Range(-r, r) * 0.5f, -(b.H + r * 1.4f), wind + _r.Range(-6f, 10f),
                            -_r.Range(8f, 20f), life, C[4], r * _r.Range(0.3f, 0.45f));
                }
            }
            if (_t > Pop + 0.5f && _t < 4.1f && _r.Chance(4f * dt))
                _ps.Spawn(PxKind.Vapour, _can.X, _can.Y - 3f, _r.Range(-3f, 3f), -_r.Range(8f, 16f), _r.Range(0.6f, 0.9f), C[4], _r.Range(1.5f, 2.5f));
            _ps.Update(dt);
            PxExplosionLib.Cull(_ps, _x0, _y0, _x1, _y1);
            PxExplosionLib.FadeEdges(_ps, _x0, _x1, 20f, _y1);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            _ps.Draw(p, "back");
            Clouds(p, true);
        }

        public void Draw(PxPainter p)
        {
            float fade = 1f - PxMath.Smooth(4.3f, 4.8f, _t);
            if (fade > 0f) DrawCanister(p, _can, _t < Pop, fade);
            if (_t < Pop)
            {
                var f = FuseTip();
                p.Px(f[0], f[1], Math.Sin(_t * 50f) > 0f ? PxColor.White : SparkCols[1]);
                p.Glow(f[0], f[1], 6f, SparkCols[2], 0.45f + 0.2f * (float)Math.Sin(_t * 37f));
            }
            Clouds(p, false);
            _ps.Draw(p, "front");
            float u = _t - Pop;
            if (u >= 0f && u < 0.067f)
            {
                p.Circle(_can.X, -5f, 6.5f, C[5]);
                p.Circle(_can.X, -5f, 4.5f, PxColor.White);
            }
            if (u >= 0f && u < 0.16f) PxSim.Flare(p, _can.X, -5f, 22f * (1f - u / 0.16f), 1f - u / 0.16f, new[] { C[3], C[4], C[5], C[6] });
            if (u >= 0f && u < 0.35f) PxExplosionLib.Pool(p, _can.X, 1f, 50f, 8f, C[6], 0.5f * (1f - u / 0.35f));
            _lights.Draw(p);
        }

        private void Clouds(PxPainter p, bool back)
        {
            var on = new List<Lobe>();
            foreach (var b in _lobes) if (b.On) on.Add(b);
            if (on.Count == 0) return;
            float top = 0f;
            foreach (var b in on) top = Math.Min(top, -(b.H + Radius(b) * 1.92f));
            var filt = new List<Lobe>();
            foreach (var b in on) if ((b.D < -0.35f) == back) filt.Add(b);
            filt.Sort((a, b) => a.D.CompareTo(b.D));
            foreach (var b in filt)
            {
                float r = Radius(b), y = -(b.H + r * 0.92f) + b.D * 2.5f, k = Thin(b);
                float a = Math.Min(1f, b.Age / 0.05f) * (float)Math.Pow(1f - k, 1.4) * 0.97f * (1f - PxMath.Smooth(-FrameOy + 34f, -FrameOy + 6f, y - r));
                if (a <= 0.01f) continue;
                int shade = (y - top) / Math.Max(20f, -top) > 0.55f ? 1 : 0;
                PxExplosionLib.Lobe(p, b.X, y, r, _sm, _sm, 0f, 0f, a, b.D,
                    Math.Min(2, shade + (k > 0.6f ? 1 : 0)), 1);
            }
        }

        private static void DrawCanister(PxPainter p, Can c, bool live, float a)
        {
            float ca = (float)Math.Cos(c.A), sa = (float)Math.Sin(c.A);
            p.Shade(c.X - R0 - 2f, c.Y - R0 - 2f, c.X + R0 + 2f, c.Y + R0 + 2f, (px, py, o) =>
            {
                float dx = px - c.X, dy = py - c.Y, d = (float)Math.Sqrt(dx * dx + dy * dy);
                if (d > R0 + 1f) return;
                o.A = a;
                if (d > R0) { o.C = PxExplosionLib.OutLine; return; }
                float v = -dx * sa + dy * ca, lit = -(dx * 0.6f + dy * 0.8f) / R0;
                if (Math.Abs(v) < 0.9f) { o.C = Band[lit > 0.3f ? 2 : lit > -0.4f ? 1 : 0]; return; }
                if (d < R0 * 0.5f && lit > 0.45f) { o.C = K[4]; return; }
                o.C = K[lit > 0.5f ? 3 : lit > 0f ? 2 : lit > -0.5f ? 1 : 0];
            });
            float cx = c.X + sa * R0, cy = c.Y - ca * R0;
            if (live) p.Line(cx, cy, cx + sa * 2.5f, cy - ca * 2.5f, PxColor.Hex("#8a6a48"), a);
            else p.Dot(cx, cy, K[0], a);
        }
    }
}
