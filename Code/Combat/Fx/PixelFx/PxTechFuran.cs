using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 复燃·Rekindle（px-tech-furan）：燃笔画符/刻痕弹出/白焰爆开/碎烬下坠几何、
    /// 粒子数与速度、帧结构、时长逐字复用 <see cref="PxHexSigil"/>，只把紫焰板换成火色、烟灰换暖灰。无自绘图元逻辑。
    /// 火笔在目标前虚画，刻痕逐个弹出压成火记，记心白焰爆开、碎烬下坠，记号贴目标明灭等待下次命中。
    /// 168×128、原点 (84,112)、时长 4.2s 一次性、地面背景。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxTechFuran : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-furan", "复燃·Rekindle",
            168, 128, 84, 112, 4.2f, 30, "ground");

        private const float CY = -50f;
        private const float RO = 28f, RI = 22f, RC = 6f;
        private const float GLYPH = 1.62f, FLARE = 2.6f, BREAK = 2.74f;

        private sealed class SigilPt { public float X, Y, T; }
        private sealed class Glyph
        {
            public float X, Y, T;
            public List<int[]> Segs = new List<int[]>();
            public bool Popped;
        }
        private sealed class LightQ { public float X, Y, R, K, Life, Max; }

        private readonly uint[] _C;
        private readonly PxMath.Rng _r;
        private readonly List<SigilPt> _pts;
        private readonly float _end;
        private readonly List<Glyph> _glyphs;

        private readonly PxParticles _ps;
        private readonly PxParticles _embers;
        private readonly PxShadowLib.Puffs _puffs;
        private readonly PxBits _bits;
        private readonly List<LightQ> _lights = new List<LightQ>();

        private float _t;
        private int _pi;
        private bool _flared, _broke;

        public PxTechFuran(uint[] palette = null)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#3A1008"), PxColor.Hex("#8F2B10"), PxColor.Hex("#C83E12"),
                PxColor.Hex("#FF7A2A"), PxColor.Hex("#FFB05A"), PxColor.Hex("#FFE8C0"),
                PxColor.Hex("#ffe26b"), PxColor.Hex("#FFFFFF")
            };
            _C = PxColor.Fit(pal, 8);
            _r = new PxMath.Rng(7);
            _pts = new List<SigilPt>();
            _glyphs = BuildGlyphs(7);
            _end = BuildStrokes(7);

            _ps = new PxParticles(7, null, new[] { PxColor.White, _C[7], _C[6], _C[5] });
            _embers = new PxParticles(7, null, new[] { _C[7], _C[6], _C[5], _C[4] });
            _puffs = new PxShadowLib.Puffs(_r,
                new[] { "#ffffff", "#f2e8d8", "#d8b890", "#c87a3a", "#8F2B10", "#5A1608", "#2E0D06", "#1A0A06", "#0D0604" },
                new[] { "#" + HexMix(_C[3], _C[2], 0.5f), "#" + HexMix(_C[2], _C[1], 0.5f) },
                "#" + HexMix(_C[4], _C[2], 0.5f),
                new[] { "#" + Hex(_C[6]), "#" + Hex(_C[5]), "#" + Hex(_C[4]) }, null);
            _bits = new PxBits(null);
        }

        private static string Hex(uint c)
        {
            return (c & 255).ToString("x2") + ((c >> 8) & 255).ToString("x2") + ((c >> 16) & 255).ToString("x2");
        }

        private static string HexMix(uint a, uint b, float t) { return Hex(PxColor.Mix(a, b, t)); }

        private static List<float[]> Circle(float r, float a0)
        {
            int n = (int)Math.Ceiling(r * PxMath.TAU);
            var o = new List<float[]>();
            for (int i = 0; i <= n; i++)
            {
                float a = a0 + (i / (float)n) * PxMath.TAU;
                o.Add(new[] { (float)Math.Cos(a) * r, CY + (float)Math.Sin(a) * r });
            }
            return o;
        }

        private float BuildStrokes(int seed)
        {
            var paths = new List<List<float[]>>
            {
                Circle(RO, -(float)Math.PI / 2)
            };
            var star = new List<float[]>();
            for (int i = 0; i <= 7; i++)
            {
                float a = -(float)Math.PI / 2 + ((i * 3) % 7) * (PxMath.TAU / 7);
                star.Add(new[] { (float)Math.Cos(a) * RI, CY + (float)Math.Sin(a) * RI });
            }
            paths.Add(star);
            paths.Add(Circle(RI, -(float)Math.PI / 2));
            paths.Add(Circle(RC, (float)Math.PI / 2));
            paths.Add(new List<float[]>
            {
                new[] { 0, CY - 3.5f }, new[] { 2, CY }, new[] { 0, CY + 3.5f }, new[] { -2, CY }, new[] { 0, CY - 3.5f }
            });

            float[] speeds = { 420, 700, 550, 380, 300 };
            float t = 0.12f;
            for (int k = 0; k < paths.Count; k++)
            {
                var path = paths[k];
                for (int i = 1; i < path.Count; i++)
                {
                    float x0 = path[i - 1][0], y0 = path[i - 1][1];
                    float x1 = path[i][0], y1 = path[i][1];
                    float L = (float)Math.Sqrt((x1 - x0) * (x1 - x0) + (y1 - y0) * (y1 - y0));
                    for (float d = 0; d < L; d += 0.5f)
                        _pts.Add(new SigilPt { X = x0 + (x1 - x0) * d / L, Y = y0 + (y1 - y0) * d / L, T = t + d / speeds[k] });
                    t += L / speeds[k];
                }
                t += 0.04f;
            }
            return t;
        }

        private static List<Glyph> BuildGlyphs(int seed)
        {
            var g = new List<Glyph>();
            for (int i = 0; i < 7; i++)
            {
                var r = PxArt.RngOf(seed, i, 31);
                var segs = new List<int[]> { new[] { 1, 0, 1, 2 } };
                int branches = 2 + (r.Next() < 0.5f ? 1 : 0);
                for (int k = 0; k < branches; k++)
                {
                    int ax = r.Int(0, 2), ay = r.Int(0, 2);
                    int bx = Math.Max(0, Math.Min(2, ax + r.Int(-1, 1)));
                    int by = Math.Max(0, Math.Min(2, ay + r.Int(-1, 1)));
                    if (ax != bx || ay != by) segs.Add(new[] { ax, ay, bx, by });
                }
                float ang = -(float)Math.PI / 2 + (i * PxMath.TAU) / 7 + (float)Math.PI / 7;
                float rr = (RO + RI) / 2;
                g.Add(new Glyph
                {
                    X = (float)Math.Cos(ang) * rr, Y = CY + (float)Math.Sin(ang) * rr,
                    T = GLYPH + i * 0.07f, Segs = segs
                });
            }
            return g;
        }

        private SigilPt Pen()
        {
            return _pts[Math.Min(_pts.Count - 1, _pi)];
        }

        public void Update(float dt)
        {
            _t += dt;
            while (_pi < _pts.Count - 1 && _pts[_pi + 1].T <= _t) _pi++;
            if (_t > 0.12f && _t < _end)
            {
                var q = Pen();
                if (_r.Chance(dt * 70f)) _ps.Spawn(PxKind.Spark, q.X, q.Y, _r.Range(-70f, 70f), _r.Range(-100f, 20f), _r.Range(0.12f, 0.35f));
                if (_r.Chance(dt * 10f)) _embers.Spawn(PxKind.Ember, q.X, q.Y, _r.Range(-12f, 12f), _r.Range(5f, 25f), _r.Range(0.5f, 0.9f));
            }
            if (_t > 0.2f && _t < FLARE - 0.05f && _r.Chance(dt * (8f + 14f * PxMath.Smooth(0.2f, FLARE, _t))))
            {
                float a = _r.Range(0f, PxMath.TAU), D0 = _r.Range(40f, 60f), T = _r.Range(0.22f, 0.32f);
                float v = (D0 * 3f) / ((float)Math.Exp(3f * T) - 1f);
                _ps.Spawn(PxKind.Streak, (float)Math.Cos(a) * D0, CY + (float)Math.Sin(a) * D0,
                    -(float)Math.Cos(a) * v, -(float)Math.Sin(a) * v, T, _r.Chance(0.5f) ? _C[7] : _C[6]);
            }
            foreach (var g in _glyphs)
            {
                if (g.Popped || _t < g.T) continue;
                g.Popped = true;
                _lights.Add(new LightQ { X = g.X, Y = g.Y, R = 14f, K = 0.7f, Life = 0.2f, Max = 0.2f });
                for (int i = 0; i < 4; i++)
                    _ps.Spawn(PxKind.Spark, g.X, g.Y, _r.Range(-60f, 60f), _r.Range(-70f, 20f), _r.Range(0.1f, 0.25f));
            }
            if (_t >= FLARE && !_flared)
            {
                _flared = true;
                _lights.Add(new LightQ { X = 0, Y = CY, R = 96f, K = 1.4f, Life = 0.45f, Max = 0.45f });
                _lights.Add(new LightQ { X = 0, Y = CY, R = 44f, K = 1f, Life = 0.14f, Max = 0.14f });
                for (int i = 0; i < 24; i++)
                {
                    float a = _r.Range(0f, PxMath.TAU), sp = _r.Range(60f, 130f);
                    _ps.Spawn(PxKind.Spark, (float)Math.Cos(a) * 13f, CY + (float)Math.Sin(a) * 13f,
                        (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 30f, _r.Range(0.2f, 0.45f));
                }
            }
            if (_t >= BREAK && !_broke)
            {
                _broke = true;
                for (int i = 0; i < _pts.Count - 1; i += 7)
                {
                    var q = _pts[i]; var n = _pts[i + 1];
                    float a = (float)Math.Atan2(n.Y - q.Y, n.X - q.X);
                    _bits.Add(new PxBit
                    {
                        Kind = PxBitKind.Shard, X = q.X, Y = q.Y,
                        VX = _r.Range(-8f, 8f), VY = _r.Range(-12f, 6f),
                        G = _r.Range(0.22f, 0.45f), Drag = 0.6f, Bounce = 0.25f,
                        Life = _r.Range(0.8f, 1.2f), A = a, VA = _r.Range(-3f, 3f),
                        S = _r.Range(2.5f, 3.5f), Col = _r.Pick(new[] { _C[7], _C[6], _C[6], _C[5] })
                    });
                    if (i % 27 == 0)
                        _embers.Spawn(PxKind.Ember, q.X, q.Y, _r.Range(-10f, 10f), -_r.Range(10f, 40f), _r.Range(0.6f, 1.1f));
                }
                foreach (var g in _glyphs)
                    _puffs.Spawn(PxShadowLib.PuffKind.Soot, g.X, g.Y, _r.Range(-6f, 6f), -_r.Range(8f, 18f), _r.Range(0.7f, 1.1f), _r.Range(3f, 5f));
                for (int i = 0; i < 8; i++)
                    _puffs.Spawn(PxShadowLib.PuffKind.Soot, _r.Range(-20f, 20f), CY + _r.Range(-20f, 20f),
                        _r.Range(-8f, 8f), -_r.Range(6f, 16f), _r.Range(0.8f, 1.2f), _r.Range(3f, 6f), _r.Range(0f, 0.15f));
            }
            for (int i = _lights.Count - 1; i >= 0; i--)
                if ((_lights[i].Life -= dt) <= 0f) _lights.RemoveAt(i);
            _bits.Update(dt);
            _ps.Update(dt);
            _embers.Update(dt);
            _puffs.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            _puffs.Draw(p, PxShadowLib.PuffKind.Soot, new PxShadowLib.PuffLight { X = 0, Y = CY, K = _broke ? 0.3f : 0f, Reach = 50f });
            float k = _t < BREAK ? PxMath.Smooth(0.1f, 0.6f, _t) : 1f - PxMath.Smooth(BREAK, BREAK + 0.6f, _t);
            if (k > 0f) p.Glow(0, CY, 52f, _C[4], 0.3f * k);
        }

        public void Draw(PxPainter p)
        {
            if (!_broke)
            {
                float hold = _t > _end ? 0.5f + 0.5f * (float)Math.Sin((_t - _end) * 9f) : 0f;
                bool white = _t >= FLARE;
                foreach (var q in _pts)
                {
                    if (q.T > _t) break;
                    float age = _t - q.T;
                    p.Px(q.X, q.Y, white ? PxColor.White : age < 0.05f ? PxColor.White : age < 0.15f ? _C[7]
                        : age < 0.35f ? _C[6] : hold > 0.75f ? _C[6] : _C[5]);
                }
                if (white)
                    foreach (var q in _pts)
                        if (((int)(q.X * 2f) | 0) % 3 == 0) p.Light(q.X, q.Y, _C[6], 0.5f);
                foreach (var g in _glyphs)
                {
                    if (_t < g.T) continue;
                    float age = _t - g.T;
                    uint col = white || age < 0.06f ? PxColor.White : age < 0.2f ? _C[7] : hold > 0.75f ? _C[7] : _C[6];
                    foreach (var s in g.Segs)
                        p.Line(g.X - 2f + s[0] * 2f, g.Y - 2f + s[1] * 2f, g.X - 2f + s[2] * 2f, g.Y - 2f + s[3] * 2f, col);
                    if (age < 0.18f)
                        PxShadowLib.RingFast(p, g.X, g.Y, 2f + 4f * (age / 0.18f), 1f, age < 0.09f ? _C[7] : _C[5]);
                    p.Glow(g.X, g.Y, 6f, _C[5], 0.25f);
                }
                if (_t > 0.12f && _t < _end + 0.05f)
                {
                    var q = Pen();
                    PxSim.Sparkle(p, q.X, q.Y, 3f + (float)Math.Sin(_t * 60f), _C[7], _C[6], 0.6f);
                    p.Glow(q.X, q.Y, 16f, _C[6], 0.55f);
                }
            }
            float fu = (_t - FLARE) / 0.35f, bu = (_t - FLARE) / 0.22f;
            if (bu > 0f && bu < 1f) PxSim.Sparkle(p, 0, CY, 18f * (1f - bu), _C[7], _C[5], 0.9f * (1f - bu));
            if (fu > 0f && fu < 1f)
                PxShadowLib.RingFast(p, 0, CY, RO + 3f + 12f * PxMath.OutCubic(fu), Math.Max(1f, 3f * (1f - fu)),
                    fu < 0.4f ? PxColor.White : fu < 0.7f ? _C[6] : _C[4]);
            _bits.Draw(p);
            _puffs.Draw(p, PxShadowLib.PuffKind.Flame);
            _ps.Draw(p);
            _embers.Draw(p);
            foreach (var l in _lights)
            {
                float q = l.Max <= 0f ? 0f : l.Life / l.Max;
                p.Glow(l.X, l.Y, l.R * (0.6f + 0.4f * q), l.K > 1f ? _C[5] : _C[6], l.K * q * q);
            }
        }
    }
}
