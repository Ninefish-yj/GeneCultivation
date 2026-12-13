using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 大爆炸（上游 src/fx/explosions/big-explosion.js 的移植）：三拍连环——地面白穹、翻滚的火球
    /// 升成蘑菇云烟柱、沉重碎石与落地续燃；360×300、原点 (180, 262)、时长 7.2s。
    /// 火团→烟、火星、余烬、烧块、砂砾、碎石、焦痕的配方改编自 Sprite Fusion 的开源爆炸（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxBigExplosion : IPxEffect
    {
        public const int FrameW = 360;
        public const int FrameH = 300;
        public const int FrameOx = 180;
        public const int FrameOy = 262;
        public const float Duration = 7.2f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("big-explosion", "大爆炸",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private static readonly uint[] Palette =
        {
            PxColor.Hex("#4a1712"), PxColor.Hex("#c9281f"), PxColor.Hex("#f2561d"), PxColor.Hex("#ff8a2a"),
            PxColor.Hex("#ffc23d"), PxColor.Hex("#ffe26b"), PxColor.Hex("#fff3a6"), PxColor.Hex("#ffffff")
        };

        private static readonly uint[] SmokeRamp =
        {
            PxColor.Hex("#83777f"), PxColor.Hex("#6e6470"), PxColor.Hex("#575060"),
            PxColor.Hex("#3f3947"), PxColor.Hex("#29242f")
        };

        private struct Beat
        {
            public float T, X, Y, Rad, Power;
            public bool Main;
        }

        private static readonly Beat[] Blasts =
        {
            new Beat { T = 0f, X = 0f, Y = -9f, Rad = 30f, Power = 1.45f, Main = true },
            new Beat { T = 0.13f, X = -17f, Y = -30f, Rad = 17f, Power = 0.9f },
            new Beat { T = 0.25f, X = 15f, Y = -46f, Rad = 15f, Power = 0.8f }
        };

        private struct Flash { public float X, Y, R, Life, Max; }
        private struct Ring { public float X, Y, R0, R1, Life, Max, Thick; public uint C; }

        private readonly uint[] _f = Palette;
        private readonly uint[] _fr;
        private readonly uint[] _hr;
        private readonly PxStone _st = PxStone.From(PxColor.Hex("#4a3f69"));
        private readonly PxMath.Rng _r = new PxMath.Rng(11);
        private readonly PxParticles _ps;
        private readonly PxBlazes _blazes;
        private readonly PxBits _rocks;
        private readonly PxLights _lights = new PxLights();
        private readonly List<Flash> _flashes = new List<Flash>();
        private readonly List<Ring> _rings = new List<Ring>();
        private readonly PxPlume _plume;
        private readonly PxColumn _column;
        private readonly Dictionary<PxBit, List<float[]>> _trails = new Dictionary<PxBit, List<float[]>>();
        private readonly uint _warm;
        private readonly float _x0, _x1, _y0, _y1;
        private float _t;
        private int _next;

        public PxBigExplosion()
        {
            _fr = PxExplosionLib.FireRamp(_f);
            _hr = PxExplosionLib.HeatRamp(_fr);
            _warm = PxColor.Mix(_f[3], _f[6], 0.45f);
            _x0 = -FrameOx + 3f; _x1 = FrameW - FrameOx - 3f;
            _y0 = -FrameOy + 3f; _y1 = FrameH - FrameOy - 3f;
            _ps = new PxParticles(11, x => 0f, new[] { _f[6], _f[5], _f[3], _f[2] }, 0u,
                (x, y) => _blazes.Add(x, y - 0.25f, _r.Range(3f, 4.4f), _r.Range(0.7f, 1.25f)));
            _blazes = new PxBlazes(_ps);
            _rocks = new PxBits(x => 0f);
            _plume = new PxPlume(_r, new PxPlumeOpts
            {
                X = 0f, Y = -34f, Rise = 118f, Tau = 1.25f, Drift = 4f, Tube = 9f, TubeEnd = 21f,
                Ring = 2f, RingEnd = 19f, Grow = 1.0f, N = 42, SizeMin = 6f, SizeMax = 11f, Swell = 0.9f,
                Spin = 2.6f, SpinTau = 1.7f, Heat = 1.2f, Cool = 0.42f, Under = 0.5f, Tilt = 0.22f,
                Squash = 0.72f, Fade0 = 4.4f, Fade1 = 6.4f, Spread = 22f
            });
            _column = new PxColumn(_r, new PxColumnOpts
            {
                W = 5f, Foot = 18f, Speed = 85f, SizeMin = 7f, SizeMax = 11f, N = 28, Sway = 2.5f
            });
        }

        private float Top()
        {
            var s = _plume.Shape();
            return s.Y + s.Tube * 0.45f;
        }

        private void Blast(Beat b)
        {
            var R = _r;
            float rad = b.Rad, pow = b.Power;
            if (!b.Main) _flashes.Add(new Flash { X = b.X, Y = b.Y, R = rad * 1.05f, Life = 0.06f, Max = 0.06f });
            if (!b.Main)
            {
                _rings.Add(new Ring { X = b.X, Y = b.Y, R0 = rad * 0.45f, R1 = rad * 2.7f, Life = 0.36f, Max = 0.36f, Thick = 3f, C = _f[5] });
                _rings.Add(new Ring { X = b.X, Y = b.Y, R0 = rad * 0.3f, R1 = rad * 1.6f, Life = 0.24f, Max = 0.24f, Thick = 1.8f, C = _f[3] });
            }
            _lights.Add(b.X, b.Main ? b.Y - 24f : b.Y, b.Main ? 72f : rad * 3.4f, _warm, 0.6f * pow, 0.8f);
            _lights.Add(b.X, b.Main ? b.Y - 12f : b.Y, b.Main ? 44f : rad * 1.6f, PxColor.White, 0.6f, 0.1f);
            float down = b.Main ? 0.25f : (float)Math.PI;
            for (int i = 0; i < 5; i++)
                _ps.Spawn(PxKind.Fire, b.X + R.Range(-2.5f, 2.5f), b.Y + R.Range(-2.5f, 2.5f), R.Range(-20f, 20f),
                    R.Range(-40f, -10f), R.Range(0.18f, 0.3f), 0u, R.Range(rad * 0.4f, rad * 0.55f));
            for (int i = 0; i < Math.Round(26 * pow); i++)
            {
                float a = b.Main ? R.Range(-(float)Math.PI - down, down) : R.Range(0f, PxMath.TAU);
                float d = R.Range(0f, rad * 0.55f), sp = R.Range(40f, 200f) * pow;
                _ps.Spawn(PxKind.Fire, b.X + (float)Math.Cos(a) * d, b.Y + (float)Math.Sin(a) * d,
                    (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp * 0.8f - 40f, R.Range(0.55f, 1.15f), 0u,
                    R.Range(rad * 0.22f, rad * 0.46f), 0f, R.Chance(0.45f) ? PxFlag.Smokes | PxFlag.Big : PxFlag.None);
            }
            for (int i = 0; i < 5; i++)
            {
                float a = R.Range(-(float)Math.PI, 0f), d = R.Range(rad * 0.1f, rad * 0.5f);
                _ps.Spawn(PxKind.Smoke, b.X + (float)Math.Cos(a) * d, b.Y + (float)Math.Sin(a) * d,
                    (float)Math.Cos(a) * 30f, (float)Math.Sin(a) * 20f - 30f, R.Range(0.9f, 1.5f),
                    PxColor.Hex("#221d26"), R.Range(rad * 0.15f, rad * 0.26f), R.Range(0.06f, 0.2f), PxFlag.Big);
            }
            for (int i = 0; i < Math.Round(8 * pow); i++)
            {
                float a = R.Range(-(float)Math.PI, 0f), d = R.Range(0f, rad * 0.7f), sp = R.Range(15f, 90f);
                _ps.Spawn(PxKind.Smoke, b.X + (float)Math.Cos(a) * d, b.Y + (float)Math.Sin(a) * d,
                    (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp * 0.6f - 35f, R.Range(1.8f, 2.8f), 0u,
                    R.Range(rad * 0.26f, rad * 0.4f), R.Range(0.12f, 0.45f), PxFlag.Big);
            }
            for (int i = 0; i < Math.Round(80 * pow); i++)
            {
                float a = R.Range(0f, PxMath.TAU), sp = R.Range(170f, b.Main ? 470f : 380f);
                _ps.Spawn(PxKind.Spark, b.X, b.Y, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 70f, R.Range(0.2f, 0.65f));
            }
            for (int i = 0; i < Math.Round(30 * pow); i++)
            {
                float a = R.Range(0f, PxMath.TAU), sp = R.Range(30f, 150f);
                _ps.Spawn(PxKind.Ember, b.X + (float)Math.Cos(a) * rad * 0.4f, b.Y + (float)Math.Sin(a) * rad * 0.4f,
                    (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 75f, R.Range(1.4f, 3f), _f[3]);
            }
            if (!b.Main) return;
            for (int i = 0; i < 14; i++)
            {
                float a = -(float)Math.PI / 2f + R.Range(-1.3f, 1.3f), sp = R.Range(160f, 340f);
                _ps.Spawn(PxKind.Brand, b.X, b.Y, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, R.Range(0.8f, 1.5f));
            }
            for (int i = 0; i < 18; i++)
            {
                float s = R.Sign();
                _ps.Spawn(PxKind.Smoke, s * R.Range(0f, 30f * 0.6f), -R.Range(1f, 6f), s * R.Range(3f, 9f) * 30f,
                    -R.Range(2f, 15f), R.Range(1.3f, 2.2f), _st.Dust, R.Range(8f, 12f), R.Range(0f, 0.06f), PxFlag.Big);
            }
            for (int i = 0; i < Math.Round(1.6f * 12f); i++)
                _ps.Spawn(PxKind.Smoke, R.Range(-0.3f, 0.3f) * 30f, -R.Range(2f, 30f * 0.6f), R.Range(-15f, 15f),
                    -R.Range(60f, 190f) * 1.6f * 0.6f, R.Range(1.6f, 2.6f), _st.Dust, R.Range(8f, 12f),
                    R.Range(0f, 0.15f), PxFlag.Big);
            for (int i = 0; i < Math.Round(1.6f * 30f * 4f); i++)
            {
                float u = R.Range(-1f, 1f), a = -(float)Math.PI / 2f + u * 0.55f;
                float sp = R.Range(5f, 15f) * 30f * (1f - 0.45f * Math.Abs(u));
                _ps.Spawn(PxKind.Grit, u * 0.25f * 30f, -1f, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                    R.Range(1.4f, 2.4f), R.Pick(new[] { _st.Light, _st.Body, _st.Body, _st.Shade }), R.Chance(0.45f) ? 2f : 1f);
            }
            for (int i = 0; i < 26; i++)
            {
                bool big = i < 10, hot = R.Chance(0.45f);
                float sx = R.Sign();
                var bit = new PxBit
                {
                    Kind = PxBitKind.Chunk, X = R.Range(-0.4f, 0.4f) * 30f, Y = -4f,
                    VX = sx * R.Range(30f, big ? 120f : 150f),
                    VY = -R.Range(big ? 280f : 320f, big ? 480f : 560f),
                    G = 1f, Drag = 0.3f, Bounce = 0.3f, Life = R.Range(3.6f, 5f),
                    A = R.Range(0f, PxMath.TAU), VA = R.Range(-14f, 14f),
                    S = big ? R.Range(2.6f, 3.8f) : R.Range(1.2f, 2.4f),
                    Heat = hot ? R.Range(0.6f, 1f) : 0f
                };
                _rocks.Add(bit);
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            while (_next < Blasts.Length && _t >= Blasts[_next].T) Blast(Blasts[_next++]);
            if (_t > 0.08f) _plume.Update(dt);
            var S = _plume.Shape();
            float k = 1f - PxMath.Smooth(2.2f, 3.1f, _t);
            if (_t > 0.2f && _t < 3.1f)
            {
                if (_r.Chance(8f * k * dt))
                    _ps.Spawn(PxKind.Smoke, _r.Range(-10f, 10f), -_r.Range(1f, 6f), _r.Range(-8f, 8f),
                        -_r.Range(40f, 80f), _r.Range(1.5f, 2.3f), _st.Dust, _r.Range(5f, 8f), 0f, PxFlag.Big);
                if (_t < 1.5f && _r.Chance(16f * dt))
                    _ps.Spawn(PxKind.Fire, _r.Range(-6f, 6f), -_r.Range(4f, 14f), _r.Range(-10f, 10f),
                        -_r.Range(90f, 150f), _r.Range(0.5f, 0.8f), 0u, _r.Range(4f, 7.5f), 0f,
                        _r.Chance(0.5f) ? PxFlag.Smokes | PxFlag.Big : PxFlag.None);
                if (_t > 0.45f && _r.Chance(12f * k * dt))
                {
                    float s = _r.Sign();
                    _ps.Spawn(PxKind.Smoke, s * _r.Range(40f, 120f), -_r.Range(1f, 4f), -s * _r.Range(10f, 30f),
                        -_r.Range(0f, 5f), _r.Range(1.3f, 1.9f), _st.Dust, _r.Range(3.5f, 5.5f), 0f, PxFlag.Big);
                }
            }
            if (_t > 0.3f && _t < 3f && _r.Chance(10f * _plume.Hot() * dt))
            {
                float a = _r.Range(0f, PxMath.TAU);
                _ps.Spawn(PxKind.Ember, S.X + (float)Math.Cos(a) * (S.Ring + S.Tube),
                    S.Y + (float)Math.Sin(a) * S.Tube * 0.5f, (float)Math.Cos(a) * _r.Range(40f, 90f),
                    -_r.Range(10f, 60f), _r.Range(1.2f, 2.4f), _f[3]);
            }
            if (_t > 1.4f && _t < 4.6f && _r.Chance(7f * dt))
                _ps.Spawn(PxKind.Flake, S.X + _r.Range(-1f, 1f) * (S.Ring + S.Tube), S.Y + S.Tube * 0.6f,
                    _r.Range(-6f, 6f), _r.Range(0f, 10f), _r.Range(2f, 3f),
                    _r.Pick(new[] { SmokeRamp[1], SmokeRamp[2], _f[2] }), _r.Range(0.6f, 1.2f));
            _column.Update(dt, Top(), _t > 0.22f && _t < 2.5f ? 1f : 0f);
            PxExplosionLib.Draft(_ps, dt, 0f, S.Y + S.Tube * 0.4f, 9f + 7f * Math.Min(1f, _t), 170f, 0f, 130f, 12f, 130f,
                1f - PxMath.Smooth(2.5f, 3.8f, _t));
            for (int i = _flashes.Count - 1; i >= 0; i--)
            {
                var f = _flashes[i];
                f.Life -= dt;
                if (f.Life <= 0f) _flashes.RemoveAt(i);
                else _flashes[i] = f;
            }
            for (int i = _rings.Count - 1; i >= 0; i--)
            {
                var r = _rings[i];
                r.Life -= dt;
                if (r.Life <= 0f) _rings.RemoveAt(i);
                else _rings[i] = r;
            }
            foreach (var b in _rocks.List) b.PrevVy = b.VY;
            _rocks.Update(dt);
            for (int i = _rocks.List.Count - 1; i >= 0; i--)
            {
                var b = _rocks.List[i];
                if (b.X < _x0 + 4f || b.X > _x1 - 4f) { _rocks.List.RemoveAt(i); _trails.Remove(b); continue; }
                if (b.Heat > 0f)
                {
                    b.Heat = Math.Max(0f, b.Heat - dt * 0.3f);
                    if (!b.Rest && b.Heat > 0.25f)
                    {
                        if (!_trails.TryGetValue(b, out var pts)) _trails[b] = pts = new List<float[]>();
                        pts.Add(new[] { b.X, b.Y, _t });
                        if (_r.Chance(14f * dt))
                            _ps.Spawn(PxKind.Fire, b.X, b.Y, b.VX * 0.1f, b.VY * 0.1f - 8f, _r.Range(0.16f, 0.3f),
                                0u, _r.Range(1.2f, 2.2f));
                    }
                    else if (b.Rest && _r.Chance(3f * b.Heat * dt))
                        _ps.Spawn(PxKind.Smoke, b.X, b.Y - 1f, _r.Range(-3f, 3f), -_r.Range(5f, 12f),
                            _r.Range(0.8f, 1.4f), 0u, _r.Range(1.6f, 2.6f));
                }
                bool landed = (b.PrevVy > 0f && b.VY <= 0f) || (b.Rest && !_dusted.Contains(b));
                if (landed && b.PrevVy > 60f)
                {
                    for (int j = 0; j < 2 + Math.Round(b.S); j++)
                        _ps.Spawn(PxKind.Dust, b.X + _r.Range(-1.5f, 1.5f), -0.5f, _r.Sign() * _r.Range(10f, 50f),
                            -_r.Range(2f, 20f), _r.Range(0.3f, 0.7f), _st.Dust, _r.Range(1.3f, 1f + b.S));
                    if (b.Heat > 0.5f && !_dusted.Contains(b)) _blazes.Add(b.X, -0.25f, _r.Range(1.2f, 2.2f), 0.45f);
                }
                if (b.Rest) _dusted.Add(b);
                if (_trails.TryGetValue(b, out var tp))
                    while (tp.Count > 0 && _t - tp[0][2] > 0.45f) tp.RemoveAt(0);
            }
            _blazes.Update(dt);
            _ps.Update(dt);
            PxExplosionLib.Cull(_ps, _x0, _y0, _x1, _y1);
            _lights.Update(dt);
        }

        private readonly HashSet<PxBit> _dusted = new HashSet<PxBit>();

        public void DrawBack(PxPainter p)
        {
            PxExplosionLib.Scorch(p, _hr, _t, 52f, 3.4f, 1f - PxMath.Smooth(Duration - 1.6f, Duration - 0.3f, _t));
            float k = _t / 0.6f;
            if (k < 1f)
                PxExplosionLib.Band(p, 0f, 0.5f, 132f * PxMath.OutCubic(k), 0.16f, Math.Max(1f, 6f * (1f - k)),
                    1.15f - k, new[] { _st.Body, _st.Light, _f[3], _f[6] }, g => Math.Sin(g) < 0f);
            PxExplosionLib.DrawPs(p, _ps, "back", _fr);
            _column.Draw(p, Top(), _fr, SmokeRamp, 1f - _t / 1.4f, _plume.Hot());
            _plume.Draw(p, _fr, SmokeRamp);
            _blazes.DrawBack(p);
        }

        public void Draw(PxPainter p)
        {
            float k = _t / 0.6f;
            if (k < 1f)
                PxExplosionLib.Band(p, 0f, 0.5f, 132f * PxMath.OutCubic(k), 0.16f, Math.Max(1f, 6f * (1f - k)),
                    1.15f - k, new[] { _st.Body, _st.Light, _f[3], _f[6] }, g => Math.Sin(g) >= 0f);
            if (_t < 0.04f)
            {
                PxExplosionLib.Dome(p, _f, 0f, 44f, 1f);
                p.Glow(0f, -30f, 68f, PxColor.White, 0.6f);
            }
            else if (_t < 0.11f)
                PxExplosionLib.Dome(p, _f, 0f, 38f - (_t - 0.04f) * 120f, 1f - (_t - 0.04f) / 0.07f);
            foreach (var b in _rocks.List)
            {
                if (_trails.TryGetValue(b, out var pts) && pts.Count > 0)
                    PxExplosionLib.Trail(p, pts, _t, _fr, SmokeRamp, 0.45f, 0.6f + b.S * 0.3f, b.Heat);
                PxExplosionLib.Rock(p, b, _st, _fr);
            }
            PxExplosionLib.DrawPs(p, _ps, "front", _fr);
            if (_t < 0.24f) PxSim.Flare(p, 0f, -14f, 70f * (float)Math.Pow(1f - _t / 0.24f, 1.4), 1f - _t / 0.24f, _f);
            if (_t < 0.5f)
            {
                float u = _t / 0.5f, r = 34f + 80f * PxMath.OutCubic(u);
                PxExplosionLib.Ring(p, 0f, 0f, r, Math.Max(1f, 3f * (1f - u) + 0.5f),
                    u < 0.3f ? _f[6] : u < 0.6f ? _f[5] : _f[3], 1f,
                    ang => Math.Sin(ang) > 0f ? 0f : Math.Min(1f, (1f - u) * 1.6f));
                PxExplosionLib.GlowDome(p, 0f, 0f, r, 6f, _f[4], 0.35f * (1f - u));
            }
            foreach (var f in _flashes)
            {
                float k2 = f.Life / f.Max, r = f.R * (0.8f + 0.2f * k2);
                p.Circle(f.X, f.Y, r + 1.2f, _f[2]);
                p.Circle(f.X, f.Y, r, k2 > 0.45f ? _f[6] : _f[5]);
                p.Circle(f.X, f.Y, r * 0.6f, k2 > 0.45f ? PxColor.White : _f[6]);
            }
            foreach (var r in _rings)
            {
                float k2 = r.Life / r.Max, e = 1f - (float)Math.Pow(k2, 3.0);
                PxExplosionLib.Ring(p, r.X, r.Y, r.R0 + (r.R1 - r.R0) * e, Math.Max(1f, r.Thick * k2 + 0.4f), r.C,
                    Math.Min(1f, k2 * 1.6f));
            }
            float hot = _plume.Hot(), flash = Math.Max(0f, 1f - _t / 0.9f);
            PxExplosionLib.Pool(p, 0f, 1f, 150f, 22f, _f[3], 0.24f * hot + 0.5f * flash * flash);
            _lights.Draw(p);
        }
    }
}
