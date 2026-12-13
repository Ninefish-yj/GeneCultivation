using System;
using System.Collections.Generic;

// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 投射物类共用件（上游 fx/projectiles/_lib.js 逐函数移植）：循环稳定发射器 beat、投射物自身参考系里的
    /// wake、软烟团 puff、合并成一整团的烟云 cloud（含箱式模糊）、速度拉伸的火星 spark、枪口火焰叶片
    /// flashShape/flash、会弹跳的黄铜弹壳 casing/drawCasing、任意角度采样的字符精灵 turnSprite、
    /// 由构建器生成的像素形状 pixelShape。
    /// 烟团/火星/枪口火焰/弹壳的配方改编自 Sprite Fusion 的开源枪口火焰与爆炸
    /// （https://www.spritefusion.com/pixel-art-vfx/muzzle-flash），MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 上游整体：pixelfx，MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez。
    /// </summary>
    public static class PxProjectileLib
    {
        // ---- beat：粒子 i 恰好在 i*period/n 出生，循环无缝

        public static void Beat(float t, float period, int n, int seed, float life, Action<float, float, PxMath.Rng, int> fn)
        {
            Beat(t, period, n, seed, r => life, fn);
        }

        public static void Beat(float t, float period, int n, int seed, Func<PxMath.Rng, float> life,
            Action<float, float, PxMath.Rng, int> fn)
        {
            for (int i = 0; i < n; i++)
            {
                float l = life(PxArt.RngOf(seed, i, 911));
                for (float age = PxMath.Wrap(t - i * period / n + 1e-7f, period); age < l; age += period)
                    fn(age, l, PxArt.RngOf(seed, i), i);
            }
        }

        // ---- wake：在「向右飞的投射物」参考系里，某物经过 age 秒后的位置与速度

        public static float[] Wake(float x, float y, float vx, float vy, float age, float v, float k, float g = 0f)
        {
            float e = (float)Math.Exp(-k * age), f = (1f - e) / k, vt = g / k;
            return new[]
            {
                x + vx * f - v * age,
                y + vt * age + (vy - vt) * f,
                vx * e - v,
                vt + (vy - vt) * e
            };
        }

        // ---- puff：一团软烟（主体 + 偏下的密核 + 年轻时顶部受光 + 一侧火光）

        public static void Puff(PxPainter p, float x, float y, float r, float a, uint c, float cap = 1f,
            float warm = 0f, uint wc = 0u, float wa = 0f)
        {
            if (a <= 0.01f || r < 0.5f) return;
            p.Disc(x, y, r, c, a * 0.45f);
            p.Disc(x + r * 0.05f, y + r * 0.06f, r * 0.74f, c, a * 0.62f);
            if (cap > 0.02f) p.Disc(x - r * 0.22f, y - r * 0.3f, r * 0.5f, PxColor.Mix(c, PxColor.White, 0.14f), a * 0.42f * cap);
            if (warm > 0.02f)
                p.Disc(x + (float)Math.Cos(wa) * r * 0.32f, y + (float)Math.Sin(wa) * r * 0.32f, r * 0.55f, wc, a * 0.7f * warm);
        }

        // ---- cloud：多团烟合并成一整块（各自的冠部受光、底部背光、密度相加、明暗分档）

        public sealed class PuffQ
        {
            public float X, Y, R, A, B, W;
        }

        /// <summary>
        /// list 里的烟团合并绘制：R 为烟的色阶（暗→亮），WR 为「被火光照亮的烟」色阶（与 R 等长），
        /// 年轻时（W 大）偏向 WR。clip 可把烟挡在画布某一部分之外，lit 调节受光强度。
        /// </summary>
        public static void Cloud(PxPainter p, List<PuffQ> list, uint[] r, uint[] wr,
            float dens = 1.5f, float max = 0.86f, Func<float, float, bool> clip = null, float lit = 1f)
        {
            if (list.Count == 0) return;
            float fx0 = float.MaxValue, fy0 = float.MaxValue, fx1 = float.MinValue, fy1 = float.MinValue;
            for (int i = 0; i < list.Count; i++)
            {
                var q = list[i];
                fx0 = Math.Min(fx0, (float)Math.Floor(q.X - q.R));
                fx1 = Math.Max(fx1, (float)Math.Ceiling(q.X + q.R));
                fy0 = Math.Min(fy0, (float)Math.Floor(q.Y - q.R));
                fy1 = Math.Max(fy1, (float)Math.Ceiling(q.Y + q.R));
            }
            int w = (int)(fx1 - fx0) + 3, h = (int)(fy1 - fy0) + 3;
            var d = new float[w * h];
            var l = new float[w * h];
            var f = new float[w * h];
            float x0 = fx0 - 1f, y0 = fy0 - 1f;

            for (int n = 0; n < list.Count; n++)
            {
                var q = list[n];
                float rr = q.R, r2 = rr * rr;
                int ya = (int)Math.Floor(q.Y - rr), yb = (int)Math.Ceiling(q.Y + rr);
                int xa = (int)Math.Floor(q.X - rr), xb = (int)Math.Ceiling(q.X + rr);
                for (int y = ya; y <= yb; y++)
                {
                    float dy = y + 0.5f - q.Y;
                    for (int x = xa; x <= xb; x++)
                    {
                        float dx = x + 0.5f - q.X, d2 = (dx * dx + dy * dy) / r2;
                        if (d2 >= 1f) continue;
                        float k = (float)Math.Sqrt(1f - d2) * q.A;
                        int i = (int)(y - y0) * w + (int)(x - x0);
                        d[i] += k;
                        l[i] += k * q.B;
                        f[i] += k * q.W * (0.5f + 0.5f * PxMath.Clamp(0.5f + dx / rr));
                    }
                }
            }

            var b = Blur(Blur(d, w, h, 1, 2), w, h, w, 2);
            int nl = r.Length;
            p.Each(x0 + 1f, y0 + 1f, fx1 + 1f, fy1 + 1f, (lx, ly, sx, sy) =>
            {
                int cx = (int)Math.Floor(lx) - (int)x0, cy = (int)Math.Floor(ly) - (int)y0;
                if (cx < 1 || cy < 1 || cx >= w - 1 || cy >= h - 1) return;
                int i = cy * w + cx;
                float dd = d[i];
                if (dd < 0.05f || (clip != null && !clip(lx, ly))) return;
                float aa = Math.Min(max, (float)Math.Ceiling((1f - (float)Math.Exp(-dd * dens)) * 6f) / 6f);
                if (aa < 0.15f) return;
                float gy = b[i + w] - b[i - w], gx = b[i + 1] - b[i - 1];
                float up = PxMath.Clamp(0.5f + (float)Math.Atan((gy * 0.9f + gx * 0.35f) / (b[i] * 0.16f + 0.03f)) * 0.42f * lit);
                float ww = f[i] / dd;
                int j = (int)PxMath.Clamp((float)Math.Round((l[i] / dd) * (0.3f + 0.7f * up) * (nl - 1) + 0.25f + ww * 1.5f), 0, nl - 1);
                uint col = ww > 0.03f ? PxColor.Mix(r[j], wr[j], Math.Min(0.9f, (float)Math.Ceiling(ww * 10f) / 10f)) : r[j];
                p.BlendPx(sx, sy, col, aa);
            });
        }

        /// <summary>单轴箱式模糊（step=1 按行、step=w 按列），上游 _lib.js 的 blur。</summary>
        private static float[] Blur(float[] src, int w, int h, int step, int r)
        {
            var o = new float[src.Length];
            int n = step == 1 ? w : h, lines = step == 1 ? h : w;
            float k = 1f / (2 * r + 1);
            for (int line = 0; line < lines; line++)
            {
                int bse = step == 1 ? line * w : line;
                float acc = 0f;
                for (int j = -r; j <= r; j++) acc += j >= 0 && j < n ? src[bse + j * step] : 0f;
                for (int j = 0; j < n; j++)
                {
                    o[bse + j * step] = acc * k;
                    int a = j - r, c = j + r + 1;
                    if (a >= 0) acc -= src[bse + a * step];
                    if (c < n) acc += src[bse + c * step];
                }
            }
            return o;
        }

        // ---- Smoke：一次性特效用的模拟烟，交给 cloud 画

        public sealed class SmokeQ
        {
            public float X, Y, VX, VY, Drag = 2.5f, Rise = 12f, Grow = 2f, Curl, A = 0.6f, B = 0.85f;
            public float Warm, Delay, Age, Seed, R0, R1, Life;
        }

        public sealed class Smoke
        {
            private readonly PxMath.Rng _r;
            private readonly List<SmokeQ> _list = new List<SmokeQ>();
            private float _t;

            public Smoke(PxMath.Rng rng) { _r = rng; }

            public List<SmokeQ> List { get { return _list; } }
            public int Count { get { return _list.Count; } }
            public float Time { get { return _t; } }

            public SmokeQ Add(SmokeQ q)
            {
                q.Seed = _r.Next() * 100f;
                _list.Add(q);
                return q;
            }

            public SmokeQ Add(float x, float y, float vx, float vy, float r0, float r1, float life,
                float a = 0.6f, float b = 0.85f, float warm = 0f, float drag = 2.5f, float rise = 12f,
                float grow = 2f, float curl = 0f, float delay = 0f)
            {
                return Add(new SmokeQ
                {
                    X = x, Y = y, VX = vx, VY = vy, R0 = r0, R1 = r1, Life = life,
                    A = a, B = b, Warm = warm, Drag = drag, Rise = rise, Grow = grow, Curl = curl, Delay = delay
                });
            }

            public void Update(float dt)
            {
                _t += dt;
                for (int i = _list.Count - 1; i >= 0; i--)
                {
                    var q = _list[i];
                    if (q.Delay > 0f) { q.Delay -= dt; continue; }
                    q.Age += dt;
                    if (q.Age >= q.Life) { _list.RemoveAt(i); continue; }
                    if (q.Curl != 0f)
                    {
                        float c = (float)Math.Cos(q.Curl * dt), s = (float)Math.Sin(q.Curl * dt), vx = q.VX;
                        q.VX = vx * c - q.VY * s;
                        q.VY = vx * s + q.VY * c;
                    }
                    q.VY -= q.Rise * dt;
                    q.VX += (float)Math.Sin(_t * 1.3f + q.Seed) * 8f * dt;
                    q.VX -= q.VX * q.Drag * dt;
                    q.VY -= q.VY * q.Drag * dt;
                    q.X += q.VX * dt;
                    q.Y += q.VY * dt;
                }
            }

            /// <summary>当前这一帧要交给 cloud 的烟团（已按年龄算出半径、透明度、亮度与火光）。</summary>
            public List<PuffQ> Puffs()
            {
                var o = new List<PuffQ>();
                for (int i = 0; i < _list.Count; i++)
                {
                    var q = _list[i];
                    if (q.Delay > 0f) continue;
                    float k = q.Age / q.Life;
                    o.Add(new PuffQ
                    {
                        X = q.X, Y = q.Y,
                        R = q.R0 + (q.R1 - q.R0) * (1f - (float)Math.Exp(-q.Grow * q.Age)),
                        A = q.A * Math.Min(1f, q.Age * 30f) * (float)Math.Pow(1f - k, 1.3f),
                        B = q.B * (1f - k * 0.5f),
                        W = q.Warm * (float)Math.Exp(-q.Age * 5f)
                    });
                }
                return o;
            }
        }

        // ---- spark：沿屏幕速度拉长的双色火星，带一点光

        public static void Spark(PxPainter p, float x, float y, float vx, float vy, float k, uint[] s,
            float glow = 0.45f, float stretch = 0.022f, float max = 9f)
        {
            float sp = (float)Math.Sqrt(vx * vx + vy * vy);
            if (sp < 1e-4f) sp = 1f;
            float ux = vx / sp, uy = vy / sp, len = Math.Min(max, 1f + sp * stretch);
            uint head = k > 0.6f ? s[0] : k > 0.3f ? s[1] : s[2];
            p.Line(x - ux * len, y - uy * len, x - ux * len * 0.4f, y - uy * len * 0.4f, k > 0.5f ? head : s[3]);
            p.Line(x - ux * len * 0.45f, y - uy * len * 0.45f, x, y, head);
            p.Glow(x, y, 3f, head, glow * k);
        }

        // ---- 枪口火焰：一组叶片（闪一次的形状，f=2 是同一形状冷却缩小版）

        public sealed class Lobe
        {
            public float Off, Ang, Len, Wid, Core;
        }

        public sealed class FlashOpts
        {
            public float Size = 1f;
            public float Spike0 = 12f, Spike1 = 20f;
            public float Diag0 = 5f, Diag1 = 10f;
            public float Cross0 = 3f, Cross1 = 6f;
            public float Back0 = 2f, Back1 = 4.5f;
            public float Core = 0.7f;
        }

        public static List<Lobe> FlashShape(PxMath.Rng r, int f, FlashOpts o = null)
        {
            var opt = o ?? new FlashOpts();
            float k = f == 1 ? 1f : 0.6f, w = f == 1 ? 1f : 0.72f, s = opt.Size;
            var list = new List<Lobe>
            {
                new Lobe { Off = 0.5f, Ang = r.Range(-0.08f, 0.08f), Len = r.Range(5.5f, 8f) * s * k, Wid = r.Range(2.1f, 2.6f) * s * w, Core = 0.5f * opt.Core },
                new Lobe { Off = 2f, Ang = r.Range(-0.07f, 0.07f), Len = r.Range(opt.Spike0, opt.Spike1) * s * k, Wid = r.Range(1f, 1.3f) * s * w, Core = 0.35f * opt.Core }
            };
            for (int i = 0; i < 2; i++)
            {
                float sign = i == 0 ? -1f : 1f;
                float a1 = sign * r.Range(0.3f, 0.8f), l1 = r.Range(opt.Diag0, opt.Diag1), w1 = r.Range(1.1f, 1.5f);
                if (r.Chance(0.85f)) list.Add(new Lobe { Off = r.Range(0.5f, 2f), Ang = a1, Len = l1 * s * k, Wid = w1 * s * w, Core = 0.25f * opt.Core });
                float a2 = sign * r.Range(1.15f, 1.7f), l2 = r.Range(opt.Cross0, opt.Cross1), w2 = r.Range(1f, 1.3f);
                if (r.Chance(0.6f)) list.Add(new Lobe { Off = r.Range(0.5f, 2f), Ang = a2, Len = l2 * s * k, Wid = w2 * s * w, Core = 0.25f * opt.Core });
                float a3 = sign * r.Range(2f, 2.7f), l3 = r.Range(opt.Back0, opt.Back1);
                if (r.Chance(0.7f) && f == 1) list.Add(new Lobe { Off = r.Range(0.5f, 2f), Ang = a3, Len = l3 * s * k, Wid = 1f * s * w, Core = 0.25f * opt.Core });
            }
            return list;
        }

        private static float Profile(Lobe l, float u)
        {
            float k = u / l.Len;
            return l.Wid * (float)Math.Pow(Math.Max(0f, 1f - k), 0.8f) * Math.Min(1f, 0.45f + k * 3f);
        }

        /// <summary>画一组叶片（角度 a、色阶 C=[核心,内焰,火体,毛边]），返回火焰伸出的半径。</summary>
        public static float Flash(PxPainter p, float x, float y, float a, List<Lobe> list, uint[] c, int seed)
        {
            float co = (float)Math.Cos(a), si = (float)Math.Sin(a);
            float ext = 2f;
            for (int i = 0; i < list.Count; i++) ext = Math.Max(ext, list[i].Off + list[i].Len + 2f);
            p.Shade(x - ext, y - ext, x + ext, y + ext, (px, py, o) =>
            {
                float dx = px - x, dy = py - y, along = dx * co + dy * si, across = -dx * si + dy * co;
                float m = -9f;
                bool hot = false, warm = false;
                for (int i = 0; i < list.Count; i++)
                {
                    var l = list[i];
                    float ca = (float)Math.Cos(l.Ang), sa = (float)Math.Sin(l.Ang);
                    float lu = (along - l.Off) * ca + across * sa, lv = -(along - l.Off) * sa + across * ca;
                    if (lu < -1.5f || lu > l.Len + 1f) continue;
                    float rr = Profile(l, Math.Max(0f, lu)), mm = rr - Math.Abs(lv);
                    if (mm > m) m = mm;
                    if (lu < l.Len * l.Core && Math.Abs(lv) <= rr * 0.5f) hot = true;
                    if (mm > rr * 0.4f) warm = true;
                }
                float dm = 1.6f - (float)Math.Sqrt((along - 0.5f) * (along - 0.5f) + across * across);
                if (dm > m) m = dm;
                if (dm > 0.6f) hot = true;
                m += (PxMath.Rand((int)Math.Floor(px) * 73 + (int)Math.Floor(py) * 151, seed) - 0.5f) * 0.5f * Math.Min(1f, ext / 14f);
                if (m < -0.85f) return;
                o.C = m < 0f ? c[3] : hot ? c[0] : warm ? c[1] : c[2];
                o.A = 1f;
            });
            return ext;
        }

        // ---- 弹壳：抛出、弹跳、滑停的闭式解

        public struct Casing
        {
            public float X, Y, A, Hit;
            public bool Rest;
        }

        public static Casing CasingAt(float x, float y, float vx, float vy, float va, float age, float g,
            float floor, float bounce = 0.42f, float a0 = 0f)
        {
            float t0 = 0f, a = a0, hit = -1f;
            Casing r = new Casing();
            for (int n = 0; n < 6; n++)
            {
                float d = floor - y;
                float disc = vy * vy + 2f * g * d;
                if (disc < 0f) disc = 0f;
                float t = (-vy + (float)Math.Sqrt(disc)) / g;
                if (age - t0 < t)
                {
                    float u = age - t0;
                    r.X = x + vx * u;
                    r.Y = y + vy * u + 0.5f * g * u * u;
                    r.A = a + va * u;
                    r.Rest = false;
                    r.Hit = hit;
                    return r;
                }
                x += vx * t;
                a += va * t;
                t0 += t;
                hit = age - t0;
                float vin = vy + g * t;
                y = floor;
                if (vin * bounce < 45f)
                {
                    float u = age - t0, k = 7f, s = (1f - (float)Math.Exp(-k * u)) / k;
                    r.X = x + vx * 0.6f * s;
                    r.Y = floor;
                    r.A = (float)Math.Round(a / Math.PI) * (float)Math.PI;
                    r.Rest = true;
                    r.Hit = hit;
                    return r;
                }
                vy = -vin * bounce;
                vx *= 0.55f;
                va *= 0.6f;
            }
            r.X = x;
            r.Y = floor;
            r.A = (float)Math.Round(a / Math.PI) * (float)Math.PI;
            r.Rest = true;
            r.Hit = hit;
            return r;
        }

        /// <summary>画一枚弹壳：3 像素的黄铜短棒，按角度翻转，一端受光；刚落地时闪一下。</summary>
        public static void DrawCasing(PxPainter p, Casing k, uint[] b, float fade = 1f)
        {
            float ca = (float)Math.Cos(k.A), sa = (float)Math.Sin(k.A), x = k.X, y = k.Y - 0.5f;
            p.Dot(x - ca, y - sa, b[1], fade);
            p.Dot(x, y, b[2], fade);
            p.Dot(x + ca, y + sa, b[3], fade);
            if (k.Hit >= 0f && k.Hit < 0.07f)
            {
                p.Px(x + ca * 0.5f, y - 1f, PxColor.White);
                p.Glow(x, y, 5f, b[3], 0.55f * (1f - k.Hit / 0.07f));
            }
        }

        // ---- turnSprite：整张字符精灵绕自己的轴心旋转，按最近的源像素采样

        public static void TurnSprite(PxPainter p, string[] rows, Func<char, uint> pal, float x, float y,
            float ang, float pvx, float pvy, float a = 1f)
        {
            int h = rows.Length, w = rows[0].Length;
            float cs = (float)Math.Cos(ang), sn = (float)Math.Sin(ang);
            float rad = (float)Math.Sqrt(Math.Max(pvx, w - pvx) * Math.Max(pvx, w - pvx) + Math.Max(pvy, h - pvy) * Math.Max(pvy, h - pvy)) + 1f;
            p.Shade(x - rad, y - rad, x + rad, y + rad, (lx, ly, o) =>
            {
                float dx = lx - x, dy = ly - y;
                int i = (int)Math.Floor(dx * cs + dy * sn + pvx), j = (int)Math.Floor(-dx * sn + dy * cs + pvy);
                if (i < 0 || j < 0 || i >= w || j >= h) return;
                uint c = pal(rows[j][i]);
                if (c == 0u) return;
                o.C = c;
                o.A = a;
            });
        }

        // ---- pixelShape：由构建器生成字符画，并补一圈 'o' 描边

        public sealed class PixelShape
        {
            public string[] Rows;
            public float X0, Y0;
        }

        public static PixelShape BuildShape(float x0, float y0, int w, int h, Action<Action<int, int, char>> build)
        {
            var g = new char[h][];
            for (int j = 0; j < h; j++) { g[j] = new char[w]; for (int i = 0; i < w; i++) g[j][i] = '.'; }
            Action<int, int, char> set = (px, py, ch) =>
            {
                int i = px - (int)x0, j = py - (int)y0;
                if (i >= 0 && j >= 0 && i < w && j < h) g[j][i] = ch;
            };
            build(set);
            Func<int, int, bool> solid = (i, j) =>
                i >= 0 && j >= 0 && i < w && j < h && g[j][i] != '.' && g[j][i] != 'o';
            for (int j = 0; j < h; j++)
                for (int i = 0; i < w; i++)
                    if (g[j][i] == '.' && (solid(i - 1, j) || solid(i + 1, j) || solid(i, j - 1) || solid(i, j + 1)))
                        g[j][i] = 'o';
            var rows = new string[h];
            for (int j = 0; j < h; j++) rows[j] = new string(g[j]);
            return new PixelShape { Rows = rows, X0 = x0, Y0 = y0 };
        }
    }
}
