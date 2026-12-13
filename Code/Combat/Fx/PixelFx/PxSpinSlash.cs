using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 旋斩（上游 melee/spin-slash.js 的移植）：刃在腰侧倾斜面上转一整圈，闭合环闪白、散成点状拖尾并甩出火星。
    /// 208×104、原点 (104, 84)、时长 0.8s 一次性。
    /// 差异：上游依赖角色骨骼姿势与命中定格（act 层），此为无 actor 的纯特效版本。
    /// 月牙、冷却色阶、点状拖尾、闪光与火星配方改编自 Sprite Fusion 的开源斩击（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxSpinSlash : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("spin-slash", "旋斩",
            208, 104, 104, 84, 0.8f, 30, "ground");

        private const float SW = 0.17f;
        private const float FLARE = 0.3f;

        private readonly uint[] _c;
        private readonly int _n;
        private readonly uint[] _dim;
        private readonly PxMath.Rng _rng;
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private readonly PxMeleeLib.Swing _a, _e;
        private float _t;
        private float _lastU;
        private bool _closed;

        public PxSpinSlash() : this(null, 3) { }

        public PxSpinSlash(uint[] palette, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#16224a"), PxColor.Hex("#1f4a86"), PxColor.Hex("#2a7fc0"),
                PxColor.Hex("#48b8ec"), PxColor.Hex("#9fe2ff"), PxColor.Hex("#e2f7ff"),
                PxColor.Hex("#ffffff")
            };
            _c = PxColor.Fit(pal, 7);
            _n = _c.Length;
            _dim = new[] { _c[0], _c[0], _c[1], _c[2], _c[3], _c[4], _c[5] };
            _rng = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, new[]
            {
                PxColor.Hex("#fff3a6"), PxColor.Hex("#ffe26b"),
                PxColor.Hex("#ff8a2a"), PxColor.Hex("#f2561d")
            });
            _lights = new PxLights();

            const float R0 = 46f;
            _a = new PxMeleeLib.Swing
            {
                Cx = 0f, Cy = -17f, R = R0, Sy = 0.27f, Rot = -0.1f,
                A0 = 0.5f, Dir = -1, K = 0.15f
            };
            _e = _a.Clone();
            _e.R = R0 * 0.8f;
            _e.K = 0.1f;
        }

        private static float Turn(float t)
        {
            return 1f - (float)Math.Pow(1f - PxMath.Clamp(t / SW), 1.6f);
        }

        private static float PassedAt(float f)
        {
            return SW * (1f - (float)Math.Pow(1f - PxMath.Clamp(f), 1f / 1.6f));
        }

        private void Body(PxPainter p, PxMeleeLib.Swing s, float w0, float lag, int half, bool rim)
        {
            float U = PxMath.TAU * Turn(_t - lag);
            var ramp = half < 0 ? _dim : _c;
            if (U < 0.02f || _t - lag > SW + 0.02f) return;
            PxMeleeLib.Smear(p, s, 0f, U, w0, (u, r, o, a) =>
            {
                float age = Math.Max(0f, _t - lag - PassedAt(u / PxMath.TAU));
                float lead = U - u;
                float w = w0 * (float)Math.Pow(PxMath.Clamp(lead / 0.85f), 0.5f)
                    * (0.3f + 0.7f * (float)Math.Exp(-age / 0.075f))
                    * (float)Math.Pow(PxMath.Clamp(u / 1.3f), 0.7f);
                if (w < 0.45f) return;
                float q = (s.R - r) / w;
                if (q < 0f || q > 1f) return;
                int ci = rim && q < 0.26f && age < 0.06f
                    ? 0
                    : (int)Math.Round(q * (_n - 1) * 0.7f + age * 13f + (rim ? 0.4f : 1.4f));
                o.C = ramp[_n - 1 - PxMath.ClampInt(ci, 0, _n - 1)];
                o.A = Math.Min(1f, u / 1.1f + 0.2f);
            }, half);
        }

        private void Ring(PxPainter p, int half)
        {
            Body(p, _e, 5f, 0.025f, half, false);
            Body(p, _a, 16f, 0f, half, true);
            if (_t < SW + 0.04f)
                PxMeleeLib.GlowAlong(p, _a, _a.R - 5f, 0f, PxMath.TAU * Turn(_t), 14f, _c[3],
                    (u) => (half < 0 ? 0.2f : 0.3f) * (float)Math.Exp(-(_t - PassedAt(u / PxMath.TAU)) / 0.08f), half);
            if (_t < SW) return;
            float f = (_t - SW) / FLARE;
            var ramp = half < 0 ? _dim : _c;
            if (f < 1f)
            {
                float R = _a.R + 6f * PxMath.OutCubic(f);
                float th = f < 0.13f ? 9f : Math.Max(1f, 6f * (float)Math.Pow(1f - f, 1.5f) + 0.5f);
                var S = _a.Clone();
                S.R = R;
                int step = f < 0.13f ? 6 : f < 0.3f ? 5 : f < 0.55f ? 4 : 3;
                PxMeleeLib.Smear(p, S, 0f, PxMath.TAU, th, (u, r, o, a) =>
                {
                    float q = (R - r) / th;
                    if (q < 0f || q > 1f) return;
                    o.C = f < 0.13f ? (q < 0.6f ? PxColor.White : ramp[5])
                        : q < 0.45f ? ramp[step] : ramp[step - 1];
                    o.A = f < 0.4f ? 1f : 1.3f - f;
                }, half);
                PxMeleeLib.GlowAlong(p, S, R - 2f, 0f, PxMath.TAU, 14f, _c[4],
                    (u) => 0.32f * (1f - f) * (1f - f), half);
            }
            float k = 1f - PxMath.Clamp((_t - SW - 0.06f) / 0.4f);
            if (k > 0f)
                PxMeleeLib.Trace(p, _a, _a.R - 0.5f, 0f, PxMath.TAU, ramp[4],
                    (u) => PxMath.Clamp(k * 1.5f - PxMath.Rand((int)Math.Floor(u * 30f), 5) * 0.8f) * 0.95f, half);
        }

        public void Update(float dt)
        {
            _t += dt;
            float U = PxMath.TAU * Turn(_t);
            if (_t < SW)
            {
                for (float u = _lastU; u < U; u += 0.3f)
                {
                    var tr = PxMeleeLib.Travel(_a, u);
                    float ox = tr.X - _a.Cx, oy = tr.Y - _a.Cy;
                    float l = (float)Math.Sqrt(ox * ox + oy * oy); if (l < 1e-6f) l = 1f;
                    float sp = _rng.Range(40f, 120f);
                    _ps.Spawn(PxKind.Mote, tr.X, tr.Y,
                        tr.Dx * sp + (ox / l) * sp * 0.35f,
                        tr.Dy * sp * 0.6f - _rng.Range(5f, 30f),
                        _rng.Range(0.22f, 0.45f), _c[4 + _rng.Int(0, 1)], 0.55f, 0f,
                        (float)Math.Sin(tr.A) < 0f ? PxFlag.Back : PxFlag.None);
                }
                _lastU = U;
            }
            if (!_closed && _t >= SW)
            {
                _closed = true;
                _lights.Add(_a.Cx, _a.Cy + 4f, 90f, _c[3], 0.4f, 0.4f);
                var end = PxMeleeLib.Travel(_a, PxMath.TAU);
                for (int i = 0; i < 9; i++)
                {
                    float a = (float)Math.Atan2(end.Dy, end.Dx) + _rng.Range(-0.45f, 0.35f);
                    float sp = _rng.Range(160f, 360f);
                    _ps.Spawn(PxKind.Spark, end.X, end.Y, (float)Math.Cos(a) * sp,
                        (float)Math.Sin(a) * sp - _rng.Range(20f, 70f), _rng.Range(0.14f, 0.36f));
                }
                for (int i = 0; i < 16; i++)
                {
                    float u = _rng.Range(0f, PxMath.TAU);
                    var tr = PxMeleeLib.Travel(_a, u);
                    float sp = _rng.Range(110f, 260f);
                    _ps.Spawn(PxKind.Spark, tr.X, tr.Y, tr.Dx * sp, tr.Dy * sp - _rng.Range(20f, 80f),
                        _rng.Range(0.12f, 0.32f), 0u, 1f, 0f,
                        (float)Math.Sin(tr.A) < 0f ? PxFlag.Back : PxFlag.None);
                }
                for (int i = 0; i < 6; i++)
                {
                    float u = _rng.Range(0f, PxMath.TAU);
                    var pt = PxMeleeLib.OnSwing(_a, _a.R + _rng.Range(-1f, 3f), u);
                    _ps.Spawn(PxKind.Star, pt[0], pt[1], 0f, -_rng.Range(2f, 8f),
                        _rng.Range(0.25f, 0.5f), _rng.Chance(0.5f) ? _c[5] : PxColor.White,
                        _rng.Range(1.2f, 2.6f), _rng.Range(0.04f, 0.16f),
                        (float)Math.Sin(_a.A0 + _a.Dir * u) < 0f ? PxFlag.Back : PxFlag.None);
                }
            }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            Ring(p, -1);
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            Ring(p, 1);
            if (_t < 0.06f)
            {
                var pt = PxMeleeLib.OnSwing(_a, _a.R - 3f, 0f);
                PxSim.Sparkle(p, pt[0], pt[1], 7f * (1f - _t / 0.06f), _c[5], _c[3], 0.5f);
            }
            float g = _t - SW * 0.85f;
            var tip = PxMeleeLib.OnSwing(_a, _a.R - 3f, PxMath.TAU);
            if (g > 0f && g < 0.24f)
                PxSim.Sparkle(p, tip[0], tip[1],
                    10f * PxMath.OutBack(Math.Min(1f, g / 0.05f)) * (1f - g / 0.24f),
                    _c[5], _c[3], 0.6f);
            if (_t < SW + 0.05f)
            {
                float U = PxMath.TAU * Turn(_t);
                var pt = PxMeleeLib.OnSwing(_a, _a.R - 5f, U);
                bool far = (float)Math.Sin(_a.A0 + _a.Dir * U) < 0f;
                p.Glow(pt[0], pt[1], far ? 26f : 38f, _c[3],
                    (far ? 0.3f : 0.5f) * (1f - PxMath.Smooth(SW - 0.04f, SW + 0.05f, _t)));
            }
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
