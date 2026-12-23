using System;

// 移植自 pixelfx（MIT，© 2026 Patch、© 2026 Hugo Duprez；sim 与部分特效改编自 Sprite Fusion，© 2026 Hugo Duprez）。
namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// pixelfx 画笔移植：效果在自己的局部坐标里画，画笔负责定位、镜像、旋转，把像素落到帧上。
    /// color 走有序抖动淡出（4×4 Bayer），light 是纯加色，两者最后一起合成。
    /// </summary>
    public sealed class PxPainter
    {
        private static readonly float[] Bayer =
        {
            0.5f / 16f, 8.5f / 16f, 2.5f / 16f, 10.5f / 16f,
            12.5f / 16f, 4.5f / 16f, 14.5f / 16f, 6.5f / 16f,
            3.5f / 16f, 11.5f / 16f, 1.5f / 16f, 9.5f / 16f,
            15.5f / 16f, 7.5f / 16f, 13.5f / 16f, 5.5f / 16f
        };

        private PxFrame _f;
        private int _w, _h, _ox, _oy;
        private uint[] _c, _l;

        public float Tx, Ty;
        public float Fx;
        public float Cs, Sn;
        public float Fade;
        public float LightK;

        public PxPainter(PxFrame frame)
        {
            _f = frame;
            Reset();
        }

        public PxFrame Frame { get { return _f; } }
        public int W { get { return _w; } }
        public int H { get { return _h; } }

        /// <summary>重新读帧并清掉定位、淡出与光强。</summary>
        public PxPainter Reset()
        {
            _w = _f.W;
            _h = _f.H;
            _ox = _f.Ox;
            _oy = _f.Oy;
            _c = _f.Color;
            _l = _f.Light;
            Tx = 0f; Ty = 0f; Fx = 1f; Cs = 1f; Sn = 0f;
            Fade = 1f;
            LightK = 1f;
            return this;
        }

        /// <summary>把效果原点放到 (x, y)，flip 时水平镜像，angle 为弧度旋转。</summary>
        public PxPainter Place(float x, float y, bool flip = false, float angle = 0f)
        {
            Tx = x;
            Ty = y;
            Fx = flip ? -1f : 1f;
            Cs = (float)Math.Cos(angle);
            Sn = (float)Math.Sin(angle);
            return this;
        }

        // ---- 局部 ↔ 屏幕

        public float ToX(float x, float y) { return Tx + x * Fx * Cs - y * Sn; }
        public float ToY(float x, float y) { return Ty + x * Fx * Sn + y * Cs; }
        public float FromX(float sx, float sy) { float dx = sx - Tx, dy = sy - Ty; return (dx * Cs + dy * Sn) * Fx; }
        public float FromY(float sx, float sy) { float dx = sx - Tx, dy = sy - Ty; return -dx * Sn + dy * Cs; }

        public int CellX(float x, float y)
        {
            return (int)Math.Floor(ToX((float)Math.Floor(x) + 0.5f, (float)Math.Floor(y) + 0.5f));
        }

        public int CellY(float x, float y)
        {
            return (int)Math.Floor(ToY((float)Math.Floor(x) + 0.5f, (float)Math.Floor(y) + 0.5f));
        }

        // ---- 原始写入（屏幕像素）

        public void Put(int sx, int sy, uint c, float a = 1f)
        {
            if (c == 0u) return;
            a *= Fade;
            if (a < 1f && a <= Bayer[((sy & 3) << 2) | (sx & 3)]) return;
            int x = sx - _ox, y = sy - _oy;
            if (x < 0 || y < 0 || x >= _w || y >= _h) return;
            _c[y * _w + x] = c;
        }

        public void Add(int sx, int sy, uint c, float k = 1f)
        {
            k *= Fade * LightK;
            if (k <= 0.004f) return;
            int x = sx - _ox, y = sy - _oy;
            if (x < 0 || y < 0 || x >= _w || y >= _h) return;
            int i = y * _w + x;
            uint d = _l[i];
            int r = Math.Min(255, (int)(d & 255u) + (int)((c & 255u) * k));
            int g = Math.Min(255, (int)((d >> 8) & 255u) + (int)(((c >> 8) & 255u) * k));
            int b = Math.Min(255, (int)((d >> 16) & 255u) + (int)(((c >> 16) & 255u) * k));
            _l[i] = (255u << 24) | ((uint)b << 16) | ((uint)g << 8) | (uint)r;
        }

        public void BlendPx(int sx, int sy, uint c, float a)
        {
            a *= Fade;
            if (c == 0u || a <= 0.004f) return;
            int x = sx - _ox, y = sy - _oy;
            if ((uint)x >= (uint)_w || (uint)y >= (uint)_h) return;
            int i = y * _w + x;
            uint d = _c[i];
            int da = (int)(d >> 24);
            // 快路径①：底为空 → 直接落色（等价于 k=1 的混合结果）
            if (da == 0)
            {
                _c[i] = ((uint)(a * 255f) << 24) | (c & 0xFFFFFFu);
                return;
            }
            // 快路径②：全不透明覆盖 → 直接落色
            if (a >= 0.999f)
            {
                _c[i] = 0xFF000000u | (c & 0xFFFFFFu);
                return;
            }
            float daf = da * (1f / 255f);
            float oa = a + daf * (1f - a);
            float k = a / oa;
            // 内联三通道混合（不捕闭包：逐像素调用量级 1e5/帧，局函闭包会带来可观的分配与调用开销）
            float ik = 1f - k;
            int r = (int)((c & 255u) * k + (d & 255u) * ik) & 255;
            int g = (int)(((c >> 8) & 255u) * k + ((d >> 8) & 255u) * ik) & 255;
            int b = (int)(((c >> 16) & 255u) * k + ((d >> 16) & 255u) * ik) & 255;
            _c[i] = ((uint)((int)(oa * 255f) & 255) << 24) | ((uint)b << 16) | ((uint)g << 8) | (uint)r;
        }

        /// <summary>
        /// 批量混合一段同色同 alpha 的水平像素（屏幕坐标，含端点；自动裁剪到帧内）。
        /// 给程序化块面/环带/三角的逐行填充用：把 alpha/Fade 与通道拆分提到行外，内层只做逐像素混合。
        /// </summary>
        public void BlendSpan(int sx0, int sx1, int sy, uint c, float a)
        {
            if (sx1 < sx0) return;
            a *= Fade;
            if (c == 0u || a <= 0.004f) return;
            int y = sy - _oy;
            if ((uint)y >= (uint)_h) return;
            int x0 = sx0 - _ox, x1 = sx1 - _ox;
            if (x1 < 0 || x0 >= _w) return;
            if (x0 < 0) x0 = 0;
            if (x1 >= _w) x1 = _w - 1;
            uint[] buf = _c;
            int row = y * _w;
            int cr = (int)(c & 255u), cg = (int)((c >> 8) & 255u), cb = (int)((c >> 16) & 255u);
            uint cRGB = c & 0xFFFFFFu;
            int a8 = (int)(a * 255f);
            bool opaque = a >= 0.999f;
            float om = 1f - a;
            for (int x = x0; x <= x1; x++)
            {
                int i = row + x;
                uint d = buf[i];
                int da = (int)(d >> 24);
                if (da == 0)
                {
                    buf[i] = ((uint)(a8 & 255) << 24) | cRGB;
                    continue;
                }
                if (opaque)
                {
                    buf[i] = 0xFF000000u | cRGB;
                    continue;
                }
                float daf = da * (1f / 255f);
                float oa = a + daf * om;
                float k = a / oa;
                float ik = 1f - k;
                int r = (int)(cr * k + (d & 255u) * ik) & 255;
                int g = (int)(cg * k + ((d >> 8) & 255u) * ik) & 255;
                int b = (int)(cb * k + ((d >> 16) & 255u) * ik) & 255;
                buf[i] = ((uint)((int)(oa * 255f) & 255) << 24) | ((uint)b << 16) | ((uint)g << 8) | (uint)r;
            }
        }

        public void Blend(float x, float y, uint c, float a)
        {
            BlendPx(CellX(x, y), CellY(x, y), c, a);
        }

        public void Px(float x, float y, uint c)
        {
            Put(CellX(x, y), CellY(x, y), c, 1f);
        }

        public void Dot(float x, float y, uint c, float a = 1f)
        {
            if (a > 0f) Put(CellX(x, y), CellY(x, y), c, a);
        }

        /// <summary>实心矩形（局部坐标：左上角 + 宽高；宽高为负时向后取整，与上游 rect 的取整一致）。</summary>
        public void Rect(float x, float y, float w, float h, uint c, float a = 1f)
        {
            int x0 = (int)Math.Round(x), y0 = (int)Math.Round(y);
            int x1 = (int)Math.Round(x + w), y1 = (int)Math.Round(y + h);
            if (x1 < x0) { int t = x0; x0 = x1; x1 = t; }
            if (y1 < y0) { int t = y0; y0 = y1; y1 = t; }
            for (int yy = y0; yy < y1; yy++)
                for (int xx = x0; xx < x1; xx++) Put(CellX(xx, yy), CellY(xx, yy), c, a);
        }

        public void Light(float x, float y, uint c, float k = 1f)
        {
            Add(CellX(x, y), CellY(x, y), c, k);
        }

        /// <summary>遍历局部盒 [x0,x1]×[y0,y1] 覆盖到的屏幕像素中心，回调拿到局部坐标与屏幕坐标。</summary>
        public void Each(float x0, float y0, float x1, float y1, Action<float, float, int, int> fn)
        {
            float ax = float.MaxValue, bx = float.MinValue, ay = float.MaxValue, by = float.MinValue;
            for (int k = 0; k < 4; k++)
            {
                float x = (k & 1) != 0 ? x1 : x0;
                float y = (k & 2) != 0 ? y1 : y0;
                float sx = ToX(x, y), sy = ToY(x, y);
                if (sx < ax) ax = sx;
                if (sx > bx) bx = sx;
                if (sy < ay) ay = sy;
                if (sy > by) by = sy;
            }
            int sx0 = Math.Max((int)Math.Floor(ax), _ox);
            int sx1 = Math.Min((int)Math.Ceiling(bx), _ox + _w - 1);
            int sy0 = Math.Max((int)Math.Floor(ay), _oy);
            int sy1 = Math.Min((int)Math.Ceiling(by), _oy + _h - 1);
            for (int sy = sy0; sy <= sy1; sy++)
            {
                for (int sx = sx0; sx <= sx1; sx++)
                {
                    float cx = sx + 0.5f, cy = sy + 0.5f;
                    fn(FromX(cx, cy), FromY(cx, cy), sx, sy);
                }
            }
        }

        /// <summary>半透明圆盘：烟、雾、尘。</summary>
        public void Disc(float cx, float cy, float r, uint c, float a)
        {
            if (r < 0.5f)
            {
                Blend(cx, cy, c, a);
                return;
            }
            float r2 = r * r;
            Each(cx - r, cy - r, cx + r, cy + r, (x, y, sx, sy) =>
            {
                float dx = x - cx, dy = y - cy, d2 = dx * dx + dy * dy;
                if (d2 > r2) return;
                BlendPx(sx, sy, c, a);
            });
        }

        /// <summary>不透明圆盘，直接按屏幕空间画（镜像/旋转看起来一样，省一次变换）。</summary>
        public void Solid(float x, float y, float r, uint c)
        {
            if (r < 0.6f)
            {
                Px(x, y, c);
                return;
            }
            float cx = ToX(x, y), cy = ToY(x, y), r2 = r * r;
            for (int sy = (int)Math.Floor(cy - r); sy <= (int)Math.Ceiling(cy + r); sy++)
            {
                float dy = sy + 0.5f - cy, s2 = r2 - dy * dy;
                if (s2 < 0f) continue;
                float s = (float)Math.Sqrt(s2);
                for (int sx = (int)Math.Ceiling(cx - s - 0.5f); sx <= (int)Math.Floor(cx + s - 0.5f); sx++)
                    Put(sx, sy, c, 1f);
            }
        }

        /// <summary>着色回调的出口：写实色 C（配 A），或加光 L（配 K）。</summary>
        public sealed class PxShade
        {
            public uint C;
            public float A;
            public uint L;
            public float K;
        }

        /// <summary>逐像素着色：在本地点范围内对每个像素中心调 fn，由 fn 决定写实色、加光或两样都不写。</summary>
        public void Shade(float x0, float y0, float x1, float y1, Action<float, float, PxShade> fn)
        {
            // 逐像素复用同一个着色结果对象：PxShade 若为值类型，回调里写进去的色会被拷贝丢掉
            var o = new PxShade();
            Each(x0, y0, x1, y1, (x, y, sx, sy) =>
            {
                o.C = 0u; o.A = 1f; o.L = 0u; o.K = 0f;
                fn(x, y, o);
                if (o.C != 0u) Put(sx, sy, o.C, o.A);
                if (o.K > 0f) Add(sx, sy, o.L != 0u ? o.L : o.C, o.K);
            });
        }

        /// <summary>多边形填充（奇偶规则），颜色与透明度可为逐像素函数，也可为常量。</summary>
        public void Poly(float[][] pts, uint c, float a = 1f)
        {
            int n = pts.Length;
            if (n < 3) return;
            float x0 = float.MaxValue, y0 = float.MaxValue, x1 = float.MinValue, y1 = float.MinValue;
            for (int i = 0; i < n; i++)
            {
                if (pts[i][0] < x0) x0 = pts[i][0];
                if (pts[i][0] > x1) x1 = pts[i][0];
                if (pts[i][1] < y0) y0 = pts[i][1];
                if (pts[i][1] > y1) y1 = pts[i][1];
            }
            Each(x0, y0, x1, y1, (x, y, sx, sy) =>
            {
                bool inside = false;
                for (int i = 0, j = n - 1; i < n; j = i++)
                {
                    float xi = pts[i][0], yi = pts[i][1], xj = pts[j][0], yj = pts[j][1];
                    if ((yi > y) != (yj > y) && x < (xj - xi) * (y - yi) / (yj - yi) + xi) inside = !inside;
                }
                if (inside) Put(sx, sy, c, a);
            });
        }

        /// <summary>沿线加光：光晕包着一条线段，两头圆收。</summary>
        public void GlowLine(float x0, float y0, float x1, float y1, float r, uint c, float k = 0.5f)
        {
            if (r < 1f || k <= 0.004f) return;
            float ax = ToX(x0, y0), ay = ToY(x0, y0), bx = ToX(x1, y1), by = ToY(x1, y1);
            float dx = bx - ax, dy = by - ay, l2 = dx * dx + dy * dy;
            if (l2 < 1e-9f) l2 = 1e-9f;
            int sx0 = (int)Math.Floor(Math.Min(ax, bx) - r), sx1 = (int)Math.Ceiling(Math.Max(ax, bx) + r);
            int sy0 = (int)Math.Floor(Math.Min(ay, by) - r), sy1 = (int)Math.Ceiling(Math.Max(ay, by) + r);
            for (int sy = sy0; sy <= sy1; sy++)
            {
                for (int sx = sx0; sx <= sx1; sx++)
                {
                    float px = sx + 0.5f, py = sy + 0.5f;
                    float u = PxMath.Clamp(((px - ax) * dx + (py - ay) * dy) / l2);
                    float ex = ax + dx * u - px, ey = ay + dy * u - py;
                    float d = (float)Math.Sqrt(ex * ex + ey * ey) / r;
                    if (d >= 1f) continue;
                    float f = 1f - d;
                    Add(sx, sy, c, f * f * k);
                }
            }
        }

        /// <summary>光晕圆环：贴着半径 R 的一圈光，衰减宽度 r。</summary>
        public void GlowRing(float x, float y, float radius, float r, uint c, float k = 0.5f)
        {
            if (r < 1f || k <= 0.004f) return;
            float cx = ToX(x, y), cy = ToY(x, y), e = radius + r;
            for (int sy = (int)Math.Floor(cy - e); sy <= (int)Math.Ceiling(cy + e); sy++)
                for (int sx = (int)Math.Floor(cx - e); sx <= (int)Math.Ceiling(cx + e); sx++)
                {
                    float d = Math.Abs((float)Math.Sqrt((sx + 0.5f - cx) * (sx + 0.5f - cx) + (sy + 0.5f - cy) * (sy + 0.5f - cy)) - radius) / r;
                    if (d >= 1f) continue;
                    float f = 1f - d;
                    Add(sx, sy, c, f * f * k);
                }
        }

        /// <summary>半透明圆盘，透明度可随「到中心的比例」变化（0 中心、1 边）。</summary>
        public void Disc(float cx, float cy, float r, uint c, Func<float, float> aFn)
        {
            if (r < 0.5f) { Blend(cx, cy, c, aFn(0f)); return; }
            float r2 = r * r;
            Each(cx - r, cy - r, cx + r, cy + r, (x, y, sx, sy) =>
            {
                float dx = x - cx, dy = y - cy, d2 = dx * dx + dy * dy;
                if (d2 > r2) return;
                float d = (float)Math.Sqrt(d2) / r;
                BlendPx(sx, sy, c, aFn(d));
            });
        }

        /// <summary>实心椭圆，颜色可随「到中心的比例」变化。</summary>
        public void Ellipse(float cx, float cy, float rx, float ry, Func<float, uint> cFn, float a = 1f)
        {
            if (rx <= 0f || ry <= 0f) return;
            Each(cx - rx, cy - ry, cx + rx, cy + ry, (x, y, sx, sy) =>
            {
                float dx = (x - cx) / rx, dy = (y - cy) / ry, d2 = dx * dx + dy * dy;
                if (d2 > 1f) return;
                Put(sx, sy, cFn((float)Math.Sqrt(d2)), a);
            });
        }

        /// <summary>椭圆，颜色回调带角度（d：0 心到 1 边，ang：弧度）——用于只画远/近半边的环。</summary>
        public void Ellipse(float cx, float cy, float rx, float ry, Func<float, float, uint> cFn, float a = 1f)
        {
            if (rx <= 0f || ry <= 0f) return;
            Each(cx - rx, cy - ry, cx + rx, cy + ry, (x, y, sx, sy) =>
            {
                float dx = (x - cx) / rx, dy = (y - cy) / ry, d2 = dx * dx + dy * dy;
                if (d2 > 1f) return;
                Put(sx, sy, cFn((float)Math.Sqrt(d2), (float)Math.Atan2(dy, dx)), a);
            });
        }

        /// <summary>1 像素直线，颜色随沿线进度变化（u=0 起点、1 终点）。</summary>
        public void Line(float x0, float y0, float x1, float y1, Func<float, uint> cFn, float a = 1f)
        {
            int sx = CellX(x0, y0), sy = CellY(x0, y0);
            int ex = CellX(x1, y1), ey = CellY(x1, y1);
            int dx = Math.Abs(ex - sx), dy = -Math.Abs(ey - sy);
            int stepx = sx < ex ? 1 : -1, stepy = sy < ey ? 1 : -1;
            int n = Math.Max(dx, -dy);
            if (n < 1) n = 1;
            int err = dx + dy, i = 0;
            for (int guard = 0; guard < 4096; guard++)
            {
                float u = i++ / (float)n;
                Put(sx, sy, cFn(u), a);
                if (sx == ex && sy == ey) return;
                int e2 = err * 2;
                if (e2 >= dy) { err += dy; sx += stepx; }
                if (e2 <= dx) { err += dx; sy += stepy; }
            }
        }

        /// <summary>光晕：中间最亮、边缘平方衰减，纯加色，不写实色。</summary>
        public void Glow(float x, float y, float r, uint c, float k = 0.5f)
        {
            if (r < 1f || k <= 0.004f) return;
            float cx = ToX(x, y), cy = ToY(x, y);
            int sx0 = (int)Math.Floor(cx - r), sx1 = (int)Math.Ceiling(cx + r);
            int sy0 = (int)Math.Floor(cy - r), sy1 = (int)Math.Ceiling(cy + r);
            for (int sy = sy0; sy <= sy1; sy++)
            {
                float dy = (sy + 0.5f - cy) / r;
                for (int sx = sx0; sx <= sx1; sx++)
                {
                    float dx = (sx + 0.5f - cx) / r, d = dx * dx + dy * dy;
                    if (d >= 1f) continue;
                    float f = 1f - (float)Math.Sqrt(d);
                    Add(sx, sy, c, f * f * k);
                }
            }
        }

        /// <summary>实心圆（局部坐标，走点采样）。</summary>
        public void Circle(float cx, float cy, float r, uint c, float a = 1f)
        {
            if (r < 0.6f) { Dot(cx, cy, c, a); return; }
            float r2 = r * r;
            Each(cx - r, cy - r, cx + r, cy + r, (x, y, sx, sy) =>
            {
                float dx = x - cx, dy = y - cy;
                if (dx * dx + dy * dy > r2) return;
                Put(sx, sy, c, a);
            });
        }

        /// <summary>实心椭圆（局部坐标）。</summary>
        public void Ellipse(float cx, float cy, float rx, float ry, uint c, float a = 1f)
        {
            if (rx <= 0f || ry <= 0f) return;
            Each(cx - rx, cy - ry, cx + rx, cy + ry, (x, y, sx, sy) =>
            {
                float dx = (x - cx) / rx, dy = (y - cy) / ry;
                if (dx * dx + dy * dy > 1f) return;
                Put(sx, sy, c, a);
            });
        }

        /// <summary>1 像素直线，颜色与透明度都可随沿线进度变化（用于裂纹的明暗与抖动）。</summary>
        public void Line(float x0, float y0, float x1, float y1, Func<float, uint> cFn, Func<float, float> aFn)
        {
            int sx = CellX(x0, y0), sy = CellY(x0, y0);
            int ex = CellX(x1, y1), ey = CellY(x1, y1);
            int dx = Math.Abs(ex - sx), dy = -Math.Abs(ey - sy);
            int stepx = sx < ex ? 1 : -1, stepy = sy < ey ? 1 : -1;
            int n = Math.Max(dx, -dy);
            if (n < 1) n = 1;
            int err = dx + dy, i = 0;
            for (int guard = 0; guard < 4096; guard++)
            {
                float u = i++ / (float)n;
                Put(sx, sy, cFn(u), aFn(u));
                if (sx == ex && sy == ey) return;
                int e2 = err * 2;
                if (e2 >= dy) { err += dy; sx += stepx; }
                if (e2 <= dx) { err += dx; sy += stepy; }
            }
        }

        /// <summary>1 像素直线（Bresenham）。</summary>
        public void Line(float x0, float y0, float x1, float y1, uint c, float a = 1f)
        {
            int sx = CellX(x0, y0), sy = CellY(x0, y0);
            int ex = CellX(x1, y1), ey = CellY(x1, y1);
            int dx = Math.Abs(ex - sx), dy = -Math.Abs(ey - sy);
            int stepx = sx < ex ? 1 : -1, stepy = sy < ey ? 1 : -1;
            int err = dx + dy;
            for (int guard = 0; guard < 4096; guard++)
            {
                Put(sx, sy, c, a);
                if (sx == ex && sy == ey) return;
                int e2 = err * 2;
                if (e2 >= dy) { err += dy; sx += stepx; }
                if (e2 <= dx) { err += dx; sy += stepy; }
            }
        }
    }
}
