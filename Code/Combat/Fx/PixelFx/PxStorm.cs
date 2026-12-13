using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 雷暴（上游 src/fx/weather/storm.js 的移植）：搅动的云底、斜雨、贴地水膜与反光；
    /// 一道分叉闪电双次闪光劈落，光照亮云与雨，另有云内 sheet 闪电与远天闪烁。
    /// 320×180、原点 (160,170)、时长 10s 循环。闪电/雨落配方改编自 Sprite Fusion 开源闪电（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxStorm : IPxEffect
    {
        public const int FrameW = 320;
        public const int FrameH = 180;
        public const int FrameOx = 160;
        public const int FrameOy = 170;
        public const float Duration = 10f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("storm", "雷暴",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "sky");

        private const float D = Duration;
        private const float SLANT = 0.42f;
        private const float T_LEAD = 2.62f, T1 = 3.0f, T2 = 3.3f, T_SHEET = 6.4f, T_FAR = 8.6f;
        private const float BX0 = 62f, BY0 = -136f, BX1 = 52f, BY1 = 3f;
        private static readonly float[] F1 = { 1f, 0.62f, 0.95f, 0.4f, 0.7f, 0.22f };
        private static readonly float[] F2 = { 0.92f, 0.5f, 0.8f, 0.3f, 0.12f };

        private sealed class RowCfg
        {
            public float Base, Wob, Drift;
            public int N;
            public int[] Rx;
            public float Ry, Life0, Life1;
            public int[] Tone;
            public bool Tex, Haze;
        }

        private static readonly RowCfg[] Rows =
        {
            new RowCfg { Base = -161, Wob = 3, N = 18, Rx = new[] { 16, 30 }, Ry = 0.8f, Drift = 15, Life0 = 4, Life1 = 7, Tone = new[] { 1, 2, 3, 4 }, Tex = true },
            new RowCfg { Base = -150, Wob = 3, N = 22, Rx = new[] { 10, 20 }, Ry = 0.85f, Drift = 10, Life0 = 3.5f, Life1 = 6.5f, Tone = new[] { 1, 2, 3, 5 }, Tex = true },
            new RowCfg { Base = -140, Wob = 3, N = 26, Rx = new[] { 7, 14 }, Ry = 0.9f, Drift = 6, Life0 = 3, Life1 = 6, Tone = new[] { 2, 2, 3, 5 }, Tex = false, Haze = true },
        };

        private readonly uint[] _C, _V;
        private readonly int _s;
        private float _t;

        public PxStorm() : this(null, null, 5) { }

        public PxStorm(uint[] palette = null, uint[] bolt = null, int seed = 5)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#09080f"), PxColor.Hex("#121120"), PxColor.Hex("#1b1a30"),
                PxColor.Hex("#262541"), PxColor.Hex("#363a5c"), PxColor.Hex("#4f5d8c"),
                PxColor.Hex("#7790c6"), PxColor.Hex("#c2d6ff")
            };
            var bt = bolt ?? new[]
            {
                PxColor.Hex("#2a1a6e"), PxColor.Hex("#4835c2"), PxColor.Hex("#6a6cff"),
                PxColor.Hex("#78b8ff"), PxColor.Hex("#c6ebff"), PxColor.Hex("#ffffff")
            };
            _C = PxColor.Fit(pal, 8);
            _V = PxColor.Fit(bt, 6);
            _s = seed;
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > D) _t -= D;
        }

        private static float Env(float t, float t0, float[] e)
        {
            int i = (int)Math.Floor((t - t0) * 30f + 1e-3f);
            return i >= 0 && i < e.Length ? e[i] : 0f;
        }

        private float FlashAt(float t) => Math.Max(Env(t, T1, F1), Env(t, T2, F2));

        private float SheetAt(float t)
        {
            float a = t - T_SHEET;
            if (a < 0 || a > 0.9f) return 0f;
            float p1 = (float)Math.Exp(-Math.Pow((a - 0.08f) / 0.05f, 2));
            float p2 = (float)Math.Exp(-Math.Pow((a - 0.3f) / 0.09f, 2));
            float tail = a > 0.3f ? (float)Math.Exp(-(a - 0.3f) * 6f) * 0.5f : 0f;
            float v = Math.Min(1f, 0.7f * p1 + p2 + tail);
            return (Math.Floor(a * 30f) % 3 == 1 ? 0.75f : 1f) * v;
        }

        private static float Blink(float a, float k)
        {
            if (a < 0 || a > 0.3f) return 0f;
            return k * ((float)Math.Exp(-Math.Pow((a - 0.06f) / 0.04f, 2))
                + 0.65f * (float)Math.Exp(-Math.Pow((a - 0.18f) / 0.05f, 2)));
        }

        private float Sag(float x) => 9f * (float)Math.Exp(-Math.Pow((x - 40f) / 95f, 2)) - 3f;

        private void Sky(PxPainter p, float t, float f)
        {
            float k = f * 0.36f;
            if (k <= 0.01f) return;
            uint c = PxColor.Mix(_V[2], _V[3], 0.6f);
            var box = PxWeatherLib.MakeBox(FrameW, FrameOx, FrameOy, FrameH);
            PxWeatherLib.Pass(p, box, -170f, 9f, (x, y, o) =>
            {
                float d = Math.Abs(x - (BX0 + BX1) / 2f) / 230f;
                o.L = c;
                o.K = k * (0.2f + 0.8f * (float)Math.Pow(Math.Max(0f, 1f - d), 2.2f));
            });
        }

        private void Veil(PxPainter p, float t, float f)
        {
            var F = new PxWeatherLib.Field(_s + 11, 256, 128, new[] { 4, 8, 16 });
            float shift = (256f * 2f * t) / D;
            uint glow = PxColor.Mix(_C[3], _V[3], 0.5f);
            var box = PxWeatherLib.MakeBox(FrameW, FrameOx, FrameOy, FrameH);
            PxWeatherLib.Pass(p, box, -170f, -0.5f, (x, y, o) =>
            {
                float n = F.Sample((x - y * SLANT) * 1.9f - shift, y * 0.16f + 7f);
                float dens = PxMath.Clamp(0.45f + (n - 0.5f) * 2.6f);
                float lit = f * dens * 0.7f * Math.Max(0.25f, 1f - Math.Abs(x - BX1) / 220f);
                o.C = f > 0.05f ? PxColor.Mix(_C[1], glow, Math.Min(1f, lit)) : _C[1];
                o.A = 0.4f + 0.38f * dens;
                o.B = 1;
            });
        }

        private List<float[]> RollsRow(int j)
        {
            var Rw = Rows[j];
            var outp = new List<float[]>();
            for (int i = 0; i < Rw.N; i++)
            {
                float L = Rw.Life0 + PxMath.Rand(_s, j, i, 1) * (Rw.Life1 - Rw.Life0);
                float age = PxMath.Wrap(_t - PxMath.Rand(_s, j, i, 2) * D, D);
                if (age >= L) continue;
                float u = age / L, g = (float)Math.Pow(Math.Sin(Math.PI * u), 0.6);
                float rx = Rw.Rx[0] + PxMath.Rand(_s, j, i, 3) * (Rw.Rx[1] - Rw.Rx[0]);
                float ry = rx * Rw.Ry;
                float x = -200f + PxMath.Rand(_s, j, i, 4) * 400f + Rw.Drift * (age - L / 2f);
                outp.Add(new[] { x, ry * g * (0.6f + 0.4f * PxMath.Rand(_s, j, i, 5)), rx * (0.8f + 0.2f * g) });
            }
            return outp;
        }

        private void Deck(PxPainter q, float[,] srcs, bool lit)
        {
            var B = PxWeatherLib.MakeBox(FrameW, FrameOx, FrameOy, FrameH);
            var R = new List<List<float[]>> { RollsRow(0), RollsRow(1), RollsRow(2) };
            var F = new PxWeatherLib.Field(_s * 3 + 1, 256, 128);
            float drift = (256f * _t) / D;
            int n = Rows.Length;
            float mo = (float)Math.Pow(Math.Cos((Math.PI * _t) / D), 2);
            var RAMP = new uint[] { _C[0], _C[1], _C[2], _C[3], _C[4], _C[5], _C[6], _V[4], PxColor.White };
            var top = new float[n]; var bot = new float[n]; var bulge = new float[n];

            float LitAt(float x, float y)
            {
                float L = 0f;
                for (int s = 0; s < srcs.GetLength(0); s++)
                {
                    float d = (float)Math.Sqrt((x - srcs[s, 0]) * (x - srcs[s, 0]) + (y - srcs[s, 1]) * (y - srcs[s, 1]) * 2.25f) / srcs[s, 2];
                    if (d < 1) L += srcs[s, 3] * (1 - d) * (1 - d);
                }
                return Math.Min(1f, L);
            }

            for (int x = (int)B.X0; x < (int)B.X1; x++)
            {
                float cx = x + 0.5f;
                float low = -170f;
                for (int j = 0; j < n; j++)
                {
                    var Rw = Rows[j];
                    float und = (F.Sample(cx * 0.55f + j * 91, 3) * mo + F.Sample(cx * 0.55f + j * 91, 60) * (1 - mo) - 0.5f) * 2f;
                    float c = Rw.Base + Sag(cx) * (0.4f + j * 0.3f) + 7f * und
                        + Rw.Wob * 2f * (F.Sample(cx * 1.8f + j * 61 - drift * (0.5f - j * 0.1f), 20 + j * 17) - 0.5f);
                    float bump = 0f;
                    foreach (var b in R[j])
                    {
                        float dx = (cx - b[0]) / b[2];
                        if (dx * dx < 1) bump = Math.Max(bump, b[1] * (float)Math.Sqrt(1 - dx * dx));
                    }
                    top[j] = -999f; bot[j] = c + bump; bulge[j] = bump;
                    low = Math.Max(low, bot[j]);
                }
                float prev = -1, prevBot = -999f;
                for (int y = (int)B.Y0; y < low; y++)
                {
                    float cy = y + 0.5f;
                    int j = 0;
                    while (j < n && !(cy >= top[j] && cy < bot[j])) j++;
                    if (j >= n) { prev = -1; continue; }
                    if (j != prev) { if (prev >= 0 && prev < j) prevBot = cy; prev = j; }
                    var Rw = Rows[j];
                    float d = bot[j] - cy;
                    var tone = Rw.Tone;
                    float th = PxWeatherLib.Bayer(x, y);
                    int i;
                    if (d < 1) i = bulge[j] > 3 ? tone[3] : tone[3] - 1;
                    else if (cy - prevBot < 1.5f && j > 0) i = Math.Max(0, tone[0] - 1);
                    else if (d < 2 + bulge[j] * 0.25f + th * 2) i = tone[2];
                    else if (d < 6 + bulge[j] * 0.4f + th * 3) i = tone[1];
                    else
                    {
                        float nn = F.Sample(cx * 0.9f + j * 77 - drift * (0.6f - j * 0.12f), cy * 1.7f + j * 31);
                        i = tone[0] + (Rw.Tex && nn > 0.6f ? 1 : 0);
                    }
                    float lk = 0f;
                    if (lit)
                    {
                        float Lv = LitAt(cx, cy);
                        if (Lv > 0.02f)
                        {
                            i = Math.Min(8, i + (int)Math.Round(Lv * (d < 1 ? 4.4f : d < 4 ? 3.8f : 3.1f)));
                            lk = Lv;
                        }
                    }
                    if (Rw.Haze && lk == 0f && d >= 1) q.Blend(x, y, RAMP[Math.Max(0, i)], 0.75f);
                    else q.Px(x, y, RAMP[Math.Max(0, i)]);
                    if (lk > 0.03f) q.Light(x, y, _V[3], lk * (d < 3 ? 0.4f : 0.22f));
                }
            }
        }

        private void Rain(PxPainter q, float f, bool near)
        {
            int LitAt(float x)
            {
                float L = f * (0.3f + 0.7f * Math.Max(0f, 1f - Math.Abs(x - BX1) / 170f));
                return L > 0.45f ? 2 : L > 0.15f ? 1 : 0;
            }
            if (!near)
            {
                var BODYf = new[] { _C[4], _C[4], _C[5] };
                var HEADf = new[] { _C[5], _C[6], _C[6] };
                PxWeatherLib.Trips(_t, D, 300, _s * 7 + 1, 22, 28, (u, k, m, i) =>
                {
                    int j = PxMath.WrapInt(k, m);
                    float R(int n) => PxMath.Rand(_s * 7 + 1, i, j, n);
                    float stop = -14f - R(1) * 90f;
                    float y = -176f + (stop + 176f) * u;
                    float x = -170f + R(2) * 360f - (stop - y) * SLANT;
                    float L = 3f + R(3) * 2f;
                    float ux = SLANT / (float)Math.Sqrt(SLANT * SLANT + 1), uy = 1f / (float)Math.Sqrt(SLANT * SLANT + 1);
                    int lit = LitAt(x);
                    q.Line(x - ux * L, y - uy * L, x - ux * L * 0.4f, y - uy * L * 0.4f, BODYf[lit]);
                    q.Line(x - ux * L * 0.4f, y - uy * L * 0.4f, x, y, HEADf[lit]);
                });
                return;
            }
            var BODY = new[] { _C[6], _C[6], _V[4] };
            var HEAD = new[] { _C[7], PxColor.White, PxColor.White };
            var TAIL = new[] { _C[4], _C[5], _V[3] };
            PxWeatherLib.Trips(_t, D, 84, _s * 7 + 2, 30, 38, (u, k, m, i) =>
            {
                int j = PxMath.WrapInt(k, m);
                float R(int n) => PxMath.Rand(_s * 7 + 2, i, j, n);
                float z = 1f + R(1) * 4f;
                float y = -180f + (z + 180f) * u;
                float x = -175f + R(2) * 370f - (z - y) * SLANT;
                float L = 9f + R(3) * 5f;
                float ux = SLANT / (float)Math.Sqrt(SLANT * SLANT + 1), uy = 1f / (float)Math.Sqrt(SLANT * SLANT + 1);
                int lit = LitAt(x);
                q.Line(x - ux * L, y - uy * L, x - ux * L * 0.55f, y - uy * L * 0.55f, TAIL[lit]);
                q.Line(x - ux * L * 0.55f, y - uy * L * 0.55f, x - ux, y - uy, BODY[lit]);
                q.Px(x, y, HEAD[lit]);
                float dur = D / m, age = u * dur;
                if (age < 0.4f)
                {
                    int jp = PxMath.WrapInt(k - 1, m);
                    float zp = 1f + PxMath.Rand(_s * 7 + 2, i, jp, 1) * 4f;
                    float xp = -175f + PxMath.Rand(_s * 7 + 2, i, jp, 2) * 370f;
                    int litp = LitAt(xp);
                    var col = (litp != 0 ? PxColor.White : _C[7], new[] { _C[5], _C[6], _V[4] }[litp]);
                    PxWeatherLib.Splash(q, xp, zp, age, 0.25f + (zp - 1f) / 5.3f, col, PxMath.Rand(_s * 7 + 2, i, jp, 4));
                }
            });
        }

        private List<PxWeatherLib.TreeBranch> Channel()
        {
            var R = new PxMath.Rng(_s * 31 + 1);
            var P = PxWeatherLib.Tree(R, BX0, BY0, BX1, BY1, 0.26f, 0.18f, 1f, 0);
            var pts = P[0].Pts;
            float side = R.Sign();
            float[] us = { 0.2f, 0.38f, 0.55f };
            for (int i = 0; i < us.Length; i++)
            {
                int k = (int)Math.Floor(us[i] * (pts.Count - 1));
                var ax = pts[k][0]; var ay = pts[k][1];
                var bx = pts[Math.Min(pts.Count - 1, k + 3)][0]; var by = pts[Math.Min(pts.Count - 1, k + 3)][1];
                float a = (float)Math.Atan2(by - ay, bx - ax) + (i % 2 != 0 ? -side : side) * R.Range(0.6f, 1.0f);
                float l = R.Range(36, 56) * (1 - us[i] * 0.45f);
                P.AddRange(PxWeatherLib.Tree(R, ax, ay, ax + (float)Math.Cos(a) * l, ay + (float)Math.Sin(a) * l, 0.3f, 0.5f, 0.6f, 1));
            }
            return P;
        }

        private void Stroke(PxPainter q, List<PxWeatherLib.TreeBranch> paths, float k)
        {
            for (int pass = 0; pass < 3; pass++)
            {
                foreach (var p in paths)
                {
                    bool trunk = p.W >= 1f;
                    if (!trunk && (k < 0.4f || (pass == 0 && p.W < 0.5f))) continue;
                    for (int i = 0; i < p.Pts.Count - 1; i++)
                    {
                        float ax = p.Pts[i][0], ay = p.Pts[i][1];
                        float bx = p.Pts[i + 1][0], by = p.Pts[i + 1][1];
                        float l = Math.Max(1f, (float)Math.Sqrt((bx - ax) * (bx - ax) + (by - ay) * (by - ay)));
                        for (float d = 0; d <= l; d += 0.5f)
                        {
                            float x = ax + (bx - ax) * d / l, y = ay + (by - ay) * d / l;
                            if (pass == 0) q.Circle(x, y, trunk ? (k > 0.6f ? 2.3f : 1.7f) : 1.2f, k > 0.6f ? _V[2] : _V[1]);
                            else if (pass == 1) q.Circle(x, y, trunk ? (k > 0.6f ? 1.4f : 0.9f) : 0.6f, trunk ? _V[4] : _V[3]);
                            else if (trunk)
                            {
                                q.Px(x, y, k > 0.3f ? PxColor.White : _V[4]);
                                if (k > 0.85f) q.Px(x + 1, y, PxColor.White);
                            }
                            else if (p.W > 0.4f && k > 0.6f) q.Px(x, y, _V[4]);
                        }
                        if (pass == 0 && i % 3 == 0) q.Glow(ax, ay, trunk ? 18f : 8f, _V[3], (trunk ? 0.5f : 0.3f) * k * p.W);
                    }
                }
            }
        }

        private void Bolt(PxPainter q, float t)
        {
            var P1 = Channel();
            if (t < T1)
            {
                float reach = BY0 + (BY1 - BY0) * (float)Math.Pow(
                    Math.Floor(((t - T_LEAD) / (T1 - T_LEAD)) * 9) / 9, 1.25);
                foreach (var p in P1)
                {
                    for (int i = 0; i < p.Pts.Count - 1; i++)
                    {
                        float ay = p.Pts[i][1], by = p.Pts[i + 1][1];
                        if (by > reach) break;
                        q.Line(p.Pts[i][0], ay, p.Pts[i + 1][0], by, p.W >= 1 ? _V[2] : _V[1]);
                        if (i % 4 == 0) q.Glow(p.Pts[i][0], ay, 6f, _V[3], 0.22f * p.W);
                    }
                }
                return;
            }
            var P2 = new List<PxWeatherLib.TreeBranch> { P1[0] };
            var fresh = PxWeatherLib.Tree(new PxMath.Rng(_s * 31 + 2), BX0, BY0, BX1, BY1, 0.3f, 0.3f);
            for (int i = 1; i < Math.Min(fresh.Count, 3); i++) P2.Add(fresh[i]);
            int s = t >= T2 ? 2 : 1;
            float a = t - (s == 2 ? T2 : T1);
            float k = Env(t, s == 2 ? T2 : T1, s == 2 ? F2 : F1);
            var paths = s == 2 ? P2 : P1;
            if (k > 0) Stroke(q, paths, k);
            else if (a < 0.5f)
            {
                float g = 1 - a / 0.5f;
                foreach (var p in paths)
                    if (p.W >= 1f)
                        foreach (var pt in p.Pts) q.Dot(pt[0], pt[1], _V[1], g * 0.9f);
            }
        }

        private void Crawler(PxPainter q, float t)
        {
            float a = t - T_SHEET - 0.22f;
            if (a < 0 || a > 0.17f) return;
            var P = PxWeatherLib.Tree(new PxMath.Rng(_s * 7 + 3), -150f, -138f, -26f, -134f, 0.2f, 0.7f, 1f, 0);
            float reach = -150f + 130f * Math.Min(1f, ((int)Math.Floor(a * 30) + 1) / 3f);
            float k = a < 0.1f ? 1f : 0.5f;
            foreach (var p in P)
            {
                for (int i = 0; i < p.Pts.Count - 1; i++)
                {
                    float ax = p.Pts[i][0], ay = p.Pts[i][1];
                    float bx = p.Pts[i + 1][0], by = p.Pts[i + 1][1];
                    if (ax > reach) break;
                    q.Line(ax, ay, bx, by, p.W >= 1f && k > 0.6f ? _V[4] : _V[3]);
                    if (p.W >= 1f) q.Dot(ax, ay + 1, _V[2], k);
                    if (i % 3 == 0) q.Glow(ax, ay, 10f, _V[3], 0.35f * k * p.W);
                }
            }
        }

        private void Strike(PxPainter q, float t)
        {
            float a = t - T1;
            if (a < 0 || a > 1.8f) return;
            float k = FlashAt(t);
            if (k > 0)
            {
                int fr = (int)Math.Floor(t * 30f + 1e-3f);
                var Rc = new PxMath.Rng(_s * 977 + fr);
                for (int i = 0; i < 4; i++)
                {
                    float side = i % 2 != 0 ? 1 : -1;
                    float l = Rc.Range(10, 30) * (0.6f + 0.4f * k);
                    foreach (var br in PxWeatherLib.Tree(Rc, BX1 + side, BY1 - 1, BX1 + side * l, BY1 + Rc.Range(-2, 3), 0.35f, 0.5f, 0.6f, 1))
                    {
                        PxLightningLib.Trace(q, br.Pts, k > 0.6f && br.W > 0.5f ? _V[4] : _V[3]);
                        int mid = br.Pts.Count >> 1;
                        q.Glow(br.Pts[mid][0], br.Pts[mid][1], 8f, _V[3], 0.3f * k);
                    }
                }
                q.Circle(BX1, BY1 - 1, 2 + 3 * k, _V[4]);
                q.Circle(BX1, BY1 - 1, 1 + 2 * k, PxColor.White);
                q.Glow(BX1, BY1 - 12, 95f, _V[2], 0.55f * k);
                q.Glow(BX1, BY1 - 4, 40f, _V[3], 0.5f * k);
                q.Glow(BX1, BY1 - 2, 14f, PxColor.White, 0.6f * k);
            }
            var ps = new PxParticles(_s * 13 + 5, x => 4f,
                new[] { PxColor.White, _V[4], _V[3], _V[2] }, _V[2]);
            var R = ps.Rng;
            uint steam = PxColor.Mix(_C[4], _V[3], 0.3f);
            void Burst(int n, float pow)
            {
                for (int i = 0; i < n; i++)
                {
                    float an = -(float)Math.PI / 2f + R.Range(-1.35f, 1.35f);
                    float sp = R.Range(110, 420) * pow;
                    ps.Spawn(PxKind.Spark, BX1, BY1 - 1, (float)Math.Cos(an) * sp, (float)Math.Sin(an) * sp, R.Range(0.18f, 0.6f));
                }
                for (int i = 0; i < 6 * pow; i++)
                {
                    float sd = R.Sign();
                    ps.Spawn(PxKind.Vapour, BX1 + sd * R.Range(2, 8), BY1 - R.Range(1, 3),
                        sd * R.Range(30, 90), -R.Range(4, 16), R.Range(0.6f, 1.2f), steam, R.Range(2.5f, 4.5f), R.Range(0, 0.08f));
                }
            }
            Burst(48, 1);
            bool second = false;
            float tt = 0f, dt = 1f / 120f;
            while (tt + dt <= a)
            {
                if (!second && tt >= T2 - T1) { second = true; Burst(16, 0.7f); }
                ps.Update(dt);
                tt += dt;
            }
            ps.Draw(q);
            if (a < 1.6f) q.Glow(BX1, BY1, 16f, _V[2], 0.4f * (float)Math.Pow(1 - a / 1.6f, 2));
        }

        private void Floor(PxPainter q, float f)
        {
            var F = new PxWeatherLib.Field(_s + 3, 256, 128);
            var M = new PxWeatherLib.Field(_s + 4, 256, 128, new[] { 4, 8, 16 });
            float wind = (256f * 3f * _t) / D;
            var B = PxWeatherLib.MakeBox(FrameW, FrameOx, FrameOy, FrameH);
            PxWeatherLib.Pass(q, B, -14f, -0.5f, (x, y, o) =>
            {
                float m = M.Sample(x * 1.1f - wind, y * 4f + 9f) - 0.4f;
                if (m <= 0) return;
                o.C = f > 0.1f ? PxColor.Mix(_C[4], _V[3], f) : _C[4];
                o.A = Math.Min(0.3f, m * 0.9f) * (1 + y / 14f);
                o.B = 1;
            });
            PxWeatherLib.Pass(q, B, 0f, 9f, (x, y, o) =>
            {
                bool Pool(float yy) => F.Sample(x * 1.3f + 31, yy * 9) > 0.6f - yy * 0.006f;
                bool wet = Pool(y), lip = wet && !Pool(y - 1);
                o.B = 1; o.C = _C[1]; o.A = 0.5f;
                if (y < 1)
                {
                    o.C = F.Sample(x * 2, 50) > 0.5f ? _C[4] : _C[3];
                    o.A = 1; o.B = 0;
                }
                else if (wet)
                {
                    float d = Math.Abs(x - BX1) / 150f;
                    if (f > 0.06f)
                    {
                        o.C = (d < 0.25f && f > 0.5f) || lip ? _V[4] : _V[3];
                        o.A = PxMath.Clamp(f * (1.35f - d) * (lip ? 1.4f : 1f));
                        o.B = 0;
                    }
                    else { o.C = lip ? _C[5] : _C[3]; o.A = lip ? 1 : 0.7f; }
                    o.L = _V[3];
                    o.K = f * 0.25f * Math.Max(0f, 1 - d);
                }
            });
            if (f > 0.2f)
                for (int y = 1; y < 10; y++)
                    if (PxMath.Rand(y, (int)Math.Floor(_t * 30), 3) < 0.8f)
                        q.Dot(BX1 + (float)Math.Sin(y * 1.7f + _t * 40) * 1.2f, y, y < 4 ? PxColor.White : _V[4], f * (1.1f - y / 12f));
        }

        public void DrawBack(PxPainter p)
        {
            float t = ((float)Math.Round(_t * 3e4)) / 3e4f;
            var f = FlashAt(t);
            var sh = SheetAt(t);
            var far = Blink(t - T_FAR, 0.45f);
            var far2 = Blink(t - 0.9f, 0.3f);
            float lead = t > T_LEAD && t < T1 ? 0.25f + 0.2f * (float)Math.Sin(t * 70) : 0f;
            float pre = t > T_LEAD - 0.5f && t < T_LEAD ? 0.12f * (float)Math.Max(0, Math.Sin((t - T_LEAD) * 41)) : 0f;

            var srcs = new float[4, 4];
            int sc = 0;
            if (f + lead + pre > 0) { srcs[sc, 0] = BX0; srcs[sc, 1] = BY0 - 6; srcs[sc, 2] = 150; srcs[sc, 3] = f + lead * 0.5f + pre; sc++; }
            if (sh > 0) { srcs[sc, 0] = -96; srcs[sc, 1] = -146; srcs[sc, 2] = 120; srcs[sc, 3] = sh; sc++; }
            if (far > 0) { srcs[sc, 0] = 128; srcs[sc, 1] = -156; srcs[sc, 2] = 80; srcs[sc, 3] = far; sc++; }
            if (far2 > 0) { srcs[sc, 0] = -40; srcs[sc, 1] = -160; srcs[sc, 2] = 70; srcs[sc, 3] = far2; sc++; }

            Sky(p, t, f);
            if (sh > 0.05f)
            {
                var box = PxWeatherLib.MakeBox(FrameW, FrameOx, FrameOy, FrameH);
                PxWeatherLib.Pass(p, box, -170f, 0f, (x, y, o) =>
                {
                    float d = (float)Math.Sqrt((x + 96) * (x + 96) + (y + 150) * (y + 150) * 1.69f) / 170f;
                    if (d < 1) { o.L = _V[2]; o.K = sh * 0.3f * (1 - d) * (1 - d); }
                });
            }
            Veil(p, t, f);
            Rain(p, f, false);
            if (t > T_LEAD && t < T2 + 0.7f) Bolt(p, t);
            Deck(p, srcs, sc > 0);
            Crawler(p, t);
            Floor(p, f);
            Strike(p, t);
        }

        public void Draw(PxPainter p)
        {
            float t = ((float)Math.Round(_t * 3e4)) / 3e4f;
            Rain(p, FlashAt(t), true);
        }
    }
}
