using System;
using System.Collections.Generic;

// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
namespace Code.Combat.Fx.PixelFx
{
    /// <summary>石材取色：一个体色推出亮面、体色、暗面、灰白浮尘与破口亮边。</summary>
    public struct PxStone
    {
        public uint Light, Body, Shade, Dust, Lip;

        public static PxStone From(uint c)
        {
            return new PxStone
            {
                Light = PxColor.Mix(PxColor.Scale(c, 1.35f), PxColor.White, 0.08f),
                Body = c,
                Shade = PxColor.Scale(c, 0.64f),
                Dust = PxColor.Mix(PxColor.Scale(c, 1.2f), PxColor.Rgb(150, 140, 150), 0.3f),
                Lip = PxColor.Mix(PxColor.Scale(c, 1.55f), PxColor.White, 0.12f)
            };
        }
    }

    public struct PxSpike
    {
        public float A, Len, W;
    }

    /// <summary>断环的一段：起始角、断裂间隙、外扩半径、粗细。</summary>
    public struct PxRingSeg
    {
        public float A, Gap, Dr, W;
    }

    public struct PxCrackPt
    {
        public float X, Y, D;
    }

    public sealed class PxCrack
    {
        public List<PxCrackPt> Pts = new List<PxCrackPt>();
        public float Len, T0;
        public List<List<PxCrackPt>> Kids = new List<List<PxCrackPt>>();
    }

    /// <summary>
    /// 打击共用画法（上游 src/fx/impacts/_lib.js 的移植）：命中星、地面裂纹、站立的月牙冲击锋、
    /// 松软扬尘环、带棱碎石。
    /// </summary>
    public static class PxImpactsLib
    {
        public static readonly uint Soot = PxColor.Hex("#0d0a12");
        public static readonly uint Outline = PxColor.Hex("#1a1422");

        /// <summary>光从左上来，石面用这个角判断受光。</summary>
        private static readonly float LightAngle = (float)Math.Atan2(-1.0, -1.0);

        /// <summary>命中星的尖刺：一圈 n 根，朝 fwd 方向的更长，背后稍短，隔一根退一档成锯齿。</summary>
        public static List<PxSpike> Spikes(PxMath.Rng r, int n, float aim, float lenMin = 7f, float lenMax = 10f,
            float wMin = 1.5f, float wMax = 2.1f, float fwd = 1.8f, float back = 0.6f, float jag = 1f, float jit = 0.18f)
        {
            var list = new List<PxSpike>();
            for (int i = 0; i < n; i++)
            {
                float a = aim + (i / (float)n) * PxMath.TAU + r.Range(-jit, jit);
                float cb = (float)Math.Cos(a - aim);
                float L = r.Range(lenMin, lenMax)
                          * (1f + fwd * (float)Math.Pow(Math.Max(0f, cb), 3) + back * (float)Math.Pow(Math.Max(0f, -cb), 3))
                          * (i % 2 == 1 ? jag : 1f);
                list.Add(new PxSpike
                {
                    A = a,
                    Len = L,
                    W = r.Range(wMin, wMax) * (i % 2 == 1 ? (float)Math.Sqrt(jag) : 1f)
                });
            }
            return list;
        }

        /// <summary>命中星：三遍画（描边、体色、热芯）围着白心，sc 拉长、th 收细、a 抖动淡出。</summary>
        public static void Star(PxPainter p, float x, float y, List<PxSpike> list, float sc, float th,
            uint[] cols, float a = 1f, float heart = 2.4f)
        {
            uint rim = cols[0], body = cols[1], inner = cols[2], core = cols[3];
            for (int pass = 0; pass < 3; pass++)
            {
                foreach (var s in list)
                {
                    float c = (float)Math.Cos(s.A), sn = (float)Math.Sin(s.A), L = s.Len * sc;
                    for (float d = 0f; d <= L; d += 0.5f)
                    {
                        if (pass == 2 && d > L * 0.55f) break;
                        float hw0 = s.W * th * (1f - d / L) * Math.Min(1f, 0.5f + d / 3f);
                        float hw = pass == 0 ? hw0 + 0.8f : pass == 1 ? hw0 : hw0 * 0.45f;
                        uint col = pass == 0 ? rim : pass == 1 ? (d < L * 0.35f ? inner : body) : core;
                        for (float o = -hw; o <= hw; o += 0.5f)
                            p.Dot(x + c * d - sn * o, y + sn * d + c * o, col, a);
                    }
                }
            }
            float r = heart * sc * (float)Math.Sqrt(th);
            p.Circle(x, y, r + 0.8f, inner, a);
            p.Circle(x, y, r, core, a);
        }

