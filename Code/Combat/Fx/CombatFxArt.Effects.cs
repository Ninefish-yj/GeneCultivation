// ============================================================
// 文件: CombatFxArt.Effects.cs
// 归属: CombatFxArt（程序化战斗图元工厂）
// 职责: 法阵、领域、觉醒/爆点、漫画风与线条特效
// 说明: 由原 CombatFxArt.cs 按职责拆分，方法体与行为未改动。
// ============================================================
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    internal static partial class CombatFxArt
    {
        /// <summary>符文法阵环：粗环 + 圆周 12 刻度（领域展开）。
        /// v0.26.19 叠加复合符文环装饰层（双环+对角符线+中心光点），法阵质感更复杂。</summary>
        /// <summary>v0.28.27：符文法阵改为**线稿**——细环 + 12 刻度 + 六芒星 + 核心双环，内部不再有实心色带</summary>
        private static float RuneRingAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float d = Mathf.Sqrt(dx * dx + dy * dy);
            float r = (w - 1) * 0.5f;
            // v0.48.4：线宽按分辨率等比放大（设计稿 49px），提分辨率后世界线宽不变
            float s = (w - 1) / 48f;
            float a = 0f;

            // 1) 外细环（1px 线，不是色带）
            a = Mathf.Max(a, 1f - Mathf.Abs(d - r * 0.92f) / (0.95f * s));
            // 2) 内细环
            a = Mathf.Max(a, (1f - Mathf.Abs(d - r * 0.70f) / (0.85f * s)) * 0.85f);
            // 3) 环间 12 刻度（细短刺，只画在两道环之间）
            if (d > r * 0.70f && d < r * 0.92f)
            {
                float ang = Mathf.Atan2(dy, dx);
                float step = Mathf.PI * 2f / 12f;
                float kf = ang / step - Mathf.Floor(ang / step);
                float spread = Mathf.Min(kf, 1f - kf) * step * r;
                if (spread < 0.9f * s) a = Mathf.Max(a, 0.95f);
            }
            // 4) 六芒星（正反两个三角形，细线）
            float R = r * 0.56f;
            for (int tri = 0; tri < 2; tri++)
            {
                float off = tri == 0 ? 0f : Mathf.PI / 3f;
                for (int i = 0; i < 3; i++)
                {
                    float a1 = off + i * Mathf.PI * 2f / 3f;
                    float a2 = off + (i + 1) * Mathf.PI * 2f / 3f;
                    float x1 = cx + Mathf.Cos(a1) * R, y1 = cy + Mathf.Sin(a1) * R;
                    float x2 = cx + Mathf.Cos(a2) * R, y2 = cy + Mathf.Sin(a2) * R;
                    a = Mathf.Max(a, SegGlow(x, y, x1, y1, x2, y2, 0.85f * s) * 0.9f);
                }
            }
            // 5) 核心双细环 + 一点中心
            a = Mathf.Max(a, (1f - Mathf.Abs(d - r * 0.20f) / (0.75f * s)) * 0.8f);
            a = Mathf.Max(a, (1f - Mathf.Abs(d - r * 0.12f) / (0.7f * s)) * 0.7f);
            if (d < r * 0.05f) a = Mathf.Max(a, 0.9f);
            return Mathf.Clamp01(a);
        }

        /// <summary>兼容旧调用：基础环 = 上面的线稿环（不再有实心色带）</summary>
        private static float RuneRingBaseAt(int x, int y, int w, int h)
        {
            return RuneRingAt(x, y, w, h);
        }
        /// <summary>v0.28.40：身体泛光——沿身体轮廓的柔光环带（中间亮、内外双衰减）</summary>
        private static float BodyGlowAt(int x, int y, int w, int h)
        {
            float c = (w - 1) * 0.5f, R = (w - 1) * 0.5f;
            float dx = x - c, dy = y - c;
            float d = Mathf.Sqrt(dx * dx + dy * dy) / R;
            float band = Mathf.Abs(d - 0.82f);
            float a = Mathf.Clamp01(1f - band / 0.16f);
            return a * a;   // 二次衰减 = 柔光
        }
        // ---- v0.28.35 逐帧动画图元（每帧形状不同，播放时是"动画"而非静止贴图） ----
        private static Sprite[] BuildAnimBurst()
        {
            const int N = 6, S = 96;
            var arr = new Sprite[N];
            for (int f = 0; f < N; f++)
            {
                float k = f / (float)(N - 1);            // 0→1 展开
                float core = Mathf.Lerp(0.10f, 0.03f, k); // 核心缩小
                float pts = Mathf.Lerp(0.30f, 0.95f, k);  // 星芒外扩
                float thin = Mathf.Lerp(0.22f, 0.05f, k); // 芒尖变细
                arr[f] = MakeShaded(S, S, (x, y) =>
                {
                    float c = (S - 1) * 0.5f, R = (S - 1) * 0.5f;
                    float dx = x - c, dy = y - c;
                    float d = Mathf.Sqrt(dx * dx + dy * dy) / R;
                    float a = 0f;
                    if (d < core) a = 1f;
                    float ang = Mathf.Atan2(dy, dx);
                    float sec = Mathf.PI * 2f / 8f;
                    float kk = Mathf.Abs(ang % sec); if (kk > sec * 0.5f) kk = sec - kk;
                    float halfAng = sec * thin * (1f - d / Mathf.Max(0.01f, pts));
                    if (d < pts && kk < Mathf.Max(0.02f, halfAng) * d) a = Mathf.Max(a, Mathf.Lerp(1f, 0.35f, d / pts));
                    return a;
                }, (x, y) =>
                {
                    float c2 = (S - 1) * 0.5f, R2 = (S - 1) * 0.5f;
                    float dd = Mathf.Sqrt((x - c2) * (x - c2) + (y - c2) * (y - c2)) / R2;
                    return Mathf.Lerp(1f, 0.45f, Mathf.Clamp01(dd));   // 核心亮 → 边缘暗
                });
            }
            return arr;
        }

        private static Sprite[] BuildAnimSlash()
        {
            const int N = 5, S = 96;
            var arr = new Sprite[N];
            for (int f = 0; f < N; f++)
            {
                float k = f / (float)(N - 1);
                float span = Mathf.Lerp(0.55f, 1.15f, k);   // 弧长
                float thick = Mathf.Lerp(0.16f, 0.03f, k);  // 变薄
                float offset = Mathf.Lerp(-0.25f, 0.25f, k);
                arr[f] = Make(S, S, (x, y) =>
                {
                    float c = (S - 1) * 0.5f, R = (S - 1) * 0.5f;
                    float dx = (x - c) / R, dy = (y - c) / R;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float ang = Mathf.Atan2(dy, dx);
                    float arc = Mathf.Abs(Mathf.DeltaAngle(ang * Mathf.Rad2Deg, offset * 180f)) * Mathf.Deg2Rad;
                    if (arc > span) return 0f;
                    float band = Mathf.Abs(d - 0.62f);
                    if (band > thick) return 0f;
                    float fade = 1f - Mathf.Clamp01(arc / span);
                    return Mathf.Clamp01((1f - band / thick) * fade * 1.2f);
                });
            }
            return arr;
        }

        private static Sprite[] BuildAnimRing()
        {
            const int N = 5, S = 96;
            var arr = new Sprite[N];
            for (int f = 0; f < N; f++)
            {
                float k = f / (float)(N - 1);
                float radius = Mathf.Lerp(0.15f, 0.92f, k);
                float thick = Mathf.Lerp(0.10f, 0.02f, k);
                float alpha = Mathf.Lerp(1f, 0.25f, k);
                arr[f] = Make(S, S, (x, y) =>
                {
                    float c = (S - 1) * 0.5f, R = (S - 1) * 0.5f;
                    float dx = (x - c) / R, dy = (y - c) / R;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float band = Mathf.Abs(d - radius);
                    if (band > thick) return 0f;
                    return Mathf.Clamp01(1f - band / thick) * alpha;
                });
            }
            return arr;
        }
        /// <summary>v0.28.29：高精度神圣法阵（256px 纯线稿）——外双符环 + 12 符格 + 八剑芒 + 内六芒星 + 闪电弧 + 核心菱光。
        /// 结构按环→符→剑→星→电→核的层次，无实心填充。</summary>
        private static float DivineCircleAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float d = Mathf.Sqrt(dx * dx + dy * dy);
            float r = (w - 1) * 0.5f;
            float ang = Mathf.Atan2(dy, dx);
            float lineW = 1.35f;
            float a = 0f;

            // 1) 外环 + 次外环（双线）
            a = Mathf.Max(a, 1f - Mathf.Abs(d - r * 0.96f) / lineW);
            a = Mathf.Max(a, (1f - Mathf.Abs(d - r * 0.90f) / (lineW * 0.85f)) * 0.9f);
            // 2) 内环 + 内次环
            a = Mathf.Max(a, (1f - Mathf.Abs(d - r * 0.72f) / lineW) * 0.95f);
            a = Mathf.Max(a, (1f - Mathf.Abs(d - r * 0.66f) / (lineW * 0.8f)) * 0.8f);

            // 3) 符格带（0.72r~0.90r）：12 个方框符，框内随机小笔画
            if (d > r * 0.72f && d < r * 0.90f)
            {
                float step = Mathf.PI * 2f / 12f;
                float k = (ang + Mathf.PI) / step;
                int idx = Mathf.FloorToInt(k);
                float kf = k - idx;
                float mid = 0.5f;
                float boxHalf = 0.20f;
                if (Mathf.Abs(kf - mid) < boxHalf)
                {
                    float rad = (d - r * 0.72f) / (r * 0.18f);          // 0..1
                    bool box = Mathf.Abs(kf - mid) > boxHalf - 0.035f || rad < 0.06f || rad > 0.94f;
                    if (box) a = Mathf.Max(a, 0.9f);
                    else
                    {
                        // 符内笔画：每格用 idx 决定 3 笔画中的两条
                        int s1 = idx % 3, s2 = (idx + 1) % 3;
                        bool stroke = false;
                        if (s1 == 0) stroke |= Mathf.Abs(rad - 0.45f) < 0.06f;
                        if (s1 == 1) stroke |= Mathf.Abs(rad - 0.65f) < 0.06f;
                        if (s1 == 2) stroke |= Mathf.Abs(kf - mid) < 0.02f;
                        if (s2 == 0) stroke |= Mathf.Abs(rad - 0.30f) < 0.05f && Mathf.Abs(kf - mid) > 0.07f;
                        if (s2 == 1) stroke |= Mathf.Abs(rad - 0.78f) < 0.05f && Mathf.Abs(kf - mid) > 0.07f;
                        if (s2 == 2) stroke |= Mathf.Abs(kf - mid - 0.09f) < 0.018f;
                        if (stroke) a = Mathf.Max(a, 0.72f);
                    }
                }
            }

            // 4) 八剑芒（0.30r~0.66r 的细长菱形，带中脊线）
            for (int i = 0; i < 8; i++)
            {
                float ba = Mathf.PI * 2f / 8f * i + Mathf.PI / 8f;
                float ux = Mathf.Cos(ba), uy = Mathf.Sin(ba);
                float along = dx * ux + dy * uy;              // 沿剑轴
                float perp = Mathf.Abs(dx * -uy + dy * ux);   // 垂直剑轴
                if (along < r * 0.16f || along > r * 0.68f) continue;
                float t = (along - r * 0.16f) / (r * 0.52f);   // 0 根部 → 1 剑尖
                float halfW = r * (0.055f * (1f - t) * (1f - t) + 0.004f);
                if (perp < halfW) a = Mathf.Max(a, 0.95f);
                if (perp < 0.55f && t > 0.05f) a = Mathf.Max(a, 1f);   // 中脊高光
                // 剑柄横挡
                if (Mathf.Abs(along - r * 0.19f) < 0.9f && perp < halfW * 3.2f) a = Mathf.Max(a, 0.9f);
            }

            // 5) 内六芒星（两枚三角，细线）
            float R6 = r * 0.34f;
            for (int tri = 0; tri < 2; tri++)
            {
                float off = tri == 0 ? Mathf.PI / 2f : Mathf.PI / 2f + Mathf.PI / 3f;
                for (int i = 0; i < 3; i++)
                {
                    float a1 = off + i * Mathf.PI * 2f / 3f, a2 = off + (i + 1) * Mathf.PI * 2f / 3f;
                    a = Mathf.Max(a, SegGlow(x, y, cx + Mathf.Cos(a1) * R6, cy + Mathf.Sin(a1) * R6,
                                                   cx + Mathf.Cos(a2) * R6, cy + Mathf.Sin(a2) * R6, 0.9f) * 0.85f);
                }
            }

            // 6) 闪电弧（环内随机折线，按坐标哈希稳定）
            int seed = (x * 73856093) ^ (y * 19349663);
            for (int arc = 0; arc < 3; arc++)
            {
                float baseAng = (arc * 2.1f) + (Mathf.Abs(seed) % 100) * 0.01f;
                float prevX = cx + Mathf.Cos(baseAng) * r * 0.30f, prevY = cy + Mathf.Sin(baseAng) * r * 0.30f;
                for (int seg = 1; seg <= 5; seg++)
                {
                    float rr = r * (0.30f + seg * 0.075f);
                    float jitter = ((Mathf.Abs(seed >> (seg * 3)) % 100) / 100f - 0.5f) * 0.22f;
                    float aa = baseAng + jitter;
                    float nx2 = cx + Mathf.Cos(aa) * rr, ny2 = cy + Mathf.Sin(aa) * rr;
                    a = Mathf.Max(a, SegGlow(x, y, prevX, prevY, nx2, ny2, 0.75f) * 0.8f);
                    prevX = nx2; prevY = ny2;
                }
            }

            // 7) 核心菱光 + 中心一点
            float diamond = Mathf.Abs(dx) + Mathf.Abs(dy);
            a = Mathf.Max(a, (1f - Mathf.Abs(diamond - r * 0.10f) / 1.2f) * 0.95f);
            if (d < r * 0.028f) a = Mathf.Max(a, 1f);
            return Mathf.Clamp01(a);
        }
        // ---- v0.27.13b 觉醒大场面图案函数（四层复合法阵 + 双层反旋光柱环）----

        /// <summary>觉醒法阵（128px 四层复合）：外圈 24 芒星放射 + 芒尖短刺、中圈 12 符文符点连弧、
        /// 内层六芒星双向嵌套、核心三同心细环 + 十字星芒。极坐标对称合成，粒子 Spin 旋转动画。</summary>
        private static float MegaBurstAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float d = Mathf.Sqrt(dx * dx + dy * dy);
            float r = (w - 1) * 0.5f;
            float a = 0f;

            // 层1：外圈 24 芒星环（刻度亮 + 环体暗）
            float ring1 = r * 0.90f;
            if (Mathf.Abs(d - ring1) < 2.6f)
            {
                float ang = Mathf.Atan2(dy, dx);
                float step = Mathf.PI * 2f / 24f;
                float k = ang / step; float kf = k - Mathf.Floor(k);
                float spread = Mathf.Min(kf, 1f - kf) * step;
                float edge = 1f - Mathf.Abs(d - ring1) / 2.6f;
                if (spread < step * 0.14f) a = Mathf.Max(a, edge);
                else a = Mathf.Max(a, edge * 0.32f);
            }
            // 芒尖：24 条放射短刺（外扩到画布缘，尖端渐隐）
            if (d >= ring1 && d <= r * 1.0f)
            {
                float ang = Mathf.Atan2(dy, dx);
                float step = Mathf.PI * 2f / 24f;
                float k = ang / step; float kf = k - Mathf.Floor(k);
                if (Mathf.Min(kf, 1f - kf) * step < step * 0.09f)
                {
                    float t = (d - ring1) / Mathf.Max(1f, r * 1.0f - ring1);
                    a = Mathf.Max(a, (1f - t) * 0.85f);
                }
            }

            // 层2：中圈 12 符文符点（粗点 + 细连弧）
            float ring2 = r * 0.66f;
            if (Mathf.Abs(d - ring2) < 1.8f)
            {
                float ang = Mathf.Atan2(dy, dx);
                float step = Mathf.PI * 2f / 12f;
                float k = ang / step; float kf = k - Mathf.Floor(k);
                float spread = Mathf.Min(kf, 1f - kf) * step;
                float edge = 1f - Mathf.Abs(d - ring2) / 1.8f;
                if (spread < step * 0.30f) a = Mathf.Max(a, edge * 0.95f);
                else a = Mathf.Max(a, edge * 0.28f);
            }

            // 层3：内层六芒星（正反两个等边三角形嵌套）
            float r3 = r * 0.50f;
            for (int i = 0; i < 3; i++)
            {
                float ang = i * Mathf.PI * 2f / 3f;
                float px = cx + Mathf.Cos(ang) * r3, py = cy + Mathf.Sin(ang) * r3;
                float qx = cx + Mathf.Cos(ang + Mathf.PI * 2f / 3f) * r3, qy = cy + Mathf.Sin(ang + Mathf.PI * 2f / 3f) * r3;
                a = Mathf.Max(a, SegGlow(x, y, px, py, qx, qy, 1.6f));
                float r4 = r3 * 0.82f;
                float ux = cx + Mathf.Cos(ang + Mathf.PI / 3f) * r4, uy = cy + Mathf.Sin(ang + Mathf.PI / 3f) * r4;
                float vx = cx + Mathf.Cos(ang + Mathf.PI) * r4, vy = cy + Mathf.Sin(ang + Mathf.PI) * r4;
                a = Mathf.Max(a, SegGlow(x, y, ux, uy, vx, vy, 1.1f));
            }

            // 层4：核心三同心细环 + 中心亮斑 + 十字星芒
            for (int i = 0; i < 3; i++)
            {
                float rr = r * (0.16f + i * 0.09f);
                float lo = rr * 0.78f, hi = rr;
                if (d >= lo && d <= hi)
                {
                    float e = Mathf.Min(d - lo, hi - d);
                    a = Mathf.Max(a, Mathf.Clamp01(e + 0.5f) * 0.65f);
                }
            }
            if (d < r * 0.13f) a = Mathf.Max(a, 1f - d / Mathf.Max(1f, r * 0.13f));
            a = Mathf.Max(a, SegGlow(x, y, cx - r * 0.28f, cy, cx + r * 0.28f, cy, 1.1f));
            a = Mathf.Max(a, SegGlow(x, y, cx, cy - r * 0.28f, cx, cy + r * 0.28f, 1.1f));

            return Mathf.Clamp01(a);
        }

        /// <summary>v0.27.52 基因双螺旋：两股正弦光带 + 峰值碱基对横档 + 顶底端点光点（DNA 意象，非圆）</summary>
        private static float GeneHelixAt(int x, int y, int w, int h)
        {
            float cy = (h - 1) * 0.5f;
            float t = h > 1 ? y / (float)(h - 1) : 0f;
            float theta = t * 6.2831853f * 3f; // 3 个周期
            float amp = w * 0.17f;
            float x1 = cy + Mathf.Sin(theta) * amp;
            float x2 = cy - Mathf.Sin(theta) * amp;
            float a = 0f;

            // 两股主链（线宽 ~2.2px，中心最亮）
            float d1 = Mathf.Abs(x - x1);
            float d2 = Mathf.Abs(x - x2);
            if (d1 <= 2.2f) a = Mathf.Max(a, Mathf.Clamp01(1f - (d1 - 0.6f) / 1.6f));
            if (d2 <= 2.2f) a = Mathf.Max(a, Mathf.Clamp01(1f - (d2 - 0.6f) / 1.6f));

            // 碱基对横档：两股间距最大处（|sin|≈1）连接
            float phase = Mathf.Abs(Mathf.Sin(theta));
            if (phase > 0.80f)
            {
                float lo = Mathf.Min(x1, x2), hi = Mathf.Max(x1, x2);
                if (x >= lo && x <= hi) a = Mathf.Max(a, 0.42f);
            }

            // 顶/底端点光点
            float rEnd = w * 0.045f;
            float topY = h * 0.04f, botY = h * 0.96f;
            float dTop = Mathf.Sqrt((x - cy) * (x - cy) + (y - topY) * (y - topY));
            float dBot = Mathf.Sqrt((x - cy) * (x - cy) + (y - botY) * (y - botY));
            if (dTop < rEnd) a = Mathf.Max(a, 1f - dTop / rEnd);
            if (dBot < rEnd) a = Mathf.Max(a, 1f - dBot / rEnd);

            return Mathf.Clamp01(a);
        }

        /// <summary>v0.27.58 线条星（非实体星芒）：N 顶点圆周均布，每步跳 step 个顶点连线段——
        /// step=2 即一笔画星形线（五芒/六芒/多芒均适用），内部镂空，仅线段有 alpha（SegGlow 线宽 1.8px）。</summary>
        private static float LineStarAt(int x, int y, int w, int h, int pts, int step, float r)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            for (int i = 0; i < pts; i++)
            {
                float ang1 = i * Mathf.PI * 2f / pts - Mathf.PI / 2f;          // 起点（尖角朝上）
                float ang2 = (i + step) * Mathf.PI * 2f / pts - Mathf.PI / 2f;  // 终点（隔 step 顶点）
                float x1 = cx + Mathf.Cos(ang1) * r, y1 = cy + Mathf.Sin(ang1) * r;
                float x2 = cx + Mathf.Cos(ang2) * r, y2 = cy + Mathf.Sin(ang2) * r;
                a = Mathf.Max(a, SegGlow(x, y, x1, y1, x2, y2, 1.8f));
            }
            return Mathf.Clamp01(a);
        }

        // ================================================================
        // v0.27.59 漫画动漫特效图元库：日漫式程序化图元
        // （速度线/集中线/爆裂星芒/冲击环/烟云/卡通闪电/斩击/网点/冲刺星/拟声框）
        // 全部白膜 alpha 生成，颜色由粒子 Grad 统一染；Sized 由调用方控制。
        // ================================================================

        /// <summary>确定性随机 0~1（图元内部 hash 抖动用，输入不依赖像素坐标）。</summary>
        private static float Rand01(int a, int seed)
        {
            float h = Mathf.Sin(a * 12.9898f + seed * 78.233f) * 43758.5453f;
            h = h - Mathf.Floor(h);
            return h;
        }

        /// <summary>角度差取 [-π, π]。</summary>
        private static float AngDelta(float ang, float baseAng)
        {
            float d = ang - baseAng;
            while (d > Mathf.PI) d -= Mathf.PI * 2f;
            while (d < -Mathf.PI) d += Mathf.PI * 2f;
            return d;
        }

        /// <summary>速度线（冲刺/爆发背景）：从中心向外放射的短线簇，每根线径向长度与宽度
        /// 由 hash 抖动（n=8 稀疏 / n=16 密集），中段最强、首尾渐隐，漫画冲刺感。</summary>
        private static float MangaSpeedLinesAt(int x, int y, int w, int h, int n)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float R = (w - 1) * 0.5f;
            if (dist < R * 0.12f || dist > R) return 0f;
            float ang = Mathf.Atan2(dy, dx);
            float step = Mathf.PI * 2f / n;
            float a = 0f;
            for (int i = 0; i < n; i++)
            {
                float a0 = i * step + Rand01(i, 7) * step * 0.4f;   // 每根线角向微抖动
                float da = Mathf.Abs(AngDelta(ang, a0));
                float halfW = 0.05f + Rand01(i, 11) * 0.06f;        // 线宽 0.05~0.11 rad
                if (da > halfW) continue;
                float r0 = R * (0.16f + Rand01(i, 3) * 0.10f);      // 起始半径
                float r1 = R * (0.42f + Rand01(i, 5) * 0.30f);      // 结束半径（长短不一）
                if (dist < r0 || dist > r1) continue;
                // 中段强、两端渐隐
                float fade = Mathf.Min(1f, (dist - r0) / (R * 0.05f)) * Mathf.Min(1f, (r1 - dist) / (R * 0.05f));
                a = Mathf.Max(a, (1f - da / halfW) * fade);
            }
            return Mathf.Clamp01(a);
        }

    }
}
