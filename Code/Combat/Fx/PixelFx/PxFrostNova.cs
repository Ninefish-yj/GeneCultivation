using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 冰霜新星（上游 src/fx/ice/frost-nova.js 的移植）：霜聚成旋转雪花，一波爆开三圈冰晶；
    /// 雪片飘散、霜面蔓延，冰化回地面。288×192、原点 (144, 150)、时长 3.4s 一次性。
    /// 注：上游 actor:2 的角色姿态/受击反馈不在裸帧比对口径内，本片只移植特效本体。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxFrostNova : IPxEffect
    {
        public const int FrameW = 288;
        public const int FrameH = 192;
        public const int FrameOx = 144;
        public const int FrameOy = 150;
        public const float Duration = 3.4f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("frost-nova", "冰霜新星",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float D = Duration;
        private const float Charge = 0.42f;
        private const float Spread = 0.62f;
        private const float Hold = 1.95f;
        private const float Melt = 0.7f;
        private const float CoreY = -24f;

        private sealed class Part
        {
            public float Dx, H, W, Lean;
        }

        private sealed class Site
        {
            public float X, D, H;
            public bool Back, Up;
            public float T0, Phase;
            public List<Part> Parts = new List<Part>();
        }

        private readonly uint[] _C;
        private readonly uint[] _Dim;
        private readonly float _reach;
        private readonly PxParticles _ps;
        private readonly PxBits _bits;
        private readonly PxLights _lights = new PxLights();
        private readonly List<Site> _sites = new List<Site>();
        private readonly PxMath.Rng _r;
        private float _t;
        private bool _released;

        public PxFrostNova() : this(null, 104f, 4) { }

        public PxFrostNova(uint[] palette, float reach, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#151a3d"), PxColor.Hex("#212f6b"), PxColor.Hex("#2c58aa"), PxColor.Hex("#3a8bd8"),
                PxColor.Hex("#62c8f4"), PxColor.Hex("#a6ecff"), PxColor.Hex("#dcfbff"), PxColor.Hex("#ffffff")
            };
            _C = PxColor.Fit(pal, 8);
            _Dim = new[] { _C[0], _C[0], _C[1], _C[2], _C[3], _C[4], _C[5], _C[6] };
            _reach = reach;
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, null, new[] { _C[7], _C[6], _C[5], _C[4] }, _C[5]);
            _bits = new PxBits(null);

            var rings = new[]
            {
                new float[][] { new[] { 0.15f, 0.24f }, new[] { 24f, 32f }, new[] { 10f, 13f } },
                new float[][] { new[] { 0.36f, 0.52f }, new[] { 13f, 19f }, new[] { 7f, 9f } },
                new float[][] { new[] { 0.62f, 0.9f }, new[] { 5f, 10f }, new[] { 4f, 6f } }
            };
            var nKid = new[] { 2, 1, 0 };
            for (int side = -1; side <= 1; side += 2)
                for (int ri = 0; ri < rings.Length; ri++)
                {
                    var ring = rings[ri];
                    int n = ri == 0 ? 2 : ri == 1 ? 3 : 4;
                    for (int i = 0; i < n; i++)
                    {
                        float q = ring[0][0] + (ring[0][1] - ring[0][0]) * (i + _r.Range(0.2f, 0.8f)) / n;
                        float h = _r.Range(ring[1][0], ring[1][1]), w = _r.Range(ring[2][0], ring[2][1]);
                        var parts = new List<Part>
                        {
                            new Part { Dx = 0f, H = h, W = w, Lean = side * h * _r.Range(0.1f, 0.28f) }
                        };
                        for (int k = 0; k < nKid[ri]; k++)
                        {
                            int s = k % 2 != 0 ? -side : side;
                            float kh = h * _r.Range(0.4f, 0.62f);
                            parts.Insert(0, new Part
                            {
                                Dx = s * _r.Range(0.3f, 0.5f) * w, H = kh, W = w * 0.62f,
                                Lean = s * kh * _r.Range(0.35f, 0.6f)
                            });
                        }
                        _sites.Add(new Site
                        {
                            X = side * q * _reach, D = q * _reach, H = h,
                            Back = (i + ri + (side > 0 ? 1 : 0)) % 2 == 1,
                            T0 = ReachedAt(q * _reach) + _r.Range(0f, 0.03f),
                            Up = false, Parts = parts, Phase = _r.Next()
                        });
                    }
                }
        }

        private float Front(float tt)
        {
            if (tt < Charge) return 0f;
            return _reach * (1f - (float)Math.Pow(1f - PxMath.Clamp((tt - Charge) / Spread), 3f));
        }

        private float ReachedAt(float d)
        {
            return Charge + Spread * (1f - (float)Math.Pow(1f - Math.Min(1f, d / _reach), 1f / 3f));
        }

        private static float Sink(float tt) => PxMath.Smooth(Hold, Hold + Melt, tt);

        private void DrawCrystals(PxPainter p, bool back)
        {
            float m = Sink(_t);
            foreach (var s in _sites)
            {
                if (!s.Up || s.Back != back || m >= 1f) continue;
                float g = PxMath.OutBack(PxMath.Clamp((_t - s.T0) / 0.1f), 2.6f);
                bool white = _t < s.T0 + 0.03f;
                float sw = (((_t - s.T0) * 0.7f + s.Phase * 3f) % 1.6f) / 0.5f;
                foreach (var q in s.Parts)
                    PxIceLib.Crystal(p, s.X + q.Dx, back ? -1f : 0f, q.H * g * (1f - m), q.W * (1f - m * 0.3f),
                        q.Lean * g * (1f - m), back ? _Dim : _C,
                        new PxIceLib.CrystalOpts { White = white, Glint = sw <= 1f ? sw : -1f });
            }
        }

        private void Ring(PxPainter p, bool back)
        {
            if (_t < Charge) return;
            float u = PxMath.Clamp((_t - Charge) / (Spread + 0.15f));
            if (u >= 1f) return;
            PxSim.Band(p, 0f, 0f, Front(_t) + 2f, 0.16f, Math.Max(2f, 10f * (float)Math.Pow(1f - u, 0.7f)),
                u < 0.75f ? 1f : (1f - u) / 0.25f, _C, g => (float)Math.Sin(g) < 0 == back, _t - Charge < 0.1f);
            if (!back)
                for (int s = -1; s <= 1; s += 2)
                    p.Glow(s * (Front(_t) + 2f), -2f, 22f, _C[5], 0.55f * (1f - u));
        }

        private void Frost(PxPainter p, float x0, float x1, float a, float edge)
        {
            var C = _C;
            for (int x = (int)Math.Floor(x0); x <= (int)Math.Ceiling(x1); x++)
            {
                float d = Math.Abs(x + 0.5f), q = d / _reach;
                float k = PxMath.Clamp((a * 1.15f - q) / 0.15f);
                if (k <= 0f) continue;
                float h = PxMath.Rand(x, 17);
                bool fresh = edge > 0 && d > edge - 3;
                int tuft = h < 0.45f ? (int)Math.Round((1f + PxMath.Rand(x, 5) * 3f) * (1f - q * 0.6f)) : 0;
                int Dd = (int)Math.Round((4f + PxMath.Rand(x, 11) * 4f) * (1f - q * 0.5f));
                p.Dot(x, 0f, fresh || h < 0.25f ? PxColor.White : C[6], k);
                for (int j = 1; j <= tuft; j++) p.Dot(x, -j, j == tuft ? PxColor.White : C[5], k);
                if (tuft > 1 && PxMath.Rand(x, 9) < 0.5f)
                    p.Dot(x + (PxMath.Rand(x, 3) < 0.5f ? -1 : 1), -tuft + 1, C[6], k);
                for (int j = 1; j <= Dd; j++)
                {
                    float v = j / (float)Dd;
                    p.Dot(x, j, PxMath.Rand(x * 31 + j, 7) < 0.06f ? PxColor.White
                        : v < 0.25f ? C[6] : v < 0.55f ? C[5] : C[4],
                        k * (1.1f - v) * (fresh ? 1.3f : 1f));
                }
            }
        }

        private void SnowflakeGather(PxPainter p, float x, float y, float L, float spin, float k)
        {
            if (L < 0.8f) return;
            for (int i = 0; i < 6; i++)
            {
                float a = spin + i * PxMath.TAU / 6f, ca = (float)Math.Cos(a), sa = (float)Math.Sin(a);
                for (float d = 0; d <= L; d += 0.5f)
                    p.Dot(x + ca * d, y + sa * d, d < L * 0.4f ? PxColor.White : _C[6], k + 0.2f);
                if (L > 3f)
                    foreach (var s in new[] { -1f, 1f })
                    {
                        float bx = x + ca * L * 0.6f, by = y + sa * L * 0.6f, ba = a + s * 0.9f;
                        for (float d = 0; d <= L * 0.35f; d += 0.5f)
                            p.Dot(bx + (float)Math.Cos(ba) * d, by + (float)Math.Sin(ba) * d, _C[5], k);
                    }
            }
            p.Px(x, y, PxColor.White);
            p.Glow(x, y, 10f + L * 3f, _C[5], 0.35f + 0.5f * k);
        }

        public void Update(float dt)
        {
            _t += dt;
            var R = _r;
            if (_t < Charge - 0.06f)
            {
                if (R.Chance(0.9f))
                {
                    float a = R.Range(0f, PxMath.TAU), Dd = R.Range(26f, 58f), T = R.Range(0.2f, 0.3f);
                    float v = (Dd * 3f) / ((float)Math.Exp(3f * T) - 1f);
                    float x = (float)Math.Cos(a) * Dd, y = Math.Min(CoreY + (float)Math.Sin(a) * Dd * 0.8f, -2f);
                    float l = (float)Math.Sqrt(x * x + (y - CoreY) * (y - CoreY)); if (l < 1e-6f) l = 1f;
                    _ps.Spawn(PxKind.Streak, x, y, (-x / l) * v, ((CoreY - y) / l) * v, T,
                        R.Chance(0.5f) ? _C[6] : _C[5]);
                }
                if (R.Chance(0.14f))
                {
                    float s = R.Sign();
                    _ps.Spawn(PxKind.Vapour, s * R.Range(28f, 60f), -R.Range(0f, 2f), -s * R.Range(35f, 70f),
                        -R.Range(0f, 3f), R.Range(0.35f, 0.5f), _C[6], R.Range(2f, 3f));
                }
            }
            if (_t >= Charge && !_released)
            {
                _released = true;
                _lights.Add(0f, CoreY, 84f, _C[4], 0.8f, 0.55f);
                _lights.Add(0f, CoreY, 45f, PxColor.White, 0.7f, 0.12f);
                var shardCols = new[] { _C[7], _C[6], _C[5] };
                for (int i = 0; i < 22; i++)
                {
                    float a = R.Range(-(float)Math.PI, 0.25f), sp = R.Range(110f, 280f);
                    _bits.Add(new PxBit
                    {
                        Kind = PxBitKind.Shard, X = R.Range(-3f, 3f), Y = CoreY,
                        VX = (float)Math.Cos(a) * sp, VY = (float)Math.Sin(a) * sp,
                        G = 0.7f, Drag = 0.6f, Bounce = 0.3f, Life = R.Range(0.9f, 1.5f),
                        A = R.Range(0f, PxMath.TAU), VA = R.Range(-20f, 20f), S = R.Range(1.5f, 3.5f),
                        Col = R.Pick(shardCols)
                    });
                }
                for (int i = 0; i < 14; i++)
                {
                    float a = R.Range(-(float)Math.PI, 0f), sp = R.Range(40f, 160f);
                    _ps.Spawn(PxKind.Flake, 0f, CoreY, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                        R.Range(1.2f, 1.8f), R.Chance(0.6f) ? PxColor.White : _C[6], R.Range(0.5f, 1.6f));
                }
            }
            float fr = Front(_t);
            if (_t > Charge && _t < Charge + Spread)
                foreach (var s in new[] { -1, 1 })
                {
                    _ps.Spawn(PxKind.Vapour, s * fr + R.Range(-2f, 2f), -R.Range(0f, 5f), s * R.Range(15f, 75f),
                        -R.Range(2f, 15f), R.Range(0.6f, 1f), R.Chance(0.7f) ? _C[6] : _C[5],
                        R.Range(3f, 5.5f) * (1f - 0.4f * fr / _reach));
                    if (R.Chance(0.45f))
                        _ps.Spawn(PxKind.Flake, s * fr, -2f, s * R.Range(10f, 45f), -R.Range(30f, 85f),
                            R.Range(1.1f, 1.9f), R.Chance(0.5f) ? PxColor.White : _C[6], R.Range(0.5f, 1.2f));
                }
            foreach (var s in _sites)
            {
                if (!s.Up && _t >= s.T0)
                {
                    s.Up = true;
                    int n = 2 + (int)Math.Round(s.H / 8f);
                    for (int i = 0; i < n; i++)
                    {
                        float a = -(float)Math.PI / 2f + R.Range(-1.3f, 1.3f), sp = R.Range(60f, 200f) * (0.5f + s.H / 40f);
                        _bits.Add(new PxBit
                        {
                            Kind = PxBitKind.Shard, X = s.X + R.Range(-3f, 3f), Y = 0f,
                            VX = (float)Math.Cos(a) * sp, VY = (float)Math.Sin(a) * sp,
                            G = 0.8f, Drag = 0.6f, Bounce = 0.3f, Life = R.Range(0.9f, 1.6f),
                            A = R.Range(0f, PxMath.TAU), VA = R.Range(-18f, 18f), S = R.Range(1.5f, 3f),
                            Col = R.Pick(new[] { _C[7], _C[6], _C[5] })
                        });
                    }
                    _ps.Spawn(PxKind.Vapour, s.X, -1f, R.Range(-30f, 30f), -R.Range(2f, 8f),
                        R.Range(0.5f, 0.9f), _C[6], R.Range(2.5f, 4f));
                    if (s.H > 10f)
                        _ps.Spawn(PxKind.Star, s.X + R.Range(-3f, 3f), -R.Range(4f, s.H * 0.8f), 0f, -3f,
                            R.Range(0.3f, 0.6f), _C[6], R.Range(1f, 2.4f));
                }
            }
            if (_t > Charge + 0.2f && _t < Hold + 0.2f)
            {
                if (R.Chance(0.5f) && _sites.Count > 0)
                {
                    var s = _sites[(int)(R.Next() * _sites.Count)];
                    if (s.Up)
                        _ps.Spawn(PxKind.Star, s.X + R.Range(-3f, 3f), -R.Range(2f, s.H * 0.9f), 0f, -3f,
                            R.Range(0.3f, 0.6f), R.Chance(0.6f) ? _C[6] : PxColor.White, R.Range(0.6f, 2.2f));
                }
                if (_t < Hold - 0.3f && R.Chance(0.16f))
                    _ps.Spawn(PxKind.Flake, R.Range(-1f, 1f) * fr, -R.Range(40f, 90f), R.Range(-5f, 5f),
                        R.Range(3f, 10f), R.Range(1.1f, 1.5f), R.Chance(0.5f) ? PxColor.White : _C[6],
                        R.Range(0.5f, 1.4f));
            }
            if (_t > Hold && _t < Hold + Melt)
            {
                if (R.Chance(0.5f) && _sites.Count > 0)
                {
                    var s = _sites[(int)(R.Next() * _sites.Count)];
                    _bits.Add(new PxBit
                    {
                        Kind = PxBitKind.Drip, X = s.X + R.Range(-3f, 3f),
                        Y = -R.Range(3f, s.H * 0.6f * (1f - Sink(_t))),
                        VY = 10f, G = 0.6f, Life = 1f, Col = _C[5]
                    });
                }
                if (R.Chance(0.25f))
                    _ps.Spawn(PxKind.Vapour, R.Range(-1f, 1f) * _reach * 0.8f, -R.Range(0f, 3f),
                        R.Range(-10f, 10f), -R.Range(6f, 16f), R.Range(0.6f, 1f), _C[5], R.Range(3f, 5f));
            }
            _ps.Update(dt);
            _bits.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            float out_ = 1f - PxMath.Smooth(Hold + 0.2f, Hold + Melt + 0.6f, _t), fr = Front(_t);
            if (out_ > 0f && _t > Charge) Frost(p, -Math.Max(12f, fr + 1f), Math.Max(12f, fr + 1f), out_, fr);
            Ring(p, true);
            DrawCrystals(p, true);
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            Ring(p, false);
            DrawCrystals(p, false);
            if (_t < Charge)
            {
                float k = _t / Charge;
                float beat = 1f + 0.25f * (float)Math.Exp(-((_t - Charge * 0.55f) * (_t - Charge * 0.55f)) / 0.002f)
                    + 0.3f * (float)Math.Exp(-((_t - Charge * 0.85f) * (_t - Charge * 0.85f)) / 0.002f);
                SnowflakeGather(p, 0f, CoreY, (2f + 5.5f * k * k) * beat, _t * 4f, k);
            }
            else if (_t < Charge + 0.22f)
            {
                float a = (_t - Charge) / 0.22f;
                PxSim.Flare(p, 0f, CoreY, 36f * (float)Math.Pow(1f - a, 1.5f), 1f - a, _C);
                p.Glow(0f, CoreY, 46f, PxColor.White, 0.6f * (1f - a));
            }
            if (_t > Charge)
            {
                float k = (1f - PxMath.Smooth(Hold, Hold + Melt + 0.3f, _t)) * (0.85f + 0.15f * (float)Math.Sin(_t * 2.4f));
                float fr = Front(_t);
                for (int i = -3; i <= 3; i++) p.Glow((i / 3.5f) * fr, -4f, 26f, _C[4], 0.16f * k);
            }
            _bits.Draw(p);
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
