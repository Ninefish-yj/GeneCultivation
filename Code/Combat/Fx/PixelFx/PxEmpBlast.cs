using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 电磁爆裂（上游 src/fx/scifi/emp-blast.js 移植）：充电光点滴答，爆开白盘，
    /// 滚动画线的泡壳鼓起，电弧爬过壳面，频闪、撕裂后短路成下坠死像素。
    /// 152×116、原点 (76,84)、3.2s、30fps、地面底、一次性。
    /// 爆炸白盘/快环/火花/短电弧画法改编自 Sprite Fusion 开源 lightning（MIT，Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxEmpBlast : IPxEffect
    {
        public const int FrameW = 152;
        public const int FrameH = 116;
        public const int FrameOx = 76;
        public const int FrameOy = 84;
        public const float Duration = 3.2f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("emp-blast", "电磁爆裂",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float POP = 0.42f, GROW = 0.32f, STROBE = 1.25f, BREAK = 1.58f;
        private const float RM = 56f;

        private sealed class Arc { public float T, Life; public List<float[]> Pts; }
        private sealed class Dead { public float X, Y, Vx, Vy, Life, Max, Ph; public int S; public uint C; }

        private readonly uint[] _C;
        private readonly uint _F;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private readonly List<Arc> _arcs = new List<Arc>();
        private readonly List<Dead> _dead = new List<Dead>();
        private readonly List<List<float[]>> _star = new List<List<float[]>>();
        private float _t;
        private bool _popped, _broke;
        private float _nextArc;
        private int _starAt = -1;

        public PxEmpBlast() : this(null, 33) { }

        public PxEmpBlast(uint[] palette = null, int seed = 33)
        {
            var pal = palette ?? new[]
            {
                PxColor.Hex("#0d0820"), PxColor.Hex("#1c1658"), PxColor.Hex("#2d2aa0"), PxColor.Hex("#3f55e8"),
                PxColor.Hex("#5a8eff"), PxColor.Hex("#9cc4ff"), PxColor.Hex("#dceaff"), PxColor.Hex("#ffffff")
            };
            _C = PxColor.Fit(pal, 8);
            _F = PxColor.Hex("#ff5ad8");
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f, new[] { PxColor.White, _C[6], _C[5], _C[4] });
            _lights = new PxLights();
        }

        private float Radius()
        {
            if (_t < POP) return 0f;
            return RM * (0.12f + 0.88f * PxMath.OutExpo(PxMath.Clamp((_t - POP) / GROW)))
                * (1f + 0.04f * PxMath.Clamp((_t - POP - GROW) / 0.8f));
        }

        private bool Off()
        {
            if (_t <= STROBE || _t >= BREAK) return false;
            float p = 0.2f + 0.5f * ((_t - STROBE) / (BREAK - STROBE));
            return PxMath.Rand(33, (int)Math.Floor(_t * 30)) < p;
        }

        private void Charge(PxPainter p)
        {
            if (_t >= POP) return;
            float k = _t / POP, r = 1f + 3.2f * k * k;
            bool tick = Math.Sin(PxMath.TAU * (2 * _t + 10 * _t * _t)) > 0;
            p.Circle(0, -7, r + 1, _C[4]);
            p.Circle(0, -7, r, tick ? PxColor.White : _C[6]);
            int f = (int)Math.Floor(_t * 30);
            var rr = new PxMath.Rng(33 * 97 + f);
            int n = 1 + (int)Math.Floor(k * 3);
            for (int i = 0; i < n; i++)
            {
                float a = rr.Range(0, PxMath.TAU), l = r + 2 + rr.Range(2, 6) * k;
                var pts = PxArc.Bolt(rr, (float)Math.Cos(a) * r, -7 + (float)Math.Sin(a) * r,
                    (float)Math.Cos(a) * l, -7 + (float)Math.Sin(a) * l, 0.4f, 2);
                PxScifiLib.StrokeArc(p, pts, _C[2], _C[5], _C[4], 0.7f, 0.5f);
            }
            p.Glow(0, -7, 8 + 16 * k, _C[4], 0.4f + 0.5f * k * (tick ? 1f : 0.6f));
        }

        private void Bubble(PxPainter p, bool near)
        {
            float r = Radius();
            if (r <= 1f || _t >= BREAK || Off()) return;
            float age = _t - POP, roll = age * 40, ry = r * 0.16f;
            int slot = (int)Math.Floor(_t * 30);
            var tears = new Dictionary<int, int>();
            int tearN = 2 + (_t > STROBE ? 4 : 0);
            for (int i = 0; i < tearN; i++)
            {
                int tx = (int)Math.Floor(-PxMath.Rand(33, slot, i) * r);
                int ty = (PxMath.Rand(33, slot, i, 1) < 0.5f ? -1 : 1) * (2 + (int)Math.Floor(PxMath.Rand(33, slot, i, 2) * 4));
                tears[tx] = ty;
            }
            for (int y = (int)Math.Floor(-r); y <= (int)Math.Ceiling(ry); y++)
            {
                int shift = tears.TryGetValue(y, out int sh) ? sh : 0;
                for (int x = (int)Math.Floor(-r); x <= (int)Math.Ceiling(r); x++)
                {
                    int sx = x - shift;
                    float d = (float)Math.Sqrt((sx + 0.5f) * (sx + 0.5f) + (y < 0 ? (y + 0.5f) * (y + 0.5f) : 0f)) / r;
                    if (d > 1f)
                    {
                        if (near && y < 0 && d < 1f + 1.4f / r && (x + y) % 2 == 0) p.Px(x, y, _F);
                        continue;
                    }
                    if (y >= 0)
                    {
                        float e = (float)Math.Sqrt(((sx + 0.5f) / r) * ((sx + 0.5f) / r) + ((y + 0.5f) / ry) * ((y + 0.5f) / ry));
                        if (e > 1f || e < 0.92f || (y > 0) != near) continue;
                        p.Px(x, y, e > 0.97f ? _C[6] : _C[4]);
                        continue;
                    }
                    if (!near) continue;
                    float rim = (float)Math.Pow(d, 6);
                    bool line = ((((y - roll) % 4) + 4) % 4) < 1;
                    bool band = ((((y - roll * 0.5f) % 22) + 22) % 22) < 4;
                    if (d > 0.965f) p.Px(x, y, shift != 0 ? PxColor.White : -y > r * 0.55f && sx < 0 ? PxColor.White : _C[6]);
                    else if (d > 0.93f) p.Px(x, y, _C[4]);
                    else if (shift != 0) p.Px(x, y, Math.Abs(sx) > r * 0.8f ? _F : (x & 1) != 0 ? _C[6] : _C[5]);
                    else p.Blend(x + 0.5f, y + 0.5f, line && band ? _C[6] : line ? _C[5] : band ? _C[4] : _C[3],
                        0.06f + 0.42f * rim + (line ? 0.14f + 0.24f * rim : 0f) + (band ? 0.16f : 0f));
                }
                if (shift != 0 && near) p.GlowLine(-r, y, r, y, 4, _C[5], 0.3f);
            }
            if (!near) return;
            for (float a = 0.15f; a < PxMath.PI - 0.1f; a += 0.35f)
                p.Glow((float)Math.Cos(a) * r, -(float)Math.Sin(a) * r, 8, _C[4], 0.12f);
            for (int i = 0; i < 3; i++)
            {
                float k = PxMath.Rand(33, slot, i, 7);
                if (k > 0.5f) continue;
                float a = PxMath.Rand(33, slot, i, 8) * PxMath.PI;
                float d = PxMath.Rand(33, slot, i, 9) * r * 0.85f;
                int bx = (int)Math.Round((float)Math.Cos(a) * d);
                int by = (int)Math.Round(-(float)Math.Sin(a) * d);
                p.Rect(bx, by, 2 + (int)Math.Floor(k * 8), 1 + (int)Math.Floor(k * 4), k < 0.2f ? PxColor.White : _C[5]);
            }
        }

        public void Update(float dt)
        {
            _t += dt;

            if (_t < POP - 0.05f && _r.Chance(0.6f))
            {
                float a = _r.Range(-PxMath.PI, 0), D = _r.Range(16, 40), T = _r.Range(0.14f, 0.22f);
                float v = (D * 3f) / ((float)Math.Exp(3 * T) - 1f);
                _ps.Spawn(PxKind.Streak, (float)Math.Cos(a) * D, -5 + (float)Math.Sin(a) * D * 0.7f,
                    -(float)Math.Cos(a) * v, -(float)Math.Sin(a) * v * 0.7f, T, _r.Chance(0.5f) ? _C[6] : _C[5]);
            }

            float sa = _t - POP;
            int sf = (int)Math.Floor(_t * 30);
            if (sa >= 0 && sa < 0.26f && sf != _starAt)
            {
                _starAt = sf;
                float len = sa < 0.05f ? PxMath.OutBack(sa / 0.05f, 2f) : 1f - (sa - 0.05f) / 0.26f;
                _star.Clear();
                for (int i = 0; i < 7; i++)
                {
                    float a = -PxMath.PI + (i / 6f) * PxMath.PI + PxMath.Rand(33, i, 3) * 0.3f - 0.15f + _r.Range(-0.1f, 0.1f);
                    float L = (20 + 16 * PxMath.Rand(33, i, 5)) * Math.Max(0.15f, len);
                    _star.Add(PxArc.Bolt(_r, 0, -7, (float)Math.Cos(a) * L, Math.Min(-1f, -7 + (float)Math.Sin(a) * L), 0.28f, 4));
                }
            }
            if (sa >= 0.26f) _star.Clear();

            if (_t >= POP && !_popped)
            {
                _popped = true;
                for (int i = 0; i < 16; i++)
                {
                    float a = _r.Range(-PxMath.PI, 0), sp = _r.Range(50, 150);
                    _ps.Spawn(PxKind.Mote, 0, -7, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, _r.Range(0.3f, 0.6f),
                        _r.Pick(new[] { PxColor.White, _C[6], _C[5] }), 0.8f);
                }
                _lights.Add(0, -20, 72, _C[4], 0.9f, 0.5f);
                _lights.Add(0, -7, 30, PxColor.White, 0.9f, 0.12f);
                for (int i = 0; i < 60; i++)
                {
                    float a = _r.Range(-PxMath.PI, 0), sp = _r.Range(90, 220);
                    _ps.Spawn(PxKind.Spark, 0, -7, (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp, _r.Range(0.2f, 0.6f));
                }
                for (int i = 0; i < 6; i++)
                    _ps.Spawn(PxKind.Smoke, _r.Range(-3, 3), -4, _r.Range(-12, 12), -_r.Range(10, 24), _r.Range(1f, 1.6f), PxColor.Hex("#3c3a52"), _r.Range(2.5f, 4), _r.Range(0.05f, 0.3f));
            }

            if (_popped && !_broke && _t >= _nextArc)
            {
                _nextArc = _t + (_t > STROBE ? _r.Range(0.02f, 0.05f) : _r.Range(0.05f, 0.11f));
                float r = Radius();
                float a0 = _r.Range(0.1f, PxMath.PI - 0.1f), a1 = a0 + _r.Sign() * _r.Range(0.25f, 0.6f);
                float rr = r * _r.Range(0.92f, 1f);
                var pts = PxArc.Bolt(_r, (float)Math.Cos(a0) * rr, -(float)Math.Sin(a0) * rr,
                    (float)Math.Cos(a1) * rr, -Math.Max(0.05f, (float)Math.Sin(a1)) * rr, 0.3f, 4);
                _arcs.Add(new Arc { T = _t, Pts = pts, Life = _r.Range(0.05f, 0.1f) });
                if (_r.Chance(0.35f))
                    _ps.Spawn(PxKind.Spark, (float)Math.Cos(a1) * rr, -Math.Max(0.05f, (float)Math.Sin(a1)) * rr,
                        _r.Range(-80, 80), _r.Range(-90, 10), _r.Range(0.15f, 0.3f));
            }

            if (_t >= BREAK && !_broke)
            {
                _broke = true;
                float r = Radius();
                _lights.Add(0, -r * 0.4f, r * 1.3f, _C[5], 0.8f, 0.3f);
                for (int i = 0; i < 70; i++)
                {
                    float a = _r.Range(0.05f, PxMath.PI - 0.05f), d = r * _r.Range(0.6f, 1f);
                    _dead.Add(new Dead
                    {
                        X = (float)Math.Cos(a) * d, Y = -(float)Math.Sin(a) * d,
                        Vx = (float)Math.Cos(a) * _r.Range(5, 25), Vy = -_r.Range(0, 20),
                        Life = _r.Range(0.4f, 1f), Max = 1f, S = _r.Chance(0.3f) ? 2 : 1,
                        C = _r.Pick(new[] { PxColor.White, _C[6], _C[5], _C[4] }), Ph = _r.Range(0, 9)
                    });
                }
                for (int i = 0; i < 6; i++)
                {
                    float a0 = _r.Range(0.1f, PxMath.PI - 0.1f), a1 = a0 + _r.Range(-0.5f, 0.5f);
                    var pts = PxArc.Bolt(_r, (float)Math.Cos(a0) * r, -(float)Math.Sin(a0) * r,
                        (float)Math.Cos(a1) * r * 0.6f, -Math.Max(0.05f, (float)Math.Sin(a1)) * r * 0.6f, 0.35f, 4);
                    _arcs.Add(new Arc { T = _t, Pts = pts, Life = 0.1f });
                }
                for (int i = 0; i < 8; i++)
                    _ps.Spawn(PxKind.Smoke, _r.Range(-3, 3), -4, _r.Range(-6, 6), -_r.Range(8, 18), _r.Range(0.8f, 1.2f), PxColor.Hex("#2f2c3c"), _r.Range(2, 3.4f), _r.Range(0, 0.35f));
            }

            if (_broke && _t < Duration - 0.8f && _r.Chance(0.05f))
                _ps.Spawn(PxKind.Spark, _r.Range(-3, 3), -3, _r.Range(-60, 60), -_r.Range(40, 120), _r.Range(0.15f, 0.3f));

            for (int i = _arcs.Count - 1; i >= 0; i--) if (_t - _arcs[i].T > _arcs[i].Life) _arcs.RemoveAt(i);
            for (int i = _dead.Count - 1; i >= 0; i--)
            {
                var d = _dead[i];
                if ((d.Life -= dt) <= 0f) { _dead.RemoveAt(i); continue; }
                d.Vy += 60 * dt;
                d.X += d.Vx * dt;
                d.Y = Math.Min(-1f, d.Y + d.Vy * dt);
            }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            Bubble(p, false);
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            Charge(p);
            Bubble(p, true);

            float a = _t - POP;
            if (a >= 0 && a < 0.06f)
            {
                p.Circle(0, -7, 12 * (1 - a / 0.06f) + 3, _C[6]);
                p.Circle(0, -7, 9 * (1 - a / 0.06f) + 1, PxColor.White);
            }
            if (a >= 0 && a < 0.4f)
            {
                float k = a / 0.4f, rr = 6 + (RM + 14) * PxMath.OutCubic(k);
                PxSim.Band(p, 0, 0, rr, 0.16f, Math.Max(1f, 3 * (1 - k)), 1.2f - k,
                    new[] { _C[3], _C[5], _C[6], PxColor.White }, null, k < 0.3f);
            }
            if (a >= 0 && a < 0.16f) PxSim.Sparkle(p, 0, -7, (int)Math.Round(10 * (1 - a / 0.16f)), _C[6], _C[5], 0.6f);

            foreach (var b in _star)
                PxScifiLib.StrokeArc(p, b, _C[3], _C[6], _C[5], 1f - (_t - POP) / 0.3f, 1.3f);
            foreach (var c in _arcs)
                PxScifiLib.StrokeArc(p, c.Pts, _C[2], _C[5], _C[4], 1f - (_t - c.T) / (c.Life + 0.03f), 0.8f);

            foreach (var d in _dead)
            {
                if (Math.Sin(_t * 40 + d.Ph) < -0.3f && d.Life < 0.6f) continue;
                p.Rect(d.X, d.Y, d.S, d.S, d.Life > 0.5f ? d.C : _C[3]);
            }

            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
