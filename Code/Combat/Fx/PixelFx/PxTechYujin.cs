using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 余烬折壳·Ember Shell（px-tech-yujin）：濒死一层灰壳折下替挡，壳面余烬明灭。
    /// 六边形板投影成暗壳穹顶，板片反光、右侧来的轨迹撞击、波纹与裂纹分叉扫过，火花擦落、浮尘扬散。
    /// 184×104、原点 (76,84)、时长 2.4s 循环、30fps、地面底。
    /// 几何/两次打击时序/裂纹分叉/ghosts 框/seed/帧结构逐字复刻 <see cref="PxForceField"/>，只把蓝膜板换成灰褐暗壳，
    /// 火星保留暖烬；亮白只留给受击热点/闪点。壳层为几何投影，不读 actor 像素。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxTechYujin : IPxEffect
    {
        public const int FrameW = 184;
        public const int FrameH = 104;
        public const int FrameOx = 76;
        public const int FrameOy = 84;
        public const float Duration = 2.4f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-yujin", "余烬折壳·Ember Shell",
            184, 104, 76, 84, 2.4f, 30, "ground");

        private const float D = Duration;
        private const float Radius = 44f;
        private const float SA = 0.13f;
        private const float CA = 0.991514f;
        private const float G = 6.3f;
        private const float KY = 1.12f;
        private const float S3 = 1.732051f;

        private sealed class Shot
        {
            public float T, Lon, Lat;
            public bool Big;
            public float Nx, Ny, Nz;
        }

        private sealed class Cell
        {
            public int Q, R, Id, Gx, Gy;
            public float Hx, Hy, E, Corner;
            public float X, Y, Z, Lon, Lat;
            public float Rim, Sil;
            public bool Seam, Bevel;
        }

        private readonly uint[] _C, _SP;
        private readonly int _seed;
        private List<List<float[]>> _cracks;
        private List<Cell> _near, _far;
        private PxGhosts _ghosts;

        public PxTechYujin() : this(null, 5) { }

        public PxTechYujin(uint[] palette, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#1C1714"), PxColor.Hex("#4A3A30"), PxColor.Hex("#7A5A48"), PxColor.Hex("#A87A5C"),
                PxColor.Hex("#C89A72"), PxColor.Hex("#E8C8A0"), PxColor.Hex("#F4E4CC"), PxColor.Hex("#FFFFFF")
            };
            _C = PxColor.Fit(pal, 8);
            _SP = PxColor.Fit(new[]
            {
                PxColor.Hex("#fff3a6"), PxColor.Hex("#ffe26b"), PxColor.Hex("#ff8a2a"), PxColor.Hex("#f2561d")
            }, 4);
            _seed = seed;

            // 两次打击：重的一次裂壳，轻的一次被弹开
            var shots = new List<Shot>
            {
                new() { T = 0.42f, Lon = 0.66f, Lat = 0.62f, Big = true },
                new() { T = 1.5f, Lon = 0.95f, Lat = 0.26f, Big = false }
            };
            foreach (var s in shots)
            {
                s.Nx = (float)Math.Cos(s.Lat) * (float)Math.Sin(s.Lon);
                s.Ny = (float)Math.Sin(s.Lat);
                s.Nz = (float)Math.Cos(s.Lat) * (float)Math.Cos(s.Lon);
            }
            BuildShell(shots);
            BuildGhosts(shots);
        }

        // 轴向六边形格点：返回坐标、到边距离 e、到角距离 corner
        private static Cell HexCell(float gx, float gy)
        {
            float fq = (S3 / 3f) * gx - gy / 3f, fr = (2f / 3f) * gy, fs = -fq - fr;
            int q = (int)Math.Round(fq), r = (int)Math.Round(fr);
            int s = (int)Math.Round(fs);
            float dq = Math.Abs(q - fq), dr = Math.Abs(r - fr), ds = Math.Abs(s - fs);
            if (dq > dr && dq > ds) q = -r - s;
            else if (dr > ds) r = -q - s;
            float hx = S3 * (q + r / 2f), hy = 1.5f * r;
            float dx = gx - hx, dy = gy - hy, ax = Math.Abs(dx);
            float e = Math.Max(Math.Max(ax, Math.Abs(ax / 2f + (dy * S3) / 2f)), Math.Abs(ax / 2f - (dy * S3) / 2f)) / (S3 / 2f);
            float ang = (float)Math.Atan2(dy, dx) - (float)Math.PI / 6f;
            int k = (int)Math.Round(ang / ((float)Math.PI / 3f));
            float ca = (float)Math.PI / 6f + k * (float)Math.PI / 3f;
            return new Cell { Q = q, R = r, Hx = hx, Hy = hy, E = e,
                Corner = (float)Math.Sqrt((dx - (float)Math.Cos(ca)) * (dx - (float)Math.Cos(ca)) + (dy - (float)Math.Sin(ca)) * (dy - (float)Math.Sin(ca))) };
        }

        private float[] Project(float lon, float lat)
        {
            float X = (float)Math.Cos(lat) * (float)Math.Sin(lon), Y = (float)Math.Sin(lat), Z = (float)Math.Cos(lat) * (float)Math.Cos(lon);
            return new[] { Radius * X, -Radius * (Y * CA - Z * SA), Y * SA + Z * CA };
        }

        private void BuildShell(List<Shot> shots)
        {
            int N = (int)Math.Ceiling(Radius) + 1, W = 2 * N + 1;
            var near = new List<Cell>();
            var far = new List<Cell>();
            var ids = new[] { new Dictionary<int, int>(), new Dictionary<int, int>() };
            for (int y = -N; y <= (int)Math.Ceiling(Radius * SA) + 1; y++)
                for (int x = -N; x <= N; x++)
                {
                    float u = (x + 0.5f) / Radius, vy = -(y + 0.5f) / Radius, q = u * u + vy * vy;
                    if (q > 1f) continue;
                    float vz = (float)Math.Sqrt(1f - q);
                    foreach (var sv in new[] { 1, -1 })
                    {
                        float Y = vy * CA + sv * vz * SA, Z = -vy * SA + sv * vz * CA;
                        if (Y < 0f) continue;
                        float lon = (float)Math.Atan2(u, Z), lat = (float)Math.Asin(Math.Min(1f, Y));
                        var c = HexCell(lon * G, lat * G * KY);
                        c.X = u; c.Y = Y; c.Z = Z; c.Lon = lon; c.Lat = lat;
                        c.Id = c.Q * 1000 + c.R;
                        c.Gx = x; c.Gy = y;
                        c.Rim = 1f - vz;
                        c.Sil = (1f - (float)Math.Sqrt(q)) * Radius;
                        (sv > 0 ? near : far).Add(c);
                        ids[sv > 0 ? 0 : 1][(y + N) * W + x + N] = c.Id;
                    }
                }
            for (int side = 0; side < 2; side++)
            {
                var list = side == 0 ? near : far;
                int At(int x, int y) => ids[side].TryGetValue((y + N) * W + x + N, out int v) ? v : -1;
                foreach (var q in list)
                {
                    int r = At(q.Gx + 1, q.Gy), d = At(q.Gx, q.Gy + 1), l = At(q.Gx - 1, q.Gy), u = At(q.Gx, q.Gy - 1);
                    q.Seam = (r != -1 && r != q.Id) || (d != -1 && d != q.Id);
                    q.Bevel = !q.Seam && ((l != -1 && l != q.Id) || (u != -1 && u != q.Id));
                }
            }
            _near = near;
            _far = far;
        }

        private void BuildCracks(Shot s)
        {
            var rn = new PxMath.Rng(_seed * 13 + 5);
            var outp = new List<List<float[]>>();
            for (int i = 0; i < 5; i++)
            {
                float a = (i / 5f) * PxMath.TAU + rn.Range(-0.35f, 0.35f);
                float L = rn.Range(0.42f, 0.8f);
                var path = PxArc.Bolt(rn, s.Lon, s.Lat,
                    s.Lon + ((float)Math.Cos(a) * L) / (float)Math.Cos(s.Lat), s.Lat + (float)Math.Sin(a) * L, 0.2f, 4);
                var pts = new List<float[]>();
                for (int j = 0; j < path.Count; j++)
                {
                    float[] p = path[j];
                    if (p[1] < 0.03f || p[1] > 1.52f || Math.Abs(p[0]) > 1.5f) break;
                    pts.Add(new[] { p[0], p[1], 0f + ((1f - 0f) * j) / (path.Count - 1) });
                }
                outp.Add(pts);
                foreach (var f in PxArc.Forks(rn, path, rn.Int(0, 2), L * 0.5f, 0.25f, 0.9f))
                {
                    int j = path.FindIndex(q => q[0] == f[0][0] && q[1] == f[0][1]);
                    float u0 = Math.Max(0f, j) / (path.Count - 1);
                    var fp = new List<float[]>();
                    foreach (var p in f) fp.Add(new[] { p[0], p[1], u0 + 0.5f });
                    outp.Add(fp);
                }
            }
            _cracks = outp;
        }

        private bool Glints(int q, int r) => PxMath.Rand(_seed, q, r, 3) < 0.2f;

        private float GlintAt(int q, int r)
        {
            float g = PxMath.Rand(_seed, q, r) * 1.7f;
            return g < 1.4f ? 1f + g : g - 1.4f;
        }

        private void BuildGhosts(List<Shot> shots)
        {
            int W = FrameW - FrameOx;
            var g = new PxGhosts(D, _ => 0f, (x, y) => x >= -70f && x <= W - 6f && y >= -80f && y <= 14f,
                _SP);
            var rn = new PxMath.Rng(_seed);
            foreach (var s in shots)
            {
                var hp = Project(s.Lon, s.Lat);
                float hx = hp[0], hy = hp[1], n = s.Big ? 1f : 0.55f;
                for (int i = 0; i < 24 * n; i++)
                {
                    float a = (s.Big ? -0.9f : -0.55f) + rn.Range(-0.7f, 0.65f);
                    float sp = rn.Range(100f, 280f) * (0.7f + 0.3f * n);
                    g.Add(s.T + rn.Range(0f, 0.02f), PxKind.Spark, hx, hy, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 30f,
                        rn.Range(0.25f, 0.75f));
                }
                for (int i = 0; i < 7 * n; i++)
                {
                    float a = -0.9f + rn.Range(-1.2f, 1.2f), sp = rn.Range(30f, 90f);
                    g.Add(s.T + rn.Range(0f, 0.05f), PxKind.Mote, hx, hy, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 15f,
                        rn.Range(0.3f, 0.6f), rn.Pick(new[] { _C[5], _C[6], _C[4] }), 0.7f);
                }
                for (int i = 0; i < 3 * n; i++)
                    g.Add(s.T + 0.04f + i * 0.07f, PxKind.Star, hx + rn.Range(-6f, 6f), hy + rn.Range(-5f, 5f), 0f, -4f,
                        rn.Range(0.3f, 0.5f), _C[6], rn.Range(1f, 2f));
                for (int i = 0; i < 3 * n; i++)
                    g.Add(s.T + 0.03f + i * 0.04f, PxKind.Smoke, hx + 2f + rn.Range(-2f, 2f), hy - 1f, rn.Range(8f, 22f), rn.Range(-14f, -4f),
                        rn.Range(0.9f, 1.3f), PxColor.Hex("#6A5A4A"), rn.Range(2.2f, 3.4f));
            }
            for (int r = 0; r < 12; r++)
                for (int q = -14; q <= 14; q++)
                {
                    if (!Glints(q, r)) continue;
                    float lon = (S3 * (q + r / 2f)) / G, lat = (1.5f * r) / (G * KY);
                    var pr = Project(lon, lat);
                    if (pr[2] < 0.25f || lat < 0.15f || lat > 1.45f || Math.Abs(lon) > 1.3f) continue;
                    g.Add(GlintAt(q, r) + 0.03f, PxKind.Star, pr[0], pr[1], 0f, -3f, 0.4f, _C[6], 1.4f + PxMath.Rand(q, r, 9));
                }
            _ghosts = g;
        }

        private void DrawShell(PxPainter p, float t, bool near)
        {
            float ph = t / D;
            float sk = PxMath.Clamp((ph - 0.72f) / 0.26f);
            float scanLat = -0.2f + sk * 2f;
            float scanK = (float)Math.Sin(Math.PI * sk);
            var list = near ? _near : _far;
            foreach (var q in list)
            {
                float ff = q.Rim * q.Rim;
                float rp = 0f, hot = 0f;
                // 波纹/热点由两次打击推得（构造期 shots 未在字段留存，按常量重算方向）
                foreach (var s in ShotsConst())
                {
                    float age = PxScifiLib.Since(t, s.T, D);
                    if (age >= 1f) continue;
                    float dot = PxMath.Clamp(q.X * s.Nx + q.Y * s.Ny + q.Z * s.Nz, -1f, 1f);
                    float d = (float)Math.Acos(dot);
                    float f = 0.06f + 3.1f * age, k = (1f - age) * (s.Big ? 1f : 0.7f);
                    rp = Math.Max(rp, (float)Math.Exp(-((d - f) / 0.15f) * ((d - f) / 0.15f)) * k);
                    if (d < f) rp = Math.Max(rp, 0.22f * k * k * (1f - d / f));
                    float hr = s.Big ? 0.3f : 0.17f;
                    if (age < 0.55f && d < hr)
                        hot = Math.Max(hot, age < 0.07f && d < hr * 0.75f ? 2f : (float)Math.Pow(1f - age / 0.55f, 1.5f) * (1.1f - (0.6f * d) / hr));
                }
                float gl = 0f;
                if (Glints(q.Q, q.R))
                {
                    float a = PxScifiLib.Since(t, GlintAt(q.Q, q.R), D);
                    if (a < 0.45f) gl = 1f - a / 0.45f;
                }
                float sc = scanK * (float)Math.Exp(-(((q.Lat - scanLat) / 0.09f) * ((q.Lat - scanLat) / 0.09f)));

                if (!near)
                {
                    if (q.Seam) p.Blend(q.Gx + 0.5f, q.Gy + 0.5f, rp > 0.3f ? _C[5] : _C[3], PxMath.Clamp(0.18f + 0.25f * ff + 0.6f * rp + 0.3f * sc));
                    else p.Blend(q.Gx + 0.5f, q.Gy + 0.5f, _C[2], 0.04f + 0.06f * ff + 0.15f * rp);
                    continue;
                }
                if (q.Sil < 1.15f)
                {
                    float lit = -q.X * 0.55f + q.Y * 0.85f;
                    p.Px(q.Gx, q.Gy, rp > 0.4f || lit > 0.8f ? PxColor.White : lit > 0.3f ? _C[6] : _C[5]);
                    p.Light(q.Gx, q.Gy, _C[4], 0.3f);
                    continue;
                }
                if (hot >= 2f)
                {
                    p.Px(q.Gx, q.Gy, q.Seam ? _C[6] : PxColor.White);
                    continue;
                }
                if (q.Seam)
                {
                    float I = 0.12f + 0.5f * ff + 0.08f * (float)Math.Sin(q.Lon * 2.3f + q.Lat * 3f - ph * PxMath.TAU)
                        + (q.Corner < 0.32f ? 0.18f : 0f) + 0.9f * gl + 0.7f * sc + 1.3f * rp + hot;
                    uint c = gl > 0.6f || rp > 0.55f || hot > 0.5f ? PxColor.White : I > 0.8f ? _C[6] : I > 0.55f ? _C[5] : _C[4];
                    if (I > 0.36f) p.Px(q.Gx, q.Gy, c);
                    else p.Blend(q.Gx + 0.5f, q.Gy + 0.5f, c, 0.3f + I);
                    p.Light(q.Gx, q.Gy, _C[4], 0.04f + 0.08f * I);
                }
                else
                {
                    float a = 0.05f + 0.34f * ff * q.Rim + 0.1f * (float)Math.Pow(q.E, 4) + (q.Bevel ? 0.12f + 0.2f * ff : 0f)
                        + 0.35f * gl + 0.1f * sc + 0.3f * rp + 0.6f * hot;
                    uint c = hot > 0.6f ? PxColor.White : hot > 0.3f || gl > 0.5f ? _C[6] : rp > 0.4f || q.Bevel ? _C[5] : ff > 0.5f ? _C[4] : _C[3];
                    p.Blend(q.Gx + 0.5f, q.Gy + 0.5f, c, PxMath.Clamp(a));
                    if (rp > 0.1f || hot > 0f || gl > 0f) p.Light(q.Gx, q.Gy, _C[4], 0.06f * (rp + hot + gl));
                }
            }
        }

        private List<Shot> ShotsConst()
        {
            var shots = new List<Shot>
            {
                new() { T = 0.42f, Lon = 0.66f, Lat = 0.62f, Big = true },
                new() { T = 1.5f, Lon = 0.95f, Lat = 0.26f, Big = false }
            };
            foreach (var s in shots)
            {
                s.Nx = (float)Math.Cos(s.Lat) * (float)Math.Sin(s.Lon);
                s.Ny = (float)Math.Sin(s.Lat);
                s.Nz = (float)Math.Cos(s.Lat) * (float)Math.Cos(s.Lon);
            }
            return shots;
        }

        private void DrawFoot(PxPainter p, float t, bool near)
        {
            var keep = new Func<float, bool>(g => Math.Sin(g) >= 0 == near);
            PxSim.Band(p, 0f, 0f, Radius + 1f, SA, 2f, 1f, new[] { _C[1], _C[3], _C[5], _C[6] }, keep);
            for (int i = 0; i < 10; i++)
            {
                float g = (i / 10f) * PxMath.TAU + 0.31f;
                if (!keep(g)) continue;
                float x = (float)Math.Cos(g) * (Radius - 0.5f), y = (float)Math.Sin(g) * Radius * SA;
                float k = 0.5f + 0.5f * (float)Math.Cos(PxMath.TAU * (2f * (t / D) - i / 10f));
                p.Px(x - 1f, y, _C[2]);
                p.Px(x + 1f, y, _C[2]);
                p.Px(x, y, k > 0.6f ? PxColor.White : _C[5]);
                p.Glow(x, y, 6f + 4f * k, _C[4], (near ? 0.25f : 0.15f) * (0.4f + k));
            }
        }

        public void Update(float dt) { _t += dt; }

        private float _t;

        public void DrawBack(PxPainter p)
        {
            for (float x = -Radius; x <= Radius; x += Radius / 3f) p.Glow(x, -1f, 22f, _C[3], 0.1f);
            DrawFoot(p, _t, false);
            DrawShell(p, _t, false);
        }

        public void Draw(PxPainter p)
        {
            float t = _t;
            int W = FrameW - FrameOx;
            DrawShell(p, t, true);
            DrawFoot(p, t, true);

            var shots = ShotsConst();
            foreach (var s in shots)
            {
                float age = PxScifiLib.Since(t, s.T, D);
                var hp = Project(s.Lon, s.Lat);
                float hx = hp[0], hy = hp[1], n = s.Big ? 1f : 0.6f;

                if (s.Big && age < 0.9f)
                {
                    if (_cracks == null) BuildCracks(s);
                    float fade = 1f - PxMath.Smooth(0.35f, 0.9f, age);
                    float reach = PxMath.Clamp(age / 0.09f);
                    foreach (var c in _cracks)
                        for (int i = 1; i < c.Count; i++)
                        {
                            var p0 = c[i - 1]; var p1 = c[i];
                            float x0 = p0[0], y0 = p0[1], f0 = p0[2], x1 = p1[0], y1 = p1[1], f1 = p1[2], u = p1[2];
                            if (u > reach || f0 < 0.05f || f1 < 0.05f) continue;
                            float k = fade * (1.2f - u * 0.4f);
                            // 暗边一层，再亮芯一层
                            if (age < 0.32f)
                                foreach (var off in new[] { new[] { 1f, 0f }, new[] { -1f, 0f }, new[] { 0f, 1f }, new[] { 0f, -1f } })
                                    p.Line(x0 + off[0], y0 + off[1], x1 + off[0], y1 + off[1],
                                        age < 0.12f ? _C[6] : _C[5], k * (1f - age / 0.32f));
                            p.Line(x0, y0, x1, y1, age < 0.12f + u * 0.08f ? PxColor.White : age < 0.3f + u * 0.1f ? _C[6] : _C[5], k);
                            if (i % 3 == 0) p.Glow(x1, y1, 6f, _C[4], 0.35f * fade * (1f - u * 0.5f));
                        }
                }

                // 右侧入轨的轨迹
                float tk = (t - (s.T - 0.1f)) / 0.1f;
                if (tk >= 0f && tk < 1f)
                {
                    float sx = W - 3, sy = hy - 12f, L = (float)Math.Sqrt((sx - hx) * (sx - hx) + (sy - hy) * (sy - hy));
                    void Pos(float d, out float px, out float py)
                    {
                        px = sx + ((hx - sx) * Math.Max(0f, d)) / L;
                        py = sy + ((hy - sy) * Math.Max(0f, d)) / L;
                    }
                    float h = L * tk;
                    float x, y, x2, y2, x7, y7, x16, y16;
                    Pos(h, out x, out y); Pos(h - 2, out x2, out y2); Pos(h - 7, out x7, out y7); Pos(h - 16, out x16, out y16);
                    p.Line(x16, y16, x7, y7, _SP[3]);
                    p.Line(x7, y7, x2, y2, _SP[1]);
                    p.Line(x2, y2, x, y, _SP[0]);
                    p.Px(x, y, PxColor.White);
                    p.Glow(x, y, 9f, _SP[1], 0.55f);
                }

                if (age < 0.14f) PxSim.Sparkle(p, hx, hy, (7f * (1f - age / 0.14f) + 1f) * n, _C[6], _C[5], 0.4f);
                PxScifiLib.Flash(p, t, s.T, hx, hy, 56f * n, _C[4], 0.45f, 0.45f);
                PxScifiLib.Flash(p, t, s.T, hx, hy, 12f, PxColor.White, 0.5f * n, 0.08f);
                PxScifiLib.Flash(p, t, s.T, hx + 3f, hy, 22f, _SP[1], 0.4f * n, 0.15f);
            }

            float a0 = PxScifiLib.Since(t, shots[0].T, D);
            p.Glow(0f, -Radius * 0.45f, Radius * 1.3f, _C[3], 0.11f + 0.1f * Math.Max(0f, 1f - a0 * 2f));
            _ghosts.At(t).Draw(p);
        }
    }
}
