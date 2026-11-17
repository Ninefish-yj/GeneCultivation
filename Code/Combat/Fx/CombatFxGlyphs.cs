// ============================================================
// 程序化法阵图元库（v0.48.5）
// 仅保留觉醒/战神级图案：11–13 阶星阵、星爆、六芒封印、空间撕裂。
// 普通元素/状态图元已由 CombatFxArt / ElementFxArt 的程序化形态承担。
// 帧尺寸 64×64（高阶图案 128px），PPU 100，世界宽由调用方粒子的 Px 控制。
// 单一职责：只产白底 alpha Sprite（染色交给 AbilityFx 的标签基准色×id 哈希派生）。
// ============================================================

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    /// <summary>程序化标签意象图元：白底 Sprite，运行时懒生成缓存。</summary>
    public static class CombatFxGlyphs
    {
        public const int SIZE = 64;

        private static readonly Dictionary<string, Sprite> Cache = new Dictionary<string, Sprite>();

        public static Sprite Get(string glyphId)
        {
            if (Cache.TryGetValue(glyphId, out var sp)) return sp;
            var fn = Resolve(glyphId);
            if (fn == null) return null;
            // v0.25.99 战神级图案用 128px 大图元（12 芒星/符文环等细节在 64px 会糊）
            bool big = glyphId == "art_glyph_wararray" || glyphId == "art_glyph_starburst";
            sp = big ? MakeEx(fn, 128) : Make(fn);
            Cache[glyphId] = sp;
            return sp;
        }

        private static Func<int, int, float> Resolve(string id)
        {
            switch (id)
            {
                // v0.25.99 战神级程序化图案（华丽大场面）
                case "art_glyph_wararray":   return G_WarArray(SIZE);    // 11 阶：十二芒星+内环+16 符文点
                case "art_glyph_wararray_12": return G_WarArray2(SIZE);  // 12 阶：双环+六芒星+符文带
                case "art_glyph_wararray_13": return G_WarArray3(SIZE);  // 13 阶：十六芒+三环+辐条+核心菱
                case "art_glyph_starburst":  return G_StarBurst(SIZE);   // 八芒闪电+双环
            case "art_glyph_hexseal": return G_HexSeal(SIZE);       // v0.35.5: hex seal for deep awakening
            case "art_glyph_spacetear": return G_SpaceTear(SIZE);    // v0.33.1：空间撕裂（纵向锯齿缝 + 内黑外辉 + 碎屑内吸）
                default:                     return null;
            }
        }

        /// <summary>按像素 alpha 生成精灵（统一走 CombatFxArt.BuildSprite：带明暗，不再是纯白平面）。</summary>
        private static Sprite Make(Func<int, int, float> alpha)
            => CombatFxArt.BuildSprite(SIZE, SIZE, alpha);

        // ---------------------------------------------------------- 基元 --

        private static float Dist(float x, float y, float cx, float cy)
            => Mathf.Sqrt((x - cx) * (x - cx) + (y - cy) * (y - cy));

        // ---------------------------------------------------------- 工具 --

        private static float SegmentAlpha(int x, int y, float x1, float y1, float x2, float y2, float w)
        {
            float dx = x2 - x1, dy = y2 - y1;
            float len2 = dx * dx + dy * dy;
            if (len2 < 0.001f) return 0f;
            float t = ((x - x1) * dx + (y - y1) * dy) / len2;
            t = Mathf.Clamp01(t);
            float px = x1 + t * dx, py = y1 + t * dy;
            return Mathf.Clamp01(w + 0.5f - Dist(x, y, px, py));
        }

        // ---------------------------------------------------------- v0.25.99 战神级图案 --

        private static Sprite MakeEx(Func<int, int, float> alpha, int size)
            => CombatFxArt.BuildSprite(size, size, alpha);

        /// <summary>战神法阵：十二芒星 + 符文环 + 火焰纹（华丽主图案，金红染色）。</summary>
        private static Func<int, int, float> G_WarArray(int size)
        {
            float c = size * 0.5f, R = size * 0.5f;
            return (x, y) =>
            {
                float dx = x - c, dy = y - c;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                if (d > R * 0.94f) return 0f;
                float theta = Mathf.Atan2(dy, dx);
                float a = 0f;
                // 1) 核心实心
                a = Mathf.Max(a, Mathf.Clamp01(R * 0.16f + 1f - d) * 0.9f);
                // 2) 十二芒星（12 扇区尖角，中心 0.72R → 边界 0.46R）
                float sec = theta % (Mathf.PI * 2f / 12f);
                if (sec > Mathf.PI / 12f) sec -= Mathf.PI * 2f / 12f;
                if (sec < -Mathf.PI / 12f) sec += Mathf.PI * 2f / 12f;
                float t12 = Mathf.Abs(sec) / (Mathf.PI / 12f);
                float rad = R * (0.72f * (1f - 0.36f * t12));
                if (d <= rad) a = Mathf.Max(a, 0.85f);
                if (Mathf.Abs(d - rad) < 1.4f) a = Mathf.Max(a, 1f);      // 星缘高亮
                // 3) 符文点（v0.28.31：去掉最外层 0.87R 圆环，只留内环 + 16 符文菱形）
                if (Mathf.Abs(d - 0.80f * R) < 1.2f) a = Mathf.Max(a, 0.7f);
                float sec16 = theta % (Mathf.PI * 2f / 16f);
                if (sec16 > Mathf.PI / 16f) sec16 -= Mathf.PI * 2f / 16f;
                if (sec16 < -Mathf.PI / 16f) sec16 += Mathf.PI * 2f / 16f;
                float rm = 0.835f * R;
                float dm = Mathf.Sqrt((d - rm) * (d - rm) + (sec16 * rm) * (sec16 * rm));
                if (dm < 3.2f) a = Mathf.Max(a, 1f);                      // 符文菱形
                // 4) 火焰纹（0.30R，8 波正弦扰动波浪环）
                float wob = 0.30f * R + Mathf.Sin(theta * 8f) * 0.06f * R;
                if (Mathf.Abs(d - wob) < 1.8f) a = Mathf.Max(a, 0.95f);
                return a;
            };
        }

        /// <summary>v0.28.40：12 阶法阵——双环 + 六芒星 + 18 段符文带（花纹与 11 阶明显不同）</summary>
        private static Func<int, int, float> G_WarArray2(int size)
        {
            float c = size * 0.5f, R = size * 0.5f;
            return (x, y) =>
            {
                float dx = x - c, dy = y - c;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                if (d > R * 0.95f) return 0f;
                float th = Mathf.Atan2(dy, dx);
                float a = 0f;
                // 双外环
                if (Mathf.Abs(d - 0.90f * R) < 1.3f) a = Mathf.Max(a, 0.95f);
                if (Mathf.Abs(d - 0.84f * R) < 1.0f) a = Mathf.Max(a, 0.70f);
                // 18 段符文带（长短交替）
                float seg = Mathf.PI * 2f / 18f;
                float k = (th + Mathf.PI) / seg;
                int idx = Mathf.FloorToInt(k);
                float kf = k - idx;
                if (d > 0.72f * R && d < 0.84f * R)
                {
                    float half = (idx % 3 == 0) ? 0.42f : 0.24f;
                    if (Mathf.Abs(kf - 0.5f) < half) a = Mathf.Max(a, 0.85f);
                }
                // 六芒星（正反三角，细线）
                float R6 = 0.52f * R;
                for (int tri = 0; tri < 2; tri++)
                {
                    float off = tri == 0 ? 0f : Mathf.PI / 3f;
                    for (int i = 0; i < 3; i++)
                    {
                        float a1 = off + i * Mathf.PI * 2f / 3f, a2 = off + (i + 1) * Mathf.PI * 2f / 3f;
                        float x1 = c + Mathf.Cos(a1) * R6, y1 = c + Mathf.Sin(a1) * R6;
                        float x2 = c + Mathf.Cos(a2) * R6, y2 = c + Mathf.Sin(a2) * R6;
                        a = Mathf.Max(a, SegmentAlpha(x, y, x1, y1, x2, y2, 1.0f));
                    }
                }
                // 核心细环
                if (Mathf.Abs(d - 0.16f * R) < 1.0f) a = Mathf.Max(a, 0.8f);
                return a;
            };
        }

        /// <summary>v0.28.40：13 阶法阵——十六芒 + 三环 + 12 条辐条 + 核心菱（最华丽的一档）</summary>
        private static Func<int, int, float> G_WarArray3(int size)
        {
            float c = size * 0.5f, R = size * 0.5f;
            return (x, y) =>
            {
                float dx = x - c, dy = y - c;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                if (d > R * 0.96f) return 0f;
                float th = Mathf.Atan2(dy, dx);
                float a = 0f;
                // 三环
                if (Mathf.Abs(d - 0.93f * R) < 1.4f) a = Mathf.Max(a, 1f);
                if (Mathf.Abs(d - 0.86f * R) < 1.0f) a = Mathf.Max(a, 0.75f);
                if (Mathf.Abs(d - 0.74f * R) < 1.0f) a = Mathf.Max(a, 0.60f);
                // 16 芒（尖角放射，0.30R~0.74R）
                float step16 = Mathf.PI * 2f / 16f;
                float k16 = (th + Mathf.PI) / step16;
                float f16 = Mathf.Abs(k16 - Mathf.Floor(k16) - 0.5f) * 2f;    // 0 中心 → 1 边
                float rayR = Mathf.Lerp(0.74f, 0.44f, f16) * R;
                if (d <= rayR) a = Mathf.Max(a, 0.55f);
                if (Mathf.Abs(d - rayR) < 1.2f) a = Mathf.Max(a, 0.95f);
                // 12 条辐条（环外短刺）
                float step12 = Mathf.PI * 2f / 12f;
                float k12 = (th + Mathf.PI) / step12;
                float f12 = Mathf.Abs(k12 - Mathf.Floor(k12) - 0.5f) * 2f;
                if (d > 0.74f * R && d < 0.93f * R && f12 > 0.86f) a = Mathf.Max(a, 0.9f);
                // 核心菱形
                float diamond = Mathf.Abs(dx) + Mathf.Abs(dy);
                if (Mathf.Abs(diamond - 0.13f * R) < 1.2f) a = Mathf.Max(a, 0.95f);
                if (d < 0.022f * R) a = Mathf.Max(a, 1f);
                return a;
            };
        }
        /// <summary>星爆：核心 + 八道闪电折线 + 双扩散环 + 光点（登神/10 阶+光柱）。</summary>
        private static Func<int, int, float> G_StarBurst(int size)
        {
            float c = size * 0.5f, R = size * 0.5f;
            return (x, y) =>
            {
                float dx = x - c, dy = y - c;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                if (d > R * 0.95f) return 0f;
                float theta = Mathf.Atan2(dy, dx);
                float a = 0f;
                a = Mathf.Max(a, Mathf.Clamp01(R * 0.16f + 1f - d) * 1f); // 核心
                if (Mathf.Abs(d - 0.45f * R) < 1.4f) a = Mathf.Max(a, 0.85f);
                if (Mathf.Abs(d - 0.62f * R) < 1.2f) a = Mathf.Max(a, 0.65f);
                for (int i = 0; i < 8; i++)                              // 八道闪电折线
                {
                    float a0 = i * Mathf.PI * 2f / 8f + Mathf.PI / 8f;
                    float mid = R * 0.55f, off = (i % 2 == 0 ? 1f : -1f) * R * 0.09f;
                    float x1 = c + Mathf.Cos(a0) * R * 0.16f, y1 = c + Mathf.Sin(a0) * R * 0.16f;
                    float x2 = c + Mathf.Cos(a0) * mid - Mathf.Sin(a0) * off, y2 = c + Mathf.Sin(a0) * mid + Mathf.Cos(a0) * off;
                    float x3 = c + Mathf.Cos(a0) * R * 0.88f, y3 = c + Mathf.Sin(a0) * R * 0.88f;
                    a = Mathf.Max(a, SegmentAlpha(x, y, x1, y1, x2, y2, 1.6f) * 0.95f);
                    a = Mathf.Max(a, SegmentAlpha(x, y, x2, y2, x3, y3, 1.6f) * 0.95f);
                }
                for (int i = 0; i < 10; i++)                             // 光点
                {
                    float ang = i * 1.3f;
                    float rr = R * (0.25f + (i % 5) * 0.13f);
                    if (Dist(x, y, c + Mathf.Cos(ang) * rr, c + Mathf.Sin(ang) * rr) < 1.5f) a = Mathf.Max(a, 1f);
                }
                return a;
            };
        }

        /// <summary>毁灭冲击：爆心 + 三冲击环（外环缺口锯齿）+ 八条裂纹（真神级掀地）。</summary>
        private static Func<int, int, float> G_ImpactRift(int size)
        {
            float c = size * 0.5f, R = size * 0.5f;
            return (x, y) =>
            {
                float dx = x - c, dy = y - c;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                if (d > R * 0.97f) return 0f;
                float theta = Mathf.Atan2(dy, dx);
                float a = 0f;
                a = Mathf.Max(a, Mathf.Clamp01(R * 0.12f + 1.5f - d) * 1f); // 爆心
                if (Mathf.Abs(d - 0.38f * R) < 1.6f) a = Mathf.Max(a, 0.8f);
                if (Mathf.Abs(d - 0.62f * R) < 1.2f) a = Mathf.Max(a, 0.6f);
                float sec8 = theta % (Mathf.PI * 2f / 8f);                 // 外环每 45° 域边缘缺口
                if (sec8 > Mathf.PI / 4f) sec8 -= Mathf.PI * 2f / 8f;
                if (sec8 < -Mathf.PI / 4f) sec8 += Mathf.PI * 2f / 8f;
                if (Mathf.Abs(sec8) < Mathf.PI / 4f * 0.72f && Mathf.Abs(d - 0.85f * R) < 2.4f) a = Mathf.Max(a, 0.9f);
                for (int i = 0; i < 8; i++)                               // 八条裂纹
                {
                    float a0 = i * Mathf.PI * 2f / 8f;
                    float rB = R * (0.62f + (i % 3) * 0.1f);
                    float x1 = c + Mathf.Cos(a0) * R * 0.12f, y1 = c + Mathf.Sin(a0) * R * 0.12f;
                    float x2 = c + Mathf.Cos(a0) * rB, y2 = c + Mathf.Sin(a0) * rB;
                    a = Mathf.Max(a, SegmentAlpha(x, y, x1, y1, x2, y2, 1f) * 0.8f);
                }
                return a;
            };
        }

        /// <summary>v0.33.1：空间撕裂——纵向锯齿缝，边缘外辉、缝内透明（黑），两侧带向内收的折痕。</summary>
        private static Func<int, int, float> G_SpaceTear(int size)
        {
            float c = size * 0.5f;
            // 锯齿缝的 x 偏移（按 y 采样，越靠中越宽）
            float[] seam = new float[16];
            for (int i = 0; i < seam.Length; i++)
            {
                float u = (float)i / (seam.Length - 1);
                seam[i] = (i % 2 == 0 ? 1f : -1f) * (0.06f + 0.10f * u) * size * 0.5f;
            }
            return (x, y) =>
            {
                float dy = y - c;
                float u = Mathf.Clamp01((dy + c) / size);           // 0 底 → 1 顶
                int i0 = Mathf.Clamp(Mathf.FloorToInt(u * (seam.Length - 1)), 0, seam.Length - 1);
                float sx = c + seam[i0];
                float d = Mathf.Abs(x - sx);
                float width = Mathf.Lerp(size * 0.02f, size * 0.05f, Mathf.Sin(u * Mathf.PI));  // 中段最宽
                if (d < width) return 0f;                            // 缝内：完全透明（"虚空"）
                float a = 0f;
                if (d < width + 1.6f) a = 0.95f;                     // 紧贴缝口的高光
                else if (d < width + 4.5f) a = Mathf.Lerp(0.55f, 0.12f, (d - width - 1.6f) / 2.9f);
                // 两侧折痕：短横刺向缝里
                float fold = Mathf.Abs(Mathf.Repeat((dy + c) / (size * 0.09f), 1f) - 0.5f);
                if (fold < 0.08f && d > width + 1f && d < size * 0.42f)
                {
                    float k = 1f - (d - width) / (size * 0.42f);
                    a = Mathf.Max(a, 0.22f * k);
                }
                return a;
            };
        }


        /// <summary>v0.35.5: hexagon seal - outer hexagon + inner hexagon + 6 rune ticks + core dot.</summary>
        private static Func<int, int, float> G_HexSeal(int size)
        {
            float c = size * 0.5f;
            return (x, y) =>
            {
                float dx = x - c, dy = y - c;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                if (d > c * 0.98f) return 0f;
                float ang = Mathf.Atan2(dy, dx);
                // hexagon distance field: max over 6 normals
                float hex = 0f;
                for (int i = 0; i < 6; i++)
                {
                    float a = i * Mathf.PI / 3f;
                    float v = Mathf.Abs(dx * Mathf.Cos(a) + dy * Mathf.Sin(a));
                    if (v > hex) hex = v;
                }
                float a2 = 0f;
                // outer hexagon edge (thick)
                float edge = c * 0.82f;
                if (Mathf.Abs(hex - edge) < 1.6f) a2 = 0.95f;
                // inner hexagon (thin)
                if (Mathf.Abs(hex - edge * 0.62f) < 1.1f) a2 = Mathf.Max(a2, 0.55f);
                // 6 rune ticks between the two hexagons
                float seg = Mathf.PI * 2f / 6f;
                float k = (ang + Mathf.PI) / seg;
                float kf = k - Mathf.Floor(k);
                if (hex > edge * 0.66f && hex < edge * 0.78f && Mathf.Abs(kf - 0.5f) < 0.10f) a2 = Mathf.Max(a2, 0.85f);
                // core
                if (d < c * 0.10f) a2 = Mathf.Max(a2, 0.9f);
                else if (d < c * 0.16f) a2 = Mathf.Max(a2, 0.35f);
                return a2;
            };
        }

    }
}
