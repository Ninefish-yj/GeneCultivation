using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 冰刺地裂（上游 src/fx/ice/ice-spikes.js 的移植）：霜线沿地面冲出去，一簇簇冰刃在其后
    /// 拔地而起，闪光、白闪后碎成倾倒的碎片。264×112、原点 (24, 96)、时长 3s 一次性。
    /// 喷发配方改编自 Sprite Fusion 开源冰（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxIceSpikes : IPxEffect
    {
        public const int FrameW = 264;
        public const int FrameH = 112;
        public const int FrameOx = 24;
        public const int FrameOy = 96;
        public const float Duration = 3f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("ice-spikes", "冰刺地裂",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float D = Duration;
        private const float Start = 0.04f, Run = 0.44f, Shimmer = 0.74f, Tremble = 1.2f,
            Flash = 1.36f, Shatter = 1.42f, Melt = 1.75f;

        private sealed class Blade
        {
            public float Dx, H, W, Lean, Delay, Jag;
            public bool Back, Main;
        }

        private sealed class Cluster
        {
            public float X, Q, H, W;
            public List<Blade> Blades = new List<Blade>();
            public Blade Main;
            public float T0;
            public bool Up;
        }

        private readonly uint[] _C;
        private readonly float _reach;
        private readonly PxParticles _ps;
        private readonly PxBits _bits;
        private readonly PxIceLib.PxPanes _panes;
        private readonly PxLights _lights = new PxLights();
        private readonly List<Cluster> _clusters = new List<Cluster>();
        private readonly PxMath.Rng _r;
        private Cluster _crest;
        private float _t;
        private bool _broke, _trembled;

        public PxIceSpikes() : this(null, 172f, 56f, 3) { }

        public PxIceSpikes(uint[] palette, float reach, float height, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#151a3d"), PxColor.Hex("#212f6b"), PxColor.Hex("#2c58aa"), PxColor.Hex("#3a8bd8"),
                PxColor.Hex("#62c8f4"), PxColor.Hex("#a6ecff"), PxColor.Hex("#dcfbff"), PxColor.Hex("#ffffff")
            };
            _C = PxColor.Fit(pal, 8);
            _reach = reach;
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, null, new[] { _C[7], _C[6], _C[5], _C[4] }, _C[5]);
            _bits = new PxBits(null);
            _panes = new PxIceLib.PxPanes(null, OnPaneLand, OnPaneCrumble);

            float Env(float q) => 0.28f + 0.72f * (float)Math.Exp(-((q - 0.64f) / 0.3f) * ((q - 0.64f) / 0.3f));
            for (float x = 10; x < reach - 2; x += _r.Range(20f, 26f))
            {
                float q = x / reach, H = height * Env(q) * _r.Range(0.88f, 1.06f);
                float W = PxMath.Clamp(H * 0.36f, 5f, 14f), lean = H * _r.Range(0.2f, 0.34f);
                var back = new Blade
                {
                    Dx = W * _r.Range(0.35f, 0.6f), H = H * _r.Range(0.5f, 0.7f), W = W * 0.7f,
                    Lean = H * _r.Range(0.4f, 0.6f), Back = true, Delay = _r.Range(0.02f, 0.05f),
                    Jag = _r.Chance(0.5f) ? _r.Range(0.35f, 0.6f) : -1f
                };
                var main = new Blade
                {
                    Dx = 0f, H = H, W = W, Lean = lean, Delay = 0f,
                    Jag = _r.Chance(0.7f) ? _r.Range(0.32f, 0.58f) : -1f, Main = true
                };
                var c = new Cluster { X = x, Q = q, H = H, W = W, Main = main, T0 = ReachedAt(x) + 0.012f };
                c.Blades.Add(back); c.Blades.Add(main);
                if (H > 14f)
                    c.Blades.Add(new Blade
                    {
                        Dx = -W * _r.Range(0.35f, 0.55f), H = H * _r.Range(0.24f, 0.4f), W = W * 0.55f,
                        Lean = -H * _r.Range(0f, 0.12f), Delay = _r.Range(0.03f, 0.07f), Jag = -1f
                    });
                _clusters.Add(c);
            }
            _crest = _clusters[0];
            foreach (var c in _clusters) if (c.H > _crest.H) _crest = c;
        }

        private float Front(float tt) => _reach * (1f - (float)Math.Pow(1f - PxMath.Seg(tt, Start, Start + Run), 1.7f));

        private float ReachedAt(float x) => Start + Run * (1f - (float)Math.Pow(1f - PxMath.Clamp(x / _reach), 1f / 1.7f));

        private void Splinter(float x, float y, float vx, int n)
        {
            for (int i = 0; i < n; i++)
                _bits.Add(new PxBit
                {
                    Kind = PxBitKind.Shard, X = x + _r.Range(-2f, 2f), Y = y - 1f,
                    VX = vx * 0.5f + _r.Range(-45f, 45f), VY = -_r.Range(30f, 100f),
                    G = 0.8f, Drag = 0.6f, Bounce = 0.35f, Life = _r.Range(0.4f, 0.75f),
                    A = _r.Range(0f, PxMath.TAU), VA = _r.Range(-18f, 18f), S = _r.Range(1.2f, 2.4f),
                    Col = _C[_r.Int(4, 7)]
                });
        }

        private void OnPaneLand(PxIceLib.Pane q, float x, float y, float v)
        {
            if (v < 110f) return;
            _ps.Spawn(PxKind.Vapour, x, y - 1f, _r.Range(-20f, 20f), -_r.Range(2f, 8f),
                _r.Range(0.4f, 0.7f), _C[6], _r.Range(1.4f, 2.4f));
            Splinter(x, y, q.VX, 3);
            if (_r.Chance(0.3f))
                _ps.Spawn(PxKind.Star, x, y - 2f, 0f, -5f, _r.Range(0.2f, 0.4f), PxColor.White, _r.Range(0.8f, 1.6f));
        }

        private void OnPaneCrumble(PxIceLib.Pane q)
        {
            Splinter(q.X, 0f, 0f, 3);
            _ps.Spawn(PxKind.Vapour, q.X, -1f, _r.Range(-12f, 12f), -_r.Range(2f, 8f),
                _r.Range(0.4f, 0.7f), _C[6], _r.Range(1.4f, 2.2f));
        }

        private (float G, float X, float Tx, float Ty, bool White) Pose(Cluster c, Blade b)
        {
            float g = PxMath.OutBack(PxMath.Clamp((_t - c.T0 - b.Delay) / 0.09f), 2.2f);
            float x = c.X + b.Dx, tx = x + b.Lean * g, ty = -b.H * g;
            bool white = _t - c.T0 - b.Delay < 0.03f || (_t >= Flash && _t < Shatter);
            return (g, x, tx, ty, white);
        }

        private void BreakBlade(Cluster c, Blade b)
        {
            var s = Pose(c, b);
            float ax = s.Tx - s.X, ay = s.Ty, L = (float)Math.Sqrt(ax * ax + ay * ay); if (L < 1e-6f) L = 1f;
            float nx = -ay / L, ny = ax / L, hw = b.W / 2f;
            var tri = new List<float[]>
            {
                new[] { s.X - nx * hw, -ny * hw }, new[] { s.Tx, s.Ty }, new[] { s.X + nx * hw, ny * hw }
            };
            float ang = (float)Math.Atan2(ay, ax) + (float)Math.PI / 2f;
            var parts = new List<List<float[]>> { tri };
            if (b.H > 9f)
            {
                var next = new List<List<float[]>>();
                foreach (var poly in parts) next.AddRange(PxIceLib.SplitPoly(poly, s.X + ax * 0.4f, ay * 0.4f, ang));
                parts = next;
            }
            if (b.H > 22f)
            {
                var next = new List<List<float[]>>();
                foreach (var poly in parts)
                {
                    bool high = false;
                    foreach (var q in poly) if (q[1] < ay * 0.5f) high = true;
                    if (high) next.AddRange(PxIceLib.SplitPoly(poly, s.X + ax * 0.72f, ay * 0.72f, ang));
                    else next.Add(poly);
                }
                parts = next;
            }
            foreach (var part in parts)
            {
                float mx = 0, my = 0;
                foreach (var q in part) { mx += q[0]; my += q[1]; }
                mx /= part.Count; my /= part.Count;
                float up = PxMath.Clamp(-my / 40f);
                var pts = new List<float[]>();
                foreach (var q in part) pts.Add(new[] { q[0] - mx, q[1] - my });
                _panes.Add(new PxIceLib.Pane
                {
                    Pts = pts, X = mx, Y = my, VX = _r.Range(-25f, 60f), VY = -_r.Range(40f, 130f) * (0.5f + up),
                    VA = _r.Range(-8f, 8f), F = _r.Range(-0.7f, 0.7f), VF = _r.Range(-6f, 6f),
                    Lit = b.Back ? 0.45f : 0.75f, G = 0.9f, Drag = 0.6f, Bounce = 0.3f, Solid = true,
                    Ridge = (float)Math.Atan2(ay, ax), Brittle = b.H > 30f ? 2 : 1,
                    Crumble = _r.Range(0.12f, 0.4f), Life = _r.Range(1f, 1.4f)
                });
            }
            int n = 2 + (int)(b.H / 7f);
            for (int i = 0; i < n; i++)
            {
                float u = _r.Next();
                _bits.Add(new PxBit
                {
                    Kind = _r.Chance(0.15f) ? PxBitKind.Chunk : PxBitKind.Shard,
                    X = s.X + ax * u + _r.Range(-1.5f, 1.5f), Y = ay * u,
                    VX = _r.Range(-60f, 90f), VY = -_r.Range(60f, 230f),
                    G = 0.9f, Drag = 0.6f, Bounce = 0.3f, Life = _r.Range(0.7f, 1.3f),
                    A = _r.Range(0f, PxMath.TAU), VA = _r.Range(-20f, 20f), S = _r.Range(1.2f, 3.2f),
                    Col = _C[_r.Int(4, 7)], Ramp = new[] { _C[1], _C[3], _C[4], _C[6], _C[7] }
                });
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            var R = _r;
            if (_t - dt <= Start && _t > Start)
            {
                for (int i = 0; i < 4; i++)
                    _ps.Spawn(PxKind.Vapour, R.Range(0f, 6f), -R.Range(0f, 3f), R.Range(10f, 60f), -R.Range(2f, 12f),
                        R.Range(0.4f, 0.7f), _C[6], R.Range(2f, 3.2f));
                _lights.Add(4f, -4f, 26f, _C[5], 0.6f, 0.25f);
            }
            float fr = Front(_t);
            if (_t > Start && fr < _reach - 1f)
            {
                if (R.Chance(0.5f))
                    _ps.Spawn(PxKind.Streak, fr - R.Range(4f, 12f), -R.Range(1f, 3f), R.Range(40f, 80f), -R.Range(0f, 6f),
                        R.Range(0.08f, 0.14f), R.Chance(0.5f) ? _C[6] : PxColor.White);
                if (R.Chance(0.3f))
                    _ps.Spawn(PxKind.Flake, fr, -1f, R.Range(10f, 50f), -R.Range(20f, 70f),
                        R.Range(0.5f, 0.9f), R.Chance(0.5f) ? PxColor.White : _C[6], R.Range(0.5f, 1.2f));
                if (R.Chance(0.12f))
                    _ps.Spawn(PxKind.Vapour, fr, -R.Range(0f, 3f), R.Range(20f, 60f), -R.Range(2f, 10f),
                        R.Range(0.4f, 0.7f), _C[6], R.Range(1.6f, 2.8f));
            }
            foreach (var c in _clusters)
            {
                if (c.Up || _t < c.T0) continue;
                c.Up = true;
                bool big = c == _crest;
                int n = 3 + (int)Math.Round(c.H / 8f);
                for (int i = 0; i < n; i++)
                {
                    float a = -(float)Math.PI / 2f + R.Range(-1.1f, 1.0f), sp = R.Range(60f, 190f) * (0.45f + c.H / 44f);
                    _bits.Add(new PxBit
                    {
                        Kind = PxBitKind.Shard, X = c.X + R.Range(-3f, 3f), Y = -1f,
                        VX = (float)Math.Cos(a) * sp + 25f, VY = (float)Math.Sin(a) * sp,
                        G = 0.8f, Drag = 0.6f, Bounce = 0.3f, Life = R.Range(0.6f, 1.1f),
                        A = R.Range(0f, PxMath.TAU), VA = R.Range(-18f, 18f), S = R.Range(1.2f, 3f),
                        Col = _C[R.Int(5, 7)]
                    });
                }
                _ps.Spawn(PxKind.Vapour, c.X, -1f, R.Range(-10f, 40f), -R.Range(2f, 10f),
                    R.Range(0.5f, 0.9f), _C[6], R.Range(2.2f, 3.4f) * (0.6f + c.H / 60f));
                for (int i = 0; i < 2; i++)
                    _ps.Spawn(PxKind.Flake, c.X + R.Range(-4f, 4f), -R.Range(2f, c.H * 0.5f),
                        R.Range(-20f, 40f), R.Range(-20f, 60f), R.Range(0.6f, 1.1f),
                        R.Chance(0.5f) ? PxColor.White : _C[6], R.Range(0.5f, 1.3f));
                if (c.H > 16f)
                    _ps.Spawn(PxKind.Star, c.X + c.Main.Lean, -c.H * 0.96f, 0f, -4f, R.Range(0.3f, 0.5f),
                        PxColor.White, R.Range(1.4f, 2.6f), 0.08f);
                _lights.Add(c.X, -c.H * 0.4f, 16f + c.H * 0.6f, _C[5], 0.5f, 0.18f);
                if (big)
                {
                    _lights.Add(c.X, -c.H * 0.5f, 54f, PxColor.White, 0.5f, 0.14f);
                    for (int i = 0; i < 4; i++)
                        _ps.Spawn(PxKind.Vapour, c.X + R.Range(-6f, 6f), -R.Range(0f, 4f),
                            R.Range(-40f, 60f), -R.Range(4f, 16f), R.Range(0.6f, 1f), _C[6], R.Range(3f, 4.5f));
                }
            }
            if (_t > Start + Run && _t < Tremble && R.Chance(0.09f) && _clusters.Count > 0)
            {
                var c = _clusters[(int)(R.Next() * _clusters.Count)];
                var b = c.Blades[(int)(R.Next() * c.Blades.Count)];
                var s = Pose(c, b);
                float u = R.Range(0.3f, 0.95f);
                _ps.Spawn(PxKind.Star, s.X + (s.Tx - s.X) * u, s.Ty * u, 0f, -3f, R.Range(0.25f, 0.5f),
                    R.Chance(0.6f) ? PxColor.White : _C[6], R.Range(0.6f, 2f));
            }
            if (!_trembled && _t >= Tremble)
            {
                _trembled = true;
                foreach (var c in _clusters)
                    for (int i = 0; i < 2; i++)
                        _bits.Add(new PxBit
                        {
                            Kind = PxBitKind.Shard, X = c.X + R.Range(-4f, 4f), Y = -R.Range(4f, c.H * 0.8f),
                            VX = R.Range(-20f, 20f), VY = -R.Range(0f, 30f),
                            G = 0.8f, Drag = 0.5f, Bounce = 0.3f, Life = R.Range(0.3f, 0.6f),
                            A = R.Range(0f, PxMath.TAU), VA = R.Range(-18f, 18f), S = R.Range(1f, 1.8f),
                            Col = _C[R.Int(5, 7)]
                        });
            }
            if (!_broke && _t >= Shatter)
            {
                _broke = true;
                foreach (var c in _clusters)
                {
                    foreach (var b in c.Blades) BreakBlade(c, b);
                    for (int i = 0; i < 2; i++)
                        _ps.Spawn(PxKind.Vapour, c.X + R.Range(-6f, 6f), -R.Range(1f, 8f),
                            R.Range(-30f, 50f), -R.Range(4f, 18f), R.Range(0.6f, 1.1f),
                            _C[6], R.Range(2.4f, 4f) * (0.7f + c.H / 60f));
                    if (R.Chance(0.7f))
                        _ps.Spawn(PxKind.Star, c.X + R.Range(-6f, 6f), -R.Range(4f, c.H), R.Range(-10f, 10f),
                            -R.Range(6f, 20f), R.Range(0.4f, 0.8f), R.Chance(0.5f) ? PxColor.White : _C[6],
                            R.Range(1f, 2.2f));
                    for (int i = 0; i < 2; i++)
                        _ps.Spawn(PxKind.Flake, c.X + R.Range(-6f, 6f), -R.Range(4f, c.H), R.Range(-30f, 60f),
                            R.Range(-30f, 90f), R.Range(0.9f, 1.5f), R.Chance(0.6f) ? PxColor.White : _C[6],
                            R.Range(0.5f, 1.5f));
                    _lights.Add(c.X, -c.H * 0.5f, 22f + c.H, PxColor.White, 0.45f, 0.12f);
                }
                for (int i = 0; i < 5; i++)
                    _lights.Add((_reach * (i + 0.5f)) / 5f, -18f, 40f, _C[4], 0.4f, 0.5f);
            }
            if (_broke && _t < Shatter + 0.8f && R.Chance(0.1f) && _bits.List.Count > 0)
            {
                var b = _bits.List[(int)(R.Next() * _bits.List.Count)];
                _ps.Spawn(PxKind.Star, b.X, b.Y - 1f, 0f, -3f, R.Range(0.2f, 0.4f),
                    R.Chance(0.5f) ? PxColor.White : _C[6], R.Range(0.6f, 1.5f));
            }
            _ps.Update(dt);
            _bits.Update(dt);
            _panes.Update(dt);
            _lights.Update(dt);
            PxIceLib.EndBy(_t, D, _ps, _bits, _panes);
        }

        private void DrawFrost(PxPainter p)
        {
            var C = _C;
            float fr = Front(_t);
            for (int x = -3; x <= Math.Min(fr, _reach + 6f); x++)
            {
                float q = PxMath.Clamp(x / _reach), age = _t - ReachedAt(Math.Max(0, x));
                float a = 1f - PxMath.Smooth(Melt + q * 0.35f, Melt + q * 0.35f + 0.6f, _t);
                if (a <= 0f || age < 0f) continue;
                float h = PxMath.Rand(x, 17), grow = PxMath.Smooth(0f, 0.3f, age); bool head = fr - x < 3 && fr < _reach;
                p.Dot(x, 0f, head || age < 0.06f || h < 0.3f ? PxColor.White : C[6], a);
                int L = h < 0.45f ? (int)Math.Round(grow * (1f + PxMath.Rand(x, 5) * 2.6f)) : 0;
                for (int j = 1; j <= L; j++) p.Dot(x, -j, j == L ? PxColor.White : C[5], a);
                if (L > 1 && PxMath.Rand(x, 9) < 0.5f) p.Dot(x + 1f, -L + 1f, C[6], a);
                int Dd = (int)Math.Round(grow * (2f + PxMath.Rand(x, 11) * 4f) * (1f - q * 0.3f));
                for (int j = 1; j <= Dd; j++)
                    p.Dot(x, j, PxMath.Rand(x * 31 + j, 7) < 0.06f ? PxColor.White
                        : j < 2 ? C[5] : j < 4 ? C[4] : C[3], a * (1f - j / (Dd + 1f)));
                if (head) p.Dot(x, -1f, PxColor.White);
            }
            if (fr < _reach && _t > Start)
            {
                p.Glow(fr, -2f, 16f, C[6], 0.6f);
                p.Glow(fr, -1f, 7f, PxColor.White, 0.6f);
            }
        }

        private void DrawClusters(PxPainter p)
        {
            if (_t >= Shatter) return;
            var C = _C;
            for (int pass = 0; pass <= 2; pass++)
                foreach (var c in _clusters)
                {
                    if (_t < c.T0) continue;
                    int jx = _t >= Tremble && _t < Flash ? ((int)Math.Floor(_t * 40f) + (int)Math.Round(c.X)) % 2 != 0 ? 1 : 0 : 0;
                    foreach (var b in c.Blades)
                    {
                        if ((pass == 0) != b.Back || (pass == 1) != b.Main) continue;
                        var s = Pose(c, b);
                        if (s.G <= 0f) continue;
                        float gl = (_t - Shimmer - c.Q * 0.34f) / 0.2f;
                        PxIceLib.Blade(p, s.X + jx, 0f, s.Tx + jx, s.Ty, b.W, C,
                            new PxIceLib.BladeOpts { White = s.White, Jag = b.Jag, Dim = b.Back ? 1f : 0f, Glint = gl >= 0 && gl <= 1 ? gl : -1f });
                    }
                    if (pass == 2)
                    {
                        float pop = PxMath.Clamp(1f - (_t - c.T0) / 0.15f); bool wh = _t >= Flash;
                        p.Glow(c.X + c.Main.Lean * 0.4f, -c.H * 0.45f, c.H * 0.9f + 10f, C[4],
                            (0.16f + 0.42f * pop + (wh ? 0.4f : 0f)) * (0.85f + 0.15f * (float)Math.Sin(_t * 3f + c.X)));
                        if (pop > 0f) p.Glow(c.X, -2f, 14f, PxColor.White, 0.55f * pop);
                    }
                }
        }

        public void DrawBack(PxPainter p)
        {
            DrawFrost(p);
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            DrawClusters(p);
            var C = _C;
            float k = (1f - PxMath.Smooth(Melt, Melt + 0.9f, _t)) * PxMath.Smooth(Start, Start + 0.3f, _t);
            float fr = Front(_t);
            for (int i = 0; i < 6; i++) p.Glow((fr * (i + 0.5f)) / 6f, -3f, 26f, C[4], 0.15f * k);
            if (_t >= Flash && _t < Shatter + 0.1f)
                foreach (var c in _clusters)
                    PxSim.Sparkle(p, c.X + c.Main.Lean, -c.H, 6f * (1f - PxMath.Clamp((_t - Flash) / 0.16f)),
                        C[6], C[4], 0.4f);
            _panes.Draw(p, C);
            _bits.Draw(p);
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
