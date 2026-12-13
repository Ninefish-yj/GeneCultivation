using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 冰块碎裂（上游 src/fx/ice/ice-shatter.js 的移植）：一块冰左侧受击——震动、裂纹爬面、
    /// 白闪后爆成碎块翻滚弹跳滑走，卷出一轮冰尘。224×112、原点 (68, 90)、时长 2.8s 一次性。
    /// 裂纹与爆碎配方改编自 Sprite Fusion 开源冰（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxIceShatter : IPxEffect
    {
        public const int FrameW = 224;
        public const int FrameH = 112;
        public const int FrameOx = 68;
        public const int FrameOy = 90;
        public const float Duration = 2.8f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("ice-shatter", "冰块碎裂",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float D = Duration;
        private const float Hit = 0.26f, Crack2 = 0.4f, Shiver = 0.54f, Flash = 0.62f, Burst = 0.68f;

        private static readonly List<float[]> Front = new List<float[]>
        {
            new[] { -16f, 0f }, new[] { -16f, -28f }, new[] { 12f, -28f }, new[] { 12f, 0f }
        };
        private static readonly List<float[]> Top = new List<float[]>
        {
            new[] { -16f, -28f }, new[] { -8f, -34f }, new[] { 20f, -34f }, new[] { 12f, -28f }
        };
        private static readonly List<float[]> Side = new List<float[]>
        {
            new[] { 12f, 0f }, new[] { 12f, -28f }, new[] { 20f, -34f }, new[] { 20f, -6f }
        };
        private static readonly List<float[]> Sil = new List<float[]>
        {
            new[] { -16f, 0f }, new[] { -16f, -28f }, new[] { -8f, -34f }, new[] { 20f, -34f },
            new[] { 20f, -6f }, new[] { 12f, 0f }
        };
        private static readonly float[] HitAt = { -16f, -15f };
        private static readonly List<float[]> Plane = new List<float[]>
        {
            new[] { -16f, -21f }, new[] { -5f, -28f }, new[] { 3f, -13f }, new[] { -16f, -9f }
        };
        private static readonly List<float[]> Shade = new List<float[]>
        {
            new[] { 5f, -28f }, new[] { 12f, -28f }, new[] { 12f, -10f }
        };

        private sealed class Scuff { public float X, T; }

        private readonly uint[] _C;
        private readonly PxParticles _ps;
        private readonly PxBits _bits;
        private readonly PxIceLib.PxPanes _panes;
        private readonly PxLights _lights = new PxLights();
        private readonly List<Scuff> _scuffs = new List<Scuff>();
        private readonly List<float[]> _veins = new List<float[]>();
        private readonly List<float[]> _bubbles = new List<float[]>();
        private readonly List<List<float[]>> _cracks, _cracks2;
        private readonly PxMath.Rng _r;
        private float _t;
        private bool _struck, _wave2, _white, _burst;

        public PxIceShatter() : this(null, 6) { }

        public PxIceShatter(uint[] palette, int seed)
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
            _panes = new PxIceLib.PxPanes(null, OnPaneLand, OnPaneCrumble, OnPaneSkid);

            for (int k = 0; k < 3; k++)
            {
                float x = _r.Range(-12f, 8f), y = _r.Range(-24f, -6f), a = _r.Range(0f, PxMath.TAU);
                for (int i = 0; i < 9; i++)
                {
                    a += _r.Range(-0.6f, 0.6f);
                    x += (float)Math.Cos(a) * 1.5f;
                    y += (float)Math.Sin(a) * 1.2f;
                    if (x < -14 || x > 10 || y < -26 || y > -2) break;
                    _veins.Add(new[] { (float)Math.Floor(x), (float)Math.Floor(y) });
                }
            }
            for (int k = 0; k < 5; k++)
                _bubbles.Add(new[] { _r.Int(-12, 8), _r.Int(-23, -4), _r.Chance(0.4f) ? 1f : 0f });

            bool Inside(float x, float y) => PxIceLib.InPoly(Sil, x, y);
            _cracks = PxIceLib.Fractures(_r, Inside, HitAt[0] + 1f, HitAt[1], 4,
                new PxIceLib.FractureOpts { Len = 8, A0 = -0.9f, Spread = 1.9f });
            _cracks2 = PxIceLib.Fractures(_r, Inside, HitAt[0] + 1f, HitAt[1], 6,
                new PxIceLib.FractureOpts { Len = 18, A0 = -1.3f, Spread = 2.7f, Fork = 0.16f });
        }

        private void Splinter(float x, float y, float vx, int n)
        {
            for (int i = 0; i < n; i++)
                _bits.Add(new PxBit
                {
                    Kind = PxBitKind.Shard, X = x + _r.Range(-2f, 2f), Y = y - 1f,
                    VX = vx * 0.6f + _r.Range(-35f, 45f), VY = -_r.Range(30f, 100f),
                    G = 0.8f, Drag = 0.6f, Bounce = 0.35f, Life = _r.Range(0.4f, 0.8f),
                    A = _r.Range(0f, PxMath.TAU), VA = _r.Range(-18f, 18f), S = _r.Range(1.2f, 2.4f),
                    Col = _C[_r.Int(4, 7)]
                });
        }

        private void OnPaneLand(PxIceLib.Pane q, float x, float y, float v)
        {
            if (v < 100f) return;
            _ps.Spawn(PxKind.Vapour, x, y - 1f, q.VX * 0.3f + _r.Range(-15f, 15f), -_r.Range(2f, 10f),
                _r.Range(0.4f, 0.7f), _C[6], _r.Range(1.6f, 2.8f));
            Splinter(x, y, q.VX, 2);
            if (_r.Chance(0.3f))
                _ps.Spawn(PxKind.Star, x, y - 3f, 0f, -5f, _r.Range(0.2f, 0.4f), PxColor.White, _r.Range(0.8f, 1.6f));
        }

        private void OnPaneSkid(PxIceLib.Pane q, float x, float y)
        {
            if (_r.Chance(0.5f)) _scuffs.Add(new Scuff { X = (float)Math.Round(x + _r.Range(-1f, 1f)), T = 0f });
        }

        private void OnPaneCrumble(PxIceLib.Pane q)
        {
            Splinter(q.X, 0f, q.VX, 3);
            _ps.Spawn(PxKind.Vapour, q.X, -1f, _r.Range(-10f, 14f), -_r.Range(2f, 6f),
                _r.Range(0.4f, 0.7f), _C[6], _r.Range(1.2f, 2f));
        }

        private int Jolt()
        {
            if (_t >= Hit && _t < Hit + 0.05f) return 2;
            if (_t >= Hit + 0.05f && _t < Hit + 0.12f) return 1;
            if (_t >= Shiver && _t < Flash) return (int)Math.Floor(_t * 40f) % 2 != 0 ? 1 : 0;
            return 0;
        }

        private void Chop(List<float[]> pts, float max, int depth, List<List<float[]>> out_)
        {
            var c = PxIceLib.Centroid(pts);
            if (c.Area < max || depth > 4) { out_.Add(pts); return; }
            foreach (var q in PxIceLib.SplitPoly(pts, c.X + _r.Range(-1f, 1f), c.Y + _r.Range(-1f, 1f), _r.Range(0f, (float)Math.PI)))
                Chop(q, max, depth + 1, out_);
        }

        private void Explode()
        {
            var faces = new (List<float[]> pts, float tone, float max)[]
            {
                (Front, 0.6f, 46f), (Top, 1f, 40f), (Side, 0.3f, 46f)
            };
            foreach (var face in faces)
            {
                var parts = new List<List<float[]>>();
                Chop(face.pts, face.max, 0, parts);
                foreach (var part in parts)
                {
                    var m = PxIceLib.Centroid(part);
                    float dx = m.X - HitAt[0], dy = m.Y - HitAt[1], d = (float)Math.Sqrt(dx * dx + dy * dy); if (d < 1e-6f) d = 1f;
                    float sp = _r.Range(50f, 150f) * (0.7f + 0.3f * (1f - d / 40f));
                    var pts = new List<float[]>();
                    foreach (var q in part) pts.Add(new[] { q[0] - m.X, q[1] - m.Y });
                    _panes.Add(new PxIceLib.Pane
                    {
                        Pts = pts, X = m.X, Y = m.Y,
                        VX = (dx / d) * sp * 0.9f + _r.Range(40f, 110f),
                        VY = (dy / d) * sp * 0.4f - _r.Range(60f, 200f),
                        VA = _r.Range(-10f, 10f), F = _r.Range(-0.9f, 0.9f), VF = _r.Range(-7f, 7f),
                        Tone = face.tone, Lit = face.tone, G = 0.9f, Drag = 0.5f, Bounce = 0.38f,
                        Solid = true, Brittle = 3, Crumble = _r.Range(0.25f, 0.6f), Life = _r.Range(1.5f, 1.9f)
                    });
                }
            }
            for (int i = 0; i < 46; i++)
            {
                float x = _r.Range(-15f, 19f), y = -_r.Range(1f, 33f);
                float dx = x - HitAt[0], dy = y - HitAt[1], d = (float)Math.Sqrt(dx * dx + dy * dy); if (d < 1e-6f) d = 1f;
                if (!PxIceLib.InPoly(Sil, x, y)) continue;
                float sp = _r.Range(60f, 200f);
                _bits.Add(new PxBit
                {
                    Kind = _r.Chance(0.15f) ? PxBitKind.Chunk : PxBitKind.Shard,
                    X = x, Y = y, VX = (dx / d) * sp * 0.8f + _r.Range(20f, 90f),
                    VY = (dy / d) * sp * 0.4f - _r.Range(60f, 240f),
                    G = 0.85f, Drag = 0.6f, Bounce = 0.32f, Life = _r.Range(0.8f, 1.4f),
                    A = _r.Range(0f, PxMath.TAU), VA = _r.Range(-22f, 22f), S = _r.Range(1.2f, 3.4f),
                    Col = _C[_r.Int(4, 7)], Ramp = new[] { _C[1], _C[3], _C[4], _C[6], _C[7] }
                });
            }
            for (int i = 0; i < 9; i++)
                _ps.Spawn(PxKind.Vapour, _r.Range(-6f, 18f), -_r.Range(1f, 6f), _r.Range(10f, 130f), -_r.Range(2f, 12f),
                    _r.Range(0.6f, 1.1f), _C[6], _r.Range(2.2f, 3.8f));
            for (int i = 0; i < 5; i++)
                _ps.Spawn(PxKind.Dust, _r.Range(-6f, 16f), -_r.Range(1f, 4f), _r.Range(30f, 110f), -_r.Range(2f, 8f),
                    _r.Range(0.5f, 0.9f), _C[5], _r.Range(1.6f, 2.8f));
            for (int i = 0; i < 4; i++)
                _ps.Spawn(PxKind.Vapour, _r.Range(-8f, 18f), -_r.Range(8f, 28f), _r.Range(-10f, 50f), -_r.Range(8f, 24f),
                    _r.Range(0.6f, 1f), _C[6], _r.Range(2.6f, 4f));
            for (int i = 0; i < 16; i++)
            {
                float a = _r.Range(-(float)Math.PI * 0.9f, -0.1f), sp = _r.Range(40f, 140f);
                _ps.Spawn(PxKind.Flake, _r.Range(-8f, 16f), -_r.Range(6f, 28f), (float)Math.Cos(a) * sp + 20f,
                    (float)Math.Sin(a) * sp, _r.Range(1f, 1.6f), _r.Chance(0.6f) ? PxColor.White : _C[6], _r.Range(0.5f, 1.6f));
            }
            for (int i = 0; i < 7; i++)
                _ps.Spawn(PxKind.Star, _r.Range(-14f, 40f), -_r.Range(4f, 40f), _r.Range(-8f, 16f), -_r.Range(4f, 16f),
                    _r.Range(0.4f, 0.8f), _r.Chance(0.5f) ? PxColor.White : _C[6], _r.Range(1f, 2.4f));
            _lights.Add(2f, -17f, 64f, PxColor.White, 0.85f, 0.14f);
            _lights.Add(16f, -18f, 86f, _C[4], 0.5f, 0.55f);
        }

        public void Update(float dt)
        {
            _t += dt;
            var R = _r;
            if (!_struck && _t >= Hit)
            {
                _struck = true;
                _lights.Add(HitAt[0], HitAt[1], 24f, PxColor.White, 0.6f, 0.08f);
                _lights.Add(HitAt[0] + 6f, HitAt[1], 40f, _C[5], 0.4f, 0.3f);
                for (int i = 0; i < 12; i++)
                {
                    float a = (float)Math.PI + R.Range(-0.9f, 0.9f), sp = R.Range(50f, 120f);
                    _ps.Spawn(PxKind.Spark, HitAt[0] - 1f, HitAt[1], (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 40f,
                        R.Range(0.15f, 0.4f));
                }
                for (int i = 0; i < 6; i++)
                {
                    float a = (float)Math.PI + R.Range(-1f, 0.8f), sp = R.Range(40f, 100f);
                    _bits.Add(new PxBit
                    {
                        Kind = PxBitKind.Shard, X = HitAt[0] - 1f, Y = HitAt[1] + R.Range(-2f, 2f),
                        VX = (float)Math.Cos(a) * sp, VY = (float)Math.Sin(a) * sp - 60f,
                        G = 0.85f, Drag = 0.6f, Bounce = 0.3f, Life = R.Range(0.5f, 0.9f),
                        A = R.Range(0f, PxMath.TAU), VA = R.Range(-20f, 20f), S = R.Range(1.2f, 2.4f),
                        Col = _C[R.Int(5, 7)]
                    });
                }
            }
            if (!_wave2 && _t >= Crack2)
            {
                _wave2 = true;
                _lights.Add(0f, -16f, 36f, _C[6], 0.35f, 0.15f);
                for (int i = 0; i < 3; i++)
                    _bits.Add(new PxBit
                    {
                        Kind = PxBitKind.Shard, X = R.Range(-14f, 18f), Y = -R.Range(4f, 30f),
                        VX = R.Range(-30f, 30f), VY = -R.Range(10f, 50f),
                        G = 0.85f, Drag = 0.6f, Bounce = 0.3f, Life = R.Range(0.4f, 0.7f),
                        A = R.Range(0f, PxMath.TAU), VA = R.Range(-20f, 20f), S = R.Range(1f, 2f),
                        Col = _C[R.Int(5, 7)]
                    });
            }
            if (!_white && _t >= Flash)
            {
                _white = true;
                _lights.Add(2f, -17f, 44f, PxColor.White, 0.7f, 0.08f);
            }
            if (!_burst && _t >= Burst) { _burst = true; Explode(); }
            if (_burst && _t < Burst + 1f && R.Chance(0.08f) && _bits.List.Count > 0)
            {
                var b = _bits.List[(int)(R.Next() * _bits.List.Count)];
                _ps.Spawn(PxKind.Star, b.X, b.Y - 1f, 0f, -3f, R.Range(0.2f, 0.4f),
                    R.Chance(0.5f) ? PxColor.White : _C[6], R.Range(0.6f, 1.5f));
            }
            for (int i = _scuffs.Count - 1; i >= 0; i--)
            {
                _scuffs[i].T += dt;
                if (_scuffs[i].T > 0.9f) _scuffs.RemoveAt(i);
            }
            _ps.Update(dt);
            _bits.Update(dt);
            _panes.Update(dt);
            _lights.Update(dt);
            PxIceLib.EndBy(_t, D, _ps, _bits, _panes);
        }

        private void DrawBlock(PxPainter p)
        {
            if (_t >= Burst) return;
            int jx = Jolt();
            bool wh = _t >= Flash;
            float sweep = -40f + 70f * PxMath.Seg(_t, 0.04f, 0.3f);
            var C = _C;
            List<float[]> Off(List<float[]> pts)
            {
                var r = new List<float[]>();
                foreach (var q in pts) r.Add(new[] { q[0] + jx, q[1] });
                return r;
            }
            PxIceLib.PolySolid(p, Off(new List<float[]>
            {
                new[] { -17f, 1f }, new[] { -17f, -28.5f }, new[] { -8.3f, -35.2f }, new[] { 21f, -35.2f },
                new[] { 21f, -5.6f }, new[] { 12.5f, 1f }
            }), C[0]);
            if (wh) { PxIceLib.PolySolid(p, Off(Sil), PxColor.White); return; }

            PxIceLib.PolyFill(p, Off(Front), (x, y) =>
            {
                float lx = x - jx, d = lx + y * 0.8f;
                if (Math.Abs(d - sweep) < 1.3f && y < -6) return PxColor.White;
                if (y < -9 && (Math.Abs(d + 21f) < 1.1f || Math.Abs(d + 16.5f) < 0.6f)) return C[6];
                if (((Math.Abs(lx + 7.5f) < 0.5f && y < -6) || (Math.Abs(y + 5.5f) < 0.5f && lx > -8))
                    && ((int)Math.Floor(lx) + (int)Math.Floor(y)) % 2 == 0) return C[5];
                if (PxIceLib.InPoly(Plane, lx, y)) return y < -25.5f ? C[6] : C[5];
                if (PxIceLib.InPoly(Shade, lx, y)) return C[3];
                return y < -25.5f ? C[5] : y < -8f ? C[4] : y < -2.5f ? C[3] : C[2];
            });
            PxIceLib.PolyFill(p, Off(Top), (x, y) =>
                y > -29.5f ? C[7] : y < -32.5f ? C[5]
                : PxMath.Rand((int)Math.Floor(x), (int)Math.Floor(y), 3) < 0.08f ? C[7] : C[6]);
            PxIceLib.PolyFill(p, Off(Side), (x, y) =>
            {
                float lx = x - jx;
                return lx < 13.5f ? C[3] : Math.Abs(lx - 16.5f) < 0.6f && y < -8 ? C[3]
                    : y > (lx - 12f) * -0.75f - 3f ? C[1] : C[2];
            });
            foreach (var q in _veins) p.Px(q[0] + jx, q[1], C[5]);
            foreach (var q in _bubbles)
            {
                p.Px(q[0] + jx, q[1], C[6]);
                if (q[2] > 0) { p.Px(q[0] + jx + 1, q[1], C[5]); p.Px(q[0] + jx, q[1] + 1, C[5]); }
            }
            void E(float[] a, float[] b, uint c) => p.Line(a[0] + jx, a[1], b[0] + jx, b[1], c);
            E(new[] { -16f, -28f }, new[] { 12f, -28f }, PxColor.White);
            E(new[] { -16f, -28f }, new[] { -8f, -34f }, C[6]);
            E(new[] { -8f, -34f }, new[] { 20f, -34f }, C[5]);
            E(new[] { 12f, -28f }, new[] { 20f, -34f }, C[7]);
            E(new[] { -16f, -1f }, new[] { -16f, -28f }, C[5]);
            E(new[] { 12f, -1f }, new[] { 12f, -28f }, C[6]);
            E(new[] { 20f, -6f }, new[] { 20f, -34f }, C[3]);
            E(new[] { 13f, -1f }, new[] { 20f, -6f }, C[1]);

            if (_t >= Hit) PxIceLib.DrawFractures(p, _cracks, (_t - Hit) * 170f, C, new PxIceLib.FractureDrawOpts { Ox = jx });
            if (_t >= Crack2) PxIceLib.DrawFractures(p, _cracks2, (_t - Crack2) * 200f, C, new PxIceLib.FractureDrawOpts { Ox = jx });
        }

        private void DrawFloor(PxPainter p)
        {
            var C = _C;
            float out_ = 1f - PxMath.Smooth(Burst + 0.6f, Burst + 1.5f, _t);
            if (out_ > 0f)
                for (int x = -22; x <= 26; x++)
                {
                    float d = Math.Abs(x - 2f) / 24f, h = PxMath.Rand(x, 41);
                    float a = out_ * PxMath.Clamp((1.1f - d) / 0.25f);
                    if (a <= 0f) continue;
                    p.Dot(x, 0f, h < 0.35f ? PxColor.White : C[6], a);
                    if (h < 0.4f && (x < -16 || x > 20)) p.Dot(x, -1f, C[5], a);
                    for (int j = 1; j <= 1 + (int)Math.Round(PxMath.Rand(x, 7) * 3f * (1f - d)); j++)
                        p.Dot(x, j, j < 2 ? C[5] : C[4], a * (1f - j / 5f));
                }
            foreach (var s in _scuffs)
            {
                float a = 1f - s.T / 0.9f;
                if (a > 0f) { p.Dot(s.X, 0f, s.T < 0.15f ? PxColor.White : C[6], a); p.Dot(s.X, 1f, C[4], a * 0.6f); }
            }
        }

        public void DrawBack(PxPainter p)
        {
            DrawFloor(p);
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            DrawBlock(p);
            var C = _C;
            float h = _t - Hit;
            if (h >= 0 && h < 0.2f)
            {
                PxSim.Sparkle(p, HitAt[0] - 1f, HitAt[1],
                    9f * PxMath.OutBack(Math.Min(1f, h / 0.04f)) * (1f - h / 0.2f), C[6], C[4], 0.7f);
                if (h < 0.08f) PxSim.Flare(p, HitAt[0] - 1f, HitAt[1], 14f * (1f - h / 0.08f), 1f - h / 0.08f, C);
            }
            float k = 1f - PxMath.Smooth(Burst, Burst + 0.4f, _t), crk = PxMath.Smooth(Hit, Flash, _t);
            if (k > 0f)
            {
                p.Glow(2f, -17f, 34f, C[4], (0.16f + 0.22f * crk) * k);
                p.Glow(2f, -2f, 30f, C[4], 0.14f * k);
            }
            if (_t >= Flash && _t < Burst + 0.12f)
                PxSim.Flare(p, 2f, -17f, 26f * (1f - PxMath.Clamp((_t - Flash) / 0.18f)),
                    1f - PxMath.Clamp((_t - Flash) / 0.18f), C);
            _panes.Draw(p, C);
            _bits.Draw(p);
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
