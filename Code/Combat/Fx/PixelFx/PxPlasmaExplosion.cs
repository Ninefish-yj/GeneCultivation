using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 等离子爆炸（上游 src/fx/explosions/plasma-explosion.js 的移植）：没有烟的蓝紫能量爆——白闪、
    /// 等离子球胀成变薄的壳、进深一前一后的冲击环、壳上噼啪的电弧。224×200、原点 (112, 100)、时长 1.7s。
    /// 释放（闪、环、耀光、光）与电弧改编自 Sprite Fusion 的开源能量（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxPlasmaExplosion : IPxEffect
    {
        public const int FrameW = 224;
        public const int FrameH = 200;
        public const int FrameOx = 112;
        public const int FrameOy = 100;
        public const float Duration = 1.7f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("plasma-explosion", "等离子爆炸",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "dark");

        private static readonly uint[] C =
        {
            PxColor.Hex("#0a0828"), PxColor.Hex("#1a1c6e"), PxColor.Hex("#2c3cc0"), PxColor.Hex("#4a7cf0"),
            PxColor.Hex("#7cc0ff"), PxColor.Hex("#c8ecff"), PxColor.Hex("#ffffff")
        };

        private static readonly uint[] V =
        {
            PxColor.Hex("#1c0a30"), PxColor.Hex("#4a1a8c"), PxColor.Hex("#8a3ce0"), PxColor.Hex("#c48cff"),
            PxColor.Hex("#f0d8ff")
        };

        private const float Ball = 0.55f;

        private readonly PxMath.Rng _r = new PxMath.Rng(7);
        private readonly PxParticles _ps;
        private readonly PxLights _lights = new PxLights();
        private float _t;

        public PxPlasmaExplosion()
        {
            _ps = new PxParticles(7, null, new[] { C[6], C[5], C[4], V[3] });
            _lights.Add(0f, 0f, 96f, C[4], 1f, 0.6f);
            _lights.Add(0f, 0f, 40f, PxColor.White, 0.9f, 0.1f);
            _lights.Add(0f, 0f, 70f, V[2], 0.5f, 1.1f);
            for (int i = 0; i < 46; i++)
            {
                float a = _r.Range(0f, PxMath.TAU), sp = _r.Range(140f, 360f);
                _ps.Spawn(PxKind.Mote, (float)Math.Cos(a) * 4f, (float)Math.Sin(a) * 4f,
                    (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, _r.Range(0.2f, 0.42f),
                    _r.Pick(new[] { C[6], C[5], C[4], V[3] }), _r.Range(0.7f, 1.1f));
            }
            for (int i = 0; i < 26; i++)
            {
                float a = _r.Range(0f, PxMath.TAU), sp = _r.Range(40f, 140f);
                _ps.Spawn(PxKind.Flake, (float)Math.Cos(a) * 10f, (float)Math.Sin(a) * 10f,
                    (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, _r.Range(0.8f, 1.5f),
                    _r.Pick(new[] { C[5], V[3], V[4] }), _r.Range(0.6f, 1.6f));
            }
        }

        private static float Shell(float t)
        {
            return 5f + 30f * PxMath.OutCubic(PxMath.Clamp(t / Ball));
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > 0.12f && _t < 0.9f && _r.Chance(30f * dt))
            {
                float a = _r.Range(0f, PxMath.TAU), r = Shell(_t);
                _ps.Spawn(PxKind.Star, (float)Math.Cos(a) * r, (float)Math.Sin(a) * r,
                    (float)Math.Cos(a) * _r.Range(10f, 40f), (float)Math.Sin(a) * _r.Range(10f, 40f),
                    _r.Range(0.3f, 0.6f), _r.Chance(0.5f) ? C[5] : V[4], _r.Range(0.5f, 1.8f));
            }
            _ps.Update(dt);
            PxExplosionLib.Cull(_ps, -FrameOx + 3f, -FrameOy + 3f, FrameW - FrameOx - 3f, FrameH - FrameOy - 3f);
            _lights.Update(dt);
        }

        private void Tilted(PxPainter p, bool back)
        {
            float u = (_t - 0.03f) / 0.5f;
            if (u <= 0f || u >= 1f) return;
            PxExplosionLib.Band(p, 0f, 4f, 12f + 86f * PxMath.OutCubic(u), 0.28f, Math.Max(1f, 4f * (1f - u)),
                1.15f - u, new[] { V[1], V[2], C[4], C[5] }, g => (Math.Sin(g) < 0f) == back, u < 0.15f);
        }

        public void DrawBack(PxPainter p)
        {
            Tilted(p, true);
        }

        public void Draw(PxPainter p)
        {
            if (_t < Ball)
            {
                float u = _t / Ball, r = Shell(_t), hollow = PxMath.Smooth(0.35f, 1f, u);
                int boil = (int)Math.Floor(_t * 20f);
                p.Shade(-r - 3f, -r - 3f, r + 3f, r + 3f, (x, y, o) =>
                {
                    float d = (float)Math.Sqrt(x * x + y * y), a = (float)Math.Atan2(y, x);
                    float edge = r * (1f + 0.1f * PxMath.Noise(a * 3f + boil * 0.7f, 3));
                    if (d > edge) return;
                    float v = d / edge;
                    if (v < hollow * 0.92f) return;
                    float n = PxMath.Noise(a * 4f + d * 0.25f + boil * 0.5f, 5), w = v + n * 0.14f;
                    bool fil = Math.Abs(Math.Sin(a * 5f + d * 0.32f - _t * 14f + n * 2.5f)) < 0.1f;
                    o.K = 0.25f * (1f - u);
                    o.L = C[4];
                    if (v > 0.9f) { o.C = V[2]; return; }
                    if (fil && v > 0.3f) { o.C = u < 0.5f ? PxColor.White : C[5]; return; }
                    o.C = w < 0.32f - u * 0.25f ? PxColor.White : w < 0.52f ? C[5] : w < 0.72f ? C[4] : w < 0.86f ? (u < 0.5f ? C[3] : V[3]) : V[2];
                });
                p.Glow(0f, 0f, r * 1.6f + 6f, C[4], 0.6f * (1f - u));
            }
            if (_t < 0.07f) p.Circle(0f, 0f, 9f - _t * 60f, PxColor.White);
            if (_t < 0.25f) PxSim.Flare(p, 0f, 0f, 52f * (float)Math.Pow(1f - _t / 0.25f, 1.3), 1f - _t / 0.25f, C);
            float u1 = _t / 0.42f;
            if (u1 < 1f)
            {
                PxExplosionLib.Ring(p, 0f, 0f, 8f + 84f * PxMath.OutCubic(u1), Math.Max(1f, 3f * (1f - u1)),
                    u1 < 0.25f ? PxColor.White : C[5], 1.15f - u1);
                p.GlowRing(0f, 0f, 8f + 84f * PxMath.OutCubic(u1), 5f, C[4], 0.35f * (1f - u1));
            }
            float u2 = (_t - 0.06f) / 0.6f;
            if (u2 > 0f && u2 < 1f)
                PxExplosionLib.Ring(p, 0f, 0f, 6f + 60f * PxMath.OutCubic(u2), Math.Max(1f, 2f * (1f - u2)), V[3], 1.1f - u2);

            float left = 1f - PxMath.Smooth(0.15f, 0.85f, _t);
            int strike = (int)Math.Floor(_t * 18f);
            if (left > 0f)
            {
                var r = new PxMath.Rng((int)PxMath.Hash(7, strike, 17));
                int n = 2 + (int)Math.Round(4f * left);
                for (int i = 0; i < n; i++)
                {
                    float a = r.Range(0f, PxMath.TAU), L = r.Range(26f, 58f) * (0.45f + 0.55f * left);
                    var path = PxArc.Bolt(r, 0f, 0f, (float)Math.Cos(a) * L, (float)Math.Sin(a) * L, 0.28f, 4);
                    PxArc.Draw(p, path, C[5], V[2], 0.8f * left);
                    if (r.Chance(0.5f))
                        foreach (var f in PxArc.Forks(r, path, 1, 14f, 0.35f))
                            PxArc.Draw(p, f, C[5], V[2], 0.5f * left);
                }
                float rs = Shell(_t);
                for (int i = 0; i < 3; i++)
                {
                    float a = r.Range(0f, PxMath.TAU), b = a + r.Range(0.3f, 0.6f);
                    var path = PxArc.Bolt(r, (float)Math.Cos(a) * rs, (float)Math.Sin(a) * rs,
                        (float)Math.Cos(b) * rs, (float)Math.Sin(b) * rs, 0.4f, 3);
                    PxArc.Draw(p, path, C[5], V[2], 0.6f * left);
                }
            }
            Tilted(p, false);
            _ps.Draw(p);
            _lights.Draw(p);
        }
    }
}
