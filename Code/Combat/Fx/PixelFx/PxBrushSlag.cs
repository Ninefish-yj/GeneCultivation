using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 熔骨律 / 涅槃律专用原语·熔渣与液面：仅供本批 PxTechTieshui / PxTechCuigu /
    /// PxTechHuisheng 使用，不供其它条目。造型全部自绘：只沿用像素画通用手法（噪声咬边、
    /// 暗到亮内堆叠、1px 描边、逐行抖动），不借任何上游特效的几何与时序。
    /// hot 为 hot-first 七档色阶：hot[0] 最亮，末位最暗（渣/炭）。
    /// </summary>
    public static class PxBrushSlag
    {
        /// <summary>
        /// 一块结起的暗痂（销骨余韵接触处）：(cx, cy) 中心，rx/ry 名义半径。
        /// 基底焦暗，痂缘一圈略透 edgeCol 的暗红；heatK 控制整体亮度与暖边强度。
        /// </summary>
        public static void Scab(PxPainter p, float cx, float cy, float rx, float ry, int seed,
            uint baseCol, uint edgeCol, float heatK)
        {
            if (rx < 1f || ry < 0.7f || heatK <= 0f) return;

            int x0 = (int)Math.Floor(cx - rx * 1.15f), x1 = (int)Math.Ceiling(cx + rx * 1.15f);
            int y0 = (int)Math.Floor(cy - ry * 1.20f), y1 = (int)Math.Ceiling(cy + ry * 1.20f);
            for (int py = y0; py <= y1; py++)
            {
                for (int px = x0; px <= x1; px++)
                {
                    float dx = (px - cx) / rx, dy = (py - cy) / ry;
                    float ang = (float)Math.Atan2(dy, dx);
                    float edge = 1f + 0.18f * (PxMath.Noise(ang * 2.6f + 1.7f, seed) - 0.5f) * 2f;
                    float d = (float)Math.Sqrt(dx * dx + dy * dy) / edge;
                    if (d > 1f) continue;
                    uint c = d > 0.72f
                        ? PxColor.Mix(baseCol, edgeCol, 0.45f * heatK)
                        : baseCol;
                    p.Px(px, py, c);
                }
            }
        }

    /// <summary>
        /// 一片贴地熔液（铁水摊开的液面）：(cx, cy) 中心，rx/ry 名义扁半径。
        /// 内芯熔亮 → 外圈熔橙 → 边沿一圈明显更暗（冷却固化）；贴地一侧压一道横向流动亮带，
        /// bandK 控制亮带收缩（余韵里整体变暗、亮带收窄）。
        /// </summary>
        public static void Pool(PxPainter p, float cx, float cy, float rx, float ry, int seed,
            uint[] hot, float heat, float bandK)
        {
            if (rx < 1f || ry < 0.7f) return;

            int x0 = (int)Math.Floor(cx - rx * 1.2f), x1 = (int)Math.Ceiling(cx + rx * 1.2f);
            int y0 = (int)Math.Floor(cy - ry * 1.4f), y1 = (int)Math.Ceiling(cy + ry * 1.4f);
            for (int py = y0; py <= y1; py++)
            {
                for (int px = x0; px <= x1; px++)
                {
                    float dx = (px - cx) / rx, dy = (py - cy) / ry;
                    float ang = (float)Math.Atan2(dy, dx);
                    float edge = 1f + 0.14f * (PxMath.Noise(ang * 2.9f + 3.3f, seed) - 0.5f) * 2f;
                    float d = (float)Math.Sqrt(dx * dx + dy * dy) / edge;
                    if (d > 1f) continue;
                    float inner = 1f - d;
                    float n = PxMath.Noise(px * 0.28f + seed, (int)(py * 0.36f) + seed * 2);

                    uint c;
                    if (inner < 0.18f)
                    {
                        // 边沿一圈：冷却固化的暗渣，比内芯明显更暗
                        c = PxColor.Mix(hot[5], hot[6], 0.45f);
                    }
                    else if (inner > 0.60f)
                    {
                        c = PxColor.Mix(hot[3], hot[2], heat * 0.8f);
                    }
                    else
                    {
                        uint mid = n > 0.45f ? hot[4] : PxColor.Mix(hot[5], hot[4], 0.5f);
                        // 余韵中段随 heat 一起往暗渣靠
                        c = PxColor.Mix(PxColor.Mix(hot[5], hot[4], 0.5f), mid, heat * 0.6f);
                    }
                    p.Px(px, py, c);
                }
            }

            // 横向流动亮带：贴地一侧一道，带噪声起伏，bandK 控制收窄
            if (bandK > 0.03f)
            {
                float bandY = cy + ry * 0.25f;
                float halfW = rx * 0.72f * bandK;
                for (float bx = -halfW; bx <= halfW; bx += 0.5f)
                {
                    float u = bx / Math.Max(1f, rx);
                    float wob = 0.6f * (PxMath.Noise(bx * 0.6f, seed + 77) - 0.5f);
                    float half = 1.1f * (1f - Math.Abs(u) * 0.6f);
                    for (float by = -half; by <= half; by += 0.5f)
                        p.Dot(cx + bx, bandY + wob + by, hot[1], 0.75f * bandK);
                }
            }

            // 液面几点白热亮斑：小而散，不糊成块
            for (int i = 0; i < 3; i++)
            {
                float sx = cx + (PxMath.Rand(seed, i, 5) - 0.5f) * rx * 1.0f;
                float sy = cy + (PxMath.Rand(seed, i, 9) - 0.5f) * ry * 0.7f;
                p.Dot(sx, sy, hot[0], 0.8f * heat);
            }
        }
    }
}
