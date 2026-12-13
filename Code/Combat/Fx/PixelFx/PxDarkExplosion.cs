using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 暗爆（上游 shadow/dark-explosion）：尘埃旋向跳动的核心，黑星划破紫白闪光，黑球沿缘燃焰、抛亮碎片与黑烟，
    /// 随后坍缩。280×248、原点 (140,206)、时长 3.8s 一次性、地面背景。
    /// 拉力旋涡与坍缩改编自 Sprite Fusion 的开源黑洞（https://www.spritefusion.com/pixel-art-vfx/black-hole），
    /// 火花/环/烟改编自其爆炸，MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 上游整体：pixelfx，MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxDarkExplosion : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("dark-explosion", "暗爆", 280, 248, 140, 206, 3.8f, 30, "ground");

        private const float Y = -54f;
        private const float RS = 16f;
        private const float REL = 0.52f;
        private const float BURN = 1.62f;
        private const float POP = 1.84f;
        private const string SMOKE = "#5d5468";

        private sealed class LightQ { public float X, Y, R, K, Life, Max; public uint C; }
        private sealed class RingQ { public float R0, R1, Life, Max, Th, Delay; public bool Hot; }

        private readonly uint[] _C;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxParticles _embers;
        private readonly PxShadowLib.Puffs _puffs;
        private readonly PxBits _bits;
        private readonly List<LightQ> _lights = new List<LightQ>();
        private readonly List<RingQ> _rings = new List<RingQ>();
        private readonly Dictionary<PxBit, bool> _flat = new Dictionary<PxBit, bool>();
        private readonly Dictionary<PxBit, bool> _wisp = new Dictionary<PxBit, bool>();

        private float _t;
        private bool _released, _collapsing, _popped;
        private float _acc, _dustAcc, _flick = 1f;

        public PxDarkExplosion()
        {
            _C = PxColor.Fit(PxShadowLib.Ramp(PxShadowLib.VOID), 8);
            _r = new PxMath.Rng(6);
            var floor = new Func<float, float>(x => 0f);
            _ps = new PxParticles(6, floor, new[] { PxColor.White, _C[7], _C[6], _C[5] });
            _embers = new PxParticles(6, floor, new[] { _C[7], _C[6], _C[5], _C[4] });
            uint smoke = PxColor.Hex(SMOKE);
            _puffs = new PxShadowLib.Puffs(_r,
                new[] { "#ffffff", Hex(_C[7]), Hex(_C[6]), Hex(_C[5]), Hex(_C[5]), Hex(_C[4]), Hex(_C[4]), Hex(_C[3]), Hex(_C[2]) },
                new[] { Hex(PxColor.Mix(PxColor.Mix(_C[3], _C[1], 0.3f), smoke, 0.45f)), Hex(PxColor.Mix(_C[1], smoke, 0.3f)) },
                Hex(PxColor.Mix(PxColor.Mix(_C[4], _C[2], 0.5f), smoke, 0.4f)),
                new[] { Hex(_C[6]), Hex(_C[5]), Hex(_C[4]) }, floor);
            _bits = new PxBits(floor);
        }

        private static string Hex(uint c)
        {
            return ((c >> 16) & 255).ToString("x2") + ((c >> 8) & 255).ToString("x2") + (c & 255).ToString("x2");
        }

        private float CoreR(float tt) { return tt < REL - 0.07f ? 1.5f + 5f * PxMath.InQuad(tt / REL) : 1f; }

        private float SphereR(float tt)
        {
            if (tt < REL) return 0f;
            if (tt < BURN)
                return RS * PxMath.OutBack(PxMath.Clamp((tt - REL) / 0.14f), 2.4f)
                    * (1f + 0.06f * PxMath.Smooth(REL + 0.3f, BURN, tt) + 0.02f * (float)Math.Sin(tt * 11f));
            if (tt < POP) return RS * 1.08f * (1f - PxMath.InQuad((tt - BURN) / (POP - BURN)));
            return 0f;
        }

        private float StarL(float tt)
        {
            return (tt < REL || tt > REL + 0.26f) ? 0f : 60f * (1f - PxMath.InQuad(PxMath.Clamp((tt - REL - 0.05f) / 0.21f)));
        }

        private static float StarRot(float tt) { return 0.32f + (tt - REL) * 2.2f; }

        private float Burning(float tt)
        {
            if (tt < REL) return PxMath.Clamp(tt / REL) * 0.7f;
            if (tt < BURN) return 1f;
            if (tt < POP) return 1.2f;
            return Math.Max(0f, 1f - (tt - POP) / 0.35f);
        }

        private void AddLight(float x, float y, float r, uint c, float k, float life)
        {
            _lights.Add(new LightQ { X = x, Y = y, R = r, C = c, K = k, Life = life, Max = life });
        }

        private float[] Rim(float a, float r) { return new[] { (float)Math.Cos(a) * r, Y + (float)Math.Sin(a) * r }; }

        private void Release()
        {
            AddLight(0, Y, 100f, _C[4], 1.25f, 0.85f);
            AddLight(0, Y, 86f, PxColor.Mix(_C[6], PxColor.White, 0.5f), 1.3f, 0.22f);
            _rings.Add(new RingQ { R0 = RS, R1 = 104f, Life = 0.46f, Max = 0.46f, Th = 3.6f, Hot = true, Delay = 0f });
            _rings.Add(new RingQ { R0 = RS * 0.8f, R1 = 62f, Life = 0.3f, Max = 0.3f, Th = 1.6f, Hot = true, Delay = 0.02f });
            _rings.Add(new RingQ { R0 = RS, R1 = 124f, Life = 0.62f, Max = 0.62f, Th = 1.2f, Hot = false, Delay = 0.07f });
            for (int i = 0; i < 34; i++)
            {
                bool big = i < 20;
                float a = _r.Range(0f, PxMath.TAU); float[] rm = Rim(a, RS * 0.7f);
                float sp = big ? _r.Range(80f, 170f) : _r.Range(130f, 220f);
                _bits.Add(new PxBit
                {
                    Kind = PxBitKind.Shard, X = rm[0], Y = rm[1],
                    VX = (float)Math.Cos(a) * sp, VY = (float)Math.Sin(a) * sp - _r.Range(40f, 110f),
                    G = 0.75f, Drag = big ? 1.3f : 1.7f, Bounce = 0.35f,
                    Life = _r.Range(1.6f, 2.6f), A = _r.Range(0f, PxMath.TAU), VA = _r.Range(-16f, 16f),
                    S = big ? _r.Range(6f, 11f) : _r.Range(3f, 4.5f)
                });
            }
            for (int i = 0; i < 84; i++)
            {
                float a = _r.Range(0f, PxMath.TAU); float[] rm = Rim(a, RS * 0.8f); float sp = _r.Range(120f, 235f);
                _ps.Spawn(PxKind.Spark, rm[0], rm[1], (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 50f, _r.Range(0.2f, 0.7f));
            }
            for (int i = 0; i < 28; i++)
            {
                float a = _r.Range(0f, PxMath.TAU); float[] rm = Rim(a, RS * 0.9f); float sp = _r.Range(30f, 130f);
                _embers.Spawn(PxKind.Ember, rm[0], rm[1], (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 40f, _r.Range(1.3f, 2.5f));
            }
            for (int i = 0; i < 24; i++)
            {
                float a = _r.Range(0f, PxMath.TAU); float[] rm = Rim(a, RS * 0.9f); float sp = _r.Range(15f, 70f);
                _puffs.Spawn(PxShadowLib.PuffKind.Soot, rm[0], rm[1], (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp * 0.8f - 14f,
                    _r.Range(2f, 2.8f), _r.Range(7f, 12f), _r.Range(0.02f, 0.3f));
            }
            for (int i = 0; i < 12; i++)
            {
                float s = i % 2 != 0 ? 1f : -1f;
                _puffs.Spawn(PxShadowLib.PuffKind.Soot, s * _r.Range(10f, 40f), -_r.Range(2f, 5f),
                    s * _r.Range(50f, 120f), -_r.Range(0f, 10f), _r.Range(1.6f, 2.4f), _r.Range(5f, 9f), _r.Range(0.08f, 0.2f));
            }
            for (int i = 0; i < 10; i++)
            {
                float a = -(float)Math.PI / 2 + _r.Range(-1.6f, 1.6f); float[] rm = Rim(a, RS); float sp = _r.Range(30f, 80f);
                _puffs.Spawn(PxShadowLib.PuffKind.Flame, rm[0], rm[1], (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 30f,
                    _r.Range(0.3f, 0.6f), _r.Range(2f, 3.6f), 0f, _r.Chance(0.5f));
            }
            _ps.List.Clear();
            _puffs.List.RemoveAll(q => q.Delay <= 0f);
        }

        private void Pop()
        {
            AddLight(0, Y, 56f, PxColor.White, 0.9f, 0.18f);
            AddLight(0, Y, 120f, _C[5], 0.8f, 0.5f);
            _rings.Add(new RingQ { R0 = 2f, R1 = 40f, Life = 0.28f, Max = 0.28f, Th = 2f, Hot = true });
            for (int i = 0; i < 26; i++)
            {
                float a = _r.Range(0f, PxMath.TAU), sp = _r.Range(120f, 250f);
                _ps.Spawn(PxKind.Spark, 0, Y, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 40f, _r.Range(0.2f, 0.6f));
            }
            for (int i = 0; i < 14; i++)
            {
                float a = _r.Range(0f, PxMath.TAU), sp = _r.Range(20f, 90f);
                _embers.Spawn(PxKind.Ember, 0, Y, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 30f, _r.Range(0.9f, 1.6f));
            }
            for (int i = 0; i < 10; i++)
            {
                float a = _r.Range(0f, PxMath.TAU), sp = _r.Range(20f, 70f);
                _puffs.Spawn(PxShadowLib.PuffKind.Soot, (float)Math.Cos(a) * 3f, Y + (float)Math.Sin(a) * 3f,
                    (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 15f, _r.Range(1.1f, 1.7f), _r.Range(3f, 6f), _r.Range(0f, 0.08f));
            }
            foreach (var q in _embers.List)
            {
                float dx = q.X, dy = q.Y - Y, d = (float)Math.Sqrt(dx * dx + dy * dy); if (d < 1f) d = 1f;
                float f = 90f * Math.Max(0f, 1f - d / 70f);
                q.VX += dx / d * f; q.VY += dy / d * f - f * 0.3f;
            }
            foreach (var q in _puffs.List)
            {
                float dx = q.X, dy = q.Y - Y, d = (float)Math.Sqrt(dx * dx + dy * dy); if (d < 1f) d = 1f;
                float f = 90f * Math.Max(0f, 1f - d / 70f);
                q.VX += dx / d * f; q.VY += dy / d * f - f * 0.3f;
            }
            for (int i = 0; i < 12; i++)
                _puffs.Spawn(PxShadowLib.PuffKind.Soot, _r.Range(-6f, 6f), Y + _r.Range(-4f, 6f),
                    _r.Range(-10f, 10f), -_r.Range(20f, 55f), _r.Range(1.3f, 1.8f), _r.Range(7f, 12f), _r.Range(0.02f, 0.2f));
        }

        private void Sphere(PxPainter p, float r, float heat)
        {
            if (r < 0.6f) return;
            float E = r + 12f * heat + 2f;
            p.Shade(-E, Y - E, E, Y + E, (x, y, o) =>
            {
                float dx = x, dy = y - Y, d = (float)Math.Sqrt(dx * dx + dy * dy);
                if (d > E) return;
                if (d < r - 0.5f)
                {
                    float e = r - d, ang = (float)Math.Atan2(dy, dx);
                    if (e < 1.4f && (float)Math.Cos(ang - 0.8f) > 0.55f) { o.C = _C[2]; return; }
                    if (r > 8f && (dx + r * 0.45f) * (dx + r * 0.45f) + (dy + r * 0.45f) * (dy + r * 0.45f) < 1.6f) { o.C = _C[3]; return; }
                    o.C = _C[0]; return;
                }
                float e2 = d - (r - 0.5f);
                if (e2 < 1f)
                {
                    o.C = (float)Math.Sin((float)Math.Atan2(dy, dx) * 7f + _t * 9f) > -0.6f ? PxColor.White : _C[7];
                    o.K = 0.4f; return;
                }
                float ang2 = (float)Math.Atan2(dy + e2 * 0.6f, dx), top = Math.Max(0f, -(float)Math.Sin(ang2));
                float a1 = ang2 - _t * 0.9f, a2 = ang2 + _t * 1.7f;
                int i1 = (int)Math.Round((a1 * 9f) / PxMath.TAU), i2 = (int)Math.Round((a2 * 15f) / PxMath.TAU);
                float T1 = (float)Math.Pow(0.5f + 0.5f * (float)Math.Cos(a1 * 9f), 3f) * (0.55f + 0.45f * PxMath.Noise(_t * 7f + i1 * 3.7f, 1));
                float T2 = (float)Math.Pow(0.5f + 0.5f * (float)Math.Cos(a2 * 15f), 4f) * (0.5f + 0.5f * PxMath.Noise(_t * 11f + i2 * 5.1f, 2));
                float h = heat * (0.3f + 0.95f * top) * (1.5f + 12f * Math.Max(0f, T1) + 6f * Math.Max(0f, T2));
                if (e2 > h + 1f) return;
                float u = (e2 - 1f) / h;
                o.C = u < 0.18f ? PxColor.White : u < 0.4f ? _C[7] : u < 0.62f ? _C[6] : u < 0.84f ? _C[5] : _C[4];
                o.A = u < 0.8f ? 1f : (1f - u) * 5f;
                if (u < 0.6f && (((int)Math.Floor(x) + (int)Math.Floor(y)) & 1) == 0) o.K = 0.25f * (1f - u);
            });
        }

        private void FloorRing(PxPainter p, RingQ r, bool back)
        {
            if (r.Delay > 0f || !r.Hot || r.Th < 3f) return;
            float q = r.Life / r.Max, rr = r.R0 + (r.R1 - r.R0) * (1f - q * q * q);
            if (rr <= -Y) return;
            float rf = (float)Math.Sqrt(rr * rr - Y * Y);
            PxSim.Band(p, 0, 0.5f, rf, 0.16f, Math.Max(1f, 3f * q), Math.Min(1f, q * 1.5f),
                new[] { _C[3], _C[4], _C[5], _C[6] }, g => ((float)Math.Sin(g) < 0) == back);
            if (!back)
            {
                p.Glow(-rf, -2, 16f, _C[5], 0.4f * q);
                p.Glow(rf, -2, 16f, _C[5], 0.4f * q);
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            _flick = 0.88f + 0.12f * (float)Math.Sin(_t * 37f) * (float)Math.Sin(_t * 23f);
            if (_t < REL - 0.06f)
            {
                float k = _t / REL;
                for (_acc += dt * (90f + 150f * k); _acc > 1f; _acc--)
                {
                    float a = _r.Range(0f, PxMath.TAU), D = _r.Range(36f, 84f);
                    float x = (float)Math.Cos(a) * D, y = Math.Min(-3f, Y + (float)Math.Sin(a) * D);
                    float vt = _r.Range(50f, 110f), vi = _r.Range(10f, 40f);
                    _ps.Spawn(PxKind.Mote, x, y, -(float)Math.Sin(a) * vt - (float)Math.Cos(a) * vi,
                        (float)Math.Cos(a) * vt - (float)Math.Sin(a) * vi, 0.9f,
                        _r.Pick(new[] { PxColor.White, _C[6], _C[6], _C[5] }), _r.Range(0.7f, 1.2f));
                }
                if (_r.Chance(0.75f))
                {
                    float a = _r.Range(0f, PxMath.TAU), D = _r.Range(28f, 70f), T = _r.Range(0.18f, 0.28f);
                    float v = (D * 3f) / ((float)Math.Exp(3f * T) - 1f);
                    _ps.Spawn(PxKind.Streak, (float)Math.Cos(a) * D, Y + (float)Math.Sin(a) * D,
                        -(float)Math.Cos(a) * v, -(float)Math.Sin(a) * v, T, _r.Chance(0.5f) ? _C[7] : _C[6]);
                }
                if (_t < REL - 0.2f && _r.Chance(0.16f))
                {
                    float a = _r.Range(0f, PxMath.TAU), D = _r.Range(34f, 60f);
                    _puffs.Spawn(PxShadowLib.PuffKind.Soot, (float)Math.Cos(a) * D, Y + (float)Math.Sin(a) * D,
                        -(float)Math.Sin(a) * 40f, (float)Math.Cos(a) * 40f, _r.Range(0.6f, 0.9f), _r.Range(3f, 6f));
                }
                PxShadowLib.Attract(_ps.List, 0, Y, 2.2e6f * (0.3f + k), 110f, 0.55f, 2.5f, dt, q => q.Kind == PxKind.Mote ? 1f : 0f, 420f);
                PxShadowLib.Attract(_puffs.List, 0, Y, 1.2e6f * (0.3f + k), 90f, 0.7f, 4f, dt, q => 1f, 160f);
            }
            if (_t >= REL && !_released) { _released = true; Release(); }
            if (_released && _t < BURN)
            {
                float sr = SphereR(_t);
                for (_acc += dt * 34f; _acc > 1f; _acc--)
                {
                    float a = -(float)Math.PI / 2 + _r.Gauss() * 1.1f; float[] rm = Rim(a, sr + 1f); float sp = _r.Range(10f, 35f);
                    _puffs.Spawn(PxShadowLib.PuffKind.Flame, rm[0], rm[1], (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - _r.Range(10f, 30f),
                        _r.Range(0.25f, 0.45f), _r.Range(1.2f, 2.2f), 0f, _r.Chance(0.2f));
                }
                if (_r.Chance(dt * 10f))
                {
                    float a = -(float)Math.PI / 2 + _r.Range(-1.4f, 1.4f); float[] rm = Rim(a, sr * 0.9f);
                    _puffs.Spawn(PxShadowLib.PuffKind.Soot, rm[0], rm[1], (float)Math.Cos(a) * 20f, -_r.Range(15f, 35f),
                        _r.Range(1.2f, 1.7f), _r.Range(5f, 9f));
                }
                if (_r.Chance(dt * 8f))
                {
                    float a = _r.Range(0f, PxMath.TAU); float[] rm = Rim(a, sr); float sp = _r.Range(110f, 200f);
                    _ps.Spawn(PxKind.Spark, rm[0], rm[1], (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 40f, _r.Range(0.2f, 0.5f));
                }
                if (_r.Chance(dt * 7f))
                {
                    float a = -(float)Math.PI / 2 + _r.Range(-1.2f, 1.2f); float[] rm = Rim(a, sr);
                    _embers.Spawn(PxKind.Ember, rm[0], rm[1], (float)Math.Cos(a) * 30f, -_r.Range(20f, 50f), _r.Range(0.9f, 1.6f));
                }
            }
            if (_t >= BURN && !_collapsing)
            {
                _collapsing = true;
                for (int i = 0; i < 14; i++)
                {
                    float a = _r.Range(0f, PxMath.TAU), D = _r.Range(26f, 48f), T = _r.Range(0.14f, 0.2f);
                    float v = (D * 3f) / ((float)Math.Exp(3f * T) - 1f);
                    _ps.Spawn(PxKind.Streak, (float)Math.Cos(a) * D, Y + (float)Math.Sin(a) * D,
                        -(float)Math.Cos(a) * v, -(float)Math.Sin(a) * v, T, _r.Chance(0.5f) ? PxColor.White : _C[6]);
                }
            }
            if (_collapsing && !_popped)
                PxShadowLib.Attract(_puffs.List, 0, Y, 1.4e6f, 64f, 0.6f, 3f, dt, q => q.Kind == PxShadowLib.PuffKind.Flame ? 1f : 0.35f, 200f);
            if (_t >= POP && !_popped) { _popped = true; Pop(); }
            foreach (var r in _rings)
            {
                if (r.Delay > 0 || !r.Hot || r.Th < 3f) continue;
                float rr = r.R0 + (r.R1 - r.R0) * (1f - (float)Math.Pow(r.Life / r.Max, 3));
                float rf = rr > -Y ? (float)Math.Sqrt(rr * rr - Y * Y) : 0f;
                if (rf > 0f)
                    for (_dustAcc += dt * 60f; _dustAcc > 1f; _dustAcc--)
                    {
                        float s = _r.Sign();
                        _ps.Spawn(PxKind.Dust, s * rf + _r.Range(-2f, 2f), -_r.Range(1f, 3f),
                            s * _r.Range(20f, 50f), -_r.Range(4f, 14f), _r.Range(0.4f, 0.8f),
                            PxColor.Mix(_C[2], _C[3], _r.Next()), _r.Range(1.5f, 3f));
                    }
            }
            for (int i = _lights.Count - 1; i >= 0; i--)
                if ((_lights[i].Life -= dt) <= 0f) _lights.RemoveAt(i);
            for (int i = _rings.Count - 1; i >= 0; i--)
            {
                var q = _rings[i];
                if (q.Delay > 0f) q.Delay -= dt;
                else if ((q.Life -= dt) <= 0f) _rings.RemoveAt(i);
            }
            _bits.Update(dt);
            foreach (var b in _bits.List)
            {
                if (b.Rest && !_flat.ContainsKey(b))
                {
                    _flat[b] = true;
                    b.A = (float)Math.Round(b.A / (float)Math.PI) * (float)Math.PI + _r.Range(-0.2f, 0.2f);
                    b.Y = -1f;
                }
                if (b.Life < 0.45f && !_wisp.ContainsKey(b))
                {
                    _wisp[b] = true;
                    _puffs.Spawn(PxShadowLib.PuffKind.Soot, b.X, b.Y - 1f, _r.Range(-4f, 4f), -_r.Range(8f, 16f),
                        _r.Range(0.6f, 0.9f), _r.Range(1.4f, 2.4f));
                }
            }
            _puffs.Update(dt);
            _ps.Update(dt);
            _embers.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            float k = Burning(_t);
            foreach (var r in _rings) FloorRing(p, r, true);
            _puffs.Draw(p, PxShadowLib.PuffKind.Soot, new PxShadowLib.PuffLight { X = 0, Y = Y, K = k * _flick, Reach = 84f });
            _ps.Draw(p, "back");
            if (k > 0f) p.Glow(0, -3, 74f, _C[4], 0.24f * Math.Min(1f, k) * _flick);
        }

        public void Draw(PxPainter p)
        {
            float sr = SphereR(_t), k = Burning(_t), L = StarL(_t);
            foreach (var r in _rings) FloorRing(p, r, false);
            float cr = 0f;
            if (_t < REL)
            {
                float q = _t / REL, ring = 3f + 74f * (1f - PxMath.InQuad(q));
                float beat = 1f + 0.3f * (float)Math.Exp(-((_t - REL * 0.5f) * (_t - REL * 0.5f)) / 0.0015f)
                    + 0.4f * (float)Math.Exp(-((_t - REL * 0.8f) * (_t - REL * 0.8f)) / 0.0015f);
                cr = CoreR(_t) * beat;
                PxShadowLib.RingFast(p, 0, Y, ring, 1f, q > 0.7f ? _C[6] : _C[5], 0.2f + 0.7f * q);
                if (_t > REL - 0.07f) p.Circle(0, Y, 1.6f, PxColor.White);
                else Sphere(p, cr, 0.3f + 0.3f * q);
                PxShadowLib.Halo(p, 0, Y, cr, cr + 14f + 30f * q, _C[5], (0.45f + 0.7f * q) * beat);
                p.Glow(0, Y, 60f + 30f * q, _C[4], 0.12f + 0.3f * q);
            }
            float fu = (_t - REL) / 0.12f;
            if (fu >= 0f && fu < 1f)
            {
                float r = 36f * (1f - 0.3f * fu);
                p.Circle(0, Y, r + 1.5f, _C[5], 1.2f - fu);
                p.Circle(0, Y, r, fu < 0.35f ? PxColor.White : _C[6], 1.1f - fu);
                if (fu < 0.6f) p.Circle(0, Y, r * 0.62f, PxColor.White);
            }
            foreach (var r in _rings)
            {
                if (r.Delay > 0f) continue;
                float q = r.Life / r.Max, rr = r.R0 + (r.R1 - r.R0) * (1f - q * q * q);
                float th = Math.Max(1f, r.Th * q + 0.4f);
                Func<float, float, uint> colFn = (v, g) => r.Hot
                    ? (v > 0.6f ? PxColor.White : v > 0.3f ? _C[6] : _C[5])
                    : (v > 0.5f ? _C[5] : _C[4]);
                Func<float, float, float> alphaFn = (v, g) => (Y + (float)Math.Sin(g) * rr > 0.5f)
                    ? 0f : Math.Min(1f, q * 1.6f);
                PxShadowLib.RingFast(p, 0, Y, rr, th, colFn, alphaFn);
                if (r.Hot) PxShadowLib.RingLight(p, 0, Y, rr, 4f, _C[5], 0.4f * q, (x, y) => y < 0.5f);
            }
            Sphere(p, sr, _t < BURN ? 1f : 1f + 0.5f * PxMath.Clamp((_t - BURN) / (POP - BURN)));
            PxShadowLib.PxBlackStar star = L > 0f ? new PxShadowLib.PxBlackStar(Y, L, StarRot(_t), 0.5f, 0.4f) : null;
            if (star != null)
            {
                float age = _t - REL, fr = age < 0.12f ? 36f * (1f - 0.3f * (age / 0.12f)) + 1.5f : 0f;
                float cut = Math.Max(fr, sr);
                star.Draw(p, _C[0], age < 0.1f ? _C[5] : _C[4], (x, y) => x * x + (y - Y) * (y - Y) < cut * cut);
            }
            _puffs.Draw(p, PxShadowLib.PuffKind.Flame);
            foreach (var b in _bits.List) PxShadowLib.Shard(p, b, _C, 0, Y, Math.Min(1f, k) * 0.9f);
            _ps.Draw(p, "front");
            _embers.Draw(p, "front");
            float pu = (_t - POP) / 0.2f;
            if (pu >= 0f && pu < 1f) PxSim.Sparkle(p, 0, Y, 12f * (1f - pu), _C[6], _C[5], 0.7f * (1f - pu));
            foreach (var l in _lights)
            {
                float q = l.Max <= 0f ? 0f : l.Life / l.Max;
                p.Glow(l.X, l.Y, l.R * (0.55f + 0.45f * q), l.C, l.K * q * q);
            }
            if (sr > 1f)
            {
                PxShadowLib.Halo(p, 0, Y, sr - 0.5f, sr + 16f, _C[6], 0.5f * _flick * Math.Min(1f, k));
                p.Glow(0, Y, sr + 54f, _C[4], 0.5f * _flick * Math.Min(1f, k));
            }
            float B0 = Math.Max(sr, cr) + 1f;
            if (B0 > 2f)
                PxShadowLib.Unlight(p, -B0, Y - B0, B0, Y + B0, (x, y) => x * x + (y - Y) * (y - Y) < (Math.Max(sr, cr) - 0.5f) * (Math.Max(sr, cr) - 0.5f));
            if (star != null) star.Unlight(p);
        }
    }
}
