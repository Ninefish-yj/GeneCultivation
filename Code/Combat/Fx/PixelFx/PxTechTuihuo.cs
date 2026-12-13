using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 退火·Ash Retreat（px-tech-tuihuo）：烟团/速度线/星屑几何、粒子数与速度、帧结构、时长逐字复用
    /// <see cref="PxPoof"/>，只把烟板换成暖烬橙边、星屑留暖火色。无自绘图元逻辑。
    /// 一蓬灰烟聚拢爆开、身形从中解离，离场压灭一点暗红火芯，落点留薄烟与余温残红。
    /// 112×92、原点 (56,80)、时长 1.6s 单发。
    /// 烟团画法改编自 Sprite Fusion 开源 explosion（MIT，Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxTechTuihuo : IPxEffect
    {
        public const int FrameW = 112;
        public const int FrameH = 92;
        public const int FrameOx = 56;
        public const int FrameOy = 80;
        public const float Duration = 1.6f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("px-tech-tuihuo", "退火·Ash Retreat",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float CY = -17f;
        private const int Seed = 21;

        private sealed class Ball
        {
            public float X, Y, Vx, Vy, R0, R1, Life, Max, Delay;
        }

        private sealed class Line
        {
            public float A, R1, D;
        }

        private readonly uint[] _c;
        private readonly uint[] _s;
        private readonly PxMath.Rng _r;
        private readonly PxParticles _ps;
        private readonly PxLights _lights = new PxLights();
        private readonly List<Ball> _balls = new List<Ball>();
        private readonly List<Line> _lines = new List<Line>();
        private float _t;

        public PxTechTuihuo() : this(null, Seed) { }

        public PxTechTuihuo(uint[] palette = null, int seed = Seed)
        {
            var pal = palette ?? PoofPalette;
            _c = PxColor.Fit(pal, 6);
            var star = StarPalette;
            _s = PxColor.Fit(star, 3);
            _r = new PxMath.Rng(seed);
            uint[] sparks = { PxColor.White, _s[1], _s[0], _c[2] };
            _ps = new PxParticles(seed, x => 0f, sparks);

            for (int i = 0; i < 9; i++)
            {
                float a = (i / 9f) * PxMath.TAU + _r.Range(-0.2f, 0.2f);
                float sp = _r.Range(95f, 140f), r = _r.Range(5f, 7f);
                _balls.Add(new Ball
                {
                    X = (float)Math.Cos(a) * 3f, Y = CY + (float)Math.Sin(a) * 3f,
                    Vx = (float)Math.Cos(a) * sp, Vy = (float)Math.Sin(a) * sp * 0.8f - 12f,
                    R0 = r * 0.5f, R1 = r, Life = _r.Range(0.7f, 1.05f), Delay = _r.Range(0f, 0.03f)
                });
            }
            for (int i = 0; i < 5; i++)
            {
                float a = _r.Range(0f, PxMath.TAU), sp = _r.Range(20f, 60f);
                _balls.Add(new Ball
                {
                    X = (float)Math.Cos(a) * 2f, Y = CY + (float)Math.Sin(a) * 2f,
                    Vx = (float)Math.Cos(a) * sp, Vy = (float)Math.Sin(a) * sp - 16f,
                    R0 = 4f, R1 = _r.Range(6.5f, 8.5f), Life = _r.Range(0.85f, 1.2f), Delay = _r.Range(0.02f, 0.06f)
                });
            }
            for (int i = 0; i < 7; i++)
            {
                float a = _r.Range(0f, PxMath.TAU), sp = _r.Range(170f, 240f), r = _r.Range(2.2f, 3.6f);
                _balls.Add(new Ball
                {
                    X = (float)Math.Cos(a) * 4f, Y = CY + (float)Math.Sin(a) * 4f,
                    Vx = (float)Math.Cos(a) * sp, Vy = (float)Math.Sin(a) * sp * 0.75f - 10f,
                    R0 = r * 0.6f, R1 = r, Life = _r.Range(0.32f, 0.5f), Delay = _r.Range(0.01f, 0.04f)
                });
            }
            foreach (var b in _balls) b.Max = b.Life;

            for (int i = 0; i < 12; i++)
            {
                float a = (i / 12f) * PxMath.TAU + _r.Range(-0.12f, 0.12f) + 0.13f;
                float sa = (float)Math.Sin(a);
                float r1 = Math.Min(_r.Range(24f, 34f), sa > 0.1f ? (-2f - CY) / sa : 99f);
                _lines.Add(new Line { A = a, R1 = r1, D = _r.Range(0f, 0.04f) });
            }
            for (int i = 0; i < 7; i++)
            {
                float a = _r.Range(-(float)Math.PI, 0.3f), sp = _r.Range(70f, 125f);
                _ps.Spawn(PxKind.Star, (float)Math.Cos(a) * 6f, CY + (float)Math.Sin(a) * 6f,
                    (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 30f, _r.Range(0.55f, 0.95f),
                    _r.Pick(new[] { _s[2], _s[1], _s[1], _s[0] }), _r.Range(1.3f, 2.4f), _r.Range(0.02f, 0.1f));
            }
            for (int i = 0; i < 10; i++)
            {
                float a = _r.Range(0f, PxMath.TAU), sp = _r.Range(40f, 110f);
                _ps.Spawn(PxKind.Star, (float)Math.Cos(a) * 5f, CY + (float)Math.Sin(a) * 5f,
                    (float)Math.Cos(a) * sp, (float)Math.Sin(a) * sp - 20f, _r.Range(0.3f, 0.6f),
                    _r.Pick(new[] { PxColor.White, _s[1] }), 0.6f, _r.Range(0f, 0.08f));
            }
            for (int i = 0; i < 6; i++)
            {
                float s = _r.Sign();
                _ps.Spawn(PxKind.Dust, s * _r.Range(1f, 6f), -1f, s * _r.Range(25f, 70f), -_r.Range(2f, 10f),
                    _r.Range(0.4f, 0.7f), _c[2], _r.Range(1.6f, 3f), _r.Range(0.02f, 0.08f));
            }
            _lights.Add(0f, CY, 46f, _c[4], 0.8f, 0.4f);
            _lights.Add(0f, CY, 22f, PxColor.White, 0.8f, 0.1f);
        }

        private float Radius(Ball b)
        {
            float age = b.Max - b.Life, u = age / b.Max;
            float grow = b.R0 + (b.R1 - b.R0) * PxMath.OutBack(PxMath.Clamp(age / 0.22f), 2f);
            float breathe = 1f + 0.06f * (float)Math.Sin(age * 14f + b.R1);
            return grow * breathe * (u < 0.62f ? 1f : 1f - PxMath.InBack(PxMath.Clamp((u - 0.62f) / 0.38f), 1.4f));
        }

        private void DrawBall(PxPainter p, Ball b, string layer)
        {
            float age = b.Max - b.Life, r = Radius(b);
            float a = Math.Min(1f, age * 20f);
            bool lit = age < 0.12f;
            if (r < 0.6f) return;
            float hy = (b.Y - CY + 6f) / 14f;
            bool lo = hy > 0.4f, hi = hy < -0.3f;
            if (layer == "shade")
                p.Disc(b.X + r * 0.16f, b.Y + r * 0.2f, r, lit ? _c[3] : lo ? _c[1] : _c[2], 0.8f * a);
            else if (layer == "body")
                p.Disc(b.X - r * 0.06f, b.Y - r * 0.08f, r * 0.86f, lit ? _c[4] : lo ? _c[2] : _c[3], 0.88f * a);
            else if (!lo || lit)
            {
                p.Disc(b.X - r * 0.28f, b.Y - r * 0.34f, r * 0.42f, lit || hi ? PxColor.White : _c[4], 0.85f * a);
                if (age < 0.25f)
                    p.Disc(b.X - r * 0.3f, b.Y - r * 0.38f, r * 0.2f, PxColor.White, 0.9f * a * (1f - age / 0.25f));
            }
        }

        public void Update(float dt)
        {
            _t += dt;
            foreach (var b in _balls)
            {
                if (b.Delay > 0f) { b.Delay -= dt; continue; }
                if ((b.Life -= dt) <= 0)
                {
                    if (b.R1 > 4f) _ps.Spawn(PxKind.Star, b.X, b.Y, 0f, -8f, 0.22f, PxColor.White, 0.6f);
                    continue;
                }
                b.Vx -= b.Vx * 7f * dt;
                b.Vy -= b.Vy * 7f * dt + 30f * dt;
                b.X += b.Vx * dt;
                b.Y = Math.Min(b.Y + b.Vy * dt, -Radius(b) * 0.7f);
            }
            _ps.Update(dt);
            _lights.Update(dt);
        }

        public void DrawBack(PxPainter p)
        {
            float s = 1f - PxMath.Smooth(0.1f, 0.9f, _t);
            if (s > 0f) p.Glow(0f, -1f, 26f, _c[4], 0.25f * s);
            _ps.Draw(p, "back");
        }

        public void Draw(PxPainter p)
        {
            foreach (var layer in new[] { "shade", "body", "cap" })
                foreach (var b in _balls)
                    if (b.Delay <= 0f) DrawBall(p, b, layer);

            if (_t < 0.07f)
            {
                float k = _t / 0.07f;
                p.Circle(0f, CY, 9f + 3f * k, _c[4]);
                p.Circle(0f, CY, 7f + 3f * k, PxColor.White);
                PxSim.Flare(p, 0f, CY, 20f * (1f - k * 0.5f), 1f - k, _c);
            }

            float rk = (_t - 0.03f) / 0.2f;
            if (rk > 0f && rk < 1f)
                PxArcaneLib.Ring(p, 0f, CY, 8f + 18f * PxMath.OutCubic(rk), Math.Max(1f, 2.5f * (1f - rk)),
                    rk < 0.3f ? PxColor.White : _c[4], 1.1f - rk);

            foreach (var l in _lines)
            {
                float u = (_t - l.D) / 0.2f;
                if (u <= 0f || u >= 1f) continue;
                float head = 8f + (l.R1 - 8f) * PxMath.OutExpo(PxMath.Clamp(u / 0.6f));
                float tail = 8f + (l.R1 - 8f) * PxMath.InCubic(u);
                float ca = (float)Math.Cos(l.A), sa = (float)Math.Sin(l.A);
                p.Line(ca * tail, CY + sa * tail, ca * head, CY + sa * head,
                    v => v > 0.6f ? PxColor.White : _c[4]);
                p.GlowLine(ca * tail, CY + sa * tail, ca * head, CY + sa * head, 3f, _c[4], 0.25f);
            }

            _ps.Draw(p, "front");
            _lights.Draw(p);
        }

        private static readonly uint[] PoofPalette =
            {
                PxColor.Hex("#2A0E06"), PxColor.Hex("#5A1A08"), PxColor.Hex("#933512"), PxColor.Hex("#D9602A"),
                PxColor.Hex("#FF9A4A"), PxColor.Hex("#FFF3D8"),
            };
        private static readonly uint[] StarPalette =
            {
                PxColor.Hex("#ffd84a"), PxColor.Hex("#fff3a6"), PxColor.Hex("#fff3d8"),
            };
    }
}
