using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 眼球（上游 critters/eyeball）：一颗充血的眼球悬在肉眼皮里——发光虹膜从一个视线甩到下一个，
    /// 眨一下眼，视神经在身后随着摆动。
    /// 96×108、原点 (48,100)、时长 3.2s 循环、地面背景。
    /// 改编自 pixelfx（MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez）。
    /// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public sealed class PxEyeball : IPxEffect
    {
        public static readonly PxEffectMeta Meta = new PxEffectMeta("eyeball", "眼球", 96, 108, 48, 100, 3.2f, 30, "ground");

        private const float D = 3.2f;
        private const float R = 13f;
        private static readonly uint Vein = PxColor.Hex("#c42a3a");
        private static readonly float[][] Looks =
        {
            new[] { 0f, 0f, 0f }, new[] { 0.55f, 4.2f, -1.2f }, new[] { 1.15f, -4.4f, 0.8f },
            new[] { 1.95f, 1.2f, 3.4f }, new[] { 2.5f, -2f, -3.4f }, new[] { 3.0f, 0f, 0f }
        };

        private readonly uint[] _c;
        private readonly uint[] _fl;
        private readonly uint[] _i;
        private readonly int _seed;
        private readonly float _hover;
        private readonly PxCritterLib.CritterGrid _g = new PxCritterLib.CritterGrid(-18f, -18f, 36, 38);
        private readonly PxCritterLib.CritterGrid _nerve = new PxCritterLib.CritterGrid(-20f, -70f, 40, 64);
        private float _t;

        public PxEyeball(uint[] palette = null, uint[] flesh = null, uint[] iris = null, float hover = 48f, int seed = 1)
        {
            _c = PxColor.Fit(palette ?? new[]
            {
                PxColor.Hex("#2a1420"), PxColor.Hex("#6a3040"), PxColor.Hex("#b07078"), PxColor.Hex("#dcbcb4"),
                PxColor.Hex("#f4e9de"), PxColor.Hex("#ffffff")
            }, 6);
            _fl = PxColor.Fit(flesh ?? new[]
            {
                PxColor.Hex("#1e0c16"), PxColor.Hex("#4a1a2c"), PxColor.Hex("#7c2c40"), PxColor.Hex("#b04a58"),
                PxColor.Hex("#e07a80")
            }, 5);
            _i = PxColor.Fit(iris ?? new[]
            {
                PxColor.Hex("#0c2a14"), PxColor.Hex("#1f6a2a"), PxColor.Hex("#3fae3a"), PxColor.Hex("#9be05a"),
                PxColor.Hex("#e8ffb0")
            }, 5);
            _hover = hover;
            _seed = seed;
        }

        public void Update(float dt) { _t += dt; }

        private (float X, float Y) Look(float tt)
        {
            int i = Looks.Length - 1;
            while (i > 0 && tt < Looks[i][0]) i--;
            float t0 = Looks[i][0], x1 = Looks[i][1], y1 = Looks[i][2];
            var prev = Looks[(i + Looks.Length - 1) % Looks.Length];
            float u = PxMath.OutBack(PxMath.Clamp((tt - t0) / 0.08f), 2.2f);
            return (PxMath.Lerp(prev[1], x1, u), PxMath.Lerp(prev[2], y1, u));
        }

        private static float Lid(float tt)
        {
            return tt > 1.74f && tt < 1.92f ? (float)Math.Sin(Math.PI * ((tt - 1.74f) / 0.18f)) : 0f;
        }

        private (float X, float Y) At(float tt)
        {
            float a = (tt / D) * PxMath.TAU;
            return (1.5f * (float)Math.Sin(a), -_hover - 3f * (float)Math.Sin(2f * a + 0.4f));
        }

        private List<float[][]> Veins()
        {
            var outp = new List<float[][]>();
            var r = PxArt.RngOf(_seed, 77);
            for (int i = 0; i < 7; i++)
            {
                float a = (i / 7f) * PxMath.TAU + r.Range(-0.3f, 0.3f);
                float d = R - 0.5f;
                var pts = new List<float[]> { new[] { (float)Math.Cos(a) * d, (float)Math.Sin(a) * d } };
                for (int k = 0; k < 4; k++)
                {
                    a += r.Range(-0.35f, 0.35f);
                    d -= r.Range(1.2f, 2.1f);
                    pts.Add(new[] { (float)Math.Cos(a) * d, (float)Math.Sin(a) * d });
                }
                outp.Add(pts.ToArray());
            }
            return outp;
        }

        private void Eye(PxCritterLib.CritterGrid g, float tt)
        {
            g.Clear();
            var (lx, ly) = Look(tt);
            float L = Lid(tt);
            var V = Veins();
            bool Lit(float x, float y, float k) =>
                (float)Math.Sqrt((-4f + (x + 4f) / k) * (-4f + (x + 4f) / k) + (-4.5f + (y + 4.5f) / k) * (-4.5f + (y + 4.5f) / k)) <= R;

            // 巩膜：左上受光的湿球，阴影里偏粉
            g.Shade(-R, -R, R, R, (x, y, o) =>
            {
                float d = (float)Math.Sqrt(x * x + y * y);
                if (d > R) return 0u;
                if (!(Math.Sqrt((x + 2f) * (x + 2f) + (y + 2.2f) * (y + 2.2f)) <= R)) return _c[2];
                return Lit(x, y, 0.5f) ? _c[5] : Lit(x, y, 0.8f) ? _c[4] : _c[3];
            });
            // 血丝随眼球转动贴在表面
            foreach (var pts in V)
            {
                var sh = new List<float[]>();
                foreach (var pt in pts)
                {
                    float rad = (float)Math.Sqrt(pt[0] * pt[0] + pt[1] * pt[1]);
                    sh.Add(new[]
                    {
                        pt[0] + lx * 0.35f * (1f - rad / R),
                        pt[1] + ly * 0.35f * (1f - rad / R)
                    });
                }
                for (int k = 1; k < sh.Count; k++)
                    g.Line(sh[k - 1][0], sh[k - 1][1], sh[k][0], sh[k][1],
                        u => k < 2 ? Vein : PxColor.Mix(Vein, _c[3], 0.45f));
            }
            // 虹膜：转开时压扁，暗环，向瞳孔变亮的绿色
            float fx = 1f - 0.32f * (float)Math.Pow(Math.Abs(lx) / R, 1.4) * 3f;
            float fy = 1f - 0.32f * (float)Math.Pow(Math.Abs(ly) / R, 1.4) * 3f;
            const float ir = 6.4f;
            float pr = 2f + 0.4f * (float)Math.Sin((tt / D) * PxMath.TAU * 2f);
            g.Shade(lx - ir - 1f, ly - ir - 1f, lx + ir + 1f, ly + ir + 1f, (x, y, o) =>
            {
                float dx = (x - lx) / (ir * fx), dy = (y - ly) / (ir * fy);
                float d = (float)Math.Sqrt(dx * dx + dy * dy);
                if (d > 1f || Math.Sqrt(x * x + y * y) > R - 0.5f) return 0u;
                float pd = (float)Math.Sqrt(((x - lx) / fx) * ((x - lx) / fx) + ((y - ly) / fy) * ((y - ly) / fy));
                if (pd < pr) return _c[0];
                if (d > 0.86f) return _i[0];
                float ang = (float)Math.Atan2(dy, dx);
                bool streak = (float)Math.Sin(ang * 9f + d * 4f) > 0.5f;
                if (d < 0.5f) return streak ? _i[4] : _i[3];
                if (d < 0.7f) return streak ? _i[3] : _i[2];
                return streak ? _i[2] : _i[1];
            });
            // 固定的受光高光
            if (L < 0.5f)
            {
                g.Set(-4f, -5f, _c[5]); g.Set(-3f, -5f, _c[5]);
                g.Set(-4f, -4f, _c[5]); g.Set(1f, -2f, _c[5]);
            }
            // 眼皮：上下两片肉壳，上片眨下来盖住眼球
            float up = PxMath.Lerp(-R + 3f, R * 0.42f, L);
            float dn = PxMath.Lerp(R - 2.2f, R * 0.42f, L);
            bool Flit(float x, float y, float k) =>
                (float)Math.Sqrt((-4f + (x + 4f) / k) * (-4f + (x + 4f) / k) + (-5f + (y + 5f) / k) * (-5f + (y + 5f) / k)) <= R + 0.6f;
            g.Shade(-R - 1f, -R - 1f, R + 1f, R + 1f, (x, y, o) =>
            {
                float d = (float)Math.Sqrt(x * x + y * y);
                if (d > R + 0.6f) return 0u;
                float ue = up + 1.8f * (x / R) * (x / R);
                float de = dn - 1.4f * (x / R) * (x / R);
                uint tone = !(Math.Sqrt((x + 2f) * (x + 2f) + (y + 2.2f) * (y + 2.2f)) <= R + 0.6f)
                    ? _fl[1] : Flit(x, y, 0.55f) ? _fl[4] : Flit(x, y, 0.85f) ? _fl[3] : _fl[2];
                if (y < ue) return y > ue - 1.2f ? _fl[0] : tone;
                if (y > de) return y < de + 1.1f ? _fl[0] : tone == _fl[4] ? _fl[3] : tone;
                return 0u;
            });
            g.Outline((x, y, nx, ny) => _c[0]);
        }

        public void Draw(PxPainter p)
        {
            float t = PxCritterLib.Shift(_t, D, _seed);
            var S = At(t);

            // 视神经从眼后垂下，随摆动晚一拍，左缘受光
            var ng = _nerve.Clear();
            for (float s = 0f; s <= 20f; s += 0.5f)
            {
                var B = At(t - s * 0.035f);
                float sw = 2.6f * (float)Math.Pow(s / 20f, 1.3f) * (float)Math.Sin((t / D) * PxMath.TAU * 2f - s * 0.16f);
                float r = PxMath.Lerp(2f, 0.6f, s / 20f);
                float cx = B.X + 1f + sw, cy = B.Y + R - 2f + s;
                ng.Shade(cx - r - 1f, cy - 1f, cx + r + 1f, cy + 1f, (x, y, o) =>
                {
                    float v = (x - cx) / Math.Max(0.6f, r);
                    if (Math.Abs(v) > 1f || Math.Abs(y - cy) > 0.5f) return 0u;
                    return v < -0.35f ? _fl[4] : v < 0.4f ? _fl[3] : _fl[2];
                });
            }
            ng.Outline((x, y, nx, ny) => _fl[0]);
            ng.Draw(p);

            Eye(_g, t);
            _g.Draw(p, 1f, S.X, S.Y);

            var (lx, ly) = Look(t);
            float snap = 0f;
            foreach (var lk in Looks)
                snap = Math.Max(snap, Math.Max(0f, 1f - Math.Abs(PxMath.Wrap(t - lk[0] + D / 2f, D) - D / 2f) / 0.2f));
            float open = 1f - Lid(t);
            p.Glow(S.X + lx, S.Y + ly, 15f, _i[3], (0.5f + 0.3f * snap) * open);
            p.Glow(S.X + lx, S.Y + ly, 5f, _i[4], 0.4f * open);
            p.Glow(S.X, S.Y, 50f, _i[1], 0.3f);

            // 绿色光尘沿倾斜轨道绕眼轮转，拖出短尾
            for (int i = 0; i < 8; i++)
            {
                float sp = (i % 2 != 0 ? 1f : -1f) * (i % 3 != 0 ? 1f : 2f);
                float a0 = (i * PxMath.TAU) / 8f;
                float rr = 19f + (i % 3) * 2f;
                float[] prev = null;
                for (int k = 5; k >= 0; k--)
                {
                    float a = (t / D) * PxMath.TAU * sp + a0 - sp * k * 0.035f;
                    float z = (float)Math.Sin(a);
                    float x = S.X + (float)Math.Cos(a) * rr;
                    float y = S.Y + z * 5f - (float)Math.Cos(a) * 3f;
                    if (z < 0f && Math.Sqrt((x - S.X) * (x - S.X) + (y - S.Y) * (y - S.Y)) < R + 1f)
                    {
                        prev = null;
                        continue;
                    }
                    if (prev != null && k > 0)
                        p.Line(prev[0], prev[1], x, y, u => _i[2], 0.4f + (5 - k) * 0.12f);
                    if (k == 0)
                    {
                        p.Px(x, y, z > 0f ? _i[4] : _i[3]);
                        p.Glow(x, y, 5f, _i[3], 0.45f);
                    }
                    prev = new[] { x, y };
                }
            }
        }

        public void DrawBack(PxPainter p)
        {
            float t = PxCritterLib.Shift(_t, D, _seed);
            var S = At(t);
            PxCritterLib.Shadow(p, S.X, 0f, 10f, 1.5f, PxColor.Hex("#0d0a12"), 0.5f);
            for (int x = -26; x <= 26; x += 6)
                p.Glow(S.X + x, -1f, 18f, _i[2], 0.15f * (1f - Math.Abs(x) / 34f));
        }
    }
}
