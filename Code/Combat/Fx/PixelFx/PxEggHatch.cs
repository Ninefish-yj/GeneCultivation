using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 破壳（上游 src/fx/spawn/egg-hatch.js 移植）：斑点蛋左右摇三次，每次裂缝更深、暖光渗出，
    /// 随后爆开：光从开口涌出，带着光的两半蛋壳翻滚散去。120×96、原点 (60,84)、3.1s、30fps、地面底。
    /// 裂缝分壳片画法改编自 Sprite Fusion 开源 ice shatter（MIT，Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxEggHatch : IPxEffect
    {
        public const int FrameW = 120;
        public const int FrameH = 96;
        public const int FrameOx = 60;
        public const int FrameOy = 84;
        public const float Duration = 3.1f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("egg-hatch", "破壳",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float POP = 1.98f;
        private const int EW = 16, EH = 20, ZY = 11;
        private const float CRUMBLE = Duration - 0.55f;
        private static readonly float[][] WOBBLES = { new[] { 0.3f, 0.11f }, new[] { 0.85f, 0.19f }, new[] { 1.4f, 0.28f } };
        private static readonly float[] LIGHT = { -0.72f, 0.5f, 0.48f };

        private sealed class E
        {
            public int X, Y;
            public float U, V, Half, Lit;
            public uint Col;
        }

        private sealed class Piece
        {
            public int Id;
            public float X, Y, Vx, Vy, A, Va, R, Life, Max, Born;
            public bool Rest;
            public Dictionary<string, uint[]> Map;
        }

        private readonly uint[] _C;
        private readonly uint[] _G;
        private readonly uint _spk;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxBits _bits;
        private readonly PxLights _lights;
        private readonly List<E> _egg = new List<E>();
        private readonly Dictionary<string, E> _has = new Dictionary<string, E>();
        private readonly Dictionary<string, int> _crack = new Dictionary<string, int>();
        private readonly List<int[]> _zig = new List<int[]>();
        private readonly List<Dictionary<string, float>> _near = new List<Dictionary<string, float>>();
        private readonly List<Piece> _pieces = new List<Piece>();
        private readonly bool[] _done = new bool[3];
        private float _t;
        private bool _popped, _crumbled;
        private float _cupA, _cupV;

        public PxEggHatch() : this(null, 31) { }

        public PxEggHatch(uint[] palette = null, int seed = 31)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#1e1826"), PxColor.Hex("#4a3e52"), PxColor.Hex("#857684"),
                PxColor.Hex("#c4b4ac"), PxColor.Hex("#ece0d2"), PxColor.Hex("#fffaf0")
            };
            _C = PxColor.Fit(pal, 6);
            _G = PxColor.Fit(new[] { PxColor.Hex("#ff8a2a"), PxColor.Hex("#ffd25a"), PxColor.Hex("#fff3c0") }, 3);
            _spk = PxColor.Hex("#9a6a52");
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, new[] { PxColor.White, _G[2], _G[1], _G[0] });
            _bits = new PxBits(x => 0f);
            _lights = new PxLights();

            BuildEgg();
            BuildCracks();
            BuildNear();
        }

        private static string Key(int x, int y) { return x + "," + y; }

        private void BuildEgg()
        {
            for (int y = 0; y < EH; y++)
                for (int x = -EW / 2; x < EW / 2; x++)
                {
                    float v = (y + 0.5f) / EH, u = (x + 0.5f) / (EW / 2f);
                    float half = (float)Math.Sqrt(Math.Max(0f, 1f - (2 * v - 1) * (2 * v - 1))) * (1.08f - 0.22f * v);
                    if (Math.Abs(u) <= half)
                    {
                        var e = new E { X = x, Y = y, U = u, V = v, Half = half };
                        _egg.Add(e);
                        _has[Key(x, y)] = e;
                    }
                }
            foreach (var e in _egg)
            {
                float nx = PxMath.Clamp(e.U / Math.Max(0.05f, e.Half), -1f, 1f);
                float ny = (2 * e.V - 1) * 0.9f;
                float nz = (float)Math.Sqrt(Math.Max(0f, 1f - nx * nx - ny * ny));
                float d = nx * LIGHT[0] + ny * LIGHT[1] + nz * LIGHT[2];
                bool edge = !_has.ContainsKey(Key(e.X - 1, e.Y)) || !_has.ContainsKey(Key(e.X + 1, e.Y))
                    || !_has.ContainsKey(Key(e.X, e.Y - 1)) || !_has.ContainsKey(Key(e.X, e.Y + 1));
                uint c = d > 0.9f ? PxColor.White : d > 0.62f ? _C[5] : d > 0.32f ? _C[4] : d > 0.02f ? _C[3] : d > -0.3f ? _C[2] : _C[1];
                if (edge && nx > 0.25f && ny < 0.55f) c = _C[3];
                else if (PxMath.Rand(e.X, e.Y, 3) < 0.08f && e.V > 0.12f && !edge) c = d > 0.2f ? _spk : PxColor.Mix(_spk, _C[1], 0.5f);
                e.Col = c;
                e.Lit = d;
            }
        }

        private void BuildCracks()
        {
            void Walk(float x, float y, float a, int len, int s)
            {
                int px = (int)Math.Round(x), py = (int)Math.Round(y);
                for (int i = 0; i < len; i++)
                {
                    float side = (i % 2 == 1 ? 1f : -1f) * _r.Range(0.6f, 1.3f);
                    a += _r.Range(-0.25f, 0.25f);
                    x += (float)Math.Cos(a) * 1.8f - (float)Math.Sin(a) * side * 0.6f;
                    y += (float)Math.Sin(a) * 1.8f + (float)Math.Cos(a) * side * 0.6f;
                    int nx = (int)Math.Round(x), ny = (int)Math.Round(y);
                    int n = Math.Max(Math.Abs(nx - px), Math.Abs(ny - py));
                    for (int j = 1; j <= n; j++)
                    {
                        int kx = (int)Math.Round(px + (nx - px) * j / (float)n);
                        int ky = (int)Math.Round(py + (ny - py) * j / (float)n);
                        if (!_has.ContainsKey(Key(kx, ky))) return;
                        if (!_crack.ContainsKey(Key(kx, ky))) _crack[Key(kx, ky)] = s;
                    }
                    px = nx; py = ny;
                }
            }
            Walk(2, 15, -2.2f, 3, 0);
            Walk(2, 15, 0.3f, 2, 0);
            Walk(-2, 13, -0.6f, 3, 1);
            Walk(-2, 13, 2.7f, 3, 1);
            Walk(3, 11, 1.9f, 2, 1);
            Walk(2, 15, 1.5f, 2, 1);
            for (int x = -EW / 2; x < EW / 2; x++)
            {
                int m = (x + 8) % 3;
                int y = ZY + (m == 0 ? 1 : m == 1 ? 0 : -1);
                _zig.Add(new[] { x, y });
                if (_has.ContainsKey(Key(x, y))) _crack[Key(x, y)] = 2;
            }
        }

        private int ZigAt(int x)
        {
            int i = (int)PxMath.Clamp(x + EW / 2, 0, _zig.Count - 1);
            return _zig[i][1];
        }

        private void BuildNear()
        {
            for (int s = 0; s <= 2; s++)
            {
                var pts = new List<int[]>();
                foreach (var kv in _crack)
                {
                    if (kv.Value > s) continue;
                    string[] p = kv.Key.Split(',');
                    pts.Add(new[] { int.Parse(p[0]), int.Parse(p[1]) });
                }
                var map = new Dictionary<string, float>();
                foreach (var e in _egg)
                {
                    float best = 9f;
                    foreach (var pt in pts)
                        best = Math.Min(best, (float)Math.Sqrt((pt[0] - e.X) * (pt[0] - e.X) + (pt[1] - e.Y) * (pt[1] - e.Y)));
                    map[Key(e.X, e.Y)] = Math.Min(9f, best);
                }
                _near.Add(map);
            }
        }

        private int Stage(float t)
        {
            if (t > WOBBLES[2][0] + 0.05f) return 3;
            if (t > WOBBLES[1][0] + 0.05f) return 2;
            if (t > WOBBLES[0][0] + 0.05f) return 1;
            return 0;
        }

        private float Angle(float t)
        {
            float a = 0f;
            foreach (var w in WOBBLES)
            {
                float u = t - w[0];
                if (u > 0 && u < 0.55f) a += w[1] * (float)Math.Sin(u * 22f) * (float)Math.Exp(-u * 5f);
            }
            if (t > POP - 0.14f && t < POP) a += 0.05f * (float)Math.Sin(t * 120f);
            return a;
        }

        private float Inner(float t)
        {
            if (t < POP)
            {
                int st = Stage(t);
                return st / 3f + 0.25f * Math.Max(0f, (float)Math.Sin(t * 9f)) * (st / 3f);
            }
            return 1.6f * (float)Math.Exp(-(t - POP) * 2.6f);
        }

        private void BreakUp(Func<int, int, bool> keep, int n, Func<float, float[]> v, Func<float> life)
        {
            var seeds = new List<float[]>();
            for (int i = 0; i < n; i++) seeds.Add(new[] { _r.Range(-EW / 2f + 1, EW / 2f - 1), _r.Range(0, EH) });
            var cells = new Dictionary<int, List<E>>();
            foreach (var e in _egg)
            {
                if (!keep(e.X, e.Y)) continue;
                int best = 0; float bd = 1e9f;
                for (int i = 0; i < seeds.Count; i++)
                {
                    float d = (float)Math.Sqrt((e.X - seeds[i][0]) * (e.X - seeds[i][0]) + (e.Y - seeds[i][1]) * (e.Y - seeds[i][1]));
                    if (d < bd) { bd = d; best = i; }
                }
                if (!cells.ContainsKey(best)) cells[best] = new List<E>();
                cells[best].Add(e);
            }
            foreach (var px in cells.Values)
            {
                float cx = 0, cy = 0;
                foreach (var e in px) { cx += e.X + 0.5f; cy += e.Y + 0.5f; }
                cx /= px.Count; cy /= px.Count;
                var mine = new HashSet<string>();
                foreach (var e in px) mine.Add(Key(e.X, e.Y));
                var map = new Dictionary<string, uint[]>();
                foreach (var e in px)
                {
                    bool edge = false;
                    int[,] off = { { 1, 0 }, { -1, 0 }, { 0, 1 }, { 0, -1 } };
                    for (int j = 0; j < 4; j++)
                    {
                        int nx = e.X + off[j, 0], ny = e.Y + off[j, 1];
                        if (!mine.Contains(Key(nx, ny)) && _has.ContainsKey(Key(nx, ny))) { edge = true; break; }
                    }
                    uint c = e.Col == _C[1] || e.Col == _C[2] ? _C[3] : e.Col;
                    map[Key((int)Math.Round(e.X + 0.5f - cx), (int)Math.Round(-(e.Y + 0.5f - cy)))] = new[] { c, edge ? 1u : 0u };
                }
                float r = 0;
                foreach (var e in px) r = Math.Max(r, (float)Math.Sqrt((e.X + 0.5f - cx) * (e.X + 0.5f - cx) + (e.Y + 0.5f - cy) * (e.Y + 0.5f - cy)));
                r += 1f;
                float[] vv = v(cx);
                float l = life();
                _pieces.Add(new Piece
                {
                    Id = _pieces.Count + 1, X = cx, Y = -cy, Vx = vv[0], Vy = vv[1],
                    A = 0f, Va = _r.Range(-10, 10), R = r, Map = map, Life = l, Max = l, Rest = false, Born = _t
                });
            }
        }

        private void Pop()
        {
            _popped = true;
            BreakUp((x, y) => y >= ZigAt(x), 6,
                cx => new[] { cx * _r.Range(8, 13) + _r.Range(-14, 14), -_r.Range(140, 210) },
                () => _r.Range(0.95f, 1.15f));
            for (int i = 0; i < 14; i++)
            {
                float a = -PxMath.PI / 2 + _r.Range(-1.2f, 1.2f), sp = _r.Range(70, 170);
                _bits.Add(new PxBit { Kind = PxBitKind.Shard, X = _r.Range(-5, 5), Y = -ZY - _r.Range(0, 4), VX = (float)Math.Cos(a) * sp, VY = (float)Math.Sin(a) * sp, G = 0.9f, Drag = 0.6f, Bounce = 0.3f, Life = _r.Range(0.55f, 0.85f), A = _r.Range(0, PxMath.TAU), VA = _r.Range(-20, 20), S = _r.Range(1.2f, 2.4f), Col = _r.Pick(new[] { _C[5], _C[5], _C[4], _G[2] }) });
            }
            for (int i = 0; i < 12; i++)
            {
                float a = -PxMath.PI / 2 + _r.Range(-1.1f, 1.1f), sp = _r.Range(50, 110);
                _ps.Spawn(PxKind.Star, _r.Range(-3, 3), -ZY - 2, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, _r.Range(0.4f, 0.9f), _r.Pick(new[] { PxColor.White, _G[2], _G[1] }), _r.Range(1, 2.2f));
            }
            for (int i = 0; i < 10; i++)
            {
                float a = -PxMath.PI / 2 + _r.Range(-1, 1), sp = _r.Range(100, 200);
                _ps.Spawn(PxKind.Spark, _r.Range(-3, 3), -ZY - 1, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, _r.Range(0.2f, 0.45f));
            }
            for (int i = 0; i < 4; i++)
            {
                float s = _r.Sign();
                _ps.Spawn(PxKind.Dust, s * _r.Range(5, 8), -1, s * _r.Range(25, 50), -_r.Range(2, 6), _r.Range(0.15f, 0.25f), _C[5], _r.Range(1, 1.8f));
            }
            _lights.Add(0, -ZY - 10, 40, _G[1], 0.9f, 0.55f);
            _lights.Add(0, -ZY - 2, 18, PxColor.White, 0.9f, 0.12f);
            _cupV = _r.Sign() * 3;
        }

        public void Update(float dt)
        {
            _t += dt;
            for (int i = 0; i < 3; i++)
            {
                if (!_done[i] && _t >= WOBBLES[i][0] + 0.05f)
                {
                    _done[i] = true;
                    _lights.Add(i == 1 ? -3 : 2, -14 + i, 8 + i * 2, _G[1], 0.25f + i * 0.08f, 0.18f);
                    for (int j = 0; j < 2 + i * 2; j++)
                        _ps.Spawn(PxKind.Star, _r.Range(-5, 5), -_r.Range(8, 17), _r.Range(-20, 20), -_r.Range(10, 30), _r.Range(0.25f, 0.5f), _r.Pick(new[] { PxColor.White, _G[2] }), _r.Range(0.6f, 1.4f));
                    for (int j = 0; j < i + 1; j++)
                        _bits.Add(new PxBit { Kind = PxBitKind.Shard, X = _r.Range(-4, 4), Y = -_r.Range(10, 16), VX = _r.Range(-50, 50), VY = -_r.Range(40, 90), G = 0.9f, Drag = 0.5f, Bounce = 0.3f, Life = _r.Range(0.5f, 0.8f), A = _r.Range(0, PxMath.TAU), VA = _r.Range(-20, 20), S = _r.Range(1, 1.6f), Col = _C[4] });
                    _ps.Spawn(PxKind.Dust, _r.Sign() * _r.Range(5, 7), -0.5f, _r.Sign() * _r.Range(8, 18), -_r.Range(1, 3), _r.Range(0.15f, 0.25f), _C[5], _r.Range(0.8f, 1.4f));
                }
            }
            if (!_popped && _t >= POP) Pop();

            if (_popped && _t < POP + 0.6f && _r.Chance(0.35f))
                _ps.Spawn(PxKind.Mote, _r.Range(-4, 4), -ZY - 1, _r.Range(-8, 8), -_r.Range(40, 80), Math.Min(_r.Range(0.4f, 0.8f), Duration - 0.1f - _t), _r.Pick(new[] { _G[2], _G[1], PxColor.White }), 0.7f);

            if (_popped && !_crumbled && _t >= CRUMBLE)
            {
                _crumbled = true;
                BreakUp((x, y) => y < ZigAt(x), 4, cx => new[] { cx * _r.Range(4, 8), -_r.Range(40, 80) }, () => _r.Range(0.38f, 0.48f));
                for (int i = 0; i < 3; i++)
                    _ps.Spawn(PxKind.Dust, _r.Range(-6, 6), -1, _r.Sign() * _r.Range(10, 25), -_r.Range(2, 6), _r.Range(0.15f, 0.25f), _C[5], _r.Range(1, 1.6f));
            }

            if (_popped)
            {
                _cupV += (-_cupA * 90f - _cupV * 4f) * dt;
                _cupA += _cupV * dt;
            }

            for (int i = _pieces.Count - 1; i >= 0; i--)
            {
                var q = _pieces[i];
                if ((q.Life -= dt) <= 0f) { _pieces.RemoveAt(i); continue; }
                if (q.Rest) continue;
                q.Vy += 900f * dt;
                q.Vx -= q.Vx * 0.6f * dt;
                q.X += q.Vx * dt;
                q.Y += q.Vy * dt;
                q.A += q.Va * dt;
                float g = -q.R * 0.45f;
                if (q.Y > g && q.Vy > 0f)
                {
                    q.Y = g;
                    if (q.Vy > 80f) { q.Vy *= -0.35f; q.Vx *= 0.6f; q.Va *= 0.5f; }
                    else { q.Rest = true; q.Vx = 0f; q.Vy = 0f; }
                }
            }
            _bits.Update(dt);
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            if (!_crumbled)
            {
                float sx = _popped ? 0 : -Angle(_t) * 8f;
                float k = _popped ? 1f - PxMath.Smooth(POP, CRUMBLE, _t) * 0.4f : 1f;
                for (int y = -1; y <= 1; y++)
                    for (int x = -10; x <= 10; x++)
                    {
                        float d = ((x + 0.5f - sx) / 9.5f) * ((x + 0.5f - sx) / 9.5f) + ((y + 0.5f) / 1.8f) * ((y + 0.5f) / 1.8f);
                        if (d < 1f) p.Dot(x, y, _C[0], 0.5f * k * (1f - d));
                    }
            }
            float g = Inner(_t);
            if (g > 0.05f) p.Glow(0, -3, 22, _G[0], 0.18f * Math.Min(1.2f, g));
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            int st = Stage(_t);
            float a = _popped ? _cupA * 0.03f : Angle(_t);
            float ca = (float)Math.Cos(a), sa = (float)Math.Sin(a);
            float g = Inner(_t);

            if (!_crumbled)
                p.Shade(-12, -EH - 4, 12, 1, (x, y, o) =>
                {
                    int ux = (int)Math.Floor(x * ca + y * sa), uy = (int)Math.Floor(-(-x * sa + y * ca));
                    _has.TryGetValue(Key(ux, uy), out E e);
                    bool inside = e != null && !(_popped && uy >= ZigAt(ux));
                    if (!inside)
                    {
                        bool n = false;
                        int[,] off = { { 1, 0 }, { -1, 0 }, { 0, 1 }, { 0, -1 } };
                        for (int j = 0; j < 4; j++)
                        {
                            int fx = ux + off[j, 0], fy = uy + off[j, 1];
                            if (_has.TryGetValue(Key(fx, fy), out E f) && !(_popped && fy >= ZigAt(fx))) { n = true; break; }
                        }
                        if (n && !(_popped && uy >= ZigAt(ux) && uy <= ZigAt(ux) + 1)) o.C = _C[0];
                        return;
                    }
                    if (_popped)
                    {
                        o.C = uy >= ZigAt(ux) - 1 ? (g > 0.9f ? PxColor.White : g > 0.4f ? _G[2] : g > 0.12f ? _G[1] : _C[4]) : e.Col;
                        if (uy >= ZigAt(ux) - 1) { o.K = 0.25f * g; o.L = _G[1]; }
                        return;
                    }
                    _crack.TryGetValue(Key(ux, uy), out int cs);
                    if (_crack.ContainsKey(Key(ux, uy)) && cs < st)
                    {
                        bool fresh = _t - WOBBLES[cs][0] < 0.17f;
                        o.C = fresh ? PxColor.White : PxMath.Rand(ux, uy, (int)(_t * 20)) < 0.25f + 0.1f * st ? _G[1] : _G[0];
                        o.K = 0.14f + 0.06f * st;
                        o.L = _G[1];
                        return;
                    }
                    int below = _crack.ContainsKey(Key(ux, uy + 1)) ? _crack[Key(ux, uy + 1)] : 99;
                    int right = _crack.ContainsKey(Key(ux + 1, uy)) ? _crack[Key(ux + 1, uy)] : 99;
                    if (below < st || right < st) { o.C = e.Lit > 0.3f ? _C[2] : _C[1]; return; }
                    float dn = st > 0 && _near[st - 1].TryGetValue(Key(ux, uy), out float nd) ? nd : 9f;
                    float k = Math.Min(1f, g * 1.5f);
                    uint baseCol = st > 0 && e.Col != _spk ? PxColor.Mix(e.Col, _G[0], 0.05f * st * k) : e.Col;
                    o.C = dn < 1.6f ? PxColor.Mix(baseCol, _G[1], (st >= 2 ? 0.32f : 0.2f) * k) : dn < 2.7f && st >= 2 ? PxColor.Mix(baseCol, _G[1], 0.14f * k) : baseCol;
                });

            float q = _t - POP;
            if (_popped && q < 1.2f && !_crumbled && g > 0.22f)
            {
                float k = PxMath.Clamp(q / 1.2f), oy = -ZY + 0.5f, rx = 7f;
                for (int y = -2; y <= 2; y++)
                    for (int x = -7; x <= 7; x++)
                    {
                        float d = (float)Math.Sqrt(((x + 0.5f) / rx) * ((x + 0.5f) / rx) + ((y + 0.5f) / 2.2f) * ((y + 0.5f) / 2.2f));
                        if (d > 1f) continue;
                        if (g < 0.6f && d > 0.75f) continue;
                        p.Px(x, oy + y, g > 1f ? (d < 0.7f ? PxColor.White : _G[2]) : g > 0.6f ? (d < 0.5f ? _G[2] : _G[1]) : d < 0.45f ? _G[1] : _G[0]);
                    }
                p.Glow(0, oy, 16, _G[1], 0.6f * g);
                if (q < 0.65f)
                {
                    float rk = q / 0.65f, L = 36f * PxMath.OutCubic(PxMath.Clamp(q / 0.1f)) * (1f - rk * 0.6f);
                    for (int i = 0; i < 7; i++)
                    {
                        float an = -PxMath.PI / 2 + (i - 3) * 0.24f + 0.05f * (float)Math.Sin(_t * 6 + i);
                        float len = L * (i % 2 == 1 ? 0.65f : 1f), w = i % 2 == 1 ? 1 : 2;
                        float x1 = (float)Math.Cos(an) * len, y1 = oy + (float)Math.Sin(an) * len;
                        for (int j = 0; j < w; j++)
                            p.Line(j * 0.8f - 0.4f, oy - 1, x1 + j * 0.8f - 0.4f, y1,
                                u => u < 0.3f ? PxColor.White : u < 0.65f ? _G[2] : _G[1],
                                u => (1f - u * u) * (1.1f - rk));
                        p.GlowLine(0, oy, x1, y1, 5, _G[1], 0.35f * (1f - rk));
                    }
                }
                if (q < 0.1f) p.Glow(0, oy - 4, 30, PxColor.White, 0.6f * (1f - q / 0.1f));
                p.GlowLine(0, oy, 0, oy - 26, 8, _G[1], 0.25f * g);
            }
            if (!_popped && g > 0) p.Glow(0, -EH * 0.55f, 7 + 2 * st, _G[1], 0.05f * g);

            foreach (var s in _pieces)
            {
                float c2 = (float)Math.Cos(s.A), s2 = (float)Math.Sin(s.A);
                float f = Math.Min(1f, s.Life / 0.4f), r = (float)Math.Ceiling(s.R);
                bool hot = _t - s.Born < 0.35f;
                for (int py = (int)-r; py <= r; py++)
                    for (int px = (int)-r; px <= r; px++)
                    {
                        int ux = (int)Math.Round(px * c2 + py * s2), uy = (int)Math.Round(-px * s2 + py * c2);
                        if (s.Map.TryGetValue(Key(ux, uy), out uint[] m) && PxMath.Rand(ux, uy, s.Id) < f)
                            p.Px((int)Math.Floor(s.X) + px, (int)Math.Floor(s.Y) + py, m[1] != 0 ? (hot ? _G[2] : _C[4]) : m[0]);
                    }
                if (hot) p.Glow(s.X, s.Y, 6, _G[1], 0.3f);
            }
            _bits.Draw(p);
            if (_popped && q < 0.9f) PxSim.Sparkle(p, -3, -ZY - 6, (int)Math.Round(4 * (1f - q / 0.9f)), PxColor.White, _G[1], 0.4f);
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
