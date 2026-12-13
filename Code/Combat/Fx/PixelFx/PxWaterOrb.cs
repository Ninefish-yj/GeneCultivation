using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 水球（上游 water/water-orb.js 的移植）：一颗水球漂浮晃动，内部环流旋绕，
    /// 下缘透出倒置水底，受光发亮，脚下聚光，滴水坠落实成响泡与环。100×108、原点 (50,100)、时长 3s 循环。
    /// 纯特效版本：无角色锚定层。球体（透光皮肤、内环流、倾斜轨道浮尘、脉动光）改编自 Sprite Fusion
    /// 开源能量球特效（MIT，© 2026 Hugo Duprez）。移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxWaterOrb : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("water-orb", "水球",
            100, 108, 50, 100, 3f, 30, "ground");

        private const float SY = 0.3f, G = 700f, DRIP = 1.5f, LET = 0.5f;

        private readonly uint[] _c;
        private readonly float _r;
        private readonly int _seed;
        private float _t;

        public PxWaterOrb() : this(null, 19, 2) { }

        public PxWaterOrb(uint[] palette, float radius, int seed)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _r = radius;
            _seed = seed;
        }

        private float[] Center(float ph) => new[] { 0f, -52f + (float)Math.Sin(ph * (float)Math.PI * 2f) * 2f };

        private float Skin(float a, float ph)
        {
            float q = (_t % DRIP) / DRIP;
            float sag = Math.Max(0f, (float)Math.Pow(Math.Max(0f, (float)Math.Sin(a)), 6f))
                * 2.2f * PxMath.Smooth(0.1f, LET, q) * (q < LET ? 1f : 0f);
            return _r + (float)Math.Sin(a * 3f + ph * (float)Math.PI * 2f * 2f) * 0.6f
                + (float)Math.Sin(a * 5f - ph * (float)Math.PI * 2f * 3f) * 0.35f + sag;
        }

        private void Motes(float ph, Action<float, float, float, int> fn)
        {
            for (int i = 0; i < 7; i++)
            {
                float a = (i / 7f) * (float)Math.PI * 2f + ph * (float)Math.PI * 2f * (i % 2 != 0 ? 1 : -1);
                float rr = _r + 5f + (i % 3) * 3f, tilt = (i - 3) * 0.22f;
                float x = (float)Math.Cos(a) * rr, z = (float)Math.Sin(a);
                fn(x * (float)Math.Cos(tilt), x * (float)Math.Sin(tilt) + z * rr * 0.28f, z, i);
            }
        }

        /// <summary>上游 p.arc 的内联移植：沿半径 r 的环带，u 沿弧长、v 沿带宽取色。</summary>
        private void Arc(PxPainter p, float cx, float cy, float r, float w, float a0, float a1,
            Func<float, float, uint> fn)
        {
            p.Shade(cx - r, cy - r, cx + r, cy + r, (x, y, o) =>
            {
                float dx = x - cx, dy = y - cy, d = (float)Math.Sqrt(dx * dx + dy * dy);
                if (d > r) return;
                float ang = (float)Math.Atan2(dy, dx) - a0;
                ang -= (float)Math.Floor(ang / (float)Math.PI * 2f) * (float)Math.PI * 2f;
                if (ang > a1 - a0) return;
                float u = ang / (a1 - a0), ww = w;
                if (ww <= 0f || d < r - ww) return;
                float v = (d - (r - ww)) / ww;
                o.C = fn(u, v);
            });
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float ph = _t / Meta.Duration;
            var cc = Center(ph);
            float cx = cc[0], cy = cc[1];
            p.Glow(cx, 0, 22f, _c[5], 0.32f);
            p.Shade(cx - 9f, -2f, cx + 9f, 2f, (x, y, o) =>
            {
                float d = (x - cx) * (x - cx) / 64f + (y * 2.5f) * (y * 2.5f) / 9f;
                if (d > 1f) return;
                o.C = d < 0.25f ? PxColor.White : d < 0.6f ? _c[6] : _c[5];
                o.A = 1.2f - d;
            });
            Motes(ph, (mx, my, z, i) => { if (z < 0f) p.Px(cx + mx, cy + my, _c[4]); });
            p.Glow(cx, cy, _r * 3.2f, _c[4], 0.3f + 0.05f * (float)Math.Sin(ph * (float)Math.PI * 2f * 2f));
        }

        public void Draw(PxPainter p)
        {
            float ph = _t / Meta.Duration;
            var cc = Center(ph);
            float cx = cc[0], cy = cc[1], T = ph * (float)Math.PI * 2f;

            p.Shade(cx - _r - 4f, cy - _r - 4f, cx + _r + 4f, cy + _r + 6f, (x, y, o) =>
            {
                float dx = x - cx, dy = y - cy, d = (float)Math.Sqrt(dx * dx + dy * dy), a = (float)Math.Atan2(dy, dx);
                float r = Skin(a, ph);
                if (d > r) return;
                float q = d / r, lit = (-dx - dy) / (float)Math.Sqrt(2f) / Math.Max(0.5f, d);
                if (q > 0.9f) { o.C = lit > 0.35f ? PxColor.White : lit > -0.2f ? _c[5] : _c[3]; return; }
                float gather = Math.Max(0f, (dx + dy) / (float)Math.Sqrt(2f) / r) * q;
                p.Blend(x, y, gather > 0.45f ? _c[4] : gather > 0.25f ? _c[3] : q > 0.7f ? _c[2] : _c[1],
                    gather > 0.25f ? 0.7f : 0.35f + 0.3f * q);
            });

            for (int k = 0; k < 3; k++)
            {
                float rr = _r * (0.38f + 0.2f * k), tilt = -0.5f + k * 0.35f, spin = T * (k % 2 != 0 ? -2 : 3) + k * 2f;
                for (float s = 0f; s < 1f; s += 0.012f)
                {
                    float a = spin + s * (float)Math.PI * 2f, x = (float)Math.Cos(a) * rr, z = (float)Math.Sin(a);
                    float y = x * (float)Math.Sin(tilt) * 0.6f + z * rr * 0.62f;
                    float dash = (s * 3f + k * 0.3f) % 1f;
                    if (dash > 0.62f) continue;
                    p.Px(cx + x * (float)Math.Cos(tilt), cy + y,
                        z > 0f ? (dash < 0.1f ? PxColor.White : dash < 0.4f ? _c[6] : _c[5]) : _c[3]);
                }
            }

            PxScifiLib.Cycle(_t, Meta.Duration, 8, _seed, g => g.Range(1f, 1.8f), (age, life, r, i) =>
            {
                float k = age / life;
                float x = r.Range(-0.5f, 0.5f) * _r + (float)Math.Sin(age * 4f + r.Range(0f, (float)Math.PI * 2f)) * 1.5f;
                float y = _r * 0.6f - k * _r * 1.2f;
                if (Math.Sqrt(x * x + y * y) > _r * 0.8f) return;
                p.Px(cx + x, cy + y, k < 0.8f ? _c[6] : PxColor.White);
                if (r.Next() < 0.35f) p.Px(cx + x + 1f, cy + y, _c[5]);
            });

            Arc(p, cx, cy, _r * 0.74f, 1.8f, (float)Math.PI * 1.12f, (float)Math.PI * 1.4f,
                (u, v) => u > 0.25f && u < 0.75f && v > 0.4f ? PxColor.White : _c[6]);
            p.Px(cx - _r * 0.45f, cy - _r * 0.62f, PxColor.White);
            p.Px(cx + _r * 0.48f, cy + _r * 0.5f, _c[6]);
            p.Px(cx + _r * 0.48f + 1f, cy + _r * 0.5f, _c[5]);

            Motes(ph, (mx, my, z, i) =>
            {
                if (z >= 0f)
                {
                    p.Px(cx + mx, cy + my, PxColor.White);
                    p.Px(cx + mx - (i % 2 != 0 ? -1 : 1), cy + my, _c[5]);
                    p.Glow(cx + mx, cy + my, 4f, _c[5], 0.35f);
                }
            });

            float dt = (_t % DRIP) / DRIP, fall = (_t % DRIP) - DRIP * LET, y0 = cy + _r + 3f;
            float land = (float)Math.Sqrt(2f * -y0 / G);
            if (fall < 0f && dt > 0.2f)
            {
                float s = PxMath.Smooth(0.2f, LET, dt);
                p.Circle(cx, cy + _r + 1f + s * 1.5f, 0.8f + s * 1.2f, _c[5]);
                p.Px(cx - 0.5f, cy + _r + s * 1.5f, _c[6]);
            }
            else if (fall >= 0f && fall < land)
                PxWaterLib.Bead(p, cx, y0 + 0.5f * G * fall * fall, 0f, G * fall, 2, _c);
            else if (fall >= land)
            {
                float since = fall - land;
                if (since < 0.08f) p.Px(cx, 0, PxColor.White);
                PxWaterLib.Ring(p, cx, 0, 1.5f + since * 18f, SY, 1.1f * (1f - since / 0.4f), _c,
                    new PxWaterLib.RingOpts { N = 1, Half = 1, Seed = 3, Hot = since < 0.05f });
            }

            float fx = cx + _r * 0.36f, fy = cy + _r * 0.4f, pulse = 0.8f + 0.2f * (float)Math.Sin(T * 4f);
            p.Circle(fx, fy, 1.6f, _c[6]);
            p.Px(fx, fy, PxColor.White);
            p.Glow(fx, fy, 9f, _c[5], 0.45f * pulse);
            p.Glow(cx, cy, _r * 1.4f, _c[5], 0.22f);
            p.Glow(cx - _r * 0.4f, cy - _r * 0.5f, 6f, PxColor.White, 0.25f);
        }
    }
}
