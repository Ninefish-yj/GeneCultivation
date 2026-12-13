using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    // 闪电的分叉造型、晕-体-芯着墨与闪动改编自 Sprite Fusion 开源闪电
    // (https://www.spritefusion.com/pixel-art-vfx/lightning)，MIT License, Copyright (c) 2026 Hugo Duprez。

    /// <summary>
    /// 雷暴云（上游 lightning/storm-cloud）：头顶翻滚的乌云，内部放电把团块照亮，平切的暗底拖着碎云，
    /// 斜落的雨在闪光时发亮，每圈一次劈到地面的闪电。3s 循环，168×176，原点 (84,164)。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxStormCloud : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "storm-cloud", "雷暴云", 168, 176, 84, 164, 3f, 30, "ground");

        private const int FPS = 30;
        private const int N = 90;
        private const float P = 3f;
        private const float BASE = -100f;
        private const float TOP = -156f;
        private const float TH = 0.35f;
        private static readonly float Vis = (float)Math.Sqrt(1f - (float)Math.Sqrt(TH));
        private const int BOLT = 52;
        private const int BOLT_B = 12;
        private static readonly float[] BK = { 1f, 0.7f, 0.3f, 0.95f, 0.5f, 0.75f, 0.2f };

        // [x, y, radius, squash]
        private static readonly float[][] Billows =
        {
            new[] { -6f, -132f, 17f, 1f }, new[] { 18f, -127f, 14f, 1f },
            new[] { -28f, -122f, 12f, 1f }, new[] { 38f, -118f, 10f, 1f },
            new[] { 0f, -142f, 12f, 1f }, new[] { 14f, -149f, 19f, 0.38f },
            new[] { 40f, -148f, 14f, 0.34f }, new[] { -48f, -113f, 10f, 1f },
            new[] { 55f, -110f, 9f, 1f }, new[] { -17f, -115f, 13f, 1f },
            new[] { 22f, -113f, 12f, 1f }, new[] { -42f, -104f, 11f, 1f },
            new[] { -10f, -104f, 12f, 1f }, new[] { 20f, -104f, 11f, 1f },
            new[] { 48f, -103f, 9f, 1f }, new[] { -63f, -104f, 7f, 1f },
            new[] { 66f, -103f, 6f, 1f }
        };

        // [frame, billow, strength]
        private static readonly float[][] Flashes =
        {
            new[] { 7, 2, 0.8f }, new[] { 8, 9, 0.55f }, new[] { 29, 1, 0.75f },
            new[] { 31, 10, 1f }, new[] { 33, 3, 0.5f }, new[] { 70, 0, 0.8f },
            new[] { 71, 4, 0.55f }, new[] { 72, 5, 0.35f }
        };

        private const float W0 = -84f;
        private const float H0 = TOP - 6f;
        private const int GW = 168;
        private readonly int _gh;

        private readonly uint[] _c;
        private readonly uint[] _k;
        private readonly uint[] _rn;
        private readonly uint[] _s;
        private readonly int _seed;
        private float _t;

        private readonly float[] _field, _gx, _gy, _lit;

        private sealed class Billow { public float X, Y, R, Sq, K; }

        public PxStormCloud() : this(null, null, null, null, 8) { }

        public PxStormCloud(uint[] palette = null, uint[] sparks = null, uint[] cloud = null,
            uint[] rain = null, int seed = 8)
        {
            _c = PxColor.Fit(palette ?? PxLightningLib.Volt, 8);
            _s = sparks ?? PxLightningLib.Plasma;
            _k = PxColor.Fit(cloud ?? new[]
            {
                PxColor.Hex("#09070f"), PxColor.Hex("#120f1e"), PxColor.Hex("#1b182e"),
                PxColor.Hex("#252640"), PxColor.Hex("#323758"), PxColor.Hex("#464d78"),
                PxColor.Hex("#646b9c")
            }, 7);
            _rn = PxColor.Fit(rain ?? new[]
            {
                PxColor.Hex("#2b3250"), PxColor.Hex("#46527a"), PxColor.Hex("#6d7cab"), PxColor.Hex("#a5b5e0")
            }, 4);
            _seed = seed;
            _gh = (int)(BASE + 8 - H0);
            int n = GW * _gh;
            _field = new float[n]; _gx = new float[n]; _gy = new float[n]; _lit = new float[n];
        }

        public void Update(float dt) { _t += dt; }

        private List<Billow> BillowList(float ph)
        {
            var list = new List<Billow>();
            for (int i = 0; i < Billows.Length; i++)
            {
                var d = Billows[i];
                bool top = d[1] < -112f && d[3] == 1f;
                float boil = 0.82f + 0.3f * (float)Math.Pow(Math.Sin(Math.PI * PxMath.Wrap(ph + i * 0.37f, 1f)), 2);
                float x = d[0] + 3.5f * PxLightningLib.LoopNoise(ph, 0.7f, _seed + i)
                    + (d[3] < 1f ? 4f * PxLightningLib.LoopNoise(ph, 0.5f, _seed + i + 90) : 0f);
                float y = d[1] + 2f * PxLightningLib.LoopNoise(ph, 0.7f, _seed + i + 30)
                    - (top ? 4f * (boil - 0.97f) : 0f);
                float r = d[2] * (top ? boil : 1f + 0.08f * PxLightningLib.LoopNoise(ph, 0.6f, _seed + i + 60)) / Vis;
                list.Add(new Billow { X = x, Y = y, R = r, Sq = d[3] });
            }
            return list;
        }

        private static Dictionary<int, float> FlashMap(int f)
        {
            var map = new Dictionary<int, float>();
            foreach (var fl in Flashes)
            {
                if ((int)fl[0] != f) continue;
                map[(int)fl[1]] = fl[2];
            }
            return map;
        }

        private void DrawCloud(PxPainter p, List<Billow> B, float ph, Dictionary<int, float> flashes)
        {
            Array.Clear(_field, 0, _field.Length);
            Array.Clear(_gx, 0, _gx.Length);
            Array.Clear(_gy, 0, _gy.Length);
            Array.Clear(_lit, 0, _lit.Length);

            for (int i = 0; i < B.Count; i++)
            {
                var b = B[i];
                float k; flashes.TryGetValue(i, out k);
                float r2 = b.R * b.R;
                float ry = b.R * b.Sq;
                int y0 = Math.Max(0, (int)Math.Floor(b.Y - ry - H0));
                int y1 = Math.Min(_gh, (int)Math.Ceiling(b.Y + ry - H0));
                int x0 = Math.Max(0, (int)Math.Floor(b.X - b.R - W0));
                int x1 = Math.Min(GW, (int)Math.Ceiling(b.X + b.R - W0));
                for (int y = y0; y < y1; y++)
                    for (int x = x0; x < x1; x++)
                    {
                        float dx = x + W0 + 0.5f - b.X;
                        float dy = (y + H0 + 0.5f - b.Y) / b.Sq;
                        float d2 = (dx * dx + dy * dy) / r2;
                        if (d2 >= 1f) continue;
                        int j = y * GW + x;
                        float u = 1f - d2;
                        float c = u * u;
                        _field[j] += c;
                        _gx[j] += (-4f * u * dx) / r2;
                        _gy[j] += (-4f * u * dy) / (r2 * b.Sq);
                        if (k > 0f) _lit[j] += k * (0.25f + 0.75f * c);
                    }
            }

            var ramp = new List<uint>(_k) { _c[3], _c[4], _c[5], _c[6] };
            int n = _k.Length;
            for (int y = 0; y < _gh; y++)
            {
                float cy = y + H0 + 0.5f;
                for (int x = 0; x < GW; x++)
                {
                    int j = y * GW + x;
                    if (_field[j] < TH - 0.06f) continue;
                    float cx = x + W0 + 0.5f;
                    float baseLine = BASE + 1.5f * PxLightningLib.TileNoise(cx * 0.12f + 9f * ph, 3f, 9, 0, _seed + 5);
                    float F = _field[j] * (1f - PxMath.Smooth(baseLine - 3f, baseLine, cy))
                        + 0.05f * PxLightningLib.TileNoise(cx * 0.21f + 18f * ph, cy * 0.21f, 18, 0, _seed);
                    if (F < TH) continue;

                    float gl = (float)Math.Sqrt(_gx[j] * _gx[j] + _gy[j] * _gy[j]) == 0 ? 1f
                        : (float)Math.Sqrt(_gx[j] * _gx[j] + _gy[j] * _gy[j]);
                    float lam = -(_gx[j] * 0.42f + _gy[j] * 0.9f) / gl;
                    float edge = Math.Min(1f, gl * 5f) * (F < TH + 0.08f ? 1f : 0.55f);
                    float h = 1f - 2f * PxMath.Clamp((cy - TOP) / (BASE - TOP));
                    float li = 2.7f + 2.2f * h + 1.3f * lam * edge
                        + 0.4f * PxLightningLib.TileNoise(cx * 0.16f + 12f * ph, cy * 0.16f, 12, 0, _seed + 9);
                    if (F < TH + 0.05f && lam > 0.3f && h > -0.5f) li += 1f;
                    if (cy > baseLine - 6f) li -= 1f;
                    li = PxMath.Clamp((float)Math.Round(li), 0, n - 1);
                    float L = _lit[j] * (0.7f + 0.6f * PxLightningLib.TileNoise(cx * 0.2f - 14f * ph, cy * 0.2f, 14, 0, _seed + 3));
                    if (L > 0.12f) li = Math.Min(ramp.Count - 1, li + (int)Math.Round(L * 5.5f));
                    p.Px(cx, cy, ramp[(int)li]);
                }
            }
        }

        private void DrawScud(PxPainter p, float ph)
        {
            var r = PxLightningLib.RngOf(_seed, 13);
            for (int w = 0; w < 6; w++)
            {
                float x0 = r.Range(-60f, 60f), y0 = BASE + r.Range(3f, 9f);
                float rx = r.Range(10f, 20f), ry = r.Range(1.3f, 2.2f);
                float off = r.Next();
                float u = PxMath.Wrap(ph + off, 1f);
                float a = (float)Math.Pow(Math.Sin(Math.PI * u), 0.8);
                float xc = x0 + 16f * (u - 0.5f);
                for (int y = (int)Math.Floor(y0 - ry - 1); y <= y0 + ry + 1; y++)
                    for (int x = (int)Math.Floor(xc - rx - 1); x <= xc + rx + 1; x++)
                    {
                        float dx = (x + 0.5f - xc) / rx;
                        float dy = (y + 0.5f - y0) / ry;
                        float nz = PxLightningLib.TileNoise((x + 0.5f) * 0.35f + 10f * ph + w * 7,
                            (y + 0.5f) * 0.5f, 10, 0, _seed + 20 + w);
                        float v = (1f - dx * dx - dy * dy) * a + 0.6f * nz - 0.25f;
                        if (v > 0f)
                            p.Blend(x + 0.5f, y + 0.5f, v > 0.4f ? _k[2] : _k[3], Math.Min(0.6f, 0.2f + v * 0.7f));
                    }
            }
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            float t = _t;
            int f = (int)Math.Floor(t * FPS + 1e-6f) % N;
            float ph = f / (float)N;
            var B = BillowList(ph);
            var br = PxLightningLib.RngOf(_seed, 5, BOLT);
            float bx0 = Billows[BOLT_B][0] + br.Range(-4f, 4f);
            float bx1 = br.Range(-24f, 24f);

            var flashes = FlashMap(f);
            int ba = f - BOLT;
            if (ba >= 0 && ba < BK.Length)
            {
                float cur; flashes.TryGetValue(BOLT_B, out cur);
                flashes[BOLT_B] = Math.Max(cur, BK[ba]);
            }

            float flash = 0f;
            foreach (var kv in flashes)
            {
                if (kv.Key < 0 || kv.Key >= B.Count) continue;
                B[kv.Key].K = kv.Value;
                flash = Math.Max(flash, kv.Value);
            }

            // 斜落的雨，闪光时发亮，落地溅起小水花
            PxLightningLib.Cycle(t, P, 150, _seed + 11, g => g.Range(0.5f, 0.62f), (age, life, r, i) =>
            {
                float x0 = r.Range(-62f, 62f);
                float vy = r.Range(190f, 240f);
                float vx = -vy * 0.18f;
                float tf = (0f - (BASE + 4f)) / vy;
                if (age < tf)
                {
                    float x = x0 + vx * age;
                    float y = BASE + 4f + vy * age;
                    float l = r.Range(4f, 6.5f);
                    p.Line(x - vx * 0.018f * (l / 4f), y - l, x, y,
                        u => u > 0.7f ? (flash > 0.5f ? _c[5] : _rn[3])
                            : flash > 0.5f ? _c[3] : _rn[u > 0.35f ? 2 : 1]);
                }
                else if (age < tf + 0.12f)
                {
                    float x = x0 + vx * tf;
                    float a = (age - tf) / 0.12f;
                    for (int s = -1; s <= 1; s += 2)
                        p.Px(x + s * (1f + a * 2.5f), -1f - (float)Math.Sin(a * Math.PI) * 2.5f,
                            a < 0.5f ? _rn[3] : _rn[2]);
                    if (a < 0.4f) p.Px(x, 0, _rn[3]);
                }
            });

            DrawScud(p, ph);
            DrawCloud(p, B, ph, flashes);

            foreach (var kv in flashes)
            {
                if (kv.Key < 0 || kv.Key >= B.Count) continue;
                var b = B[kv.Key];
                float rr = b.R * Vis * (b.Sq < 1f ? 1.6f : 2.2f);
                p.Glow(b.X, b.Y, rr, _c[4], 0.4f * kv.Value);
            }
            p.Glow(0, -122, 80f, _c[2], 0.05f + 0.22f * flash);

            // 腹底偶尔爬一道放电
            foreach (var fl in Flashes)
            {
                if ((int)fl[0] != f || fl[2] <= 0.6f) continue;
                var r = PxLightningLib.RngOf(_seed, 7, (int)fl[0]);
                float x = B[(int)fl[1]].X;
                var belly = PxLightningLib.Zigzag(r, x - r.Range(12f, 22f), BASE - r.Range(2f, 6f),
                    x + r.Range(12f, 22f), BASE - r.Range(1f, 5f), 0.25f, 0.5f);
                PxLightningLib.Crackle(p, belly, 0.6f, _c, 0.4f);
            }

            // 每圈一记落地闪电，分叉、闪动，落地处照亮并抛火花
            if (ba >= 0 && ba < BK.Length)
            {
                float k = BK[ba];
                var bolt = PxLightningLib.Zigzag(PxLightningLib.RngOf(_seed, 9, BOLT),
                    bx0, BASE - 3f, bx1, 0f, 0.22f, 0.7f);
                PxLightningLib.Stroke(p, bolt, k, _c, ba == 0 ? 1.15f : 1f,
                    new PxStrokeOpts { Hero = ba == 0 });
                p.Circle(bx1, -1, 3f * k + 1.5f, _c[2]);
                p.Circle(bx1, -1, 3f * k + 0.5f, _c[5]);
                p.Circle(bx1, -1, 2f * k, PxColor.White);
                p.Glow(bx1, -22, 78f, _c[3], 0.5f * k);
                p.Glow(bx1, -3, 18f, _c[5], 0.45f * k);
                p.Glow(bx0, BASE, 84f, _c[4], 0.3f * k);
            }

            float sa = PxMath.Wrap(t - BOLT / FPS, P);
            for (int j = 0; j < 16; j++)
            {
                var q = PxLightningLib.RngOf(_seed, 31, j);
                float life = q.Range(0.25f, 0.6f);
                if (sa >= life) continue;
                float a = -PxMath.PI / 2f + q.Range(-1.3f, 1.3f);
                float sp = q.Range(60f, 200f);
                var pos = PxLightningLib.Flight(bx1, -1f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, sa, floor: 0f);
                PxLightningLib.Spark(p, pos[0], pos[1], pos[2], pos[3], 1f - sa / life, _s);
            }
        }
    }
}
