using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    // 聚能（旋入残粒、加速脉动的核心、吐出的小电弧）与释放（闪光、环、残粒与星芒喷散）改编自
    // Sprite Fusion 开源能量聚能 (https://www.spritefusion.com/pixel-art-vfx/energy)，MIT License, Copyright (c) 2026 Hugo Duprez。
    // 差异：上游依赖 actor（贴近角色边缘取光、释放时闪白角色掩膜），此为无 actor 版，
    // 不读取角色轮廓、不绘制角色本体，只保留核心/电弧/粒子/光环等特效本身。

    /// <summary>
    /// 蓄能（上游 charge-up）：残粒与电弧不断卷向手中噼啪的核心，核心鼓胀、脉动加快；随后白闪炸开，
    /// 闪电四射、爆出光环并喷散火花。2.7s 单次，272×184，原点 (124,148)。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxChargeUp : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta(
            "charge-up", "蓄能", 272, 184, 124, 148, 2.7f, 30, "ground");

        private const float CX = 15f;
        private const float CY = -21f;
        private static readonly float[] Bk = { 1f, 0.7f, 0.95f, 0.5f, 0.8f, 0.35f };

        private readonly uint[] _c;
        private readonly uint[] _s;
        private readonly int _seed;
        private readonly float _rel;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxLights _lights = new PxLights();
        private readonly List<Bolt> _bolts = new List<Bolt>();
        private readonly List<Arc> _arcs = new List<Arc>();
        private readonly List<float> _beats = new List<float>();
        private bool _released;
        private float _t;
        private float _phase;

        private sealed class Bolt
        {
            public float X1, Y1, T0;
        }

        private sealed class Arc
        {
            public float X, Y, T, Seed;
        }

        public PxChargeUp(uint[] palette = null, uint[] sparks = null, float charge = 1.6f, int seed = 4)
        {
            _c = PxColor.Fit(palette ?? PxLightningLib.Volt, 8);
            _s = sparks ?? PxLightningLib.Plasma;
            _seed = seed;
            _rel = charge;
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, _s);
            for (int i = 0; i < 8; i++)
            {
                float a = (i / 8f) * PxMath.TAU + _r.Range(-0.25f, 0.25f);
                float L = _r.Range(44f, 72f);
                _bolts.Add(new Bolt
                {
                    X1 = CX + (float)Math.Cos(a) * L,
                    Y1 = Math.Min(0f, CY + (float)Math.Sin(a) * L),
                    T0 = _rel + _r.Range(0f, 0.05f)
                });
            }
        }

        private float Level() { return PxMath.Clamp(_t / _rel); }

        public void Update(float dt)
        {
            _t += dt;
            float k = Level(), e = k * k;

            if (_t < _rel)
            {
                for (float acc = (60f + 360f * e) * dt; acc > 0; acc--)
                {
                    if (acc < 1f && !_r.Chance(acc)) break;
                    float a = _r.Range(0f, PxMath.TAU);
                    float d = _r.Range(30f, 72f) * (1f - 0.35f * k);
                    float life = _r.Range(0.16f, 0.26f);
                    float sp = (d / life) * 0.95f;
                    _ps.Spawn(PxKind.Mote, CX + (float)Math.Cos(a) * d,
                        Math.Min(-2f, CY + (float)Math.Sin(a) * d),
                        -(float)Math.Cos(a) * sp - (float)Math.Sin(a) * sp * 0.4f,
                        -(float)Math.Sin(a) * sp + (float)Math.Cos(a) * sp * 0.4f, life,
                        _r.Pick(new[] { _c[7], _c[6], _c[5] }), 1f);
                }

                if (k > 0.2f && _r.Chance((2f + 16f * e) * dt))
                {
                    float a = _r.Range(0f, PxMath.TAU), d = _r.Range(20f, 40f);
                    _arcs.Add(new Arc
                    {
                        X = CX + (float)Math.Cos(a) * d,
                        Y = Math.Min(-3f, CY + (float)Math.Sin(a) * d),
                        T = _t,
                        Seed = _r.Int(0, 1000000)
                    });
                }

                _phase += (1.5f + 11f * e) * dt;
                if (_phase >= 1f) { _phase -= 1f; _beats.Add(_t); }

                if (_r.Chance(4f * e * dt))
                    _ps.Spawn(PxKind.Star, CX + _r.Range(-14f, 14f), CY + _r.Range(-14f, 10f),
                        0f, -4f, _r.Range(0.2f, 0.35f), _c[6], _r.Range(1f, 2f));
            }
            else if (!_released)
            {
                _released = true;
                _lights.Add(CX, CY, 110f, _c[4], 0.8f, 0.5f);
                _lights.Add(CX, CY, 28f, PxColor.White, 0.6f, 0.08f);
                for (int i = 0; i < 70; i++)
                {
                    float a = _r.Range(0f, PxMath.TAU);
                    float sp = _r.Range(140f, 330f) * ((float)Math.Sin(a) > 0.4f ? 0.55f : 1f);
                    PxKind kind = (float)Math.Sin(a) < -0.2f && _r.Chance(0.35f) ? PxKind.Mote : PxKind.Spark;
                    _ps.Spawn(kind, CX, CY, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                        _r.Range(0.25f, 0.55f), _r.Pick(new[] { _c[7], _c[6], _c[5] }), _r.Range(0.8f, 1.4f));
                }
                for (int i = 0; i < 10; i++)
                {
                    float a = _r.Range(0f, PxMath.TAU), sp = _r.Range(60f, 160f);
                    _ps.Spawn(PxKind.Star, CX, CY, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp,
                        _r.Range(0.4f, 0.8f), _r.Chance(0.5f) ? _c[6] : _c[5], _r.Range(1.2f, 2.4f));
                }
                for (int i = 0; i < 4; i++)
                    _ps.Spawn(PxKind.Smoke, CX + _r.Range(-5f, 5f), CY + _r.Range(-4f, 4f),
                        _r.Range(-12f, 12f), -_r.Range(8f, 18f), _r.Range(0.6f, 0.85f),
                        PxColor.Mix(PxLightningLib.Ash, _c[4], 0.3f), _r.Range(3f, 5f), _r.Range(0.05f, 0.15f));
            }

            _beats.RemoveAll(b => _t - b >= 0.22f);
            for (int i = _arcs.Count - 1; i >= 0; i--)
                if (_t - _arcs[i].T > 0.07f) _arcs.RemoveAt(i);

            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            float k = Level();
            if (_t < _rel) p.Glow(CX * 0.5f, -3f, 40f, _c[3], 0.3f * k * k);
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            float k = Level(), e = k * k;
            int f = (int)Math.Floor(_t * 30 + 1e-4);

            if (_t < _rel)
            {
                float jit = k > 0.85f ? (f % 2 == 0 ? 1f : -1f) * ((k - 0.85f) / 0.15f) : 0f;
                float x = CX + jit, y = CY;
                float pr = 0.5f + 0.5f * (float)Math.Sin(_phase * PxMath.TAU);

                // 每次脉动向内收拢的环
                foreach (var b in _beats)
                {
                    float q = (_t - b) / 0.22f;
                    float rr = 4f + 20f * (1f - PxMath.InQuad(q)) * (0.5f + k);
                    PxLightningLib.Ring(p, x, y, rr, 1f, (v, g) => q > 0.6f ? _c[6] : _c[4],
                        (v, g) => 0.4f + 0.6f * q);
                }

                // 卷向核心的电弧
                foreach (var a in _arcs)
                {
                    var bolt = PxLightningLib.Zigzag(PxLightningLib.RngOf((int)a.Seed, f),
                        a.X, a.Y, x, y, 0.35f, 0.4f);
                    PxLightningLib.Crackle(p, bolt, 0.85f, _c, 0.4f);
                }

                // 核心：鼓胀、分层、表皮跑弧
                float r = 1.2f + 6.5f * e + pr * (0.5f + 1.2f * k);
                p.Circle(x, y, r + 1.3f, _c[2]);
                p.Circle(x, y, r, _c[4]);
                p.Circle(x - r * 0.12f, y - r * 0.12f, r * 0.7f, _c[5]);
                p.Circle(x, y, r * 0.38f, PxColor.White);
                if (r > 3f)
                {
                    for (int s = 0; s < 2; s++)
                        for (float a = 0f; a < 1.3f; a += 0.12f)
                        {
                            float ang = _t * 10f + s * (float)Math.PI + a;
                            float rr = r * (0.62f + 0.1f * (float)Math.Sin(a * 3f));
                            p.Dot(x + (float)Math.Cos(ang) * rr, y + (float)Math.Sin(ang) * rr,
                                a < 0.5f ? PxColor.White : _c[6]);
                        }
                }
                if (k > 0.35f)
                {
                    var q = PxLightningLib.RngOf(_seed, 5, f);
                    float a = q.Range(0f, PxMath.TAU), l = q.Range(3f, 6f) * (0.5f + k);
                    var bolt = PxLightningLib.Zigzag(q, x + (float)Math.Cos(a) * r, y + (float)Math.Sin(a) * r,
                        x + (float)Math.Cos(a) * (r + l), y + (float)Math.Sin(a) * (r + l), 0.4f, 0.3f);
                    PxLightningLib.Crackle(p, bolt, 0.7f, _c, 0.3f);
                }
                p.Glow(x, y, 12f + 30f * k, _c[4], 0.35f + 0.45f * k);
                p.Glow(x, y, 6f + 6f * k, _c[6], 0.25f + 0.3f * k);
            }
            else
            {
                float a = _t - _rel;
                // 释放：星芒、爆开的白核心（无 actor 版不闪白角色掩膜）
                if (a < 0.22f)
                {
                    float q = a / 0.22f;
                    PxSim.Flare(p, CX, CY, 46f * (float)Math.Pow(1f - q, 1.4), 1f - q, _c);
                    if (q < 0.3f) p.Circle(CX, CY, 12f * (1f - q * 2.5f) + 1.5f, PxColor.White);
                }

                // 四射的闪电，逐记闪动
                for (int i = 0; i < _bolts.Count; i++)
                {
                    var b = _bolts[i];
                    int ba = (int)Math.Floor((_t - b.T0) * 30 + 1e-4);
                    if (_t < b.T0 || ba >= Bk.Length) continue;
                    var bolt = PxLightningLib.Zigzag(PxLightningLib.RngOf(_seed, 3, i, ba >> 1),
                        CX, CY, b.X1, b.Y1, 0.25f, 0.75f);
                    PxLightningLib.Stroke(p, bolt, Bk[ba], _c, ba == 0 ? 0.95f : 0.75f,
                        new PxStrokeOpts { Hero = ba == 0 });
                    if (b.Y1 > -1f) p.Glow(b.X1, -3f, 18f, _c[5], 0.5f * Bk[ba]);
                }

                // 爆出的环与内圈淡回环
                float qq = a / 0.45f;
                if (qq < 1f)
                {
                    float r = 8f + 80f * PxMath.OutCubic(qq);
                    PxLightningLib.Ring(p, CX, CY, r, Math.Max(1f, 3f * (1f - qq)),
                        (v, g) => qq < 0.25f ? PxColor.White : _c[5],
                        (v, g) => CY + (float)Math.Sin(g) * r > -1f ? 0f : 1.1f - qq);
                    float r2 = 6f + 56f * PxMath.OutCubic(Math.Min(1f, qq * 1.3f));
                    PxLightningLib.Ring(p, CX, CY, r2, 1f, (v, g) => _c[4],
                        (v, g) => CY + (float)Math.Sin(g) * r2 > -1f ? 0f : 0.8f - qq);
                    p.Glow(CX, CY - 6f, Math.Min(r * 0.9f, 46f), _c[3], 0.42f * (1f - qq) * (1f - qq));
                }

                // 残留在手中的最后几丝电弧
                if (a > 0.15f && a < 0.5f)
                {
                    var qq2 = PxLightningLib.RngOf(_seed, 8, f);
                    float ang = qq2.Range(0f, PxMath.TAU), l = qq2.Range(5f, 10f);
                    var bolt = PxLightningLib.Zigzag(qq2, CX, CY,
                        CX + (float)Math.Cos(ang) * l, CY + (float)Math.Sin(ang) * l, 0.45f, 0.3f);
                    PxLightningLib.Crackle(p, bolt, 0.8f * (1f - (a - 0.15f) / 0.35f) + 0.15f, _c, 0.3f);
                }
            }

            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
