using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 奥术法球（上游 src/fx/arcane/arcane-orb.js 的移植）：烟紫玻璃泡、白热心核、双层斜光环前后绕行，
    /// 旋臂绕心转动，光粒沿倾斜轨道环飞，背后光环与身前光环分层成画。
    /// 136×112、原点 (68, 104)、时长 2.4s 循环。
    /// 法球画法改编自 Sprite Fusion 开源能量法球（MIT，Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxArcaneOrb : IPxEffect
    {
        public const int FrameW = 136;
        public const int FrameH = 112;
        public const int FrameOx = 68;
        public const int FrameOy = 104;
        public const float Duration = 2.4f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("arcane-orb", "奥术法球",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "ground");

        private const float D = Duration;
        private const float RAD = 17f;
        private const float Y0 = -52f;
        private const int Seed = 6;

        private sealed class RingSpec
        {
            public float R, Sy, Rot, Turn;
            public int Beads, C;
        }

        private static readonly RingSpec[] Rings =
        {
            new RingSpec { R = 31f, Sy = 0.24f, Rot = 0.36f, Beads = 3, Turn = 2f, C = 0 },
            new RingSpec { R = 27f, Sy = 0.30f, Rot = -0.55f, Beads = 2, Turn = -3f, C = 1 }
        };

        private struct Setup { public float Ph, Cx, Cy; }

        private readonly uint[] _c;
        private float _t;

        public PxArcaneOrb() : this(null, Seed) { }

        public PxArcaneOrb(uint[] palette = null, int seed = Seed)
        {
            var pal = palette ?? PxArcaneLib.ArcanePalette;
            _c = PxColor.Fit(pal, 8);
        }

        public void Update(float dt)
        {
            _t += dt;
            if (_t > D) _t -= D;
        }

        private Setup SetupAt(float t)
        {
            return new Setup { Ph = t / D, Cx = 0f, Cy = Y0 + (float)Math.Sin(t / D * PxMath.TAU) * 2f };
        }

        private void Ring(PxPainter p, uint[] C, Setup s, RingSpec R, bool near)
        {
            float rot = R.Rot + 0.12f * (float)Math.Sin(s.Ph * PxMath.TAU + R.C);
            float cr = (float)Math.Cos(rot), sr = (float)Math.Sin(rot);
            int n = (int)Math.Ceiling(R.R * PxMath.TAU * 1.5f);
            for (int j = 0; j < n; j++)
            {
                float g = j / (float)n * PxMath.TAU;
                float z = (float)Math.Sin(g);
                if ((z > 0f) != near) continue;
                float lx = (float)Math.Cos(g) * R.R;
                float ly = (float)Math.Sin(g) * R.R * R.Sy;
                float x = s.Cx + lx * cr - ly * sr;
                float y = s.Cy + lx * sr + ly * cr;
                p.Dot(x, y, near ? C[5] : C[4], near ? 0.7f : 0.4f);
            }
            for (int b = 0; b < R.Beads; b++)
            {
                float g = s.Ph * PxMath.TAU * R.Turn + b * PxMath.TAU / R.Beads;
                for (int k = 0; k < 7; k++)
                {
                    float gg = g - Math.Sign(R.Turn) * k * 0.07f;
                    float z = (float)Math.Sin(gg);
                    if ((z > 0f) != near) continue;
                    float lx = (float)Math.Cos(gg) * R.R;
                    float ly = (float)Math.Sin(gg) * R.R * R.Sy;
                    float x = s.Cx + lx * cr - ly * sr;
                    float y = s.Cy + lx * sr + ly * cr;
                    p.Dot(x, y, k == 0 ? PxColor.White : k < 3 ? C[6] : C[5], k < 4 ? 1f : 1f - (k - 3f) / 4f);
                    if (k == 0) p.Glow(x, y, near ? 7f : 5f, C[6], near ? 0.5f : 0.25f);
                }
            }
        }

        private void Orb(PxPainter p, uint[] C, Setup s)
        {
            float ph = s.Ph, cx = s.Cx, cy = s.Cy;
            // 玻璃：边缘更厚的半透明泡
            p.Shade(cx - RAD, cy - RAD, cx + RAD, cy + RAD, (x, y, o) =>
            {
                float dx = x - cx, dy = y - cy, d = (float)Math.Sqrt(dx * dx + dy * dy) / RAD;
                if (d > 1f) return;
                o.C = d > 0.82f ? C[2] : C[1];
                o.A = 0.32f + 0.5f * d * d;
            });
            // 旋臂：两条亮臂带淡紫边，两条弱臂夹在中间，一圈转两次
            var arms = new[] { new[] { 0f, 1f }, new[] { (float)Math.PI, 1f }, new[] { (float)Math.PI / 2f, 0f }, new[] { (float)3f * (float)Math.PI / 2f, 0f } };
            foreach (var arm in arms)
            {
                float s0 = arm[0];
                bool main = arm[1] > 0.5f;
                for (float u = 0.08f; u <= 0.85f; u += 0.012f)
                {
                    float a = ph * PxMath.TAU * 2f + s0 + u * 3.4f;
                    float r = u * RAD * 0.92f;
                    float x = cx + (float)Math.Cos(a) * r;
                    float y = cy + (float)Math.Sin(a) * r;
                    float fade = u < 0.6f ? 1f : 1f - (u - 0.6f) / 0.25f;
                    if (!main) { p.Dot(x, y, C[4], fade * 0.8f); continue; }
                    float b = a - 0.16f;
                    float xb = cx + (float)Math.Cos(b) * r;
                    float yb = cy + (float)Math.Sin(b) * r;
                    p.Dot(xb, yb, u < 0.4f ? C[6] : C[5], fade);
                    p.Dot(x, y, u < 0.3f ? PxColor.White : u < 0.55f ? C[6] : C[5], fade);
                }
            }
            // 心核
            float pulse = 0.85f + 0.15f * (float)Math.Sin(ph * PxMath.TAU * 3f);
            p.Circle(cx, cy, 3.6f * pulse + 1f, C[5]);
            p.Circle(cx, cy, 2.8f * pulse, C[6]);
            p.Circle(cx, cy, 1.7f * pulse, PxColor.White);
            // 描边：亮线压在暗线内圈，左上高光弧与点，右下反光
            PxArcaneLib.Ring(p, cx, cy, RAD + 0.4f, 1f, C[5]);
            PxArcaneLib.Ring(p, cx, cy, RAD + 1.3f, 1f, C[2], 0.8f);
            for (float a = 3.5f; a < 4.7f; a += 0.03f)
                p.Dot(cx + (float)Math.Cos(a) * (RAD - 2.4f), cy + (float)Math.Sin(a) * (RAD - 2.4f),
                    a > 3.85f && a < 4.35f ? PxColor.White : C[6]);
            p.Circle(cx - RAD * 0.42f, cy - RAD * 0.5f, 1.3f, PxColor.White);
            p.Dot(cx + RAD * 0.52f, cy + RAD * 0.55f, C[6]);
            p.Glow(cx, cy, 20f, C[6], 0.26f * pulse);
            p.GlowRing(cx, cy, RAD, 6f, C[5], 0.25f);
        }

        private void Motes(PxPainter p, uint[] C, Setup s, int S, bool near)
        {
            float ph = s.Ph, cx = s.Cx, cy = s.Cy;
            for (int i = 0; i < 8; i++)
            {
                float a = ((i * 2.4f + S) % PxMath.TAU) + ph * PxMath.TAU * (i % 2 != 0 ? 1f : -1f) * (1f + (i % 3));
                float rr = RAD + 5f + PxMath.Fract(i * 0.37f) * 12f;
                float tilt = (PxMath.Fract(i * 0.71f) - 0.5f) * 1.4f;
                float x0 = (float)Math.Cos(a) * rr;
                float z = (float)Math.Sin(a);
                if ((z > 0f) != near) continue;
                float x = cx + x0 * (float)Math.Cos(tilt);
                float y = cy + x0 * (float)Math.Sin(tilt) + z * rr * 0.28f;
                float dir = i % 2 != 0 ? 1f : -1f;
                p.Dot(x, y, near ? PxColor.White : C[5]);
                p.Dot(x - dir, y, near ? C[6] : C[4], near ? 1f : 0.6f);
                if (near)
                {
                    p.Dot(x - 2f * dir, y, C[4], 0.6f);
                    p.Glow(x, y, 5f, C[6], 0.35f);
                }
            }
            if (!near) return;
            PxArcaneLib.Cycle(_t, D, 10, S * 3 + 1, g => g.Range(0.6f, 1f), (age, life, r, i) =>
            {
                float a = r.Range(0f, PxMath.TAU);
                float q = age / life;
                float d = RAD + 1f + q * r.Range(8f, 18f);
                float x = cx + (float)Math.Cos(a) * d;
                float y = cy + (float)Math.Sin(a) * d - q * 10f;
                PxArcaneLib.Mote(p, x, y, (float)Math.Cos(a) * 25f, (float)Math.Sin(a) * 25f - 12f,
                    r.Chance(0.5f) ? C[6] : C[5], 0.6f, 1f - q, 0.3f);
            });
        }

        public void DrawBack(PxPainter p)
        {
            uint[] C = _c;
            Setup s = SetupAt(_t);
            float lift = (s.Cy - Y0) / 2f;
            p.Glow(0f, -1f, 36f, C[4], 0.26f - 0.04f * lift);
            for (int x = -20; x <= 20; x++)
            {
                float u = Math.Abs(x + 0.5f) / 20f;
                p.Dot(x, 0f, u < 0.3f ? C[6] : C[5], (1.1f - u) * (0.9f - 0.15f * lift));
            }
            p.Glow(s.Cx, s.Cy, 60f, C[4], 0.36f);
            foreach (var R in Rings) Ring(p, C, s, R, false);
            Motes(p, C, s, Seed, false);
        }

        public void Draw(PxPainter p)
        {
            uint[] C = _c;
            Setup s = SetupAt(_t);
            Orb(p, C, s);
            foreach (var R in Rings) Ring(p, C, s, R, true);
            Motes(p, C, s, Seed, true);
            PxSim.Sparkle(p, s.Cx - RAD * 0.42f, s.Cy - RAD * 0.5f,
                1.5f + Math.Max(0f, (float)Math.Sin(s.Ph * PxMath.TAU * 2f)) * 2f, C[6], C[5], 0.3f);
        }
    }
}
