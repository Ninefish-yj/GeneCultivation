using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 烟花升空（上游 src/fx/explosions/firework-rocket.js 的移植）：一枚火箭拖着金色火星窜上天，一滞，
    /// 炸成一棵棕榈——沉重的金色火叶抛出去、垂下来、拖着闪光的尾，尖端噼啪。300×300、原点 (150, 288)、时长 3.8s。
    /// 耀光、闪屑与噼啪改编自 Sprite Fusion 的开源闪光（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxFireworkRocket : IPxEffect
    {
        public const int FrameW = 300;
        public const int FrameH = 300;
        public const int FrameOx = 150;
        public const int FrameOy = 288;
        public const float Duration = 3.8f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("firework-rocket", "烟花升空",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "sky");

        private static readonly uint[] C =
        {
            PxColor.Hex("#2a1406"), PxColor.Hex("#6a3a0c"), PxColor.Hex("#b8701a"), PxColor.Hex("#f0a830"),
            PxColor.Hex("#ffd860"), PxColor.Hex("#fff2b0"), PxColor.Hex("#ffffff")
        };

        private static readonly uint[] T =
        {
            PxColor.Hex("#0c2a3a"), PxColor.Hex("#1a5a78"), PxColor.Hex("#36a2c8"),
            PxColor.Hex("#7cd8f0"), PxColor.Hex("#c8f4ff"), PxColor.Hex("#ffffff")
        };

        private const float Fly = 1.05f, High = 192f, Drag = 1.35f, G = 105f, TrailLife = 1.15f;

        private sealed class Frond
        {
            public float X, Y, Vx, Vy, Age, Life, Acc, Seed;
            public readonly List<float[]> Pts = new List<float[]>();
        }

        private struct Pop { public float X, Y, T0, Life; public uint C; }

        private readonly PxMath.Rng _r = new PxMath.Rng(12);
        private readonly PxParticles _ps;
        private readonly PxLights _lights = new PxLights();
        private readonly List<Frond> _fronds = new List<Frond>();
        private readonly List<Pop> _pops = new List<Pop>();
        private bool _burst;
        private float _bx, _by, _acc, _t;

        public PxFireworkRocket()
        {
            _ps = new PxParticles(12, null, new[] { C[6], C[5], C[4], C[3] });
            _lights.Add(0f, -14f, 24f, C[4], 0.7f, 0.35f);
            for (int i = 0; i < 18; i++)
            {
                float a = -(float)Math.PI / 2f + _r.Range(-1.2f, 1.2f), sp = _r.Range(60f, 180f);
                _ps.Spawn(PxKind.Spark, 0f, -2f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp * 0.6f, _r.Range(0.15f, 0.4f));
            }
            for (int i = 0; i < 5; i++)
                _ps.Spawn(PxKind.Vapour, _r.Range(-3f, 3f), -2f, _r.Range(-20f, 20f), -_r.Range(2f, 10f), _r.Range(0.6f, 1f),
                    PxColor.Hex("#5a5468"), _r.Range(3f, 5f));
        }

        private float[] At(float t)
        {
            return new[] { (float)Math.Sin(t * 8f) * 1.6f * (t / Fly), -8f - High * PxMath.OutQuad(PxMath.Clamp(t / Fly)) };
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t < Fly)
            {
                var p1 = At(_t);
                var p0 = At(Math.Max(0f, _t - 0.02f));
                float vy = (p1[1] - p0[1]) / 0.02f, vx = (p1[0] - p0[0]) / 0.02f;
                for (_acc += dt * 90f; _acc > 1f; _acc--)
                {
                    float a = (float)Math.PI / 2f + _r.Range(-0.45f, 0.45f), sp = _r.Range(30f, 110f);
                    _ps.Spawn(PxKind.Spark, p1[0], p1[1] + 4f, (float)Math.Cos(a) * sp + vx * 0.2f, (float)Math.Sin(a) * sp + vy * 0.15f,
                        _r.Range(0.15f, 0.4f));
                    if (_r.Chance(0.25f))
                        _ps.Spawn(PxKind.Star, p1[0] + _r.Range(-1.5f, 1.5f), p1[1] + _r.Range(2f, 6f), _r.Range(-6f, 6f),
                            _r.Range(5f, 20f), _r.Range(0.4f, 0.9f), _r.Chance(0.5f) ? C[5] : PxColor.White,
                            _r.Chance(0.15f) ? 1.2f : 0.5f);
                    if (_r.Chance(0.18f))
                        _ps.Spawn(PxKind.Vapour, p1[0], p1[1] + 5f, _r.Range(-4f, 4f), _r.Range(4f, 12f), _r.Range(0.6f, 1.1f),
                            PxColor.Hex("#4a4458"), _r.Range(1.2f, 2.2f));
                }
            }
            else if (!_burst)
            {
                _burst = true;
                var at = At(Fly);
                _bx = at[0]; _by = at[1];
                _lights.Add(_bx, _by, 82f, C[4], 0.8f, 1.6f);
                _lights.Add(_bx, _by, 40f, PxColor.White, 0.6f, 0.08f);
                for (int i = 0; i < 9; i++)
                {
                    float a = -(float)Math.PI / 2f + ((i - 4) / 4f) * 1.4f + _r.Range(-0.1f, 0.1f);
                    float sp = _r.Range(180f, 210f) * (1f - 0.12f * Math.Abs(i - 4) / 4f);
                    _fronds.Add(new Frond
                    {
                        X = _bx, Y = _by, Vx = (float)Math.Cos(a) * sp, Vy = (float)Math.Sin(a) * sp,
                        Life = _r.Range(1.8f, 2.15f), Acc = _r.Next(), Seed = _r.Range(0f, 100f)
                    });
                }
                for (int i = 0; i < 6; i++)
                    _ps.Spawn(PxKind.Vapour, _bx + _r.Range(-4f, 4f), _by + _r.Range(-4f, 4f), _r.Range(-20f, 20f),
                        _r.Range(-15f, 15f), _r.Range(1.8f, 2.6f), PxColor.Hex("#4a4458"), _r.Range(6f, 10f));
                for (int i = 0; i < 30; i++)
                {
                    float a = _r.Range(0f, PxMath.TAU), sp = _r.Range(40f, 160f);
                    _ps.Spawn(PxKind.Spark, _bx, _by, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, _r.Range(0.15f, 0.35f));
                }
            }
            for (int i = _fronds.Count - 1; i >= 0; i--)
            {
                var f = _fronds[i];
                f.Age += dt;
                float k = f.Age / f.Life;
                if (k >= 1f)
                {
                    for (int j = 0; j < 4; j++)
                        _pops.Add(new Pop
                        {
                            X = f.X + _r.Range(-5f, 5f), Y = f.Y + _r.Range(-5f, 5f), T0 = _t + _r.Range(0f, 0.2f),
                            Life = _r.Range(0.06f, 0.12f), C = _r.Chance(0.5f) ? PxColor.White : T[3]
                        });
                    _fronds.RemoveAt(i);
                    continue;
                }
                f.Vx -= f.Vx * Drag * dt;
                f.Vy -= f.Vy * Drag * dt - G * dt;
                f.X += f.Vx * dt;
                f.Y += f.Vy * dt;
                f.Pts.Add(new[] { f.X, f.Y, _t });
                while (f.Pts.Count > 3 && _t - f.Pts[0][2] > TrailLife) f.Pts.RemoveAt(0);
                for (f.Acc += dt * 34f; f.Acc > 1f; f.Acc--)
                    _ps.Spawn(PxKind.Star, f.X + _r.Range(-1f, 1f), f.Y + _r.Range(-1f, 1f), f.Vx * 0.1f + _r.Range(-5f, 5f),
                        _r.Range(0f, 14f), _r.Range(0.5f, 1.1f), _r.Chance(0.6f) ? C[5] : PxColor.White,
                        _r.Chance(0.12f) ? _r.Range(1f, 1.5f) : 0.5f);
            }
            for (int i = _pops.Count - 1; i >= 0; i--)
                if (_t > _pops[i].T0 + _pops[i].Life) _pops.RemoveAt(i);
            _ps.Update(dt);
            PxExplosionLib.Cull(_ps, -FrameOx + 2f, -FrameOy + 2f, FrameW - FrameOx - 2f, FrameH - FrameOy - 2f);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            if (_t < Fly)
            {
                var at = At(_t);
                float x = at[0], y = at[1];
                p.Line(x, y + 4f, x, y + 12f, PxColor.Hex("#5a4030"));
                p.Rect(x - 1f, y - 3f, 3f, 7f, PxColor.Hex("#b8303a"));
                p.Px(x - 1f, y - 3f, PxColor.Hex("#e86070"));
                p.Px(x, y - 4f, PxColor.Hex("#d8d0c0"));
                float fl = 2f + (Math.Sin(_t * 70f) > 0f ? 1f : 0f);
                p.Line(x, y + 4f, x, y + 4f + fl, u => u < 0.4f ? PxColor.White : C[5]);
                p.Glow(x, y + 5f, 9f, C[4], 0.6f);
            }
            foreach (var f in _fronds)
            {
                float k = f.Age / f.Life;
                var P = f.Pts;
                int n = P.Count;
                for (int j = n - 1; j > 0; j--)
                {
                    float u = (_t - P[j][2]) / TrailLife;
                    if (u >= 1f) break;
                    uint c = u < 0.08f ? C[6] : u < 0.25f ? C[5] : u < 0.5f ? C[4] : u < 0.75f ? C[3] : C[2];
                    float a = (float)Math.Pow(1f - u, 0.6f) * (1.25f - k * 0.45f);
                    p.Line(P[j][0], P[j][1], P[j - 1][0], P[j - 1][1], c, a);
                    if (u < 0.7f)
                        p.Line(P[j][0] + 1f, P[j][1], P[j - 1][0] + 1f, P[j - 1][1],
                            u < 0.25f ? C[5] : u < 0.5f ? C[3] : C[2], a * 0.85f);
                    if (u < 0.35f) p.Line(P[j][0], P[j][1] + 1f, P[j - 1][0], P[j - 1][1] + 1f, C[3], a * 0.6f);
                }
                if (k > 0.8f && Math.Sin(_t * 55f + f.Seed) < 0f) continue;
                p.Rect(f.X - 0.5f, f.Y - 0.5f, 2f, 2f, k < 0.5f ? PxColor.White : C[6]);
                if (k < 0.6f)
                    foreach (var o in new[] { new[] { -1f, 0f }, new[] { 2f, 0f }, new[] { 0f, -1f }, new[] { 0f, 2f } })
                        p.Px(f.X + o[0], f.Y + o[1], C[5]);
                p.Glow(f.X, f.Y, 10f, C[4], 0.6f * (1f - k * 0.5f));
            }
            foreach (var q in _pops)
            {
                float u = (_t - q.T0) / q.Life;
                if (u < 0f || u > 1f) continue;
                PxSim.Sparkle(p, q.X, q.Y, 2.8f * (float)Math.Sin(Math.PI * u), q.C, T[2], 0.5f);
            }
            float b = _t - Fly;
            if (b >= 0f && b < 0.26f)
            {
                float u = b / 0.26f, L = 30f * (float)Math.Pow(1f - u, 1.3);
                for (int i = 0; i < 8; i++)
                {
                    bool diag = i % 2 == 1;
                    float an = u * 0.5f + i * PxMath.TAU / 8f, len = diag ? L * 0.45f : L;
                    float ca = (float)Math.Cos(an), sa = (float)Math.Sin(an);
                    for (float d = 0f; d <= len; d += 0.5f)
                    {
                        float v = d / len;
                        p.Dot(_bx + ca * d, _by + sa * d, v < 0.3f ? PxColor.White : v < 0.65f ? C[5] : C[4],
                            v < 0.7f ? 1f : 1f - (v - 0.7f) / 0.35f);
                    }
                }
                if (b < 0.07f) p.Circle(_bx, _by, 2.5f, PxColor.White);
                p.Glow(_bx, _by, 4f + L * 1.2f, C[4], 0.35f);
            }
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
