using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 燎原律（005）自绘原语·野火侧写：细烟、草茬余烬、贴地焦边。
    /// 本文件仅供本批四条 PxTechYanshao / PxTechYehuo / PxTechBohuo / PxTechShaohuang 使用，
    /// 不被其它特效调用。造型全部自绘：只用像素画通用手法（逐行抖动、由密到疏的淡出、
    /// 窄半宽收束），不借用任何上游特效的几何与时序。
    /// 烟一律暖灰，不发青（任何像素 b 不得大于 r + 8）。
    /// </summary>
    public static class PxBrushWildfire
    {
        /// <summary>
        /// 一缕贴地升起的细烟：(x, y) 是烟根，age 0~1 为上升进度，k 为剩余亮度 0~1。
        /// 烟丝窄、淡、随高度左右轻摆，顶端散成两三个小点。
        /// </summary>
        public static void SmokeWisp(PxPainter p, float x, float y, float age, float k, int seed, uint smoke)
        {
            if (k <= 0.03f || age < 0f || age > 1f) return;

            float rise = 9f * age;
            float sway = (PxMath.Noise(age * 3.1f, seed) - 0.5f) * 3.2f;
            const int Steps = 5;
            for (int s = 0; s <= Steps; s++)
            {
                float u = s / (float)Steps;
                float sy = y - rise * u;
                float sx = x + sway * u + (PxMath.Noise(u * 4.2f, seed + s) - 0.5f) * 1.3f * u;
                float a = k * (1f - 0.65f * u) * 0.5f;
                p.Dot(sx, sy, smoke, a);
                if (u > 0.45f) p.Dot(sx + 1f, sy - 0.5f, smoke, a * 0.55f);
            }
        }

        /// <summary>
        /// 一根烧剩的草茬：底部贴地 1px，向上 1–2px 细杆，顶端一点暗红余烬；
        /// k 为余烬剩余亮度，杆随 k 变暗。
        /// </summary>
        public static void Stubble(PxPainter p, float x, float y, int seed, float k, uint stemCol, uint ember)
        {
            if (k <= 0.04f) return;
            int h = 1 + (int)(PxMath.Rand(seed, 1, 3) * 1.6f);
            p.Px(x, y, stemCol);
            for (int s = 1; s <= h; s++) p.Px(x, y - s, stemCol);
            p.Dot(x, y - h, ember, 0.65f * k);
        }

        /// <summary>
        /// 贴地焦边：沿一条推进边界压一圈不规则的暗炭边，edge 0~1 控制烧蚀进度。
        /// 供烧荒这类「从边缘往里舔」的场面画已烧黑与正烧的交界。
        /// </summary>
        public static void CharEdge(PxPainter p, float cx, float cy, float rx, float ry, int seed,
            float edge, uint soot, uint charCol)
        {
            if (rx < 2f || ry < 1.2f) return;
            int steps = Math.Max(10, (int)(rx * 0.55f));
            for (int i = 0; i <= steps; i++)
            {
                float a = (i / (float)steps) * PxMath.TAU;
                float wob = 1f + (PxMath.Noise(a * 5.1f, seed) - 0.5f) * 0.16f;
                float ex = cx + (float)Math.Cos(a) * rx * wob;
                float ey = cy + (float)Math.Sin(a) * ry * wob;
                float d = PxMath.Noise(a * 3.3f, seed + 7);
                p.Px(ex, ey, d < edge * 0.5f ? charCol : soot);
                if (d < edge * 0.85f) p.Px(ex + 1f, ey, soot);
            }
        }
    }
}
