using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 毒潭（上游 nature/toxic-puddle.js 的移植）：黑色焦油被内部黄绿色脉络与亮边点燃，油光漂移；泡泡隆起、拉薄、爆开成涟漪并溅出焦油，蒸气成丝带上升飘散。
    /// 176×100、原点 (88, 86)、时长 4s 循环。
    /// 差异：上游依赖角色骨骼姿势与命中定格（act 层），此为无 actor 的纯特效版本。
    /// 焦油气泡改编自 Sprite Fusion 的开源毒液潭（MIT，© 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxToxicPuddle : IPxEffect, IPxDomainFieldEffect
    {
        /// <summary>泥潭水平半宽（px，构造参数 width）：按格拟合以本值为准。</summary>
        public float DiskRadiusPx { get { return _w; } }

        public static readonly PxEffectMeta Meta = new PxEffectMeta("toxic-puddle", "毒潭",
            176, 100, 88, 86, 4f, 30, "ground");

        private readonly uint[] _c, _sh;
        private readonly float _w;
        private float _t;

        public PxToxicPuddle() : this(null, null, 42f, 2) { }

        public PxToxicPuddle(uint[] palette, uint[] sheen, float width, int seed)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#06070a"), PxColor.Hex("#0c100c"), PxColor.Hex("#141a10"), PxColor.Hex("#1e2814"),
                PxColor.Hex("#2e3c18"), PxColor.Hex("#5a7a1c"), PxColor.Hex("#a6d42a"), PxColor.Hex("#ecff86")
            }, 8);
            _sh = PxColor.Fit(sheen ?? new[]
            {
                PxColor.Hex("#2a1648"), PxColor.Hex("#5a2e8e"), PxColor.Hex("#1e7a86"), PxColor.Hex("#6adccc")
            }, 4);
            _w = width;
            _ = seed;
        }

        private float Surf(float x, float W)
        {
            float d = Math.Min(1f, Math.Abs(x) / W), ph = (PxMath.TAU * _t) / Meta.Duration;
            float lens = (float)Math.Sqrt(1f - d * d) * 6.6f + (d > 0.8f ? 1.6f * PxMath.Smooth(0.8f, 0.9f, d) : 0f);
            float swell = (float)Math.Pow(Math.Max(0f, Math.Sin(x * 0.09f - ph)), 6f) * 1.2f
                + (float)Math.Pow(Math.Max(0f, Math.Sin(x * 0.06f + ph * 2f + 1f)), 8f) * 0.9f;
            return -(float)Math.Round(lens + swell * (1f - d));
        }

        private void Cycle(int count, int seed, Func<PxMath.Rng, float> len, Action<float, float, PxMath.Rng> cb)
        {
            for (int i = 0; i < count; i++)
            {
                var R = new PxMath.Rng(seed + i * 131);
                float L = len(R);
                float ph = PxMath.Fract((_t / Meta.Duration) * count + i / (float)count);
                cb(ph * L, L, R);
            }
        }

        private void Pool(PxPainter p, int seed)
        {
            float ph = _t / Meta.Duration;
            for (int x = (int)Math.Floor(-_w - 1); x <= (int)Math.Ceiling(_w + 1); x++)
            {
                float d = Math.Abs(x + 0.5f) / _w;
                if (d > 1.03f) continue;
                int top = (int)Surf(x + 0.5f, _w);
                float oil = 0.6f * PxNatureLib.TileNoise(x * 0.08f, ph * 4f, seed)
                    + 0.6f * PxNatureLib.TileNoise(x * 0.11f - ph * 4f, 1f, seed + 1);
                float hue = PxNatureLib.TileNoise(x * 0.05f, ph * 2f + 7f, seed + 3);
                for (int y = top; y <= 2; y++)
                {
                    if ((y == 2 && d > 0.75f) || (y == 1 && d > 0.9f)) continue;
                    uint cc;
                    if (d > 0.93f && y <= 0) cc = y == top ? _c[7] : _c[6];
                    else if (y == top)
                    {
                        bool gl = Math.Abs(((x * 0.07f - ph * 3f) % 1f + 1f) % 1f - 0.5f) < 0.012f || PxMath.Rand(x, (int)Math.Floor(_t * 10f)) < 0.015f;
                        cc = gl ? PxColor.White : oil > 0.55f ? (hue > 0 ? _sh[3] : _sh[2]) : oil > 0.15f ? (hue > 0 ? _sh[1] : _c[5]) : _c[5];
                        if (gl) p.Light(x, y, _c[7], 0.5f);
                    }
                    else if (y == top + 1) cc = oil > 0.4f ? _sh[0] : _c[3];
                    else if (y >= 1) cc = _c[0];
                    else
                    {
                        float pulse = 0.5f + 0.5f * (float)Math.Sin((PxMath.TAU * _t) / Meta.Duration + x * 0.03f);
                        float v = Math.Abs(PxNatureLib.TileNoise(x * 0.09f, y * 0.75f + ph * 4f, seed + 7)
                            + 0.2f * (float)Math.Sin((PxMath.TAU * _t * 2f) / Meta.Duration + x * 0.15f));
                        float w = 0.6f + 0.6f * pulse;
                        cc = v < 0.035f * w ? _c[7] : v < 0.08f * w ? _c[6] : v < 0.14f * w ? _c[4] : _c[1];
                        if (v < 0.08f * w) p.Light(x, y, _c[6], 0.25f + 0.3f * pulse);
                    }
                    p.Px(x, y, cc);
                }
                if (d > 0.9f && d <= 1.03f) p.Px(x, top - 1, _c[1]);
            }
            foreach (var s in new[] { -1f, 1f })
                for (int k = 1; k <= 6; k++) p.Dot(s * (_w + k), 0f, k < 3 ? _c[6] : _c[5], 1f - k / 7f);
        }

        private void Ribbon(PxPainter p, float x0, float y0, float age, float life, PxMath.Rng R, float k)
        {
            float u = age / life, len = R.Range(16f, 26f), rise = R.Range(9f, 14f), amp = R.Range(2f, 4.5f);
            float w = R.Range(0.18f, 0.3f), ph = R.Range(0f, PxMath.TAU);
            float head = rise * age, tail = Math.Max(0f, head - len), fray = PxMath.Smooth(0.35f, 0.85f, u);
            float fade = PxMath.Smooth(0f, 0.12f, u) * (1f - PxMath.Smooth(0.5f, 1f, u)) * k;
            if (fade < 0.02f) return;
            uint GREY = PxColor.Hex("#b4b8ae");
            int n = fray > 0.05f ? 3 : 1;
            for (float h = tail; h <= head; h += 0.5f)
            {
                float s = (h - tail) / Math.Max(1f, head - tail);
                float cx = x0 + amp * (float)Math.Sin(h * w + ph + age * 1.6f) * (0.3f + s);
                float y = y0 - h, a = fade * (float)Math.Sin(PxMath.PI * s) * 0.45f;
                float lit = Math.Max(0f, 1f - h / 22f) * (1f - 0.6f * fray);
                uint vap = PxColor.Mix(GREY, _c[6], 0.75f * lit);
                for (int q = 0; q < n; q++)
                {
                    float off = n == 1 ? 0f : fray * s * (q - 1) * 3f + fray * 2.5f * (float)Math.Sin(h * (0.35f + q * 0.17f) + ph * (q + 1) + age * 2f);
                    p.Blend(cx + off, y, vap, a * (n == 1 ? 1f : 0.65f - 0.25f * fray) * (0.8f + 0.4f * lit));
                }
            }
        }

        private void Bubbles(PxPainter p, int seed)
        {
            Cycle(8, seed, g => g.Range(2.4f, 3.2f), (age, L, R) =>
            {
                float swell = R.Range(1f, 1.6f), x = R.Range(-0.7f, 0.7f) * _w, rmax = R.Range(4.5f, 8f);
                float sy = Surf(x, _w) + 0.5f;
                if (age < swell)
                {
                    float k = age / swell, st = PxMath.Smooth(0.65f, 1f, k), gr = PxMath.OutCubic(Math.Min(1f, k * 1.3f));
                    float rx = rmax * gr * (1f - 0.18f * st), ry = rmax * gr * (1f + 0.5f * st);
                    int X = (int)Math.Round(x), Y = (int)Math.Round(sy), inner = (int)Math.Round(0.35f + 0.65f * k);
                    for (int j = -(int)Math.Ceiling(ry) - 1; j <= 0; j++)
                        for (int i = -(int)Math.Ceiling(rx) - 1; i <= (int)Math.Ceiling(rx) + 1; i++)
                        {
                            float dd = (float)Math.Sqrt((i / Math.Max(0.6f, rx)) * (i / Math.Max(0.6f, rx)) + (j / Math.Max(0.6f, ry)) * (j / Math.Max(0.6f, ry)));
                            if (dd > 1.1f) continue;
                            uint cc;
                            if (dd > 0.9f) cc = _c[0];
                            else if (dd < 0.55f * inner && j > -ry * 0.75f) cc = dd < 0.3f * inner ? _c[6] : _c[5];
                            else if (dd < 0.8f * inner) cc = _c[4];
                            else cc = j < -ry * 0.5f ? _c[2] : _c[3];
                            p.Px(X + i, Y + j, cc);
                        }
                    if (rx > 1.8f)
                        for (float a = 3.5f; a < 4.7f; a += 0.16f)
                            p.Px(X + (int)Math.Round((float)Math.Cos(a) * rx * 0.68f), Y + (int)Math.Round((float)Math.Sin(a) * ry * 0.68f), a < 3.9f ? _sh[3] : a < 4.3f ? _c[7] : _sh[1]);
                    if (rx > 1.2f)
                    {
                        p.Px(X - (int)Math.Round(rx * 0.35f), Y - (int)Math.Round(ry * 0.62f), PxColor.White);
                        p.Px(X - (int)Math.Round(rx * 0.35f) + 1, Y - (int)Math.Round(ry * 0.62f), _c[7]);
                    }
                    p.Glow(x, sy - ry * 0.5f, 7f + rx * 1.4f, _c[6], (0.2f + 0.35f * st) * gr);
                    return;
                }
                float e = age - swell;
                if (e < 0.3f)
                {
                    float k = e / 0.3f, rr = 2f + 14f * PxMath.OutCubic(k);
                    for (float a = 0f; a < PxMath.TAU; a += 0.5f / rr)
                    {
                        float rx2 = x + (float)Math.Cos(a) * rr, ry2 = sy + (float)Math.Sin(a) * rr * 0.22f;
                        if (Math.Abs(rx2) < _w * 0.95f) p.Dot(rx2, ry2, k < 0.4f ? PxColor.White : k < 0.7f ? _c[7] : _c[6], (1f - k) * 1.4f);
                    }
                    p.GlowRing(x, sy, rr, 3f, _c[6], 0.35f * (1f - k));
                    if (e < 0.1f) p.Glow(x, sy - 2f, 18f, _c[6], 0.7f * (1f - e / 0.1f));
                }
                for (int j = 0; j < 7; j++)
                {
                    float vx = (PxMath.Rand(j, seed, (int)Math.Round(x * 10f)) - 0.5f) * 80f;
                    float vy = -45f - PxMath.Rand(j, seed + 3, (int)Math.Round(x * 10f)) * 70f;
                    float dx = x + vx * e, dy = sy - 2f + vy * e + 210f * e * e;
                    if (dy < sy && e < 0.6f)
                    {
                        p.Px(dx, dy, _c[1]);
                        p.Px(dx, dy - 1, (j & 1) == 1 ? _sh[3] : _c[6]);
                    }
                }
                Ribbon(p, x, sy - 2f, e, L - swell, R, 0.9f);
            });
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float pulse = 0.85f + 0.15f * (float)Math.Sin((PxMath.TAU * _t * 2f) / Meta.Duration);
            p.Glow(0f, -3f, _w * 1.25f, _c[5], 0.22f * pulse);
            p.Glow(0f, -10f, _w * 1.1f, _c[6], 0.1f * pulse);
            foreach (var s in new[] { -1f, 1f }) p.Glow(s * _w, -1f, 12f, _c[6], 0.35f * pulse);
            Pool(p, 2);
        }

        public void Draw(PxPainter p)
        {
            Bubbles(p, 2 * 7 + 1);
            Cycle(9, 2 * 13 + 4, g => g.Range(2.4f, 3.4f), (age, L, R) =>
            {
                float x = R.Range(-0.85f, 0.85f) * _w;
                Ribbon(p, x, Surf(x, _w) - 1f, age, L, R, 0.75f);
            });
        }
    }
}
