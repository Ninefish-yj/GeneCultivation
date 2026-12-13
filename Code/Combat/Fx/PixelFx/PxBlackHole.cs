using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 黑洞（上游 shadow/black-hole）：一圈倾斜的环带绕黑洞旋转，远侧被弯折到上下方；碎屑旋入、被拉长、被吞没。
    /// 184×132、原点 (92,124)、时长 4s 循环、地面背景。
    /// 抖动色阶与偏亮偏蓝的迎侧改编自 Sprite Fusion 的开源黑洞（https://www.spritefusion.com/pixel-art-vfx/black-hole），
    /// MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 上游整体：pixelfx，MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxBlackHole : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("black-hole", "黑洞", 184, 132, 92, 124, 4f, 30, "ground");

        private const float Y = -70f;
        private const float RS = 13.5f;
        private const float E = 17.5f;
        private const float SI = 0.25f;
        private const float SI_ARCH = 0.46f;
        private const float TILT = -0.14f;
        private const float D = 4f;
        private const float CT = 0.9902680687f; // Math.Cos(TILT)
        private const float ST = -0.139409097f; // Math.Sin(TILT)
        private const float ROUT = 60f;

        private struct Band
        {
            public float R0, R1, Hot, K;
            public int N;
            public Band(float r0, float r1, int n, float hot, float k) { R0 = r0; R1 = r1; N = n; Hot = hot; K = k; }
        }

        private static readonly Band[] BANDS =
        {
            new Band(18, 24, 5, 1.35f, 0.3f),
            new Band(26, 34, 3, 0.92f, 1.9f),
            new Band(35.5f, 46, 2, 0.64f, 3.7f),
            new Band(47.5f, 60, 1, 0.42f, 5.2f)
        };

        private static readonly float[] BAYER =
        {
            0.03125f, 0.53125f, 0.15625f, 0.65625f, 0.78125f, 0.28125f, 0.90625f, 0.40625f,
            0.21875f, 0.6875f, 0.0625f, 0.5625f, 0.96875f, 0.46875f, 0.8125f, 0.34375f
        };

        private readonly uint[] _C;
        private readonly uint[] _K;
        private readonly uint _ice = PxColor.Hex("#e4f7ff");
        private float _t;

        public PxBlackHole()
        {
            _C = PxColor.Fit(PxShadowLib.Ramp(PxShadowLib.VOID), 8);
            _K = PxColor.Fit(PxShadowLib.Ramp(new[] { "#120d1c", "#2e2440", "#544468", "#857399" }), 4);
        }

        public void Update(float dt) { _t += dt; }

        private sealed class DiskHit { public float I, Dop; }

        private DiskHit Disk(float X, float Z, float t)
        {
            float rho = (float)Math.Sqrt(X * X + Z * Z);
            foreach (var b in BANDS)
            {
                if (rho < b.R0 || rho > b.R1) continue;
                float w = (rho - b.R0) / (b.R1 - b.R0);
                float ph = (float)Math.Atan2(Z, X) - (PxMath.TAU * b.N * t) / D;
                float streak = 0.62f + 0.22f * (float)Math.Cos(7f * ph + rho * 0.8f + b.K)
                    + 0.16f * (float)Math.Cos(13f * ph - rho * 1.6f + b.K * 2f);
                float lane = 0.72f + 0.28f * (float)Math.Cos(rho * 2.3f + b.K);
                float edge = PxMath.Smooth(0f, 0.18f, w) * (1f - PxMath.Smooth(0.78f, 1f, w));
                return new DiskHit { I = b.Hot * streak * lane * (0.35f + 0.65f * edge), Dop = -X / rho };
            }
            return null;
        }

        private void Hole(PxPainter p, float t, float pulse)
        {
            var RAMP = new[] { _C[1], _C[2], _C[3], _C[4], _C[5], _C[6], _C[7], PxColor.White };
            int n = RAMP.Length;
            float W = ROUT + 2, H = 42f;
            p.Shade(-W, Y - H, W, Y + H, (x, y, o) =>
            {
                float dx = x, dy = y - Y;
                float u = dx * CT + dy * ST, v = -dx * ST + dy * CT;
                float r = (float)Math.Sqrt(u * u + v * v);
                DiskHit s = null;
                if (v > 0f) s = Disk(u, -v / SI, t);
                if (s == null && r > RS)
                {
                    float k = 1f - (E * E) / (r * r);
                    float bu = u * k, bv = v * k, si = k > 0f ? SI_ARCH : SI;
                    if (-bv / si > 0f) s = Disk(bu, -bv / si, t);
                }
                if (s == null || s.I < 0.06f)
                {
                    if (r < RS - 0.4f) { o.C = _C[0]; return; }
                    if (r < RS + 0.7f)
                    {
                        float a = (float)Math.Atan2(v, u);
                        float f = 0.5f + 0.5f * (float)Math.Cos(3f * a + (PxMath.TAU * 2f * t) / D) + pulse * 0.4f;
                        o.K = 0.3f;
                        o.C = f > 0.55f ? PxColor.White : _C[7];
                    }
                    return;
                }
                float I = s.I * 1.3f * (1f + 0.55f * s.Dop) * (1f + 0.25f * pulse);
                float fr = PxMath.Clamp(I) * (n - 1);
                int i = (int)Math.Floor(fr);
                if (fr - i > BAYER[(((int)Math.Floor(y) & 3) << 2) | ((int)Math.Floor(x) & 3)])
                    i = Math.Min(n - 1, i + 1);
                if (i == 0 && I < 0.12f) return;
                uint c = RAMP[i];
                if (s.Dop > 0.35f && i >= n - 3) c = PxColor.Mix(c, _ice, Math.Min(1f, (s.Dop - 0.35f) * 2f));
                if (s.Dop < -0.4f && i >= 2 && i < n - 2) c = PxColor.Mix(c, _C[3], 0.35f);
                if (i >= n - 4 && (((int)Math.Floor(x) + (int)Math.Floor(y)) & 1) == 0)
                    o.K = 0.3f * Math.Min(1f, I - 0.35f);
                o.C = c;
            });
        }

        public void DrawBack(PxPainter p)
        {
            p.Glow(0, -1, 44f, _C[4], 0.12f);
            p.Glow(0, Y, 80f, _C[4], 0.32f);
            p.Glow(0, Y, 46f, PxColor.Mix(_C[6], _C[5], 0.5f), 0.45f);
        }

        public void Draw(PxPainter p)
        {
            float t = _t % Meta.Duration;
            float pulse = (float)Math.Pow(Math.Max(0f, (float)Math.Cos((PxMath.TAU * 2f * t) / D)), 12);
            // 从地面撕起、升到环带上的碎石
            PxShadowLib.Cycle(t, D, 10, 7, r => r.Range(1.6f, 2.6f), (age, L, r) =>
            {
                float x0 = r.Range(-60f, 60f), u = (float)Math.Pow(age / L, 1.5f);
                float tx = Math.Sign(x0 == 0f ? 1f : x0) * r.Range(40f, 56f);
                float ty = Y + r.Range(4f, 9f);
                float x = x0 + (tx - x0) * u, y = -1f + (ty + 1f) * u - (float)Math.Sin(Math.PI * u) * 10f;
                p.Px(x, y, u > 0.6f ? _K[3] : _K[2]);
                if (age < 0.25f) p.Disc(x0, -1.5f, 2f + age * 8f, _K[2], 0.4f * (1f - age / 0.25f));
            });
            Hole(p, t, pulse);
            // 四周旋入的光尘，落下时随环带转动
            PxShadowLib.Cycle(t, D, 40, 11, r => r.Range(0.5f, 0.9f), (age, L, r) =>
            {
                float a0 = r.Range(0f, PxMath.TAU), d0 = r.Range(48f, 76f);
                float q = (float)Math.Pow(age / L, 1.6f);
                float d = RS + 2f + (d0 - RS - 2f) * (1f - q), a = a0 + 0.9f * q;
                float x = (float)Math.Cos(a) * d * 1.15f, y = Y + (float)Math.Sin(a) * d * 0.75f;
                float q2 = (float)Math.Pow(Math.Max(0f, age - 0.09f) / L, 1.6f);
                float d2 = RS + 2f + (d0 - RS - 2f) * (1f - q2), a2 = a0 + 0.9f * q2;
                float y2 = Y + (float)Math.Sin(a2) * d2 * 0.75f;
                if (d < RS + 3f || y > -3f || y < -120f || y2 < -120f || Math.Abs(x) > 90f) return;
                uint col = r.Pick(new[] { PxColor.White, _C[7], _C[6], _C[5] });
                p.Line((float)Math.Cos(a2) * d2 * 1.15f, y2, x, y, u => u > 0.6f ? col : _C[4], Math.Min(1f, age * 6f));
                p.Glow(x, y, 3f, col, 0.3f);
            });
            // 旋入的碎屑：朝孔一侧受光，落入时拉成热丝，到光子环一闪而没；孔后被遮住
            PxShadowLib.Cycle(t, D, 22, 4, r => r.Range(1.4f, 2.4f), (age, L, r) =>
            {
                float ph0 = r.Range(0f, PxMath.TAU), rho0 = r.Range(58f, 80f), hgt = r.Range(-8f, 8f);
                float size = r.Range(1.6f, 2.8f);
                (float x, float y, float Z, float rho) At(float aa)
                {
                    float q = PxMath.Clamp(aa / L);
                    float rho = RS + 1f + (rho0 - RS - 1f) * (1f - (float)Math.Pow(q, 1.5f));
                    float ph = ph0 + 2.4f * (float)Math.Pow(q, 1.6f) * (1f + 1.5f * q);
                    float X = (float)Math.Cos(ph) * rho, Z = (float)Math.Sin(ph) * rho;
                    float sx = X, sy = -Z * SI + hgt * (1f - q);
                    return (sx * CT - sy * ST, Y + sx * ST + sy * CT, Z, rho);
                }
                var a = At(age);
                var b = At(age - 0.04f);
                bool hidden = a.Z > 0f && (float)Math.Sqrt(a.x * a.x + (a.y - Y) * (a.y - Y)) < RS + 1f;
                if (hidden) return;
                if (a.rho < RS + 3f)
                {
                    p.Px(a.x, a.y, PxColor.White);
                    p.Glow(a.x, a.y, 6f, _C[6], 0.6f);
                    return;
                }
                float heat = 1f - PxMath.Smooth(16f, 34f, a.rho), len = 1f + heat * 7f;
                if (heat > 0.05f)
                {
                    float dx = a.x - b.x, dy = a.y - b.y, l = (float)Math.Sqrt(dx * dx + dy * dy);
                    if (l < 1f) l = 1f;
                    p.Line(a.x - dx / l * len, a.y - dy / l * len, a.x, a.y,
                        u => u > 0.7f ? PxColor.White : u > 0.35f ? _C[6] : _C[4]);
                    p.Glow(a.x, a.y, 4f, _C[6], 0.4f * heat);
                }
                else
                {
                    float hy = (float)Math.Sqrt(a.x * a.x + (a.y - Y) * (a.y - Y));
                    if (hy < 1f) hy = 1f;
                    float lx = -a.x / hy, ly = -(a.y - Y) / hy;
                    var c = At(age - 0.09f);
                    var d = At(age - 0.15f);
                    p.Px(b.x, b.y, _C[3]);
                    p.Dot(c.x, c.y, _C[3], 0.7f);
                    p.Dot(d.x, d.y, _C[2], 0.5f);
                    bool s2 = size > 2.2f;
                    p.Px(a.x, a.y, _K[2]);
                    p.Px(a.x + 1f, a.y, _K[1]);
                    p.Px(a.x, a.y + 1f, _K[1]);
                    if (s2)
                    {
                        p.Px(a.x + 1f, a.y + 1f, _K[0]);
                        p.Px(a.x - 1f, a.y, _K[1]);
                        p.Px(a.x, a.y - 1f, _K[2]);
                    }
                    p.Px(a.x + (float)Math.Round(lx * 1.4f), a.y + (float)Math.Round(ly * 1.4f), s2 ? _C[6] : _C[5]);
                    p.Glow(a.x, a.y, 4f, _C[5], 0.15f);
                }
            });
            PxShadowLib.Halo(p, 0, Y, RS - 0.4f, RS + 4f, _C[6], 0.3f + 0.3f * pulse);
            PxShadowLib.Unlight(p, -RS, Y - RS, RS, Y + RS, (x, y) =>
            {
                float dx = x, dy = y - Y;
                float v = -dx * ST + dy * CT, u = dx * CT + dy * ST;
                return u * u + v * v < (RS - 0.6f) * (RS - 0.6f) && !(v > 0f && Disk(u, -v / SI, t) != null);
            });
        }
    }
}
