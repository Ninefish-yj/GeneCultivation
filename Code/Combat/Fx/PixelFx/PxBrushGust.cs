using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 焚风律（003）自绘专用原语·尘 / 屑 / 扬尘圈 / 贴地风丝。
    /// 本律专用、仅供 PxTechFengkou / PxTechFenglie / PxTechFengyin / PxTechNifeng 使用，不被其他条目调用。
    /// 风是无形的：本律现象只能通过被风推动的尘土、烬屑、起皮甲片碎屑来读，
    /// 所以尘色一律暖灰（亮尘 / 尘 / 暗尘），任何像素不许发青蓝（b &gt; r + 8）。
    /// 全部几何在本模组内定义，只沿用像素画通用手法（点、短拖线、小光晕、小多边形）。
    /// </summary>
    public static class PxBrushGust
    {
        /// <summary>暖灰尘色三档：[0] 亮尘、[1] 尘、[2] 暗尘（均为暖褐灰，无青蓝）。</summary>
        public static uint[] DustRamp()
        {
            return new[]
            {
                PxColor.Hex("#A08A76"), PxColor.Hex("#6E5B4E"), PxColor.Hex("#45352C")
            };
        }

        /// <summary>
        /// 一颗尘土：软边暖灰点，k 为剩余寿命 0~1，size 半径档（≥1.6 带一粒邻侧暗尘）。
        /// 与烬屑的区别：没有热尾、不发光晕到亮白，只是被风卷起来的灰。
        /// </summary>
        public static void DustMote(PxPainter p, float x, float y, float k, float size, uint[] cols)
        {
            if (k <= 0.02f) return;
            uint c = k > 0.60f ? cols[0] : k > 0.30f ? cols[1] : cols[2];
            p.Dot(x, y, c, 0.85f * k);
            if (size >= 1.6f) p.Dot(x - 0.8f, y + 0.7f, cols[2], 0.5f * k);
            p.Glow(x, y, 1.6f + size, c, 0.14f * k);
        }

        /// <summary>
        /// 一片翻起的甲片 / 皮屑：小三角，暗暖本体 + 一条亮边；ang 是翘起指向，size 是边长档。
        /// 只画 1–2px 的小碎块，不画成完整甲片图标。
        /// </summary>
        public static void Chip(PxPainter p, float x, float y, float k, float ang, float size,
            uint[] dust, uint edgeCol)
        {
            if (k <= 0.02f) return;
            float dx = (float)Math.Cos(ang), dy = (float)Math.Sin(ang);
            float nx = -dy, ny = dx;
            float s = size;
            float[][] pts =
            {
                new[] { x, y },
                new[] { x + dx * s + nx * s * 0.6f, y + dy * s + ny * s * 0.6f },
                new[] { x + dx * s * 0.6f - nx * s * 0.5f, y + dy * s * 0.6f - ny * s * 0.5f }
            };
            p.Poly(pts, dust[2], 0.9f * k);
            p.Line(x, y, pts[1][0], pts[1][1], dust[0], 0.7f * k);
            if (k > 0.5f) p.Px(x + dx * s * 0.4f, y + dy * s * 0.4f, edgeCol);
        }

        /// <summary>
        /// 扬尘圈：绕 (cx, cy) 一圈散落的尘点，rx/ry 是椭圆半径（ry 压得很扁）；
        /// k 控制圈上密度与明暗，seed 决定散落错位。
        /// </summary>
        public static void DustRing(PxPainter p, float cx, float cy, float rx, float ry, int seed,
            float k, uint[] cols)
        {
            if (k <= 0.02f) return;
            const int n = 14;
            for (int i = 0; i < n; i++)
            {
                float a = i / (float)n * PxMath.TAU + PxMath.Rand(seed, i, 1) * 0.35f;
                float jx = (PxMath.Rand(seed, i, 2) - 0.5f) * 1.6f;
                float jy = (PxMath.Rand(seed, i, 3) - 0.5f) * 1.2f;
                float x = cx + (float)Math.Cos(a) * rx + jx;
                float y = cy + (float)Math.Sin(a) * ry + jy;
                int ci = (int)Math.Min(2f, Math.Floor(PxMath.Rand(seed, i, 4) * 3f));
                p.Dot(x, y, cols[ci], 0.7f * k);
            }
        }

        /// <summary>
        /// 贴地风丝：一条 1px 贴地波纹线，从 x0 向右伸 len，中段微拱、尾端回摆。
        /// 风丝本身只是一条淡线，读不出"有东西在飞"，必须配合被推动的尘点一起看。
        /// </summary>
        public static void Filament(PxPainter p, float x0, float y, float len, float phase, float k, uint col)
        {
            if (k <= 0.02f) return;
            float bow = 1.2f * (float)Math.Sin(phase);
            p.Line(x0, y, x0 + len * 0.5f, y - bow, col, 0.55f * k);
            p.Line(x0 + len * 0.5f, y - bow, x0 + len, y + 0.5f * (float)Math.Sin(phase + 1.2f), col, 0.35f * k);
        }
    }
}
