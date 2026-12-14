using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火系自绘原语·火舌：主干 + 分叉子舌 + 尖端拉丝。
    /// 造型与节奏由本模组自行设计，不取自任何上游特效的几何；只沿用像素画的通用手法
    /// （宽度随高度收敛、逐行抖动、由暗到亮的内层堆叠、1px 描边）。
    /// hot 为 hot-first 色阶：hot[0] 最亮（近白），末位最暗（炭）。
    /// </summary>
    public static class PxFlameBrush
    {
        /// <summary>
        /// 一簇火舌：(x, y) 是根部中心点，h 高、w 根部半宽，lean 为尖端横向倾角（正向右），
        /// fork 控制分叉数量（0 不分叉，1 一条，2 两条），t 用于抖动相位。
        /// </summary>
        public static void Tongue(PxPainter p, float x, float y, float h, float w, float lean, int seed, float t,
            uint[] hot, float fork = 1f)
        {
            if (h < 1.5f || w < 0.6f) return;

            int forks = fork <= 0f ? 0 : 1 + (int)Math.Floor(fork);
            for (int i = 0; i < forks; i++)
            {
                float u0 = 0.30f + 0.20f * i + 0.08f * PxMath.Rand(seed, i, 11);
                float fh = h * (0.44f + 0.16f * PxMath.Rand(seed, i, 3));
                float fw = w * (0.32f + 0.12f * PxMath.Rand(seed, i, 5));
                float fl = lean + (i % 2 == 0 ? -1f : 1f) * (0.85f + 0.55f * PxMath.Rand(seed, i, 7));
                Column(p, x + lean * u0 * h * 0.30f, y - h * u0, fh, fw, fl, seed * 31 + i * 7, t, hot);
            }

            Column(p, x, y, h, w, lean, seed, t, hot);

            // 尖端拉丝：一缕 1px 细丝顺倾角甩出去，长度与亮度随噪声闪
            float tipX = x + lean * h * 0.30f;
            float tipY = y - h;
            float flick = 0.5f + 0.5f * PxMath.Noise(t * 7.1f, seed + 401);
            float len = 1.5f + 2.6f * PxMath.Noise(t * 5.3f, seed + 17);
            p.Dot(tipX + lean * len * 0.4f, tipY - len * 0.55f, hot[1], 0.55f * flick);
            if (len > 2.8f) p.Dot(tipX + lean * len * 0.9f, tipY - len, hot[2], 0.32f * flick);
        }

        private static void Column(PxPainter p, float x, float y, float h, float w, float lean, int seed, float t, uint[] hot)
        {
            int n = hot.Length;
            float wob = 0.8f + h * 0.05f;
            int rows = (int)Math.Ceiling(h);
            for (int r = 0; r <= rows; r++)
            {
                float u = r / Math.Max(1f, h);
                float half = w * (float)Math.Pow(1f - u, 0.48f) * (0.72f + 0.28f * Math.Min(1f, (r + 1f) / 3f));
                if (half < 0.35f) break;

                float cx = x + lean * u * u * h * 0.30f + PxMath.Noise(t * 3.4f + r * 0.35f, seed) * wob * u;
                int Y = (int)Math.Round(y - r);
                int x0 = (int)Math.Round(cx - half), x1 = (int)Math.Round(cx + half);
                for (int px = x0; px <= x1; px++)
                {
                    float q = Math.Abs(px - cx) / Math.Max(0.55f, half);
                    int band = q < 0.33f ? 0 : q < 0.66f ? 1 : 2;
                    int baseIdx = band == 0 ? 0 : band == 1 ? 2 : 4;
                    int cool = (int)Math.Round(u * (n - 1) * 0.5f);
                    int idx = Math.Min(n - 1, baseIdx + cool);
                    p.Px(px, Y, hot[idx]);
                }
            }
        }
    }
}