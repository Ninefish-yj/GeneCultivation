using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 技巧特效返工 · 专属意象绘制底层笔刷（纯 PxPainter，无 UnityEngine）。
    /// 只提供通用像素画手法（火焰舌、圆融开花、羽片、烟丝、曲线路径），不含任何成品意象；
    /// 每条技巧的意象主体都在自己的 PxTech*.cs 里单独设计绘制。
    /// </summary>
    internal static class PxArtBrush
    {
        public const float Deg = (float)(Math.PI / 180.0);

        /// <summary>尾部淡出：最后 tail 秒从 1 平滑降到 0。</summary>
        public static float FadeTail(float t, float dur, float tail)
        {
            return 1f - PxMath.Smooth(dur - tail, dur, t);
        }

        /// <summary>一条火舌：底在 (x,y)，向上长 h，根宽 w，lean 为顶端倾斜（像素），wave 为摆动幅度。</summary>
        public static void Flame(PxPainter p, float x, float y, float h, float w, float lean, float wave,
            float t, int seed, uint cOut, uint cMid, uint cCore, float k)
        {
            if (h < 1.5f || w < 0.8f || k <= 0.02f) return;
            int rows = Math.Max(2, (int)h);
            float ph = PxStick.H(seed, 3) * 6.283f;
            for (int pass = 0; pass < 3; pass++)
            {
                float scale = pass == 0 ? 1f : pass == 1 ? 0.62f : 0.30f;
                uint col = pass == 0 ? cOut : pass == 1 ? cMid : cCore;
                float ak = k * (pass == 0 ? 0.82f : pass == 1 ? 0.95f : 1f);
                for (int i = 0; i < rows; i++)
                {
                    float u = i / (float)(rows - 1);
                    if (pass == 1 && u > 0.86f) continue;
                    if (pass == 2 && u > 0.62f) continue;
                    float prof = (float)Math.Pow(Math.Sin(Math.PI * Math.Pow(PxMath.Clamp(u), 0.58f)), 0.85f);
                    float hw = w * 0.5f * scale * prof;
                    if (hw < 0.35f) continue;
                    float yy = y - h * u;
                    float cx = x + lean * u + wave * u * u * (float)Math.Sin(t * 7.5f + ph + u * 3.4f);
                    p.Line(cx - hw, yy, cx + hw, yy, col, ak * (1f - 0.35f * u));
                }
            }
        }

        /// <summary>圆融开花（非星爆）：三层同心圆盘由暖暗到白芯，再叠一点光晕。</summary>
        public static void Bloom(PxPainter p, float x, float y, float r, uint cOut, uint cMid, uint cCore, float k)
        {
            if (r < 0.8f || k <= 0.02f) return;
            p.Circle(x, y, r, cOut, 0.85f * k);
            p.Circle(x, y, r * 0.72f, cMid, 0.92f * k);
            if (r > 2.2f) p.Circle(x, y, r * 0.44f, cCore, k);
            p.Glow(x, y, r * 1.9f, cMid, 0.32f * k);
        }

        /// <summary>
        /// 一根羽片：根部 (bx,by)，方向 ang（弧度，0 向右），长 len，半宽 w，沿中段弯曲 curve（像素）；
        /// 从根到尖依次 cBase→cMid→cTip，羽轴亮线 cShaft。
        /// </summary>
        public static void Feather(PxPainter p, float bx, float by, float ang, float len, float w, float curve,
            uint cBase, uint cMid, uint cTip, uint cShaft, float k)
        {
            if (len < 3f || w < 0.8f || k <= 0.02f) return;
            float dx = (float)Math.Cos(ang), dy = (float)Math.Sin(ang);
            float nx = -dy, ny = dx;
            int steps = Math.Max(8, (int)(len * 1.2f));
            for (int i = 0; i <= steps; i++)
            {
                float s = i / (float)steps;
                float bend = curve * (float)Math.Sin(Math.PI * s);
                float px = bx + dx * len * s + nx * bend;
                float py = by + dy * len * s + ny * bend;
                // 羽片宽：根细、中段最宽、尖收
                float prof = (float)Math.Pow(Math.Sin(Math.PI * Math.Pow(PxMath.Clamp(0.06f + s * 0.94f), 0.72f)), 0.8f);
                float hw = w * prof;
                if (hw < 0.4f) continue;
                uint col = s < 0.38f ? cBase : s < 0.78f ? cMid : cTip;
                // 羽片主体（沿法线的短横线）
                p.Line(px - nx * hw, py - ny * hw, px + nx * hw, py + ny * hw, col, k * (0.72f + 0.28f * prof));
                // 羽枝缺口：每 4 步压一条暗缝，呈羽丝感
                if ((i & 3) == 2 && hw > 1.4f)
                    p.Line(px - nx * hw * 0.92f, py - ny * hw * 0.92f, px - nx * hw * 0.35f, py - ny * hw * 0.35f, cEdgeOf(col), k * 0.55f);
                // 羽轴
                if (s < 0.9f) p.Line(px - nx * Math.Min(1f, hw * 0.28f), py - ny * Math.Min(1f, hw * 0.28f),
                    px + nx * Math.Min(1f, hw * 0.28f), py + ny * Math.Min(1f, hw * 0.28f), cShaft, k * 0.9f);
            }
        }

        private static uint cEdgeOf(uint c)
        {
            // 压暗约 40% 当羽丝缝（保持暖色不偏蓝）
            int r = (int)(c & 255u) * 6 / 10, g = (int)((c >> 8) & 255u) * 6 / 10, b = (int)((c >> 16) & 255u) * 6 / 10;
            if (b > r) b = r;
            return (uint)(r | (g << 8) | (b << 16));
        }

        /// <summary>一缕上飘的暖灰烟丝：(x,y) 烟根，age 0..1 上升进度，k 剩余亮度。</summary>
        public static void Smoke(PxPainter p, float x, float y, float age, float k, int seed, uint col, float height = 14f)
        {
            if (k <= 0.03f || age < 0f || age > 1f) return;
            float rise = height * age;
            float sway = (PxMath.Noise(age * 3.1f, seed) - 0.5f) * 4.2f;
            const int Steps = 6;
            for (int s = 0; s <= Steps; s++)
            {
                float u = s / (float)Steps;
                float sy = y - rise * u;
                float sx = x + sway * u + (PxMath.Noise(u * 4.2f, seed + s) - 0.5f) * 1.8f * u;
                float a = k * (1f - 0.7f * u) * 0.5f;
                p.Dot(sx, sy, col, a);
                if (u > 0.4f) p.Dot(sx + 1.2f, sy - 0.5f, col, a * 0.55f);
            }
        }

        /// <summary>贴地暗底影（保证每帧有落点参照、不夹空帧；颜色取暗暖，不带蓝）。</summary>
        public static void GroundShadow(PxPainter p, float rx, float ry, uint col, float k)
        {
            if (rx < 2f || ry < 1f || k <= 0.02f) return;
            p.Ellipse(0f, 1f, rx, ry, col, 0.34f * k);
        }

        /// <summary>贴地椭圆环阵纹：环 + 等分刻度（阵盘感），k 为整体亮度。</summary>
        public static void GroundArray(PxPainter p, float cx, float cy, float rx, float ry, int ticks, float rot,
            uint ringCol, uint tickCol, float thick, float k)
        {
            if (rx < 2f || ry < 1f || k <= 0.02f) return;
            PxStick.Ring(p, cx, cy, rx, ry, thick, ringCol, 0.85f * k, 0f, 0f, 0);
            if (ticks > 0)
            {
                for (int i = 0; i < ticks; i++)
                {
                    float a = rot + PxMath.TAU * i / ticks;
                    float c = (float)Math.Cos(a), s = (float)Math.Sin(a);
                    p.Line(cx + c * rx * 0.78f, cy + s * ry * 0.78f, cx + c * rx * 0.98f, cy + s * ry * 0.98f, tickCol, 0.8f * k);
                }
            }
        }
    }
}