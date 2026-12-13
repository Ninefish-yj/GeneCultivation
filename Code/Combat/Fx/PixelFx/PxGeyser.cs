using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 间歇泉（上游 water/geyser.js 的移植）：水洼翻涌冒泡渐急，爆起白色水柱与翻涌冠盖，
    /// 雨珠与蒸汽回落，水势塌落、嘶嘶散尽。184×168、原点 (92,146)、时长 5s 一次性。
    /// 纯特效版本：无角色锚定层。柱体（白芯分层、流丝、纵光）与落地环改编自 Sprite Fusion 开源圣光
    /// （MIT，© 2026 Hugo Duprez）。移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxGeyser : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("geyser", "间歇泉",
            184, 168, 92, 146, 5f, 30, "ground");

        private const float SY = 0.22f, G = 820f, ERUPT = 1.15f, FALL = 2.6f, GONE = 3.3f;
        private static readonly float[][] Spurts =
        {
            new[] { 0.46f, 7f }, new[] { 0.72f, 12f }, new[] { 0.92f, 9f }, new[] { 1.04f, 15f },
            new[] { GONE + 0.15f, 15f }, new[] { GONE + 0.55f, 8f }
        };

        private readonly uint[] _c;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private readonly PxWaterLib.Ripples _rings;
        private readonly PxWaterLib.Drops _drops;
        private readonly PxWaterLib.Mist _mist;
        private readonly List<Pop> _pops = new List<Pop>();
        private readonly List<Plink> _plinks = new List<Plink>();
        private readonly HashSet<string> _done = new HashSet<string>();
        private readonly float _hmax;
        private readonly float _v0;
        private readonly int _seed;
        private float _t;

        private sealed class Pop { public float X, Y, Age, R; }
        private sealed class Plink { public float X, Y, S, Age; }

        public PxGeyser() : this(null, 100f, 4) { }

        public PxGeyser(uint[] palette, float height, int seed)
        {
            _c = PxColor.Fit(palette ?? PxWaterLib.WaterRamp(), 8);
            _seed = seed;
            _r = new PxMath.Rng(seed);
            uint[] sparks = { PxColor.Hex("#fff3a6"), PxColor.Hex("#ffe26b"), PxColor.Hex("#ff8a2a"), PxColor.Hex("#f2561d") };
            _ps = new PxParticles(seed, null, sparks);
            _lights = new PxLights();
            _rings = new PxWaterLib.Ripples { Sy = SY };
            _mist = new PxWaterLib.Mist();
            _drops = new PxWaterLib.Drops { Sy = SY, G = G };
            _drops.OnLand = OnLand;
            _hmax = height;
            _v0 = (float)Math.Sqrt(2f * G * _hmax);
        }

        private float PoolR(float tt) =>
            (12f + 7f * PxMath.Smooth(0f, 1f, tt) + 15f * PxMath.OutCubic(PxMath.Clamp((tt - ERUPT) / 1.2f)))
            * (1f - 0.25f * PxMath.Smooth(GONE, 4.6f, tt));

        private float PoolK(float tt) => PxMath.Smooth(0f, 0.2f, tt) * (1f - PxMath.Smooth(4.0f, 4.85f, tt));

        private float Top(float tt)
        {
            if (tt < ERUPT || tt > GONE) return 0f;
            return _hmax * PxMath.OutCubic(PxMath.Clamp((tt - ERUPT) / 0.3f))
                * (0.93f + 0.07f * PxMath.Noise(tt * 2.2f, _seed))
                * (1f - PxMath.InQuad(PxMath.Clamp((tt - FALL) / (GONE - FALL))));
        }

        private float Head(float tt) =>
            PxMath.Smooth(ERUPT + 0.08f, ERUPT + 0.3f, tt) * (1f - PxMath.Smooth(FALL + 0.1f, FALL + 0.45f, tt));

        private float Spurt(float tt)
        {
            float h = 0f;
            foreach (var s0 in Spurts) h = Math.Max(h, s0[1] * (float)Math.Sin(Math.PI * PxMath.Clamp((tt - s0[0]) / 0.2f)));
            return h;
        }

        private bool Once(string key, float at)
        {
            if (!_done.Contains(key) && _t >= at) { _done.Add(key); return true; }
            return false;
        }

        private bool Emit(float rate, float dt) => _r.Chance(Math.Min(1f, rate * dt));

        private void OnLand(PxWaterLib.Drop d)
        {
            bool inPool = Math.Sqrt(d.X * d.X + d.Z * d.Z) < PoolR(_t);
            _rings.Add(d.X, d.Z, 0.6f, (inPool ? 2.5f : 1.5f) + d.S * 1.6f, 0.32f + d.S * 0.1f,
                n: 1, k: inPool ? 0.95f : 0.7f, hot: 0.05f);
            _plinks.Add(new Plink { X = d.X, Y = d.Z * SY, S = d.S, Age = 0f });
            if (d.S > 1 && !d.Small)
                for (int i = 0; i < 2; i++)
                {
                    float a = _r.Range(0f, (float)Math.PI * 2f), v = _r.Range(8f, 28f);
                    _drops.Add(new PxWaterLib.Drop
                    {
                        X = d.X, Z = d.Z, H = 0.5f, VX = (float)Math.Cos(a) * v, VZ = (float)Math.Sin(a) * v,
                        VH = _r.Range(45f, 95f), S = 1, Small = true, Life = 1f
                    });
                }
        }

        private void Column(PxPainter p, float H, float thin)
        {
            if (H < 1f) return;
            float Tau(float h) => (_v0 - (float)Math.Sqrt(Math.Max(0f, _v0 * _v0 - 2f * G * Math.Min(h, _hmax * 0.96f)))) / G;
            p.Shade(-22f, -H - 2f, 22f, 0f, (x, y, o) =>
            {
                float h = -y, v = h / H;
                float sway = PxMath.Noise(_t * 1.6f + h * 0.025f, _seed + 5) * 2.5f * v;
                float rag = PxMath.Noise2(h * 0.2f - _t * 11f, x < sway ? 3f : 7f, _seed + 6) * (0.5f + 1.8f * v);
                float w = (3.6f + 7.5f * (float)Math.Pow(v, 1.8f)) * thin + rag;
                float q = (x - sway) / Math.Max(1f, w), aq = Math.Abs(q);
                if (aq > 1f) return;
                int X = (int)Math.Floor(x);
                float streak = PxMath.Noise2(X * 1.618f + 0.3f, (Tau(h) - _t) * 14f, _seed);
                float body = PxMath.Noise2((float)Math.Floor((x + 40f) / 2f) * 2.3f, (Tau(h) - _t) * 5f, _seed + 1);
                int lvl = aq < 0.42f ? 0 : aq < 0.7f ? 1 : aq < 0.9f ? 2 : 3;
                if (q > 0.38f) lvl++;
                if (streak > 0.28f) lvl--;
                if (body < -0.4f) lvl++;
                uint[] ramp = { PxColor.White, _c[6], _c[5], _c[4], _c[3] };
                o.C = ramp[(int)PxMath.Clamp(lvl, 0, 4)];
            });
            p.GlowLine(0, 0, 0, -H, 16f + 8f * thin, _c[5], 0.12f * thin);
        }

        private void FoamHead(PxPainter p, float H, float k, bool back)
        {
            if (k <= 0.01f || H < 4f) return;
            if (back)
            {
                for (int i = 0; i < 16; i++)
                {
                    float side = i % 2 != 0 ? 1f : -1f;
                    float x0 = side * (5f + 9f * PxMath.Rand(i, _seed + 20)) * k;
                    float len = (14f + 26f * PxMath.Rand(i, _seed + 21)) * k;
                    float speed = 70f + 50f * PxMath.Rand(i, _seed + 22);
                    for (int j = 0; j < 3; j++)
                    {
                        float f = (_t * speed / len + j / 3f + PxMath.Rand(i, _seed + 23)) % 1f;
                        float y0 = -H + 2f + f * len, x = x0 + side * f * f * 6f;
                        float L = 1f + 4f * f * (1f - f) * 2f;
                        if (f < 0.85f) p.Line(x, y0, x + side * 0.6f, y0 + L, f < 0.4f ? _c[6] : f < 0.7f ? _c[5] : _c[4]);
                    }
                }
            }
            uint[] backC = { _c[0], _c[1], _c[2], _c[3], _c[3], _c[4], _c[5], _c[5] };
            for (int i = 0; i < 12; i++)
            {
                float a = (i / 12f) * (float)Math.PI * 2f + _t * (i % 2 != 0 ? 1.3f : -1.1f);
                float z = (float)Math.Sin(a);
                if (z < 0 != back) continue;
                float rho = (3f + 7f * PxMath.Rand(i, _seed)) * k;
                float x = (float)Math.Cos(a) * rho * 1.25f + PxMath.Noise(_t * 3f + i, _seed + 8) * 2.5f;
                float y = -H + z * rho * 0.45f + (rho / 10f) * 4f - 4f * (1f - rho / (10f * k))
                    + PxMath.Noise(_t * 3f + i + 50f, _seed + 9) * 2.5f;
                float r = (2f + 2.6f * PxMath.Rand(i, _seed + 2) + 0.7f * (float)Math.Sin(_t * 7f + i)) * k;
                if (back) PxWaterLib.Billow(p, x, y, r, backC);
                else
                {
                    p.Circle(x + r * 0.15f, y + r * 0.25f, r, _c[4]);
                    p.Circle(x, y, r * 0.82f, rho > 6f * k ? _c[5] : _c[6]);
                    p.Circle(x - r * 0.25f, y - r * 0.3f, r * 0.5f, PxColor.White);
                }
            }
            if (!back) p.Glow(0, -H - 2, 38f, _c[5], 0.34f * k);
        }

        public void Update(float dt)
        {
            _t += dt;
            float H = Top(_t), hk = Head(_t), k = _t / ERUPT;

            if (_t < ERUPT && Emit(1.5f + 9f * k * k, dt))
            {
                float a = _r.Range(0f, (float)Math.PI * 2f), r = _r.Range(0f, 7f);
                float x = (float)Math.Cos(a) * r, z = (float)Math.Sin(a) * r;
                _pops.Add(new Pop { X = x, Y = z * SY - _r.Range(1f, 3f), Age = 0f, R = _r.Range(1f, 2f) });
                _rings.Add(x, z, 1f, _r.Range(5f, 9f), 0.55f, n: 1, k: 0.85f);
                for (int i = 0; i < _r.Int(1, 3); i++)
                    _drops.Add(new PxWaterLib.Drop
                    {
                        X = x, Z = z, H = 2f, VX = _r.Range(-25f, 25f), VZ = _r.Range(-15f, 15f),
                        VH = _r.Range(50f, 120f), S = 1, Small = true, Life = 1f
                    });
            }
            if (_t < ERUPT && Emit(3f + 7f * k, dt))
                _mist.Add(_r.Range(-8f, 8f), -_r.Range(1f, 5f), _r.Range(-10f, 10f), -_r.Range(6f, 18f), 2f,
                    _r.Range(5f, 9f), _r.Range(0.9f, 1.5f), _c[6], 0.22f);

            foreach (var s0 in Spurts)
                if (Once("spurt" + s0[0], s0[0] + 0.08f))
                    for (int i = 0; i < 3 + (int)Math.Round(s0[1] / 4f); i++)
                    {
                        float a = _r.Range(0f, (float)Math.PI * 2f), v = _r.Range(10f, 40f);
                        _drops.Add(new PxWaterLib.Drop
                        {
                            X = 0, Z = 0, H = s0[1] * 0.8f, VX = (float)Math.Cos(a) * v, VZ = (float)Math.Sin(a) * v,
                            VH = _r.Range(20f, 90f), S = _r.Chance(0.3f) ? 2 : 1
                        });
                    }

            if (Once("erupt", ERUPT))
            {
                _lights.Add(0, -26, 64f, _c[5], 0.85f, 0.6f);
                _lights.Add(0, -4, 28f, PxColor.White, 0.75f, 0.1f);
                _rings.Add(0, 0, 6f, 40f, 1.2f, n: 2, gap: 3f, k: 1.2f, hot: 0.12f, glint: 1f);
                for (int i = 0; i < 44; i++)
                {
                    float a = _r.Range(0f, (float)Math.PI * 2f), v = _r.Range(30f, 120f);
                    _drops.Add(new PxWaterLib.Drop
                    {
                        X = (float)Math.Cos(a) * 3f, Z = (float)Math.Sin(a) * 3f, H = _r.Range(2f, 10f),
                        VX = (float)Math.Cos(a) * v, VZ = (float)Math.Sin(a) * v, VH = _r.Range(180f, 400f),
                        S = _r.Chance(0.15f) ? 3 : _r.Chance(0.35f) ? 2 : 1, Delay = _r.Range(0f, 0.12f)
                    });
                }
                for (int i = 0; i < 12; i++)
                {
                    float s = i % 2 != 0 ? 1f : -1f;
                    _mist.Add(s * _r.Range(3f, 9f), -_r.Range(1f, 6f), s * _r.Range(30f, 80f), -_r.Range(4f, 18f), 3f,
                        _r.Range(9f, 14f), _r.Range(1.2f, 1.9f), _r.Chance(0.5f) ? _c[6] : PxColor.White, 0.3f, _r.Range(0f, 0.15f));
                }
                for (int i = 0; i < 14; i++)
                    _ps.Spawn(PxKind.Star, _r.Range(-16f, 16f), -_r.Range(8f, 80f), _r.Range(-10f, 10f), -6f,
                        _r.Range(0.3f, 0.7f), _r.Chance(0.5f) ? PxColor.White : _c[6], _r.Range(1f, 2.6f), _r.Range(0.05f, 0.5f));
            }

            if (hk > 0f)
            {
                if (Emit(60f * hk, dt))
                {
                    float a = _r.Range(0f, (float)Math.PI * 2f), v = _r.Range(10f, 60f);
                    _drops.Add(new PxWaterLib.Drop
                    {
                        X = _r.Range(-9f, 9f), Z = _r.Range(-4f, 4f), H = H + _r.Range(-8f, 3f),
                        VX = (float)Math.Cos(a) * v, VZ = (float)Math.Sin(a) * v, VH = _r.Range(-40f, 60f),
                        S = _r.Chance(0.08f) ? 3 : _r.Chance(0.3f) ? 2 : 1
                    });
                }
                if (Emit(9f * hk, dt))
                    _mist.Add(_r.Range(-8f, 8f), -H + _r.Range(-6f, 2f), _r.Range(-34f, 34f), -_r.Range(14f, 34f), 3f,
                        _r.Range(8f, 13f), _r.Range(0.9f, 1.4f), _r.Chance(0.6f) ? _c[6] : PxColor.White, 0.2f);
                if (Emit(5f * hk, dt))
                    _mist.Add(_r.Sign() * _r.Range(3f, 9f), -_r.Range(1f, 6f), _r.Sign() * _r.Range(20f, 50f), -_r.Range(2f, 10f), 3f,
                        _r.Range(8f, 12f), _r.Range(1f, 1.6f), _c[6], 0.22f);
                if (Emit(40f * hk, dt))
                {
                    float s = _r.Sign(), hh = _r.Range(8f, H * 0.95f);
                    _ps.Spawn(PxKind.Flake, s * (3f + 6f * (float)Math.Pow(hh / H, 1.8f)), -hh, s * _r.Range(10f, 45f),
                        _r.Range(-20f, 10f), _r.Range(0.6f, 1.2f), _r.Chance(0.5f) ? PxColor.White : _c[6], _r.Range(0.6f, 1.3f));
                }
                if (Emit(4f * hk, dt))
                    _rings.Add(_r.Range(-2f, 2f), _r.Range(-2f, 2f), 4f, PoolR(_t) * _r.Range(0.7f, 1f), 0.9f, n: 1, k: 0.8f);
                if (Emit(7f * hk, dt))
                    _ps.Spawn(PxKind.Star, _r.Range(-14f, 14f), -_r.Range(10f, H + 8f), _r.Range(-6f, 6f), -4f,
                        _r.Range(0.25f, 0.55f), _r.Chance(0.4f) ? PxColor.White : _c[6], _r.Range(0.8f, 2.2f));
            }

            if (Once("collapse", FALL + 0.12f))
            {
                for (int i = 0; i < 40; i++)
                {
                    float a = _r.Range(0f, (float)Math.PI * 2f), v = _r.Range(15f, 80f);
                    _drops.Add(new PxWaterLib.Drop
                    {
                        X = _r.Range(-6f, 6f), Z = _r.Range(-3f, 3f), H = Top(_t) + _r.Range(-8f, 4f),
                        VX = (float)Math.Cos(a) * v, VZ = (float)Math.Sin(a) * v, VH = _r.Range(-40f, 60f),
                        S = _r.Chance(0.12f) ? 3 : _r.Chance(0.35f) ? 2 : 1, Delay = _r.Range(0f, 0.25f)
                    });
                }
                for (int i = 0; i < 6; i++)
                    _mist.Add(_r.Range(-8f, 8f), -Top(_t) + _r.Range(-6f, 6f), _r.Range(-34f, 34f), -_r.Range(10f, 26f), 4f,
                        _r.Range(9f, 13f), _r.Range(0.8f, 1.2f), _c[6], 0.18f);
            }

            for (int i = _pops.Count - 1; i >= 0; i--) if ((_pops[i].Age += dt) > 0.12f) _pops.RemoveAt(i);
            for (int i = _plinks.Count - 1; i >= 0; i--) if ((_plinks[i].Age += dt) > 0.14f) _plinks.RemoveAt(i);
            _drops.Update(dt);
            _rings.Update(dt);
            _mist.Update(dt);
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            float pr = PoolR(_t), pk = PoolK(_t);
            if (pk > 0f)
                p.Each(-pr, -pr * SY, pr, pr * SY, (x, y, sx, sy) =>
                {
                    float d = (x / pr) * (x / pr) + (y / (pr * SY)) * (y / (pr * SY));
                    if (d > 1f) return;
                    p.BlendPx(sx, sy, d < 0.15f ? _c[2] : _c[1], 0.6f * pk * Math.Min(1f, (1f - d) * 4f));
                    if (y < 0f && d > 0.78f && d < 0.95f) p.BlendPx(sx, sy, _c[4], 0.7f * pk);
                });
            _rings.Draw(p, _c, -1);
            float u = (_t - ERUPT) / 0.4f;
            if (u > 0f && u < 1f)
                PxWaterLib.Ring(p, 0, 0.5f, 6f + 42f * PxMath.OutCubic(u), SY, 1.5f * (1f - u), _c,
                    new PxWaterLib.RingOpts { N = 3, Gap = 1.6f + 2f * u, Half = -1, Hot = u < 0.3f, Seed = 9 });
            FoamHead(p, Top(_t), Head(_t), true);
            _drops.Draw(p, _c, "back");
        }

        public void Draw(PxPainter p)
        {
            float H = Top(_t), hk = Head(_t), k = PxMath.Clamp(_t / ERUPT);
            float thin = PxMath.Smooth(ERUPT, ERUPT + 0.12f, _t) * (1f - 0.55f * PxMath.Smooth(FALL, GONE, _t));
            _rings.Draw(p, _c, 1);
            float u = (_t - ERUPT) / 0.4f;
            if (u > 0f && u < 1f)
                PxWaterLib.Ring(p, 0, 0.5f, 6f + 42f * PxMath.OutCubic(u), SY, 1.5f * (1f - u), _c,
                    new PxWaterLib.RingOpts { N = 3, Gap = 1.6f + 2f * u, Half = 1, Hot = u < 0.3f, Seed = 9 });

            float fk = PxMath.Smooth(ERUPT, ERUPT + 0.3f, _t) * (1f - PxMath.Smooth(GONE - 0.3f, 4.4f, _t));
            if (fk > 0f) PxWaterLib.Lace(p, 0, 0, 8f + 10f * fk, (8f + 10f * fk) * SY + 0.5f, fk, _c, _t, _seed);

            if (_t < ERUPT + 0.05f)
            {
                float beat = (float)Math.Pow(Math.Max(0f, (float)Math.Sin(_t * (8f + 18f * k * k))), 3);
                float rd = 4f + 3.5f * k + 1.5f * beat, hd = 1.5f + 3f * k + 3f * beat;
                p.Shade(-rd - 1f, -hd - 1f, rd + 1f, 0.5f, (x, y, o) =>
                {
                    float dx = x / rd, dy = y / hd, d = dx * dx + dy * dy;
                    if (d > 1f || y > 0.5f) return;
                    float lit = -dx * 0.7f - dy * 0.7f;
                    bool rim = d > 0.68f;
                    o.C = rim ? (lit > 0.3f ? PxColor.White : lit > -0.15f ? _c[6] : _c[4])
                        : lit > 0.55f ? _c[6] : lit > 0.12f ? _c[5] : lit > -0.3f ? _c[4] : _c[3];
                });
                p.Px(-rd * 0.35f, -hd * 0.6f, PxColor.White);
                p.Glow(0, -5, 16f + 16f * k + 8f * beat, _c[5], 0.06f + 0.12f * k + 0.12f * beat);
            }

            float sp = Spurt(_t);
            if (sp > 1f && H < 1f)
            {
                p.Shade(-2f, -sp - 1f, 2f, 0f, (x, y, o) =>
                {
                    float q = x / (1f + 0.8f * (1f + y / sp));
                    if (Math.Abs(q) > 1f) return;
                    o.C = q < -0.3f ? _c[6] : q < 0.35f ? PxColor.White : _c[5];
                });
                p.Circle(0, -sp, 1.3f, _c[6]);
                p.Px(0, -sp - 1, PxColor.White);
                p.GlowLine(0, 0, 0, -sp, 8f, _c[5], 0.3f);
            }

            Column(p, H, thin);

            if (hk > 0f || (H > 1f && _t < GONE))
                for (int i = 0; i < 7; i++)
                {
                    float a = (i / 7f) * (float)Math.PI * 2f + _t * 2.1f;
                    float r = 4f + 2f * (float)Math.Sin(_t * 5f + i * 1.7f);
                    float x = (float)Math.Cos(a) * r * 1.3f, y = (float)Math.Sin(a) * r * SY - 2f;
                    PxWaterLib.Billow(p, x, y, (1.6f + 1.2f * PxMath.Rand(i, _seed + 4)) * Math.Max(hk, thin * 0.6f), _c);
                }

            FoamHead(p, H, hk, false);

            foreach (var q in _pops)
            {
                float g = q.Age / 0.12f;
                foreach (var off in new[] { (1f, 0f), (-1f, 0f), (0.7f, -0.7f), (-0.7f, -0.7f), (0f, -1f) })
                    p.Dot(q.X + off.Item1 * (q.R + 3f * g), q.Y + off.Item2 * (q.R + 3f * g), _c[6], 1f - g);
            }
            foreach (var q in _plinks)
            {
                float g = q.Age / 0.14f;
                if (g < 0.5f) p.Px(q.X, q.Y, PxColor.White);
                if (q.S > 1f) p.Line(q.X, q.Y - 1, q.X, q.Y - 1f - 3f * (1f - g), g < 0.4f ? PxColor.White : _c[6]);
                p.Glow(q.X, q.Y, 4f, _c[5], 0.25f * (1f - g));
            }

            _drops.Draw(p, _c, "front");

            float f = (_t - ERUPT) / 0.07f;
            if (f >= 0f && f < 1f)
            {
                p.Circle(0, -4, 7f * (1f - f * 0.4f), PxColor.White);
                p.Ellipse(0, 0, 12f, 2.6f, d => d < 0.6f ? PxColor.White : _c[6]);
            }

            _ps.Draw(p);
            _mist.Draw(p, _c[5]);
            _lights.Draw(p);

            if (H > 1f) p.GlowLine(0, 0, 0, -H, 26f, _c[4], 0.2f * thin);
            p.Glow(0, -2, 46f, _c[4], 0.24f * Math.Max(hk, 0.3f * k * (_t < ERUPT ? 1f : 0f)));
            p.Glow(0, 2, 60f, _c[3], 0.12f * PoolK(_t));
        }
    }
}