        /// <summary>命中环：整圈先鼓出去再碎成一段段飞散冷却的弧。</summary>
        public static void BrokenRing(PxPainter p, float x, float y, float r, float th, PxRingSeg[] segs, float brk,
            uint c, uint c2 = 0u, float k = 1f, float sy = 1f, float maxY = float.PositiveInfinity)
        {
            if (r <= 0f || k <= 0f) return;
            if (c2 == 0u) c2 = c;
            float full = PxMath.TAU / segs.Length;
            foreach (var s in segs)
            {
                float span = full * (1f - s.Gap * brk) + 0.02f, rr = r * (1f + s.Dr * brk);
                int m = Math.Max(4, (int)Math.Ceiling(rr * span * 1.8f));
                for (int j = 0; j <= m; j++)
                {
                    float u = j / (float)m, ang = s.A + (u - 0.5f) * span;
                    float w = Math.Max(0.5f, th * s.W * (1f - brk * (float)Math.Pow(Math.Abs(2f * u - 1f), 1.6)));
                    float ca = (float)Math.Cos(ang), sa = (float)Math.Sin(ang);
                    for (float o = -w / 2f; o <= w / 2f + 0.01f; o += 0.5f)
                        if (y + sa * (rr + o) * sy < maxY)
                            p.Dot(x + ca * (rr + o), y + sa * (rr + o) * sy, o > -0.26f ? c : c2, k);
                }
            }
        }

        private static List<PxCrackPt> Walk(PxMath.Rng r, float x, float y, float a, float len,
            float jit = 0.55f, float steer = 0.45f, float stepMin = 2f, float stepMax = 4f, float maxY = float.PositiveInfinity, float d0 = 0f)
        {
            var pts = new List<PxCrackPt> { new PxCrackPt { X = x, Y = y, D = d0 } };
            float d = 0f, cur = a;
            while (d < len - 0.01f)
            {
                float s = Math.Min(len - d, r.Range(stepMin, stepMax));
                cur += r.Range(-jit, jit) + (a - cur) * steer;
                x += (float)Math.Cos(cur) * s;
                y = PxMath.Clamp(y + (float)Math.Sin(cur) * s, 0.5f, maxY);
                d += s;
                pts.Add(new PxCrackPt { X = x, Y = y, D = d0 + d });
            }
            return pts;
        }

        /// <summary>地面裂纹：n 条锯齿线，左右交替、大多贴地、几条深扎、部分分叉。</summary>
        public static List<PxCrack> MakeCracks(PxMath.Rng r, int n, float lenMin = 14f, float lenMax = 40f,
            float dive = 0.85f, float maxY = 22f, float forks = 0.5f, float x0Min = 1f, float x0Max = 5f)
        {
            var list = new List<PxCrack>();
            for (int i = 0; i < n; i++)
            {
                float side = i % 2 == 1 ? 1f : -1f;
                float dip = 0.06f + (float)Math.Pow(r.Next(), 1.7) * dive;
                float L = r.Range(lenMin, lenMax) * (1f - (0.5f * dip) / (dive + 0.06f));
                float a = side > 0f ? dip : (float)Math.PI - dip;
                var pts = Walk(r, side * r.Range(x0Min, x0Max), r.Range(0.5f, 1.5f), a, L, 0.55f, 0.45f, 2f, 4f, maxY);
                var c = new PxCrack { Pts = pts, Len = L, T0 = r.Range(0f, 0.035f) };
                for (int j = 2; j < pts.Count - 1; j++)
                {
                    if (!r.Chance(forks * 0.4f)) continue;
                    var f0 = pts[j];
                    float fa = a + (r.Next() < 0.5f ? -1f : 1f) * r.Range(0.45f, 1f);
                    float fl = r.Range(3f, 9f) * (1f - (0.5f * j) / pts.Count);
                    c.Kids.Add(Walk(r, f0.X, f0.Y, fa, fl, 0.7f, 0.45f, 1.5f, 3f, maxY, f0.D));
                }
                list.Add(c);
            }
            return list;
        }

