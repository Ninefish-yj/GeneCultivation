using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 瀑布（上游 water/waterfall.js 的移植）：水流从岩坎缺口泻下，上段玻璃质暗蓝、下段分裂成缕
    /// 外散，脚下翻涌白沫、雾团横飘，水潭里焦散游动、倒影被碎波打碎。144×136、原点 (72,118)、时长 2s 循环。
    /// 纯特效版本：无角色锚定层。岩体（受光顶面、暗影面、暗缘、裂纹、湿面冷光）与水幕（缕道分岔、
    /// 前缘白线下滑）改编自 Sprite Fusion 开源挥砍/山体特效（MIT，© 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxWaterfall : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("waterfall", "瀑布",
            144, 136, 72, 118, 2f, 30, "ground");

        private const float SY = 0.2f, G = 760f;
        private static readonly float[] POOL = { 56f, 11f };

        private readonly uint[] _c;
        private readonly uint[] _st;
        private readonly float _h, _w;
        private readonly bool _ledge;
        private readonly int _seed;
        private float _t;

        public PxWaterfall() : this(null, 92, 13, true, 5) { }

        public PxWaterfall(uint[] palette, float height, float width, bool ledge, int seed)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _st = PxWaterLib.RockRamp();
            _h = height;
            _w = width;
            _ledge = ledge;
            _seed = seed;
        }

        private float HalfW(float d, float H) => _w + 3.2f * (float)Math.Pow(PxMath.Clamp(d / H), 1.6f);

        private void Sheet(PxPainter p, float ph)
        {
            float H = _h, W = _w; int S = _seed;
            for (int y = (int)(-H + 2); y <= -1; y++)
            {
                float d = y + 0.5f + H, v = d / H, s = (float)Math.Sqrt(d + 3), hw0 = HalfW(d, H);
                float split = PxMath.Smooth(0.56f, 0.95f, v), glass = 1f - PxMath.Smooth(4f, 24f, d);
                float wl = PxScifiLib.TileNoise(2f, s * 1.4f - ph * 12f, 0, 12, S + 2) * (0.4f + 1.8f * v);
                float wr = PxScifiLib.TileNoise(11f, s * 1.4f - ph * 12f, 0, 12, S + 2) * (0.4f + 1.8f * v);
                float fan = split > 0f ? PxScifiLib.TileNoise(3f, s * 0.8f - ph * 4f, 0, 4, S + 61) * 1.6f : 0f;
                float sd = s * 1.5f - ph * 20f, sb = s * 0.45f - ph * 6f;
                for (int X = (int)(-W - 8); X <= W + 8; X++)
                {
                    float x = X + 0.5f, hw = hw0 + (x < 0 ? wl : wr), ax = Math.Abs(x);
                    if (ax > hw) continue;
                    float e = ax / hw;
                    bool edge = false;
                    if (split > 0f)
                    {
                        float f = ((((x / (1f + 0.22f * split) + fan + 64f) / 5.4f) % 1f) + 1f) % 1f;
                        if (f > 1f - 0.46f * split) continue;
                        edge = f < 0.2f;
                    }
                    float dash = PxScifiLib.TileNoise(X * 1.618f + 0.31f, sd, 0, 20, S);
                    if (PxMath.Rand(X, S + 60) < 0.48f && e < 0.86f && !edge)
                    {
                        p.Blend(x, y + 0.5f, dash > 0.45f ? _c[4] : glass > 0.5f ? _c[3] : _c[2], dash > 0.45f ? 0.7f : 0.42f + 0.15f * v);
                        continue;
                    }
                    float broad = PxScifiLib.TileNoise((float)Math.Floor((x + 40f) / 3f) * 2.7f, sb, 0, 6, S + 1);
                    float b = -0.34f + 0.46f * v + 0.3f * broad - glass * 0.5f
                        + 0.35f * PxMath.Smooth(0.7f, 1f, e) * (x < 0 ? 1f : 0.3f) - (x > 0 ? 0.12f * e : 0f) + (edge ? 0.3f : 0f);
                    if (dash > 0.2f - 0.22f * v) b += 0.36f + 0.7f * (dash - 0.2f);
                    if (b > -0.2f) p.Px(X, y, b > 0.62f ? PxColor.White : b > 0.34f ? _c[6] : b > 0.08f ? _c[5] : _c[4]);
                    else p.Blend(x, y + 0.5f, _c[3], 0.8f);
                }
            }
            PxScifiLib.Cycle(_t, Meta.Duration, 16, S + 30, g => 0.4f, (age, life, r, i) =>
            {
                float side = r.Sign(), d0 = r.Range(14f, _h * 0.7f), d = d0 + 50f * age + 260f * age * age, k = age / life;
                if (d > _h - 6f) return;
                float x = side * (HalfW(d, _h) + 1.5f + age * r.Range(6f, 16f)), y = -_h + d, len = 2f + 6f * k;
                p.Line(x, y - len, x, y, u => u > 0.7f ? _c[6] : _c[4], w => 1f - k * 0.5f);
            });
        }

        private void River(PxPainter p, float ph)
        {
            float H = _h, W = _w, top = -H - 6f; int S = _seed;
            p.Shade(-W - 3f, top, W + 3f, -H, (x, y, o) =>
            {
                float back = top + 1.5f + PxScifiLib.TileNoise(x * 0.3f, 4f, 0, 0, S + 62) * 1.5f;
                float v = (y - back) / (-H - back), hw = W + 2f - (1f - v) * 3f;
                if (y < back || Math.Abs(x) > hw) return;
                float n = PxScifiLib.TileNoise(x * 0.32f, (y - top) * 0.7f - ph * 8f, 0, 8, S + 3);
                o.C = n > 0.66f ? _c[6] : n > 0.4f ? _c[5] : v < 0.5f ? _c[3] : _c[4];
            });
        }

        private void Curl(PxPainter p, float ph)
        {
            float H = _h, W = _w; int S = _seed;
            for (int x = (int)-W; x <= W; x++)
            {
                float g = PxScifiLib.TileNoise(x * 0.45f, ph * 4f, 0, 4, S + 4);
                p.Px(x, -H - 1, _c[4]);
                p.Px(x, -H, PxColor.White);
                p.Px(x, -H + 1, g > 0.2f ? _c[6] : _c[5]);
            }
            p.GlowLine(-W, -H, W, -H, 6f, _c[6], 0.18f);
            p.Glow(0, -H, 34f, _c[5], 0.2f);
            PxScifiLib.Cycle(_t, Meta.Duration, 4, S + 5, g => 0.36f, (age, life, r, i) =>
            {
                float k = (float)Math.Sin((float)Math.PI * age / life), x = r.Range(-W, W);
                if (k > 0.5f)
                    foreach (var off in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) })
                        p.Px(x + off.Item1, -H + off.Item2, _c[6]);
                p.Glow(x, -H, 6f, _c[5], 0.4f * k);
            });
        }

        private void Pool(PxPainter p, float ph)
        {
            float RX = POOL[0], RY = POOL[1], W = _w, cy = 2f, T = ph * (float)Math.PI * 2f; int S = _seed;
            var cols = new List<float[]>();
            for (int X = (int)-RX; X < RX; X++)
            {
                float x = X + 0.5f;
                cols.Add(new[] { (float)Math.Sin(x * 0.11f - T * 2f), (float)Math.Sin(T + x * 0.05f) * 1.4f + x * 0.13f });
            }
            for (int Y = (int)Math.Floor(cy - RY); Y < cy + RY; Y++)
            {
                float y = Y + 0.5f, dy = (y - cy) / RY, sy = (float)Math.Sin(y * 0.5f + T);
                for (int X = (int)-RX; X < RX; X++)
                {
                    float x = X + 0.5f, dx = x / RX, d = dx * dx + dy * dy;
                    if (d > 1f) continue;
                    p.Blend(x, y, d < 0.12f ? _c[2] : _c[1], 0.62f * Math.Min(1f, (1f - d) * 4f));
                    var cc = cols[X + (int)RX];
                    float u = x * 0.2f + 1.8f * sy, w = y * 0.55f + 1.8f * cc[0];
                    float s1 = Math.Abs((float)Math.Sin(u) + (float)Math.Sin(w));
                    float s2 = Math.Abs((float)Math.Sin(cc[1] + y * 0.3f));
                    float f = (Math.Max(0f, 1f - s1 * 2.6f) + 0.6f * Math.Max(0f, 1f - s2 * 3f)) * (1f - d);
                    if (f > 0.5f) p.Light(x, y, _c[5], 0.18f * f);
                }
            }
            for (int i = 0; i < 7; i++)
            {
                float a = (float)Math.PI * (1.12f + 0.76f * ((i + 0.5f) / 7f));
                float x = (float)Math.Cos(a) * RX * 0.96f, y = cy + (float)Math.Sin(a) * RY * 0.96f;
                float g = (float)Math.Sin(ph * (float)Math.PI * 2f * 2f + i * 2.4f);
                if (g > 0.2f) p.Px(x, y, g > 0.8f ? _c[6] : _c[4]);
            }
            p.Shade(-W - 3f, 3f, W + 3f, 10f, (x, y, o) =>
            {
                float n = PxScifiLib.TileNoise(x * 0.9f, (y - 3f) * 0.35f + ph * 6f, 0, 6, S + 6);
                float k = 1f - (y - 3f) / 7f;
                if (Math.Abs(x) > W + 2f - (y - 3f) * 0.4f || n < 0.25f + (1f - k) * 0.4f) return;
                o.C = n > 0.6f && k > 0.6f ? _c[6] : _c[5];
            });
        }

        private void Outcrop(PxPainter p, float ph)
        {
            float H = _h, W = _w; int S = _seed;
            float Lx = -0.55f, Ly = -0.72f, Lz = 0.42f;
            var lumps = new[]
            {
                new[] { -W - 11f, -H - 4f, 13f, 10f }, new[] { W + 8f, -H - 2f, 9f, 7.5f },
                new[] { 0f, -H + 3.5f, W + 3f, 4.2f }, new[] { -W - 21f, -H + 4f, 7f, 5.5f },
                new[] { W + 15f, -H + 4.5f, 5f, 4f }, new[] { -2f, -H - 5f, W + 7f, 6.5f }
            };
            float x0 = -W - 29f, x1 = W + 21f, y0 = -H - 15f, y1 = -H + 10f;
            int w = (int)(x1 - x0) + 1, hgt = (int)(y1 - y0) + 1;
            var id = new int[w * hgt];
            var lit = new float[w * hgt];
            for (int j = 0; j < hgt; j++)
                for (int i = 0; i < w; i++)
                {
                    float x = x0 + i + 0.5f, y = y0 + j + 0.5f;
                    int best = -1; float z = -1e9f, l = 0f;
                    for (int k = 0; k < lumps.Length; k++)
                    {
                        float nx = (x - lumps[k][0]) / lumps[k][2], ny = (y - lumps[k][1]) / lumps[k][3], r2 = nx * nx + ny * ny;
                        if (r2 >= 1f) continue;
                        float nz = (float)Math.Sqrt(1f - r2), depth = nz * lumps[k][3] + (k == 5 ? -6f : k == 2 ? -3f : k > 2 ? -1f : 0f);
                        if (depth > z) { z = depth; best = k; l = nx * Lx + ny * Ly + nz * Lz; }
                    }
                    id[j * w + i] = best;
                    lit[j * w + i] = l + 0.2f * PxScifiLib.TileNoise(x * 0.32f, y * 0.32f, 0, 0, S + 70);
                }

            p.Each(-W - 26f, -H, W + 18f, -H + 20f, (x, y, sx, sy) =>
            {
                float k = 1f - (float)Math.Sqrt(((x + 4f) / (W + 22f)) * ((x + 4f) / (W + 22f)) + ((y + H) / 20f) * ((y + H) / 20f));
                if (k > 0f) p.BlendPx(sx, sy, _st[0], 0.4f * Math.Min(1f, k * 3f));
            });

            int At(int i, int j) => (i < 0 || j < 0 || i >= w || j >= hgt) ? -1 : id[j * w + i];
            for (int j = 0; j < hgt; j++)
                for (int i = 0; i < w; i++)
                {
                    int k = id[j * w + i];
                    float x = x0 + i, y = y0 + j;
                    if ((k == 2 || k == 5 || k < 0) && y >= -H - 5f && y < -H + 1f && Math.Abs(x + 0.5f) < W + 1.5f) continue;
                    if (k < 0)
                    {
                        if (At(i - 1, j) >= 0 || At(i + 1, j) >= 0 || At(i, j - 1) >= 0 || At(i, j + 1) >= 0) p.Px(x, y, _st[0]);
                        continue;
                    }
                    int r = At(i + 1, j), b = At(i, j + 1);
                    if ((r >= 0 && r != k && r < k) || (b >= 0 && b != k)) { p.Px(x, y, _st[1]); continue; }
                    float l = lit[j * w + i]; bool wet = Math.Abs(x + 0.5f) < W + 6f && y > -H - 9f;
                    uint cc = l > 0.9f ? _st[5] : l > 0.64f ? _st[4] : l > 0.3f ? _st[3] : l > -0.05f ? _st[2] : _st[1];
                    if (k == 5) cc = l > 0.7f ? _st[3] : l > 0.2f ? _st[2] : _st[1];
                    if (At(i, j - 1) < 0 && l > 0.25f) cc = _st[5];
                    if (wet)
                    {
                        cc = l > 0.9f ? _st[4] : l > 0.64f ? _st[3] : l > 0.3f ? _st[2] : _st[1];
                        if (l > 0.3f && PxScifiLib.TileNoise(x * 0.9f, y * 0.6f - ph * 8f, 0, 8, S + 71) > 0.42f) cc = l > 0.6f ? _c[6] : _c[4];
                    }
                    p.Px(x, y, cc);
                }
            for (int q = 0; q < 3; q++)
            {
                var L = lumps[q % 2];
                float cx = (float)Math.Floor(L[0] + (q == 2 ? -0.5f : 0.15f) * L[2]);
                float cy = (float)Math.Floor(L[1] + L[3] * (q == 2 ? 0.1f : -0.25f));
                int len = 3 + (int)Math.Floor(PxMath.Rand(q, S + 74) * 4), dx = PxMath.Rand(q, S + 75) < 0.5f ? 1 : -1;
                for (int n = 0; n <= len; n++)
                {
                    float x = cx + (float)Math.Round(n * 0.6f) * dx, y = cy + n, i = x - x0, j = y - y0;
                    if (At((int)i, (int)j) < 0 || At((int)i, (int)j) > 1 || At((int)i, (int)j + 1) < 0) break;
                    p.Px(x, y, n == len ? _st[1] : _st[0]);
                    if (n == 0) p.Px(x - dx, y - 1, _st[4]);
                }
            }
            foreach (float sx in new[] { -W - 3f, W + 3f })
            {
                for (float y = -H - 2f; y < -H + 7f; y++)
                {
                    float g = (((y * 0.35f - ph * 6f) % 1f) + 1f) % 1f; int i = (int)Math.Floor(sx) - (int)x0, j = (int)Math.Floor(y) - (int)y0;
                    if (At(i, j) >= 0) p.Px(sx, y, g < 0.3f ? _c[6] : _c[3]);
                }
            }
        }

        private void Foam(PxPainter p, float ph)
        {
            float W = _w, R = W + 10f; int S = _seed;
            p.Shade(-R, -13f, R, 3f, (x, y, o) =>
            {
                float ax = Math.Abs(x);
                float lump = PxScifiLib.TileNoise(x * 0.22f, ph * 6f, 0, 6, S + 7) * 3f
                    + PxScifiLib.TileNoise(x * 0.55f + 9f, ph * 12f, 0, 12, S + 8) * 1.5f;
                float top = -8f + lump + (ax / R) * (ax / R) * 7f;
                if (ax > R - Math.Max(0f, -y - 1f) * 0.6f || y < top) return;
                float n = PxScifiLib.TileNoise(x * 0.5f, (y - top) * 0.5f - ph * 10f, 0, 10, S + 9);
                float boil = PxScifiLib.TileNoise(x * 0.42f + 3f, y * 0.42f - ph * 8f, 0, 8, S + 12), u = y - top;
                if (y > 1f) o.C = n > 0f ? _c[5] : _c[4];
                else if (u < 1.2f) o.C = PxColor.White;
                else if (boil < -0.3f) o.C = u > 4f ? _c[4] : _c[5];
                else if (boil < -0.05f) o.C = _c[6];
                else o.C = n > -0.2f ? PxColor.White : _c[6];
            });
            PxScifiLib.Cycle(_t, Meta.Duration, 30, S + 10, g => 0.7f, (age, life, r, i) =>
            {
                float k = age / life, side = r.Sign(), x0 = r.Range(-W, W) * 0.9f, sp = r.Range(2f, 8f), up = r.Range(2f, 8f);
                float x = x0 + side * PxMath.OutCubic(k) * sp, y = -r.Range(2f, 5f) - PxMath.OutCubic(k) * up;
                float rad = r.Range(1.4f, 3f) * (float)Math.Pow((float)Math.Sin((float)Math.PI * k), 0.7f);
                if (rad > 0.6f) PxWaterLib.Billow(p, x, y, rad, _c);
            });
            PxScifiLib.Cycle(_t, Meta.Duration, 18, S + 11, g => 1f, (age, life, r, i) =>
            {
                float side = r.Sign(), x0 = side * r.Range(2f, W + 4f), vx = side * r.Range(12f, 60f), vy = -r.Range(70f, 150f);
                float z = r.Range(-3f, 9f), s = r.Next() < 0.3f ? 2 : 1;
                float land = z * SY, tl = (-vy + (float)Math.Sqrt(vy * vy + 2f * G * (land + 5f))) / G;
                if (age < tl) PxWaterLib.Bead(p, x0 + vx * age, -5f + vy * age + 0.5f * G * age * age, vx, vy + G * age, (int)s, _c);
                else if (age < tl + 0.35f)
                    PxWaterLib.Ring(p, x0 + vx * tl, land, 1f + (age - tl) * 12f, SY, 1f - (age - tl) / 0.35f, _c, new PxWaterLib.RingOpts { N = 1 });
            });
        }

        private void Mist(PxPainter p, int n, int seedOff)
        {
            int S = _seed;
            PxScifiLib.Cycle(_t, Meta.Duration, n, S + seedOff, g => g.Range(1.8f, 2.8f), (age, life, r, i) =>
            {
                float k = age / life, side = r.Sign(), drift = PxMath.OutCubic(k);
                float x = side * (r.Range(3f, 12f) + drift * r.Range(24f, 48f)), y = -r.Range(2f, 7f) - k * r.Range(3f, 12f);
                float rad = r.Range(4f, 6f) + k * r.Range(5f, 9f), a = r.Range(0.2f, 0.3f) * Math.Min(1f, k / 0.12f) * (float)Math.Pow(1f - k, 1.7f);
                p.Disc(x, y, rad, _c[6], d => a * (1f - d * d));
                if (a > 0.05f) p.Glow(x, y, rad * 1.2f, _c[4], 0.35f * a);
            });
        }

        public void Update(float dt) { _t += dt; }

        public void DrawBack(PxPainter p)
        {
            float ph = _t / Meta.Duration, W = _w; int S = _seed;
            Pool(p, ph);
            for (int i = 0; i < 3; i++)
            {
                float f = (ph + i / 3f) % 1f;
                PxWaterLib.Ring(p, 0, 1, W + 6f + f * 38f, SY, 0.95f * (float)Math.Pow(1f - f, 1.5f), _c,
                    new PxWaterLib.RingOpts { N = 1, Half = -1, Seed = i + 1 });
            }
            Mist(p, 7, 20);
        }

        public void Draw(PxPainter p)
        {
            float ph = _t / Meta.Duration, H = _h, W = _w, T = ph * (float)Math.PI * 2f; int S = _seed;
            for (int i = 0; i < 3; i++)
            {
                float f = (ph + i / 3f) % 1f;
                PxWaterLib.Ring(p, 0, 1, W + 6f + f * 38f, SY, 0.95f * (float)Math.Pow(1f - f, 1.5f), _c,
                    new PxWaterLib.RingOpts { N = 1, Half = 1, Seed = i + 1, Glint = f < 0.4f ? 1f - f * 2.5f : 0f });
            }
            River(p, ph);
            if (_ledge) Outcrop(p, ph);
            Sheet(p, ph);
            Curl(p, ph);
            Foam(p, ph);
            Mist(p, 5, 21);

            PxScifiLib.Cycle(_t, Meta.Duration, 12, S + 50, g => g.Range(0.2f, 0.4f), (age, life, r, i) =>
            {
                float k = (float)Math.Sin((float)Math.PI * age / life); bool low = r.Next() < 0.45f;
                float d = low ? H - r.Range(4f, 16f) : r.Range(12f, H - 16f);
                float x = low ? r.Range(-W - 10f, W + 10f) : r.Range(-0.8f, 0.8f) * HalfW(d, H);
                float y = -H + d - (age / life) * (low ? 6f : -10f);
                p.Px(x, y, PxColor.White);
                if (k > 0.55f)
                    foreach (var off in new[] { (1, 0), (-1, 0), (0, 1), (0, -1) }) p.Px(x + off.Item1, y + off.Item2, _c[6]);
                if (k > 0.85f && r.Next() < 0.5f)
                    foreach (var off in new[] { (2, 0), (-2, 0), (0, 2), (0, -2) }) p.Px(x + off.Item1, y + off.Item2, _c[5]);
                p.Glow(x, y, 5f, _c[5], 0.35f * k);
            });
            PxScifiLib.Cycle(_t, Meta.Duration, 34, S + 51, g => g.Range(0.9f, 1.6f), (age, life, r, i) =>
            {
                float k = age / life, side = r.Sign();
                float x = side * (r.Range(0f, W + 6f) + k * r.Range(6f, 22f)) + (float)Math.Sin(age * 5f + r.Range(0f, (float)Math.PI * 2f)) * 1.2f;
                float y = -r.Range(3f, 10f) - k * r.Range(10f, 34f);
                if (k > 0.7f && r.Next() < (k - 0.7f) * 3.3f) return;
                p.Px(x, y, k < 0.4f && r.Next() < 0.5f ? PxColor.White : _c[6]);
            });

            p.GlowLine(0, -H + 6f, 0, -8f, 26f, _c[4], 0.12f);
            p.Glow(0, -5f, 40f, _c[5], 0.32f + 0.05f * (float)Math.Sin(T * 2f));
            p.Glow(0, 4f, 50f, _c[3], 0.14f);
        }
    }
}
