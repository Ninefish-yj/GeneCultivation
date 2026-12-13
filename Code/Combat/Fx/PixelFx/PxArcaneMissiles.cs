using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 奥术飞弹（上游 src/fx/arcane/arcane-missiles.js 的移植）：五发紫焰从手中扇形射出，
    /// 沿扭曲缎带追踪目标，依次在目标点爆开；目标处四枚锁角环随落点开合脉动。
    /// 240×116、原点 (26, 88)、时长 1.75s 单发。
    /// 差异：上游依赖角色姿势（meta.actor=2），此为实现无 actor 版（飞弹/缎带/爆点/锁环独立成画）。
    /// 飞弹与爆开画法改编自 Sprite Fusion 开源能量弹（MIT，Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxArcaneMissiles : IPxEffect
    {
        public const int FrameW = 240;
        public const int FrameH = 116;
        public const int FrameOx = 26;
        public const int FrameOy = 88;
        public const float Duration = 1.75f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("arcane-missiles", "奥术飞弹",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float HX = 15f;
        private const float HY = -24f;
        private const float TX = 152f;
        private const float TY = -22f;
        private const int Trail = 18;
        private const int Seed = 3;

        private sealed class Bolt
        {
            public float T0;
            public float X, Y, VX, VY;
            public float TX, TY, TW;
            public float Acc;
            public bool On;
            public float HitT = -1f;
            public List<float[]> Path = new List<float[]>();
        }

        private sealed class Pop
        {
            public float T, X, Y;
        }

        private readonly uint[] _c;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxLights _lights = new PxLights();
        private readonly List<Bolt> _bolts = new List<Bolt>();
        private readonly List<Pop> _pops = new List<Pop>();
        private float _t;

        public PxArcaneMissiles() : this(null, Seed) { }

        public PxArcaneMissiles(uint[] palette = null, int seed = Seed)
        {
            var pal = palette ?? PxArcaneLib.ArcanePalette;
            _c = PxColor.Fit(pal, 8);
            _r = new PxMath.Rng(seed);
            uint[] sparks = { PxColor.White, _c[6], _c[5], _c[4] };
            _ps = new PxParticles(seed, x => 0f, sparks);
            var fan = new[] { -1.05f, 0.7f, -0.5f, 1.1f, -1.4f };
            for (int i = 0; i < fan.Length; i++)
            {
                float a = fan[i] + _r.Range(-0.12f, 0.12f);
                float sp = _r.Range(130f, 165f);
                _bolts.Add(new Bolt
                {
                    T0 = 0.05f + i * 0.1f,
                    X = HX, Y = HY,
                    VX = (float)Math.Cos(a) * sp,
                    VY = (float)Math.Sin(a) * sp,
                    TX = TX + _r.Range(-3f, 3f),
                    TY = TY + _r.Range(-6f, 6f),
                    TW = _r.Range(0f, PxMath.TAU)
                });
            }
        }

        private void Ribbon(PxPainter p, Bolt b)
        {
            var pts = b.Path;
            int n = pts.Count;
            float fade = b.HitT < 0f ? 1f : 1f - PxMath.Clamp((_t - b.HitT) / 0.16f);
            if (n < 2 || fade <= 0f) return;
            uint[] C = _c;
            for (int i = 0; i < n - 1; i++)
            {
                float x0 = pts[i][0], y0 = pts[i][1];
                float x1 = pts[i + 1][0], y1 = pts[i + 1][1];
                float L = (float)Math.Sqrt((x1 - x0) * (x1 - x0) + (y1 - y0) * (y1 - y0));
                if (L <= 0.0001f) L = 1f;
                float nx = -(y1 - y0) / L, ny = (x1 - x0) / L;
                for (float d = 0; d < L; d += 0.5f)
                {
                    float u = (i + d / L) / (n - 1);
                    float x = x0 + (x1 - x0) * d / L;
                    float y = y0 + (y1 - y0) * d / L;
                    float a = (1f - u) * 1.7f * fade;
                    float w = 2.6f * (float)Math.Pow(1f - u, 0.8f) + 0.3f;
                    for (float q = -w; q <= w; q += 0.5f)
                    {
                        float v = Math.Abs(q) / w;
                        uint col = v < 0.35f ? (u < 0.25f ? PxColor.White : C[6])
                            : v < 0.7f ? (u < 0.4f ? C[6] : C[5])
                            : u < 0.5f ? C[5] : C[4];
                        p.Dot(x + nx * q, y + ny * q, col, a * (v < 0.7f ? 1f : 0.75f));
                    }
                    foreach (float s in new[] { 0f, (float)Math.PI })
                    {
                        float ph = u * 10f - _t * 26f + b.TW + s;
                        float off = (float)Math.Sin(ph) * (w + 1.4f);
                        if ((float)Math.Cos(ph) > -0.2f)
                            p.Dot(x + nx * off, y + ny * off,
                                (float)Math.Cos(ph) > 0.4f ? (u < 0.35f ? PxColor.White : C[6]) : C[4], a);
                    }
                }
                if (i % 3 == 0)
                    p.Glow(x0, y0, 9f * (1f - i / (float)n) + 3f, C[5], 0.3f * (1f - i / (float)n) * fade);
            }
        }

        private void Head(PxPainter p, Bolt b)
        {
            uint[] C = _c;
            float x = b.X, y = b.Y;
            for (int i = 0; i < 4; i++)
            {
                float a = _t * 24f + i * PxMath.TAU / 4f + b.TW;
                float l = 5.5f + 1.5f * (float)Math.Sin(_t * 50f + i);
                p.Line(x + (float)Math.Cos(a) * 3.2f, y + (float)Math.Sin(a) * 3.2f,
                    x + (float)Math.Cos(a) * l, y + (float)Math.Sin(a) * l, C[6]);
            }
            p.Circle(x, y, 3.8f, C[4]);
            p.Circle(x, y, 3f, C[5]);
            p.Circle(x, y, 2.1f, C[6]);
            p.Circle(x, y, 1.2f, PxColor.White);
            p.Glow(x, y, 24f, C[5], 0.6f);
            p.Glow(x, y, 7f, PxColor.White, 0.4f);
        }

        private void PopAt(PxPainter p, float q, float x, float y)
        {
            uint[] C = _c;
            if (q < 0.16f)
            {
                float r = 9f * (1f - q / 0.16f) + 1.5f;
                p.Circle(x, y, r + 1.5f, C[5]);
                p.Circle(x, y, r, PxColor.White);
            }
            if (q < 0.4f)
            {
                float l = 15f * (1f - q / 0.4f) + 3f;
                for (float d = -l; d <= l; d++)
                {
                    float a = Math.Abs(d) / l;
                    uint col = a < 0.3f ? PxColor.White : a < 0.65f ? C[6] : C[5];
                    p.Dot(x + d, y, col, 1.15f - a);
                    p.Dot(x, y + d * 0.7f, col, 1.15f - a);
                }
            }
            float rr = 3f + 18f * PxMath.OutCubic(q);
            PxArcaneLib.Ring(p, x, y, rr + 0.5f, Math.Max(1f, 3f * (1f - q)),
                q < 0.3f ? PxColor.White : C[6], 1.2f - q);
        }

        private void Lock(PxPainter p)
        {
            uint[] C = _c;
            float k = PxMath.Smooth(0f, 0.22f, _t) * (1f - PxMath.Smooth(1.15f, 1.45f, _t));
            if (k <= 0f) return;
            float kick = 0f;
            foreach (var q in _pops)
                kick = Math.Max(kick, (float)Math.Exp(-((_t - q.T) / 0.06f) * ((_t - q.T) / 0.06f)));
            float r = 9f + 10f * (1f - PxMath.OutCubic(PxMath.Smooth(0f, 0.22f, _t))) + 3f * kick;
            float spin = _t * 1.5f;
            for (int i = 0; i < 4; i++)
            {
                float a0 = spin + i * PxMath.TAU / 4f - 0.38f;
                for (float a = a0; a <= a0 + 0.76f; a += 0.06f)
                    p.Dot(TX + (float)Math.Cos(a) * r, TY + (float)Math.Sin(a) * r,
                        kick > 0.4f ? PxColor.White : C[5], k);
            }
            p.Glow(TX, TY, 12f, C[4], 0.2f * k);
        }

        public void Update(float dt)
        {
            _t += dt;
            var R = _r;
            uint[] C = _c;
            foreach (var b in _bolts)
            {
                if (_t < b.T0 || b.HitT >= 0f) continue;
                if (!b.On)
                {
                    b.On = true;
                    _lights.Add(HX, HY, 28f, C[5], 0.7f, 0.14f);
                    for (int i = 0; i < 4; i++)
                    {
                        float baseA = (float)Math.Atan2(b.VY, b.VX);
                        float a = baseA + R.Range(-0.6f, 0.6f);
                        float launchSp = R.Range(60f, 140f);
                        _ps.Spawn(PxKind.Mote, HX, HY, (float)Math.Cos(a) * launchSp, (float)Math.Sin(a) * launchSp,
                            R.Range(0.12f, 0.25f), C[6], 0.6f);
                    }
                }
                float age = _t - b.T0;
                float dx = b.TX - b.X, dy = b.TY - b.Y;
                float d = (float)Math.Sqrt(dx * dx + dy * dy);
                if (d <= 0.0001f) d = 1f;
                float sp = 150f + 560f * age * age;
                float steer = Math.Min(1f, (1.4f + 15f * age) * dt);
                b.VX += ((dx / d) * sp - b.VX) * steer;
                b.VY += ((dy / d) * sp - b.VY) * steer;
                b.X += b.VX * dt;
                b.Y += b.VY * dt;
                b.Path.Insert(0, new[] { b.X, b.Y });
                if (b.Path.Count > Trail) b.Path.RemoveAt(b.Path.Count - 1);
                b.Acc += dt;
                if (b.Acc > 0.012f)
                {
                    b.Acc = 0f;
                    if (R.Chance(0.6f))
                        _ps.Spawn(PxKind.Mote, b.X, b.Y,
                            -b.VX * 0.08f + R.Range(-25f, 25f), -b.VY * 0.08f + R.Range(-25f, 25f),
                            R.Range(0.2f, 0.4f), R.Chance(0.5f) ? C[6] : C[5], 0.55f);
                }
                if (d < 3f || age > 1.3f)
                {
                    b.HitT = _t;
                    _pops.Add(new Pop { T = _t, X = b.X, Y = b.Y });
                    _lights.Add(b.X, b.Y, 70f, C[5], 0.9f, 0.3f);
                    _lights.Add(b.X, b.Y, 24f, PxColor.White, 0.85f, 0.09f);
                    for (int i = 0; i < 16; i++)
                    {
                        float a = R.Range(0f, PxMath.TAU);
                        float v = R.Range(80f, 230f);
                        _ps.Spawn(PxKind.Spark, b.X, b.Y, (float)Math.Cos(a) * v, (float)Math.Sin(a) * v - 40f,
                            R.Range(0.15f, 0.45f));
                    }
                    for (int i = 0; i < 7; i++)
                    {
                        float a = R.Range(-(float)Math.PI, 0.3f);
                        float v = R.Range(40f, 140f);
                        _ps.Spawn(i % 2 != 0 ? PxKind.Star : PxKind.Mote, b.X, b.Y,
                            (float)Math.Cos(a) * v, (float)Math.Sin(a) * v,
                            R.Range(0.25f, 0.48f), R.Pick(new[] { PxColor.White, C[6], C[5] }), R.Range(0.8f, 1.6f));
                    }
                }
            }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            uint[] C = _c;
            foreach (var q in _pops)
            {
                float k = 1f - PxMath.Clamp((_t - q.T) / 0.5f);
                if (k > 0f) p.Glow(q.X, -1f, 22f, C[5], 0.25f * k * k);
            }
        }

        public void Draw(PxPainter p)
        {
            uint[] C = _c;
            Lock(p);
            foreach (var b in _bolts) if (b.On) Ribbon(p, b);
            foreach (var b in _bolts) if (b.On && b.HitT < 0f) Head(p, b);
            foreach (var q in _pops)
            {
                float k = (_t - q.T) / 0.35f;
                if (k < 1f) PopAt(p, k, q.X, q.Y);
            }
            if (_t < 0.55f)
                PxSim.Sparkle(p, HX, HY, 3f + 2f * (float)Math.Sin(_t * 40f), C[6], C[5], 0.45f * (1f - _t / 0.55f));
            _ps.Draw(p);
            _lights.Draw(p);
        }
    }
}
