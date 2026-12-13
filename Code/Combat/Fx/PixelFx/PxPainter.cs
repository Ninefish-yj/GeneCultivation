using System;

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
            if (x < 0 || y < 0 || x >= _w || y >= _h) return;
            int i = y * _w + x;
            uint d = _c[i];
            float da = (d >> 24) / 255f;
            float oa = a + da * (1f - a);
            float k = oa <= 0f ? 0f : a / oa;
            int ch(int shift)
            {
                return (int)(((c >> shift) & 255u) * k + ((d >> shift) & 255u) * (1f - k)) & 255;
            }
            _c[i] = ((uint)((int)(oa * 255f) & 255) << 24) | ((uint)ch(16) << 16) | ((uint)ch(8) << 8) | (uint)ch(0);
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