        /// <summary>
        /// 画长到 g(c) 像素的裂纹。heat(d) 给出沿裂纹距离 d 处的热度（1 炽白到 0 冷却），lip 是受光的下边缘。
        /// </summary>
        public static void DrawCracks(PxPainter p, List<PxCrack> cracks, Func<PxCrack, float> g,
            Func<float, float> heat, uint[] hot, uint dark, uint lip, float k = 1f)
        {
            if (k <= 0f) return;
            Func<float, uint> col = d =>
            {
                float h = heat(d);
                return h > 0.75f ? hot[0] : h > 0.5f ? hot[1] : h > 0.3f ? hot[2] : h > 0.12f ? hot[3] : dark;
            };
            foreach (var c in cracks)
            {
                float G = g(c);
                if (G <= 0f) continue;
                var paths = new List<List<PxCrackPt>> { c.Pts };
                paths.AddRange(c.Kids);
                foreach (var path in paths)
                {
                    for (int i = 1; i < path.Count; i++)
                    {
                        var a0 = path[i - 1];
                        var a1 = path[i];
                        if (a0.D >= G) break;
                        float f = a1.D > G ? (G - a0.D) / (a1.D - a0.D) : 1f;
                        float ex = a0.X + (a1.X - a0.X) * f, ey = a0.Y + (a1.Y - a0.Y) * f;
                        float x0 = a0.X, y0 = a0.Y;
                        p.Line(x0, y0 + 1f, ex, ey + 1f, u => lip,
                            u => PxMath.Rand((int)Math.Round(x0 + (ex - x0) * u), (int)Math.Round(y0 + (ey - y0) * u), 5) < 0.3f ? k * 0.8f : 0f);
                        float d0 = a0.D, dd = a1.D - a0.D;
                        p.Line(x0, y0, ex, ey, u => col(d0 + dd * f * u), k);
                        float h = heat(d0);
                        if (h > 0.12f) p.Glow((x0 + ex) / 2f, (y0 + ey) / 2f, 4f + h * 4f, hot[2], 0.22f * h * k);
                    }
                }
            }
        }

        /// <summary>贴地站立的月牙冲击锋：dir=1 向右跑、-1 向左；靠地最厚、顶部收成尖。</summary>
        public static void FrontCrescent(PxPainter p, float x, float dir, float h, float w, uint[] cols, float k = 1f)
        {
            if (h < 1f || w < 0.3f || k <= 0f) return;
            float ry = h * 0.8f, cy = -h * 0.2f, rx = Math.Max(2f, h * 0.55f);
            float x0 = dir > 0f ? x - rx - w - 1f : x - 1f;
            float x1 = dir > 0f ? x + 1f : x + rx + w + 1f;
            p.Shade(x0, -h - 1f, x1, 0f, (px, py, o) =>
            {
                if (py > 0f) return;
                float ey = (py - cy) / ry;
                if (ey <= -1f || ey >= 1f) return;
                float e2 = 1f - ey * ey, edge = rx * (float)Math.Sqrt(e2) - rx;
                float wt = w * (float)Math.Pow(e2, 0.45);
                float q = (edge - (px - x) * dir) / Math.Max(0.5f, wt);
                if (q < 0f || q > 1f) return;
                o.C = q < 0.28f ? cols[0] : q < 0.62f ? cols[1] : cols[2];
                o.A = k * (ey < -0.8f ? 0.7f : 1f) * (q > 0.7f ? 1.25f - q * 0.8f : 1f);
            });
        }

