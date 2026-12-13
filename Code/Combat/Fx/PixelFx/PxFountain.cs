using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 喷泉（上游 water/fountain.js 的移植）：石质盆沿，水柱从盆口升起散成玻璃质弧流，碎裂成珠
    /// 落回水面，溅起环与小冠。120×104、原点 (60,96)、时长 2s 循环。
    /// 纯特效版本：无角色锚定层。盆内焦散光（双正弦网交于零点）改编自 Sprite Fusion 开源气泡（MIT，© 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxFountain : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("fountain", "喷泉",
            120, 104, 60, 96, 2f, 30, "ground");

        private const float SY = 0.34f, G = 600f, RIM = 10f, RX = 36f, IN = 29.5f, JET = 54f, ARCS = 12;
        private static readonly float BY = -RX * SY;
        private const float LEVEL = RIM - 1.2f;

        private readonly uint[] _c;
        private readonly uint[] _st;
        private readonly int _seed;
        private float _t;

        public PxFountain() : this(null, 3) { }

        public PxFountain(uint[] palette, int seed)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _st = PxWaterLib.RockRamp();
            _seed = seed;
        }

        private sealed class Arc
        {
            public float A, VR, VH, TL, CA, SA;
        }

        private List<Arc> Arcs()
        {
            var q = new List<Arc>();
            for (int i = 0; i < ARCS; i++)
            {
                float a = ((i + 0.5f) / ARCS) * (float)Math.PI * 2f + PxMath.Rand(i, _seed) * 0.25f;
                float vr = 38f + 14f * PxMath.Rand(i, _seed + 1);
                float vh = 30f + 26f * PxMath.Rand(i, _seed + 2);
                float tl = (vh + (float)Math.Sqrt(vh * vh + 2f * G * (JET - LEVEL))) / G;
                q.Add(new Arc { A = a, VR = vr, VH = vh, TL = tl, CA = (float)Math.Cos(a), SA = (float)Math.Sin(a) });
            }
            return q;
        }

        private (float X, float Y, float H) Along(Arc q, float tau)
        {
            float r = q.VR * tau, h = JET + q.VH * tau - 0.5f * G * tau * tau;
            return (q.CA * r, BY + q.SA * r * SY - h, h);
        }

        private bool InEll(float x, float y, float rx, float cy)
        {
            return (x / rx) * (x / rx) + ((y - cy) / (rx * SY)) * ((y - cy) / (rx * SY)) <= 1f;
        }

        private void Basin(PxPainter p, int half)
        {
            float cy = BY - RIM, ry = RX * SY;
            p.Shade(-RX - 1f, cy - ry - 1f, RX + 1f, 1f, (x, y, o) =>
            {
                if (InEll(x, y, RX, cy))
                {
                    if (InEll(x, y, IN, cy)) return;
                    bool near = y > cy;
                    if (near != (half > 0)) return;
                    bool outer = !InEll(x, y - 1, RX, cy) || !InEll(x, y + 1, RX, cy) || !InEll(x - 1, y, RX, cy) || !InEll(x + 1, y, RX, cy);
                    bool inner = InEll(x, y - 1, IN, cy) || InEll(x, y + 1, IN, cy) || InEll(x - 1, y, IN, cy) || InEll(x + 1, y, IN, cy);
                    float a = (float)Math.Atan2((y - cy) / ry, x / RX);
                    float lit = -(float)Math.Cos(a) * 0.65f - (float)Math.Sin(a) * 0.45f;
                    o.C = outer ? _st[0] : inner ? (y < cy ? _st[2] : _st[1]) : lit > 0.4f ? _st[5] : lit > -0.05f ? _st[4] : lit > -0.45f ? _st[3] : _st[2];
                    return;
                }
                if (half < 0 || Math.Abs(x) >= RX) return;
                float dx = x / RX, top = cy + (float)Math.Sqrt(Math.Max(0f, 1f - dx * dx)) * ry, baseY = top + RIM;
                if (y < top || y > baseY) return;
                float u = (float)Math.Asin(PxMath.Clamp(dx)) * RX * 0.62f;
                float row = y - top, course = row > RIM * 0.5f ? 1f : 0f;
                float joint = (((((u + 40f + course * 4.5f) / 9f) % 1f) + 1f) % 1f) < 0.1f ? 1f : 0f;
                o.C = y > baseY - 1f || Math.Abs(x) > RX - 1f || row < 1f ? _st[0]
                    : joint > 0f || Math.Abs(row - RIM * 0.5f) < 0.5f ? _st[1]
                    : dx < -0.4f ? _st[4] : dx < 0.3f ? _st[3] : _st[2];
                if (row >= 1f && row < 2f && joint == 0f) o.C = dx < 0 ? _st[2] : _st[1];
            });
        }

        private void Pool(PxPainter p, float ph)
        {
            float rx = IN, ry = rx * SY, cy = BY - LEVEL, T = ph * (float)Math.PI * 2f;
            for (int Y = (int)Math.Ceiling(cy - ry); Y < cy + ry; Y++)
            {
                float y = Y + 0.5f;
                for (int X = (int)-Math.Ceiling(rx); X < rx; X++)
                {
                    float x = X + 0.5f, dx = x / rx, dy = (y - cy) / ry, d = dx * dx + dy * dy;
                    if (d > 1f) continue;
                    p.Blend(x, y, dy < -0.55f ? _c[3] : _c[1], dy < -0.55f ? 0.8f : 0.85f);
                    float u = x * 0.25f + 1.6f * (float)Math.Sin(y * 0.6f + T);
                    float w = y * 0.7f + 1.6f * (float)Math.Sin(x * 0.14f - T * 2f);
                    float f = Math.Max(0f, 1f - Math.Abs((float)Math.Sin(u) + (float)Math.Sin(w)) * 2.6f) * (1f - d);
                    if (f > 0.35f) p.Light(x, y, _c[5], 0.3f * f);
                }
            }
        }

        private void ArcDraw(PxPainter p, Arc q, float ph, bool back)
        {
            float[] prev = null;
            for (float tau = 0f; tau <= q.TL; tau += 0.012f)
            {
                var (x, y, _) = Along(q, tau);
                float u = tau / q.TL;
                if (prev != null && u < 0.66f)
                    p.Line(prev[0], prev[1], x, y,
                        back ? (u < 0.25f ? _c[5] : _c[4]) : u < 0.2f ? PxColor.White : u < 0.45f ? _c[6] : _c[5]);
                prev = new[] { x, y };
            }
            uint[] backC = { _c[0], _c[1], _c[2], _c[2], _c[3], _c[4], _c[5], _c[5] };
            for (int k = 0; k < 6; k++)
            {
                float u = ((ph * 2f + k / 6f) % 1f) * 0.42f + 0.58f, tau = u * q.TL;
                var (x, y, _) = Along(q, tau);
                float vy = (q.VH - G * tau) * -1f + q.SA * q.VR * SY;
                PxWaterLib.Bead(p, x, y, q.CA * q.VR, vy, back ? 1 : k % 3 == 0 ? 2 : 1, back ? backC : _c);
            }
            float g = ((ph * 4f + q.A) % 1f) * 0.6f;
            var (gx, gy, _) = Along(q, g * q.TL);
            p.Px(gx, gy, PxColor.White);
            if (!back) p.Glow(gx, gy, 3f, _c[5], 0.3f);
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float ph = _t / Meta.Duration;
            Basin(p, -1);
            Pool(p, ph);
            foreach (var q in Arcs()) if (q.SA < 0f) ArcDraw(p, q, ph, true);
        }

        public void Draw(PxPainter p)
        {
            float ph = _t / Meta.Duration, T = ph * (float)Math.PI * 2f;
            var Q = Arcs();
            p.Shade(-3.5f, BY - 16f, 3.5f, BY - LEVEL + 0.5f, (x, y, o) =>
            {
                float w = y < BY - 14f ? 3.4f : 2.2f;
                if (Math.Abs(x) > w) return;
                o.C = Math.Abs(x) > w - 0.8f || y < BY - 15.5f ? _st[0] : x < -0.6f ? _st[4] : x < 0.8f ? _st[3] : _st[2];
            });
            p.Shade(-3f, BY - JET - 1f, 3f, BY - 16f, (x, y, o) =>
            {
                float v = (BY - 16f - y) / (JET - 16f);
                float sway = (float)Math.Sin(T * 2f + v * 5f) * 0.5f * v;
                float w = 1.3f + 0.5f * v + 0.3f * (float)Math.Sin(T * 3f + y * 0.4f);
                float q = (x - sway) / w;
                if (Math.Abs(q) > 1f) return;
                float n = PxScifiLib.TileNoise(x * 0.9f, y * 0.15f + ph * 16f, 0, 16, _seed);
                o.C = q < -0.4f ? _c[6] : q < 0.35f ? (n > -0.3f ? PxColor.White : _c[6]) : _c[5];
            });
            p.Circle(0, BY - JET - 1, 2.4f, _c[6]);
            p.Circle(-0.4f, BY - JET - 1.5f, 1.4f, PxColor.White);
            p.Glow(0, BY - JET, 22f, _c[5], 0.46f + 0.06f * (float)Math.Sin(T * 4f));
            p.Glow(0, BY - JET - 1, 8f, PxColor.White, 0.3f);

            PxScifiLib.Cycle(_t, Meta.Duration, 10, _seed + 30, g => g.Range(0.2f, 0.35f), (age, life, r, i) =>
            {
                Arc q = Q[(int)Math.Floor(r.Next() * ARCS)];
                var (x, y, _) = Along(q, r.Range(0.1f, 0.7f) * q.TL);
                float k = (float)Math.Sin((Math.PI * age) / life);
                if (q.SA < -0.3f) return;
                p.Px(x, y, PxColor.White);
                if (k > 0.6f)
                    foreach (var off in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                        p.Px(x + off.Item1, y + off.Item2, _c[6]);
                p.Glow(x, y, 5f, _c[5], 0.4f * k);
            });

            for (int i = 0; i < 4; i++)
                p.Px((float)Math.Sin(T * 3f + i * 1.7f) * 2.5f, BY - 16f - (i % 2), i % 2 != 0 ? _c[6] : PxColor.White);

            foreach (var q in Q) if (q.SA >= 0f) ArcDraw(p, q, ph, false);

            for (int i = 0; i < Q.Count; i++)
            {
                Arc q = Q[i];
                float f = (ph * 2f + PxMath.Rand(i, _seed + 9)) % 1f;
                var (x, y, _) = Along(q, q.TL);
                PxWaterLib.Ring(p, x, y, 2f + f * 8f, SY, 0.8f * (float)Math.Pow(1f - f, 1.3f), _c,
                    new PxWaterLib.RingOpts { N = 1, Half = 1, Seed = i });
                float g = (ph * 6f + PxMath.Rand(i, _seed + 10)) % 1f;
                if (g < 0.15f) p.Px(x, y - 1, PxColor.White);
                if (g < 0.3f && q.SA > -0.2f)
                    p.Line(x, y - 1, x + (PxMath.Rand(i, _seed + 11) - 0.5f) * 2f, y - 1f - 3f * (1f - g / 0.3f), _c[6]);
                p.Glow(x, y, 6f, _c[5], 0.18f * (1f - g));
            }
            Basin(p, 1);

            PxScifiLib.Cycle(_t, Meta.Duration, 16, _seed + 20, g => g.Range(0.8f, 1.4f), (age, life, r, i) =>
            {
                float k = age / life, a = r.Range(0f, (float)Math.PI * 2f), rr = r.Range(4f, 20f) + k * 6f;
                float x = (float)Math.Cos(a) * rr, y = BY - JET + r.Range(-4f, 16f) + k * 10f;
                if (k > 0.75f && r.Next() < (k - 0.75f) * 4f) return;
                p.Px(x, y, r.Next() < 0.4f ? PxColor.White : _c[6]);
            });

            p.GlowLine(0, BY - 16f, 0, BY - JET, 10f, _c[5], 0.18f);
            p.Glow(0, BY - LEVEL - 2, 46f, _c[4], 0.26f + 0.03f * (float)Math.Sin(T * 2f));
            p.Glow(0, BY - LEVEL - 20, 30f, _c[5], 0.12f);
        }
    }
}
