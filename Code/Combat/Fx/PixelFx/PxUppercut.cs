using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 上勾拳（上游 melee/uppercut.js 的移植）：月牙从地面掠脸上扬，顶端爆开漫画撞击星——粗描边、热芯、
    /// 爆发线、闪光与火星。132×128、原点 (48, 110)、时长 0.85s 一次性。
    /// 差异：上游依赖角色骨骼姿势与命中定格（act 层），此为无 actor 的纯特效版本。
    /// 月牙改编自 Sprite Fusion 的开源斩击，星芒改编自其撞击（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxUppercut : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("uppercut", "上勾拳",
            132, 128, 48, 110, 0.85f, 30, "ground");

        private sealed class Burst
        {
            public float A, R0, L;
        }

        private readonly uint[] _c;
        private readonly uint _ink;
        private readonly PxMath.Rng _rng;
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private readonly PxMeleeLib.Swing _a;
        private readonly List<PxSpike> _spikes = new List<PxSpike>();
        private readonly List<Burst> _bursts = new List<Burst>();
        private readonly float _sx, _sy, _hit;
        private float _t;
        private bool _hitDone;
        private bool _kicked;

        public PxUppercut() : this(null, 11) { }

        public PxUppercut(uint[] palette, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#3a1408"), PxColor.Hex("#7a2a10"), PxColor.Hex("#c4501a"),
                PxColor.Hex("#f08a2a"), PxColor.Hex("#ffc94a"), PxColor.Hex("#fff2a8"),
                PxColor.Hex("#ffffff")
            };
            _c = PxColor.Fit(pal, 7);
            _ink = PxColor.Hex("#2a0a08");
            _rng = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, new[]
            {
                PxColor.Hex("#fff3a6"), PxColor.Hex("#ffe26b"),
                PxColor.Hex("#ff8a2a"), PxColor.Hex("#f2561d")
            });
            _lights = new PxLights();

            _a = new PxMeleeLib.Swing
            {
                Cx = 8f, Cy = -25f, R = 27f, Sy = 1f, Rot = 0f,
                A0 = 1.08f, Dir = -1, Span = 2.5f, W = 13f,
                T0 = 0.02f, Sweep = 0.07f, Hold = 0.05f, Trail = 0.22f, Ramp = _c
            };
            var top = PxMeleeLib.SlashEnd(_a);
            _sx = top.X + 3f; _sy = top.Y - 5f;
            _hit = _a.T0 + _a.Sweep * 0.8f;

            for (int i = 0; i < 10; i++)
                _spikes.Add(new PxSpike
                {
                    A = (i / 10f) * PxMath.TAU + _rng.Range(-0.12f, 0.12f) - (float)Math.PI / 2f,
                    Len = (i % 2 != 0 ? 7 : 13) + _rng.Range(0f, 4f),
                    W = i % 2 != 0 ? 2.2f : 3f
                });
            for (int i = 0; i < 8; i++)
                _bursts.Add(new Burst
                {
                    A = (i / 8f) * PxMath.TAU + 0.2f + _rng.Range(-0.15f, 0.15f),
                    R0 = _rng.Range(15f, 18f),
                    L = _rng.Range(5f, 9f)
                });
        }

        public void Update(float dt)
        {
            _t += dt;
            if (!_kicked)
            {
                _kicked = true;
                for (int i = 0; i < 4; i++)
                    _ps.Spawn(PxKind.Dust, 18f + _rng.Range(-4f, 4f), -1f,
                        _rng.Range(-30f, 30f), -_rng.Range(5f, 20f),
                        _rng.Range(0.3f, 0.55f), PxColor.Hex("#6a6080"), _rng.Range(1.5f, 2.6f));
            }
            if (!_hitDone && _t >= _hit)
            {
                _hitDone = true;
                _lights.Add(_sx, _sy, 56f, _c[4], 0.6f, 0.4f);
                _lights.Add(_sx, _sy, 18f, PxColor.White, 0.7f, 0.08f);
                for (int i = 0; i < 16; i++)
                {
                    float a = -(float)Math.PI / 2f + _rng.Range(-1.6f, 1.6f);
                    float sp = _rng.Range(120f, 320f);
                    _ps.Spawn(PxKind.Spark, _sx, _sy, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                        _rng.Range(0.15f, 0.45f));
                }
                for (int i = 0; i < 6; i++)
                {
                    float a = _rng.Range(0f, PxMath.TAU), d = _rng.Range(14f, 24f);
                    _ps.Spawn(PxKind.Star, _sx + (float)Math.Cos(a) * d, _sy + (float)Math.Sin(a) * d,
                        (float)Math.Cos(a) * 20f, (float)Math.Sin(a) * 20f - 10f,
                        _rng.Range(0.25f, 0.5f), _rng.Chance(0.5f) ? _c[5] : PxColor.White,
                        _rng.Range(1.4f, 2.6f), _rng.Range(0.04f, 0.18f));
                }
            }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            PxMeleeLib.Slash(p, _a, _t);
            float u = _t - _a.T0;
            if (u > 0f && u < 0.16f)
            {
                var lines = new[]
                {
                    new[] { _a.Cx + _a.R + 7f, -16f, 18f },
                    new[] { _a.Cx + _a.R + 11f, -30f, 12f },
                    new[] { _a.Cx - 4f, -40f, 10f }
                };
                float k = u / 0.16f;
                foreach (var ln in lines)
                {
                    float dx = ln[0], y0 = ln[1], L = ln[2], y = y0 - 30f * k;
                    for (float d = 0f; d < L; d += 1f)
                        p.Dot(dx, y + d, d < 3f ? PxColor.White : d < L * 0.5f ? _c[5] : _c[3],
                            (1f - d / L) * (1f - k));
                }
            }
            if (u > 0f && u < _a.Sweep + 0.06f)
            {
                var pt = PxMeleeLib.OnSwing(_a, _a.R - 5f,
                    _a.Span * PxMath.OutExpo(PxMath.Clamp(u / _a.Sweep)));
                p.Glow(pt[0], pt[1], 34f, _c[3], 0.45f * (1f - u / (_a.Sweep + 0.06f)));
            }

            float q = _t - _hit;
            if (q >= 0f && q < 0.36f)
            {
                float pop = PxMath.OutBack(PxMath.Clamp(q / 0.05f), 2.6f);
                float outp = 1f - PxMath.Smooth(0.16f, 0.36f, q);
                float sc = pop * (0.35f + 0.65f * outp);
                float turn = q * 1.2f;
                if (sc > 0.08f)
                {
                    for (int si = 0; si < _spikes.Count; si++)
                    {
                        var sp = _spikes[si]; sp.A += turn; _spikes[si] = sp;
                    }
                    PxMeleeLib.Star(p, _sx, _sy, _spikes, sc * 1.12f, 1f, _ink, _ink, _ink, _ink);
                    PxMeleeLib.Star(p, _sx, _sy, _spikes, sc, 1f, q < 0.05f ? PxColor.White : _c[6],
                        _c[4], _c[3], _c[2]);
                }
                p.Glow(_sx, _sy, 30f, _c[4], 0.45f * outp);
            }
            if (q >= 0.02f && q < 0.24f)
            {
                float k = (q - 0.02f) / 0.22f;
                float r = 7f + 17f * PxMath.OutCubic(k), th = Math.Max(1f, 2.2f * (1f - k));
                uint col = k < 0.25f ? PxColor.White : k < 0.5f ? _c[5] : k < 0.75f ? _c[4] : _c[3];
                for (float a = 0f; a < PxMath.TAU; a += 0.6f / r)
                    for (float o = 0f; o < th; o += 0.5f)
                        p.Dot(_sx + (float)Math.Cos(a) * (r - o), _sy + (float)Math.Sin(a) * (r - o),
                            col, 1.15f - k);
            }
            if (q >= 0.02f && q < 0.2f)
            {
                float k = (q - 0.02f) / 0.18f;
                foreach (var b in _bursts)
                {
                    float r0 = b.R0 + 10f * PxMath.OutCubic(k);
                    float ca = (float)Math.Cos(b.A), sa = (float)Math.Sin(b.A);
                    p.Line(_sx + ca * r0, _sy + sa * r0,
                        _sx + ca * (r0 + b.L * (1f - k)), _sy + sa * (r0 + b.L * (1f - k)),
                        k < 0.4f ? PxColor.White : _c[5], 1.1f - k);
                }
            }
            _ps.Draw(p);
            _lights.Draw(p);
        }
    }
}
