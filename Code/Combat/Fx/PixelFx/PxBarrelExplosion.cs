using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 油桶爆炸（上游 src/fx/explosions/barrel-explosion.js 的移植）：一只炸药桶越抖越凶、盖子鼓起来喷火，
    /// 然后炸开——火球与火柱、桶板与桶盖飞出去、燃油泼在地上继续烧。300×240、原点 (150, 204)、时长 5.2s。
    /// 火团→烟、火星、余烬、落地续燃的烧块、砂砾、焦痕、环 改编自 Sprite Fusion 的开源爆炸（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxBarrelExplosion : IPxEffect
    {
        public const int FrameW = 300;
        public const int FrameH = 240;
        public const int FrameOx = 150;
        public const int FrameOy = 204;
        public const float Duration = 5.2f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("barrel-explosion", "油桶爆炸",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private static readonly uint[] F =
        {
            PxColor.Hex("#4a1712"), PxColor.Hex("#c9281f"), PxColor.Hex("#f2561d"), PxColor.Hex("#ff8a2a"),
            PxColor.Hex("#ffc23d"), PxColor.Hex("#ffe26b"), PxColor.Hex("#fff3a6"), PxColor.Hex("#ffffff")
        };

        private static readonly uint[] Barrel =
        {
            PxColor.Hex("#1c0a0e"), PxColor.Hex("#4a1218"), PxColor.Hex("#7c1a1e"),
            PxColor.Hex("#b02a26"), PxColor.Hex("#d8483a"), PxColor.Hex("#f08a70")
        };

        private static readonly uint[] GritCols = { PxColor.Hex("#5a4f6b"), PxColor.Hex("#3e3650"), PxColor.Hex("#776c88") };

        private const float BlowAt = 0.8f, BW = 8f, BH = 22f;

        private struct Lid
        {
            public float X, Y, Vx, Vy, A, Va;
            public bool On, Rest;
        }

        private readonly uint[] _fr, _hr;
        private readonly uint _oil = PxColor.Hex("#221a22"), _soot = PxColor.Hex("#1f1a24"), _warm, _dust = PxColor.Hex("#7d7280");
        private readonly PxMath.Rng _r = new PxMath.Rng(8);
        private readonly PxParticles _ps;
        private readonly PxBlazes _blazes;
        private readonly PxLights _lights = new PxLights();
        private readonly PxBits _staves;
        private readonly List<float[]> _pools = new List<float[]>();
        private readonly float _x0, _x1, _y0, _y1;
        private Lid _lid;
        private bool _blown;
        private float _t;

        public PxBarrelExplosion()
        {
            _fr = PxExplosionLib.FireRamp(F);
            _hr = PxExplosionLib.HeatRamp(_fr);
            _warm = PxColor.Mix(F[3], F[6], 0.45f);
            _x0 = -FrameOx + 3f; _x1 = FrameW - FrameOx - 3f;
            _y0 = -FrameOy + 3f; _y1 = FrameH - FrameOy - 3f;
            _ps = new PxParticles(8, x => 0f, new[] { F[6], F[5], F[3], F[2] }, 0u,
                (x, y) => _blazes.Add(x, y - 0.25f, _r.Range(1.2f, 2.2f), _r.Range(0.6f, 1f)));
            _blazes = new PxBlazes(_ps);
            _staves = new PxBits(x => 0f);
            _lid = new Lid { Y = -BH };
        }

        private void Detonate()
        {
            _blown = true;
            var R = _r;
            float y = -BH * 0.5f;
            _lights.Add(0f, y - 20f, 90f, _warm, 0.85f, 0.9f);
            _lights.Add(0f, y, 44f, PxColor.White, 0.7f, 0.09f);
            for (int i = 0; i < 5; i++)
                _ps.Spawn(PxKind.Fire, R.Range(-3f, 3f), y + R.Range(-3f, 3f), R.Range(-20f, 20f), R.Range(-40f, -10f),
                    R.Range(0.18f, 0.28f), 0u, R.Range(9f, 12f));
            for (int i = 0; i < 30; i++)
            {
                float a = R.Range(-(float)Math.PI - 0.15f, 0.15f), d = R.Range(0f, 8f), sp = R.Range(50f, 190f);
                _ps.Spawn(PxKind.Fire, (float)Math.Cos(a) * d, y + (float)Math.Sin(a) * d,
                    (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp * 0.8f - 40f, R.Range(0.55f, 1.05f), 0u,
                    R.Range(5f, 10f), 0f, R.Chance(0.5f) ? PxFlag.Smokes | PxFlag.Big : PxFlag.None);
            }
            for (int i = 0; i < 12; i++)
                _ps.Spawn(PxKind.Fire, R.Range(-6f, 6f), y - R.Range(0f, 10f), R.Range(-14f, 14f), -R.Range(170f, 300f),
                    R.Range(0.7f, 1.15f), 0u, R.Range(6f, 10f), R.Range(0f, 0.12f),
                    R.Chance(0.7f) ? PxFlag.Smokes | PxFlag.Big : PxFlag.None);
            for (int i = 0; i < 12; i++)
            {
                float a = R.Range(-(float)Math.PI, 0f), d = R.Range(4f, 16f);
                _ps.Spawn(PxKind.Smoke, (float)Math.Cos(a) * d, y + (float)Math.Sin(a) * d,
                    (float)Math.Cos(a) * 30f, -R.Range(30f, 90f), R.Range(1.6f, 2.6f), _soot, R.Range(8f, 13f),
                    R.Range(0.1f, 0.4f), PxFlag.Big);
            }
            for (int i = 0; i < 90; i++)
            {
                float a = R.Range(0f, PxMath.TAU), sp = R.Range(160f, 400f);
                _ps.Spawn(PxKind.Spark, 0f, y, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 70f, R.Range(0.2f, 0.6f));
            }
            for (int i = 0; i < 40; i++)
            {
                float a = R.Range(0f, PxMath.TAU), sp = R.Range(30f, 140f);
                _ps.Spawn(PxKind.Ember, (float)Math.Cos(a) * 8f, y + (float)Math.Sin(a) * 8f,
                    (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 70f, R.Range(1.2f, 2.6f), F[3]);
            }
            for (int i = 0; i < 14; i++)
            {
                float a = -(float)Math.PI / 2f + R.Range(-1.2f, 1.2f), sp = R.Range(120f, 300f);
                _ps.Spawn(PxKind.Brand, R.Range(-4f, 4f), y, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, R.Range(0.8f, 1.4f));
            }
            for (int i = 0; i < 9; i++)
            {
                float side = i % 2 != 0 ? 1f : -1f, a = -(float)Math.PI / 2f + side * R.Range(0.25f, 1.15f), sp = R.Range(170f, 330f);
                _staves.Add(new PxBit
                {
                    Kind = PxBitKind.Chunk, X = side * R.Range(2f, 6f), Y = -R.Range(4f, BH - 4f),
                    VX = (float)Math.Cos(a) * sp, VY = (float)Math.Sin(a) * sp, G = 1f, Drag = 0.5f, Bounce = 0.35f,
                    Life = R.Range(3f, 3.8f), A = R.Range(0f, PxMath.TAU), VA = R.Range(-16f, 16f),
                    S = R.Range(9f, 13f), Heat = R.Range(0.4f, 0.9f)
                });
            }
            _lid = new Lid
            {
                On = true, X = 0f, Y = -BH, Vx = R.Range(-40f, 40f), Vy = -R.Range(430f, 480f),
                A = 0f, Va = R.Sign() * R.Range(10f, 14f)
            };
            for (int i = 0; i < 7; i++)
            {
                float x = R.Range(-34f, 34f);
                _pools.Add(new[] { x, R.Range(5f, 10f) });
                _blazes.Add(x, -0.25f, R.Range(2.2f, 3f), R.Range(0.8f, 1.3f));
            }
            for (int i = 0; i < 12; i++)
            {
                float s = R.Sign();
                _ps.Spawn(PxKind.Smoke, s * R.Range(0f, 10f), -R.Range(1f, 4f), s * R.Range(80f, 220f),
                    -R.Range(2f, 12f), R.Range(1.1f, 1.8f), _dust, R.Range(6f, 9f), R.Range(0f, 0.05f), PxFlag.Big);
            }
            for (int i = 0; i < 60; i++)
            {
                float u = R.Range(-1f, 1f), a = -(float)Math.PI / 2f + u * 0.7f;
                float sp = R.Range(120f, 330f) * (1f - 0.4f * Math.Abs(u));
                _ps.Spawn(PxKind.Grit, u * 6f, -1f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                    R.Range(1.1f, 1.9f), R.Pick(GritCols), R.Chance(0.4f) ? 2f : 1f);
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            var R = _r;
            if (!_blown)
            {
                float k = _t / BlowAt;
                if (R.Chance((6f + 30f * k * k) * dt))
                {
                    float s = R.Sign();
                    _ps.Spawn(PxKind.Fire, s * R.Range(4f, 7f), -BH + 1f, s * R.Range(20f, 60f), -R.Range(20f, 60f),
                        R.Range(0.15f, 0.3f), 0u, R.Range(1.5f, 3f));
                    _ps.Spawn(PxKind.Spark, s * 6f, -BH + 1f, s * R.Range(40f, 140f), -R.Range(20f, 120f), R.Range(0.1f, 0.25f));
                }
                if (R.Chance(10f * dt))
                    _ps.Spawn(PxKind.Smoke, R.Range(-5f, 5f), -BH, R.Range(-8f, 8f), -R.Range(15f, 35f), R.Range(0.8f, 1.3f),
                        0u, R.Range(2.5f, 4f));
                if (_t >= BlowAt) Detonate();
            }
            if (_lid.On && !_lid.Rest)
            {
                _lid.Vy += 950f * dt;
                _lid.Vx -= _lid.Vx * 0.4f * dt;
                _lid.X += _lid.Vx * dt;
                _lid.Y += _lid.Vy * dt;
                _lid.A += _lid.Va * dt;
                if (_lid.Y >= -1f && _lid.Vy > 0f)
                {
                    for (int i = 0; i < 6; i++)
                        _ps.Spawn(PxKind.Spark, _lid.X, -1f, R.Range(-90f, 90f), -R.Range(40f, 140f), R.Range(0.1f, 0.25f));
                    for (int i = 0; i < 5; i++)
                        _ps.Spawn(PxKind.Dust, _lid.X + R.Range(-4f, 4f), -0.5f, R.Sign() * R.Range(15f, 60f),
                            -R.Range(4f, 18f), R.Range(0.35f, 0.7f), _dust, R.Range(1.8f, 3f));
                    _lid.Y = -1f;
                    if (_lid.Vy > 160f) { _lid.Vy *= -0.3f; _lid.Vx *= 0.5f; _lid.Va *= 0.5f; }
                    else { _lid.Rest = true; _lid.A = (float)Math.PI / 2f; }
                }
            }
            _staves.Update(dt);
            for (int i = _staves.List.Count - 1; i >= 0; i--)
            {
                var b = _staves.List[i];
                if (b.X < _x0 + 8f || b.X > _x1 - 8f) _staves.List.RemoveAt(i);
                else if (b.Heat > 0f) b.Heat = Math.Max(0f, b.Heat - dt * 0.35f);
            }
            _blazes.Update(dt);
            _ps.Update(dt);
            PxExplosionLib.Cull(_ps, _x0, _y0, _x1, _y1);
            PxExplosionLib.FadeEdges(_ps, _x0, _x1, 24f, _y1);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            if (_blown)
            {
                float u = _t - BlowAt, minOut = 1f - PxMath.Smooth(Duration - BlowAt - 1f, Duration - BlowAt - 0.2f, u);
                PxExplosionLib.Scorch(p, _hr, u, 30f, 2.2f, minOut, 3f);
                float left = 1f - PxMath.Smooth(1.6f, 3.4f, u);
                if (left > 0f)
                    foreach (var q in _pools)
                        for (int x = (int)Math.Floor(-q[1] * left); x <= (int)Math.Ceiling(q[1] * left); x++)
                        {
                            float e = Math.Abs(x) / (q[1] * left + 0.01f);
                            p.Dot(q[0] + x, 1f, PxMath.Rand((int)Math.Floor(q[0] + x), (int)Math.Floor(_t * 12f)) < 0.25f ? F[4] : _oil,
                                minOut * (e < 0.8f ? 1f : 0.6f));
                            if (e < 0.6f) p.Dot(q[0] + x, 2f, _oil, minOut * 0.8f);
                        }
                float k = u / 0.45f;
                if (k < 1f)
                    PxExplosionLib.Band(p, 0f, 0.5f, 100f * PxMath.OutCubic(k), 0.16f, Math.Max(1f, 4.5f * (1f - k)),
                        1.15f - k, new[] { PxColor.Hex("#4a3f69"), PxColor.Hex("#6e6390"), F[3], F[6] }, g => Math.Sin(g) < 0f);
            }
            PxExplosionLib.DrawPs(p, _ps, "back", _fr);
            _blazes.DrawBack(p);
        }

        public void Draw(PxPainter p)
        {
            if (!_blown)
            {
                float k = _t / BlowAt, jx = (float)Math.Sin(_t * 70f) * k * k * 1.4f, jy = Math.Abs((float)Math.Sin(_t * 53f)) * k * k * 0.8f;
                DrawBarrel(p, jx, -jy, k);
                p.Glow(0f, -BH, 10f + 8f * k, F[4], 0.25f + 0.35f * k * k * (0.6f + 0.4f * (float)Math.Sin(_t * 40f)));
            }
            else
            {
                float u = _t - BlowAt, k = u / 0.45f;
                if (k < 1f)
                    PxExplosionLib.Band(p, 0f, 0.5f, 100f * PxMath.OutCubic(k), 0.16f, Math.Max(1f, 4.5f * (1f - k)),
                        1.15f - k, new[] { PxColor.Hex("#4a3f69"), PxColor.Hex("#6e6390"), F[3], F[6] }, g => Math.Sin(g) >= 0f);
            }
            PxExplosionLib.DrawPs(p, _ps, "front", _fr);
            foreach (var b in _staves.List) DrawStave(p, b);
            if (_lid.On) DrawLid(p, _lid, Math.Min(1f, (Duration - _t) / 0.4f));
            if (_blown)
            {
                float u = _t - BlowAt;
                if (u < 0.08f)
                {
                    float k2 = 1f - u / 0.08f, r = 18f * (0.85f + 0.15f * k2), y = -BH * 0.5f;
                    p.Circle(0f, y, r + 1.4f, F[2]);
                    p.Circle(0f, y, r, k2 > 0.45f ? F[6] : F[5]);
                    p.Circle(0f, y, r * 0.6f, k2 > 0.45f ? PxColor.White : F[6]);
                }
                if (u < 0.22f) PxSim.Flare(p, 0f, -BH * 0.5f, 54f * (float)Math.Pow(1f - u / 0.22f, 1.4), 1f - u / 0.22f, F);
                PxExplosionLib.Pool(p, 0f, 1f, 90f, 14f, F[3],
                    0.5f * Math.Max(0f, 1f - u / 0.7f) + 0.22f * (1f - PxMath.Smooth(1.6f, 3.4f, u)));
            }
            _lights.Draw(p);
        }

        private static void DrawBarrel(PxPainter p, float x, float y, float k)
        {
            int bulge = (int)Math.Round(k * k * 2f);
            p.Shade(x - BW - 1f, y - BH - 3f, x + BW + 1f, y + 0.5f, (px, py, o) =>
            {
                float dx = (px - x) / BW, v = (y - py) / BH;
                if (Math.Abs(dx) > 1.1f || v < 0f || v > 1.05f) return;
                bool edge = Math.Abs(dx) > 0.92f || v > 0.97f || v < 0.04f;
                if (edge) { o.C = PxExplosionLib.OutLine; return; }
                bool rib = Math.Abs(v - 0.33f) < 0.035f || Math.Abs(v - 0.67f) < 0.035f;
                bool ribLit = Math.Abs(v - 0.31f) < 0.03f || Math.Abs(v - 0.65f) < 0.03f;
                bool band = v > 0.44f && v < 0.56f;
                float lit = -dx;
                int i = lit > 0.55f ? 5 : lit > 0.15f ? 4 : lit > -0.35f ? 3 : lit > -0.75f ? 2 : 1;
                if (band) { o.C = lit > 0.3f ? PxColor.Hex("#e8d8b0") : lit > -0.4f ? PxColor.Hex("#b8a888") : PxColor.Hex("#6e6050"); return; }
                if (rib) i = Math.Max(1, i - 2);
                else if (ribLit) i = Math.Min(5, i + 1);
                o.C = Barrel[i];
            });
            p.Ellipse(x, y - BH - bulge * 0.5f, BW - 0.5f, 2.2f + bulge * 0.4f,
                (d, a) => d > 0.7f ? ((float)Math.Sin(a) < 0f ? Barrel[4] : Barrel[2]) : Barrel[1]);
        }

        private void DrawStave(PxPainter p, PxBit b)
        {
            float fade = Math.Min(1f, b.Life / 0.5f), ca = (float)Math.Cos(b.A), sa = (float)Math.Sin(b.A), L = b.S;
            bool face = Math.Cos(b.A * 1.7f) > 0f;
            for (float d = -L / 2f; d <= L / 2f; d += 0.5f)
            {
                float q = 2f * d / L, bow = (1f - q * q) * 1.2f;
                float x = b.X + ca * d - sa * bow, y = b.Y + sa * d + ca * bow;
                bool hot = b.Heat > 0.3f && Math.Abs(d) > L / 2f - 1f;
                p.Dot(x + sa, y - ca, PxExplosionLib.OutLine, fade);
                p.Dot(x, y, hot ? _fr[b.Heat > 0.6f ? 3 : 5] : face ? Barrel[4] : Barrel[1], fade);
                p.Dot(x - sa, y + ca, face ? Barrel[2] : PxExplosionLib.OutLine, fade);
            }
            if (b.Heat > 0.3f) p.Glow(b.X, b.Y, 6f, _fr[4], 0.25f * b.Heat * fade);
        }

        private static void DrawLid(PxPainter p, Lid lid, float a)
        {
            float w = Math.Max(0.8f, Math.Abs((float)Math.Cos(lid.A)) * 7.5f);
            float h = Math.Max(1.2f, Math.Abs((float)Math.Sin(lid.A)) * 7.5f);
            float rx = lid.Rest ? 7.5f : w, ry = lid.Rest ? 1.6f : h;
            float oy = lid.Rest ? 0.5f : 0f;
            p.Ellipse(lid.X, lid.Y - oy, rx + 0.8f, ry + 0.8f, PxExplosionLib.OutLine, a);
            p.Ellipse(lid.X, lid.Y - oy, rx, ry,
                (d, an) => d > 0.65f ? ((float)Math.Sin(an) < 0f ? Barrel[4] : Barrel[2]) : Barrel[3], a);
        }
    }
}
