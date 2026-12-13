using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 地刺（上游 nature/earth-spike.js 的移植）：地板裂缝透光隆起，一根切面石刺上顶、两侧碎片在碎块砂砾尘雾中
    /// 迸出，碎石如雨，随后分裂崩解。272×150、原点 (136, 132)、时长 3.4s 一次性。
    /// 差异：上游依赖角色骨骼姿势与命中定格（act 层），此为无 actor 的纯特效版本。
    /// 石刺/碎石配方改编自 Sprite Fusion 的开源冰刺与爆炸（MIT，© 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxEarthSpike : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("earth-spike", "地刺",
            272, 150, 136, 132, 3.4f, 30, "ground");

        private const float UP = 0.34f, RISE = 0.09f, CRACK = 1.18f, SPLIT = 1.5f, PART = 0.1f, FALL = 0.42f, SINK = 0.55f;

        private sealed class ESpike
        {
            public float X, H, W, Lean, At, Split;
            public bool Back, Main;
            public PxNatureLib.NvLook Look;
            public List<List<float[]>> Cracks;
            public bool Up, Split0;
            public float Cut, Top;
        }

        private readonly uint[] _s;
        private readonly uint[] _g;
        private readonly PxMath.Rng _rng;
        private readonly PxParticles _ps;
        private readonly PxBits _bits;
        private readonly PxLights _lights;
        private readonly List<ESpike> _spikes = new List<ESpike>();
        private readonly List<List<float[]>> _cracks = new List<List<float[]>>();
        private readonly List<(float sd, float x, float[][] pts, float s, float a)> _slabs = new List<(float, float, float[][], float, float)>();
        private readonly float _h;
        private float _t;

        public PxEarthSpike() : this(null, 62, 5) { }

        public PxEarthSpike(uint[] palette, float height, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#120c0c"), PxColor.Hex("#251917"), PxColor.Hex("#3b2a24"), PxColor.Hex("#553d31"),
                PxColor.Hex("#715440"), PxColor.Hex("#8f6e52"), PxColor.Hex("#b8966e"), PxColor.Hex("#e6d0a8")
            };
            _s = PxColor.Fit(pal, 8);
            _g = PxColor.Fit(new[]
            {
                PxColor.Hex("#4a1a0c"), PxColor.Hex("#a8401a"), PxColor.Hex("#ff8a2a"),
                PxColor.Hex("#ffd27a"), PxColor.Hex("#fff4d0")
            }, 5);
            _rng = new PxMath.Rng(seed);
            uint[] sparks = { _g[4], _g[3], _g[2], _g[1] };
            _ps = new PxParticles(seed, x => 0f, sparks);
            _bits = new PxBits(x => 0f);
            _lights = new PxLights();
            _h = height;

            var defs = new[]
            {
                (x: -_h * 0.17f, H: _h * 0.52f, W: _h * 0.22f, lean: -_h * _rng.Range(0.13f, 0.18f), at: UP + 0.045f, split: SPLIT - 0.1f, back: true),
                (x: _h * 0.18f, H: _h * 0.40f, W: _h * 0.20f, lean: _h * _rng.Range(0.11f, 0.15f), at: UP + 0.085f, split: SPLIT + 0.08f, back: false),
                (x: 0f, H: _h, W: _h * 0.36f, lean: _rng.Range(-2f, 2f), at: UP, split: SPLIT, back: false),
            };
            foreach (var d in defs)
            {
                var s = new ESpike
                {
                    X = d.x, H = d.H, W = d.W, Lean = d.lean, At = d.at, Split = d.split,
                    Back = d.back, Main = Math.Abs(d.x) < 0.01f, Look = PxNatureLib.SpikeLook(_rng)
                };
                s.Cracks = new List<List<float[]>>
                {
                    PxNatureLib.SpikeCrack(_rng, _rng.Range(0.04f, 0.16f), _rng.Range(-0.6f, -0.1f), 1),
                    PxNatureLib.SpikeCrack(_rng, _rng.Range(0.22f, 0.40f), _rng.Range(0.1f, 0.6f), -1),
                    PxNatureLib.SpikeCrack(_rng, _rng.Range(0.42f, 0.58f), _rng.Range(-0.4f, 0.4f), _rng.Sign() < 0 ? -1 : 1)
                };
                s.Cut = _rng.Range(0.24f, 0.32f);
                s.Top = 1f;
                _spikes.Add(s);
            }
            _cracks.Add(PxNatureLib.FloorCrack(_rng, -1, _rng.Range(34f, 44f)));
            _cracks.Add(PxNatureLib.FloorCrack(_rng, 1, _rng.Range(34f, 44f)));
            _cracks.Add(PxNatureLib.FloorCrack(_rng, -1, _rng.Range(14f, 20f)));
            _cracks.Add(PxNatureLib.FloorCrack(_rng, 1, _rng.Range(14f, 20f)));
            foreach (var sd in new[] { -1f, 1f })
                _slabs.Add((sd, sd * _rng.Range(13f, 16f),
                    new[] { new[] { -1.2f, -0.32f }, new[] { 1.1f, -0.42f }, new[] { 1.2f, 0.36f }, new[] { -1.1f, 0.4f } },
                    _rng.Range(5.5f, 7f), sd * _rng.Range(0.45f, 0.65f)));
        }

        private float Grown(ESpike s) => _t < s.At ? 0f : PxMath.OutBack(PxMath.Clamp((_t - s.At) / RISE), 2.2f);
        private float Open() => PxMath.OutCubic(PxMath.Clamp((_t - 0.02f) / 0.24f));
        private float Heat() => _t < UP ? PxMath.Smooth(0f, UP, _t) : 1f - PxMath.Smooth(UP, UP + 0.9f, _t);
        private float Gap(ESpike s) => PxMath.Smooth(s.Split, s.Split + PART, _t) * (s.Main ? 3f : 2f);
        private float Tip(ESpike s) => PxMath.Smooth(s.Split, s.Split + PART + FALL, _t) * 0.12f * s.H;
        private float TopAt(ESpike s) => PxMath.Lerp(1f, s.Cut, PxMath.InQuad(PxMath.Clamp((_t - s.Split - 0.04f) / FALL)));

        private void Erupt(ESpike s)
        {
            float k = s.H / _h;
            _lights.Add(s.X, -s.H * 0.4f, 30f * k + 14f, PxColor.White, 0.5f * k + 0.1f, 0.1f);
            _lights.Add(s.X, -10f, 60f * k + 20f, _g[2], 0.34f * k, 0.5f);
            int chunks = (int)Math.Round(16 * k) + 3;
            for (int i = 0; i < chunks; i++)
            {
                float a = -(float)Math.PI / 2f + _rng.Range(-1.1f, 1.1f), sp = _rng.Range(140f, 360f) * (0.6f + 0.4f * k);
                _bits.Add(new PxBit
                {
                    Kind = PxBitKind.Chunk, X = s.X + _rng.Range(-s.W / 3f, s.W / 3f), Y = -_rng.Range(1f, 6f),
                    VX = (float)Math.Cos(a) * sp, VY = (float)Math.Sin(a) * sp, G = 1f, Drag = 0.35f, Bounce = 0.32f,
                    Life = _rng.Range(1.4f, 2.4f), A = _rng.Range(0f, PxMath.TAU), VA = _rng.Range(-14f, 14f),
                    S = _rng.Range(1.6f, 3.8f) * (0.6f + 0.4f * k), Ramp = _s
                });
            }
            int grit = (int)Math.Round(55 * k) + 10;
            for (int i = 0; i < grit; i++)
            {
                float u = _rng.Range(-1f, 1f), a = -(float)Math.PI / 2f + u * 0.9f, sp = _rng.Range(90f, 330f) * (1f - 0.35f * Math.Abs(u));
                _ps.Spawn(PxKind.Grit, s.X + u * s.W * 0.4f, -1f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                    _rng.Range(1f, 2f), _rng.Pick(new[] { _s[6], _s[5], _s[4], _s[4], _s[3] }), _rng.Chance(0.4f) ? 2f : 1f);
            }
            int sparks = (int)Math.Round(9 * k) + 2;
            for (int i = 0; i < sparks; i++)
            {
                float a = -(float)Math.PI / 2f + _rng.Range(-1.2f, 1.2f), sp = _rng.Range(160f, 380f);
                _ps.Spawn(PxKind.Spark, s.X, -_rng.Range(2f, 10f), (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, _rng.Range(0.15f, 0.4f));
            }
            int skirt = (int)Math.Round(10 * k) + 3;
            for (int i = 0; i < skirt; i++)
            {
                float sd = _rng.Sign();
                _ps.Spawn(PxKind.Smoke, s.X + sd * _rng.Range(2f, 10f), -_rng.Range(1f, 4f),
                    sd * _rng.Range(50f, 170f) * (0.5f + 0.5f * k), -_rng.Range(3f, 16f), _rng.Range(0.9f, 1.6f),
                    _rng.Chance(0.5f) ? PxColor.Mix(_s[6], PxColor.Hex("#8c8494"), 0.45f) : PxColor.Mix(_s[5], PxColor.Hex("#6c6474"), 0.4f),
                    _rng.Range(3f, 5.5f) * (0.6f + 0.4f * k), _rng.Range(0f, 0.05f), PxFlag.Big);
            }
            int dust = (int)Math.Round(14 * k) + 4;
            for (int i = 0; i < dust; i++)
            {
                float sd = _rng.Sign();
                _ps.Spawn(PxKind.Dust, s.X + sd * _rng.Range(0f, 8f), -_rng.Range(0f, 3f),
                    sd * _rng.Range(40f, 160f), -_rng.Range(2f, 20f), _rng.Range(0.5f, 1f),
                    _rng.Chance(0.5f) ? PxColor.Mix(_s[6], PxColor.Hex("#8c8494"), 0.45f) : PxColor.Mix(_s[5], PxColor.Hex("#6c6474"), 0.4f),
                    _rng.Range(1.5f, 3.2f));
            }
            for (int i = 0; i < (int)Math.Round(3 * k) + 1; i++)
                _ps.Spawn(PxKind.Smoke, s.X + _rng.Range(-6f, 6f), -_rng.Range(2f, 12f),
                    _rng.Range(-20f, 20f), -_rng.Range(15f, 45f), _rng.Range(1f, 1.6f),
                    PxColor.Mix(_s[6], PxColor.Hex("#8c8494"), 0.45f), _rng.Range(4f, 6f) * k + 2f, _rng.Range(0.02f, 0.12f), PxFlag.Big);
            if (s.Main)
            {
                for (int i = 0; i < 3; i++)
                    _ps.Spawn(PxKind.Star, s.X + _rng.Range(-5f, 5f), -_rng.Range(10f, s.H * 0.9f), 0f, -3f,
                        _rng.Range(0.25f, 0.5f), _s[7], _rng.Range(1f, 2.2f), _rng.Range(0.1f, 0.4f));
                for (int i = 0; i < 14; i++)
                    _ps.Spawn(PxKind.Grit, _rng.Range(-60f, 60f), -_rng.Range(110f, 125f), _rng.Range(-15f, 15f),
                        _rng.Range(10f, 60f), _rng.Range(1.2f, 1.8f), _rng.Pick(new[] { _s[5], _s[4], _s[3] }),
                        _rng.Chance(0.35f) ? 2f : 1f, _rng.Range(0.25f, 0.9f));
            }
        }

        private void Crumble(ESpike s, float u0, float u1)
        {
            float g = Gap(s), lean = s.Lean, tp = Tip(s);
            foreach (var half in new[] { -1f, 1f })
            {
                float u = (u0 + u1) / 2f, hw = (s.W / 2f) * (float)Math.Pow(1f - u, 0.85f);
                float x = s.X + lean * u + half * (g / 2f + hw * 0.45f + tp * u), y = -u * s.H;
                if (hw < 0.8f && half > 0f) continue;
                _bits.Add(new PxBit
                {
                    Kind = PxBitKind.Chunk, X = x, Y = y, VX = half * _rng.Range(8f, 40f) + lean * 0.6f, VY = -_rng.Range(0f, 50f),
                    G = 1f, Drag = 0.3f, Bounce = 0.3f, Life = Math.Min(_rng.Range(1.1f, 1.6f), Meta.Duration - 0.15f - _t),
                    A = _rng.Range(0f, PxMath.TAU), VA = _rng.Range(-8f, 8f), S = PxMath.Clamp(hw * 0.62f, 1.6f, 4.8f),
                    Ramp = _s
                });
                for (int i = 0; i < 3; i++)
                    _ps.Spawn(PxKind.Grit, x + _rng.Range(-2f, 2f), y + _rng.Range(-2f, 2f),
                        half * _rng.Range(5f, 45f), -_rng.Range(10f, 70f), _rng.Range(0.9f, 1.6f),
                        _rng.Pick(new[] { _s[6], _s[5], _s[4], _s[3] }), _rng.Chance(0.35f) ? 2f : 1f);
            }
            if (_rng.Chance(0.5f))
                _ps.Spawn(PxKind.Dust, s.X + lean * u1 + _rng.Range(-4f, 4f), -u1 * s.H,
                    _rng.Sign() * _rng.Range(15f, 45f), _rng.Range(20f, 60f), _rng.Range(0.35f, 0.6f),
                    PxColor.Mix(_s[6], PxColor.Hex("#8c8494"), 0.45f), _rng.Range(2f, 3.5f));
        }

        private void DrawShard(PxPainter p, ESpike s)
        {
            float g = Grown(s);
            if (g <= 0f) return;
            if (_t < s.Split)
            {
                bool white = _t - s.At < 0.04f || _t > s.Split - 0.045f;
                float crack = PxMath.Smooth(CRACK + (s.Main ? 0f : 0.05f), s.Split - 0.03f, _t);
                float sw = (_t - s.At) * 0.9f - 0.15f;
                float glint = sw > 0f && sw % 1.2f < 0.55f ? (sw % 1.2f) / 0.55f : -1f;
                PxNatureLib.DrawSpike(p, s.X, 0f, s.H * g, s.W, s.Lean * Math.Min(1f, g), s.Look, _s,
                    new PxNatureLib.SpikeOpts
                    {
                        White = white, Glint = glint, Cracks = s.Cracks, Crack = crack,
                        Heat = PxMath.Smooth(CRACK, s.Split, _t), GlowRamp = _g
                    });
                return;
            }
            float top = TopAt(s), gp = Gap(s), tp = Tip(s);
            float sink = PxMath.Smooth(s.Split + FALL, s.Split + FALL + SINK, _t) * s.H * (s.Cut + 0.06f);
            if (sink >= s.H * (s.Cut + 0.05f)) return;
            foreach (var half in new[] { -1f, 1f })
                PxNatureLib.DrawSpike(p, s.X + (half * gp) / 2f, sink, s.H, s.W, s.Lean + half * tp, s.Look, _s,
                    new PxNatureLib.SpikeOpts
                    {
                        Half = (int)half, Clip = top, Floor = 0f, Cracks = s.Cracks, Crack = 1f,
                        Heat = 1f - PxMath.Smooth(s.Split, s.Split + 0.45f, _t), GlowRamp = _g
                    });
        }

        public void Update(float dt)
        {
            _t += dt;
            float f = Math.Min(1f, dt * 120f);
            if (_t < UP)
            {
                float L = Open();
                foreach (var c in _cracks)
                    if (_rng.Chance(0.35f * f))
                    {
                        var q = c[Math.Min(c.Count - 1, (int)Math.Floor(_rng.Range(0f, L) * c.Count))];
                        _ps.Spawn(PxKind.Grit, q[0], -1f, _rng.Range(-20f, 20f), -_rng.Range(30f, 110f),
                            _rng.Range(0.5f, 1f), _rng.Pick(new[] { _s[5], _s[4] }), 1f);
                        if (_rng.Chance(0.25f))
                            _ps.Spawn(PxKind.Dust, q[0], -1f, _rng.Range(-15f, 15f), -_rng.Range(4f, 14f),
                                _rng.Range(0.3f, 0.6f), PxColor.Mix(_s[5], PxColor.Hex("#6c6474"), 0.4f), _rng.Range(1.5f, 3f));
                    }
                if (_t > 0.12f && _rng.Chance(0.2f * f))
                    _ps.Spawn(PxKind.Dust, _rng.Sign() * _rng.Range(10f, 16f), -_rng.Range(1f, 4f),
                        _rng.Sign() * _rng.Range(10f, 30f), -_rng.Range(4f, 12f), _rng.Range(0.4f, 0.7f),
                        PxColor.Mix(_s[5], PxColor.Hex("#6c6474"), 0.4f), _rng.Range(2f, 3.5f));
            }
            foreach (var s in _spikes)
            {
                if (!s.Up && _t >= s.At) { s.Up = true; Erupt(s); }
                if (!s.Split0 && _t >= s.Split)
                {
                    s.Split0 = true;
                    _lights.Add(s.X, -s.H * 0.5f, 30f, PxColor.White, 0.3f, 0.08f);
                    _ps.Spawn(PxKind.Star, s.X + s.Lean * 0.5f, -s.H * 0.55f, 0f, -2f, 0.3f, _s[7], 2.5f);
                }
                if (_t >= s.Split)
                {
                    float top = TopAt(s);
                    while (s.Top - top > 0.045f || (top <= s.Cut + 1e-6f && s.Top > s.Cut + 1e-6f))
                    {
                        float u1 = s.Top, u0 = Math.Max(top, s.Top - 0.11f);
                        Crumble(s, u0, u1);
                        s.Top = u0;
                        if (u0 <= s.Cut + 1e-6f) break;
                    }
                }
                if (_t < s.Split && _t > CRACK && _rng.Chance(0.12f * f))
                {
                    float u = _rng.Range(0.1f, 0.7f);
                    _ps.Spawn(PxKind.Grit, s.X + s.Lean * u + _rng.Range(-2f, 2f), -u * s.H,
                        _rng.Range(-15f, 15f), -_rng.Range(0f, 20f), _rng.Range(0.6f, 1.1f),
                        _rng.Pick(new[] { _s[5], _s[4] }), 1f);
                    if (_rng.Chance(0.3f))
                        _ps.Spawn(PxKind.Dust, s.X + s.Lean * u, -u * s.H, _rng.Range(-10f, 10f),
                            -_rng.Range(2f, 8f), _rng.Range(0.4f, 0.7f),
                            PxColor.Mix(_s[6], PxColor.Hex("#8c8494"), 0.45f), _rng.Range(1.5f, 2.5f));
                }
                if (s.Up && _t < s.Split && _t > s.At + 0.2f && _rng.Chance(0.05f * f))
                {
                    float u = _rng.Range(0.2f, 0.8f), sd = _rng.Sign();
                    _ps.Spawn(PxKind.Grit, s.X + s.Lean * u + sd * (s.W / 2f) * (1f - u), -u * s.H,
                        sd * _rng.Range(10f, 30f), -_rng.Range(0f, 15f), _rng.Range(0.7f, 1.2f),
                        _rng.Pick(new[] { _s[6], _s[5] }), 1f);
                }
                if (s.Main && s.Up && _t < s.Split && _t > s.At + 0.25f && _rng.Chance(0.03f * f))
                    _ps.Spawn(PxKind.Star, s.X + _rng.Range(-4f, 2f), -_rng.Range(8f, s.H * 0.85f), 0f, -2f,
                        _rng.Range(0.25f, 0.45f), _rng.Chance(0.5f) ? _s[7] : _g[3], _rng.Range(0.8f, 2f));
                if (_t > s.Split + FALL && _t < s.Split + FALL + SINK * 0.8f && _rng.Chance(0.15f * f))
                    _ps.Spawn(PxKind.Dust, s.X + _rng.Range(-s.W / 2f, s.W / 2f), -_rng.Range(0f, 2f),
                        _rng.Sign() * _rng.Range(20f, 60f), -_rng.Range(0f, 5f), _rng.Range(0.4f, 0.7f),
                        PxColor.Mix(_s[5], PxColor.Hex("#6c6474"), 0.4f), _rng.Range(1.5f, 3f));
            }
            _bits.Update(dt);
            foreach (var b in _bits.List)
                if (b.Rest && b.Heat == 0f)
                {
                    b.Heat = 1f;
                    for (int i = 0; i < 2; i++)
                        _ps.Spawn(PxKind.Dust, b.X + _rng.Range(-1.5f, 1.5f), -0.5f,
                            _rng.Sign() * _rng.Range(8f, 35f), -_rng.Range(2f, 14f), _rng.Range(0.3f, 0.6f),
                            PxColor.Mix(_s[5], PxColor.Hex("#6c6474"), 0.4f), _rng.Range(1.3f, 2.6f));
                }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            float L = Open(), hk = Heat(), fade = 1f - PxMath.Smooth(Meta.Duration - 1.1f, Meta.Duration - 0.3f, _t);
            foreach (var c in _cracks)
            {
                int m = Math.Max(2, (int)Math.Ceiling(c.Count * L));
                for (int k = 1; k < m; k++)
                {
                    float x0 = c[k - 1][0], y0 = c[k - 1][1], x1 = c[k][0], y1 = c[k][1];
                    p.Line(x0, y0 + 1f, x1, y1 + 1f, _s[0], fade);
                    p.Line(x0, y0, x1, y1, hk > 0.65f ? _g[4] : hk > 0.35f ? _g[3] : hk > 0.12f ? _g[2] : hk > 0.03f ? _g[1] : _s[1], fade);
                    if (k % 2 == 0) p.Glow(x1, y1, 6f, _g[2], 0.3f * hk);
                }
            }
            if (hk > 0f) p.Glow(0f, -3f, 26f, _g[2], 0.35f * hk);
            _ps.Draw(p, "back");
            foreach (var s in _spikes) if (s.Back) DrawShard(p, s);
        }

        public void Draw(PxPainter p)
        {
            if (_t < UP + 0.02f)
            {
                float k = PxMath.Smooth(0.06f, UP, _t), hm = 8f * k, jx = (float)Math.Sin(_t * 95f) * 0.8f * k;
                if (hm > 0.6f)
                    p.Shade(-16f, -hm - 1f, 16f, 1f, (x, y, o) =>
                    {
                        float dx = (x - jx) / 15f, dy = y / hm, d = dx * dx + dy * dy;
                        if (y > 0.5f || d > 1.18f) return;
                        o.C = d > 1f ? _s[0] : dy < -0.72f ? _s[6] : dx < -0.3f ? _s[5] : dx > 0.35f ? _s[3] : _s[4];
                    });
            }
            if (_t >= UP)
            {
                float sink = PxMath.Smooth(SPLIT + FALL, SPLIT + FALL + SINK, _t) * 7f;
                float a = 1f - PxMath.Smooth(SPLIT + FALL, SPLIT + FALL + SINK, _t);
                foreach (var sl in _slabs)
                {
                    float g = PxMath.OutBack(PxMath.Clamp((_t - UP) / 0.1f), 2f);
                    if (a > 0f)
                        PxNatureLib.DrawRock(p, sl.x, -1.5f + sink, sl.s * Math.Min(1f, g), sl.a * g, sl.pts, _s, a, _t - UP < 0.04f);
                }
            }
            foreach (var s in _spikes) if (!s.Back) DrawShard(p, s);
            var m0 = _spikes[2];
            float leak = PxMath.Smooth(CRACK, SPLIT, _t) * (1f - PxMath.Smooth(SPLIT, SPLIT + 0.5f, _t));
            if (leak > 0f)
                p.GlowLine(m0.X, -4f, m0.X + m0.Lean * 0.6f, -m0.H * 0.6f, 20f, _g[2], 0.22f * leak);
            _bits.Draw(p);
            _ps.Draw(p, "front");
            var m = _spikes[2];
            float e = _t - m.At;
            if (e > 0f && e < 0.2f)
            {
                float g = PxMath.OutBack(PxMath.Clamp(e / RISE), 2.2f);
                PxSim.Sparkle(p, m.X + m.Lean, -m.H * g, 10f * (1f - e / 0.2f), _s[7], _g[3], 0.5f);
                p.GlowLine(m.X, 0f, m.X + m.Lean, -m.H * g, 10f, _g[3], 0.3f * (1f - e / 0.2f));
            }
            _lights.Draw(p);
        }
    }
}