        /// <summary>松软成团的扬尘环：r 半径、w 厚度，上半受光；brk 0..1 撕成块，half 选画远半/近半。</summary>
        public static void DustRing(PxPainter p, float cx, float cy, float r, float w, float k, uint c,
            float sy = 1f, float ph = 0f, float brk = 0f, float lit = 0.35f, float maxY = float.PositiveInfinity, int half = 0)
        {
            if (k <= 0.01f || r <= 0f) return;
            float W = w * 1.6f;
            uint lite = PxColor.Mix(c, PxColor.White, lit);
            for (int y = (int)Math.Floor(cy - (r + W) * sy) - 1; y <= Math.Min(maxY - 1f, (float)Math.Ceiling(cy + (r + W) * sy) + 1f); y++)
                for (int x = (int)Math.Floor(cx - r - W) - 1; x <= (int)Math.Ceiling(cx + r + W) + 1; x++)
                {
                    float dx = x + 0.5f - cx, dy = (y + 0.5f - cy) / sy;
                    float d = (float)Math.Sqrt(dx * dx + dy * dy), g = (float)Math.Atan2(dy, dx);
                    if ((half < 0 && dy >= 0f) || (half > 0 && dy < 0f)) continue;
                    float lumpy = 0.6f + 0.3f * (float)Math.Sin(5 * g + ph) + 0.18f * (float)Math.Sin(11 * g + ph * 2.1f) + 0.12f * (float)Math.Sin(17 * g + ph * 0.7f);
                    float wt = w * lumpy, off = Math.Abs(d - r - w * 0.25f * (float)Math.Sin(7 * g + ph));
                    if (off >= wt) continue;
                    float tear = brk > 0f ? PxMath.Clamp((0.55f + 0.45f * (float)Math.Sin(6 * g + ph * 1.7f) - brk) / 0.25f) : 1f;
                    float a = k * (1f - (float)Math.Pow(off / wt, 2)) * tear;
                    if (a > 0.01f) p.Blend(x, y, dy < 0f && d > r - wt * 0.3f ? lite : c, a);
                }
        }

        /// <summary>碎石的轮廓：n 个顶点的半径抖动。</summary>
        public static float[] RockShape(PxMath.Rng r, int n = 6)
        {
            var pts = new float[n];
            for (int i = 0; i < n; i++) pts[i] = r.Range(0.7f, 1.12f);
            return pts;
        }

        /// <summary>翻滚的带棱碎石：每面按受光角度明暗，最后半秒抖动消失。</summary>
        public static void Rock(PxPainter p, PxBit b, PxStone st)
        {
            float r = 0.75f + b.S * 0.8f;
            int n = b.Ramp != null ? 6 : 6;
            float fade = Math.Min(1f, b.Life / 0.5f), ca = (float)Math.Cos(b.A), sa = (float)Math.Sin(b.A);
            var pts = b.Pts;
            p.Shade(b.X - r - 2, b.Y - r - 2, b.X + r + 2, b.Y + r + 2, (x, y, o) =>
            {
                float dx = x - b.X, dy = y - b.Y;
                float u = dx * ca + dy * sa, v = -dx * sa + dy * ca;
                float d = (float)Math.Sqrt(u * u + v * v);
                float ang = (float)Math.Atan2(v, u);
                if (ang < 0f) ang += PxMath.TAU;
                float f = (ang / PxMath.TAU) * n;
                int i = ((int)Math.Floor(f)) % n;
                float w = f - (float)Math.Floor(f);
                float edge = r * (pts[i] * (1f - w) + pts[(i + 1) % n] * w);
                if (d > edge + 0.85f) return;
                o.A = fade;
                if (d > edge) { o.C = Outline; return; }
                float lit = (float)Math.Cos(((i + 0.5f) / n) * PxMath.TAU + b.A - LightAngle);
                o.C = d < edge * 0.42f ? (lit > 0.55f ? st.Light : st.Body) : lit > 0.35f ? st.Light : lit < -0.4f ? st.Shade : st.Body;
            });
        }
    }
}
