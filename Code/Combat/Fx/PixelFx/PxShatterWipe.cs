using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 碎玻璃擦除（上游 src/fx/transitions/shatter-wipe.js 移植）：一块深色玻璃从天落下、两次回弹；
    /// 冲击点白闪，裂纹沿放射棱线与环纹跑开，随后整块炸成绕轴翻滚的玻璃楔片，受光棱边发亮、前缘反光，脱落下坠。
    /// 320×180、原点 (0,0)、时长 2.8s、30fps、夜空底。
    /// 冲击闪光、放射裂纹、碎碴、棱边冷光改编自 Sprite Fusion 开源冰裂（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxShatterWipe : IPxEffect
    {
        public const int FrameW = PxTransitionsLib.W;
        public const int FrameH = PxTransitionsLib.H;
        public const int FrameOx = 0;
        public const int FrameOy = 0;
        public const float Duration = 2.8f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("shatter-wipe", "碎玻璃擦除",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "sky");

        private const float LAND = 0.55f, REST = 0.3f, CRACK = 1.32f, BREAK = 1.62f, WAVE = 520f;
        private const float GP = (2f * FrameH) / (LAND * LAND);
        private const float LX = -0.6f, LY = -0.8f;
        private static readonly float[] L3 = { -0.42f, -0.56f, 0.71f };

        private sealed class Bounce { public float T0, V, T; }
        private sealed class Crack { public int X, Y; public float T0; }
        private sealed class Cell
        {
            public List<float[]> Pts, Lp;
            public float Cx, Cy, D, R, Tb;
            public bool Broke, Gone, EdgeOn;
            public float Vx, Vy, A, Va, Phi, Vphi, Psi, Z, Vz, G;
        }

        private readonly uint[] _C;
        private readonly uint _ink;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxBits _bits;
        private readonly PxLights _lights;
        private readonly List<Bounce> _bounces;
        private readonly List<Crack> _cracks;
        private readonly List<Cell> _cells;
        private readonly float _ix, _iy;
        private float _t;
        private int _bounce = -1;
        private bool _struck, _burst;

        public PxShatterWipe() : this(null, 2) { }

        public PxShatterWipe(uint[] palette = null, int seed = 2)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#0c1430"), PxColor.Hex("#162c5c"), PxColor.Hex("#1f4f94"), PxColor.Hex("#2f7fcc"),
                PxColor.Hex("#58b4ec"), PxColor.Hex("#9bdcff"), PxColor.Hex("#d8f4ff"), PxColor.White
            };
            _C = PxColor.Fit(pal, 8);
            _ink = PxColor.Hex("#0b0a10");
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, haze: _C[5], sparks: new[] { _C[7], _C[6], _C[5], _C[4] });
            _bits = new PxBits(x => 0f);
            _lights = new PxLights();

            _bounces = new List<Bounce>();
            float t0 = LAND, v = GP * LAND * REST;
            for (int k = 0; k < 3; k++)
            {
                float T = 2f * v / GP;
                _bounces.Add(new Bounce { T0 = t0, V = v, T = T });
                t0 += T; v *= REST;
            }

            var pat = BuildPattern();
            _ix = pat.Ix; _iy = pat.Iy;
            _cracks = pat.Cracks;
            _cells = pat.Cells;
        }

        private sealed class Pattern { public float Ix, Iy; public List<Crack> Cracks; public List<Cell> Cells; }

        private Pattern BuildPattern()
        {
            var Ix = FrameW * _r.Range(0.4f, 0.6f);
            var Iy = FrameH * _r.Range(0.36f, 0.54f);
            int NR = 13;
            float[] RING = { 0, 9, 21, 37, 58, 86, 122, 168, 232 };
            var ang = new float[NR]; var speed = new float[NR];
            for (int i = 0; i < NR; i++)
            {
                ang[i] = ((i + _r.Range(-0.3f, 0.3f)) / NR) * PxMath.TAU;
                speed[i] = _r.Range(800, 1300);
            }
            var V = new List<List<float[]>>();
            for (int i = 0; i < NR; i++)
            {
                var row = new List<float[]> { new[] { Ix, Iy } };
                for (int j = 1; j < RING.Length; j++)
                {
                    float rr = RING[j] * _r.Range(0.84f, 1.16f);
                    float aa = ang[i] + _r.Range(-0.07f, 0.07f);
                    row.Add(new[] { Ix + (float)Math.Cos(aa) * rr, Iy + (float)Math.Sin(aa) * rr });
                }
                V.Add(row);
            }

            List<float[]> Jag(float[] A, float[] Bp)
            {
                float dx = Bp[0] - A[0], dy = Bp[1] - A[1];
                float L = (float)Math.Sqrt(dx * dx + dy * dy);
                if (L < 1f) L = 1f;
                int n = L > 18 ? 2 : 1;
                var outp = new List<float[]> { A };
                for (int k = 1; k <= n; k++)
                {
                    float f = k / (n + 1f) + _r.Range(-0.08f, 0.08f);
                    float off = _r.Range(-1, 1) * Math.Min(3f, L * 0.07f);
                    outp.Add(new[] { A[0] + dx * f - (dy / L) * off, A[1] + dy * f + (dx / L) * off });
                }
                outp.Add(Bp);
                return outp;
            }

            var rad = new List<List<List<float[]>>>();
            var ring = new List<List<List<float[]>>>();
            for (int i = 0; i < NR; i++)
            {
                var rr = new List<List<float[]>>();
                var rg = new List<List<float[]>>();
                for (int j = 0; j < RING.Length; j++)
                {
                    if (j < V[i].Count - 1) rr.Add(Jag(V[i][j], V[i][j + 1]));
                    else rr.Add(null);
                    rg.Add(j > 0 ? Jag(V[i][j], V[(i + 1) % NR][j]) : null);
                }
                rad.Add(rr); ring.Add(rg);
            }

            var keep = new bool[NR, RING.Length];
            for (int i = 0; i < NR; i++)
                for (int j = 0; j < RING.Length; j++)
                    keep[i, j] = j <= 2 || j == RING.Length - 1 || _r.Chance(0.78f - 0.07f * j);

            var cracks = new List<Crack>();
            float Reach(int i, float x, float y) => CRACK + (float)Math.Sqrt((x - Ix) * (x - Ix) + (y - Iy) * (y - Iy)) / speed[i];
            void Trace(List<float[]> pts, Func<float, float, float> when)
            {
                for (int k = 1; k < pts.Count; k++)
                {
                    float ax = pts[k - 1][0], ay = pts[k - 1][1], bx = pts[k][0], by = pts[k][1];
                    int n = (int)Math.Ceiling((float)Math.Sqrt((bx - ax) * (bx - ax) + (by - ay) * (by - ay)) * 2);
                    for (int s = 0; s < n; s++)
                    {
                        float x = ax + (bx - ax) * s / n, y = ay + (by - ay) * s / n;
                        if (x >= 0 && y >= 0 && x < FrameW && y < FrameH)
                            cracks.Add(new Crack { X = (int)Math.Floor(x), Y = (int)Math.Floor(y), T0 = when(x, y) });
                    }
                }
            }
            for (int i = 0; i < NR; i++)
                for (int j = 0; j < rad[i].Count; j++)
                    if (rad[i][j] != null) Trace(rad[i][j], (x, y) => Reach(i, x, y));
            for (int i = 0; i < NR; i++)
                for (int j = 1; j < RING.Length - 1; j++)
                {
                    if (!keep[i, j]) continue;
                    int i2 = (i + 1) % NR;
                    var e = ring[i][j];
                    float start = Math.Max(Reach(i, V[i][j][0], V[i][j][1]), Reach(i2, V[i2][j][0], V[i2][j][1])) + _r.Range(0.02f, 0.07f);
                    float ax = e[0][0], ay = e[0][1];
                    Trace(e, (x, y) => start + (float)Math.Sqrt((x - ax) * (x - ax) + (y - ay) * (y - ay)) / 420f);
                }
            cracks.Sort((a, b) => a.T0.CompareTo(b.T0));

            var cells = new List<Cell>();
            for (int i = 0; i < NR; i++)
                for (int j = 0, jb; j < RING.Length - 1; j = jb + 1)
                {
                    for (jb = j; jb < RING.Length - 1 && !keep[i, jb + 1]; jb++) ;
                    if (jb >= RING.Length - 1) continue;
                    int i2 = (i + 1) % NR;
                    List<float[]> Side(int r)
                    {
                        var outp = new List<float[]>();
                        for (int k = j; k <= jb; k++)
                        {
                            var e = rad[r][k];
                            if (e == null) continue;
                            if (k > j) outp.AddRange(e.GetRange(1, e.Count - 1));
                            else outp.AddRange(e);
                        }
                        return outp;
                    }
                    var pts = new List<float[]>();
                    pts.AddRange(Side(i));
                    var top = ring[i][jb + 1];
                    if (top != null) pts.AddRange(top.GetRange(1, top.Count - 1));
                    var s2 = Side(i2);
                    s2.Reverse();
                    if (s2.Count > 1) pts.AddRange(s2.GetRange(1, s2.Count - 1));
                    if (j > 0)
                    {
                        var mid = ring[i][j];
                        if (mid != null) { var rev = new List<float[]>(mid); rev.Reverse(); pts.AddRange(rev.GetRange(1, rev.Count - 2)); }
                    }
                    else if (pts.Count > 0) pts.RemoveAt(pts.Count - 1);

                    float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue;
                    foreach (var q in pts)
                    {
                        x0 = Math.Min(x0, q[0]); y0 = Math.Min(y0, q[1]);
                        x1 = Math.Max(x1, q[0]); y1 = Math.Max(y1, q[1]);
                    }
                    if (x1 < 0 || y1 < 0 || x0 >= FrameW || y0 >= FrameH) continue;
                    float cx = (PxMath.Clamp(x0, 0, FrameW) + PxMath.Clamp(x1, 0, FrameW)) / 2f;
                    float cy = (PxMath.Clamp(y0, 0, FrameH) + PxMath.Clamp(y1, 0, FrameH)) / 2f;
                    float d = (float)Math.Sqrt((cx - Ix) * (cx - Ix) + (cy - Iy) * (cy - Iy));
                    float r = (float)Math.Sqrt((x1 - x0) * (x1 - x0) + (y1 - y0) * (y1 - y0)) / 2f;
                    var lp = new List<float[]>();
                    foreach (var q in pts) lp.Add(new[] { q[0] - cx, q[1] - cy });
                    cells.Add(new Cell
                    {
                        Pts = pts, Lp = lp, Cx = cx, Cy = cy, D = d, R = r,
                        Tb = BREAK + d / WAVE + _r.Range(0, 0.04f)
                    });
                }
            return new Pattern { Ix = Ix, Iy = Iy, Cracks = cracks, Cells = cells };
        }

        private float PaneY(float t)
        {
            if (t < LAND) return -FrameH + 0.5f * GP * t * t;
            foreach (var b in _bounces)
                if (t < b.T0 + b.T) return -(b.V * (t - b.T0) - 0.5f * GP * (t - b.T0) * (t - b.T0));
            return 0f;
        }

        private void Splinters(float x, float y, int n, float vx, float vy, float spread, float sp0, float sp1)
        {
            for (int i = 0; i < n; i++)
            {
                float a = (float)Math.Atan2(vy, vx) + _r.Range(-spread, spread);
                float sp = _r.Range(sp0, sp1);
                float life = Math.Min(_r.Range(0.6f, 1.2f), Duration - 0.05f - _t);
                if (life > 0.2f)
                    _bits.Add(new PxBit
                    {
                        Kind = PxBitKind.Shard, X = (int)Math.Round(x), Y = (int)Math.Round(y),
                        VX = (float)Math.Cos(a) * sp, VY = (float)Math.Sin(a) * sp,
                        G = 0.8f, Drag = 0.6f, Life = life, A = _r.Range(0, PxMath.TAU),
                        VA = _r.Range(-20, 20), S = _r.Range(1.5f, 3.5f),
                        Col = _r.Pick(new[] { _C[7], _C[6], _C[5] })
                    });
            }
        }

        private void Glint(float x, float y, float s = 1.8f)
        {
            _ps.Spawn(PxKind.Star, x, y, _r.Range(-8, 8), _r.Range(-10, 4),
                Math.Min(_r.Range(0.3f, 0.6f), Duration - 0.05f - _t),
                _r.Chance(0.5f) ? PxColor.White : _C[6], s);
        }

        public void Update(float dt)
        {
            _t += dt;
            float t = _t;

            while (_bounce + 1 < _bounces.Count && t >= _bounces[_bounce + 1].T0)
            {
                var b = _bounces[++_bounce];
                float k = b.V / _bounces[0].V;
                if (k < 0.05f) continue;
                for (int i = 0; i < 5; i++)
                    _lights.Add(FrameW * (i + 0.5f) / 5f, FrameH - 2, 70, _C[5], 0.5f * k, 0.35f);
                Splinters(4, FrameH - 1, (int)Math.Round(26 * k), _r.Range(-0.4f, 0.4f), -1, 0.5f, 120 * k, 330 * k);
                for (int i = 0; i < (int)Math.Round(9 * k); i++) Glint(_r.Range(8, FrameW - 8), FrameH - _r.Range(2, 10));
            }

            if (!_struck && t >= CRACK)
            {
                _struck = true;
                _lights.Add(_ix, _iy, 90, _C[5], 0.8f, 0.35f);
                _lights.Add(_ix, _iy, 34, PxColor.White, 0.9f, 0.1f);
                Splinters(_ix, _iy, 16, 0, -1, (float)Math.PI, 60, 240);
                for (int i = 0; i < 5; i++)
                    _ps.Spawn(PxKind.Vapour, _ix, _iy, _r.Range(-40, 40), _r.Range(-40, 30),
                        _r.Range(0.35f, 0.6f), _C[6], _r.Range(2, 3.5f));
            }

            if (t > CRACK && t < BREAK && _r.Chance(0.12f) && _cracks.Count > 0)
            {
                var c = _cracks[_r.Int(0, _cracks.Count - 1)];
                if (c.T0 < t) Glint(c.X, c.Y, _r.Range(0.6f, 1.6f));
            }

            if (!_burst && t >= BREAK)
            {
                _burst = true;
                _lights.Add(_ix, _iy, 170, _C[4], 0.55f, 0.5f);
                _lights.Add(_ix, _iy, 60, PxColor.White, 0.8f, 0.14f);
                Splinters(_ix, _iy, 46, 0, -1, (float)Math.PI, 90, 340);
                for (int i = 0; i < 14; i++)
                {
                    float a = _r.Range(0, PxMath.TAU), sp = _r.Range(30, 110);
                    _ps.Spawn(PxKind.Vapour, _ix + (float)Math.Cos(a) * 4, _iy + (float)Math.Sin(a) * 4,
                        (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, _r.Range(0.45f, 0.8f),
                        _r.Chance(0.6f) ? _C[6] : _C[5], _r.Range(3, 6));
                }
            }

            foreach (var s in _cells)
            {
                if (!s.Broke && t >= s.Tb)
                {
                    s.Broke = true;
                    float dx = s.Cx - _ix, dy = s.Cy - _iy, d = (float)Math.Sqrt(dx * dx + dy * dy);
                    if (d < 1f) d = 1f;
                    float sp = _r.Range(40, 130) * (1.15f - Math.Min(1f, s.D / 260f));
                    s.Vx = (dx / d) * sp + _r.Range(-15, 15);
                    s.Vy = (dy / d) * sp * 0.6f - _r.Range(20, 90);
                    s.A = 0;
                    s.Va = _r.Range(-2.5f, 2.5f) * (1f + 20f / (s.R + 10f));
                    s.Phi = 0; s.Vphi = _r.Sign() * _r.Range(3, 9);
                    s.Psi = _r.Range(0, PxMath.TAU); s.Z = 0; s.Vz = _r.Range(0.25f, 0.7f);
                    s.G = _r.Range(0.85f, 1.1f);
                    s.EdgeOn = false;
                    Splinters(s.Cx, s.Cy, s.R > 24 ? 4 : 2, s.Vx, s.Vy, 1.2f, 60, 220);
                    if (_r.Chance(0.15f)) Glint(s.Cx + _r.Range(-4, 4), s.Cy + _r.Range(-4, 4));
                }
                if (!s.Broke || s.Gone) continue;
                s.Vy += 950f * s.G * dt;
                s.Vx -= s.Vx * 0.3f * dt;
                s.Cx += s.Vx * dt; s.Cy += s.Vy * dt;
                s.A += s.Va * dt; s.Phi += s.Vphi * dt; s.Z += s.Vz * dt;
                bool on = Math.Abs((float)Math.Cos(s.Phi)) < 0.2f;
                if (on && !s.EdgeOn && t < Duration - 0.3f) Glint(s.Cx, s.Cy, _r.Range(1.4f, 2.6f));
                s.EdgeOn = on;
                if (s.Cy - s.R / (1 + s.Z) > FrameH + 2) s.Gone = true;
            }

            _ps.Update(dt);
            _bits.Update(dt);
            _lights.Update(dt);
        }

        private void DrawShard(PxPainter p, Cell s, bool still)
        {
            List<float[]> pts;
            uint face = _ink;
            bool sliver = false;
            float gl = 0f;
            if (still) { pts = s.Pts; }
            else
            {
                float cp = (float)Math.Cos(s.Phi), sp = (float)Math.Sin(s.Phi);
                float ci = (float)Math.Cos(s.Psi), si = (float)Math.Sin(s.Psi);
                float ca = (float)Math.Cos(s.A), sa = (float)Math.Sin(s.A);
                float k = 1f / (1f + s.Z);
                pts = new List<float[]>();
                foreach (var q in s.Lp)
                {
                    float u = q[0] * ci + q[1] * si;
                    float v = (-q[0] * si + q[1] * ci) * cp;
                    float qx = u * ci - v * si, qy = u * si + v * ci;
                    pts.Add(new[] { s.Cx + (qx * ca - qy * sa) * k, s.Cy + (qx * sa + qy * ca) * k });
                }
                float nx0 = si * sp, ny0 = -ci * sp, nz = cp;
                float nx = nx0 * ca - ny0 * sa, ny = nx0 * sa + ny0 * ca;
                float dd = Math.Abs(nx * L3[0] + ny * L3[1] + nz * L3[2]);
                gl = (float)Math.Pow(dd, 6);
                float graze = PxMath.Clamp(1f - Math.Abs(cp) / 0.3f);
                graze *= graze;
                face = PxColor.Mix(PxColor.Mix(_ink, _C[2], 0.12f + 0.4f * gl), _C[3], 0.55f * graze);
                sliver = Math.Abs(cp) < 0.2f;
                if (Math.Abs(cp) * s.R < 1.5f) face = _C[5];
            }
            PxTransitionsLib.FillConvex(p, pts, face);

            float a2 = 0;
            for (int i = 0, j = pts.Count - 1; i < pts.Count; j = i++)
                a2 += pts[j][0] * pts[i][1] - pts[i][0] * pts[j][1];
            int sg = a2 > 0 ? 1 : -1;
            for (int i = 0, j = pts.Count - 1; i < pts.Count; j = i++)
            {
                float ax = pts[j][0], ay = pts[j][1], bx = pts[i][0], by = pts[i][1];
                float dx = bx - ax, dy = by - ay, L = (float)Math.Sqrt(dx * dx + dy * dy);
                if (L < 0.5f) continue;
                float mx = (dy / L) * sg, my = (-dx / L) * sg;
                float el = mx * LX + my * LY;
                if (still) { p.Line(ax, ay, bx, by, el > 0 ? _C[5] : _C[4]); continue; }
                if (el > 0.2f || sliver)
                {
                    p.Line(ax - mx, ay - my, bx - mx, by - my, _C[4]);
                    p.Line(ax, ay, bx, by, gl > 0.5f || sliver ? PxColor.White : _C[6]);
                    p.Glow((ax + bx) / 2, (ay + by) / 2, Math.Min(12, 4 + L * 0.3f), _C[5], 0.12f + 0.3f * gl);
                }
                else p.Line(ax, ay, bx, by, el > -0.3f ? _C[4] : _C[2]);
            }
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            float t = _t;
            if (t < BREAK)
            {
                float yb = PaneY(t) + FrameH;
                int r1 = Math.Min(FrameH, (int)Math.Floor(yb));
                if (r1 > 0)
                {
                    p.Rect(0, 0, FrameW, r1, _ink);
                    float shine = 1f - PxMath.Smooth(0.98f, 1.22f, t);
                    float y0 = yb - FrameH;
                    if (shine > 0)
                    {
                        var refl = new[] { new[] { 0f, 16f, 0.05f }, new[] { 22f, 3f, 0.1f }, new[] { 30f, 1f, 0.12f } };
                        foreach (var R in refl)
                            for (int y = 0; y < r1; y++)
                            {
                                float xc = FrameW * 0.18f + R[0] + (FrameH - (y - y0)) * 0.7f;
                                for (int x = Math.Max(0, (int)Math.Floor(xc - R[1] / 2));
                                    x < Math.Min(FrameW, (int)Math.Ceiling(xc + R[1] / 2)); x++)
                                    p.Blend(x + 0.5f, y + 0.5f, _C[6], R[2] * shine);
                            }
                        int st = shine > 0.66f ? 0 : shine > 0.33f ? 1 : 2;
                        var edge = new (int dy, uint c)[]
                        {
                            (1, _C[6 - st * 2]), (2, _C[4 - st]), (3, _C[Math.Max(1, 2 - st)])
                        };
                        foreach (var e in edge)
                        {
                            if (r1 - e.dy >= 0 && r1 - e.dy < FrameH) p.Rect(0, r1 - e.dy, FrameW, 1, e.c);
                        }
                        float gx = FrameW * PxMath.Clamp(t / (LAND + 0.25f)) * 1.2f - 20f;
                        for (int x = 0; x < FrameW; x++)
                        {
                            float k = Math.Max(0, 1 - Math.Abs(x - gx) / 28f);
                            if (k > 0 && r1 - 1 < FrameH)
                            {
                                p.Px(x, r1 - 1, k > 0.5f ? PxColor.White : _C[6]);
                                p.Light(x, r1 - 1, _C[6], 0.5f * k);
                            }
                            for (int d = 0; d < 14 && r1 + d < FrameH; d++)
                                p.Light(x, r1 + d, _C[5], 0.3f * shine * (float)Math.Pow(1 - d / 14f, 2) * (0.6f + 0.8f * k));
                        }
                        if (t < LAND + 0.25f && gx > 0 && gx < FrameW && r1 - 1 < FrameH)
                            PxSim.Sparkle(p, gx, r1 - 1, 6, _C[6], _C[4], 0.5f);
                    }
                }

                if (t >= CRACK)
                {
                    foreach (var c in _cracks)
                    {
                        if (c.T0 > t) break;
                        float age = t - c.T0;
                        if (c.X + 1 < FrameW && c.Y + 1 < FrameH) p.Px(c.X + 1, c.Y + 1, _C[1]);
                        p.Px(c.X, c.Y, age < 0.04f ? PxColor.White : age < 0.18f ? _C[6] : _C[5]);
                        if (age < 0.3f) p.Light(c.X, c.Y, _C[5], 0.55f * (1f - age / 0.3f));
                    }
                    float u = (t - CRACK) / 0.22f;
                    if (u < 1)
                    {
                        PxSim.Flare(p, _ix, _iy, 30f * (float)Math.Pow(1f - u, 1.5), 1f - u, _C);
                        p.Glow(_ix, _iy, 50, PxColor.White, 0.7f * (1f - u));
                    }
                    float w = (t - (BREAK - 0.07f)) / 0.07f;
                    if (w > 0)
                        foreach (var c in _cracks) { p.Px(c.X, c.Y, PxColor.White); p.Light(c.X, c.Y, _C[6], 0.4f * w); }
                }
            }
            else
            {
                var fall = new List<Cell>();
                foreach (var s in _cells) if (s.Broke && !s.Gone) fall.Add(s);
                fall.Sort((a, b) => b.Z.CompareTo(a.Z));
                foreach (var s in _cells) if (!s.Broke) DrawShard(p, s, true);
                foreach (var s in fall) DrawShard(p, s, false);
            }

            _bits.Draw(p);
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
