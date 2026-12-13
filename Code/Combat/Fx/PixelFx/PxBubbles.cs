using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 气泡（上游 water/bubbles.js 的移植）：气泡从卵石泉口三股上涌，越升越大、左右摆动，
    /// 穿光柱时发亮，拱到水面鼓泡爆开。104×112、原点 (52,104)、时长 4s 循环。
    /// 纯特效版本：无角色锚定层。气泡明暗与水面线改编自 Sprite Fusion 开源气泡（MIT，© 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxBubbles : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("bubbles", "气泡",
            104, 112, 52, 104, 4f, 30, "ground");

        private const float TOP = -92f, HALF = 48f;

        private readonly uint[] _c;
        private readonly uint[] _st;
        private readonly int _seed;
        private float _t;

        public PxBubbles() : this(null, 4) { }

        public PxBubbles(uint[] palette, int seed)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _st = PxWaterLib.RockRamp();
            _seed = seed;
        }

        private float SurfaceY(float x, float ph)
        {
            return TOP + (float)Math.Sin(x * 0.13f + ph * (float)Math.PI * 2f) * 1.1f
                + (float)Math.Sin(x * 0.051f - ph * (float)Math.PI * 2f) * 1.3f;
        }

        private float Shaft(float x, float y, float ph)
        {
            float u = x + (y - TOP) * 0.32f;
            float s = (float)Math.Sin(u * 0.16f + ph * (float)Math.PI * 2f) * 0.6f
                + (float)Math.Sin(u * 0.07f - ph * (float)Math.PI * 2f + 1f) * 0.4f;
            return Math.Max(0f, s - 0.35f) / 0.65f;
        }

        private void Bubble(PxPainter p, float x, float y, float r, float q, float lit)
        {
            if (r < 0.9f) { p.Px(x, y, lit > 0.3f ? PxColor.White : r < 0.7f ? _c[5] : _c[6]); return; }
            if (r < 1.5f)
            {
                int X = (int)Math.Floor(x), Y = (int)Math.Floor(y);
                p.Px(X, Y, PxColor.White);
                p.Px(X + 1, Y, _c[6]);
                p.Px(X, Y + 1, _c[5]);
                p.Px(X + 1, Y + 1, _c[4]);
                p.Glow(x + 0.5f, y + 0.5f, 3f, _c[5], 0.12f + 0.2f * lit);
                return;
            }
            float rx = r * (1f + q), ry = r * (1f - q);
            p.Shade(x - rx - 1f, y - ry - 1f, x + rx + 1f, y + ry + 1f, (px, py, o) =>
            {
                float dx = (px - x) / rx, dy = (py - y) / ry;
                float d = (float)Math.Sqrt(dx * dx + dy * dy) * r;
                if (d > r + 0.5f) return;
                float l = (-dx - dy) / (float)Math.Sqrt(2f) / Math.Max(0.01f, d / r);
                if (d > r - 0.6f) o.C = l > 0.45f ? _c[6] : l < -0.55f ? _c[3] : _c[4];
                else p.Blend(px, py, _c[5], 0.16f + 0.2f * lit);
            });
            p.Px((float)Math.Round(x - rx * 0.45f), (float)Math.Round(y - ry * 0.45f), PxColor.White);
            if (r >= 2.5f) p.Px((float)Math.Round(x - rx * 0.45f) + 1, (float)Math.Round(y - ry * 0.45f), _c[6]);
            if (r >= 2f) p.Px((float)Math.Round(x + rx * 0.5f), (float)Math.Round(y + ry * 0.5f), _c[6]);
            p.Glow(x, y, r * 2.4f + 2f, _c[5], 0.12f + 0.3f * lit);
        }

        private struct B
        {
            public float X, Y, R, Q, Vy;
            public int I;
        }

        private void Each(Action<B> fn)
        {
            int[] mouths = { -5, 1, 6 };
            PxScifiLib.Cycle(_t, Meta.Duration, 46, _seed, g => g.Range(2.2f, 3.4f), (age, life, r, i) =>
            {
                int m = mouths[i % 3];
                float r0 = r.Next() < 0.7f ? r.Range(0.5f, 1.4f) : r.Range(1.6f, 2.6f);
                float vy = 30f + 9f * r0 + r.Range(-4f, 4f);
                float wf = r.Range(3f, 6f), wa = 0.8f + r0 * 1.2f, ph0 = r.Range(0f, (float)Math.PI * 2f);
                float drift = r.Range(-4f, 4f);
                float y = -2f - vy * age, k = PxMath.Clamp(-y / -TOP);
                float x = m + drift * k + (float)Math.Sin(age * wf + ph0) * wa * k;
                float rr = r0 * (1f + 0.45f * k);
                float q = 0.12f * (float)Math.Sin(age * wf * 2f + ph0) * Math.Min(1f, r0 / 2f);
                fn(new B { X = x, Y = y, R = rr, Q = q, Vy = vy, I = i });
            });
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float ph = _t / Meta.Duration;
            for (int Y = (int)TOP - 2; Y < 0; Y++)
            {
                float y = Y + 0.5f;
                for (int X = (int)-HALF; X < HALF; X++)
                {
                    float x = X + 0.5f, sy = SurfaceY(x, ph);
                    if (y < sy) continue;
                    float e = 1f - PxMath.Smooth(HALF - 14f, HALF, Math.Abs(x));
                    float depth = (y - TOP) / -TOP;
                    p.Blend(x, y, _c[1], (0.22f + 0.22f * depth) * e);
                    float s = Shaft(x, y, ph) * (1f - depth * 0.7f) * e;
                    if (s > 0.05f) p.Light(x, y, _c[4], 0.2f * s);
                }
            }
            for (int X = (int)-HALF; X < HALF; X++)
            {
                float x = X + 0.5f, e = 1f - PxMath.Smooth(HALF - 14f, HALF, Math.Abs(x)), s = Shaft(x, -2f, ph);
                float c = Math.Max(0f, 1f - Math.Abs((float)Math.Sin(x * 0.42f + (float)Math.Sin(x * 0.11f + ph * (float)Math.PI * 2f) * 2.2f)) * 2.4f);
                if (s * c * e > 0.05f)
                {
                    p.Light(x, -1, _c[5], 0.5f * s * c * e);
                    p.Light(x, -2, _c[4], 0.25f * s * c * e);
                    p.Light(x, 0, _c[4], 0.3f * s * c * e);
                }
            }
            var pebbles = new (float X, float Y, float R)[]
            {
                (-9f, -1.5f, 2.4f), (-4f, -1f, 1.8f), (3.5f, -1.2f, 2.2f),
                (9f, -1.4f, 2.6f), (0f, -0.6f, 1.4f), (-12.5f, -0.8f, 1.6f)
            };
            foreach (var (x, y, rr) in pebbles)
            {
                p.Shade(x - rr - 1f, y - rr - 1f, x + rr + 1f, y + rr + 1f, (px, py, o) =>
                {
                    float dx = px - x, dy = py - y, d = (float)Math.Sqrt(dx * dx * 1.1f * 1.1f + dy * dy);
                    if (d > rr + 0.7f || py > 0f) return;
                    o.C = d > rr ? _st[0] : dx + dy < -rr * 0.6f ? _st[5] : dx + dy < rr * 0.3f ? _st[3] : _st[2];
                });
            }
            foreach (int m in new[] { -5, 1, 6 }) p.Px(m, -1, _st[0]);
        }

        public void Draw(PxPainter p)
        {
            float ph = _t / Meta.Duration;
            PxScifiLib.Cycle(_t, Meta.Duration, 26, _seed + 7, g => Meta.Duration, (age, life, r, i) =>
            {
                float x = r.Range(-HALF + 6f, HALF - 6f) + (float)Math.Sin((age / Meta.Duration) * (float)Math.PI * 2f + r.Range(0f, (float)Math.PI * 2f)) * 3f;
                float y = TOP + 6f + ((r.Range(0f, 86f) + age * 4f) % 86f);
                float s = Shaft(x, y, ph);
                float tw = (float)Math.Sin((age / Meta.Duration) * (float)Math.PI * 2f * 3f + r.Range(0f, (float)Math.PI * 2f));
                if (tw < -0.3f && s < 0.2f) return;
                p.Px(x, y, s > 0.4f ? PxColor.White : tw > 0.6f ? _c[5] : _c[4]);
                if (s > 0.4f) p.Glow(x, y, 3f, _c[5], 0.25f * s);
            });

            Each(b =>
            {
                float sy = SurfaceY(b.X, ph);
                if (b.Y > sy + b.R)
                {
                    Bubble(p, b.X, b.Y, b.R, b.Q, Shaft(b.X, b.Y, ph));
                }
                else
                {
                    float since = (sy + b.R - b.Y) / b.Vy;
                    if (since < 0.12f && b.R >= 1.4f)
                    {
                        for (float a = (float)Math.PI; a <= (float)Math.PI * 2f + 0.01f; a += 0.4f / b.R)
                            p.Px(b.X + (float)Math.Cos(a) * b.R, sy + (float)Math.Sin(a) * b.R * 0.9f, _c[6]);
                        p.Px(b.X - b.R * 0.4f, sy - b.R * 0.6f, PxColor.White);
                    }
                    else if (since < (b.R >= 1.4f ? 0.32f : 0.2f))
                    {
                        float k = PxMath.Clamp((since - (b.R >= 1.4f ? 0.12f : 0f)) / 0.2f);
                        float w = Math.Max(1f, b.R + 1f + k * 4f);
                        for (float a = 0f; a < (float)Math.PI; a += 0.5f / w)
                            if ((float)Math.Sin(a) > 0.15f)
                                p.Dot(b.X + (float)Math.Cos(a) * w, sy + (float)Math.Sin(a) * w * 0.3f,
                                    k < 0.4f ? PxColor.White : _c[5], 1.2f - k);
                        if (b.R >= 1.4f && k < 0.6f)
                        {
                            p.Px(b.X - 2, sy - 2 - k * 4, _c[6]);
                            p.Px(b.X + 2, sy - 3 - k * 5, _c[6]);
                        }
                    }
                }
            });

            for (int X = (int)-HALF; X < HALF; X++)
            {
                float x = X + 0.5f, y = SurfaceY(x, ph), e = 1f - PxMath.Smooth(HALF - 12f, HALF, Math.Abs(x));
                bool glint = (float)Math.Sin(x * 0.37f - ph * (float)Math.PI * 2f * 3f) * (float)Math.Sin(x * 0.13f + ph * (float)Math.PI * 2f) > 0.55f;
                p.Dot(X, y, glint ? PxColor.White : _c[5], e * 1.3f);
                p.Dot(X, y + 1, _c[3], e * 1.3f);
                if ((X & 3) == 0) p.Glow(x, y + 1, 7f, _c[5], (glint ? 0.22f : 0.1f) * e);
            }
        }
    }
}
