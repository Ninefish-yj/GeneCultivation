using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 五彩纸屑（上游 src/fx/ui/confetti.js 的移植）：两个礼炮先后炸开，纸片与卷曲礼花飞出、
    /// 减速后翻转飘落落地。200×140、原点 (100,126)、时长 3.4s、地面背景。
    /// 飘落摆动参考 Sprite Fusion 开源落叶（MIT，Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxConfetti : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("confetti", "五彩纸屑",
            200, 140, 100, 126, 3.4f, 30, "ground");

        private static readonly uint[] DefaultPal =
        {
            PxColor.Hex("#ff4a5a"), PxColor.Hex("#ff9a2a"), PxColor.Hex("#ffe03c"), PxColor.Hex("#5ad84a"),
            PxColor.Hex("#3cc8ff"), PxColor.Hex("#7a6cff"), PxColor.Hex("#f53cd1")
        };

        private sealed class Bit
        {
            public float X, Y, Vx, Vy, W, H, Ang, Spin, Flip, Fs, Ph, Amp, Fw, X0, Fall, Rest;
            public int Mode;
            public uint C;
        }

        private sealed class Ribbon
        {
            public List<float[]> Pts = new List<float[]>();
            public float Vx, Vy, Ph, Amp, Fw, X0, Curl, Fall;
            public int Mode;
            public uint C;
        }

        private readonly uint[] _c;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxLights _lights;
        private readonly List<Bit> _bits = new List<Bit>();
        private readonly List<Ribbon> _ribbons = new List<Ribbon>();
        private readonly bool[] _fired = { false, false };
        private readonly float[] _px = { -74f, 74f };
        private readonly float[] _py = { -1f, -1f };
        private readonly float[] _pa = { -(float)Math.PI / 2 + 0.62f, -(float)Math.PI / 2 - 0.62f };
        private readonly float[] _pt = { 0.1f, 0.26f };
        private readonly uint _ink = PxColor.Hex("#141019");

        private float _t;

        public PxConfetti(uint[] palette = null, int seed = 11)
        {
            _c = PxColor.Fit(palette ?? DefaultPal, 7);
            _r = new PxMath.Rng(seed);
            _ps = new PxParticles(seed, x => 0f,
                new[] { PxColor.White, PxColor.Hex("#fff3a6"), PxColor.Hex("#ffc23d"), PxColor.Hex("#ff8a2a") });
            _lights = new PxLights();
        }

        private void Fire(int idx)
        {
            float a = _pa[idx], mx = _px[idx] + (float)Math.Cos(a) * 11f, my = _py[idx] + (float)Math.Sin(a) * 11f;
            _lights.Add(mx, my, 34f, PxColor.White, 0.6f, 0.12f);
            _lights.Add(mx, my, 50f, _c[2], 0.4f, 0.4f);
            for (int i = 0; i < 6; i++)
                _ps.Spawn(PxKind.Smoke, mx, my,
                    (float)Math.Cos(a) * _r.Range(20f, 60f) + _r.Range(-10f, 10f),
                    (float)Math.Sin(a) * _r.Range(20f, 60f), _r.Range(0.6f, 1f),
                    PxColor.Hex("#5d5660"), _r.Range(2.5f, 4f));
            for (int i = 0; i < 12; i++)
            {
                float an = a + _r.Range(-0.5f, 0.5f), sp = _r.Range(120f, 260f);
                _ps.Spawn(PxKind.Spark, mx, my, (float)Math.Cos(an) * sp, (float)Math.Sin(an) * sp, _r.Range(0.1f, 0.25f));
            }
            for (int i = 0; i < 46; i++)
            {
                float an = a + _r.Range(-0.38f, 0.38f), sp = _r.Range(200f, 380f);
                _bits.Add(new Bit
                {
                    X = mx, Y = my,
                    Vx = (float)Math.Cos(an) * sp, Vy = (float)Math.Sin(an) * sp,
                    C = _r.Pick(_c), W = _r.Range(2f, 3f), H = _r.Range(3f, 4.6f),
                    Ang = _r.Range(0f, PxMath.TAU), Spin = _r.Range(-14f, 14f),
                    Flip = _r.Range(0f, PxMath.TAU), Fs = _r.Range(5f, 13f),
                    Ph = _r.Range(0f, PxMath.TAU), Amp = _r.Range(5f, 12f),
                    Fw = _r.Range(2f, 3.4f), Fall = _r.Range(26f, 40f)
                });
            }
            for (int i = 0; i < 4; i++)
            {
                float an = a + _r.Range(-0.25f, 0.25f), sp = _r.Range(220f, 330f);
                var rb = new Ribbon
                {
                    Vx = (float)Math.Cos(an) * sp, Vy = (float)Math.Sin(an) * sp,
                    C = _r.Pick(_c), Ph = _r.Range(0f, PxMath.TAU), Amp = _r.Range(6f, 12f),
                    Fw = _r.Range(1.5f, 2.4f), Curl = _r.Range(0.7f, 1.1f), Fall = _r.Range(22f, 32f)
                };
                for (int q = 0; q < 11; q++) rb.Pts.Add(new[] { mx, my });
                _ribbons.Add(rb);
            }
        }

        private void Popper(PxPainter p, float x, float y, float a, float k, float alpha)
        {
            float ca = (float)Math.Cos(a), sa = (float)Math.Sin(a);
            float bx = x - ca * k, by = y - sa * k;
            p.Shade(bx - 12f, by - 12f, bx + 12f, by + 12f, (px, py, o) =>
            {
                float dx = px - bx, dy = py - by, u = dx * ca + dy * sa, v = -dx * sa + dy * ca;
                if (u < 0 || u > 11) return;
                float hw = 0.8f + u * 0.32f;
                if (Math.Abs(v) > hw + 0.6f) return;
                o.A = alpha;
                if (Math.Abs(v) > hw - 0.4f || u > 10.2f || u < 0.8f) { o.C = _ink; return; }
                bool stripe = Math.Floor((u + v * 0.6f) / 2.2f) % 2 == 0;
                o.C = stripe ? (v < 0 ? _c[2] : PxColor.Scale(_c[2], 0.75f))
                    : v < 0 ? PxColor.White : PxColor.Hex("#c8c0d8");
            });
        }

        public void Update(float dt)
        {
            _t += dt;
            for (int i = 0; i < 2; i++)
                if (!_fired[i] && _t >= _pt[i]) { _fired[i] = true; Fire(i); }

            foreach (var b in _bits)
            {
                if (b.Mode == 2) { b.Rest += dt; continue; }
                b.Flip += b.Fs * dt;
                if (b.Mode == 0)
                {
                    b.Vx -= b.Vx * 3.4f * dt;
                    b.Vy -= b.Vy * 3.4f * dt - 140f * dt;
                    b.X += b.Vx * dt;
                    b.Y += b.Vy * dt;
                    b.Ang += b.Spin * dt;
                    if ((float)Math.Sqrt(b.Vx * b.Vx + b.Vy * b.Vy) < 40f) { b.Mode = 1; b.X0 = b.X - (float)Math.Sin(b.Ph) * b.Amp; }
                }
                else
                {
                    b.Ph += b.Fw * dt;
                    b.X0 += b.Vx * dt;
                    b.Vx -= b.Vx * 2f * dt;
                    b.X = b.X0 + (float)Math.Sin(b.Ph) * b.Amp;
                    b.Y += b.Fall * (0.4f + 0.9f * Math.Abs((float)Math.Cos(b.Ph))) * dt;
                    b.Ang = (float)Math.Cos(b.Ph) * 0.9f;
                    if (b.Y >= -1) { b.Y = -0.5f; b.Mode = 2; b.Ang = _r.Range(-0.3f, 0.3f); b.Flip = 0f; }
                }
            }
            foreach (var r in _ribbons)
            {
                var h = r.Pts[0];
                if (r.Mode == 0)
                {
                    r.Vx -= r.Vx * 3f * dt;
                    r.Vy -= r.Vy * 3f * dt - 120f * dt;
                    h[0] += r.Vx * dt;
                    h[1] += r.Vy * dt;
                    if ((float)Math.Sqrt(r.Vx * r.Vx + r.Vy * r.Vy) < 35f) { r.Mode = 1; r.X0 = h[0] - (float)Math.Sin(r.Ph) * r.Amp; }
                }
                else if (h[1] < -1)
                {
                    r.Ph += r.Fw * dt;
                    r.X0 += r.Vx * dt;
                    r.Vx -= r.Vx * 2f * dt;
                    h[0] = r.X0 + (float)Math.Sin(r.Ph) * r.Amp;
                    h[1] += r.Fall * (0.5f + 0.7f * Math.Abs((float)Math.Cos(r.Ph))) * dt;
                }
                for (int i = 1; i < r.Pts.Count; i++)
                {
                    var a = r.Pts[i - 1]; var bb = r.Pts[i];
                    bb[1] = Math.Min(-0.5f, bb[1] + 20f * dt);
                    float dx = bb[0] - a[0], dy = bb[1] - a[1], d = (float)Math.Sqrt(dx * dx + dy * dy) < 1 ? 1 : (float)Math.Sqrt(dx * dx + dy * dy);
                    if (d > 2.6f) { bb[0] = a[0] + dx / d * 2.6f; bb[1] = a[1] + dy / d * 2.6f; }
                }
            }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            float end = Meta.Duration - 0.05f;
            float fade = 1f - PxMath.Seg(_t, end - 0.45f, end - 0.05f);
            for (int i = 0; i < 2; i++)
            {
                float kick = _t < _pt[i] ? 0 : 3f * (float)Math.Exp(-(_t - _pt[i]) * 14f);
                Popper(p, _px[i], _py[i], _pa[i], kick, 1f - PxMath.Seg(_t, 2.5f, 2.9f));
                float ft = _t - _pt[i];
                if (ft > 0 && ft < 0.12f)
                    PxSim.Sparkle(p, _px[i] + (float)Math.Cos(_pa[i]) * 13f, _py[i] + (float)Math.Sin(_pa[i]) * 13f,
                        7f * (1 - ft / 0.12f), PxColor.White, _c[2], 0.7f);
            }
            foreach (var r in _ribbons)
            {
                for (int i = 1; i < r.Pts.Count; i++)
                {
                    float sway = (float)Math.Sin(i * r.Curl + _t * 9 + r.Ph);
                    var a = r.Pts[i - 1]; var bb = r.Pts[i];
                    float x0 = a[0] + sway * (i > 0 ? 1.6f : 0), y0 = a[1];
                    float x1 = bb[0] + sway * (i > 0 ? 1.6f : 0), y1 = bb[1];
                    bool front = sway > 0;
                    p.Line(x0, y0, x1, y1, front ? r.C : PxColor.Scale(r.C, 0.6f), fade);
                    p.Line(x0 + 1f, y0, x1 + 1f, y1, front ? PxColor.Mix(r.C, PxColor.White, 0.35f) : PxColor.Scale(r.C, 0.45f), fade);
                }
            }
            foreach (var b in _bits)
            {
                if (b.Y > 1) continue;
                float fw = b.Mode == 2 ? 1 : (float)Math.Cos(b.Flip);
                float w = Math.Max(0.5f, Math.Abs(fw) * b.W);
                float ca = (float)Math.Cos(b.Ang), sa = (float)Math.Sin(b.Ang);
                uint c = fw >= 0 ? b.C : PxColor.Scale(b.C, 0.62f);
                if (b.Mode == 2)
                {
                    p.Dot(b.X, b.Y, PxColor.Scale(b.C, 0.8f), fade);
                    p.Dot(b.X + 1f, b.Y, PxColor.Scale(b.C, 0.6f), fade);
                    continue;
                }
                p.Shade(b.X - 4f, b.Y - 4f, b.X + 4f, b.Y + 4f, (x, y, o) =>
                {
                    float dx = x - b.X, dy = y - b.Y, u = dx * ca + dy * sa, v = -dx * sa + dy * ca;
                    if (Math.Abs(u) > w / 2 + 0.2f || Math.Abs(v) > b.H / 2) return;
                    o.A = fade;
                    o.C = Math.Abs(fw) > 0.92f && v < -b.H / 2 + 1 ? PxColor.White : c;
                });
                if (Math.Abs(fw) > 0.97f) p.Glow(b.X, b.Y, 5f, PxColor.Mix(b.C, PxColor.White, 0.5f), 0.35f * fade);
            }
            _ps.Draw(p, "front");
            _lights.Draw(p);
        }
    }
}
