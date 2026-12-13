using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 奥术裂隙（上游 src/fx/arcane/portal.js 的移植）：直立漩涡，纤维旋臂卷入暗井，
    /// 晃动亮缘，光粒与冲刺线被吸入，地面微光。
    /// 152×116、原点 (76,106)、时长 2.4s 循环。
    /// 抖动色阶与条纹打结盘面改编自 Sprite Fusion 开源黑洞（MIT，Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxPortal : IPxEffect
    {
        public const int FrameW = 152;
        public const int FrameH = 116;
        public const int FrameOx = 76;
        public const int FrameOy = 106;
        public const float Duration = 2.4f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("portal", "奥术裂隙",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float D = Duration;
        private const float RX = 17f;
        private const float RY = 29f;
        private const float CY = -(RY + 5f);
        private const int Seed = 4;

        private readonly uint[] _c;
        private float _t;

        public PxPortal() : this(null, Seed) { }

        public PxPortal(uint[] palette = null, int seed = Seed)
        {
            var pal = palette ?? PxArcaneLib.ArcanePalette;
            _c = PxColor.Fit(pal, 8);
        }

        private static float WrapPi(float a)
        {
            return a - PxMath.TAU * (float)Math.Floor((a + (float)Math.PI) / PxMath.TAU);
        }

        private float Rim(float th)
        {
            float ph = _t / D;
            return 1f + 0.05f * PxArcaneLib.TileNoise(th / PxMath.TAU * 10f + ph * 10f, ph * 4f, 10, 4, Seed)
                + 0.018f * (float)Math.Sin(th * 3f - ph * PxMath.TAU * 2f);
        }

        private (float X, float Y) At(float th, float rho)
        {
            float rx = RX, ry = RY;
            float outp = Math.Max(0f, rho - 1f);
            float k = Math.Min(1f, rho);
            float x = (float)Math.Cos(th) * (k * rx + outp * 21f);
            float y = Math.Min(-1f, CY + (float)Math.Sin(th) * (k * ry + outp * 16f));
            return (x, y);
        }

        private float Hot(float th)
        {
            float ph = _t / D;
            float s0 = ph * PxMath.TAU * 2f - 0.6f;
            float s1 = ph * PxMath.TAU * 2f + (float)Math.PI - 0.6f;
            float h0 = (float)Math.Exp(-WrapPi(th - s0) * WrapPi(th - s0) / 0.12f);
            float h1 = 0.85f * (float)Math.Exp(-WrapPi(th - s1) * WrapPi(th - s1) / 0.08f);
            return Math.Max(h0, h1) + 0.35f * Math.Max(0f, (float)Math.Cos(th + 2.3f));
        }

        private void Rift(PxPainter p)
        {
            uint[] C = _c;
            float rx = RX, ry = RY;
            p.Shade(-rx - 4f, CY - ry - 4f, rx + 4f, CY + ry + 4f, (x, y, o) =>
            {
                float u = x / rx, v = (y - CY) / ry;
                float r = (float)Math.Sqrt(u * u + v * v);
                if (r < 1e-6f) r = 1e-6f;
                float th = (float)Math.Atan2(v, u);
                float R0 = Rim(th);
                float g = (float)Math.Sqrt((u / rx) * (u / rx) + (v / ry) * (v / ry)) / r;
                float e = (r - R0) / g;
                float h = Hot(th);
                if (e > 2.5f) return;
                if (e > 1.5f)
                {
                    if (h > 0.6f) { o.C = C[3]; o.A = 0.5f; }
                    return;
                }
                if (e > 0.5f) { o.C = h > 0.5f ? C[4] : C[2]; return; }
                if (e > -0.5f) { o.C = h > 0.42f ? PxColor.White : C[6]; o.K = 0.25f + 0.4f * h; return; }

                float d = r / R0;
                float z = -(float)Math.Log(Math.Max(0.02f, d));
                float phi = 3f * th + 6.5f * z - PxMath.TAU * 3f * (_t / D);
                float c1 = 0.5f + 0.5f * (float)Math.Cos(phi);
                float c2 = 0.5f + 0.5f * (float)Math.Cos(phi + (float)Math.PI + 0.6f * z);
                float lit = (float)Math.Pow(d, 1.5);
                float sink = PxMath.Smooth(0.2f, 0.62f, d);
                float knot = (float)Math.Pow(Math.Max(0f, (float)Math.Cos(4f * z - phi / 3f + PxMath.TAU * 5f * (_t / D))), 6);
                float st = PxMath.Smooth(0.4f, 0.7f, d) + 0.6f * PxMath.Smooth(0.8f, 0.95f, d);
                float crest = (float)Math.Pow(c1, 16) * (0.6f + 5.6f * lit) * (1f + 0.5f * knot) * sink;
                st += crest + (float)Math.Pow(c1, 5) * 1.1f * lit;
                st += (float)Math.Pow(c2, 18) * (0.3f + 1.8f * lit) * sink;
                st += (float)Math.Pow(0.5f + 0.5f * (float)Math.Cos(PxMath.TAU * (z * 1.5f - (_t / D) * 2f)), 20f) * 1.3f * sink * (1f - 0.5f * c1);
                st += (float)Math.Pow(0.5f + 0.5f * (float)Math.Cos(3f * phi + 2f * z + 1.3f), 10f) * 1.1f * lit * sink;
                st += 2.2f * (float)Math.Pow(PxMath.Smooth(0.8f, 1f, d), 2) * (0.75f + 0.45f * h);
                o.C = PxArcaneLib.Tone(C, st / 7f, x, y, 0f, 0.65f);
                if (crest > 2.2f) o.K = 0.12f + 0.05f * crest;
            });
        }

        private void Well(PxPainter p)
        {
            uint[] C = _c;
            int S = Seed;
            PxArcaneLib.Cycle(_t, D, 18, S * 7 + 5, g => g.Range(1.1f, 1.8f), (age, life, r, i) =>
            {
                float q = age / life;
                float th = r.Range(0f, PxMath.TAU) + q * 2.6f;
                float rho = 0.92f * (1f - PxMath.InQuad(q) * 0.9f);
                float R0 = Rim(th);
                float x = (float)Math.Cos(th) * rho * R0 * RX;
                float y = CY + (float)Math.Sin(th) * rho * R0 * RY;
                float tw = (float)Math.Sin((_t / D) * PxMath.TAU * r.Int(14, 22) + r.Range(0f, PxMath.TAU));
                float a = Math.Min(1f, q * 6f) * (rho > 0.25f ? 1f : rho / 0.25f);
                if (tw > -0.3f)
                    p.Dot(x, y, rho > 0.6f && tw > 0.6f ? PxColor.White : rho > 0.45f ? C[6] : C[5], a);
            });
        }

        private void Orbit(PxPainter p)
        {
            uint[] C = _c;
            float ph = _t / D;
            int S = Seed;
            for (int i = 0; i < 7; i++)
            {
                float k = (ph * 2f + i / 7f) % 1f;
                float th = ((i * 2.39f + S) % PxMath.TAU) + ph * PxMath.TAU * 2f + k * 2.5f;
                float rho = 1.2f + 0.35f * ((i * 0.618f) % 1f) - 0.3f * PxMath.InQuad(k);
                float x = (float)Math.Cos(th) * rho * RX;
                float y = CY + (float)Math.Sin(th) * rho * RY;
                float a = Math.Min(1f, (float)Math.Sin(k * (float)Math.PI) * 2.2f);
                PxArcaneLib.Mote(p, x, y, -(float)Math.Sin(th) * RX * 10f, (float)Math.Cos(th) * RY * 10f,
                    i % 3 != 0 ? C[6] : PxColor.White, 0.6f, a, 0.3f);
            }
        }

        private void Infall(PxPainter p)
        {
            uint[] C = _c;
            int S = Seed;
            PxArcaneLib.Cycle(_t, D, 60, S * 7 + 1, g => g.Range(0.3f, 0.5f), (age, life, r, i) =>
            {
                float a0 = r.Range(0f, PxMath.TAU);
                float d0 = r.Range(1.8f, 3f);
                float spin = r.Range(0.8f, 1.8f) * (r.Chance(0.8f) ? 1f : 0.35f);
                float size = r.Range(0.8f, 1.5f);
                float hue = r.Next();
                (float Px, float Py) Pos(float q) => At(a0 + spin * q * q, d0 * (1f - (float)Math.Pow(q, 1.4)));
                float q = age / life;
                var (px, py) = Pos(q);
                var (x2, y2) = Pos(Math.Min(1f, q + 0.015f));
                float vx = (x2 - px) / (0.015f * life);
                float vy = (y2 - py) / (0.015f * life);
                float rho = d0 * (1f - (float)Math.Pow(q, 1.4));
                float R0 = Rim(a0 + spin * q * q);
                float fade = Math.Min(1f, q * 5f);
                if (rho > R0 + 0.06f)
                {
                    uint col = hue < 0.25f ? PxColor.White : hue < 0.55f ? C[6] : hue < 0.8f ? C[5] : C[4];
                    PxArcaneLib.Mote(p, px, py, vx, vy, col, hue < 0.8f ? size : size * 1.4f, fade,
                        hue < 0.8f ? 0.4f : 0.15f);
                }
                else if (rho > 0.3f)
                    p.Dot(px, py, rho > 0.65f ? C[6] : C[5], rho);
            });
            PxArcaneLib.Cycle(_t, D, 12, S * 7 + 2, g => g.Range(0.36f, 0.5f), (age, life, r, i) =>
            {
                float a0 = r.Range(0f, PxMath.TAU);
                float d0 = r.Range(2.3f, 3f);
                float spin = r.Range(0.2f, 0.5f);
                float qc = (float)Math.Sqrt(1f - 1.05f / d0);
                float q = age / life;
                (float Px, float Py) Pos(float qq) => At(a0 + spin * qq * qq, d0 * (1f - qq * qq));
                if (q < qc)
                {
                    var (px, py) = Pos(q);
                    var (x2, y2) = Pos(q + 0.015f);
                    PxArcaneLib.Streak(p, px, py, (x2 - px) / (0.015f * life), (y2 - py) / (0.015f * life),
                        C[6], Math.Min(1f, q * 5f));
                }
                else
                {
                    float k = 1f - (q - qc) / (1f - qc);
                    var (x, y) = Pos(qc);
                    if (k > 0.55f) p.Px(x, y, PxColor.White);
                    p.Glow(x, y, 7f, C[6], 0.6f * k * k);
                }
            });
        }

        private void Skaters(PxPainter p)
        {
            uint[] C = _c;
            int S = Seed;
            float foot = CY + RY;
            PxArcaneLib.Cycle(_t, D, 14, S * 7 + 3, g => g.Range(0.7f, 1.1f), (age, life, r, i) =>
            {
                float side = r.Sign();
                float x0 = side * r.Range(22f, 50f);
                float y0 = -1f - r.Range(0f, 1.5f);
                float q = age / life;
                float e = PxMath.InCubic(q);
                float x = x0 * (1f - e);
                float y = y0 + (foot + 2f) * PxMath.Smooth(0.55f, 1f, q);
                float xb = x0 * (1f - PxMath.InCubic(Math.Max(0f, q - 0.04f)));
                float yb = y0 + (foot + 2f) * PxMath.Smooth(0.55f, 1f, q - 0.04f);
                bool big = r.Chance(0.3f);
                PxArcaneLib.Mote(p, x, y, (x - xb) * 25f, (y - yb) * 25f,
                    big ? C[6] : C[5], big ? 0.9f : 0.6f,
                    Math.Min(1f, q * 4f) * (1f - PxMath.Smooth(0.85f, 1f, q)), 0.3f);
            });
        }

        private void Floor(PxPainter p)
        {
            uint[] C = _c;
            float ph = _t / D;
            float pulse = 0.85f + 0.15f * (float)Math.Sin(ph * PxMath.TAU * 2f);
            for (float x = -36f; x <= 36f; x++)
            {
                float u = Math.Abs(x + 0.5f) / 36f;
                float a = (u < 0.55f ? 1f : 1f - (u - 0.55f) / 0.45f) * (0.8f + 0.2f * pulse);
                p.Dot(x, 0f, u < 0.2f ? PxColor.White : u < 0.5f ? C[6] : C[5], a);
                if (u < 0.3f) p.Dot(x, 1f, u < 0.15f ? C[5] : C[4], u < 0.15f ? 1f : 0.5f);
            }
        }

        public void Update(float dt) { _t += dt; if (_t > D) _t -= D; }

        public void DrawBack(PxPainter p) { Floor(p); }

        public void Draw(PxPainter p)
        {
            uint[] C = _c;
            float ph = _t / D;
            float pulse = 0.85f + 0.15f * (float)Math.Sin(ph * PxMath.TAU * 2f);
            Rift(p);
            Well(p);
            Orbit(p);
            Infall(p);
            Skaters(p);

            p.Glow(0f, CY, RY * 5f, C[4], 0.17f * pulse);
            p.Glow(0f, CY, RY * 2.6f, C[4], 0.1f * pulse);
            for (int i = 0; i < 16; i++)
            {
                float th = i / 16f * PxMath.TAU;
                float R0 = Rim(th) * 1.08f;
                p.Glow((float)Math.Cos(th) * R0 * RX, CY + (float)Math.Sin(th) * R0 * RY, 15f, C[4], 0.15f * pulse);
            }
            float s0 = ph * PxMath.TAU * 2f - 0.6f;
            float s1 = ph * PxMath.TAU * 2f + (float)Math.PI - 0.6f;
            foreach (float th in new[] { s0, s1 })
                p.Glow((float)Math.Cos(th) * Rim(th) * RX, CY + (float)Math.Sin(th) * Rim(th) * RY, 16f, C[6], 0.42f);
            for (int i = -3; i <= 3; i++)
                p.Glow(i * 7f, -1f, 16f, C[5], 0.12f * pulse);
        }
    }
}
