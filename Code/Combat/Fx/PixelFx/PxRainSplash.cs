using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 雨洼溅落（上游 water/rain-splash.js 的移植）：低视角贴近一只水洼，大雨滴砸成杯冠、甩出水珠
    /// 与回弹水柱，环纹相互干涉，灯光在水面晃荡。176×80、原点 (88,50)、时长 2.4s 循环。
    /// 纯特效版本：无角色锚定层。落入雨丝（暗体亮头）改编自 Sprite Fusion 开源雨景（MIT，© 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxRainSplash : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("rain-splash", "雨洼溅落",
            176, 80, 88, 50, 2.4f, 30, "ground");

        private const float SY = 0.3f, RX = 92f, G = 640f, N = 8, LAMP = 34f;

        private sealed class Drop
        {
            public float X, Z, T0, H, J, Spin;
            public int I;
        }

        private readonly uint[] _c;
        private readonly List<Drop> _drops;
        private readonly int _seed;
        private float _t;

        public PxRainSplash() : this(null, 9) { }

        public PxRainSplash(uint[] palette, int seed)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _seed = seed;
            _drops = BuildDrops();
        }

        private List<Drop> BuildDrops()
        {
            var list = new List<Drop>();
            for (int i = 0; i < (int)N; i++)
            {
                list.Add(new Drop
                {
                    X = (PxMath.Rand(i, _seed) - 0.5f) * 120f,
                    Z = (PxMath.Rand(i, _seed + 1) - 0.5f) * 50f,
                    T0 = ((i + 0.25f * PxMath.Rand(i, _seed + 2)) / N) * Meta.Duration,
                    H = 10f + 4f * PxMath.Rand(i, _seed + 3),
                    J = 7f + 4f * PxMath.Rand(i, _seed + 4),
                    Spin = PxMath.Rand(i, _seed + 5) * (float)Math.PI * 2f,
                    I = i
                });
            }
            return list;
        }

        private float AgeOf(float t0) => PxMath.Wrap(_t - t0, Meta.Duration);

        private static float RingR(float a) => 3f + 34f * (float)Math.Pow(a / 1.8f, 0.7f);

        private static float RingK(float a) => a < 1.8f
            ? 1.3f * (float)Math.Pow(1f - a / 1.8f, 1.3f) * Math.Min(1f, a / 0.06f) : 0f;

        private static float CrownH(float a, float H) =>
            H * (float)Math.Pow(Math.Sin(Math.PI * PxMath.Clamp(a / 0.3f)), 0.8f) * (a < 0.3f ? 1f : 0f);

        private static float CrownR(float a) => 1.5f + 4.5f * (float)Math.Sqrt(PxMath.Clamp(a / 0.3f));

        private static float JetH(float a, float J) =>
            a > 0.26f && a < 0.56f ? J * (float)Math.Sin((Math.PI * (a - 0.26f)) / 0.3f) : 0f;

        private sealed class Act { public Drop Q; public float A, R, K; }

        private List<Act> Active()
        {
            var list = new List<Act>();
            foreach (var q in _drops)
            {
                float a = AgeOf(q.T0);
                if (a < 1.8f) list.Add(new Act { Q = q, A = a, R = RingR(a), K = RingK(a) });
            }
            return list;
        }

        private float Field(float x, float z, List<Act> list)
        {
            float h = 0f;
            foreach (var q in list)
            {
                float dx = x - q.Q.X;
                if (dx > q.R + 10f || dx < -q.R - 10f) continue;
                float d = (float)Math.Sqrt(dx * dx + (z - q.Q.Z) * (z - q.Q.Z)) - q.R;
                float w = 3.6f + q.A * 3f;
                if (d > 2f * w || d < -3f * w) continue;
                h += q.K * (float)Math.Cos(d * 1.1f) * (float)Math.Exp(-(d / w) * (d / w));
            }
            return h;
        }

        private void Crown(PxPainter p, Drop q, float a, bool back)
        {
            float h = CrownH(a, q.H);
            if (h < 1f) return;
            float r0 = CrownR(a), cy = q.Z * SY;
            for (int f = 0; f < 10; f++)
            {
                float ang = q.Spin + (f / 10f) * (float)Math.PI * 2f, s = (float)Math.Sin(ang);
                if (s < 0 != back) continue;
                float tip = h * (0.75f + 0.25f * PxMath.Rand(q.I, f, 7));
                float lean = 0.35f * tip;
                float x0 = q.X + (float)Math.Cos(ang) * r0, y0 = cy + s * r0 * SY;
                float x1 = q.X + (float)Math.Cos(ang) * (r0 + lean), y1 = cy + s * (r0 + lean) * SY - tip;
                p.Line(x0, y0, x1, y1, back ? (u => u > 0.7f ? _c[5] : _c[3])
                    : (u => u > 0.75f ? PxColor.White : u > 0.35f ? _c[6] : _c[5]));
                if (a > 0.08f && a < 0.17f) p.Px(x1, y1 - 1, back ? _c[5] : PxColor.White);
            }
            if (!back) p.Glow(q.X, cy - h * 0.6f, 6f + h * 0.6f, _c[5], 0.3f * (h / q.H));
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float ph = _t / Meta.Duration, ry = RX * SY;
            var list = Active();
            for (int Y = (int)Math.Floor(-ry); Y < ry; Y++)
            {
                float y = Y + 0.5f, z = y / SY, far = (y + ry) / (2f * ry);
                var act = list.FindAll(q => Math.Abs(z - q.Q.Z) <= q.R + 12f);
                float hPrev = 0f;
                for (int X = -88; X < 88; X++)
                {
                    float x = X + 0.5f, d = (x / RX) * (x / RX) + (y / ry) * (y / ry);
                    if (d > 1f) continue;
                    float edge = Math.Min(1f, (1f - d) * 6f);
                    p.Blend(x, y, _c[0], (0.62f + 0.2f * far) * edge);
                    if (far < 0.45f) p.Blend(x, y, _c[2], 0.3f * (1f - far / 0.45f) * edge);
                    float h = act.Count > 0 ? Field(x, z, act) : 0f, hx = h - hPrev;
                    hPrev = h;
                    if (h > 0.24f) p.Blend(x, y, h > 0.75f ? _c[5] : _c[4], Math.Min(0.95f, (h - 0.24f) * 2.2f) * edge);
                    else if (h < -0.4f) p.Blend(x, y, _c[0], Math.Min(0.85f, (-h - 0.4f) * 1.8f) * edge);
                    if (x < LAMP - 14f || x > LAMP + 14f) continue;
                    float lx = Math.Abs(x - LAMP - hx * 9f - (float)Math.Sin(y * 0.8f + ph * (float)Math.PI * 2f) * 1.4f);
                    float dashW = (1.5f + far * 4f) * (0.35f + 0.65f * (0.5f + 0.5f * (float)Math.Sin(Y * 1.73f + ph * (float)Math.PI * 2f * 3f + (float)Math.Sin(Y * 0.61f) * 3f)));
                    if (lx < dashW)
                    {
                        float k = (1f - lx / dashW) * edge;
                        p.Px(X, Y, k > 0.72f ? PxColor.White : k > 0.35f ? _c[6] : _c[5]);
                        p.Light(x, y, _c[5], 0.2f * k);
                    }
                }
            }
            for (int X = -82; X < 82; X++)
            {
                float x = X + 0.5f, y = -(float)Math.Sqrt(Math.Max(0f, 1f - (x / RX) * (x / RX))) * ry;
                p.Px(X, y + 0.5f, Math.Abs(x - LAMP) < 10f ? _c[6] : _c[3]);
            }
            foreach (var q in _drops) Crown(p, q, AgeOf(q.T0), true);
        }

        public void Draw(PxPainter p)
        {
            foreach (var q in _drops)
            {
                float a = AgeOf(q.T0), cy = q.Z * SY;
                float pre = Meta.Duration - a;
                if (pre < 0.14f && cy - pre * 520f - 10f > -48f)
                {
                    float y = cy - pre * 520f;
                    p.Line(q.X, y - 10, q.X, y - 4, _c[4]);
                    p.Line(q.X, y - 4, q.X, y, _c[6]);
                }
                if (a < 0.05f)
                {
                    p.Px(q.X, cy, PxColor.White);
                    p.Glow(q.X, cy - 2, 12f, _c[5], 0.5f * (1f - a / 0.05f));
                }
                Crown(p, q, a, false);
                if (a > 0.16f && a < 0.8f)
                {
                    for (int f = 0; f < 10; f += 2)
                    {
                        float ang = q.Spin + (f / 10f) * (float)Math.PI * 2f;
                        float tip = CrownH(0.16f, q.H) * (0.75f + 0.25f * PxMath.Rand(q.I, f, 7));
                        float r0 = CrownR(0.16f) + tip * 0.35f;
                        float v = 22f + 18f * PxMath.Rand(q.I, f, 8);
                        float vh = 40f + 30f * PxMath.Rand(q.I, f, 9);
                        float tt = a - 0.16f, hh = tip + vh * tt - 0.5f * G * tt * tt;
                        float bx = q.X + (float)Math.Cos(ang) * (r0 + v * tt);
                        float bz = q.Z + (float)Math.Sin(ang) * (r0 + v * tt), by = bz * SY;
                        if (hh > 0f)
                            PxWaterLib.Bead(p, bx, by - hh, (float)Math.Cos(ang) * v, -(vh - G * tt) + (float)Math.Sin(ang) * v * SY,
                                PxMath.Rand(q.I, f, 10) < 0.4f ? 2 : 1, _c);
                        else
                        {
                            float land = (vh + (float)Math.Sqrt(vh * vh + 2f * G * tip)) / G, since = tt - land;
                            if (since < 0.05f) p.Px(bx, by, PxColor.White);
                            if (since < 0.35f)
                                PxWaterLib.Ring(p, bx, by, 1f + since * 12f, SY, 1f - since / 0.35f, _c,
                                    new PxWaterLib.RingOpts { N = 1, Half = 1, Seed = q.I * 10 + f });
                        }
                    }
                }
                float jh = JetH(a, q.J);
                if (jh > 0.8f)
                {
                    p.Line(q.X, cy - 1, q.X, cy - jh, u => u > 0.6f ? PxColor.White : _c[6]);
                    p.Px(q.X + 1, cy - 1, _c[5]);
                    if (a < 0.41f) p.Circle(q.X, cy - jh - 0.5f, 1.2f, _c[6]);
                    p.Glow(q.X, cy - jh * 0.6f, 6f, _c[5], 0.3f);
                }
                float ba = a - 0.41f, bh = q.J + 1f + 24f * ba - 0.5f * G * ba * ba;
                if (ba > 0f && bh > 0f)
                {
                    p.Circle(q.X, cy - bh, 1.1f, _c[6]);
                    p.Px(q.X, cy - bh - 1, PxColor.White);
                }
            }
            foreach (var q in _drops)
            {
                float a = AgeOf(q.T0);
                if (a < 1.8f)
                    PxWaterLib.Ring(p, q.X, q.Z * SY, RingR(a), SY, 0.75f * RingK(a), _c,
                        new PxWaterLib.RingOpts { N = 1, Half = 1, Hot = a < 0.1f, Seed = q.I, Wob = 0.5f + a });
            }
            PxScifiLib.Cycle(_t, Meta.Duration, 16, _seed + 20, g => 0.5f, (age, life, r, i) =>
            {
                float x = r.Range(-80f, 80f), z = r.Range(-26f, 26f), y = z * SY, s = age - 0.1f;
                if (s < 0f)
                {
                    float yy = y - (0.1f - age) * 600f;
                    if (yy - 6f < -48f) return;
                    p.Line(x, yy - 6, x, yy, u => u > 0.6f ? _c[5] : _c[3]);
                }
                else if (s < 0.4f && (x / RX) * (x / RX) + (y / (RX * SY)) * (y / (RX * SY)) < 0.9f)
                {
                    if (s < 0.04f) p.Px(x, y, _c[6]);
                    PxWaterLib.Ring(p, x, y, 1f + s * 9f, SY, 0.8f * (1f - s / 0.4f), _c,
                        new PxWaterLib.RingOpts { N = 1, Half = 1, Seed = 40 });
                }
            });
            p.Glow(LAMP, -6, 30f, _c[4], 0.16f);
        }
    }
}
