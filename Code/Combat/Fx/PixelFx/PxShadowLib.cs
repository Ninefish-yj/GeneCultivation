using System;
using System.Collections.Generic;

// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 暗影类共用件（上游 fx/shadow/_lib.js 逐函数移植）：虚空调色板、把黑色形状下的光收回的 unlight、
    /// 只走环带自身像素的 ringFast、贴环的光 ringLight、贴黑盘的光晕 halo、一次性光栅化的黑星 blackStar/inStar、
    /// 把粒子拉向中心的旋涡 attract、紫焰/黑烟团 Puffs、黑曜石碎片 shard、墨滴 Drops、地面暗潭 floorPool，
    /// 以及循环稳定发射器 cycle。
    /// 其中火焰团与旋涡拉力改编自 Sprite Fusion 的开源黑洞（https://www.spritefusion.com/pixel-art-vfx/black-hole），
    /// MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 上游整体：pixelfx，MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez。
    /// </summary>
    public static class PxShadowLib
    {
        /// <summary>虚空调色板：暗到亮——虚空黑、深紫、白紫边。</summary>
        public static readonly string[] VOID =
        {
            "#06040b", "#150c26", "#2a1150", "#461a84", "#6f2cc0", "#9d5cec", "#cfa6ff", "#f6eaff"
        };

        /// <summary>把十六进制色阶转成颜色数组（上游 ramp）。</summary>
        public static uint[] Ramp(string[] list)
        {
            var o = new uint[list.Length];
            for (int i = 0; i < list.Length; i++) o[i] = PxColor.Hex(list[i]);
            return o;
        }

        /// <summary>按周期重复的二维值噪声（上游 tileNoise）：px/py 为 0 表示该方向不重复，范围 [-1,1]。</summary>
        public static float TileNoise(float x, float y, int px, int py, int seed = 0)
        {
            float fx0 = (float)Math.Floor(x), fy0 = (float)Math.Floor(y);
            int ix = (int)fx0, iy = (int)fy0;
            float fx = x - fx0, fy = y - fy0;
            float ux = fx * fx * (3f - 2f * fx), uy = fy * fy * (3f - 2f * fy);
            int x0 = px != 0 ? PxMath.WrapInt(ix, px) : ix;
            int x1 = px != 0 ? PxMath.WrapInt(ix + 1, px) : ix + 1;
            int y0 = py != 0 ? PxMath.WrapInt(iy, py) : iy;
            int y1 = py != 0 ? PxMath.WrapInt(iy + 1, py) : iy + 1;
            float a = PxMath.Rand(x0, y0, seed), b = PxMath.Rand(x1, y0, seed);
            float c = PxMath.Rand(x0, y1, seed), d = PxMath.Rand(x1, y1, seed);
            return PxMath.Lerp(PxMath.Lerp(a, b, ux), PxMath.Lerp(c, d, ux), uy) * 2f - 1f;
        }

        // ---- cycle：粒子 i 恰好在 i*period/n 出生，循环无缝（上游 core/particles.js 的 cycle）

        public static void Cycle(float t, float period, int count, int seed, Func<PxMath.Rng, float> life,
            Action<float, float, PxMath.Rng> fn)
        {
            for (int i = 0; i < count; i++)
            {
                var g = PxArt.RngOf(seed, i, 911);
                float born = g.Next() * period;
                float L = life(g);
                float age = PxMath.Wrap(t - born, period);
                for (; age < L; age += period) fn(age, L, PxArt.RngOf(seed, i));
            }
        }

        // ---- unlight：在局部盒里把 dark(x,y) 为真的像素的光收回（keep 0 全收，0..1 保留比例）

        public static void Unlight(PxPainter p, float x0, float y0, float x1, float y1,
            Func<float, float, bool> dark, float keep = 0f)
        {
            var f = p.Frame;
            uint[] L = f.Light;
            int w = f.W, ox = f.Ox, oy = f.Oy;
            p.Each(x0, y0, x1, y1, (x, y, sx, sy) =>
            {
                if (!dark(x, y)) return;
                int i = (sy - oy) * w + (sx - ox);
                uint d = L[i];
                if (d == 0u) return;
                if (keep <= 0f) { L[i] = 0u; return; }
                int r = (int)((d & 255u) * keep);
                int g = (int)(((d >> 8) & 255u) * keep);
                int b = (int)(((d >> 16) & 255u) * keep);
                L[i] = (255u << 24) | ((uint)b << 16) | ((uint)g << 8) | (uint)r;
            });
        }

        // ---- annulus：圆环 r0<=d<r1 的像素，逐行跳过内孔

        private static void Annulus(float x, float y, float r0, float r1, Action<float, float, float> fn)
        {
            float r02 = r0 > 0f ? r0 * r0 : -1f, r12 = r1 * r1;
            for (int py = (int)Math.Floor(y - r1); py <= (int)Math.Ceiling(y + r1); py++)
            {
                float cy = py + 0.5f, dy = cy - y, dy2 = dy * dy;
                if (dy2 >= r12) continue;
                float xo = (float)Math.Sqrt(r12 - dy2);
                float xi = dy2 < r02 ? (float)Math.Sqrt(r02 - dy2) : 0f;
                for (int px = (int)Math.Floor(x - xo); px <= (int)Math.Ceiling(x + xo); px++)
                {
                    float cx = px + 0.5f, dx = cx - x;
                    if (xi > 0f && dx > -xi && dx < xi)
                    {
                        px = Math.Max(px, (int)Math.Floor(x + xi) - 1);
                        continue;
                    }
                    float d2 = dx * dx + dy2;
                    if (d2 < r12 && d2 >= r02) fn(cx, cy, (float)Math.Sqrt(d2));
                }
            }
        }

        // ---- ringFast：半径 r-w 到 r 的环，只走环带自身像素，大而细的冲击波环也很省

        public static void RingFast(PxPainter p, float x, float y, float r, float w, uint c, float a = 1f)
        {
            if (r <= 0f) return;
            float r0 = Math.Max(0f, r - w);
            Annulus(x, y, r0, r, (cx, cy, d) =>
            {
                float v = (d - r0) / (r - r0 == 0f ? 1f : r - r0);
                p.Dot(cx, cy, c, a);
            });
        }

        public static void RingFast(PxPainter p, float x, float y, float r, float w,
            Func<float, float, uint> c, float a = 1f)
        {
            if (r <= 0f) return;
            float r0 = Math.Max(0f, r - w);
            Annulus(x, y, r0, r, (cx, cy, d) =>
            {
                float v = (d - r0) / (r - r0 == 0f ? 1f : r - r0);
                float ang = (float)Math.Atan2(cy - y, cx - x);
                p.Dot(cx, cy, c(v, ang), a);
            });
        }

        public static void RingFast(PxPainter p, float x, float y, float r, float w, uint c,
            Func<float, float, float> a)
        {
            if (r <= 0f) return;
            float r0 = Math.Max(0f, r - w);
            Annulus(x, y, r0, r, (cx, cy, d) =>
            {
                float v = (d - r0) / (r - r0 == 0f ? 1f : r - r0);
                float ang = (float)Math.Atan2(cy - y, cx - x);
                p.Dot(cx, cy, c, a(v, ang));
            });
        }

        public static void RingFast(PxPainter p, float x, float y, float r, float w,
            Func<float, float, uint> c, Func<float, float, float> a)
        {
            if (r <= 0f) return;
            float r0 = Math.Max(0f, r - w);
            Annulus(x, y, r0, r, (cx, cy, d) =>
            {
                float v = (d - r0) / (r - r0 == 0f ? 1f : r - r0);
                float ang = (float)Math.Atan2(cy - y, cx - x);
                p.Dot(cx, cy, c(v, ang), a(v, ang));
            });
        }

        // ---- ringLight：贴着半径 R 的一圈光，两侧 w 内衰减，仅在 keep(x,y) 处点亮

        public static void RingLight(PxPainter p, float x, float y, float R, float w, uint c, float k,
            Func<float, float, bool> keep = null)
        {
            if (w < 1f || k <= 0.004f) return;
            Annulus(x, y, Math.Max(0f, R - w), R + w, (cx, cy, d) =>
            {
                if (keep != null && !keep(cx, cy)) return;
                float f = 1f - Math.Abs(d - R) / w;
                p.Light(cx, cy, c, f * f * k);
            });
        }

        // ---- halo：贴黑盘的光环，r0 处 k 强，到 r1 收为无，r0 内不画

        public static void Halo(PxPainter p, float x, float y, float r0, float r1, uint c, float k)
        {
            if (r1 <= r0 || k <= 0.004f) return;
            float w = r1 - r0;
            Annulus(x, y, Math.Max(0f, r0), r1, (cx, cy, d) =>
            {
                float f = 1f - (d - r0) / w;
                p.Light(cx, cy, c, f * f * k);
            });
        }

        // ---- inStar：点是否在四芒星内（L 臂长，rot 转角，q<1 把侧面凹成细刺）

        public static bool InStar(float x, float y, float cx, float cy, float L, float rot, float q = 0.42f)
        {
            if (L <= 0f) return false;
            float c = (float)Math.Cos(rot), s = (float)Math.Sin(rot);
            float dx = x - cx, dy = y - cy;
            float u = Math.Abs(dx * c + dy * s) / L, v = Math.Abs(-dx * s + dy * c) / L;
            return u < 1f && v < 1f
                && Math.Min(u, v) <= (float)Math.Pow(0.5, 1f / q)
                && (float)Math.Pow(u, q) + (float)Math.Pow(v, q) <= 1f;
        }

        /// <summary>
        /// 一次性光栅化的黑星：四长臂 + 四短臂，转 rot，落在 (0, cy) 附近的网格里。
        /// At(x,y) 判局部点是否黑；Draw(p,c,rim,skip) 填黑并在其外缘烧一圈描边（skip 处除外）；
        /// Unlight(p) 把黑格自身的光收回（最后调用）。
        /// </summary>
        public sealed class PxBlackStar
        {
            public int R0;
            private readonly int _n;
            private readonly byte[] _data;
            private readonly float _cy;

            public PxBlackStar(float cy, float L, float rot, float shortArm = 0.46f, float q = 0.32f)
            {
                _cy = cy;
                R0 = (int)Math.Ceiling(L) + 2;
                _n = R0 * 2 + 1;
                _data = new byte[_n * _n];
                for (int j = 0; j < _n; j++)
                    for (int i = 0; i < _n; i++)
                    {
                        float x = i - R0 + 0.5f, y = cy + j - R0 + 0.5f;
                        if (InStar(x, y, 0, cy, L, rot, q) || InStar(x, y, 0, cy, L * shortArm, rot + (float)Math.PI / 4, q))
                            _data[j * _n + i] = 1;
                    }
                for (int a = 0; a < 4; a++)
                {
                    float ca = (float)Math.Cos(rot + (a * (float)Math.PI) / 2);
                    float sa = (float)Math.Sin(rot + (a * (float)Math.PI) / 2);
                    for (float d = 0; d < L - 1; d += 0.5f)
                    {
                        int i = (int)Math.Floor(ca * d) + R0, j = (int)Math.Floor(sa * d) + R0;
                        _data[j * _n + i] = 1;
                    }
                }
            }

            public bool At(float x, float y)
            {
                int i = (int)Math.Floor(x) + R0, j = (int)Math.Floor(y - _cy) + R0;
                return i >= 0 && j >= 0 && i < _n && j < _n && _data[j * _n + i] == 1;
            }

            /// <summary>把黑格的光收回（最后调用，同 unlight）。</summary>
            public void Unlight(PxPainter p)
            {
                var f = p.Frame;
                uint[] L = f.Light;
                int w = f.W, h = f.H, ox = f.Ox, oy = f.Oy;
                for (int j = 0; j < _n; j++)
                    for (int i = 0; i < _n; i++)
                    {
                        if (_data[j * _n + i] == 0) continue;
                        float x = i - R0 + 0.5f, y = _cy + j - R0 + 0.5f;
                        int sx = p.CellX(x, y) - ox, sy = p.CellY(x, y) - oy;
                        if (sx >= 0 && sy >= 0 && sx < w && sy < h) L[sy * w + sx] = 0u;
                    }
            }

            public void Draw(PxPainter p, uint c, uint rim, Func<float, float, bool> skip)
            {
                for (int j = 0; j < _n; j++)
                    for (int i = 0; i < _n; i++)
                    {
                        float x = i - R0 + 0.5f, y = _cy + j - R0 + 0.5f;
                        if (_data[j * _n + i] != 0) { p.Px(x, y, c); continue; }
                        if (rim != 0u && (skip == null || !skip(x, y))
                            && (At(x - 1, y) || At(x + 1, y) || At(x, y - 1) || At(x, y + 1)))
                            p.Px(x, y, rim);
                    }
            }
        }

        // ---- attract：把带 x/y/vx/vy 的粒子拉向 (x,y)：r0 处软化重力、环绕旋涡、越近阻力越大；进入 r0 被吞掉

        public static int Attract(List<PxParticle> list, float x, float y, float G, float reach, float swirl,
            float r0, float dt, Func<PxParticle, float> w, float vmax = float.PositiveInfinity)
        {
            int eaten = 0;
            for (int i = list.Count - 1; i >= 0; i--)
            {
                var q = list[i];
                float wt = w == null ? 1f : w(q);
                if (wt <= 0f || q.Delay > 0f) continue;
                float dx = x - q.X, dy = y - q.Y, d2 = dx * dx + dy * dy;
                if (d2 > reach * reach) continue;
                float d = (float)Math.Sqrt(d2);
                if (d < 1f) d = 1f;
                if (d < r0) { list.RemoveAt(i); eaten++; continue; }
                float a = (G / (d2 + r0 * r0)) * Math.Min(1f, (reach - d) / (reach * 0.25f)) * wt * dt;
                float ux = dx / d, uy = dy / d;
                q.VX += (ux - uy * swirl) * a;
                q.VY += (uy + ux * swirl) * a;
                float drag = Math.Min(0.2f, (1f - d / reach) * 1.6f * dt);
                q.VX -= q.VX * drag;
                q.VY -= q.VY * drag;
                float v = (float)Math.Sqrt(q.VX * q.VX + q.VY * q.VY);
                if (v > vmax && v > 0f) { q.VX *= vmax / v; q.VY *= vmax / v; }
            }
            return eaten;
        }

        public static int Attract(List<PuffQ> list, float x, float y, float G, float reach, float swirl,
            float r0, float dt, Func<PuffQ, float> w, float vmax = float.PositiveInfinity)
        {
            int eaten = 0;
            for (int i = list.Count - 1; i >= 0; i--)
            {
                var q = list[i];
                float wt = w == null ? 1f : w(q);
                if (wt <= 0f || q.Delay > 0f) continue;
                float dx = x - q.X, dy = y - q.Y, d2 = dx * dx + dy * dy;
                if (d2 > reach * reach) continue;
                float d = (float)Math.Sqrt(d2);
                if (d < 1f) d = 1f;
                if (d < r0) { list.RemoveAt(i); eaten++; continue; }
                float a = (G / (d2 + r0 * r0)) * Math.Min(1f, (reach - d) / (reach * 0.25f)) * wt * dt;
                float ux = dx / d, uy = dy / d;
                q.VX += (ux - uy * swirl) * a;
                q.VY += (uy + ux * swirl) * a;
                float drag = Math.Min(0.2f, (1f - d / reach) * 1.6f * dt);
                q.VX -= q.VX * drag;
                q.VY -= q.VY * drag;
                float v = (float)Math.Sqrt(q.VX * q.VX + q.VY * q.VY);
                if (v > vmax && v > 0f) { q.VX *= vmax / v; q.VY *= vmax / v; }
            }
            return eaten;
        }

        // ---- Puffs 内部粒子

        /// <summary>团块种类：FLAME 一团冷却的紫焰；SOOT 从迎光一侧点亮的黑烟。</summary>
        public enum PuffKind { Flame = 0, Soot = 1 }

        public sealed class PuffQ
        {
            public PuffKind Kind;
            public float X, Y, VX, VY;
            public float Life, Max, Size, Seed, Delay;
            public bool Smokes;
        }

        /// <summary>黑烟受光信息：光位、强度 k、照到的 reach。</summary>
        public sealed class PuffLight
        {
            public float X, Y, K, Reach;
        }

        /// <summary>
        /// 紫焰与黑烟团。opts：rng、flame（白热到熄灭的色阶）、soot（新/旧烟色）、cap（烟的暗顶）、
        /// rim（迎光侧 [hot,warm,dim]）、floor(x)=>y。spawn(kind,x,y,vx,vy,life,size,delay,smokes)；
        /// draw(p,kind,light)：light={x,y,k,reach}，k 0 时烟保持暗。
        /// </summary>
        public sealed class Puffs
        {
            private readonly PxMath.Rng _r;
            private readonly List<PuffQ> _list = new List<PuffQ>();
            private readonly uint[] _flame;
            private readonly uint[] _soot;
            private readonly uint _cap;
            private readonly uint[] _rim;
            private readonly Func<float, float> _floor;
            private float _t;

            public List<PuffQ> List { get { return _list; } }
            public int Count { get { return _list.Count; } }

            public Puffs(PxMath.Rng rng, string[] flame, string[] soot, string cap, string[] rim,
                Func<float, float> floor = null)
            {
                _r = rng;
                _flame = Ramp(flame);
                _soot = Ramp(soot);
                _cap = PxColor.Hex(cap);
                _rim = Ramp(rim);
                _floor = floor;
            }

            public void Spawn(PuffKind k, float x, float y, float vx, float vy, float life, float size,
                float delay = 0f, bool smokes = false)
            {
                _list.Add(new PuffQ
                {
                    Kind = k, X = x, Y = y, VX = vx, VY = vy, Life = life, Max = life,
                    Size = size, Delay = delay, Smokes = smokes, Seed = _r.Next() * 100f
                });
            }

            public void Update(float dt)
            {
                _t += dt;
                float t = _t;
                for (int i = _list.Count - 1; i >= 0; i--)
                {
                    var q = _list[i];
                    if (q.Delay > 0f) { q.Delay -= dt; continue; }
                    q.Life -= dt;
                    if (q.Life <= 0f)
                    {
                        if (q.Kind == PuffKind.Flame && q.Smokes)
                            Spawn(PuffKind.Soot, q.X, q.Y - 1f, q.VX * 0.5f, q.VY * 0.5f - 6f,
                                _r.Range(0.9f, 1.6f), q.Size * 1.25f);
                        _list.RemoveAt(i);
                        continue;
                    }
                    if (q.Kind == PuffKind.Flame)
                    {
                        q.VY -= 95f * dt;
                        q.VX += (float)Math.Sin(t * 17f + q.Seed) * 30f * dt;
                        q.VX -= q.VX * 5f * dt;
                        q.VY -= q.VY * 3.2f * dt;
                    }
                    else
                    {
                        q.VY -= 18f * dt;
                        q.VX += (float)Math.Sin(t * 1.3f + q.Seed) * 8f * dt;
                        q.VX -= q.VX * 1.6f * dt;
                        q.VY -= q.VY * 1.3f * dt;
                    }
                    q.X += q.VX * dt;
                    q.Y += q.VY * dt;
                    if (_floor != null && q.Kind == PuffKind.Soot)
                    {
                        float f = _floor(q.X) - q.Size * 0.6f;
                        if (q.Y > f) { q.Y = f; q.VY = Math.Min(0f, q.VY); q.VX *= 1f - 2f * dt; }
                    }
                }
            }

            public void Draw(PxPainter p, PuffKind kind, PuffLight light = null)
            {
                var F = _flame;
                int n = F.Length;
                for (int i = 0; i < _list.Count; i++)
                {
                    var q = _list[i];
                    if (q.Delay > 0f || q.Kind != kind) continue;
                    float k = q.Life / q.Max, age = 1f - k, x = q.X, y = q.Y;
                    if (q.Kind == PuffKind.Flame)
                    {
                        // 一团火：暗边、左上受光的核、顶上一条舌、年轻时一颗热心
                        float heat = Math.Min(0.999f, (float)Math.Pow(age, 0.62) + (q.Seed % 1f) * 0.1f);
                        int idx = Math.Min(n - 2, (int)Math.Floor(heat * (n - 1)));
                        float r = q.Size * (0.55f + 0.45f * Math.Min(1f, age * 7f)) * (1f - age * 0.55f);
                        uint c = F[idx];
                        if (idx >= n - 3)
                        {
                            p.Disc(x, y, r, c, Math.Min(1f, k * 3f) * 0.8f);
                        }
                        else
                        {
                            p.Circle(x, y, r, F[Math.Min(n - 1, idx + 2)]);
                            p.Circle(x - r * 0.16f, y - r * 0.22f, r * 0.78f, c);
                            if (r > 1.6f) p.Circle(x, y - r * 0.9f, r * 0.42f, c);
                            if (idx <= 3 && r > 1.8f)
                                p.Circle(x - r * 0.28f, y - r * 0.34f, r * 0.36f, F[Math.Max(0, idx - 1)]);
                            if (idx < 6) p.Glow(x, y, r * 2.4f + 2f, c, 0.2f * k);
                        }
                        continue;
                    }
                    // 黑烟：软身 + 密核 + 暗顶，朝光的一侧由两盘推过去的受光洗亮
                    float rs = q.Size * (0.65f + Math.Min(1f, age * 2.5f) * 0.45f + age * 0.45f);
                    float a = Math.Min(1f, age * 10f) * Math.Min(1f, k * 2.2f) * 0.72f;
                    uint body = PxColor.Mix(_soot[0], _soot[1], age);
                    float edge = a * 0.5f, core = 1f - (1f - a * 0.5f) * (1f - a * 0.62f);
                    p.Disc(x, y + rs * 0.06f, rs, body, d => d < 0.72f ? core : edge);
                    float lk = light != null ? light.K : 0f;
                    if (lk < 0.5f)
                        p.Disc(x - rs * 0.2f, y - rs * 0.32f, rs * 0.48f, _cap, a * 0.32f * (1f - age * 0.7f) * (1f - lk * 2f));
                    if (lk <= 0.02f) continue;
                    float lx = light.X - x, ly = light.Y - y;
                    float dl = (float)Math.Sqrt(lx * lx + ly * ly);
                    if (dl < 1f) dl = 1f;
                    float ux = lx / dl, uy = ly / dl;
                    float lit = Math.Min(1f, light.K * PxMath.Clamp(1.3f - dl / light.Reach)) * a;
                    if (lit <= 0.02f) continue;
                    uint hot = _rim[0], warm = _rim[1], dim = _rim[2];
                    p.Disc(x + ux * rs * 0.26f, y + uy * rs * 0.26f, rs * 0.72f, dim, lit * 0.55f);
                    p.Disc(x + ux * rs * 0.5f, y + uy * rs * 0.5f, rs * 0.46f, warm, lit * 0.5f);
                    if (rs > 3f) p.Disc(x + ux * rs * 0.68f, y + uy * rs * 0.68f, rs * 0.24f, hot, lit * 0.4f);
                }
            }
        }

        // ---- shard：黑曜石碎片，沿自转角的细三角，迎光边长亮，尖端一点白闪

        public static void Shard(PxPainter p, PxBit b, uint[] C, float lx, float ly, float lk)
        {
            float fa = Math.Min(1f, b.Life / 0.4f);
            float ca = (float)Math.Cos(b.A), sa = (float)Math.Sin(b.A);
            float L = Math.Max(2f, b.S), W = Math.Max(2f, L * 0.55f);
            float side = -sa * (lx - b.X) + ca * (ly - b.Y) > 0f ? 1f : -1f;
            uint rim = lk > 0.6f ? C[6] : lk > 0.3f ? C[5] : lk > 0.08f ? C[4] : C[3];
            int rimIdx = Array.IndexOf(C, rim);
            float E = L / 2f + 1.5f;
            p.Shade(b.X - E, b.Y - E, b.X + E, b.Y + E, (x, y, o) =>
            {
                float dx = x - b.X, dy = y - b.Y;
                float u = dx * ca + dy * sa, v = (-dx * sa + dy * ca) * side;
                if (u < -L / 2f - 0.4f || u > L / 2f + 0.4f) return;
                float half = ((W / 2f) * (L / 2f - u)) / L + 0.4f;
                if (Math.Abs(v) > half) return;
                o.A = fa;
                if (u > L / 2f - 1.3f && lk > 0.3f) { o.C = PxColor.White; return; }
                if (v > half - 1f) o.C = u > -L / 4f ? rim : C[Math.Max(3, rimIdx - 1)];
                else o.C = v < -half + 1f ? C[1] : C[2];
            });
            if (lk > 0.04f) p.Glow(b.X, b.Y, 3f + L * 0.6f, C[5], 0.2f * lk * fa);
        }

        // ---- Drops：墨滴，受重力飞，落地调 onLand(x,y,speed,size)

        public sealed class DropQ
        {
            public float X, Y, VX, VY, Size;
        }

        public sealed class Drops
        {
            private readonly List<DropQ> _list = new List<DropQ>();
            private readonly Func<float, float> _floor;
            private readonly Action<float, float, float, float> _onLand;
            private readonly float _g;

            public Drops(Func<float, float> floor = null, Action<float, float, float, float> onLand = null, float g = 0.8f)
            {
                _floor = floor;
                _onLand = onLand;
                _g = g;
            }

            public void Add(float x, float y, float vx, float vy, float size = 1f)
            {
                _list.Add(new DropQ { X = x, Y = y, VX = vx, VY = vy, Size = size });
            }

            public void Update(float dt)
            {
                for (int i = _list.Count - 1; i >= 0; i--)
                {
                    var d = _list[i];
                    d.VY += 950f * _g * dt;
                    d.VX -= d.VX * 0.4f * dt;
                    d.X += d.VX * dt;
                    d.Y += d.VY * dt;
                    float f = _floor != null ? _floor(d.X) : 0f;
                    if (d.VY > 0f && d.Y >= f)
                    {
                        if (_onLand != null) _onLand(d.X, f, d.VY, d.Size);
                        _list.RemoveAt(i);
                    }
                }
            }

            public void Draw(PxPainter p, uint body, uint shine)
            {
                foreach (var d in _list)
                {
                    bool up = d.VY < 0f;
                    p.Px(d.X, d.Y, body);
                    if (d.Size > 1.4f) p.Px(d.X, d.Y + (up ? 1f : -1f), body);
                    p.Px(d.X, d.Y - (d.Size > 1.4f && !up ? 1f : 0f), shine);
                }
            }
        }

        // ---- floorPool：斜看的地面暗潭，远唇受光、近唇暗，涟漪铺开，远侧一层光泽与湿边

        public sealed class Ripple
        {
            public float X, T0, Life, W;
        }

        public static void FloorPool(PxPainter p, uint[] C, float rx, float t, List<Ripple> ripples)
        {
            if (rx < 1f) return;
            float ry = rx * 0.17f + 0.6f;
            p.Shade(-rx - 3f, -ry - 2f, rx + 3f, ry + 2f, (x, y, o) =>
            {
                float dx = x / rx, dy = (y - 0.5f) / ry;
                float d = (float)Math.Sqrt(dx * dx + dy * dy);
                if (d > 1.18f) return;
                if (d > 1f)
                {
                    if (dy < 0f && d < 1.09f)
                        o.C = Math.Abs(dx) < 0.55f ? C[6] : Math.Abs(dx) < 0.85f ? C[5] : C[4];
                    else if (dy >= 0f && d < 1.09f) o.C = C[2];
                    else o.C = y > -0.5f && PxMath.Noise(x * 0.7f, 9) > 0.15f ? C[1] : 0u;
                    return;
                }
                foreach (var r in ripples)
                {
                    float age = t - r.T0;
                    float rr = age * 46f * r.W + 1f;
                    float ex = x - r.X, ey = (y - 0.5f) / 0.17f;
                    float e = (float)Math.Sqrt(ex * ex + ey * ey);
                    if (e < 1f) e = 1f;
                    float g = (float)Math.Sqrt(ex * ex + (ey / 0.17f) * (ey / 0.17f)) / e;
                    if (Math.Abs(e - rr) < 0.55f * g && age < r.Life) { o.C = age < r.Life * 0.5f ? C[4] : C[3]; return; }
                }
                if (dy < -0.55f && dy > -0.85f && PxMath.Noise(x * 0.25f + t * 1.3f, 4) > 0.2f)
                    o.C = PxMath.Noise(x * 0.6f - t * 2f, 6) > 0.55f ? C[5] : C[2];
                else if (dy < -0.35f && d > 0.72f) o.C = d > 0.9f ? C[3] : C[2];
                else o.C = d > 0.86f ? C[1] : C[0];
            });
        }
    }
}
