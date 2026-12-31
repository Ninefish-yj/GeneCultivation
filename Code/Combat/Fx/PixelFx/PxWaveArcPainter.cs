using System;
using Code.Combat.Fx.BigFx;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 整屏浪弧（水系「水之九律·倾天·大潮」母题放大）瓦片画家：纯 C#，无 UnityEngine。
    /// 3 列 × 2 行瓦片 = 768×320；波峰线/波体下缘/拖尾强度全部取 <see cref="WaveArcCore"/> 纯逻辑口径。
    /// 像素口径：色板走 <see cref="PxWaterLib.WaterRamp"/>（火系换 FireRamp、雷系换 Volt），
    /// 波体按到波峰线的深度分档落硬像素，噪声咬出锯齿破边；白沫成团、水滴走 <see cref="PxWaterLib.Bead"/>；
    /// 不做连续渐变插值，不全片同亮度。禁用 p.Disc / p.Circle / p.Ellipse / p.BlendPx。
    /// 坐标口径：核心口径用网格全局坐标，画家内部换算到本瓦片帧坐标。
    /// </summary>
    public static class PxWaveArcPainter
    {
        private static uint[] RampFor(BigFxElement pElement)
        {
            switch (pElement)
            {
                case BigFxElement.Fire: return PxParticles.FireRamp;
                case BigFxElement.Thunder: return PxTechThunder.Volt;
                default: return PxWaterLib.WaterRamp();
            }
        }

        /// <summary>
        /// 画一块瓦片。p 为已 Reset 的 256×160 帧画家；网格坐标口径见 <see cref="WaveArcSpec"/>。
        /// </summary>
        public static void PaintTile(PxPainter p, BigFxElement element, float t, float duration, int seed,
            int col, int row)
        {
            if (p == null) return;
            float env = WaveArcCore.Envelope(t, duration);
            if (env <= 0.004f) return;

            p.Place(0f, 0f);
            p.Fade = env;

            uint[] C = RampFor(element);
            int n = C.Length;
            float headX = WaveArcCore.HeadX(t, duration);
            int tileX0 = col * TiledFxGeometry.TileW;
            int tileY0 = row * TiledFxGeometry.TileH;

            // 波体分层填充：逐列按波峰线 → 波体下缘扫列；弧头前方 CrestY/BodyBottomY 为 NaN，天然留空。
            p.Each(0, 0, TiledFxGeometry.TileW, TiledFxGeometry.TileH, (x, y, sx, sy) =>
            {
                float gx = tileX0 + x;
                float gy = tileY0 + y;
                float crest = WaveArcCore.CrestY(gx, t, duration, seed);
                if (float.IsNaN(crest)) return;
                float bottom = WaveArcCore.BodyBottomY(gx, t, duration, seed);
                if (float.IsNaN(bottom)) return;
                if (gy < crest - WaveArcSpec.FoamBandPx || gy > bottom) return;

                float trail = WaveArcCore.TrailFactor(gx, headX);
                float span = Math.Max(1f, bottom - crest);
                float v = (gy - crest) / span;

                // 噪声咬边：底缘与两侧肩部破碎淡出，不切规整硬边；身后收浅处整体压暗。
                float nEdge = PxMath.Noise2(gx * 0.09f, gy * 0.11f + t * 1.6f, seed + 3);
                float nBody = PxMath.Noise2(gx * 0.23f, gy * 0.23f, seed + 7);
                if (v > 0.92f && nEdge < -0.55f) return;
                if (trail < 0.15f && nEdge < -0.70f) return;
                // 尾段（trail 小）不靠半透明压暗（半透明深蓝混草地会发绿发脏），改为纵向收薄：
                // 身后水墙越来越矮，只留下层水痕（余波），保留不透明硬像素色阶、不做椒盐噪点。
                if (trail < 0.95f)
                {
                    float depthCap = 0.28f + 0.72f * trail;
                    if (v > depthCap) return;
                }

                uint colr = TierColor(C, n, v, nBody);
                p.Px(x, y, colr);
            });

            int frame = (int)Math.Floor(t * 12f);
            var rng = PxLightningLib.RngOf(seed, 5, frame);

            // 弧形波峰线：厚白描线 + 弧头前缘鼓包；白沫沿峰线成团、厚薄不均锯齿边。
            for (int gx = tileX0; gx < tileX0 + TiledFxGeometry.TileW; gx++)
            {
                float crest = WaveArcCore.CrestY(gx, t, duration, seed);
                if (float.IsNaN(crest)) continue;
                float localX = gx - tileX0;
                float localY = crest - tileY0;
                float trail = WaveArcCore.TrailFactor(gx, headX);
                bool atHead = headX - gx < 26f;

                p.Dot(localX, localY, C[n - 1], env);
                p.Dot(localX, localY + 1, C[n - 2], env * 0.9f);
                if (atHead)
                {
                    // 弧头前缘鼓包：更厚白沫层 + 亮团。
                    p.Dot(localX, localY - 1, C[n - 1], env);
                    p.Dot(localX, localY + 2, C[n - 3], env * 0.85f);
                }

                // 白沫团块：越靠弧头越厚，拖尾越远越稀。
                float foamProb = 0.22f + 0.66f * trail + (atHead ? 0.12f : 0f);
                int clumps = rng.Chance(foamProb) ? (atHead ? 2 : 1) : 0;
                for (int k = 0; k < clumps; k++)
                {
                    float ox = rng.Range(-3f, 3f);
                    float oy = rng.Range(-3.5f, 2.5f);
                    p.Dot(localX + ox, localY + oy, rng.Chance(0.5f) ? C[n - 1] : C[n - 2], env * 0.85f);
                }
            }

            // 弧头卷曲浪唇：沿前缘向下前卷的白像素折线（仿 WaveFall 唇口）。
            DrawHeadLip(p, C, n, headX, tileX0, tileY0, t, duration, seed, env);

            // 碎沫水滴：沿峰线与拖尾撒 Bead，弧头最密、拖尾 TrailFactor 越远越稀。
            for (int gx = tileX0; gx < tileX0 + TiledFxGeometry.TileW; gx += 2)
            {
                float crest = WaveArcCore.CrestY(gx, t, duration, seed);
                if (float.IsNaN(crest)) continue;
                float trail = WaveArcCore.TrailFactor(gx, headX);
                if (trail <= 0.05f) continue;
                if (!rng.Chance(0.16f * trail)) continue;
                float localX = gx - tileX0;
                float localY = crest - tileY0 + rng.Range(2f, Math.Min(26f, WaveArcSpec.BodyDepthPx * 0.7f));
                int size = rng.Chance(0.35f) ? 2 : 1;
                PxWaterLib.Bead(p, localX, localY,
                    rng.Range(-20f, 20f), rng.Range(10f, 60f), size, C, env * 0.6f * trail);
            }
        }

        /// <summary>按深度 v（0 峰线 → 1 下缘）+ 噪声选档：白沫 → 亮层 → 中层 → 深水。</summary>
        private static uint TierColor(uint[] C, int n, float v, float noise)
        {
            if (v < 0.12f) return noise > 0.25f ? C[n - 1] : C[n - 2];
            if (v < 0.35f) return noise > 0.25f ? C[n - 3] : C[Math.Max(0, n - 4)];
            if (v < 0.70f) return noise > 0.30f ? C[Math.Max(0, n - 5)] : C[Math.Max(0, n - 6)];
            return noise > 0.30f ? C[Math.Max(0, n - 7)] : C[0];
        }

        /// <summary>弧头浪唇：前缘两三道短折线向下前卷，白芯浅青边。</summary>
        private static void DrawHeadLip(PxPainter p, uint[] C, int n, float headX,
            int tileX0, int tileY0, float t, float duration, int seed, float env)
        {
            if (headX <= WaveArcSpec.HeadStartX + 4f) return;
            float crest = WaveArcCore.CrestY(headX, t, duration, seed);
            if (float.IsNaN(crest)) return;
            float lx = headX - tileX0;
            float ly = crest - tileY0;
            if (lx < -6f || lx > TiledFxGeometry.TileW + 6f) return;

            var rng = PxLightningLib.RngOf(seed, 19, (int)Math.Floor(t * 12f));
            for (int k = -1; k <= 1; k++)
            {
                float x0 = lx + k * 4f;
                p.Line(x0, ly + 1f, x0 + k * 2f + rng.Range(-1f, 1f), ly + 8f + rng.Range(0f, 4f),
                    C[n - 1], env * 0.85f);
            }
            p.Dot(lx, ly + 9f, C[n - 2], env * 0.7f);
        }
    }
}
