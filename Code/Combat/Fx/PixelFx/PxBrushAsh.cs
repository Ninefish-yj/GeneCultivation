using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 余烬不熄律·灰系专用原语：仅供本批 008 三条（拾烬 / 埋灰 / 拨灰）使用，别处不要调。
    /// 灰一律偏褐暖灰，不做青灰；色相只落在本律色板（暖褐灰 + 一点暗红）内。
    /// - <see cref="Grain"/>：一颗被气流带动的灰粒，褐灰小点，寿命越久越冷、越沉。
    /// - <see cref="Patch"/>：贴地一摊灰，噪声咬边、内部斑驳，不带红火。
    /// - <see cref="Column"/>：贴体的一蓬不规则灰团（不勾人形轮廓、不分头/四肢/腿缝），
    ///   自下而上覆起，边缘参差、内部斑驳留孔。
    /// - <see cref="UnderGlow"/>：灰面下透出的一点暗红，被灰压住，不发亮光团。
    /// </summary>
    public static class PxBrushAsh
    {
        // cols 约定：[0] 最亮灰 → [1] 中亮灰 → [2] 褐灰 → [3] 深褐 → [4] 炭黑

        /// <summary>
        /// 一颗灰粒：(x, y) 当前位置，k 剩余寿命 0~1，size 半径档（≥1.6 带一粒暗尾）。
        /// 灰粒不挂暖色光晕。
        /// </summary>
        public static void Grain(PxPainter p, float x, float y, float k, float size, uint[] cols, float seed)
        {
            if (k <= 0.02f) return;
            uint c = k > 0.6f ? cols[1] : k > 0.3f ? cols[2] : cols[3];
            p.Px(x, y, c);
            if (size >= 1.6f) p.Px(x, y + 1f, cols[4]);
            if (k > 0.72f) p.Dot(x + 0.6f, y - 0.4f, cols[0], 0.7f);
        }

        /// <summary>
        /// 贴地一摊灰：(cx, cy) 中心，rx/ry 名义半径（ry 压扁），seed 定边缘咬痕，
        /// cols 灰阶，k 整体透明度。纯灰，不画余烬红斑。
        /// </summary>
        public static void Patch(PxPainter p, float cx, float cy, float rx, float ry, int seed,
            uint[] cols, float k)
        {
            if (rx < 1f || ry < 0.8f || k <= 0.02f) return;
            int x0 = (int)Math.Floor(cx - rx * 1.3f), x1 = (int)Math.Ceiling(cx + rx * 1.3f);
            int y0 = (int)Math.Floor(cy - ry * 1.6f), y1 = (int)Math.Ceiling(cy + ry * 1.6f);

            for (int py = y0; py <= y1; py++)
            {
                for (int px = x0; px <= x1; px++)
                {
                    float dx = px - cx, dy = (py - cy) / Math.Max(0.8f, ry);
                    float a = (float)Math.Atan2(dy * 1.6f, dx);
                    float edge = 1f + 0.16f * (PxMath.Noise(a * 2.7f + 3.1f, seed) - 0.5f) * 2f
                                     + 0.08f * (PxMath.Noise(a * 5.3f + 8.7f, seed * 3 + 1) - 0.5f) * 2f;
                    float d = (float)Math.Sqrt((dx / rx) * (dx / rx) + dy * dy) / edge;
                    if (d > 1f) continue;

                    float n = PxMath.Noise(px * 0.22f + seed, (int)(py * 0.31f) + seed * 2);
                    uint c = n > 0.66f ? cols[1] : n > 0.38f ? cols[2] : cols[3];
                    p.Blend(px, py, c, 0.75f * k);
                }
            }
        }

        /// <summary>
        /// 贴体的一蓬不规则灰团：cx 中心、baseY 根部、height 名义高、halfW 名义半宽；
        /// coverY 0~1 自下而上覆起；alpha 整体不透明度，eaten 外缘碎孔密度，holes 内部留孔比例。
        /// 宽度逐行按噪声起伏、顶部参差，不画头/肩/四肢/腿缝，读成一蓬灰而不是一个人。
        /// </summary>
        public static void Column(PxPainter p, float cx, float baseY, float height, float halfW,
            int seed, uint[] cols, float alpha, float eaten, float coverY, float holes = 0.18f)
        {
            if (alpha <= 0.02f) return;
            int top = (int)Math.Ceiling(-height * coverY);
            for (int ny = 0; ny >= top; ny--)
            {
                float hw = halfW * (0.82f + 0.30f * PxMath.Noise(ny * 0.35f, seed));
                for (int px = (int)Math.Floor(cx - hw); px <= (int)Math.Ceiling(cx + hw); px++)
                {
                    float edge = Math.Abs(px - cx) / hw;
                    if (edge > 0.72f && PxMath.Rand(px, ny, seed) < eaten * edge) continue;
                    float n = PxMath.Noise(px * 0.31f + seed, (int)(ny * 0.27f));
                    if (n < holes) continue;
                    uint c = n > 0.66f ? cols[1] : n > 0.38f ? cols[2] : cols[3];
                    p.Blend(px, baseY + ny, c, alpha * 0.85f);
                }
            }
        }

        /// <summary>灰面下透出的一点暗红：被灰压住的暗红点，只带极弱暖光，不发亮团。</summary>
        public static void UnderGlow(PxPainter p, float x, float y, float k, uint ember)
        {
            if (k <= 0.03f) return;
            p.Glow(x, y, 2.5f, ember, 0.11f * k);
            p.Dot(x, y, ember, 0.72f * k);
        }
    }
}
