using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 手雷（上游 src/fx/explosions/grenade.js 的移植）：一颗手雷从左抛进来，弹跳、滚动、引信嘶嘶、抖两下，
    /// 然后炸开——白闪、破片飞线、火星、小火球与焦痕。300×200、原点 (160, 170)、时长 4.2s。
    /// 火团→烟、火星、砂砾、焦痕、环、光 改编自 Sprite Fusion 的开源爆炸（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxGrenade : IPxEffect
    {
        public const int FrameW = 300;
        public const int FrameH = 200;
        public const int FrameOx = 160;
        public const int FrameOy = 170;
        public const float Duration = 4.2f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("grenade", "手雷",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private static readonly uint[] F =
        {
            PxColor.Hex("#4a1712"), PxColor.Hex("#c9281f"), PxColor.Hex("#f2561d"), PxColor.Hex("#ff8a2a"),
            PxColor.Hex("#ffc23d"), PxColor.Hex("#ffe26b"), PxColor.Hex("#fff3a6"), PxColor.Hex("#ffffff")
        };

        private static readonly uint[] Body =
        {
            PxColor.Hex("#141a10"), PxColor.Hex("#2c3a1e"), PxColor.Hex("#4a5c30"),
            PxColor.Hex("#6e8446"), PxColor.Hex("#9ab06a")
        };

        private const float Blow = 1.62f, RB = 6.2f;

        private readonly uint[] _fr, _hr;
        private readonly uint _dust = PxColor.Hex("#7d7280"), _warm;
        private static readonly uint[] Metal = { PxColor.Hex("#3a3c46"), PxColor.Hex("#6a6e7c"), PxColor.Hex("#a8acb8") };
        private static readonly uint[] Casing = { PxColor.Hex("#5a4f6b"), PxColor.Hex("#3e3650"), PxColor.Hex("#776c88") };

        private readonly PxMath.Rng _r = new PxMath.Rng(6);
        private readonly PxParticles _ps;
        private readonly PxLights _lights = new PxLights();
        private readonly PxBits _bits;
        private readonly float _x0, _x1, _y0, _y1;
        private float _gx = -140f, _gy = -70f, _gvx = 168f, _gvy = -150f, _ga, _gva = -9f;
        private bool _rest;
        private bool _blown;
        private float _bx, _t;

        public PxGrenade()
        {
            _fr = PxExplosionLib.FireRamp(F);
            _hr = PxExplosionLib.HeatRamp(_fr);
            _warm = PxColor.Mix(F[3], F[6], 0.45f);
            _x0 = -FrameOx + 3f; _x1 = FrameW - FrameOx - 3f;
            _y0 = -FrameOy + 3f; _y1 = FrameH - FrameOy - 3f;
            _ps = new PxParticles(6, x => 0f, new[] { F[6], F[5], F[3], F[2] });
            _bits = new PxBits(x => 0f);
        }

        private void Blast()
        {
            _blown = true;
            _bx = _gx;
            float y = -5f;
            var R = _r;
            _lights.Add(_bx, y - 10f, 70f, _warm, 0.85f, 0.5f);
            _lights.Add(_bx, y, 30f, PxColor.White, 0.7f, 0.07f);
            for (int i = 0; i < 38; i++)
            {
                float a = R.Range(-(float)Math.PI + 0.04f, -0.04f), sp = R.Range(380f, 640f);
                _ps.Spawn(PxKind.Mote, _bx, y, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                    R.Range(0.12f, 0.26f), R.Pick(new[] { F[7], F[6], F[5] }), R.Range(0.6f, 0.9f));
            }
            for (int i = 0; i < 60; i++)
            {
                float a = R.Range(0f, PxMath.TAU), sp = R.Range(140f, 360f);
                _ps.Spawn(PxKind.Spark, _bx, y, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 60f, R.Range(0.2f, 0.55f));
            }
            for (int i = 0; i < 4; i++)
                _ps.Spawn(PxKind.Fire, _bx + R.Range(-2f, 2f), y + R.Range(-2f, 2f), R.Range(-15f, 15f), R.Range(-30f, -8f),
                    R.Range(0.16f, 0.26f), 0u, R.Range(6f, 8f));
            for (int i = 0; i < 16; i++)
            {
                float a = R.Range(-(float)Math.PI - 0.2f, 0.2f), d = R.Range(0f, 6f), sp = R.Range(40f, 150f);
                _ps.Spawn(PxKind.Fire, _bx + (float)Math.Cos(a) * d, y + (float)Math.Sin(a) * d,
                    (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp * 0.8f - 30f, R.Range(0.45f, 0.9f), 0u,
                    R.Range(3.5f, 7f), 0f, R.Chance(0.5f) ? PxFlag.Smokes : PxFlag.None);
            }
            for (int i = 0; i < 9; i++)
            {
                float a = R.Range(-(float)Math.PI, 0f), d = R.Range(2f, 10f);
                _ps.Spawn(PxKind.Smoke, _bx + (float)Math.Cos(a) * d, y + (float)Math.Sin(a) * d,
                    (float)Math.Cos(a) * 25f, -R.Range(20f, 60f), R.Range(1.4f, 2.1f), 0u, R.Range(6f, 10f),
                    R.Range(0.05f, 0.3f), PxFlag.Big);
            }
            for (int i = 0; i < 30; i++)
            {
                float a = R.Range(0f, PxMath.TAU), sp = R.Range(30f, 120f);
                _ps.Spawn(PxKind.Ember, _bx, y, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 50f, R.Range(0.8f, 1.8f), F[3]);
            }
            for (int i = 0; i < 12; i++)
            {
                float a = R.Range(-(float)Math.PI + 0.2f, -0.2f), sp = R.Range(150f, 330f);
                _bits.Add(new PxBit
                {
                    Kind = PxBitKind.Shard, X = _bx, Y = y, VX = (float)Math.Cos(a) * sp, VY = (float)Math.Sin(a) * sp,
                    G = 1f, Drag = 0.5f, Bounce = 0.3f, Life = R.Range(1.4f, 2.1f), A = R.Range(0f, PxMath.TAU),
                    VA = R.Range(-24f, 24f), S = R.Range(2f, 3.5f), Col = R.Pick(Metal)
                });
            }
            for (int i = 0; i < 70; i++)
            {
                float u = R.Range(-1f, 1f), a = -(float)Math.PI / 2f + u * 0.8f;
                float sp = R.Range(100f, 300f) * (1f - 0.4f * Math.Abs(u));
                _ps.Spawn(PxKind.Grit, _bx + u * 4f, -1f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                    R.Range(1f, 1.8f), R.Pick(Casing), R.Chance(0.35f) ? 2f : 1f);
            }
            for (int i = 0; i < 10; i++)
            {
                float s = R.Sign();
                _ps.Spawn(PxKind.Smoke, _bx + s * R.Range(0f, 6f), -R.Range(1f, 4f), s * R.Range(60f, 180f),
                    -R.Range(2f, 10f), R.Range(1f, 1.7f), _dust, R.Range(5f, 8f), R.Range(0f, 0.05f), PxFlag.Big);
            }
        }

        private float[] Fuse(float x)
        {
            float ca = (float)Math.Cos(_ga), sa = (float)Math.Sin(_ga);
            return new[] { x + sa * 10.4f, _gy - ca * 10.4f };
        }

        public void Update(float dt)
        {
            _t += dt;
            var R = _r;
            if (!_blown)
            {
                if (!_rest)
                {
                    _gvy += 900f * dt;
                    _gx += _gvx * dt;
                    _gy += _gvy * dt;
                    if (_gy >= -RB && _gvy > 0f)
                    {
                        _gy = -RB;
                        if (_gvy > 90f)
                        {
                            for (int i = 0; i < 4; i++)
                                _ps.Spawn(PxKind.Dust, _gx + R.Range(-2f, 2f), -0.5f, R.Sign() * R.Range(10f, 40f),
                                    -R.Range(4f, 16f), R.Range(0.3f, 0.6f), _dust, R.Range(1.5f, 2.6f));
                            for (int i = 0; i < 3; i++)
                                _ps.Spawn(PxKind.Spark, _gx, -1f, R.Range(-60f, 60f), -R.Range(40f, 120f), R.Range(0.08f, 0.16f));
                            _gvy = -_gvy * 0.36f;
                            _gvx *= 0.8f;
                        }
                        else _gvy = 0f;
                    }
                    if (_gy >= -RB - 0.01f && _gvy == 0f)
                    {
                        _gvx -= _gvx * 2.4f * dt;
                        _gva = -_gvx / RB;
                        if (Math.Abs(_gvx) < 3f) { _rest = true; _gvx = 0f; }
                    }
                    _ga += _gva * dt;
                }
                var tip = Fuse(_gx);
                float hurry = PxMath.Smooth(Blow - 0.5f, Blow, _t);
                if (R.Chance((24f + 50f * hurry) * dt))
                    _ps.Spawn(PxKind.Spark, tip[0], tip[1], R.Range(-50f, 50f), -R.Range(30f, 110f), R.Range(0.08f, 0.2f));
                if (R.Chance(9f * dt))
                    _ps.Spawn(PxKind.Vapour, tip[0], tip[1] - 1f, R.Range(-4f, 4f), -R.Range(10f, 20f),
                        R.Range(0.5f, 0.9f), PxColor.Hex("#8a8494"), R.Range(1.2f, 2f));
                if (_t >= Blow) Blast();
            }
            _bits.Update(dt);
            for (int i = _bits.List.Count - 1; i >= 0; i--)
            {
                var b = _bits.List[i];
                if (b.X < _x0 + 3f || b.X > _x1 - 3f || b.Y < _y0 + 3f) _bits.List.RemoveAt(i);
            }
            _ps.Update(dt);
            PxExplosionLib.Cull(_ps, _x0, _y0, _x1, _y1);
            PxExplosionLib.FadeEdges(_ps, _x0, _x1, 24f, _y1);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            if (_blown)
            {
                float u = _t - Blow;
                PxExplosionLib.Scorch(p, _hr, u, 22f, 1.6f, 1f - PxMath.Smooth(Duration - Blow - 0.8f, Duration - Blow - 0.15f, u), 3f);
                float k = u / 0.4f;
                if (k < 1f)
                    PxExplosionLib.Band(p, _bx, 0.5f, 70f * PxMath.OutCubic(k), 0.16f, Math.Max(1f, 3.5f * (1f - k)),
                        1.15f - k, new[] { PxColor.Hex("#4a3f69"), PxColor.Hex("#6e6390"), F[3], F[6] }, g2 => Math.Sin(g2) < 0f);
            }
            PxExplosionLib.DrawPs(p, _ps, "back", _fr);
        }

        public void Draw(PxPainter p)
        {
            if (!_blown)
            {
                float shake = PxMath.Smooth(Blow - 0.45f, Blow, _t);
                float jx = shake * (float)Math.Sin(_t * 90f) * 0.8f;
                DrawGrenade(p, _gx + jx, _gy, _ga);
                var tip = Fuse(_gx + jx);
                p.Px(tip[0], tip[1], Math.Sin(_t * 50f) > 0f ? F[6] : F[5]);
                p.Glow(tip[0], tip[1], 6f + 3f * shake, F[4], 0.5f + 0.3f * (float)Math.Sin(_t * 37f));
            }
            else
            {
                float u = _t - Blow, k = u / 0.4f;
                if (k < 1f)
                    PxExplosionLib.Band(p, _bx, 0.5f, 70f * PxMath.OutCubic(k), 0.16f, Math.Max(1f, 3.5f * (1f - k)),
                        1.15f - k, new[] { PxColor.Hex("#4a3f69"), PxColor.Hex("#6e6390"), F[3], F[6] }, g2 => Math.Sin(g2) >= 0f);
            }
            _bits.Draw(p);
            PxExplosionLib.DrawPs(p, _ps, "front", _fr);
            if (_blown)
            {
                float u = _t - Blow;
                if (u < 0.07f)
                {
                    float k2 = 1f - u / 0.07f, r = 11f * (0.8f + 0.2f * k2);
                    p.Circle(_bx, -6f, r + 1.2f, F[2]);
                    p.Circle(_bx, -6f, r, k2 > 0.45f ? F[6] : F[5]);
                    p.Circle(_bx, -6f, r * 0.6f, k2 > 0.45f ? PxColor.White : F[6]);
                }
                if (u < 0.2f) PxSim.Flare(p, _bx, -6f, 40f * (float)Math.Pow(1f - u / 0.2f, 1.4), 1f - u / 0.2f, F);
                if (u < 0.3f)
                {
                    float k3 = u / 0.3f, e = 1f - (float)Math.Pow(1f - k3, 3.0), r = 8f + 40f * e;
                    PxExplosionLib.Ring(p, _bx, -6f, r, Math.Max(1f, 2.5f * (1f - k3) + 0.4f), F[5], 1f,
                        an => (float)Math.Sin(an) * r > 9f ? 0f : Math.Min(1f, (1f - k3) * 1.6f));
                }
                PxExplosionLib.Pool(p, _bx, 1f, 70f, 12f, F[3], 0.55f * Math.Max(0f, 1f - u / 0.6f));
            }
            _lights.Draw(p);
        }

        private static void DrawGrenade(PxPainter p, float x, float y, float a)
        {
            float ca = (float)Math.Cos(a), sa = (float)Math.Sin(a);
            var M = new[] { PxColor.Hex("#2a2c36"), PxColor.Hex("#5e6270"), PxColor.Hex("#9a9eac"), PxColor.Hex("#d0d4de") };
            p.Shade(x - 13f, y - 13f, x + 13f, y + 13f, (px, py, o) =>
            {
                float dx = px - x, dy = py - y, u = dx * ca + dy * sa, v = -dx * sa + dy * ca;
                if (v < -5f && v > -10.2f && Math.Abs(u) < 2.4f)
                {
                    o.C = v < -9.4f || Math.Abs(u) > 1.7f ? M[0] : u < -0.6f ? M[3] : M[2];
                    return;
                }
                float rr = (float)Math.Sqrt((u + 3.4f) * (u + 3.4f) + (v + 8f) * (v + 8f));
                if (rr < 1.9f && rr > 0.9f) { o.C = M[2]; return; }
                if (u > 2.2f && u < 3.6f && v > -8.6f && v < 2f) { o.C = u > 3f ? M[0] : M[1]; return; }
                float e = (u / 5.1f) * (u / 5.1f) + ((v - 0.6f) / 6.4f) * ((v - 0.6f) / 6.4f);
                if (e > 1.2f) return;
                if (e > 1f) { o.C = PxExplosionLib.OutLine; return; }
                float lit = -(dx * 0.6f + dy * 0.8f) / 6f;
                bool gv = Math.Abs(((v + 30f) % 3.1f) - 1.55f) < 0.45f, gu = Math.Abs(((u + 30f) % 3.4f) - 1.7f) < 0.45f;
                int i = Math.Max(0, Math.Min(4, (int)Math.Round(2f + lit * 1.7f - (gv || gu ? 1f : 0f) + (e < 0.3f && lit > 0.3f ? 1f : 0f))));
                o.C = Body[i];
            });
        }
    }
}
