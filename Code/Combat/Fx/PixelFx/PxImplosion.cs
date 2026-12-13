using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 内爆（上游 src/fx/explosions/implosion.js 的移植）：一切被吸进去——光条与碎屑向心螺旋收拢、
    /// 环一圈圈缩进、暗球压成一点；静一拍，然后啪一下炸开。208×184、原点 (104, 92)、时长 1.65s。
    /// 收拢光条、脉冲环与释放（十字耀光、环、光）改编自 Sprite Fusion 的开源充能（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxImplosion : IPxEffect
    {
        public const int FrameW = 208;
        public const int FrameH = 184;
        public const int FrameOx = 104;
        public const int FrameOy = 92;
        public const float Duration = 1.65f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("implosion", "内爆",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "dark");

        private static readonly uint[] C =
        {
            PxColor.Hex("#0a0614"), PxColor.Hex("#1c1236"), PxColor.Hex("#3a2470"), PxColor.Hex("#6a44c0"),
            PxColor.Hex("#a080f0"), PxColor.Hex("#d8c8ff"), PxColor.Hex("#ffffff")
        };

        private const float Suck = 0.8f, Still = 1.02f;
        private static readonly uint Void = PxColor.Hex("#05040a");

        private struct Speck
        {
            public float A, D, T0, T, Spin;
            public uint Col;
        }

        private readonly PxMath.Rng _r = new PxMath.Rng(2);
        private readonly PxParticles _ps;
        private readonly PxLights _lights = new PxLights();
        private readonly Speck[] _grit = new Speck[70];
        private readonly float[] _rays = new float[4];
        private bool _popped;
        private float _t;

        public PxImplosion()
        {
            _ps = new PxParticles(2, null, new[] { C[6], C[5], C[4], C[3] });
            for (int i = 0; i < 70; i++)
            {
                float t0 = _r.Range(0f, 0.4f);
                _grit[i] = new Speck
                {
                    A = _r.Range(0f, PxMath.TAU), D = _r.Range(40f, 86f), T0 = t0,
                    T = _r.Range(0.3f, Suck - 0.04f - t0), Spin = _r.Sign() * _r.Range(0.6f, 1.6f),
                    Col = _r.Pick(new[] { C[2], C[3], C[4], PxColor.Hex("#4a4458"), PxColor.Hex("#6e6880") })
                };
            }
            for (int i = 0; i < 4; i++) _rays[i] = i * PxMath.TAU / 4f + (float)Math.PI / 4f;
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t < Suck - 0.26f)
            {
                float k = _t / Suck;
                for (int n = 0; n < 1 + (int)Math.Floor(k * 4f); n++)
                {
                    if (!_r.Chance(0.9f)) continue;
                    float a = _r.Range(0f, PxMath.TAU), D = _r.Range(34f, 82f) * (1f - 0.3f * k), T = _r.Range(0.14f, 0.24f);
                    float v = (D * 3f) / ((float)Math.Exp(3f * T) - 1f);
                    _ps.Spawn(PxKind.Streak, (float)Math.Cos(a) * D, (float)Math.Sin(a) * D,
                        -(float)Math.Cos(a) * v, -(float)Math.Sin(a) * v, T, _r.Chance(0.5f) ? C[5] : C[4]);
                }
                if (_r.Chance(14f * dt))
                {
                    float a = _r.Range(0f, PxMath.TAU), D = _r.Range(50f, 80f);
                    _ps.Spawn(PxKind.Vapour, (float)Math.Cos(a) * D, (float)Math.Sin(a) * D,
                        -(float)Math.Cos(a) * 90f, -(float)Math.Sin(a) * 90f, _r.Range(0.4f, 0.6f), C[3], _r.Range(3f, 5f));
                }
            }
            if (!_popped && _t >= Still)
            {
                _popped = true;
                _lights.Add(0f, 0f, 90f, C[4], 1f, 0.4f);
                _lights.Add(0f, 0f, 30f, PxColor.White, 0.9f, 0.08f);
                for (int i = 0; i < 34; i++)
                {
                    float a = _r.Range(0f, PxMath.TAU), sp = _r.Range(120f, 330f);
                    _ps.Spawn(_r.Chance(0.6f) ? PxKind.Mote : PxKind.Star, 0f, 0f,
                        (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, _r.Range(0.2f, 0.45f),
                        _r.Pick(new[] { C[6], C[5], C[4] }), _r.Range(0.8f, 1.8f));
                }
            }
            _ps.Update(dt);
            PxExplosionLib.Cull(_ps, -FrameOx + 3f, -FrameOy + 3f, FrameW - FrameOx - 3f, FrameH - FrameOy - 3f);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            float k = PxMath.Clamp(_t / Suck);
            if (_t < Still)
            {
                float vr = 64f * (1f - PxMath.InCubic(k)) + 3f;
                if (k < 1f)
                {
                    p.Disc(0f, 0f, vr, Void, 0.35f + 0.35f * k);
                    PxExplosionLib.Ring(p, 0f, 0f, vr + 1f, 1f, k < 0.5f ? C[3] : C[4], 0.5f + 0.5f * k);
                    p.GlowRing(0f, 0f, vr, 5f, C[4], 0.18f + 0.3f * k);
                }
                for (int i = 0; i < 4; i++)
                {
                    float u = (_t - i * 0.17f) / 0.34f;
                    if (u <= 0f || u >= 1f) continue;
                    float r = (70f - i * 8f) * (1f - PxMath.InQuad(u)) + 2f;
                    PxExplosionLib.Ring(p, 0f, 0f, r, u > 0.7f ? 2f : 1f, u > 0.6f ? C[5] : C[3], 0.4f + 0.6f * u);
                }
                foreach (var q in _grit)
                {
                    float u = (_t - q.T0) / q.T;
                    if (u <= 0f || u >= 1f) continue;
                    float d = q.D * (1f - PxMath.InCubic(u));
                    float a = q.A + q.Spin * PxMath.InQuad(u) * 2f;
                    float x = (float)Math.Cos(a) * d, y = (float)Math.Sin(a) * d;
                    float a2 = a - q.Spin * 0.1f, d2 = d + 4f * u * u + 0.5f;
                    p.Line((float)Math.Cos(a2) * d2, (float)Math.Sin(a2) * d2, x, y,
                        v => v < 0.5f ? PxColor.Mix(q.Col, Void, 0.4f) : q.Col);
                }
                bool still = _t > Suck;
                float jit = still ? ((int)Math.Floor(_t * 40f) % 2 == 0 ? 0.5f : -0.5f) : 0f;
                float cr = still ? 1.6f : 1f + 3.5f * (1f - k) * k * 4f;
                p.Disc(jit, 0f, cr + 3.5f, Void, 0.85f);
                p.Circle(jit, 0f, cr + 1.2f, C[4]);
                p.Circle(jit, 0f, cr, PxColor.White);
                p.Glow(0f, 0f, 10f + 26f * k, C[4], 0.3f + 0.5f * k);
                if (still) p.Glow(0f, 0f, 8f, PxColor.White, 0.4f + 0.2f * (float)Math.Sin(_t * 60f));
            }
            else
            {
                float q = (_t - Still) / 0.5f, e = PxMath.OutCubic(PxMath.Clamp(q));
                if (q < 0.08f) p.Circle(0f, 0f, 6f * (1f - q / 0.08f) + 1f, PxColor.White);
                if (q < 0.35f)
                {
                    float L = (1f - q / 0.35f) * 34f + 3f;
                    foreach (var a in _rays)
                    {
                        for (float d = 0f; d <= L; d += 0.5f)
                            p.Dot((float)Math.Cos(a) * d, (float)Math.Sin(a) * d, d < L * 0.4f ? PxColor.White : C[5],
                                d < L * 0.7f ? 1f : 1f - (d / L - 0.7f) / 0.3f);
                        for (float d = 0f; d <= L * 0.45f; d += 0.5f)
                            p.Dot((float)Math.Cos(a + Math.PI / 4f) * d, (float)Math.Sin(a + Math.PI / 4f) * d, C[5],
                                1f - d / (L * 0.45f));
                    }
                }
                if (q < 1f)
                {
                    PxExplosionLib.Ring(p, 0f, 0f, 4f + 74f * e, Math.Max(1f, 2.5f * (1f - q)), q < 0.2f ? PxColor.White : C[5], 1.15f - q);
                    PxExplosionLib.Ring(p, 0f, 0f, 2f + 40f * PxMath.OutCubic(PxMath.Clamp(q * 1.4f)), 1f, C[4], 1f - q);
                }
                if (q < 0.6f) PxSim.Sparkle(p, 0f, 0f, 5f * (1f - q / 0.6f), PxColor.White, C[5], 0.6f);
            }
            _ps.Draw(p);
            _lights.Draw(p);
        }
    }
}
