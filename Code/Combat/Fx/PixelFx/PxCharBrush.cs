using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火系自绘原语·炭痕与焦面：贴地不规则边缘、内部余热斑、放射状裂纹。
    /// 边缘半径按角度做噪声抖动，所以永远是"被烧出来的一摊"，不会画成标准椭圆。
    /// </summary>
    public static class PxCharBrush
    {
        /// <summary>
        /// 一摊炭痕：(cx, cy) 中心，rx/ry 名义半径（ry 通常压得很扁），heat 0~1 控制内部余热强度，
        /// soot 最外缘冷灰、charCol 炭本体、ember 余热红。
        /// </summary>
        public static void Patch(PxPainter p, float cx, float cy, float rx, float ry, int seed,
            uint soot, uint charCol, uint ember, float heat = 1f)
        {
            if (rx < 1f || ry < 0.8f) return;
            int x0 = (int)Math.Floor(cx - rx * 1.4f), x1 = (int)Math.Ceiling(cx + rx * 1.4f);
            int y0 = (int)Math.Floor(cy - ry * 1.6f), y1 = (int)Math.Ceiling(cy + ry * 1.6f);

            for (int py = y0; py <= y1; py++)
            {
                for (int px = x0; px <= x1; px++)
                {
                    float dx = px - cx, dy = (py - cy) / Math.Max(0.8f, ry);
                    float a = (float)Math.Atan2(dy * 1.6f, dx);
                    float edge = EdgeAt(a, seed);
                    float d = (float)Math.Sqrt((dx / rx) * (dx / rx) + (dy) * (dy)) / edge;
                    if (d > 1f) continue;

                    float inner = 1f - d;
                    uint c;
                    if (inner < 0.13f) c = soot;
                    else
                    {
                        // 内部余热：噪声咬出斑块，避免整片死板
                        float h = PxMath.Noise(px * 0.22f + seed, (int)(py * 0.31f) + seed * 2);
                        float g = (inner - 0.13f) / 0.87f * heat * (0.55f + 0.45f * h);
                        c = g > 0.46f ? ember : g > 0.18f ? PxColor.Mix(charCol, ember, 0.55f) : charCol;
                    }
                    p.Px(px, py, c);
                }
            }
        }

        /// <summary>从中心向外的放射裂纹（烧裂的缝），count 条。</summary>
        public static void Cracks(PxPainter p, float cx, float cy, float rx, float ry, int seed,
            uint ember, int count = 4, float k = 1f)
        {
            for (int i = 0; i < count; i++)
            {
                float a = (i / (float)count) * PxMath.TAU + PxMath.Rand(seed, i, 1) * 0.9f;
                float len = 0.55f + 0.4f * PxMath.Rand(seed, i, 2);
                float px = cx, py = cy;
                int steps = 6 + (int)(len * 8f);
                for (int s = 1; s <= steps; s++)
                {
                    float u = s / (float)steps * len;
                    float wob = (PxMath.Noise(u * 6f + i * 3f, seed + i) - 0.5f) * 2.2f;
                    float nx = cx + (float)Math.Cos(a) * rx * u + (float)Math.Cos(a + 1.57f) * wob;
                    float ny = cy + (float)Math.Sin(a) * ry * u * 1.5f + (float)Math.Sin(a + 1.57f) * wob * 0.5f;
                    p.Line(px, py, nx, ny, ember, 0.75f * k * (1f - u * 0.7f));
                    px = nx; py = ny;
                }
            }
        }

        private static float EdgeAt(float a, int seed)
        {
            return 1f + 0.15f * (PxMath.Noise(a * 2.7f + 3.1f, seed) - 0.5f) * 2f
                      + 0.09f * (PxMath.Noise(a * 5.3f + 8.7f, seed * 3 + 1) - 0.5f) * 2f;
        }
    }
}