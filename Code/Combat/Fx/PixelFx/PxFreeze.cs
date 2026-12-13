using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 冻结（上游 src/fx/ice/freeze.js 的移植）：霜线沿地面奔来、爬上角色凝成冰块，晶面一片片封合，
    /// 闪光、裂纹、爆开，最后化冻。176×128、原点 (88, 108)、时长 4s 一次性，actor:2。
    /// 角色掩膜/像素取自上游 stockActor(2)（HERO2 24×38，DUMMY_PAL），与裸帧比对口径一致。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxFreeze : IPxEffect
    {
        public const int FrameW = 176;
        public const int FrameH = 128;
        public const int FrameOx = 88;
        public const int FrameOy = 108;
        public const float Duration = 4f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("freeze", "冻结",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float D = Duration;
        private const float Snap = 0.16f;
        private static readonly float[] Climb = { 0.14f, 0.62f };
        private const float Seal = 0.6f;
        private static readonly float[] Sweeps = { 1.12f, 1.82f };
        private const float Crack = 2.2f, Crack2 = 2.34f, Flash = 2.46f, Burst = 2.52f, Thaw = 0.36f;
        private static readonly float[] Melt = { 2.95f, 3.7f };
        private const float Reach = 38f;
        private static readonly float[] Core = { 0f, -21f };

        // ---- stockActor(2) 掩膜：HERO2 24×38 ----
        private static readonly string[] Hero2 =
        {
            "...........kkk..........",
            "..........kAABk.........",
            ".........kAAABJk........",
            ".........kABBJJk........",
            ".........kBBBJCDk.......",
            ".........kBCJDDDk.......",
            ".........kkJJJDk........",
            ".......kkkkABBJCkk......",
            "......kAABCJBCCCkDk.....",
            "......kABBCJCCCmDkDk....",
            "......kBBCDDJCDDDkDk....",
            "......kABCDJDDDDDkk.....",
            ".....kAABDkDDDDJkk......",
            ".....kABCDkDDJJGkk......",
            ".....kABCkJJJGGGkk......",
            "....kJJCDkFFFGGGk.......",
            "....kAJJDkJJJGGGk.......",
            "....kJCJJkABBJGGk.......",
            ".....kJCCkBBCDJJJk......",
            ".....kCCCJBBCDJJDk......",
            ".....kCCCDJCCDkJDDk.....",
            "......kCDDJBCDkDDDk.....",
            ".......kDJJJCDkDDDkk....",
            ".......kJBCJCDkDDDkk....",
            ".......kBDJBCDkCDDkk....",
            "........kJJBCDkCDDk.....",
            "........kBBBCDkCCDDk....",
            "........kBBBCDkCCDDk....",
            ".........kBBCDkJDDDk....",
            "........kBJJJJkCJJJk....",
            "........kBBCCDkCCDDk....",
            "........kBBCDDkCDDk.....",
            "........kBBCDkCCDDk.....",
            "........kBCCDkCCDDk.....",
            "........kBCDDkCDDDk.....",
            ".......kJBCJkkkDJkkkk...",
            ".......kAJJAAAAkCCCCCk..",
            "........kkkkkkkkkkkkk...",
        };

        private static uint Pal(char ch)
        {
            switch (ch)
            {
                case 'k': return PxColor.Hex("#0e0c14");
                case 'A': return PxColor.Hex("#e4e6ec");
                case 'B': return PxColor.Hex("#b6b9c3");
                case 'C': return PxColor.Hex("#868995");
                case 'D': return PxColor.Hex("#5c5e6a");
                case 'E': return PxColor.Hex("#6e707c");
                case 'F': return PxColor.Hex("#4b4d58");
                case 'G': return PxColor.Hex("#34353f");
                case 'J': return PxColor.Hex("#2a2b33");
                case 'm': return PxColor.Hex("#f53cd1");
                default: return 0u;
            }
        }

        private sealed class Facet
        {
            public List<float[]> Pts = new List<float[]>();
            public float Lit, At, I;
            public float CX, CY;
            public uint Tint;
            public float Alpha, D, Len, G;
        }

        private sealed class Edge
        {
            public float[] A, B;
            public List<Facet> Fs = new List<Facet>();
            public bool Outer, Floor;
            public float Lit, At;
        }

        private sealed class Feather
        {
            public float X, Y, Dx, Dy, L, At;
        }

        private readonly uint[] _C;
        private readonly PxParticles _ps;
        private readonly PxBits _bits;
        private readonly PxIceLib.PxPanes _panes;
        private readonly PxLights _lights = new PxLights();
        private readonly PxMath.Rng _r;

        // actor mask / pixels
        private readonly int _W, _H, _Ax, _Ay;
        private readonly bool[,] _mask;
        private readonly uint[] _px;
        private readonly float[] _dist, _reach;
        private readonly uint[] _ice;
        private readonly bool[] _rim;
        private readonly List<int> _order = new List<int>();
        private readonly List<Feather> _feathers = new List<Feather>();

        // block
        private readonly Dictionary<string, float[]> _v = new Dictionary<string, float[]>();
        private readonly List<Facet> _facets = new List<Facet>();
        private readonly List<Edge> _edges = new List<Edge>();
        private readonly List<float[]> _verts = new List<float[]>();
        private readonly int[,] _fid;
        private const int X0 = -18, X1 = 18, Y0 = -53, Y1 = 0;
        private static readonly int BW = X1 - X0;
        private readonly List<List<float[]>> _cracks, _cracks2;

        private float _t;
        private int _formed, _struck;
        private bool _sealed, _burst, _white;

        public PxFreeze() : this(null, 5) { }

        public PxFreeze(uint[] palette, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#151a3d"), PxColor.Hex("#212f6b"), PxColor.Hex("#2c58aa"), PxColor.Hex("#3a8bd8"),
                PxColor.Hex("#62c8f4"), PxColor.Hex("#a6ecff"), PxColor.Hex("#dcfbff"), PxColor.Hex("#ffffff")
            };
            _C = PxColor.Fit(pal, 8);
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, null, new[] { _C[7], _C[6], _C[5], _C[4] }, _C[5]);
            _bits = new PxBits(null);
            _panes = new PxIceLib.PxPanes(null, OnPaneLand);

            // actor mask (HERO2 24×38, feet at 0,0 → top-left x=-12,y=-38)
            _H = Hero2.Length;
            _W = Hero2[0].Length;
            _Ax = -_W / 2;
            _Ay = -_H;
            _mask = new bool[_H, _W];
            _px = new uint[_W * _H];
            for (int y = 0; y < _H; y++)
                for (int x = 0; x < _W; x++)
                {
                    char ch = x < Hero2[y].Length ? Hero2[y][x] : '.';
                    _mask[y, x] = ch != '.';
                    _px[y * _W + x] = Pal(ch);
                }

            int N = _W * _H;
            _dist = new float[N]; _reach = new float[N]; _ice = new uint[N]; _rim = new bool[N];
            for (int i = 0; i < N; i++) { _dist[i] = float.PositiveInfinity; _reach[i] = 0; }
            bool On(int x, int y) => x >= 0 && y >= 0 && x < _W && y < _H && _mask[y, x];
            var open = new List<int>();
            for (int y = 0; y < _H; y++)
                for (int x = 0; x < _W; x++)
                {
                    int i = y * _W + x;
                    if (!On(x, y)) continue;
                    _rim[i] = !On(x - 1, y) || !On(x + 1, y) || !On(x, y - 1);
                    bool up = !On(x - 1, y) || !On(x, y - 1);
                    uint baseIce = PxIceLib.IceOf(_px[i], _C);
                    uint col = baseIce;
                    if (up)
                    {
                        int idx = Array.IndexOf(_C, baseIce);
                        col = _C[Math.Min(7, idx + 1)];
                    }
                    _ice[i] = PxColor.Mix(col, _C[6], 0.2f);
                    if (y == _H - 1 || !On(x, y + 1))
                        if (y >= _H - 4) { _dist[i] = _r.Range(0f, 1.5f); open.Add(i); }
                }
            var done = new bool[N];
            while (open.Count > 0)
            {
                int bi = 0;
                for (int j = 1; j < open.Count; j++) if (_dist[open[j]] < _dist[open[bi]]) bi = j;
                int i = open[bi];
                open[bi] = open[open.Count - 1];
                open.RemoveAt(open.Count - 1);
                if (done[i]) continue;
                done[i] = true;
                int x = i % _W, y = i / _W;
                foreach (var d in new[] { new[] { 1, 0 }, new[] { -1, 0 }, new[] { 0, -1 }, new[] { 0, 1 } })
                {
                    int nx = x + d[0], ny = y + d[1];
                    if (!On(nx, ny)) continue;
                    int j = ny * _W + nx;
                    float w = (_rim[j] ? 0.55f : 1f) * (d[1] < 0 ? 1f : 1.3f) + _r.Range(0f, 1.5f);
                    if (_dist[i] + w < _dist[j]) { _dist[j] = _dist[i] + w; open.Add(j); }
                }
            }
            float maxD = 0;
            for (int i = 0; i < N; i++) if (_dist[i] < float.PositiveInfinity) maxD = Math.Max(maxD, _dist[i]);
            for (int i = 0; i < N; i++)
                if (_dist[i] < float.PositiveInfinity)
                {
                    _reach[i] = Climb[0] + (Climb[1] - Climb[0]) * (float)Math.Pow(_dist[i] / maxD, 0.85f);
                    _order.Add(i);
                }
            _order.Sort((a, b) => _reach[a].CompareTo(_reach[b]));
            foreach (var i in _order)
            {
                int x = i % _W, y = i / _W;
                if (!_rim[i] || PxMath.Rand(i, seed, 3) > 0.42f || y > _H - 3) continue;
                int dx = !On(x - 1, y) ? -1 : !On(x + 1, y) ? 1 : PxMath.Rand(i, 9) < 0.5f ? -1 : 1;
                int dy = !On(x, y - 1) ? -1 : PxMath.Rand(i, 4) < 0.5f ? -1 : 0;
                _feathers.Add(new Feather
                {
                    X = _Ax + x + dx, Y = _Ay + y + dy, Dx = dx, Dy = dy,
                    L = 1f + (float)Math.Floor(PxMath.Rand(i, 7) * 2.6f), At = _reach[i] + 0.04f
                });
            }

            // block geometry
            _v["l0"] = new[] { -15f, 0f }; _v["l1"] = new[] { -17f, -10f }; _v["l2"] = new[] { -17f, -31f };
            _v["p1"] = new[] { -12f, -45f }; _v["n1"] = new[] { -6f, -42f }; _v["p2"] = new[] { 0f, -52f };
            _v["n2"] = new[] { 6f, -43f }; _v["p3"] = new[] { 12f, -47f }; _v["r2"] = new[] { 17f, -30f };
            _v["r1"] = new[] { 16f, -9f }; _v["r0"] = new[] { 14f, 0f };
            _v["i0"] = new[] { -6f, -36f }; _v["i1"] = new[] { 6f, -35f }; _v["i2"] = new[] { -9f, -21f };
            _v["i3"] = new[] { 3f, -25f }; _v["i4"] = new[] { 9f, -13f }; _v["i5"] = new[] { -5f, -8f };
            _v["i6"] = new[] { 2f, 0f }; _v["i7"] = new[] { 0f, -40f };
            var facetDefs = new (string[] keys, float lit, float at)[]
            {
                (new[] { "l0", "l1", "i5", "i6" }, 0.62f, 0f),
                (new[] { "i5", "i4", "i6" }, 0.42f, 0.03f),
                (new[] { "i4", "r2", "r1", "r0", "i6" }, 0.2f, 0.05f),
                (new[] { "l1", "l2", "i2", "i5" }, 0.74f, 0.08f),
                (new[] { "i2", "i3", "i4", "i5" }, 0.5f, 0.1f),
                (new[] { "i1", "r2", "i4", "i3" }, 0.28f, 0.13f),
                (new[] { "l2", "i0", "i2" }, 0.7f, 0.15f),
                (new[] { "i0", "i1", "i3", "i2" }, 0.58f, 0.18f),
                (new[] { "n1", "i7", "n2", "i1", "i0" }, 0.52f, 0.2f),
                (new[] { "i1", "n2", "p3", "r2" }, 0.4f, 0.23f),
                (new[] { "l2", "p1", "n1", "i0" }, 0.88f, 0.25f),
                (new[] { "p2", "n2", "i7" }, 0.66f, 0.28f),
                (new[] { "n1", "p2", "i7" }, 1f, 0.31f),
            };
            int fi = 0;
            foreach (var def in facetDefs)
            {
                var f = new Facet { Lit = def.lit, At = Seal + def.at, I = fi++ };
                foreach (var k in def.keys) f.Pts.Add(_v[k]);
                _facets.Add(f);
            }
            foreach (var q in _v.Values) _verts.Add(q);

            bool InBlock(float x, float y) => PxIceLib.InPoly(Outline(), x, y);
            _fid = new int[Y1 - Y0, BW];
            for (int y = Y0; y < Y1; y++)
                for (int x = X0; x < X1; x++)
                {
                    if (!InBlock(x + 0.5f, y + 0.5f)) continue;
                    int f = -1;
                    for (int k = 0; k < _facets.Count; k++)
                        if (PxIceLib.InPoly(_facets[k].Pts, x + 0.5f, y + 0.5f)) { f = k; break; }
                    if (f < 0)
                    {
                        float best = float.PositiveInfinity;
                        for (int k = 0; k < _facets.Count; k++)
                        {
                            var c = PxIceLib.Centroid(_facets[k].Pts);
                            float dd = (float)Math.Sqrt((c.X - x) * (c.X - x) + (c.Y - y) * (c.Y - y));
                            if (dd < best) { best = dd; f = k; }
                        }
                    }
                    _fid[y - Y0, x - X0] = f;
                }
            foreach (var F in _facets)
            {
                var c = PxIceLib.Centroid(F.Pts);
                F.CX = c.X; F.CY = c.Y;
                F.Tint = _C[3 + (int)Math.Round(F.Lit * 3f)];
                F.Alpha = 0.2f + 0.24f * F.Lit;
                F.D = PxMath.Clamp((F.CX + 0.55f * F.CY + 36f) / 46f);
                float len = 0;
                for (int k = 0; k < F.Pts.Count; k++)
                {
                    float[] q = F.Pts[k], n = F.Pts[(k + 1) % F.Pts.Count];
                    len += (float)Math.Sqrt((n[0] - q[0]) * (n[0] - q[0]) + (n[1] - q[1]) * (n[1] - q[1]));
                }
                F.Len = len;
            }
            foreach (var F in _facets)
                for (int k = 0; k < F.Pts.Count; k++)
                {
                    var a = F.Pts[k]; var b = F.Pts[(k + 1) % F.Pts.Count];
                    Edge e = null;
                    foreach (var ee in _edges)
                        if ((ee.A == a && ee.B == b) || (ee.A == b && ee.B == a)) { e = ee; break; }
                    if (e == null) { e = new Edge { A = a, B = b }; _edges.Add(e); }
                    e.Fs.Add(F);
                }
            foreach (var e in _edges)
            {
                float x0 = e.A[0], y0 = e.A[1], x1 = e.B[0], y1 = e.B[1];
                var c = e.Fs[0];
                float nx = y1 - y0, ny = x0 - x1;
                if (nx * ((x0 + x1) / 2f - c.CX) + ny * ((y0 + y1) / 2f - c.CY) < 0) { nx = -nx; ny = -ny; }
                e.Outer = e.Fs.Count == 1;
                e.Lit = (-nx * 0.55f - ny * 0.84f) / (float)Math.Sqrt(nx * nx + ny * ny);
                e.Floor = y0 == 0 && y1 == 0;
                e.At = float.PositiveInfinity;
                foreach (var F in e.Fs) e.At = Math.Min(e.At, F.At);
            }
            _cracks = PxIceLib.Fractures(_r, InBlock, Core[0], Core[1], 3,
                new PxIceLib.FractureOpts { Len = 9, A0 = -2.2f, Spread = 3.6f });
            _cracks2 = PxIceLib.Fractures(_r, InBlock, Core[0] + 1, Core[1] - 2, 6,
                new PxIceLib.FractureOpts { Len = 16, Fork = 0.22f });
        }

        private List<float[]> Outline()
        {
            var r = new List<float[]>();
            foreach (var k in new[] { "l0", "l1", "l2", "p1", "n1", "p2", "n2", "p3", "r2", "r1", "r0" })
                r.Add(_v[k]);
            return r;
        }

        private int AtFacet(float x, float y)
        {
            if (x < X0 || x >= X1 || y < Y0 || y >= Y1) return -1;
            return _fid[(int)(y - Y0), (int)(x - X0)];
        }

        private void OnPaneLand(PxIceLib.Pane q, float x, float y, float v)
        {
            for (int i = 0; i < 3; i++)
                _bits.Add(new PxBit
                {
                    Kind = PxBitKind.Shard, X = x + _r.Range(-2f, 2f), Y = y - 1f,
                    VX = q.VX * 0.6f + _r.Range(-50f, 50f), VY = -_r.Range(30f, 100f),
                    G = 0.8f, Drag = 0.6f, Bounce = 0.35f, Life = _r.Range(0.4f, 0.8f),
                    A = _r.Range(0f, PxMath.TAU), VA = _r.Range(-18f, 18f), S = _r.Range(1.2f, 2.4f),
                    Col = _C[_r.Int(5, 7)]
                });
            _ps.Spawn(PxKind.Vapour, x, y - 1f, _r.Range(-25f, 25f), -_r.Range(2f, 10f),
                _r.Range(0.4f, 0.7f), _C[6], _r.Range(1.4f, 2.4f));
            if (_r.Chance(0.4f))
                _ps.Spawn(PxKind.Star, x, y - 2f, 0f, -6f, _r.Range(0.2f, 0.4f), PxColor.White, _r.Range(0.8f, 1.6f));
        }

        private int Jolt()
        {
            if (_t >= Crack && _t < Crack + 0.06f) return 1;
            if (_t >= Crack2 && _t < Flash) return (int)Math.Floor(_t * 40f) % 2 != 0 ? 1 : -1;
            return 0;
        }

        private void FloorFrost(PxPainter p, float out_)
        {
            var C = _C;
            for (int x = (int)-Reach; x <= (int)Reach; x++)
            {
                float d = Math.Abs(x + 0.5f) / Reach, arrive = Snap * (1f - d), age = _t - arrive;
                if (age < 0) continue;
                float a = out_ * PxMath.Clamp((1.12f - d) / 0.2f), g = PxMath.Smooth(0f, 0.4f, age), h = PxMath.Rand(x, 31);
                if (a <= 0f) continue;
                int s = x < 0 ? -1 : 1;
                p.Dot(x, 0f, age < 0.05f || h < 0.3f ? PxColor.White : C[6], a);
                if (h < 0.55f)
                {
                    int L = (int)Math.Round(g * (1f + PxMath.Rand(x, 7) * 3.4f) * (1f - d * 0.55f));
                    for (int j = 1; j <= L; j++) p.Dot(x, -j, j == L ? PxColor.White : C[5], a);
                    if (L >= 2) p.Dot(x + s, -L + 1, C[6], a);
                    if (L >= 4) p.Dot(x - s, -L + 2, C[5], a);
                }
                int Dd = (int)Math.Round(g * (2f + PxMath.Rand(x, 11) * 4f) * (1f - d * 0.5f));
                for (int j = 1; j <= Dd; j++)
                    p.Dot(x, j, PxMath.Rand(x * 13 + j, 5) < 0.07f ? PxColor.White
                        : j < 2 ? C[5] : j < 4 ? C[4] : C[3], a * (1.05f - j / (Dd + 1f)));
            }
        }

        private void DrawCharacter(PxPainter p)
        {
            var C = _C;
            float thaw = _t >= Burst ? PxMath.InQuad(PxMath.Seg(_t, Burst, Burst + Thaw)) * (_H + 2) - 2 : -1f;
            foreach (var i in _order)
            {
                float age = _t - _reach[i];
                if (age < 0) break;
                int x = i % _W, y = i / _W;
                if (y < thaw) continue;
                p.Px(_Ax + x, _Ay + y, y < thaw + 1.2f && _t >= Burst ? C[7] : age < 0.016f ? PxColor.White : age < 0.045f ? C[6] : _ice[i]);
                if (age < 0.03f) p.Light(_Ax + x, _Ay + y, C[6], 0.3f);
            }
            if (_t >= Burst) return;
            foreach (var f in _feathers)
            {
                float g = PxMath.Clamp((_t - f.At) / 0.08f);
                if (g <= 0f) continue;
                int L = (int)Math.Round(f.L * g);
                for (int j = 0; j < L; j++) p.Px(f.X + f.Dx * j, f.Y + f.Dy * j, j == L - 1 ? PxColor.White : C[6]);
            }
        }

        private void DrawBlock(PxPainter p)
        {
            if (_t >= Burst || _t < Seal - 0.08f) return;
            var C = _C;
            int jx = Jolt();
            bool wh = _t >= Flash;
            foreach (var F in _facets)
            {
                float g = 0f;
                foreach (var s0 in Sweeps)
                {
                    float v = (float)Math.Sin(Math.PI * PxMath.Clamp((_t - s0 - F.D * 0.32f) / 0.13f));
                    g = Math.Max(g, v);
                }
                F.G = g * (0.35f + 0.65f * F.Lit);
            }
            for (int y = Y0; y < Y1; y++)
                for (int x = X0; x < X1; x++)
                {
                    int f = AtFacet(x, y);
                    if (f < 0) continue;
                    var F = _facets[f];
                    float age = _t - F.At;
                    if (age < 0) continue;
                    if (wh) { p.Px(x + jx, y, PxColor.White); continue; }
                    if (age < 0.03f) { p.Blend(x + jx, y, C[7], 0.55f); continue; }
                    float fresh = 1f - PxMath.Clamp((age - 0.03f) / 0.1f), g = F.G;
                    p.Blend(x + jx, y, fresh > 0.5f || g > 0.5f ? C[6] : F.Tint, F.Alpha + 0.25f * fresh + 0.15f * g);
                    if (g > 0.05f) p.Light(x + jx, y, C[5], 0.42f * g);
                }
            foreach (var e in _edges)
            {
                if (e.Floor || _t < e.At) continue;
                float x0 = e.A[0], y0 = e.A[1], x1 = e.B[0], y1 = e.B[1];
                bool fresh = e.Fs.Exists(F => _t - F.At < 0.1f || F.G > 0.6f);
                if (e.Outer && e.Lit < 0 && !wh) p.Line(x0 + jx + 1f, y0, x1 + jx + 1f, y1, C[1]);
                if (e.Outer) p.GlowLine(x0 + jx, y0, x1 + jx, y1, 5f, C[4], 0.1f);
                p.Line(x0 + jx, y0, x1 + jx, y1,
                    wh ? C[6] : fresh ? PxColor.White
                    : e.Outer ? (e.Lit > 0.3f ? PxColor.White : e.Lit > -0.2f ? C[6] : C[4])
                    : (y0 + y1) / 2f < -30f ? C[6] : C[5]);
            }
            foreach (var F in _facets)
            {
                float age = _t - F.At;
                if (age < -0.07f || age >= 0f) continue;
                float left = ((age + 0.07f) / 0.07f) * F.Len;
                for (int k = 0; k < F.Pts.Count && left > 0; k++)
                {
                    var x0 = F.Pts[k]; var x1 = F.Pts[(k + 1) % F.Pts.Count];
                    float L = (float)Math.Sqrt((x1[0] - x0[0]) * (x1[0] - x0[0]) + (x1[1] - x0[1]) * (x1[1] - x0[1]));
                    float v = Math.Min(1f, left / L);
                    left -= L;
                    p.Line(x0[0] + jx, x0[1], x0[0] + jx + (x1[0] - x0[0]) * v, x0[1] + (x1[1] - x0[1]) * v, PxColor.White);
                    if (v < 1f) p.Glow(x0[0] + jx + (x1[0] - x0[0]) * v, x0[1] + (x1[1] - x0[1]) * v, 6f, C[6], 0.6f);
                }
            }
            if (_t >= Crack && !wh) PxIceLib.DrawFractures(p, _cracks, (_t - Crack) * 150f, C, new PxIceLib.FractureDrawOpts { Ox = jx });
            if (_t >= Crack2 && !wh) PxIceLib.DrawFractures(p, _cracks2, (_t - Crack2) * 190f, C, new PxIceLib.FractureDrawOpts { Ox = jx });
        }

        public void Update(float dt)
        {
            _t += dt;
            var R = _r;
            if (_t < Snap)
                foreach (var s in new[] { -1, 1 })
                {
                    float x = s * Reach * (1f - _t / Snap);
                    if (R.Chance(0.12f))
                        _ps.Spawn(PxKind.Vapour, x, -R.Range(0f, 2f), -s * R.Range(40f, 90f), -R.Range(0f, 5f),
                            R.Range(0.3f, 0.5f), _C[6], R.Range(1.4f, 2.4f));
                    if (R.Chance(0.45f))
                        _ps.Spawn(PxKind.Streak, x + s * R.Range(0f, 6f), -R.Range(1f, 4f), -s * R.Range(50f, 90f), 0f,
                            R.Range(0.1f, 0.16f), R.Chance(0.5f) ? _C[6] : _C[5]);
                }
            if (_t > Climb[0] && _t < Climb[1] + 0.03f && _order.Count > 0)
            {
                int lo = 0;
                while (lo < _order.Count && _reach[_order[lo]] < _t - 0.06f) lo++;
                int hi = lo;
                while (hi < _order.Count && _reach[_order[hi]] <= _t) hi++;
                if (hi > lo && R.Chance(0.45f))
                {
                    int i = _order[R.Int(lo, hi - 1)];
                    _ps.Spawn(PxKind.Star, _Ax + (i % _W) + 0.5f, _Ay + (i / _W), R.Range(-8f, 8f), -R.Range(0f, 18f),
                        R.Range(0.2f, 0.42f), R.Chance(0.5f) ? _C[6] : PxColor.White, R.Range(0.6f, 1.9f));
                }
                if (hi > lo && R.Chance(0.12f))
                {
                    int i = _order[R.Int(lo, hi - 1)];
                    _ps.Spawn(PxKind.Flake, _Ax + (i % _W), _Ay + (i / _W), R.Range(-20f, 20f), -R.Range(10f, 30f),
                        R.Range(0.5f, 0.9f), _C[6], R.Range(0.5f, 1.2f));
                }
            }
            while (_formed < _facets.Count && _t >= _facets[_formed].At)
            {
                var F = _facets[_formed++];
                float cx = F.CX, cy = F.CY;
                for (int i = 0; i < 3; i++)
                {
                    float a = (float)Math.Atan2(cy - Core[1], cx - Core[0]) + R.Range(-0.7f, 0.7f), sp = R.Range(50f, 120f);
                    _bits.Add(new PxBit
                    {
                        Kind = PxBitKind.Shard, X = cx, Y = cy, VX = (float)Math.Cos(a) * sp, VY = (float)Math.Sin(a) * sp - 40f,
                        G = 0.8f, Drag = 0.8f, Bounce = 0.3f, Life = R.Range(0.35f, 0.7f),
                        A = R.Range(0f, PxMath.TAU), VA = R.Range(-18f, 18f), S = R.Range(1f, 2.2f), Col = _C[R.Int(5, 7)]
                    });
                }
                if (cy > -14f)
                    _ps.Spawn(PxKind.Vapour, cx, -1f, Math.Sign(cx) * R.Range(10f, 30f), -R.Range(2f, 8f),
                        R.Range(0.5f, 0.8f), _C[6], R.Range(2.2f, 3.4f));
                _ps.Spawn(PxKind.Star, cx + R.Range(-2f, 2f), cy + R.Range(-2f, 2f), 0f, -4f,
                    R.Range(0.25f, 0.45f), PxColor.White, R.Range(1.2f, 2.2f));
                _lights.Add(cx, cy, 16f, _C[6], 0.4f, 0.12f);
            }
            if (!_sealed && _formed == _facets.Count)
            {
                _sealed = true;
                _lights.Add(0f, -26f, 70f, _C[5], 0.6f, 0.4f);
                for (int i = 0; i < 5; i++)
                    _ps.Spawn(PxKind.Star, R.Range(-15f, 15f), -R.Range(6f, 44f), R.Range(-6f, 6f), -R.Range(0f, 8f),
                        R.Range(0.3f, 0.6f), R.Chance(0.5f) ? PxColor.White : _C[6], R.Range(1f, 2.2f));
            }
            if (_sealed && _t < Crack2)
            {
                if (R.Chance(0.035f) && _verts.Count > 0)
                {
                    var x = _verts[(int)(R.Next() * _verts.Count)];
                    _ps.Spawn(PxKind.Star, x[0] + R.Range(-1f, 1f), x[1] + R.Range(-1f, 1f), 0f, -2f,
                        R.Range(0.3f, 0.6f), R.Chance(0.6f) ? _C[6] : PxColor.White, R.Range(0.8f, 2.2f));
                }
                if (R.Chance(0.025f))
                {
                    float s = R.Sign();
                    _ps.Spawn(PxKind.Vapour, s * R.Range(12f, 18f), -R.Range(1f, 3f), s * R.Range(8f, 24f), -R.Range(1f, 5f),
                        R.Range(0.7f, 1.1f), _C[6], R.Range(1.8f, 3f));
                }
                if (R.Chance(0.012f))
                    _ps.Spawn(PxKind.Flake, R.Range(-30f, 30f), -R.Range(56f, 76f), R.Range(-4f, 4f), R.Range(4f, 10f),
                        R.Range(1.2f, 1.8f), R.Chance(0.5f) ? PxColor.White : _C[6], R.Range(0.5f, 1.4f));
            }
            if (_struck == 0 && _t >= Crack)
            {
                _struck = 1;
                _lights.Add(Core[0], Core[1], 26f, PxColor.White, 0.4f, 0.1f);
                for (int i = 0; i < 4; i++)
                    _bits.Add(new PxBit
                    {
                        Kind = PxBitKind.Shard, X = R.Range(-14f, 14f), Y = -R.Range(10f, 40f),
                        VX = R.Range(-40f, 40f), VY = -R.Range(10f, 60f),
                        G = 0.9f, Drag = 0.6f, Bounce = 0.3f, Life = R.Range(0.5f, 0.9f),
                        A = R.Range(0f, PxMath.TAU), VA = R.Range(-20f, 20f), S = R.Range(1f, 2f), Col = _C[R.Int(5, 7)]
                    });
            }
            if (_struck == 1 && _t >= Crack2)
            {
                _struck = 2;
                _lights.Add(Core[0], Core[1], 40f, _C[6], 0.35f, 0.16f);
                for (int i = 0; i < 3; i++)
                    _ps.Spawn(PxKind.Star, R.Range(-12f, 12f), -R.Range(8f, 40f), 0f, -3f,
                        R.Range(0.15f, 0.3f), PxColor.White, R.Range(1f, 2f));
            }
            if (!_white && _t >= Flash)
            {
                _white = true;
                _lights.Add(Core[0], Core[1], 60f, PxColor.White, 0.9f, 0.1f);
            }
            if (!_burst && _t >= Burst)
            {
                _burst = true;
                _lights.Add(Core[0], Core[1], 64f, PxColor.White, 0.85f, 0.14f);
                _lights.Add(Core[0], Core[1] - 4f, 72f, _C[4], 0.55f, 0.6f);
                void Chop(List<float[]> pts, int depth, List<List<float[]>> out_)
                {
                    var c = PxIceLib.Centroid(pts);
                    if (c.Area < 20f || depth > 2) { out_.Add(pts); return; }
                    foreach (var q in PxIceLib.SplitPoly(pts, c.X, c.Y, R.Range(0f, (float)Math.PI)))
                        Chop(q, depth + 1, out_);
                }
                foreach (var F in _facets)
                {
                    var parts = new List<List<float[]>>();
                    Chop(F.Pts, 0, parts);
                    foreach (var part in parts)
                    {
                        var m = PxIceLib.Centroid(part);
                        float dx = m.X - Core[0], dy = m.Y - Core[1], d = (float)Math.Sqrt(dx * dx + dy * dy); if (d < 1e-6f) d = 1f;
                        float sp = R.Range(40f, 85f) * (1.2f - Math.Min(0.5f, m.Area / 120f));
                        var pts = new List<float[]>();
                        foreach (var q in part) pts.Add(new[] { q[0] - m.X, q[1] - m.Y });
                        _panes.Add(new PxIceLib.Pane
                        {
                            Pts = pts, X = m.X, Y = m.Y, VX = (dx / d) * sp + R.Range(-15f, 15f),
                            VY = (dy / d) * sp * 0.6f - R.Range(90f, 190f),
                            VA = R.Range(-9f, 9f), F = R.Range(-0.8f, 0.8f), VF = R.Sign() * R.Range(5f, 13f),
                            Lit = F.Lit, G = 0.85f, Drag = 0.7f, Brittle = 2, Life = R.Range(1f, 1.45f)
                        });
                    }
                }
                for (int i = 0; i < 50; i++)
                {
                    float x = 0, y = 0;
                    for (int k = 0; k < 12 && AtFacet(x, y) < 0; k++) { x = R.Int(X0, X1 - 1); y = R.Int(Y0, Y1 - 1); }
                    float dx = x - Core[0], dy = y - Core[1], d = (float)Math.Sqrt(dx * dx + dy * dy); if (d < 1e-6f) d = 1f; float sp = R.Range(50f, 130f);
                    _bits.Add(new PxBit
                    {
                        Kind = PxBitKind.Shard, X = x, Y = y, VX = (dx / d) * sp, VY = (dy / d) * sp * 0.7f - R.Range(60f, 170f),
                        G = 0.85f, Drag = 0.9f, Bounce = 0.3f, Life = R.Range(0.8f, 1.4f),
                        A = R.Range(0f, PxMath.TAU), VA = R.Range(-22f, 22f), S = R.Range(1.5f, 3.2f), Col = _C[R.Int(4, 7)]
                    });
                }
                foreach (var f in _feathers)
                    if (R.Chance(0.5f))
                        _bits.Add(new PxBit
                        {
                            Kind = PxBitKind.Shard, X = f.X, Y = f.Y, VX = f.Dx * R.Range(20f, 70f), VY = -R.Range(20f, 90f),
                            G = 0.8f, Drag = 0.8f, Bounce = 0.3f, Life = R.Range(0.4f, 0.8f),
                            A = R.Range(0f, PxMath.TAU), VA = R.Range(-20f, 20f), S = R.Range(1f, 1.8f), Col = PxColor.White
                        });
                for (int i = 0; i < 12; i++)
                {
                    float s = R.Sign();
                    _ps.Spawn(PxKind.Vapour, s * R.Range(2f, 16f), -R.Range(1f, 6f), s * R.Range(30f, 90f), -R.Range(4f, 16f),
                        R.Range(0.6f, 1.1f), _C[6], R.Range(2.2f, 4f));
                }
                for (int i = 0; i < 8; i++)
                    _ps.Spawn(PxKind.Vapour, R.Range(-14f, 14f), -R.Range(8f, 40f), R.Range(-30f, 30f), -R.Range(10f, 30f),
                        R.Range(0.6f, 1f), _C[6], R.Range(3f, 5f));
                for (int i = 0; i < 18; i++)
                {
                    float a = R.Range(-(float)Math.PI, 0f), sp = R.Range(40f, 130f);
                    _ps.Spawn(PxKind.Flake, R.Range(-10f, 10f), Core[1] + R.Range(-12f, 12f), (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                        R.Range(1f, 1.5f), R.Chance(0.6f) ? PxColor.White : _C[6], R.Range(0.5f, 1.6f));
                }
                for (int i = 0; i < 7; i++)
                    _ps.Spawn(PxKind.Star, R.Range(-26f, 26f), -R.Range(6f, 52f), R.Range(-12f, 12f), -R.Range(4f, 16f),
                        R.Range(0.4f, 0.8f), R.Chance(0.5f) ? PxColor.White : _C[6], R.Range(1f, 2.4f));
            }
            if (_burst && _t < Burst + 0.9f && R.Chance(0.07f))
            {
                var b = _bits.List.Count > 0 ? _bits.List[(int)(R.Next() * _bits.List.Count)] : null;
                float bx = b?.X ?? 0f, by = b?.Y ?? -10f;
                _ps.Spawn(PxKind.Star, bx, by - 1f, 0f, -3f, R.Range(0.2f, 0.4f),
                    R.Chance(0.5f) ? PxColor.White : _C[6], R.Range(0.6f, 1.6f));
            }
            if (_burst && _t < Burst + Thaw && R.Chance(0.12f))
            {
                float y = -_H + PxMath.InQuad(PxMath.Seg(_t, Burst, Burst + Thaw)) * _H;
                _bits.Add(new PxBit { Kind = PxBitKind.Drip, X = R.Range(-9f, 9f), Y = y, VY = 10f, G = 0.5f, Life = 0.8f, Col = _C[5] });
            }
            _ps.Update(dt);
            _bits.Update(dt);
            _panes.Update(dt);
            _lights.Update(dt);
            PxIceLib.EndBy(_t, D, _ps, _bits, _panes);
        }

        public void DrawBack(PxPainter p)
        {
            float out_ = 1f - PxMath.Smooth(Melt[0], Melt[1], _t);
            if (out_ > 0f) FloorFrost(p, out_);
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            DrawCharacter(p);
            DrawBlock(p);
            var C = _C;
            float hold = PxMath.Smooth(Climb[0], Seal, _t) * (1f - PxMath.Smooth(Burst, Burst + 0.6f, _t));
            float crk = PxMath.Smooth(Crack, Flash, _t);
            if (hold > 0f)
            {
                p.Glow(0f, -2f, 34f, C[4], 0.22f * hold * (0.85f + 0.15f * (float)Math.Sin(_t * 3f)));
                p.Glow(Core[0], Core[1] - 4f, 40f, C[3], (0.22f + 0.1f * crk) * hold);
            }
            if (_t > Climb[0] && _t < Climb[1])
                p.Glow(0f, -38f * PxMath.OutQuad(PxMath.Seg(_t, Climb[0], Climb[1])), 18f, C[5], 0.28f);
            float top = _facets[_facets.Count - 1].At, g = _t - top;
            if (g > 0 && g < 0.3f)
                PxSim.Sparkle(p, _v["p2"][0], _v["p2"][1], 8f * PxMath.OutBack(Math.Min(1f, g / 0.06f)) * (1f - g / 0.3f),
                    C[6], C[4], 0.6f);
            if (_t >= Flash && _t < Burst + 0.16f)
            {
                float a = PxMath.Clamp((_t - Flash) / 0.22f);
                PxSim.Flare(p, Core[0], Core[1], 34f * (float)Math.Pow(1f - a, 1.4f), 1f - a, C);
            }
            _panes.Draw(p, C);
            _bits.Draw(p);
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
