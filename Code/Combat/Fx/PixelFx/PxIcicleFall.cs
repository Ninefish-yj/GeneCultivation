using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 冰锥坠落（上游 src/fx/ice/icicle-fall.js 的移植）：冰锥滴水、颤动，断根坠地扎进地面，
    /// 爆开成滑走的碎片、碎刺与卷霜。152×120、原点 (76, 100)、时长 2.6s 一次性。
    /// 破块配方改编自 Sprite Fusion 开源冰（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxIcicleFall : IPxEffect
    {
        public const int FrameW = 152;
        public const int FrameH = 120;
        public const int FrameOx = 76;
        public const int FrameOy = 100;
        public const float Duration = 2.6f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("icicle-fall", "冰锥坠落",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float D = Duration;
        private const float Root = -80f, Len = 36f, W = 12f;
        private const float Drip = 0.16f, Tremble = 0.3f, Snap = 0.6f, Free = Snap + 0.04f;
        private const float Gravity = 950f;
        private static readonly float FallT = (float)Math.Sqrt(2f * (-Root - Len) / Gravity);
        private static readonly float Impact = Free + FallT;

        private sealed class Rime { public float X, H, Stub; }

        private readonly uint[] _C;
        private readonly PxParticles _ps;
        private readonly PxBits _bits;
        private readonly PxIceLib.PxPanes _panes;
        private readonly PxLights _lights = new PxLights();
        private readonly List<Rime> _rime = new List<Rime>();
        private readonly PxMath.Rng _r;
        private float _t;
        private bool _snapped, _landed, _dripped;

        public PxIcicleFall() : this(null, 4) { }

        public PxIcicleFall(uint[] palette, int seed)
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
            _panes = new PxIceLib.PxPanes(null, OnPaneLand, OnPaneCrumble);
            for (int x = -18; x <= 18; x++)
            {
                float h = PxMath.Rand(x, seed, 2), d = Math.Abs(x) / 18f;
                float stub = h < 0.3f && Math.Abs(x) > 7
                    ? 2f + (float)Math.Round(PxMath.Rand(x, 5) * 5f * (1f - d * 0.5f)) : 0f;
                _rime.Add(new Rime { X = x, H = 1f + (float)Math.Round((0.6f + h * 1.8f) * (1f - d * 0.7f)), Stub = stub });
            }
        }

        private float Top() => Root + (_t < Free ? 0f : 0.5f * Gravity * (_t - Free) * (_t - Free));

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
            if (v < 100f) return;
            _ps.Spawn(PxKind.Vapour, x, y - 1f, _r.Range(-15f, 15f), -_r.Range(2f, 8f),
                _r.Range(0.4f, 0.6f), _C[6], _r.Range(1.4f, 2.2f));
            Splinter(x, y, q.VX, 2);
        }

        private void OnPaneCrumble(PxIceLib.Pane q) => Splinter(q.X, 0f, q.VX, 3);

        public void Update(float dt)
        {
            _t += dt;
            var R = _r;
            if (!_dripped && _t >= Drip)
            {
                _dripped = true;
                _bits.Add(new PxBit { Kind = PxBitKind.Drip, X = 0.5f, Y = Root + Len + 1f, VY = 20f, G = 0.9f, Life = 1.2f, Col = _C[6] });
            }
            if (_t > Tremble && _t < Snap && R.Chance(0.25f))
                _ps.Spawn(PxKind.Flake, R.Range(-6f, 6f), Root + R.Range(0f, 3f), R.Range(-8f, 8f), R.Range(5f, 20f),
                    R.Range(0.6f, 1.1f), R.Chance(0.5f) ? PxColor.White : _C[6], R.Range(0.5f, 1.1f));
            if (!_snapped && _t >= Snap)
            {
                _snapped = true;
                _lights.Add(0f, Root + 4f, 24f, PxColor.White, 0.6f, 0.1f);
                _lights.Add(0f, Root + 4f, 32f, _C[5], 0.4f, 0.3f);
                for (int i = 0; i < 7; i++)
                {
                    float a = R.Range(0f, PxMath.TAU), sp = R.Range(30f, 110f);
                    _bits.Add(new PxBit
                    {
                        Kind = PxBitKind.Shard, X = R.Range(-4f, 4f), Y = Root + 2f,
                        VX = (float)Math.Cos(a) * sp, VY = (float)Math.Sin(a) * sp - 20f,
                        G = 0.8f, Drag = 0.8f, Bounce = 0.3f, Life = R.Range(0.5f, 0.9f),
                        A = R.Range(0f, PxMath.TAU), VA = R.Range(-20f, 20f), S = R.Range(1f, 2f),
                        Col = _C[R.Int(5, 7)]
                    });
                }
                for (int i = 0; i < 3; i++)
                    _ps.Spawn(PxKind.Vapour, R.Range(-5f, 5f), Root + 2f, R.Range(-25f, 25f), R.Range(-5f, 5f),
                        R.Range(0.4f, 0.7f), _C[6], R.Range(1.6f, 2.6f));
                for (int i = 0; i < 5; i++)
                    _ps.Spawn(PxKind.Flake, R.Range(-6f, 6f), Root + 2f, R.Range(-30f, 30f), R.Range(-20f, 20f),
                        R.Range(0.6f, 1.2f), R.Chance(0.5f) ? PxColor.White : _C[6], R.Range(0.5f, 1.3f));
            }
            if (_t > Free && _t < Impact && R.Chance(0.5f))
            {
                float tp = Top();
                _ps.Spawn(PxKind.Mote, R.Range(-3f, 3f), tp + R.Range(0f, Len * 0.6f), R.Range(-10f, 10f),
                    R.Range(-40f, -10f), R.Range(0.2f, 0.35f), R.Chance(0.5f) ? _C[6] : _C[5], 0.6f);
            }
            if (!_landed && _t >= Impact)
            {
                _landed = true;
                float tp = -Len;
                _lights.Add(0f, -16f, 46f, PxColor.White, 0.85f, 0.12f);
                _lights.Add(0f, -16f, 58f, _C[4], 0.5f, 0.5f);
                var parts = new List<List<float[]>>
                {
                    new List<float[]> { new[] { -W / 2f, tp }, new[] { W / 2f, tp }, new[] { 0.5f, 0f } }
                };
                foreach (var v in new[] { 0.3f, 0.58f, 0.8f })
                {
                    var next = new List<List<float[]>>();
                    foreach (var poly in parts)
                        next.AddRange(PxIceLib.SplitPoly(poly, 0f, tp + Len * v + R.Range(-2f, 2f), R.Range(-0.4f, 0.4f)));
                    parts = next;
                }
                {
                    var next = new List<List<float[]>>();
                    foreach (var poly in parts)
                    {
                        var m = PxIceLib.Centroid(poly);
                        if (m.Area > 22f)
                            next.AddRange(PxIceLib.SplitPoly(poly, m.X, m.Y, (float)Math.PI / 2f + R.Range(-0.5f, 0.5f)));
                        else next.Add(poly);
                    }
                    parts = next;
                }
                foreach (var part in parts)
                {
                    var m = PxIceLib.Centroid(part);
                    float side = m.X < 0.5f ? -1f : 1f, low = PxMath.Clamp(-m.Y / Len);
                    var pts = new List<float[]>();
                    foreach (var q in part) pts.Add(new[] { q[0] - m.X, q[1] - m.Y });
                    _panes.Add(new PxIceLib.Pane
                    {
                        Pts = pts, X = m.X, Y = m.Y, VX = side * R.Range(30f, 110f) + R.Range(-15f, 15f),
                        VY = -R.Range(70f, 200f) * (0.4f + low), VA = R.Range(-12f, 12f),
                        F = R.Range(-0.7f, 0.7f), VF = R.Range(-8f, 8f), Lit = 0.75f, G = 0.9f,
                        Drag = 0.6f, Bounce = 0.35f, Solid = true, Ridge = (float)Math.PI / 2f, Brittle = 2,
                        Crumble = R.Range(0.15f, 0.45f), Life = R.Range(1f, 1.4f)
                    });
                }
                for (int i = 0; i < 52; i++)
                {
                    float a = -(float)Math.PI / 2f + R.Range(-1.25f, 1.25f), sp = R.Range(60f, 230f);
                    _bits.Add(new PxBit
                    {
                        Kind = R.Chance(0.15f) ? PxBitKind.Chunk : PxBitKind.Shard,
                        X = R.Range(-3f, 3f), Y = -R.Range(1f, 10f), VX = (float)Math.Cos(a) * sp, VY = (float)Math.Sin(a) * sp,
                        G = 0.85f, Drag = 0.6f, Bounce = 0.32f, Life = R.Range(0.6f, 1.2f),
                        A = R.Range(0f, PxMath.TAU), VA = R.Range(-22f, 22f), S = R.Range(1.2f, 3f),
                        Col = _C[R.Int(4, 7)], Ramp = new[] { _C[1], _C[3], _C[4], _C[6], _C[7] }
                    });
                }
                for (int i = 0; i < 10; i++)
                {
                    float s = R.Sign();
                    _ps.Spawn(PxKind.Vapour, s * R.Range(0f, 8f), -R.Range(1f, 6f), s * R.Range(25f, 90f), -R.Range(2f, 14f),
                        R.Range(0.6f, 1.1f), _C[6], R.Range(2.2f, 3.8f));
                }
                for (int i = 0; i < 12; i++)
                    _ps.Spawn(PxKind.Flake, R.Range(-6f, 6f), -R.Range(2f, 16f), R.Range(-70f, 70f), R.Range(-30f, 110f),
                        R.Range(1f, 1.5f), R.Chance(0.6f) ? PxColor.White : _C[6], R.Range(0.5f, 1.5f));
                for (int i = 0; i < 6; i++)
                    _ps.Spawn(PxKind.Star, R.Range(-24f, 24f), -R.Range(4f, 34f), R.Range(-10f, 10f), -R.Range(4f, 14f),
                        R.Range(0.4f, 0.8f), R.Chance(0.5f) ? PxColor.White : _C[6], R.Range(1f, 2.2f));
            }
            if (_landed && _t < Impact + 0.9f && R.Chance(0.08f) && _bits.List.Count > 0)
            {
                var b = _bits.List[(int)(R.Next() * _bits.List.Count)];
                _ps.Spawn(PxKind.Star, b.X, b.Y - 1f, 0f, -3f, R.Range(0.2f, 0.4f),
                    R.Chance(0.5f) ? PxColor.White : _C[6], R.Range(0.6f, 1.4f));
            }
            _ps.Update(dt);
            _bits.Update(dt);
            _panes.Update(dt);
            _lights.Update(dt);
            PxIceLib.EndBy(_t, D, _ps, _bits, _panes);
        }

        private void Icicle(PxPainter p, float x, float top, float len, float w, float tilt, float cut, bool white, float glint)
        {
            var C = _C;
            float Hw(float u) => (w / 2f) * (float)Math.Pow(1f - u, 0.75f)
                * (1f + 0.14f * (float)Math.Sin(u * 13f + 0.5f)) * (u < 0.08f ? 1.15f : 1f) + 0.3f;
            p.Shade(x - w / 2f - 4f, top - 1f, x + w / 2f + 4f + Math.Abs(tilt) * len, top + len + 1f, (px, py, o) =>
            {
                float u = (py - top) / len, cx = x + tilt * len * u + 0.7f * (float)Math.Sin(u * 6f + 1f), s = px - cx;
                if (u < cut || u > 1f) return;
                float h = Hw(u);
                if (Math.Abs(s) > h + 1f) return;
                if (Math.Abs(s) > h) { o.C = C[1]; return; }
                if (white) { o.C = PxColor.White; return; }
                float q = s / h; bool ring = (float)Math.Sin(u * 13f + 0.5f) > 0.7f;
                o.C = u > 0.88f ? PxColor.White
                    : q < -0.72f ? C[6]
                    : q < -0.2f ? (ring ? C[7] : C[5])
                    : q < 0.18f ? (u < 0.72f ? C[7] : C[6])
                    : q > 0.8f ? C[2]
                    : Math.Abs(q - 0.45f) < 0.1f && u > 0.15f && u < 0.6f ? C[5]
                    : q < 0.6f ? C[4] : C[3];
                if (glint >= 0 && q < 0.25f && Math.Abs(u - glint) < 0.06f) o.C = PxColor.White;
            });
        }

        public void DrawBack(PxPainter p)
        {
            var C = _C;
            if (_t > Tremble && _t < Impact + 0.05f)
            {
                float k = _t < Free ? PxMath.Seg(_t, Tremble, Free) * 0.35f
                    : 0.35f + 0.65f * PxMath.Seg(_t, Free, Impact);
                float rx = 3f + 7f * k;
                for (int x = (int)Math.Floor(-rx); x <= (int)Math.Ceiling(rx); x++)
                {
                    float f = 1f - (x / rx) * (x / rx);
                    p.Blend(x + 0.5f, 0f, C[0], 0.7f * k * f);
                    if (Math.Abs(x) < rx * 0.7f) p.Blend(x + 0.5f, 1f, C[0], 0.45f * k * f);
                }
            }
            if (_t >= Impact)
            {
                float g = PxMath.OutCubic(PxMath.Seg(_t, Impact, Impact + 0.25f));
                float out_ = 1f - PxMath.Smooth(Impact + 0.8f, Impact + 1.5f, _t);
                for (int x = -26; x <= 26; x++)
                {
                    float d = Math.Abs(x + 0.5f) / 26f, h = PxMath.Rand(x, 23);
                    float a = out_ * PxMath.Clamp((g * 1.15f - d) / 0.15f);
                    if (a <= 0f) continue;
                    p.Dot(x, 0f, h < 0.35f || d > g - 0.12f ? PxColor.White : C[6], a);
                    if (h < 0.4f)
                    {
                        int n = (int)Math.Round((1f + PxMath.Rand(x, 3) * 2.5f) * (1f - d));
                        for (int j = 1; j <= n; j++)
                            p.Dot(x + Math.Sign(x) * (j > 1 ? 1 : 0), -j, j > 1 ? PxColor.White : C[5], a);
                    }
                    int Dd = (int)Math.Round((2f + PxMath.Rand(x, 7) * 3f) * (1f - d * 0.6f));
                    for (int j = 1; j <= Dd; j++) p.Dot(x, j, j < 2 ? C[5] : C[4], a * (1.1f - j / 6f));
                }
                float k = PxMath.Seg(_t, Impact, Impact + 0.35f);
                if (k < 1f)
                    PxSim.Band(p, 0f, 0.5f, 6f + 34f * PxMath.OutCubic(k), 0.18f, Math.Max(1f, 4f * (1f - k)),
                        1.1f - k, new[] { C[3], C[4], C[5], C[6] }, a => (float)Math.Sin(a) < 0f);
            }
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            var C = _C;
            float ra = 1f - PxMath.Smooth(D - 0.7f, D - 0.2f, _t);
            foreach (var r in _rime)
            {
                for (int j = 0; j <= (int)r.H; j++)
                    p.Dot(r.X, Root - 1 - j, j == (int)r.H ? PxColor.White : j == (int)r.H - 1 ? C[6] : j == 0 ? C[3] : C[5], ra);
                for (int j = 0; j < (int)r.Stub; j++)
                    p.Dot(r.X, Root + j, j == (int)r.Stub - 1 ? PxColor.White : j == 0 ? C[5] : C[4], ra);
                if (r.Stub > 4) p.Dot(r.X + 1f, Root, C[3], ra);
            }
            if (_snapped)
                for (int x = (int)(-W / 2f + 1); x <= (int)(W / 2f - 1); x++)
                {
                    int L = 1 + (int)Math.Round(PxMath.Rand(x, 77) * 2.5f);
                    for (int j = 0; j < L; j++)
                        p.Dot(x, Root + j, j == L - 1 ? (_t < Snap + 0.15f ? PxColor.White : C[6]) : x < 0 ? C[5] : C[3], ra);
                }
            p.Glow(0f, Root, 18f, C[4], 0.3f * ra);
            if (_t >= Impact)
            {
                float k = PxMath.Seg(_t, Impact, Impact + 0.35f);
                if (k < 1f)
                    PxSim.Band(p, 0f, 0.5f, 6f + 34f * PxMath.OutCubic(k), 0.18f, Math.Max(1f, 4f * (1f - k)),
                        1.1f - k, new[] { C[3], C[4], C[5], C[6] }, a => (float)Math.Sin(a) >= 0f, k < 0.15f);
                if (_t < Impact + 0.22f)
                    PxSim.Sparkle(p, 0.5f, -3f, 10f * PxMath.OutBack(Math.Min(1f, (_t - Impact) / 0.05f)) * (1f - (_t - Impact) / 0.22f),
                        C[6], C[4], 0.7f);
            }
            if (_t < Impact)
            {
                float tp = Top();
                int jx = _t > Tremble && _t < Snap ? ((int)Math.Floor(_t * 36f) % 2 != 0 ? 1 : 0)
                    * (int)Math.Round(PxMath.Seg(_t, Tremble, Snap) * 1.4f + 0.4f) : 0;
                bool falling = _t >= Free;
                float sp = falling ? Gravity * (_t - Free) : 0f;
                if (falling)
                    foreach (var d in new[] { new[] { -3f, 0.7f }, new[] { 0.5f, 1f }, new[] { 4f, 0.6f } })
                    {
                        float L = Math.Min(30f, sp * 0.07f) * d[1];
                        if (L > 2f) p.Line(d[0], tp - L, d[0], tp + 3f,
                            u => u > 0.75f ? C[6] : u > 0.4f ? C[4] : C[3]);
                    }
                float gl = (_t - 0.04f) / 0.3f;
                Icicle(p, jx + 0.5f, tp, Len, W, 0f, 0f,
                    _t >= Impact - 0.025f || (_t >= Snap && _t < Snap + 0.03f), gl >= 0 && gl <= 1 ? gl : -1f);
                if (_snapped && _t < Snap + 0.12f)
                    p.Line(-W / 2f - 1f, Root + 1f, W / 2f + 1f, Root + 1f, PxColor.White);
                p.Glow(0.5f, tp + Len * 0.5f, 20f, C[4], 0.28f);
                if (_t < Drip)
                {
                    float s = PxMath.Seg(_t, 0f, Drip);
                    p.Dot(0.5f, Root + Len + 1f, C[6], s);
                    if (s > 0.6f) p.Px(0.5f, Root + Len + 2f, PxColor.White);
                }
            }
            _panes.Draw(p, C);
            _bits.Draw(p);
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
