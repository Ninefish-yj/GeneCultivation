using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 水体片共享画法（上游 water/_lib.js 的移植）：水/湿石调色板、飞行水滴、低视角波纹环、
    /// 蕾丝泡沫、软边雾团、翻涌泡沫团与鹅卵石。
    /// 水滴精灵（像素 / 2x2 阴影 / 带高光圆珠，沿速度拖尾）改编自 Sprite Fusion 开源血液特效
    /// （MIT，© 2026 Hugo Duprez）。移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
    /// </summary>
    public static class PxWaterLib
    {
        /// <summary>水，深到白 8 步：阴影处用深色，中间色带，白浪峰。</summary>
        public static uint[] WaterRamp() => new[]
        {
            PxColor.Hex("#0a1630"), PxColor.Hex("#123063"), PxColor.Hex("#1b5596"), PxColor.Hex("#2a7fc4"),
            PxColor.Hex("#45a9e3"), PxColor.Hex("#86d3f5"), PxColor.Hex("#cdf1ff"), PxColor.White
        };

        /// <summary>湿石（盆沿、泉口、石堆），描边到高光 6 步。</summary>
        public static uint[] RockRamp() => new[]
        {
            PxColor.Hex("#141219"), PxColor.Hex("#221f2b"), PxColor.Hex("#34303f"),
            PxColor.Hex("#4a4558"), PxColor.Hex("#655f74"), PxColor.Hex("#8a8498")
        };

        /// <summary>
        /// 水滴：(x,y) 以 (vx,vy) px/s 运动；s=1 单像素，2 阴影 2x2，3 带高光圆珠；
        /// 尾迹沿速度反方向，越快尾越长。C 为 8 步水配色。
        /// </summary>
        public static void Bead(PxPainter p, float x, float y, float vx, float vy, int s, uint[] C, float a = 1f)
        {
            float sp = (float)Math.Sqrt(vx * vx + vy * vy);
            if (sp < 1f) sp = 1f;
            float ux = vx / sp, uy = vy / sp;
            float tail = Math.Min(5f, sp * 0.011f);
            if (tail >= 1f)
                p.Line(x - ux * (tail + 1f), y - uy * (tail + 1f), x - ux * 1.2f, y - uy * 1.2f,
                    u => u < 0.45f ? C[3] : s > 1 ? C[5] : C[4], a);
            if (s >= 3)
            {
                p.Circle(x, y, 1.75f, C[4], a);
                p.Circle(x - 0.25f, y - 0.25f, 1.15f, C[6], a);
                p.Dot(x - 0.7f, y - 0.7f, PxColor.White, a);
            }
            else if (s >= 2)
            {
                int X = (int)Math.Floor(x), Y = (int)Math.Floor(y);
                p.Dot(X, Y, PxColor.White, a);
                p.Dot(X + 1, Y, C[6], a);
                p.Dot(X, Y + 1, C[5], a);
                p.Dot(X + 1, Y + 1, C[4], a);
            }
            else
            {
                p.Dot(x, y, sp > 160f ? C[6] : C[5], a);
            }
        }

        /// <summary>低视角水面上飞行的液滴：x 横向，z 进深（负为远），h 离地高度。</summary>
        public sealed class Drop
        {
            public float X, Z, H, VX, VZ, VH, S, Delay, Life, Max;
            public bool Small;
        }

        /// <summary>
        /// 低视角液滴群：重力拉 h 下落，触地回调 onLand 后移除；可分 back/front 层绘制。
        /// </summary>
        public sealed class Drops
        {
            private readonly List<Drop> _list = new List<Drop>();

            public float Sy = 0.22f, G = 820f, Drag = 0.35f;
            public Action<Drop> OnLand;

            public int Count { get { return _list.Count; } }

            public Drop Add(Drop d)
            {
                d.Life = d.Life <= 0f ? 4f : d.Life;
                d.Max = d.Life;
                _list.Add(d);
                return d;
            }

            public void Update(float dt)
            {
                float k = Drag * dt;
                for (int i = _list.Count - 1; i >= 0; i--)
                {
                    Drop d = _list[i];
                    if (d.Delay > 0f) { d.Delay -= dt; continue; }
                    if ((d.Life -= dt) <= 0f) { _list.RemoveAt(i); continue; }
                    d.VH -= G * dt;
                    d.VX -= d.VX * k;
                    d.VZ -= d.VZ * k;
                    d.VH -= d.VH * k * 0.5f;
                    d.X += d.VX * dt;
                    d.Z += d.VZ * dt;
                    d.H += d.VH * dt;
                    if (d.H <= 0f && d.VH < 0f)
                    {
                        d.H = 0f;
                        _list.RemoveAt(i);
                        if (OnLand != null) OnLand(d);
                    }
                }
            }

            /// <summary>layer："back"（z&lt;0）/ "front"（z&gt;=0）/ 其他画全部。</summary>
            public void Draw(PxPainter p, uint[] C, string layer)
            {
                foreach (Drop d in _list)
                {
                    if (d.Delay > 0f) continue;
                    if (layer == "back" && d.Z >= 0f) continue;
                    if (layer == "front" && d.Z < 0f) continue;
                    float x = d.X, y = d.Z * Sy - d.H;
                    Bead(p, x, y, d.VX, d.VZ * Sy - d.VH, (int)d.S, C, Math.Min(1f, d.Life / 0.2f));
                    p.Glow(x, y, 2.5f + d.S, C[5], 0.1f + 0.05f * d.S);
                }
            }
        }

        /// <summary>波纹环参数：n 道波峰、间距、半环、白峰、高光、种子、游走。</summary>
        public sealed class RingOpts
        {
            public int N = 2;
            public float Gap = 3f;
            public int Half = 0;
            public bool Hot = false;
            public float Glint = 0f;
            public int Seed = 0;
            public float Wob = 0f;
        }

        /// <summary>
        /// 低视角波纹：n 道波峰隔 gap 环绕 (cx,cy)，sy 压扁，外峰最亮；k 0..1+ 强度。
        /// half：0 整环，-1 远半（画在物体后），1 近半；hot 白峰；glint 近侧高光；wob 峰内外游走。
        /// </summary>
        public static void Ring(PxPainter p, float cx, float cy, float r, float sy, float k, uint[] C, RingOpts o = null)
        {
            o = o ?? new RingOpts();
            if (k <= 0.02f || r < 0.5f) return;
            for (int j = 0; j < o.N; j++)
            {
                float rr = r - j * o.Gap;
                if (rr < 0.6f) break;
                float kj = k * (1 - j * 0.42f);
                int m = Math.Max(6, (int)Math.Ceiling(rr * PxMath.TAU * 1.3f));
                float need = 1.15f - 2.3f * Math.Min(1f, kj * 1.25f);
                for (int i = 0; i < m; i++)
                {
                    float a = (i / (float)m) * PxMath.TAU;
                    float s = (float)Math.Sin(a);
                    bool near = s > 0f;
                    if (o.Half > 0 && !near) continue;
                    if (o.Half < 0 && near) continue;
                    if (PxMath.Noise(a * 4.7f + o.Seed * 13.1f + j * 5.3f, o.Seed) * 0.65f
                        + PxMath.Noise(a * 11.3f + o.Seed * 7.7f, o.Seed + 3) * 0.35f < need) continue;
                    float lit = kj * (near ? 1f : 0.7f) * (0.88f - 0.12f * (float)Math.Cos(a));
                    uint c = o.Hot && near && j == 0
                        ? PxColor.White
                        : C[lit > 0.7f ? 6 : lit > 0.38f ? 5 : 4];
                    float ra = o.Wob > 0f
                        ? rr + o.Wob * PxMath.Noise(a * 2.6f + o.Seed * 1.9f + j, o.Seed + 11)
                        : rr;
                    float x = cx + (float)Math.Cos(a) * ra;
                    float y = cy + s * ra * sy;
                    p.Dot(x, y, c);
                    if (j == 0) p.Light(x, y, C[4], 0.3f * lit);
                }
            }
            if (o.Glint > 0f && o.Half >= 0)
            {
                float x = cx + (float)Math.Cos(2.05f) * r;
                float y = cy + (float)Math.Sin(2.05f) * r * sy;
                p.Px(x, y, PxColor.White);
                p.Glow(x, y, 3f + o.Glint * 2f, C[5], 0.35f * o.Glint);
            }
        }

        /// <summary>一条扩散淡化的波纹。</summary>
        public sealed class Ripple
        {
            public float X, Z, R0, R1, Life, Age, K, Gap, Glint, HotSec;
            public int N, Seed;
        }

        /// <summary>扩散淡化波纹群：add(x,z,r0,r1,life,...)；update(dt)；draw(p,C,half)。</summary>
        public sealed class Ripples
        {
            private readonly List<Ripple> _list = new List<Ripple>();
            private int _seq;
            public float Sy = 0.22f;

            public int Count { get { return _list.Count; } }

            public void Add(float x, float z, float r0, float r1, float life,
                int n = 2, float gap = 3f, float k = 1f, float hot = 0.1f, float glint = 0f, float delay = 0f)
            {
                _seq++;
                _list.Add(new Ripple
                {
                    X = x, Z = z, R0 = r0, R1 = r1, Life = life, Age = -delay,
                    K = k, N = n, Gap = gap, HotSec = hot, Glint = glint, Seed = _seq
                });
            }

            public void Update(float dt)
            {
                for (int i = _list.Count - 1; i >= 0; i--)
                    if ((_list[i].Age += dt) >= _list[i].Life) _list.RemoveAt(i);
            }

            public void Draw(PxPainter p, uint[] C, int half = 0)
            {
                foreach (Ripple q in _list)
                {
                    if (q.Age < 0f) continue;
                    float u = q.Age / q.Life;
                    float r = q.R0 + (q.R1 - q.R0) * (1f - (float)Math.Pow(1 - u, 2.6));
                    float k = q.K * (float)Math.Pow(1 - u, 1.7);
                    Ring(p, q.X, q.Z * Sy, r, Sy, k, C, new RingOpts
                    {
                        N = q.N, Gap = q.Gap * (0.55f + 0.6f * u), Half = half,
                        Hot = q.HotSec > 0f && q.Age < q.HotSec, Glint = q.Glint * k, Seed = q.Seed
                    });
                }
            }
        }

        /// <summary>
        /// 水面蕾丝泡沫：噪声场波峰织成带孔白网，k=1 厚、0 散；t 漂移，seed 取图案。
        /// </summary>
        public static void Lace(PxPainter p, float cx, float cy, float rx, float ry, float k, uint[] C, float t, int seed = 0)
        {
            if (k <= 0.01f || rx < 1f) return;
            float sy = ry / rx;
            p.Shade(cx - rx, cy - ry, cx + rx, cy + ry, (x, y, o) =>
            {
                float dx = (x - cx) / rx, dy = (y - cy) / ry;
                float d = dx * dx + dy * dy;
                if (d > 1f) return;
                float u = (x - cx) * 0.36f, v = ((y - cy) / sy) * 0.36f;
                float n = PxMath.Noise2(u + seed * 7.13f, v - t * 0.35f, seed);
                float m = PxMath.Noise2(u * 2.2f - t * 0.3f, v * 2.2f + seed * 3.1f, seed + 9);
                float net = 1f - Math.Abs(n) * 4.6f + m * 0.3f;
                float need = 1.02f - k * (1.15f - d * 0.9f);
                if (net < need) return;
                o.C = net > need + 0.4f ? PxColor.White : C[6];
            });
        }

        /// <summary>一团软边雾：alpha 向边缘衰减，顶部亮帽，上浮并在缓推力下漂移。</summary>
        public sealed class MistEntry
        {
            public float X, Y, VX, VY, R0, R1, Life, Max, A, Delay;
            public uint C;
        }

        /// <summary>软边雾团群：add(x,y,vx,vy,r0,r1,life,color,a,delay)；update(dt)；draw(p,haze)。</summary>
        public sealed class Mist
        {
            private readonly List<MistEntry> _list = new List<MistEntry>();

            public int Count { get { return _list.Count; } }

            public void Add(float x, float y, float vx, float vy, float r0, float r1, float life, uint c, float a = 0.25f, float delay = 0f)
            {
                _list.Add(new MistEntry
                {
                    X = x, Y = y, VX = vx, VY = vy, R0 = r0, R1 = r1, Life = life, Max = life,
                    C = c, A = a, Delay = delay
                });
            }

            public void Update(float dt)
            {
                for (int i = _list.Count - 1; i >= 0; i--)
                {
                    MistEntry m = _list[i];
                    if (m.Delay > 0f) { m.Delay -= dt; continue; }
                    if ((m.Life -= dt) <= 0f) { _list.RemoveAt(i); continue; }
                    m.VX -= m.VX * 2.4f * dt;
                    m.VY -= m.VY * 2.4f * dt + 7f * dt;
                    m.X += m.VX * dt;
                    m.Y += m.VY * dt;
                }
            }

            public void Draw(PxPainter p, uint haze)
            {
                foreach (MistEntry m in _list)
                {
                    if (m.Delay > 0f) continue;
                    float age = 1f - m.Life / m.Max;
                    float r = m.R0 + (m.R1 - m.R0) * (1f - (float)Math.Pow(1 - age, 2.2));
                    float a = m.A * Math.Min(1f, age / 0.12f) * (float)Math.Pow(1 - age, 1.4);
                    if (a < 0.01f) continue;
                    p.Disc(m.X, m.Y, r, m.C, d => a * (1 - d * d) * (1 - d * 0.5f));
                    p.Disc(m.X - r * 0.2f, m.Y - r * 0.32f, r * 0.55f, PxColor.White, d => a * 0.25f * (1 - d) * (1 - d));
                    if (haze != 0u)
                        p.Glow(m.X, m.Y, r * 1.5f, haze, 0.16f * a / m.A * Math.Min(1f, m.A * 3f));
                }
            }
        }

        /// <summary>翻涌泡沫团：阴影底 + 白体 + 亮帽；a&lt;1 抖动散开。</summary>
        public static void Billow(PxPainter p, float x, float y, float r, uint[] C, float a = 1f)
        {
            if (r < 0.9f) { p.Dot(x, y, C[6], a); return; }
            p.Circle(x + r * 0.12f, y + r * 0.2f, r, C[4], a);
            p.Circle(x, y, r * 0.84f, C[6], a);
            if (r > 1.6f) p.Circle(x - r * 0.3f, y - r * 0.32f, r * 0.46f, PxColor.White, a);
        }

        /// <summary>鹅卵石：左上受光、右下阴影、暗边。ST 为 6 步石配色（ROCK）。</summary>
        public static void Pebble(PxPainter p, float x, float y, float r, uint[] ST)
        {
            p.Shade(x - r - 1f, y - r - 1f, x + r + 1f, y + r + 1f, (px, py, o) =>
            {
                float dx = px - x, dy = py - y;
                float d = (float)Math.Sqrt(dx * dx * 1.1f * 1.1f + dy * dy);
                if (d > r + 0.8f) return;
                float lit = (dx + dy) / Math.Max(0.5f, r);
                o.C = d > r ? ST[0] : lit < -0.7f ? ST[5] : lit < 0.2f ? ST[4] : lit < 0.8f ? ST[3] : ST[2];
            });
        }
    }
}
