using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 鞭挞（上游 melee/whip-crack.js 的移植）：鞭梢向右滚出一个沿长度下跑的环，越转越快，
    /// 直到梢头翻折脆响：白爆、气环、火星与一团烟。192×80、原点 (30, 68)、时长 0.85s 一次性。
    /// 差异：上游依赖角色骨骼姿势与命中定格（act 层），此为无 actor 的纯特效版本。
    /// 爆星与碎弧改编自 Sprite Fusion 的开源撞击，火星改编自其斩击（MIT，Copyright 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxWhipCrack : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("whip-crack", "鞭挞",
            192, 80, 30, 68, 0.85f, 30, "ground");

        private const float ROLL0 = 0.02f;
        private const float ROLL = 0.19f;
        private const float CRACK = ROLL0 + ROLL;
        private const float RECOIL = 0.16f;

        private sealed class Sliver
        {
            public float A, R, V, Arc;
        }

        private sealed class TrailDot
        {
            public float[] P;
            public float T;
        }

        private sealed class Echo
        {
            public float Lag, A;
            public uint Col;
        }

        private readonly uint[] _c;
        private readonly PxMath.Rng _rng;
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private readonly List<PxSpike> _spikes = new List<PxSpike>();
        private readonly List<Sliver> _slivers = new List<Sliver>();
        private readonly List<TrailDot> _trail = new List<TrailDot>();
        private readonly float _len, _hx, _hy, _tipX, _tipY;
        private float _t;
        private bool _cracked;

        public PxWhipCrack() : this(null, 3) { }

        public PxWhipCrack(uint[] palette, int seed)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#2a1a10"), PxColor.Hex("#5c3a1e"), PxColor.Hex("#9c6a34"),
                PxColor.Hex("#d8a45a"), PxColor.Hex("#ffd890"), PxColor.Hex("#fff4d6"),
                PxColor.Hex("#ffffff")
            };
            _c = PxColor.Fit(pal, 7);
            _rng = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, new[]
            {
                PxColor.Hex("#fff3a6"), PxColor.Hex("#ffe26b"),
                PxColor.Hex("#ff8a2a"), PxColor.Hex("#f2561d")
            });
            _lights = new PxLights();

            _len = 76f; _hx = 11f; _hy = -21f;
            _tipX = _hx + _len; _tipY = _hy - 1f;

            var spikeAngles = new[] { 0f, 0.8f, 1.6f, 2.4f, (float)Math.PI, 3.9f, 4.7f, 5.5f };
            for (int i = 0; i < spikeAngles.Length; i++)
                _spikes.Add(new PxSpike
                {
                    A = spikeAngles[i] + _rng.Range(-0.15f, 0.15f),
                    Len = (i == 0 ? 13 : i % 2 != 0 ? 6 : 9) + _rng.Range(0f, 3f),
                    W = 1.4f + _rng.Range(0f, 0.5f)
                });
            foreach (var a in new[] { -1.2f, -0.3f, 0.5f, 1.3f })
                _slivers.Add(new Sliver
                {
                    A = a + _rng.Range(-0.2f, 0.2f),
                    R = _rng.Range(4f, 6f),
                    V = _rng.Range(80f, 120f),
                    Arc = _rng.Range(0.4f, 0.7f)
                });
        }

        private float Lam(float t)
        {
            return _len * (0.34f + 0.66f * PxMath.InQuad(PxMath.Clamp((t - ROLL0) / ROLL)));
        }

        private List<float[]> Shape(float t)
        {
            var pts = new List<float[]>();
            float l = Lam(t), r = 6.5f - 3.5f * (l / _len);
            float recoil = PxMath.Smooth(CRACK + 0.04f, CRACK + 0.04f + RECOIL, t);
            float len = _len * (1f - recoil * 0.85f);
            for (float s = 0f; s <= len; s += 1f)
            {
                float x, y;
                if (s <= l)
                {
                    x = _hx + s;
                    y = _hy - (float)Math.Sin((float)Math.PI * s / Math.Max(l, 1f)) * 2.5f * (1f - l / _len);
                }
                else if (s <= l + (float)Math.PI * r)
                {
                    float th = (s - l) / r;
                    x = _hx + l + (float)Math.Sin(th) * r;
                    y = _hy + r - (float)Math.Cos(th) * r;
                }
                else
                {
                    x = _hx + l - (s - l - (float)Math.PI * r);
                    y = _hy + 2f * r;
                }
                if (recoil > 0f) y += (float)Math.Sin((float)Math.PI * s / _len) * 6f * recoil;
                pts.Add(new[] { x, y });
            }
            return pts;
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > CRACK - 0.05f && _t < CRACK + 0.01f)
            {
                var pts = Shape(_t);
                _trail.Add(new TrailDot { P = pts[pts.Count - 1], T = _t });
            }
            for (int i = _trail.Count - 1; i >= 0; i--)
                if (_t - _trail[i].T > 0.06f) _trail.RemoveAt(i);

            if (!_cracked && _t >= CRACK)
            {
                _cracked = true;
                _lights.Add(_tipX, _tipY, 46f, _c[4], 0.6f, 0.3f);
                _lights.Add(_tipX, _tipY, 14f, PxColor.White, 0.8f, 0.07f);
                for (int i = 0; i < 16; i++)
                {
                    float a = _rng.Range(-1.3f, 1.2f), sp = _rng.Range(130f, 300f);
                    _ps.Spawn(PxKind.Spark, _tipX, _tipY, (float)Math.Cos(a) * sp,
                        (float)Math.Sin(a) * sp - 40f, _rng.Range(0.12f, 0.36f));
                }
                for (int i = 0; i < 3; i++)
                    _ps.Spawn(PxKind.Smoke, _tipX + _rng.Range(-2f, 3f), _tipY + _rng.Range(-2f, 2f),
                        _rng.Range(10f, 40f), -_rng.Range(6f, 18f), _rng.Range(0.5f, 0.8f),
                        _c[2], _rng.Range(2.5f, 4f), _rng.Range(0.02f, 0.06f));
                for (int i = 0; i < 4; i++)
                    _ps.Spawn(PxKind.Star, _tipX + _rng.Range(-8f, 10f), _tipY + _rng.Range(-8f, 8f),
                        0f, -3f, _rng.Range(0.2f, 0.4f), _rng.Chance(0.5f) ? _c[5] : PxColor.White,
                        _rng.Range(0.8f, 1.8f), _rng.Range(0.05f, 0.2f));
            }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p) { }

        public void Draw(PxPainter p)
        {
            float end = CRACK + 0.04f + RECOIL;
            if (_t < end)
            {
                float fade = 1f - PxMath.Smooth(end - 0.06f, end, _t);
                if (_t < CRACK)
                {
                    var echoes = new[]
                    {
                        new Echo { Lag = 0.03f, Col = _c[1], A = 0.5f },
                        new Echo { Lag = 0.015f, Col = _c[2], A = 0.7f }
                    };
                    foreach (var e in echoes)
                    {
                        var old = Shape(Math.Max(0f, _t - e.Lag));
                        for (int i = 1; i < old.Count; i += 2)
                            p.Dot(old[i][0], old[i][1], e.Col, e.A);
                    }
                }
                var pts = Shape(_t);
                int n = pts.Count;
                float l = Lam(_t), r = 6.5f - 3.5f * (l / _len);
                for (int i = 1; i < n; i++)
                {
                    float x0 = pts[i - 1][0], y0 = pts[i - 1][1], x1 = pts[i][0], y1 = pts[i][1];
                    float u = i / (float)n, s = i;
                    bool inLoop = _t < CRACK && s > l && s < l + (float)Math.PI * r;
                    bool lead = inLoop && Math.Abs(s - l - (float)Math.PI * r / 2f) < r * 0.9f;
                    p.Line(x0, y0, x1, y1, lead ? PxColor.White : inLoop ? _c[5] : u < 0.5f ? _c[4] : _c[3], fade);
                    if (u < 0.4f) p.Line(x0, y0 + 1f, x1, y1 + 1f, _c[2], fade);
                }
                if (_t < CRACK)
                {
                    l = Lam(_t); r = 6.5f - 3.5f * (l / _len);
                    p.Glow(_hx + l + r, _hy + r, 12f, _c[4], 0.4f);
                }
            }

            for (int i = 1; i < _trail.Count; i++)
            {
                float k = 1f - (_t - _trail[i].T) / 0.06f;
                p.Line(_trail[i - 1].P[0], _trail[i - 1].P[1], _trail[i].P[0], _trail[i].P[1],
                    k > 0.6f ? PxColor.White : _c[5], k);
            }

            float q = _t - CRACK;
            if (q >= 0f && q < 0.035f)
                PxMeleeLib.Star(p, _tipX, _tipY, _spikes, 1f, 1f, PxColor.White, _c[5], _c[6], _c[4]);
            else if (q >= 0.035f && q < 0.07f)
                PxMeleeLib.Star(p, _tipX, _tipY, _spikes, 1.3f, 0.5f, _c[6], _c[5], _c[5], _c[3]);

            if (q >= 0.02f && q < 0.2f)
            {
                float k = (q - 0.02f) / 0.18f;
                float r = 4f + 16f * PxMath.OutCubic(k), th = Math.Max(1f, 2.2f * (1f - k));
                uint col = k < 0.25f ? PxColor.White : k < 0.5f ? _c[5] : k < 0.75f ? _c[4] : _c[3];
                for (float a = 0f; a < PxMath.TAU; a += 0.6f / r)
                    for (float o = 0f; o < th; o += 0.5f)
                        p.Dot(_tipX + (float)Math.Cos(a) * (r - o),
                            _tipY + (float)Math.Sin(a) * (r - o) * 0.8f, col, 1.15f - k);
                p.Glow(_tipX, _tipY, r + 6f, _c[4], 0.25f * (1f - k));
            }
            if (q >= 0.04f && q < 0.16f)
            {
                float k = (q - 0.04f) / 0.12f;
                foreach (var s in _slivers)
                    PxMeleeLib.Sliver(p, _tipX, _tipY, s.A, s.R + s.V * (q - 0.04f),
                        s.Arc * (1f - 0.4f * k), k < 0.4f ? _c[6] : _c[5], 1f - k);
            }
            if (q >= 0f && q < 0.15f)
                p.Glow(_tipX, _tipY, 26f, _c[5], 0.7f * (float)Math.Exp(-q / 0.04f));

            _ps.Draw(p);
            _lights.Draw(p);
        }
    }
}
