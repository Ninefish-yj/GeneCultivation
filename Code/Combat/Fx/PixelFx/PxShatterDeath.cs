using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 冰封碎解（上游 src/fx/spawn/shatter-death.js 移植）：寒霜沿躯体爬升，把人封进多面冰壳，
    /// 一道反光扫过，裂纹自胸口蔓延，随后碎成自身的冰 facets，翻滚、弹跳、消融。
    /// 172×96、原点 (84,84)、3.3s、30fps、地面底。
    /// 多面冰壳/裂纹/碎片画法改编自 Sprite Fusion 开源 ice（MIT，Copyright (c) 2026 Hugo Duprez）。
    /// 角色掩膜按前序（PxFreeze）内联近似（HERO2）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxShatterDeath : IPxEffect
    {
        public const int FrameW = 172;
        public const int FrameH = 96;
        public const int FrameOx = 84;
        public const int FrameOy = 84;
        public const float Duration = 3.3f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("shatter-death", "冰封碎解",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float LOCK = 0.5f, CRACK = 1.05f, BURST = 1.4f;
        private const int W = PxSpawnLib.MaskW + 2;
        private const int H = PxSpawnLib.MaskH + 1;
        private const int X0 = -1, Y0 = -1;

        private sealed class Spike { public float X, Base, H, W, Lean, At; }
        private sealed class Piece
        {
            public int Id;
            public float X, Y, Vx, Vy, A, Va, R, Life, Max, Born;
            public bool Rest;
            public int N;
            public Dictionary<string, uint> Map;
        }
        private sealed class Rime { public float X, W, T0; }

        private readonly uint[] _C;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxBits _bits;
        private readonly PxLights _lights;
        private readonly int[] _ice;
        private readonly uint[] _col;
        private readonly uint[] _glass;
        private readonly byte[] _solid;
        private readonly List<float[]> _seeds = new List<float[]>();
        private readonly List<Spike> _spikes = new List<Spike>();
        private readonly List<Piece> _pieces = new List<Piece>();
        private readonly List<Rime> _rime = new List<Rime>();
        private readonly List<List<float[]>> _cracks = new List<List<float[]>>();
        private readonly Dictionary<string, PxSpawnLib.BodyPixel> _bodyMap = new Dictionary<string, PxSpawnLib.BodyPixel>();
        private float _t;
        private bool _locked, _cracked, _burst;

        public PxShatterDeath() : this(null, 14) { }

        public PxShatterDeath(uint[] palette = null, int seed = 14)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#0e1636"), PxColor.Hex("#1a2f66"), PxColor.Hex("#2557a3"), PxColor.Hex("#3488d6"),
                PxColor.Hex("#5fc0f0"), PxColor.Hex("#a2e6ff"), PxColor.Hex("#dcf8ff"), PxColor.Hex("#ffffff")
            };
            _C = PxColor.Fit(pal, 8);
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, new[] { PxColor.White, _C[6], _C[5], _C[4] });
            _bits = new PxBits(x => 0f);
            _lights = new PxLights();

            var body = PxSpawnLib.BuildBody(_C);
            foreach (var b in body) _bodyMap[b.Mx + "," + b.My] = b;

            _ice = new int[W * H];
            _col = new uint[W * H];
            _glass = new uint[W * H];
            _solid = new byte[W * H];
            for (int i = 0; i < _ice.Length; i++) _ice[i] = -1;

            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    int mx = x - 1, my = y - 1;
                    bool self = PxSpawnLib.On(mx, my);
                    bool near = my < PxSpawnLib.MaskH - 1 && (PxSpawnLib.On(mx - 1, my) || PxSpawnLib.On(mx + 1, my) || PxSpawnLib.On(mx, my - 1) || PxSpawnLib.On(mx, my + 1));
                    if (self || near) _ice[y * W + x] = 0;
                }

            for (int i = 0; i < 22; i++)
            {
                float x = 0, y = 0; int tries = 0;
                do { x = _r.Range(0, W); y = _r.Range(0, H); } while (_ice[(int)Math.Floor(y) * W + (int)Math.Floor(x)] < 0 && ++tries < 40);
                _seeds.Add(new[] { x, y });
            }

            bool At(int x, int y) => x >= 0 && y >= 0 && x < W && y < H && _ice[y * W + x] >= 0;

            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    int i = y * W + x;
                    if (_ice[i] < 0) continue;
                    float d1 = 1e9f, d2 = 1e9f; int k = 0;
                    for (int j = 0; j < _seeds.Count; j++)
                    {
                        float sx = _seeds[j][0], sy = _seeds[j][1];
                        float d = (float)Math.Sqrt((x + 0.5f - sx) * (x + 0.5f - sx) + ((y + 0.5f - sy) * 0.85f) * ((y + 0.5f - sy) * 0.85f));
                        if (d < d1) { d2 = d1; d1 = d; k = j; }
                        else if (d < d2) d2 = d;
                    }
                    _ice[i] = k;
                    float sxk = _seeds[k][0], syk = _seeds[k][1];
                    float lit = PxMath.Clamp(0.55f + 0.35f * (PxMath.Rand(k, 41) - 0.5f) - 0.5f * ((sxk - W / 2f) / W) - 0.55f * ((syk - H / 2f) / H));
                    int mx = x - 1, my = y - 1;
                    uint own = _bodyMap.TryGetValue(mx + "," + my, out var bp) ? bp.Col : 0u;
                    bool hasOwn = own != 0u;
                    _col[i] = hasOwn ? PxColor.Mix(own, _C[4], 0.36f) : _C[3];
                    _glass[i] = _C[3 + Math.Min(2, (int)Math.Floor(lit * 3))];
                    uint sc = 0;
                    if (d2 - d1 < 0.42f && !hasOwn) sc = lit > 0.5f ? _C[6] : _C[5];
                    else if (d2 - d1 < 0.42f) _col[i] = PxColor.Mix(_col[i], _C[6], 0.45f);
                    if (!At(x - 1, y) || !At(x, y - 1)) sc = _C[6];
                    if (!At(x + 1, y) || (!At(x, y + 1) && y < H - 1)) sc = _C[3];
                    if (sc != 0) { _col[i] = sc; _solid[i] = 1; }
                }

            for (int i = 0; i < 7; i++)
            {
                int x = _r.Int(1, W - 2), y0 = _r.Int(2, H - 3);
                int y = y0;
                while (y > 0 && At(x, y - 1)) y--;
                if (At(x, y)) _spikes.Add(new Spike { X = X0 + x + 0.5f, Base = Y0 + y + 1, H = _r.Range(3, 6), W = _r.Range(2.5f, 3.5f), Lean = _r.Range(-2.5f, 2.5f), At = LOCK + _r.Range(-0.02f, 0.08f) });
            }
            foreach (var sd in new[] { -1, 1 })
                for (int i = 0; i < 2; i++)
                {
                    float h = i != 0 ? _r.Range(5, 7) : _r.Range(8, 11);
                    _spikes.Add(new Spike { X = sd * (i != 0 ? _r.Range(11, 13) : _r.Range(7, 9)), Base = 0, H = h, W = i != 0 ? 3.5f : 4.5f, Lean = sd * h * _r.Range(0.25f, 0.45f), At = _r.Range(0.08f, 0.2f) });
                }

            int IX = (int)Math.Round(W * 0.48f), IY = (int)Math.Round(H * 0.42f);
            for (int i = 0; i < 7; i++) Walk(IX, IY, (i / 7f) * PxMath.TAU + _r.Range(-0.3f, 0.3f), 20);
        }

        private void Walk(float x, float y, float a, int len)
        {
            var pts = new List<float[]> { new[] { x, y } };
            for (int s = 0; s < len; s++)
            {
                a += _r.Range(-0.5f, 0.5f);
                x += (float)Math.Cos(a) * _r.Range(1.4f, 2.4f);
                y += (float)Math.Sin(a) * _r.Range(1.4f, 2.4f);
                if (!At((int)Math.Floor(x), (int)Math.Floor(y))) break;
                pts.Add(new[] { x, y });
                if (pts.Count > 3 && _cracks.Count < 18 && _r.Chance(0.15f)) Walk(x, y, a + _r.Sign() * _r.Range(0.6f, 1.1f), len / 2);
            }
            _cracks.Add(pts);
        }

        private bool At(int x, int y) => x >= 0 && y >= 0 && x < W && y < H && _ice[y * W + x] >= 0;

        private float Level(float t) => H * (1f - PxMath.OutCubic(PxMath.Clamp(t / LOCK)));

        private void Shatter()
        {
            var cells = new Dictionary<int, List<(int X, int Y, uint C)>>();
            for (int y = 0; y < H; y++)
                for (int x = 0; x < W; x++)
                {
                    int k = _ice[y * W + x];
                    if (k < 0) continue;
                    int i = y * W + x;
                    uint cc = _solid[i] != 0 ? _col[i] : PxColor.Mix(_col[i], _glass[i], 0.3f);
                    if (!cells.ContainsKey(k)) cells[k] = new List<(int, int, uint)>();
                    cells[k].Add((x, y, cc));
                }
            foreach (var px in cells.Values)
            {
                float cx = 0, cy = 0;
                foreach (var e in px) { cx += e.X + 0.5f; cy += e.Y + 0.5f; }
                cx /= px.Count; cy /= px.Count;
                var map = new Dictionary<string, uint>();
                float r = 0;
                foreach (var e in px) r = Math.Max(r, (float)Math.Sqrt((e.X + 0.5f - cx) * (e.X + 0.5f - cx) + (e.Y + 0.5f - cy) * (e.Y + 0.5f - cy)));
                r += 1f;
                foreach (var e in px) map[(int)Math.Round(e.X + 0.5f - cx) + "," + (int)Math.Round(-(e.Y + 0.5f - cy))] = e.C;
                int dx = (int)Math.Round(cx - W * 0.48f), dy = (int)Math.Round(cy - H * 0.42f);
                float d = Math.Max(1f, (float)Math.Sqrt(dx * dx + dy * dy));
                float sp = _r.Range(55, 115);
                float life = _r.Range(1.3f, 1.85f);
                _pieces.Add(new Piece
                {
                    Id = _pieces.Count + 1, X = X0 + cx, Y = Y0 + cy,
                    Vx = (dx / d) * sp + _r.Range(-18, 18), Vy = (dy / d) * sp * 0.6f - _r.Range(110, 220),
                    A = 0f, Va = _r.Range(-9, 9), R = r, Map = map, Life = life, Max = life, Rest = false, N = px.Count
                });
            }
            for (int i = 0; i < 64; i++)
            {
                float a = -PxMath.PI / 2 + _r.Range(-1.45f, 1.45f), sp = _r.Range(60, 180);
                _bits.Add(new PxBit { Kind = PxBitKind.Shard, X = X0 + (int)Math.Round(W * 0.48f) + _r.Range(-6, 6), Y = Y0 + (int)Math.Round(H * 0.42f) + _r.Range(-8, 8), VX = (float)Math.Cos(a) * sp, VY = (float)Math.Sin(a) * sp, G = 0.85f, Drag = 0.6f, Bounce = 0.3f, Life = _r.Range(0.9f, 1.6f), A = _r.Range(0, PxMath.TAU), VA = _r.Range(-20, 20), S = _r.Range(1.5f, 3.2f), Col = _r.Pick(new[] { _C[7], _C[6], _C[5] }) });
            }
            for (int i = 0; i < 14; i++)
                _ps.Spawn(PxKind.Vapour, _r.Range(-10, 10), -_r.Range(1, 20), _r.Sign() * _r.Range(20, 80), -_r.Range(4, 20), _r.Range(0.6f, 1.1f), _r.Chance(0.5f) ? _C[6] : _C[5], _r.Range(2.5f, 4.5f));
            for (int i = 0; i < 16; i++)
                _ps.Spawn(PxKind.Star, _r.Range(-16, 16), -_r.Range(4, 38), _r.Range(-40, 40), -_r.Range(10, 60), _r.Range(0.4f, 1f), _r.Pick(new[] { PxColor.White, _C[6] }), _r.Range(1, 2.4f));
            _lights.Add(0, Y0 + (int)Math.Round(H * 0.42f), 46, PxColor.White, 0.75f, 0.14f);
            _lights.Add(0, Y0 + (int)Math.Round(H * 0.42f), 70, _C[4], 0.6f, 0.5f);
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t < LOCK)
            {
                float y = Y0 + Level(_t);
                if (_r.Chance(0.7f)) _ps.Spawn(PxKind.Star, _r.Range(-10, 10), y, _r.Range(-12, 12), -_r.Range(0, 18), _r.Range(0.25f, 0.5f), _r.Chance(0.5f) ? PxColor.White : _C[6], _r.Range(0.8f, 1.8f));
                if (_r.Chance(0.25f)) _ps.Spawn(PxKind.Vapour, _r.Range(-8, 8), -1, _r.Sign() * _r.Range(15, 50), -_r.Range(2, 10), _r.Range(0.6f, 1f), _C[6], _r.Range(2, 3.5f));
            }
            if (!_locked && _t >= LOCK)
            {
                _locked = true;
                _lights.Add(0, -20, 54, _C[4], 0.6f, 0.3f);
                for (int i = 0; i < 6; i++) _ps.Spawn(PxKind.Star, _r.Range(-12, 12), -_r.Range(4, 36), 0, -4, _r.Range(0.35f, 0.7f), _r.Pick(new[] { PxColor.White, _C[6] }), _r.Range(1.2f, 2.4f));
            }
            if (_locked && _t < CRACK && _r.Chance(0.08f)) _ps.Spawn(PxKind.Star, _r.Range(-11, 11), -_r.Range(2, 36), 0, -3, _r.Range(0.3f, 0.6f), _r.Pick(new[] { PxColor.White, _C[6] }), _r.Range(0.8f, 2f));
            if (!_cracked && _t >= CRACK)
            {
                _cracked = true;
                for (int i = 0; i < 5; i++)
                {
                    float a = _r.Range(0, PxMath.TAU), sp = _r.Range(60, 150);
                    _bits.Add(new PxBit { Kind = PxBitKind.Shard, X = X0 + (int)Math.Round(W * 0.48f), Y = Y0 + (int)Math.Round(H * 0.42f), VX = (float)Math.Cos(a) * sp, VY = (float)Math.Sin(a) * sp - 60, G = 0.8f, Drag = 0.6f, Bounce = 0.3f, Life = _r.Range(0.5f, 0.9f), A = _r.Range(0, PxMath.TAU), VA = _r.Range(-20, 20), S = _r.Range(1, 2f), Col = _C[6] });
                }
                _lights.Add(0, Y0 + (int)Math.Round(H * 0.42f), 24, PxColor.White, 0.7f, 0.1f);
            }
            if (!_burst && _t >= BURST) { _burst = true; Shatter(); }

            for (int i = _pieces.Count - 1; i >= 0; i--)
            {
                var q = _pieces[i];
                if ((q.Life -= dt) <= 0f) { _pieces.RemoveAt(i); continue; }
                if (q.Rest)
                {
                    if (_t < Duration - 0.9f && _r.Chance(0.02f)) _ps.Spawn(PxKind.Vapour, q.X, q.Y - 1, _r.Range(-4, 4), -_r.Range(4, 10), _r.Range(0.5f, 0.8f), _C[5], _r.Range(1.5f, 2.5f));
                    continue;
                }
                q.Vy += 900f * dt;
                q.Vx -= q.Vx * 0.5f * dt;
                q.X += q.Vx * dt;
                q.Y += q.Vy * dt;
                q.A += q.Va * dt;
                float g = -q.R * 0.55f;
                if (q.Y > g && q.Vy > 0f)
                {
                    q.Y = g;
                    if (q.Vy > 90f)
                    {
                        _rime.Add(new Rime { X = q.X, W = 2 + q.R * 0.6f, T0 = _t });
                        q.Vy *= -0.32f;
                        q.Vx *= 0.65f;
                        q.Va = q.Va * 0.5f + _r.Range(-4, 4);
                        if (q.N > 8) _ps.Spawn(PxKind.Star, q.X, q.Y, 0, -6, 0.3f, PxColor.White, 1.2f);
                        for (int j = 0; j < 2; j++) _ps.Spawn(PxKind.Dust, q.X + _r.Range(-2, 2), -0.5f, _r.Sign() * _r.Range(10, 30), -_r.Range(2, 8), _r.Range(0.3f, 0.5f), _C[5], _r.Range(1.2f, 2f));
                    }
                    else if (Math.Abs(q.Vx) > 12f) { q.Vy = 0; q.Vx *= 0.9f; q.Va *= 0.85f; }
                    else { q.Rest = true; q.Vx = 0; q.Vy = 0; }
                }
            }
            _bits.Update(dt);
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            float k = PxMath.Smooth(0.1f, LOCK, _t) * (1f - PxMath.Smooth(BURST + 0.6f, BURST + 1.6f, _t));
            float reach = 6 + 12 * PxMath.Smooth(0f, LOCK + 0.3f, _t);
            if (k > 0f)
            {
                for (int x = (int)Math.Floor(-reach); x <= (int)Math.Ceiling(reach); x++)
                {
                    float h = PxMath.Rand(x, 17), e = 1f - Math.Abs(x) / (reach + 1);
                    p.Dot(x, 0, h < 0.3f ? PxColor.White : _C[6], k * Math.Min(1f, e * 2));
                    if (h < 0.5f) p.Dot(x, 1, _C[5], k * e);
                    if (h < 0.35f && e > 0.3f) p.Dot(x, -1, _C[6], k * e);
                }
                p.Glow(0, -2, 26, _C[4], 0.25f * k);
            }
            foreach (var r in _rime)
            {
                float a = PxMath.Clamp((_t - r.T0) / 0.08f) * (1f - PxMath.Smooth(Duration - 1f, Duration - 0.15f, _t));
                for (int x = (int)Math.Floor(r.X - r.W); x <= r.X + r.W; x++)
                {
                    float h = PxMath.Rand(x, 23);
                    if (h < 0.7f) p.Dot(x, 0, h < 0.25f ? PxColor.White : _C[6], a);
                    if (h < 0.3f) p.Dot(x, 1, _C[5], a * 0.7f);
                }
            }
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            if (!_burst)
            {
                float lv = Level(_t);
                float shake = _t > CRACK && _t < BURST ? ((int)Math.Floor(_t * 50) % 2 == 1 ? 1f : -1f) * (_t > BURST - 0.15f ? 1f : 0.5f) : 0f;
                float glint = _t > LOCK ? ((_t - LOCK) * 0.9f) % 1.6f : -1f;
                int lvFloor = (int)Math.Floor(lv);
                for (int y = 0; y < H; y++)
                {
                    if (y < lvFloor) continue;
                    for (int x = 0; x < W; x++)
                    {
                        int i = y * W + x;
                        if (_ice[i] < 0) continue;
                        uint c = y == lvFloor && _t < LOCK ? (PxMath.Rand(x, 5) < 0.6f ? PxColor.White : _C[6]) : _t >= LOCK && _t < LOCK + 0.05f ? PxColor.White : _col[i];
                        float g = Math.Abs((x + (H - y) * 0.6f) / (W + H * 0.6f) - glint);
                        bool on = glint >= 0 && glint <= 1;
                        if (on && g < 0.035f) c = PxColor.White;
                        else if (on && g < 0.07f && c != _C[3]) c = _C[6];
                        p.Px(X0 + x + shake, Y0 + y, c);
                        if (_solid[i] == 0 && c == _col[i]) p.Dot(X0 + x + shake, Y0 + y, _glass[i], 0.3f);
                    }
                }
                for (int y = Math.Max(0, lvFloor - 1); y <= H; y++)
                    for (int x = -1; x <= W; x++)
                        if (!At(x, y) && (At(x - 1, y) || At(x + 1, y) || (At(x, y + 1) && y + 1 >= lv) || At(x, y - 1)) && y < H)
                            p.Px(X0 + x + shake, Y0 + y, _C[0]);

                foreach (var s in _spikes)
                {
                    float g = PxMath.OutBack(PxMath.Clamp((_t - s.At) / 0.12f), 2.4f);
                    if (g > 0f) PxIceLib.Crystal(p, s.X + shake, s.Base, s.H * g, s.W, s.Lean * g, _C, new PxIceLib.CrystalOpts { White = _t < s.At + 0.04f });
                }
                if (_cracked)
                {
                    float k = PxMath.Clamp((_t - CRACK) / 0.25f);
                    foreach (var pts in _cracks)
                    {
                        int n = (int)Math.Floor(pts.Count * k);
                        for (int i = 0; i < n; i++)
                        {
                            float[] pt = pts[i];
                            bool fresh = i > n - 3 && _t - CRACK < 0.3f;
                            p.Px(X0 + pt[0] + shake, Y0 + pt[1], fresh ? PxColor.White : _C[7]);
                            if (!fresh) p.Px(X0 + pt[0] + shake, Y0 + pt[1] + 1, _C[1]);
                        }
                    }
                }
                p.Glow(0, -18, 30, _C[4], 0.18f * PxMath.Smooth(0f, LOCK, _t));
                if (_t > LOCK && _t < LOCK + 0.18f) PxSim.Sparkle(p, -4, Y0 + 8, (int)Math.Round(8 * (1 - (_t - LOCK) / 0.18f)), PxColor.White, _C[5], 0.6f);
            }
            else if (_t < BURST + 0.08f)
            {
                float k = (_t - BURST) / 0.08f;
                p.Circle(X0 + (int)Math.Round(W * 0.48f), Y0 + (int)Math.Round(H * 0.42f), 10 * (1 - k) + 3, PxColor.White);
            }

            foreach (var q in _pieces)
            {
                float ca = (float)Math.Cos(q.A), sa = (float)Math.Sin(q.A);
                float fade = Math.Min(1f, q.Life / 0.5f), r = (float)Math.Ceiling(q.R);
                for (int py = (int)-r; py <= r; py++)
                    for (int px = (int)-r; px <= r; px++)
                    {
                        int ux = (int)Math.Round(px * ca + py * sa), uy = (int)Math.Round(-px * sa + py * ca);
                        if (q.Map.TryGetValue(ux + "," + uy, out uint c) && PxMath.Rand(ux, uy, q.Id) < fade)
                            p.Px((int)Math.Floor(q.X) + px, (int)Math.Floor(q.Y) + py, q.Max - q.Life < 0.05f ? PxColor.White : c);
                    }
                if (q.N > 6) p.Glow(q.X, q.Y, 6, _C[5], 0.2f * fade);
            }
            _bits.Draw(p);
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
