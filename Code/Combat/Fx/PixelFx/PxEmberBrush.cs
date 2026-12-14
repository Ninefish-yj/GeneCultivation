using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火系自绘原语·烬屑与火星：受风偏移、亮度随寿命衰减、1px 拖尾。
    /// 全部几何在本模组内定义，只沿用像素画的通用手法（点 + 短拖线 + 小光晕）。
    /// cols 约定：[0] 最亮头、[1] 中间、[2] 冷却、[3] 暗尾。
    /// </summary>
    public static class PxEmberBrush
    {
        /// <summary>
        /// 一颗烬屑：(x, y) 当前位置，k 为剩余寿命 0~1，size 半径档（1 单像素，≥1.7 带暗尾），
        /// wind 是水平风速（正向右），决定拖尾被吹向哪一侧。
        /// </summary>
        public static void Ember(PxPainter p, float x, float y, float k, float size, uint[] cols, float wind = 0f)
        {
            if (k <= 0.02f) return;
            uint c = k > 0.62f ? cols[0] : k > 0.30f ? cols[1] : cols[2];

            p.Px(x, y, c);
            if (size >= 1.7f) p.Px(x, y + 1f, cols[3]);
            if (Math.Abs(wind) > 0.25f) p.Dot(x - wind * 0.85f, y + 0.6f, cols[2], 0.5f * k);
            p.Glow(x, y, 2.4f + size * 1.3f, c, 0.28f * k);
        }

        /// <summary>一颗火星：沿速度方向拉出短拖线，亮头冷尾。</summary>
        public static void Spark(PxPainter p, float x, float y, float vx, float vy, float k, uint[] cols)
        {
            if (k <= 0.02f) return;
            float sp = (float)Math.Sqrt(vx * vx + vy * vy);
            if (sp < 0.001f) { Ember(p, x, y, k, 1f, cols); return; }
            float ux = vx / sp, uy = vy / sp;
            float len = Math.Min(8f, 1.2f + sp * 0.022f);
            uint head = k > 0.6f ? cols[0] : k > 0.3f ? cols[1] : cols[2];

            p.Line(x - ux * len, y - uy * len, x - ux * len * 0.35f, y - uy * len * 0.35f, cols[3], 0.55f * k);
            p.Line(x - ux * len * 0.45f, y - uy * len * 0.45f, x, y, head, 0.85f * k);
            p.Glow(x, y, 3f, head, 0.38f * k);
        }

        /// <summary>带上浮与加阻力的抛体位置（供烬屑/火星按寿命推算轨迹）。</summary>
        public static void Fly(float x0, float y0, float vx0, float vy0, float age, float wind, float gy,
            out float x, out float y)
        {
            float kx = 0.6f, ky = 0.9f;
            x = x0 + wind * age + vx0 * (1f - (float)Math.Exp(-kx * age)) / kx;
            y = y0 + gy * age + vy0 * (1f - (float)Math.Exp(-ky * age)) / ky;
        }
    }
}