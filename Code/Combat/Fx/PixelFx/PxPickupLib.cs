using System;
using System.Collections.Generic;

// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 拾取物类共用件（上游 fx/pickups/_lib.js 逐函数移植）：可描边/改色/盖章的临时层 Layer、
    /// 地面阴影 shadow / blobShadow、四点星芒 twinkle / glint、无缝浮动 bob、软枕形曲面 pillow、
    /// 心形 SDF heartSdf、椭圆光池 pool、翻转金币 coin、切面宝石 gemlet、明亮式切工 brilliant、
    /// 棱柱晶体 prism、宝石光线绘制 drawGem、立厚金币 coin3d。
    /// 宝石/宝箱/光柱等配方改编自 Sprite Fusion 的开源拾取物与冰晶
    /// （https://www.spritefusion.com/pixel-art-vfx/pickup），MIT License，Copyright (c) 2026 Hugo Duprez。
    /// 上游整体：pixelfx，MIT，Copyright (c) 2026 Patch、Copyright (c) 2026 Hugo Duprez。
    /// </summary>
    public static class PxPickupLib
    {
        // ---- fit：把色阶补齐到至少 n 级（暗→亮），调用方可按 C[0]..C[n-1] 取色 ----

        /// <summary>
        /// 与上游 _lib.js 的 fit 一致：ramp 长于 n-1 时复制最亮级补齐，偏短时逐级拉伸（不做插值）。
        /// 空色阶返回 n 个纯白。
        /// </summary>
        public static uint[] Fit(IList<uint> palette, int n = 8)
        {
            var r = new List<uint>();
            if (palette != null)
                for (int i = 0; i < palette.Count; i++) r.Add(palette[i]);
            if (r.Count == 0)
            {
                var w = new uint[n];
                for (int i = 0; i < n; i++) w[i] = PxColor.White;
                return w;
            }
            if (r.Count >= n - 1)
            {
                while (r.Count < n) r.Add(r[r.Count - 1]);
                return r.ToArray();
            }
            var outp = new uint[n];
            for (int i = 0; i < n; i++)
                outp[i] = r[(int)Math.Round(i * (r.Count - 1) / (float)(n - 1))];
            return outp;
        }

        // ---- 临时层 Layer：在自己的画布里画出程序化形状，补 1px 描边、改色后盖章到主帧 ----

        /// <summary>上游 _lib.js 的 Layer：独立帧缓冲 + 画笔，支持描边、改色、按透明度盖章。</summary>
        public sealed class PxPickupLayer
        {
            public readonly int W;
            public readonly int H;
            public int Ox { get { return _f.Ox; } }
            public int Oy { get { return _f.Oy; } }
            private PxFrame _f;
            private PxPainter _q;
            private readonly uint[] _tmp;

            public PxPickupLayer(int w = 64, int h = 64)
            {
                W = w; H = h;
                _f = new PxFrame(w, h);
                _q = new PxPainter(_f);
                _tmp = new uint[w * h];
            }

            /// <summary>底层帧（chest-open 结尾消散时要逐像素取走它的颜色）。</summary>
            public PxFrame Frame { get { return _f; } }
            public uint[] Color { get { return _f.Color; } }

            /// <summary>清空本层并把左上角放到局部 (x0, y0)，返回本层画笔。</summary>
            public PxPainter Begin(float x0, float y0)
            {
                _f = new PxFrame(W, H, (int)Math.Floor(x0), (int)Math.Floor(y0));
                _q = new PxPainter(_f);
                return _q.Reset().Place(0, 0);
            }

            public int Idx(float x, float y)
            {
                int i = (int)Math.Floor(x) - _f.Ox, j = (int)Math.Floor(y) - _f.Oy;
                return i < 0 || j < 0 || i >= _f.W || j >= _f.H ? -1 : j * _f.W + i;
            }

            public uint Get(float x, float y)
            {
                int i = Idx(x, y);
                return i < 0 ? 0u : _f.Color[i];
            }

            public void Set(float x, float y, uint c)
            {
                int i = Idx(x, y);
                if (i >= 0) _f.Color[i] = c;
            }

            /// <summary>在盒内按像素中心填色：fn(x+0.5, y+0.5) 返回颜色或 0。</summary>
            public void Fill(float x0, float y0, float x1, float y1, Func<float, float, uint> fn)
            {
                for (int y = (int)Math.Floor(y0); y <= (int)Math.Ceiling(y1); y++)
                    for (int x = (int)Math.Floor(x0); x <= (int)Math.Ceiling(x1); x++)
                    {
                        uint c = fn(x + 0.5f, y + 0.5f);
                        if (c != 0u) Set(x, y, c);
                    }
            }

            /// <summary>给已画内容补一圈 1px 描边：c 可为颜色或逐格函数 (x, y, 邻色)；corners 连对角。</summary>
            public PxPickupLayer Outline(uint c, bool corners = false)
            {
                var C = _f.Color;
                int w = _f.W, h = _f.H;
                Array.Clear(_tmp, 0, _tmp.Length);
                for (int j = 0; j < h; j++)
                    for (int i = 0; i < w; i++)
                    {
                        int k = j * w + i;
                        if (C[k] != 0u) continue;
                        bool n = (i > 0 && C[k - 1] != 0u) || (i < w - 1 && C[k + 1] != 0u) ||
                                 (j > 0 && C[k - w] != 0u) || (j < h - 1 && C[k + w] != 0u);
                        if (!n && corners)
                            n = (i > 0 && j > 0 && C[k - w - 1] != 0u) || (i < w - 1 && j > 0 && C[k - w + 1] != 0u) ||
                                (i > 0 && j < h - 1 && C[k + w - 1] != 0u) || (i < w - 1 && j < h - 1 && C[k + w + 1] != 0u);
                        if (n) _tmp[k] = c;
                    }
                for (int k = 0; k < w * h; k++) if (_tmp[k] != 0u) C[k] = _tmp[k];
                return this;
            }

            /// <summary>逐像素改色：fn(x, y, c) 返回新颜色，返回 0 则保留原色。</summary>
            public PxPickupLayer Map(Func<float, float, uint, uint> fn)
            {
                var C = _f.Color;
                for (int k = 0; k < C.Length; k++)
                {
                    if (C[k] == 0u) continue;
                    uint nx = fn((k % _f.W) + _f.Ox, (float)Math.Floor((double)k / _f.W) + _f.Oy, C[k]);
                    if (nx != 0u) C[k] = nx;
                }
                return this;
            }

            /// <summary>把本层盖到 p 上，偏移 (dx, dy)、透明度 a；clip 保留 x0 ≤ x &lt; x1。</summary>
            public void Draw(PxPainter p, float dx = 0f, float dy = 0f, float a = 1f, int[] clip = null)
            {
                var C = _f.Color;
                for (int k = 0; k < C.Length; k++)
                {
                    if (C[k] == 0u) continue;
                    float x = (k % _f.W) + _f.Ox + dx;
                    if (clip != null && (x < clip[0] || x >= clip[1])) continue;
                    p.Dot(x, (float)Math.Floor((double)k / _f.W) + _f.Oy + dy, C[k], a);
                }
            }
        }

        // ---- 地面阴影 ----

        private static readonly uint ShadowCol = PxColor.Hex("#100e17");

        /// <summary>
        /// 老版地面阴影：x 居中、半宽 rx，地平线上一条实暗带、下面一条窄带，两端抖动。
        /// 物件升高时收窄 rx。
        /// </summary>
        public static void Shadow(PxPainter p, float x, float rx, float k = 1f)
        {
            if (rx < 1f) return;
            for (int row = 0; row < 2; row++)
            {
                float w = rx - row * 2;
                for (int i = (int)Math.Floor(x - w); i < (int)Math.Ceiling(x + w); i++)
                {
                    float e = Math.Abs(i + 0.5f - x) / w;
                    if (e <= 1f) p.Dot(i, row, ShadowCol, row != 0 ? k : k * (e < 0.8f ? 1f : 0.5f));
                }
            }
        }

        private static readonly uint BlobInk = PxColor.Hex("#0b0814");

        /// <summary>
        /// 柔和地面阴影：地平线上抖动的暗部，中间更满，下面再压短一行。k(0..1) 为强度；
        /// 物件升高则阴影收窄变淡。
        /// </summary>
        public static void BlobShadow(PxPainter p, float x, float rx, float k = 1f, float y = 0f)
        {
            if (rx < 0.8f || k <= 0f) return;
            for (int i = (int)Math.Floor(x - rx); i <= (int)Math.Ceiling(x + rx); i++)
            {
                float u = Math.Abs(i + 0.5f - x) / rx;
                if (u > 1f) continue;
                float a = k * (1f - u * u);
                p.Dot(i, y, BlobInk, a * 1.1f);
                if (u < 0.6f) p.Dot(i, y + 1, BlobInk, a * 0.6f);
            }
        }

        // ---- 星芒 / 高光 ----

        /// <summary>四点星芒：臂长 s（整像素），白芯、内臂亮、尖端着色。</summary>
        public static void Twinkle(PxPainter p, float x, float y, float s, uint c, uint mid = default(uint), uint core = default(uint))
        {
            s = (float)Math.Round(s);
            if (s <= 0f) return;
            if (mid == 0u) mid = c;
            if (core == 0u) core = PxColor.White;
            for (int d = 1; d <= (int)s - 1; d++)
            {
                uint k = d < s / 2f ? mid : c;
                p.Px(x + d, y, k); p.Px(x - d, y, k); p.Px(x, y + d, k); p.Px(x, y - d, k);
            }
            if (s >= 4f)
            {
                p.Px(x + 1, y + 1, c); p.Px(x - 1, y - 1, c); p.Px(x + 1, y - 1, c); p.Px(x - 1, y + 1, c);
            }
            p.Px(x, y, core);
        }

        /// <summary>四点星芒：臂长 arm 用 c，末梢稍暗、白芯、自带一圈光。</summary>
        public static void Glint(PxPainter p, float x, float y, float arm, uint c, float k = 0.4f, uint tip = default(uint))
        {
            if (tip == 0u) tip = PxColor.Scale(c, 0.8f);
            int n = (int)Math.Round(arm), X = (int)Math.Floor(x), Y = (int)Math.Floor(y);
            if (n < 0) return;
            for (int d = 1; d <= n; d++)
            {
                uint cc = d == n && n > 1 ? tip : c;
                p.Px(X + d, Y, cc); p.Px(X - d, Y, cc); p.Px(X, Y + d, cc); p.Px(X, Y - d, cc);
            }
            p.Px(X, Y, n > 0 ? PxColor.White : c);
            p.Glow(x + 0.5f, y + 0.5f, 3f + n * 2.5f, c, k);
        }

        /// <summary>椭圆光池（贴地一摊光）：中心 k 满、向边缘衰减。</summary>
        public static void Pool(PxPainter p, float x, float y, float rx, float ry, uint c, float k)
        {
            if (k <= 0.004f || rx < 1f) return;
            p.Shade(x - rx, y - ry, x + rx, y + ry, (px, py, o) =>
            {
                float dx = (px - x) / rx, dy = (py - y) / ry, d = dx * dx + dy * dy;
                if (d >= 1f) return;
                float f = 1f - (float)Math.Sqrt(d);
                o.L = c;
                o.K = f * f * k;
            });
        }

        // ---- cycle：循环里每颗粒子按自己的相位出生，无缝重复 ----

        /// <summary>
        /// 对应上游 core/particles.js 的 cycle：粒子 i 在自己的相位出生，活 life 秒；
        /// 每次存活调用 fn(age, life, r, i)，r 是该粒子固定的随机流。
        /// </summary>
        public static void Cycle(float t, float period, int count, int seed, float life,
            Action<float, float, PxMath.Rng, int> fn)
        {
            for (int i = 0; i < count; i++)
            {
                var g = PxArt.RngOf(seed, i, 911);
                float born = g.Next() * period;
                float age = PxMath.Wrap(t - born, period);
                for (; age < life; age += period) fn(age, life, PxArt.RngOf(seed, i), i);
            }
        }

        /// <summary>
        /// 可变寿命重载：life 由该粒子的固定随机流 g 现取（对应上游 cycle 的 life 为函数），
        /// 其余与固定寿命版一致。
        /// </summary>
        public static void Cycle(float t, float period, int count, int seed, Func<PxMath.Rng, float> life,
            Action<float, float, PxMath.Rng, int> fn)
        {
            for (int i = 0; i < count; i++)
            {
                var g = PxArt.RngOf(seed, i, 911);
                float born = g.Next() * period;
                float L = life(g);
                float age = PxMath.Wrap(t - born, period);
                for (; age < L; age += period) fn(age, L, PxArt.RngOf(seed, i), i);
            }
        }

        // ---- 抛体轨迹：fly / flyV（上游 core/particles.js 同名纯函数）----

        /// <summary>
        /// 从 (x, y) 以 (vx, vy) 抛出，重力 g（px/s²，向下为正）、线性阻力 drag(1/s)；返回 t 时刻位置 [x, y]。
        /// </summary>
        public static float[] Fly(float x, float y, float vx, float vy, float t, float g = 0f, float drag = 0f)
        {
            if (drag <= 0f) return new[] { x + vx * t, y + vy * t + 0.5f * g * t * t };
            float f = (1f - (float)Math.Exp(-drag * t)) / drag, vt = g / drag;
            return new[] { x + vx * f, y + vt * t + (vy - vt) * f };
        }

        /// <summary>t 时刻的速度 [vx, vy]，用于拖尾沿线朝向。</summary>
        public static float[] FlyV(float vx, float vy, float t, float g = 0f, float drag = 0f)
        {
            if (drag <= 0f) return new[] { vx, vy + g * t };
            float e = (float)Math.Exp(-drag * t), vt = g / drag;
            return new[] { vx * e, vt + (vy - vt) * e };
        }

        // ---- 无缝浮动 ----

        /// <summary>循环相位 ph(0..1) 里上下浮动的像素偏移，一个循环 n 次。</summary>
        public static float Bob(float ph, float amp, float n = 1f, float off = 0f)
        {
            return -amp * (float)Math.Sin((ph * n + off) * PxMath.TAU);
        }

        // ---- 软枕形曲面 pillow ----

        /// <summary>pillow 的光照与切角选项。</summary>
        public sealed class PillowOpts
        {
            public float Bevel = 3f;
            public float[] Light = new[] { -0.5f, -0.6f, 0.62f };
            public Func<float, float, bool> Clip;
        }

        /// <summary>
        /// 按有符号距离 sdf(x, y)（负在内部）在层 L 里填一个鼓包：中部平、边缘 bevel 宽倒角；
        /// color(b, e, x, y) 拿到光照 b（背光 -0.3 .. 受光 1，平面 0.62）与到边缘的深度 e(px)；
        /// clip(x, y) 返回 true 的像素直接挖掉，不参与着色。
        /// </summary>
        public static void Pillow(PxPickupLayer L, float x0, float y0, float x1, float y1,
            Func<float, float, float> sdf, Func<float, float, float, float, uint> color, PillowOpts o = null)
        {
            var opt = o ?? new PillowOpts();
            float bevel = opt.Bevel;
            float lx = opt.Light[0], ly = opt.Light[1], lz = opt.Light[2];
            L.Fill(x0, y0, x1, y1, (x, y) =>
            {
                float d = sdf(x, y);
                if (d > 0f || (opt.Clip != null && opt.Clip(x, y))) return 0u;
                float e = -d;
                float gx = sdf(x + 0.5f, y) - sdf(x - 0.5f, y);
                float gy = sdf(x, y + 0.5f) - sdf(x, y - 0.5f);
                float gl = (float)Math.Sqrt(gx * gx + gy * gy);
                if (gl < 1e-6f) gl = 1f;
                gx /= gl; gy /= gl;
                float k = Math.Max(0f, 1f - e / bevel) * 1.25f;
                float sn = (float)Math.Sin(k), cs = (float)Math.Cos(k);
                return color(gx * sn * lx + gy * sn * ly + cs * lz, e, x, y);
            });
        }

        // ---- 心形 SDF ----

        /// <summary>
        /// 经典六次心形曲线：半宽 w 居中在 (cx, cy)，h 为高（默认同宽），返回近似有符号距离(px)。
        /// </summary>
        public static float HeartSdf(float x, float y, float cx, float cy, float w, float h = -1f)
        {
            if (h < 0f) h = w;
            float S = w / 1.14f, X = (x - cx) / S, Y = -(y - cy) / (h / 1.14f) + 0.12f;
            float q = X * X + Y * Y - 1f, f = q * q * q - X * X * Y * Y * Y;
            float gx = 6f * X * q * q - 2f * X * Y * Y * Y;
            float gy = 6f * Y * q * q - 3f * X * X * Y * Y;
            return f / Math.Max((float)Math.Sqrt(gx * gx + gy * gy), 0.6f) * S;
        }

        // ---- 切面几何：宝石平面 / 实体 ----

        /// <summary>宝石切面平面：n 为外法向单位向量（y 上、z 朝观者），d 为截距，kind 为面型。</summary>
        public struct GemPlane
        {
            public float Nx, Ny, Nz, D;
            public int Kind;
        }

        /// <summary>一颗切工宝石：切面平面表、半径 r、台面顶 top、亭底 bottom。</summary>
        public sealed class GemSolid
        {
            public List<GemPlane> Planes = new List<GemPlane>();
            public float R, Top, Bottom;
        }

        /// <summary>
        /// 明亮式切工：台面、冠面、薄腰棱、亭面收到底尖；n 为一圈面数（默认 8）。
        /// </summary>
        public static GemSolid Brilliant(float r = 7.5f, float crown = 3.6f, float table = 0.52f,
            float pavilion = 8f, float girdle = 0.8f, int n = 8)
        {
            var planes = new List<GemPlane>();
            planes.Add(new GemPlane { Nx = 0f, Ny = 1f, Nz = 0f, D = crown + girdle / 2f, Kind = 0 });
            float cs = (float)Math.Atan2(crown, r * (1f - table));
            float ps = (float)Math.Atan2(pavilion, r);
            for (int i = 0; i < n * 2; i++)
            {
                float a = (i * (float)Math.PI) / n, half = i % 2;
                float c = half != 0 ? Math.Min(1.45f, cs + 0.22f) : cs;
                float pv = half != 0 ? ps - 0.1f : ps;
                // 冠面：主面与腰棱间更陡的副面
                planes.Add(new GemPlane
                {
                    Nx = (float)Math.Sin(c) * (float)Math.Cos(a),
                    Ny = (float)Math.Cos(c),
                    Nz = (float)Math.Sin(c) * (float)Math.Sin(a),
                    D = r * (float)Math.Sin(c) * (half != 0 ? 1.012f : 1f) + (girdle / 2f) * (float)Math.Cos(c),
                    Kind = half != 0 ? 2 : 1
                });
                // 腰棱：一圈薄直立面
                planes.Add(new GemPlane
                {
                    Nx = (float)Math.Cos(a), Ny = 0f, Nz = (float)Math.Sin(a),
                    D = r, Kind = 3
                });
                // 亭面：收到底尖的主面与腰棱间更浅的副面
                planes.Add(new GemPlane
                {
                    Nx = (float)Math.Sin(pv) * (float)Math.Cos(a),
                    Ny = -(float)Math.Cos(pv),
                    Nz = (float)Math.Sin(pv) * (float)Math.Sin(a),
                    D = r * (float)Math.Sin(pv) * (half != 0 ? 1.03f : 1f) + (girdle / 2f) * (float)Math.Cos(pv),
                    Kind = half != 0 ? 5 : 4
                });
            }
            return new GemSolid { Planes = planes, R = r, Top = crown + girdle / 2f, Bottom = pavilion + girdle / 2f };
        }

        /// <summary>
        /// n 棱柱晶体：内切圆 r、半高 half，顶尖高 top、底尖高 bottom；面型 kind 6 柱身、7 顶冠、8 底尖。
        /// </summary>
        public static GemSolid Prism(float r = 4.6f, float half = 5.5f, float top = 7.5f, float bottom = 6f, int n = 6)
        {
            var planes = new List<GemPlane>();
            float ct = (float)Math.Atan2(top, r), cb = (float)Math.Atan2(bottom, r);
            for (int i = 0; i < n; i++)
            {
                float a = (i * PxMath.TAU) / n;
                planes.Add(new GemPlane { Nx = (float)Math.Cos(a), Ny = 0f, Nz = (float)Math.Sin(a), D = r, Kind = 6 });
                planes.Add(new GemPlane
                {
                    Nx = (float)Math.Sin(ct) * (float)Math.Cos(a), Ny = (float)Math.Cos(ct), Nz = (float)Math.Sin(ct) * (float)Math.Sin(a),
                    D = (float)Math.Sin(ct) * r + (float)Math.Cos(ct) * half, Kind = 7
                });
                planes.Add(new GemPlane
                {
                    Nx = (float)Math.Sin(cb) * (float)Math.Cos(a), Ny = -(float)Math.Cos(cb), Nz = (float)Math.Sin(cb) * (float)Math.Sin(a),
                    D = (float)Math.Sin(cb) * r + (float)Math.Cos(cb) * half, Kind = 8
                });
            }
            return new GemSolid { Planes = planes, R = r / (float)Math.Cos(Math.PI / n), Top = half + top, Bottom = half + bottom };
        }

        // ---- 金币：翻转 coin / 立厚 coin3d ----

        /// <summary>
        /// 一枚半径 r 翻转的金币：绕屏幕角 ax 方向的轴转 spin，侧转时露出币边。左上打光，
        /// 一圈亮边围着盘面、盘面上有一道高光；C 为 8 级金色阶。snap 把中心对齐像素角（偶数尺寸）。
        /// </summary>
        public static void Coin(PxPickupLayer L, PxPainter p, float x, float y, float r, float ax, float spin,
            uint[] C, bool white = false, float a = 1f, bool snap = true)
        {
            float X = snap ? (float)Math.Round(x) : x, Y = snap ? (float)Math.Round(y) : y;
            float cs = (float)Math.Cos(spin), sn = (float)Math.Sin(spin);
            float b = Math.Max(0.5f, r * Math.Abs(cs));
            float th = 1.2f * sn * Math.Sign(cs >= 0 ? 1 : -1);
            float ca = (float)Math.Cos(ax), sa = (float)Math.Sin(ax);
            float face = Math.Abs(cs), R = (int)Math.Ceiling(r) + 2;
            L.Begin((float)Math.Floor(X) - R, (float)Math.Floor(Y) - R);
            L.Fill((float)Math.Floor(X) - R, (float)Math.Floor(Y) - R, (float)Math.Floor(X) + R, (float)Math.Floor(Y) + R, (px, py) =>
            {
                float dx = px - X, dy = py - Y, u = dx * ca + dy * sa, w = -dx * sa + dy * ca;
                float ef = (float)Math.Sqrt((u / r) * (u / r) + (w / b) * (w / b));
                float er = (float)Math.Sqrt((u / r) * (u / r) + ((w - th) / b) * ((w - th) / b));
                if (white && (ef <= 1f || er <= 1f)) return PxColor.White;
                if (ef <= 1f)
                {
                    // 盘面自身参考系：凸起边圈、圈内凹槽、带高光的凸起盘面
                    float lit = -(dx * 0.62f + dy * 0.78f) / Math.Max(1f, (float)Math.Sqrt(dx * dx + dy * dy));
                    int dim = face < 0.45f ? 1 : 0;
                    if (b < 1.1f) return lit > 0f ? C[6] : C[4];
                    if (ef > 0.72f) return C[(lit > 0.3f ? 6 : lit > -0.35f ? 5 : 3) - dim];
                    if (b > 2.2f && ef > 0.42f) return C[(lit > 0.2f ? 4 : 5) - dim];
                    if (face > 0.6f && lit > 0.5f) return C[7];
                    return C[5 - dim];
                }
                if (er <= 1f) return Math.Abs(w - th) < Math.Abs(w) ? C[2] : C[3];
                return 0u;
            });
            L.Outline(C[1]).Draw(p, 0f, 0f, a);
        }

        /// <summary>
        /// 一颗小切面宝石，按角 ang（屏幕弧度）转过：台面下接尖亭面，左上打光，台面上一道白高光；
        /// G 为暗→亮色阶（6 级以上）。
        /// </summary>
        public static void Gemlet(PxPickupLayer L, PxPainter p, float x, float y, float r, float ang,
            uint[] G, bool white = false, float a = 1f)
        {
            float X = (float)Math.Round(x), Y = (float)Math.Round(y);
            float ca = (float)Math.Cos(ang), sa = (float)Math.Sin(ang);
            int n = G.Length, R = (int)Math.Ceiling(r * 1.4f) + 2;
            float ct = r * 0.75f, tw = r * 0.5f, pv = r * 1.3f;
            L.Begin(X - R, Y - R);
            L.Fill(X - R, Y - R, X + R - 1, Y + R - 1, (px, py) =>
            {
                float dx = px - X, dy = py - Y, u = dx * ca + dy * sa, w = -dx * sa + dy * ca;
                int facet;
                if (w < 0f)
                {
                    if (w < -ct || Math.Abs(u) > r - ((-w) / ct) * (r - tw)) return 0u;
                    facet = w < -ct * 0.45f && Math.Abs(u) < tw * 0.95f ? 0 : u < 0f ? 1 : 2;
                }
                else
                {
                    if (w > pv || Math.Abs(u) > r * (1f - w / pv)) return 0u;
                    facet = Math.Abs(u) < 0.5f ? 4 : u < 0f ? 3 : 5;
                }
                if (white) return PxColor.White;
                // 各面法向随宝石转，光来自屏幕左上
                var N = new[,] { { 0, -1 }, { -0.7f, -0.7f }, { 0.7f, -0.7f }, { -0.6f, 0.8f }, { 0, 1 }, { 0.6f, 0.8f } };
                float nx = N[facet, 0] * ca - N[facet, 1] * sa;
                float ny = N[facet, 0] * sa + N[facet, 1] * ca;
                float l = -(nx * 0.62f + ny * 0.78f);
                if (facet == 0 && l > 0.3f && u < 0f) return PxColor.White;
                return l > 0.6f ? G[n - 1] : l > 0.2f ? G[n - 2] : l > -0.2f ? G[n - 3] : l > -0.6f ? G[n - 4] : G[n - 5];
            });
            L.Outline(G[0]).Draw(p, 0f, 0f, a);
        }

        /// <summary>drawGem 的选项：俯角 tilt、纯白剪影 white、透明度 a、描边棱边 edges、亮度增益 gain。</summary>
        public sealed class GemDrawOpts
        {
            public float Tilt = 0.32f;
            public bool White = false;
            public float A = 1f;
            public bool Edges = true;
            public float Gain = 1f;
        }

        /// <summary>
        /// 把宝石 g 绕立轴转 spin（弧度），腰棱中心放在 (x, y)，略俯视（tilt）画进层 L，补暗描边。
        /// 冠面吃左上光，亭面透出从石内反弹的光。C 为暗→亮 8 级阶。返回最亮点 { X, Y, K }。
        /// </summary>
        public static float[] DrawGem(PxPickupLayer L, PxPainter p, GemSolid g, float x, float y, float spin,
            uint[] C, GemDrawOpts o = null)
        {
            var opt = o ?? new GemDrawOpts();
            float cs = (float)Math.Cos(spin), sn = (float)Math.Sin(spin);
            float ct = (float)Math.Cos(opt.Tilt), st = (float)Math.Sin(opt.Tilt);
            // 旋转后的平面表
            var P = new List<GemPlane>();
            foreach (var q in g.Planes)
                P.Add(new GemPlane
                {
                    Nx = q.Nx * cs - q.Nz * sn,
                    Ny = q.Ny,
                    Nz = q.Nx * sn + q.Nz * cs,
                    D = q.D,
                    Kind = q.Kind
                });
            // 光来自左上、略靠前；视线沿俯角 z 轴向下
            float Lx = -0.55f, Ly = 0.72f, Lz = 0.42f;
            var D = new[] { 0f, -st, -ct };
            var V = new[] { 0f, st, ct };
            float Hl = (float)Math.Sqrt((Lx + V[0]) * (Lx + V[0]) + (Ly + V[1]) * (Ly + V[1]) + (Lz + V[2]) * (Lz + V[2]));
            var H = new[] { (Lx + V[0]) / Hl, (Ly + V[1]) / Hl, (Lz + V[2]) / Hl };
            int X = (int)Math.Round(x), Y = (int)Math.Round(y);
            int R = (int)Math.Ceiling(g.R) + 2;
            int top = (int)Math.Ceiling(g.Top + 2), bot = (int)Math.Ceiling(g.Bottom + 2);
            float best = -1f, bx = X, by = Y;
            var ids = new Dictionary<int, int>();
            L.Begin(X - R, Y - top);
            L.Fill(X - R, Y - top, X + R, Y + bot, (px, py) =>
            {
                float sx = px - X, sy = -(py - Y);
                // 过该像素的光线：起点在屏幕平面，沿视线轴直射
                var o = new[] { sx, sy * ct, -sy * st };
                float t0 = -1e9f, t1 = 1e9f;
                GemPlane? hit = null;
                foreach (var q in P)
                {
                    float nd = q.Nx * D[0] + q.Ny * D[1] + q.Nz * D[2];
                    float no = q.Nx * o[0] + q.Ny * o[1] + q.Nz * o[2];
                    if (Math.Abs(nd) < 1e-6f)
                    {
                        if (no > q.D) return 0u;
                        continue;
                    }
                    float tt = (q.D - no) / nd;
                    if (nd < 0f) { if (tt > t0) { t0 = tt; hit = q; } }
                    else if (tt < t1) t1 = tt;
                }
                if (hit == null || t0 > t1) return 0u;
                var h = hit.Value;
                if (opt.White) return PxColor.White;
                int id = P.IndexOf(h);
                ids.Add(((int)Math.Floor(px) + 500) * 1000 + (int)Math.Floor(py) + 500, id);
                float nx = h.Nx, ny = h.Ny, nz = h.Nz;
                bool pav = h.Kind == 4 || h.Kind == 5 || h.Kind == 8;
                // 亭面透出从冠面射入又反弹的光：翻转其法向
                float mx = nx, my = pav ? -ny * 0.6f : ny, mz = nz;
                float ml = (float)Math.Sqrt(mx * mx + my * my + mz * mz);
                float lam = Math.Max(0f, (mx * Lx + my * Ly + mz * Lz) / ml);
                float spec = (float)Math.Pow(Math.Max(0f, (mx * H[0] + my * H[1] + mz * H[2]) / ml), 18);
                float b;
                if (pav) b = 0.02f + 0.72f * (float)Math.Pow(lam, 2.4);
                else if (h.Kind == 3) b = 0.12f + 0.4f * lam;
                else b = 0.04f + 0.66f * (float)Math.Pow(lam, 1.8);
                // 晶体柱身按光的水平方向受光，顶冠从上方吃光
                if (h.Kind == 6) b = 0.16f + 0.66f * (float)Math.Pow(Math.Max(0f, (nx * Lx + nz * Lz) / (float)Math.Sqrt(Lx * Lx + Lz * Lz)), 1.3);
                else if (h.Kind == 7) b = 0.22f + 0.62f * (float)Math.Pow(lam, 1.2);
                // 断口露出石内粗糙的亮面；崩碴是小而糙的切面
                else if (h.Kind == 9) b = 0.62f + 0.25f * lam;
                else if (h.Kind == 10) b = 0.3f + 0.5f * lam + (PxMath.Rand((int)Math.Floor(px - X), (int)Math.Floor(py - Y), 43) - 0.5f) * 0.08f;
                if (h.Kind != 9) b *= opt.Gain;
                if (h.Kind == 0) b -= 0.04f;
                float s = b + spec * 0.6f;
                if (s > best) { best = s; bx = px; by = py; }
                if (spec > 0.8f) return pav ? C[6] : PxColor.White;
                return C[Math.Max(1, Math.Min(6, (int)Math.Round(1 + s * 5.6f)))];
            });
            // 棱边：两切面相接处亭边压暗、冠脊提亮半档
            if (!opt.White && opt.Edges)
            {
                var outp = new List<float[]>();
                foreach (var kv in ids)
                {
                    int key = kv.Key, id = kv.Value;
                    int kx = (int)Math.Floor(key / 1000f), ky = key - kx * 1000;
                    float ex = kx - 500, ey = ky - 500;
                    int r; ids.TryGetValue(key + 1000, out r);
                    int d; ids.TryGetValue(key + 1, out d);
                    bool mr = ids.ContainsKey(key + 1000) && r != id;
                    bool md = ids.ContainsKey(key + 1) && d != id;
                    if (!mr && !md) continue;
                    uint c = L.Get(ex, ey) >>> 0;
                    int ci = -1;
                    for (int z = 0; z < C.Length; z++) if ((C[z] >>> 0) == c) { ci = z; break; }
                    bool pavE = P[id].Kind == 4 || P[id].Kind == 5 || P[id].Kind == 8;
                    if (ci > 0)
                        outp.Add(new[] { ex, ey, pavE ? C[Math.Max(1, ci - 1)] : C[Math.Min(7, ci + 1)] });
                }
                foreach (var e in outp) L.Set(e[0], e[1], (uint)e[2]);
            }
            L.Outline(C[0]).Draw(p, 0f, 0f, opt.A);
            return new[] { bx, by, best };
        }

        /// <summary>coin3d 选项：透明度 a、纯白剪影 white。</summary>
        public sealed class Coin3dOpts
        {
            public float A = 1f;
            public bool White = false;
        }

        /// <summary>
        /// 一枚立厚金币绕立轴翻转：半径 r、厚 th、转角 theta（0 正对观者）。每行压出盘面
        /// （按 cos theta 压扁、凸起边圈、凹槽、浮雕星）与旁侧齿纹边带（th|sin theta| 宽）。
        /// 左上打光，正对光时盘面闪白。C 为 8 级阶。返回闪光强度 0..1。
        /// </summary>
        public static float Coin3d(PxPickupLayer L, PxPainter p, float x, float y, float r, float th, float theta,
            uint[] C, Coin3dOpts o = null)
        {
            var opt = o ?? new Coin3dOpts();
            float ct = (float)Math.Cos(theta), st = (float)Math.Sin(theta);
            float sg = ct < 0f ? -1f : 1f, act = Math.Abs(ct), ast = Math.Abs(st);
            float xc = (th / 2f) * st * sg, nfx = st * sg;
            float Lx = -0.55f, Ly = 0.45f, Lz = 0.7f, Ln = (float)Math.Sqrt(Lx * Lx + Ly * Ly + Lz * Lz);
            // 盘面法向保持水平，正对光的水平方向时闪光
            float lam = (nfx * Lx + act * Lz) / Ln;
            float Hx = Lx / Ln, Hz = Lz / Ln + 1f, Hn = (float)Math.Sqrt(Hx * Hx + Hz * Hz);
            int baseK = Math.Max(2, Math.Min(5, (int)Math.Round(2 + lam * 3.2f)));
            int X = (int)Math.Round(x), Y = (int)Math.Round(y), B = (int)Math.Ceiling(r + th) + 2;
            float flash = 0f;
            L.Begin(X - B, Y - B);
            L.Fill(X - B, Y - B, X + B, Y + B, (px, py) =>
            {
                float sx = px - X, sy = -(py - Y);
                if (Math.Abs(sy) > r) return 0u;
                float s = (float)Math.Sqrt(1 - (sy / r) * (sy / r));
                float hw = r * s * act;
                float xr = -(st < 0f ? -1f : 1f) * s * r * ct;
                float rw = (th / 2f) * ast;
                if (opt.White && (Math.Abs(sx - xc) <= hw || Math.Abs(sx - xr) <= rw + 0.05f)) return PxColor.White;
                if (Math.Abs(sx - xc) <= hw && act > 0.08f)
                {
                    // 盘面：反压扁到盘面自身坐标
                    float fx = (sx - xc) / act, fy = sy;
                    float d = (float)Math.Sqrt(fx * fx + fy * fy) / r;
                    // 跨盘的一道弧线随翻转扫过盘面，把闪光带出来
                    float tx = nfx + (fx / r) * 0.3f * act;
                    float sp = (float)Math.Pow(Math.Max(0f, (tx * Hx + act * Hz) / Hn / Math.Max(0f, (float)Math.Sqrt(tx * tx + act * act))), 130);
                    if (sp > flash) flash = sp;
                    // 整档浮雕，各角度都显形：凸起边圈左上受光、凹槽、带亮暗面的凸起菱
                    float lit = (-fx * 0.6f + fy * 0.8f) / Math.Max(0.5f, (float)Math.Sqrt(fx * fx + fy * fy));
                    int k;
                    if (d > 0.76f) k = baseK + (lit > 0.75f ? 2 : lit > 0.3f ? 1 : lit < -0.35f ? -1 : 0);
                    else
                    {
                        float q = (Math.Abs(fx) + Math.Abs(fy)) / (r * 0.52f);
                        k = q >= 1 ? baseK - 1 : q < 0.45f ? baseK + 1 : fx <= 0f && fy >= 0f ? baseK + 1 : fx > 0f && fy < 0f ? baseK - 2 : baseK;
                    }
                    if (sp > 0.5f) return sp > 0.8f ? PxColor.White : C[Math.Min(7, k + 2)];
                    return C[Math.Max(2, Math.Min(6, k))];
                }
                if (Math.Abs(sx - xr) <= rw + 0.05f)
                {
                    // 齿纹边：带上横沟，按边面自身法向受光
                    float cphi = xr < 0f ? -s : s;
                    float nnx = cphi * ct, nny = sy / r, nnz = -cphi * st;
                    float l = (nnx * Lx + nny * Ly + nnz * Lz) / Ln;
                    int groove = (int)Math.Floor((Math.Asin(sy / r) + Math.PI) * 9) % 2;
                    bool edge = Math.Abs(sx - xr) > rw - 0.6f && Math.Sign(sx - xr) == Math.Sign(xc - xr);
                    return C[Math.Max(1, Math.Min(6, (int)Math.Round(2.6f + l * 2.6f) - groove + (edge ? 1 : 0)))];
                }
                return 0u;
            });
            L.Outline(C[1]).Draw(p, 0f, 0f, opt.A);
            return flash;
        }
    }
}
