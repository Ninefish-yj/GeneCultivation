using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 召唤裂隙（上游 src/fx/spawn/spawn-portal.js 移植）：地面撕开一道裂隙，漩涡卷入光粒与尘烟，
    /// 喷出一缕缕光丝，随后扭曲收拢、砰地闭合。208×150、原点 (104,122)、时长 3.8s、30fps、地面底。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxSpawnPortal : IPxEffect
    {
        public const int FrameW = 208;
        public const int FrameH = 150;
        public const int FrameOx = 104;
        public const int FrameOy = 122;
        public const float Duration = 3.8f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("spawn-portal", "召唤裂隙",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float OPEN = 0.3f, BURST = 1.0f, SHUT = 1.9f, POP = 2.22f, SY = 0.34f;
        private const float BELCH0 = 0.52f, BELCH1 = 0.76f, RX = 28f;

        private sealed class Swirl { public float A, R, W, In; public uint C; }
        private sealed class Wisp { public float X, Y, VX, VY, Life, Max, Acc, Ph; public List<float[]> Tr; }
        private sealed class Ring { public float T0, Life, R0, R1, Th; public bool Hot; }

        private readonly uint[] _C;
        private readonly uint[] _SM;
        private readonly PxParticles _ps;
        private readonly PxBits _rocks;
        private readonly PxLights _lights;
        private readonly PxMath.Rng _r;
        private readonly List<Swirl> _swirl = new List<Swirl>();
        private readonly List<Wisp> _wisps = new List<Wisp>();
        private readonly List<Ring> _rings = new List<Ring>();
        private readonly HashSet<int> _done = new HashSet<int>();
        private readonly HashSet<PxBit> _dusted = new HashSet<PxBit>();
        private float _t;

        public PxSpawnPortal() : this(null, 6) { }

        public PxSpawnPortal(uint[] palette, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#12081f"), PxColor.Hex("#2a0f4d"), PxColor.Hex("#481b8c"), PxColor.Hex("#7330d0"),
                PxColor.Hex("#a35cff"), PxColor.Hex("#cf9bff"), PxColor.Hex("#f1dcff"), PxColor.Hex("#ffffff")
            };
            _C = PxColor.Fit(pal, 8);
            uint fume = PxColor.Hex("#3a3046");
            _SM = new[]
            {
                PxColor.Mix(_C[4], fume, 0.4f), PxColor.Mix(_C[3], fume, 0.3f), PxColor.Mix(_C[5], fume, 0.55f)
            };
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, ground: null,
                sparks: new[] { _C[7], _C[6], _C[5], _C[3] });
            _rocks = new PxBits(ground: null);
            _lights = new PxLights();
        }

        private float Radius(float t, float rx)
        {
            if (t < OPEN) return rx * PxMath.OutBack(PxMath.Clamp(t / OPEN), 2.2f);
            if (t < SHUT) return rx * (1f + 0.035f * (float)Math.Sin(t * 9f) + 0.1f * (float)Math.Exp(-((t - BURST - 0.05f) * (t - BURST - 0.05f)) / 0.006f));
            float k = PxMath.Clamp((t - SHUT) / (POP - SHUT));
            return rx * (k < 0.35f ? 1f + 0.1f * (float)Math.Sin((k / 0.35f) * (float)Math.PI * 0.5f) : 1.1f * (1f - (float)Math.Pow((k - 0.35f) / 0.65f, 1.6f)));
        }

        private float SpinAt(float t)
        {
            return t * 2.4f + 1.5f * PxMath.Smooth(BURST - 0.1f, BURST + 0.3f, t)
                + 10f * (float)Math.Pow(PxMath.Clamp((t - SHUT) / (POP - SHUT)), 2.2f);
        }

        private float LipAt(float th, float spin)
        {
            return 1f + 0.05f * PxMath.Noise(th * 3f + spin * 0.6f, 5) + 0.035f * PxMath.Noise(th * 8f - spin * 1.3f, 9);
        }

        private void AddSwirl(float r0)
        {
            _swirl.Add(new Swirl
            {
                A = _r.Range(0, PxMath.TAU), R = r0, W = _r.Range(2.2f, 4f), In = _r.Range(0.3f, 0.7f),
                C = _r.Pick(new[] { PxColor.White, _C[6], _C[6], _C[5] })
            });
        }

        private void Pull()
        {
            float a = _r.Range(PxMath.PI * 1.03f, PxMath.PI * 1.97f), D = _r.Range(40, 86), T = _r.Range(0.24f, 0.42f);
            float x = (float)Math.Cos(a) * D * 1.08f, y = (float)Math.Sin(a) * D * 0.85f;
            float l = (float)Math.Sqrt(x * x + y * y), v = (0.6f * l) / (1f - (float)Math.Exp(-0.6f * T));
            _ps.Spawn(PxKind.Mote, x, y, (-x / l) * v, (-y / l) * v, T,
                _r.Pick(new[] { PxColor.White, _C[6], _C[5], _C[5], _C[4] }), _r.Range(1, 1.7f));
        }

        private void Puff(int n, bool big, float sp)
        {
            for (int i = 0; i < n; i++)
            {
                float a = _r.Range(0, PxMath.TAU), d = _r.Range(0, 0.55f) * RX;
                _ps.Spawn(PxKind.Smoke, (float)Math.Cos(a) * d, (float)Math.Sin(a) * d * SY - 2f,
                    _r.Range(-1, 1) * sp * 0.6f, -_r.Range(0.4f, 1f) * sp, _r.Range(1.2f, 2.2f) * (big ? 1.15f : 0.8f),
                    _r.Pick(_SM), _r.Range(2.8f, 4.6f) * (big ? 1.15f : 0.9f),
                    big ? _r.Range(0, 0.3f) : _r.Range(0, 0.1f), big ? PxFlag.Big : PxFlag.None);
            }
        }

        private void Sparks(int n, float up, float spread)
        {
            for (int i = 0; i < n; i++)
            {
                float a = -(float)Math.PI / 2 + _r.Range(-spread, spread), sp = _r.Range(0.5f, 1f) * up;
                _ps.Spawn(PxKind.Spark, _r.Range(-0.5f, 0.5f) * RX, -1, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, _r.Range(0.35f, 0.8f));
            }
        }

        private bool Once(int k, float at) { if (_done.Contains(k) || _t < at) return false; _done.Add(k); return true; }

        public void Update(float dt)
        {
            _t += dt;
            bool shutting = _t > SHUT && _t < POP;
            if ((_t < OPEN + 0.15f || shutting) && _r.Chance(0.55f))
            {
                float s = _r.Sign(), D = _r.Range(RX * 1.3f, RX * 2.4f), T = _r.Range(0.18f, 0.3f);
                float v = (D * 3f) / ((float)Math.Exp(3f * T) - 1f);
                _ps.Spawn(PxKind.Streak, s * D, -_r.Range(0, 3), -s * v, _r.Range(-2, 2), T, _r.Chance(0.5f) ? _C[6] : _C[5]);
            }
            if (_t > 0.1f && _t < POP - 0.1f && _r.Chance(shutting ? 0.85f : _t < BURST ? 0.55f : 0.1f)) Pull();
            if (_t < POP && _t > 0.12f && _r.Chance(shutting ? 0.5f : 0.25f)) AddSwirl(_r.Range(1.1f, 1.5f));

            if (Once(0, OPEN * 0.7f))
            {
                _lights.Add(0, -8, 50, _C[4], 0.75f, 0.45f);
                _rings.Add(new Ring { T0 = _t, Life = 0.42f, R0 = RX * 0.8f, R1 = RX * 1.9f, Th = 2.5f, Hot = true });
                for (int i = 0; i < 8; i++)
                    _ps.Spawn(PxKind.Dust, _r.Sign() * _r.Range(0.7f, 1.1f) * RX, -1, _r.Sign() * _r.Range(10, 45), -_r.Range(4, 14),
                        _r.Range(0.4f, 0.7f), PxColor.Hex("#5a5070"), _r.Range(1.5f, 3f));
            }
            if (Once(1, BELCH0)) { Puff(6, false, 34); Sparks(8, 210, 0.55f); _lights.Add(0, -6, 44, _C[4], 0.6f, 0.3f); }
            if (Once(2, BELCH1)) { Puff(8, false, 40); Sparks(12, 240, 0.6f); _lights.Add(0, -6, 48, _C[4], 0.65f, 0.3f); }

            if (Once(3, BURST))
            {
                _lights.Add(0, -26, 74, _C[4], 1f, 0.75f);
                _lights.Add(0, -10, 40, PxColor.White, 0.85f, 0.14f);
                _rings.Add(new Ring { T0 = _t, Life = 0.55f, R0 = RX * 1.0f, R1 = RX * 2.5f, Th = 3.5f, Hot = true });
                _rings.Add(new Ring { T0 = _t + 0.06f, Life = 0.45f, R0 = RX * 0.8f, R1 = RX * 1.8f, Th = 2f, Hot = false });
                Puff(18, true, 70);
                Sparks(34, 400, 0.8f);
                for (int i = 0; i < 5; i++)
                {
                    float a = -(float)Math.PI / 2 + (i - 2) * 0.27f + _r.Range(-0.08f, 0.08f), sp = _r.Range(185, 235);
                    _wisps.Add(new Wisp { X = _r.Range(-4, 4), Y = -2, VX = (float)Math.Cos(a) * sp, VY = (float)Math.Sin(a) * sp, Life = _r.Range(0.75f, 1.0f), Max = 1f, Acc = 0f, Ph = _r.Range(0, PxMath.TAU), Tr = new List<float[]>() });
                }
                for (int i = 0; i < 12; i++)
                    _rocks.Add(new PxBit { Kind = PxBitKind.Chunk, X = _r.Sign() * _r.Range(0.75f, 1.05f) * RX, Y = -1, VX = _r.Range(-100, 100), VY = -_r.Range(150, 280), G = 1f, Drag = 0.4f, Bounce = 0.3f, Life = _r.Range(1.3f, 1.9f), A = _r.Range(0, PxMath.TAU), VA = _r.Range(-14, 14), S = _r.Range(1, 2.4f), Ramp = StoneRamp() });
                for (int i = 0; i < 14; i++)
                    _ps.Spawn(PxKind.Star, _r.Range(-0.8f, 0.8f) * RX, -_r.Range(4, 34), _r.Range(-30, 30), -_r.Range(10, 60),
                        _r.Range(0.5f, 1.1f), _r.Pick(new[] { PxColor.White, _C[6], _C[5] }), _r.Range(0.8f, 2f));
            }

            if (_t > OPEN && _t < SHUT && _r.Chance(0.16f)) Puff(1, false, 22);
            if (_t > OPEN && _t < SHUT + 0.1f && _r.Chance(0.06f)) Sparks(1, 160, 0.4f);

            if (Once(4, POP))
            {
                _lights.Add(0, -4, 50, _C[4], 0.95f, 0.5f);
                _lights.Add(0, -2, 28, PxColor.White, 0.9f, 0.12f);
                _rings.Add(new Ring { T0 = _t, Life = 0.35f, R0 = 2, R1 = RX * 1.9f, Th = 2.5f, Hot = true });
                for (int i = 0; i < 18; i++)
                {
                    float a = _r.Range(-PxMath.PI, 0), sp = _r.Range(90, 270);
                    _ps.Spawn(PxKind.Spark, 0, -1, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp * 0.8f, _r.Range(0.25f, 0.6f));
                }
                for (int i = 0; i < 9; i++)
                {
                    float a = _r.Range(0, PxMath.TAU), sp = _r.Range(30, 95);
                    _ps.Spawn(PxKind.Star, 0, -2, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp * 0.5f - 20, _r.Range(0.4f, 0.9f),
                        _r.Pick(new[] { PxColor.White, _C[6] }), _r.Range(0.8f, 1.8f));
                }
                for (int i = 0; i < 6; i++)
                    _ps.Spawn(PxKind.Smoke, _r.Range(-6, 6), -_r.Range(1, 4), _r.Range(-34, 34), -_r.Range(10, 30), _r.Range(0.8f, 1.3f), _SM[2], _r.Range(2.5f, 4.5f));
                for (int i = 0; i < 14; i++)
                    _ps.Spawn(PxKind.Star, _r.Range(-1, 1) * RX * 0.9f, -_r.Range(0.5f, 2), _r.Range(-4, 4), -_r.Range(0, 4),
                        _r.Range(0.6f, 1.4f), _r.Pick(new[] { _C[6], _C[5], _C[5] }), _r.Range(0.4f, 0.9f), _r.Range(0, 0.25f));
            }

            for (int i = _swirl.Count - 1; i >= 0; i--)
            {
                var s = _swirl[i]; float k = shutting ? 2.4f : 1f;
                s.A += s.W * k * dt * (1.4f / Math.Max(0.3f, s.R));
                s.R -= s.In * k * dt;
                if (s.R < 0.25f || _t > POP) _swirl.RemoveAt(i);
            }

            for (int i = _wisps.Count - 1; i >= 0; i--)
            {
                var w = _wisps[i];
                w.Tr.Insert(0, new[] { w.X, w.Y });
                if (w.Tr.Count > 12) w.Tr.RemoveAt(12);
                if ((w.Life -= dt) <= 0f || (w.VY > 0f && w.Y > -2f))
                {
                    for (int j = 0; j < 8; j++)
                    {
                        float a = _r.Range(0, PxMath.TAU), sp = _r.Range(30, 120);
                        _ps.Spawn(PxKind.Spark, w.X, w.Y, (float)Math.Cos(a) * sp + w.VX * 0.2f, (float)Math.Sin(a) * sp + w.VY * 0.2f, _r.Range(0.2f, 0.5f));
                    }
                    _ps.Spawn(PxKind.Star, w.X, w.Y, 0, -6, 0.45f, PxColor.White, 2.4f);
                    _lights.Add(w.X, w.Y, 24, _C[5], 0.65f, 0.25f);
                    _wisps.RemoveAt(i);
                    continue;
                }
                w.VY += 360f * dt;
                w.VX += (float)Math.Sin((w.Max - w.Life) * 16f + w.Ph) * 160f * dt;
                w.VX -= w.VX * 1.1f * dt;
                w.VY -= w.VY * 1.1f * dt;
                w.X += w.VX * dt;
                w.Y += w.VY * dt;
                for (w.Acc += dt; w.Acc > 0.03f; w.Acc -= 0.03f)
                    _ps.Spawn(PxKind.Smoke, w.X, w.Y, w.VX * 0.05f, w.VY * 0.05f - 4f, _r.Range(0.6f, 1f), _SM[0], _r.Range(1.5f, 2.4f));
                if (_r.Chance(0.3f))
                    _ps.Spawn(PxKind.Mote, w.X, w.Y, -w.VX * 0.2f + _r.Range(-15, 15), -w.VY * 0.2f + _r.Range(-15, 15), _r.Range(0.2f, 0.4f), _C[6], 0.6f);
            }

            for (int i = _rings.Count - 1; i >= 0; i--) if (_t - _rings[i].T0 > _rings[i].Life) _rings.RemoveAt(i);

            _rocks.Update(dt);
            foreach (var b in _rocks.List)
                if (b.Rest && _dusted.Add(b))
                    for (int i = 0; i < 2; i++)
                        _ps.Spawn(PxKind.Dust, b.X + _r.Range(-1.5f, 1.5f), -0.5f, _r.Sign() * _r.Range(6, 30), -_r.Range(2, 12), _r.Range(0.3f, 0.6f), PxColor.Hex("#5a5070"), _r.Range(1.2f, 2.4f));
            _ps.Update(dt);
            _lights.Update(dt);
        }

        private uint[] StoneRamp()
        {
            return new[]
            {
                PxColor.Hex("#1a1424"), PxColor.Hex("#2b2639"), PxColor.Hex("#4a4263"), PxColor.Hex("#6c6488"), PxColor.Hex("#9a91b4")
            };
        }

        private void Hole(PxPainter p, float rx, float spin, float heat, float wind)
        {
            if (rx < 1f) return;
            float ry = rx * SY;
            p.Shade(-rx - 2, -ry - 2, rx + 2, ry + 2, (x, y, o) =>
            {
                float u = x / rx, v = y / ry, q = (float)Math.Sqrt(u * u + v * v), th = (float)Math.Atan2(v, u), lip = LipAt(th, spin);
                if (q > lip) return;
                float w = q / lip;
                o.C = v < 0 && w > 0.72f ? (w > 0.86f ? _C[2] : _C[1]) : w > 0.55f ? _C[0] : PxColor.Hex("#06030b");
            });
            int n = Math.Max(40, (int)Math.Round(rx * 5));
            for (int i = 0; i < 3; i++)
                for (int j = 0; j <= n; j++)
                {
                    float q = 0.14f + 0.82f * (j / (float)n), th = spin + (i * PxMath.TAU) / 3f - wind * (float)Math.Log(q);
                    float lip = LipAt(th, spin);
                    float x = (float)Math.Cos(th) * q * lip * rx, y = (float)Math.Sin(th) * q * lip * ry;
                    uint c = q > 0.8f ? (heat > 1.1f ? PxColor.White : _C[6]) : q > 0.55f ? _C[5] : q > 0.32f ? _C[4] : _C[3];
                    p.Dot(x, y, c, q > 0.3f ? 1f : q / 0.3f);
                    if (q > 0.4f && j % 2 == 0)
                    {
                        float t2 = th - 0.32f, x2 = (float)Math.Cos(t2) * q * 0.94f * lip * rx, y2 = (float)Math.Sin(t2) * q * 0.94f * lip * ry;
                        p.Dot(x2, y2, q > 0.7f ? _C[4] : _C[3], 0.85f);
                    }
                }
            p.Glow(0, 0, rx * 0.45f, _C[3], 0.35f * heat);
        }

        private void Lip(PxPainter p, float rx, float spin, float heat, bool near)
        {
            if (rx < 1f) return;
            float ry = rx * SY; int n = (int)Math.Ceiling(rx * 7);
            for (int j = 0; j < n; j++)
            {
                float th = (j / (float)n) * PxMath.TAU, s = (float)Math.Sin(th);
                if ((s >= 0) != near) continue;
                float l = LipAt(th, spin), x = (float)Math.Cos(th) * rx * l, y = s * ry * l, f = PxMath.Noise(th * 9 + spin * 3, 13);
                p.Dot((float)Math.Cos(th) * (rx * l + 1.2f), s * (ry * l + 1f), _C[1]);
                p.Dot(x, y, near ? (f > -0.3f || heat > 1.1f ? PxColor.White : _C[6]) : f > 0.2f ? _C[6] : _C[5]);
                if (j % 6 == 0) p.Glow(x, y, 7, _C[5], (near ? 0.3f : 0.2f) * Math.Min(1.4f, heat));
            }
        }

        private void RingDraw(PxPainter p, Ring r, bool near)
        {
            float k = (_t - r.T0) / r.Life;
            if (k < 0f || k >= 1f) return;
            PxSim.Band(p, 0, 0, r.R0 + (r.R1 - r.R0) * PxMath.OutCubic(k), SY * 0.62f,
                Math.Max(1f, r.Th * (1f - k)), 1.15f - k, _C, g => (Math.Sin(g) >= 0) == near, r.Hot && k < 0.15f);
        }

        private void DrawSwirl(PxPainter p, bool near)
        {
            float rx = Radius(_t, RX);
            foreach (var s in _swirl)
                for (int j = 0; j < 3; j++)
                {
                    float a = s.A - j * 0.08f * (1.4f / Math.Max(0.3f, s.R));
                    float x = (float)Math.Cos(a) * s.R * rx, y = (float)Math.Sin(a) * s.R * rx * SY;
                    if ((Math.Sin(a) >= 0) != near) continue;
                    p.Dot(x, y - 0.5f, j != 0 ? _C[5] : s.C, j != 0 ? 0.9f - j * 0.3f : 1f);
                    if (j == 0) p.Glow(x, y, 3, _C[5], 0.35f);
                }
        }

        public void DrawBack(PxPainter p)
        {
            float rx = Radius(_t, RX), spin = SpinAt(_t);
            float heat = 0.85f + 0.15f * (float)Math.Sin(_t * 7f) + 0.6f * (float)Math.Exp(-((_t - BURST) * (_t - BURST)) / 0.01f);
            if (_t < POP)
            {
                p.Glow(0, -4, rx * 1.8f + 10, _C[4], 0.32f * PxMath.Clamp(rx / RX));
                p.GlowLine(0, -2, 0, -44, rx * 0.7f + 6, _C[4], 0.16f * PxMath.Clamp(rx / RX));
            }
            if (_t < OPEN * 0.6f)
            {
                float k = _t / (OPEN * 0.6f), L = RX * 1.1f * PxMath.OutCubic(k);
                p.Line(-L, 0, L, 0, u => Math.Abs(u - 0.5f) < 0.3f ? PxColor.White : _C[6]);
                p.GlowLine(-L, 0, L, 0, 7, _C[5], 0.6f);
            }
            if (_t > OPEN * 0.35f && _t < POP)
            {
                Hole(p, rx, spin, heat + 0.4f * PxMath.Smooth(SHUT, POP, _t), 2.3f + 2.6f * PxMath.Smooth(SHUT, POP - 0.05f, _t));
                Lip(p, rx, spin, heat, false);
            }
            foreach (var r in _rings) RingDraw(p, r, false);
            DrawSwirl(p, false);
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            float rx = Radius(_t, RX), spin = SpinAt(_t);
            float heat = 0.85f + 0.15f * (float)Math.Sin(_t * 7f) + 0.6f * (float)Math.Exp(-((_t - BURST) * (_t - BURST)) / 0.01f);
            if (_t > OPEN * 0.35f && _t < POP) Lip(p, rx, spin, heat, true);
            foreach (var r in _rings) RingDraw(p, r, true);
            DrawSwirl(p, true);

            float b = _t - BURST;
            if (b > 0f && b < 0.45f)
            {
                float k = b / 0.45f, top = -84f * PxMath.OutCubic(PxMath.Clamp(b / 0.14f)), bot = -1f - 60f * PxMath.InQuad(k);
                float w0 = RX * 0.55f * (1f - k * 0.8f);
                p.Shade(-w0 - 1, top, w0 + 1, bot, (x, y, o) =>
                {
                    float u = (y - bot) / (top - bot), half = w0 * (float)Math.Pow(1 - u, 0.8f) * (0.85f + 0.15f * (float)Math.Sin(y * 0.7f + _t * 40f));
                    float d = Math.Abs(x) / Math.Max(0.5f, half);
                    if (d > 1f) return;
                    o.C = d < 0.35f ? PxColor.White : d < 0.7f ? _C[6] : _C[5];
                });
                p.GlowLine(0, bot, 0, top, w0 + 12, _C[5], 0.55f * (1f - k));
                if (b < 0.14f) PxSim.Flare(p, 0, -4, 36f * (1f - b / 0.14f), 1f - b / 0.14f, _C);
            }
            float q = _t - POP;
            if (q > -0.08f && q < 0.25f)
                PxSim.Sparkle(p, 0, -1, (int)Math.Round((q < 0 ? 4 : 12) * (1f - PxMath.Clamp(q / 0.25f))), PxColor.White, _C[5], 0.7f * (1f - PxMath.Clamp(q / 0.25f)));

            _rocks.Draw(p);
            foreach (var w in _wisps)
            {
                float k = w.Life / w.Max;
                for (int i = 1; i < w.Tr.Count; i++)
                {
                    float[] a = w.Tr[i - 1], e = w.Tr[i];
                    float u = i / (float)w.Tr.Count;
                    p.Line(a[0], a[1], e[0], e[1], u < 0.25f ? PxColor.White : u < 0.55f ? _C[6] : _C[4], 1.15f - u);
                    if (u < 0.35f) p.Line(a[0] + 1, a[1], e[0] + 1, e[1], _C[5], 1f);
                }
                p.Circle(w.X, w.Y, 2, _C[5]);
                p.Circle(w.X, w.Y, 1.2f, _C[6]);
                p.Px(w.X, w.Y, PxColor.White);
                p.Glow(w.X, w.Y, 12, _C[5], 0.5f * k + 0.2f);
            }
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
