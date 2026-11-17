// ============================================================
// 地面纹路（v0.28.48：13 阶 13 种不同结构 + 14 元素纹路）
// 组成方式：由"环/多边形/星形/辐条/符文带/螺旋"六种motif组合，
// 每阶的组合与线数都不同，不是同一张图缩放。
// ============================================================

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    public static class ElementSigilFx
    {
        private const int Size = 160;
        private static readonly Dictionary<string, Sprite> _cache = new Dictionary<string, Sprite>();

        private static Sprite Get(string pKey)
        {
            if (string.IsNullOrEmpty(pKey)) return null;
            pKey = ElementFxArt.Normalize(pKey);
            Sprite sp;
            if (_cache.TryGetValue(pKey, out sp)) return sp;
            sp = Build(pKey);
            _cache[pKey] = sp;
            return sp;
        }

        // ---------- motif ----------
        private static float Ring(float d, float r, float w) { return Mathf.Clamp01(1f - Mathf.Abs(d - r) / w); }

        private static float Polygon(float ang, float d, float r, int sides, float rot, float w)
        {
            float seg = Mathf.PI * 2f / sides;
            float a = Mathf.Repeat(ang + rot, seg) - seg * 0.5f;
            float apothem = r * Mathf.Cos(seg * 0.5f);
            float dist = d * Mathf.Cos(a);           // 到边的投影距离
            return Mathf.Clamp01(1f - Mathf.Abs(dist - apothem) / w);
        }

        private static float Star(float ang, float d, float rOut, float rIn, int pts, float w)
        {
            float seg = Mathf.PI * 2f / pts;
            float k = Mathf.Repeat(ang, seg) / seg;
            float edge = Mathf.Lerp(rOut, rIn, Mathf.Abs(k - 0.5f) * 2f);
            return Mathf.Clamp01(1f - Mathf.Abs(d - edge) / w);
        }

        private static float Spokes(float ang, float d, int n, float rIn, float rOut, float w)
        {
            if (d < rIn || d > rOut) return 0f;
            float seg = Mathf.PI * 2f / n;
            float k = Mathf.Repeat(ang, seg) / seg;
            float lateral = Mathf.Abs(k - 0.5f) * seg * d;   // 到辐条中心线距离
            return Mathf.Clamp01(1f - lateral / w);
        }

        private static float RuneBand(float ang, float d, float rIn, float rOut, int cells, float w)
        {
            if (d < rIn || d > rOut) return 0f;
            float seg = Mathf.PI * 2f / cells;
            float k = Mathf.Repeat(ang, seg) / seg;
            float edge = Mathf.Min(k, 1f - k) * seg * d;
            if (edge < w) return 1f;                          // 格子竖边
            float radial = Mathf.Clamp01(1f - Mathf.Min(d - rIn, rOut - d) / w);
            return radial * 0.65f;                            // 带体淡线
        }

        private static float Spiral(float ang, float d, float turns, float w)
        {
            float want = Mathf.Repeat(d * turns * Mathf.PI * 2f, Mathf.PI * 2f);
            float diff = Mathf.Abs(Mathf.DeltaAngle(ang * Mathf.Rad2Deg, want * Mathf.Rad2Deg)) * Mathf.Deg2Rad;
            return Mathf.Clamp01(1f - diff / (w / Mathf.Max(0.1f, d)));
        }

        // ---------- 每阶组合 ----------
        private static float TierAlpha(int tier, float ang, float d)
        {
            float w = 0.016f;
            float a = 0f;
            switch (tier)
            {
                case 1:  // 单环 + 4 短辐
                    a = Mathf.Max(a, Ring(d, 0.52f, w));
                    a = Mathf.Max(a, Spokes(ang, d, 4, 0.30f, 0.52f, 1.6f));
                    break;
                case 2:  // 双环
                    a = Mathf.Max(a, Ring(d, 0.60f, w));
                    a = Mathf.Max(a, Ring(d, 0.38f, w) * 0.8f);
                    break;
                case 3:  // 三角 + 外环
                    a = Mathf.Max(a, Polygon(ang, d, 0.46f, 3, 0f, w));
                    a = Mathf.Max(a, Ring(d, 0.70f, w) * 0.9f);
                    break;
                case 4:  // 方形 + 内环
                    a = Mathf.Max(a, Polygon(ang, d, 0.48f, 4, Mathf.PI * 0.25f, w));
                    a = Mathf.Max(a, Ring(d, 0.28f, w) * 0.8f);
                    break;
                case 5:  // 五边 + 外环
                    a = Mathf.Max(a, Polygon(ang, d, 0.50f, 5, 0f, w));
                    a = Mathf.Max(a, Ring(d, 0.72f, w) * 0.9f);
                    break;
                case 6:  // 六边 + 6 辐
                    a = Mathf.Max(a, Polygon(ang, d, 0.52f, 6, 0f, w));
                    a = Mathf.Max(a, Spokes(ang, d, 6, 0.52f, 0.74f, 1.4f) * 0.85f);
                    break;
                case 7:  // 六芒星
                    a = Mathf.Max(a, Star(ang, d, 0.62f, 0.30f, 6, w));
                    a = Mathf.Max(a, Ring(d, 0.76f, w) * 0.8f);
                    break;
                case 8:  // 八边 + 8 辐 + 环
                    a = Mathf.Max(a, Polygon(ang, d, 0.44f, 8, 0f, w));
                    a = Mathf.Max(a, Spokes(ang, d, 8, 0.44f, 0.72f, 1.3f));
                    a = Mathf.Max(a, Ring(d, 0.78f, w) * 0.8f);
                    break;
                case 9:  // 八角星 + 环
                    a = Mathf.Max(a, Star(ang, d, 0.66f, 0.34f, 8, w));
                    a = Mathf.Max(a, Ring(d, 0.40f, w) * 0.75f);
                    break;
                case 10: // 12 辐轮 + 符文带
                    a = Mathf.Max(a, Spokes(ang, d, 12, 0.26f, 0.70f, 1.2f));
                    a = Mathf.Max(a, RuneBand(ang, d, 0.74f, 0.88f, 12, w));
                    break;
                case 11: // 16 辐 + 双环
                    a = Mathf.Max(a, Spokes(ang, d, 16, 0.30f, 0.70f, 1.1f));
                    a = Mathf.Max(a, Ring(d, 0.74f, w));
                    a = Mathf.Max(a, Ring(d, 0.46f, w) * 0.8f);
                    break;
                case 12: // 六芒 + 18 符文带 + 外环
                    a = Mathf.Max(a, Star(ang, d, 0.54f, 0.26f, 6, w));
                    a = Mathf.Max(a, RuneBand(ang, d, 0.66f, 0.80f, 18, w));
                    a = Mathf.Max(a, Ring(d, 0.88f, w) * 0.85f);
                    break;
                default: // 13：八芒 + 24 辐 + 三环 + 24 符文带
                    a = Mathf.Max(a, Star(ang, d, 0.50f, 0.22f, 8, w));
                    a = Mathf.Max(a, Spokes(ang, d, 24, 0.50f, 0.68f, 1.0f) * 0.9f);
                    a = Mathf.Max(a, RuneBand(ang, d, 0.70f, 0.84f, 24, w));
                    a = Mathf.Max(a, Ring(d, 0.90f, w));
                    a = Mathf.Max(a, Ring(d, 0.34f, w) * 0.7f);
                    break;
            }
            return Mathf.Clamp01(a);
        }

        // ---------- 元素纹路（保留原有 14 系识别） ----------
        private static float ElementAlpha(string id, float ang, float d)
        {
            float w = 0.016f;
            float a = 0f;
            switch (id)
            {
                case "fire":
                    for (int i = 0; i < 6; i++)
                    {
                        float da = Mathf.Abs(Mathf.DeltaAngle(ang * Mathf.Rad2Deg, (i * 60f + 11f))) * Mathf.Deg2Rad;
                        if (da < w * 3f && d < 0.92f) a = Mathf.Max(a, 1f - d * 0.4f);
                    }
                    return a;
                case "ice":
                    for (int i = 0; i < 6; i++)
                    {
                        float da = Mathf.Abs(Mathf.DeltaAngle(ang * Mathf.Rad2Deg, i * 60f)) * Mathf.Deg2Rad;
                        if (da < w * 2.4f && d < 0.9f) a = Mathf.Max(a, 0.9f);
                    }
                    return Mathf.Max(a, Ring(d, 0.72f, w) * 0.8f);
                case "thunder":
                    return Mathf.Max(Spokes(ang, d, 4, 0.15f, 0.86f, 2.2f), Ring(d, 0.8f, w) * 0.7f);
                case "wood":
                    return Mathf.Max(Spiral(ang, d, 3.2f, 0.10f) * 0.9f, Ring(d, 0.9f, w) * 0.6f);
                case "earth":
                    return Mathf.Max(Polygon(ang, d, 0.62f, 4, 0f, w * 1.4f) * 0.9f, Ring(d, 0.88f, w) * 0.7f);
                case "metal":
                    return Mathf.Max(Spokes(ang, d, 4, 0.2f, 0.82f, 1.8f), Ring(d, 0.6f, w) * 0.8f);
                case "water":
                    for (int i = 0; i < 3; i++) a = Mathf.Max(a, Ring(d, 0.35f + i * 0.24f + 0.03f * Mathf.Sin(ang * 6f), w * 1.6f) * (1f - i * 0.2f));
                    return a;
                case "wind":
                    for (int i = 0; i < 4; i++) a = Mathf.Max(a, Ring(d, 0.30f + i * 0.18f + 0.04f * Mathf.Sin(ang * 5f + i), w * 1.5f));
                    return a;
                case "light":
                    return Mathf.Max(Spokes(ang, d, 12, 0.25f, 0.92f, 1.2f), Ring(d, 0.25f, w) * 0.8f);
                case "dark":
                    return Mathf.Max(Star(ang, d, 0.55f, 0.30f, 3, w), Ring(d, 0.85f, w) * 0.6f);
                case "space":
                    return Mathf.Max(Mathf.Max(Ring(d, 0.9f, w), Ring(d, 0.62f, w * 0.9f)), Ring(d, 0.34f, w * 0.8f));
                case "spirit":
                    return Spiral(ang, d, 2.6f, 0.10f);
                case "blood":
                    for (int i = 0; i < 5; i++)
                    {
                        float da = Mathf.Abs(Mathf.DeltaAngle(ang * Mathf.Rad2Deg, i * 72f + 18f)) * Mathf.Deg2Rad;
                        if (da < w * 2.2f && d < 0.78f) a = Mathf.Max(a, 1f - d * 0.5f);
                    }
                    return a;
                case "machine":
                    return Mathf.Max(RuneBand(ang, d, 0.78f, 0.90f, 16, w), Ring(d, 0.66f, w) * 0.8f);
                default:
                    return Ring(d, 0.85f, w * 1.5f) * 0.7f;
            }
        }

        /// <summary>v0.28.72：新增场域 motif —— 双环符文带 / 眼形 / 六方网格</summary>
        // ============================================================
        // v0.40.0：按超能"大类"决定法阵基础样式，复杂度随阶位叠加
        //   键格式：cat:<大类>|<阶>  例：cat:召唤系|9
        //   大类来自 PrototypeSkillTable.Categories / PrototypeDef.Category
        //   （元素系/自然系/精神系/时空系/光明系/黑暗系/生命系/死亡系/强化系/星辰系/血族系/神话系
        //     + 数据里另有的 召唤系/机械系/命运系/兽化系）
        // ============================================================
        private static float CategoryAlpha(string category, int tier, float ang, float d)
        {
            float w = 0.016f;
            int t = Mathf.Clamp(tier, 1, 13);
            float a = 0f;
            float px = d * Mathf.Cos(ang), py = d * Mathf.Sin(ang);

            // 通用外环：阶位越高环越多（复杂度随境界提升）
            a = Mathf.Max(a, Ring(d, 0.86f, w) * (0.55f + 0.03f * t));
            if (t >= 6) a = Mathf.Max(a, Ring(d, 0.62f, w) * 0.80f);
            if (t >= 9) a = Mathf.Max(a, Ring(d, 0.38f, w) * 0.70f);
            if (t >= 12) a = Mathf.Max(a, RuneBand(ang, d, 0.88f, 0.96f, 12, w) * 0.75f);

            switch (category)
            {
                case "元素系":
                    // 基础符文法阵：六边 + 辐条
                    a = Mathf.Max(a, Polygon(ang, d, 0.62f, 6, 0f, w));
                    a = Mathf.Max(a, Spokes(ang, d, 6 + t, 0.62f, 0.84f, 1.4f) * 0.75f);
                    break;

                case "召唤系":
                    // 召唤符文：五芒星 + 内六边
                    a = Mathf.Max(a, Star(ang, d, 0.74f, 0.42f, 5, w));
                    a = Mathf.Max(a, Polygon(ang, d, 0.30f, 6, Mathf.PI / 6f, w) * 0.80f);
                    break;

                case "血族系":
                    // 血色符文：倒三角 + 六滴血
                    a = Mathf.Max(a, Polygon(ang, d, 0.58f, 3, Mathf.PI, w));
                    for (int i = 0; i < 6; i++)
                    {
                        float aa = i * Mathf.PI * 2f / 6f + 0.3f;
                        float dd = Mathf.Sqrt((px - Mathf.Cos(aa) * 0.72f) * (px - Mathf.Cos(aa) * 0.72f)
                                            + (py - Mathf.Sin(aa) * 0.72f) * (py - Mathf.Sin(aa) * 0.72f));
                        a = Mathf.Max(a, Mathf.Clamp01(1f - dd / 0.05f));
                    }
                    break;

                case "机械系":
                    // 机械符文：齿轮（密齿 + 内圆 + 十字轴）
                    a = Mathf.Max(a, Ring(d, 0.64f, w));
                    a = Mathf.Max(a, Spokes(ang, d, 16 + t, 0.64f, 0.80f, 2.2f) * 0.90f);
                    a = Mathf.Max(a, Ring(d, 0.34f, w) * 0.80f);
                    a = Mathf.Max(a, Spokes(ang, d, 4, 0.10f, 0.34f, 1.6f) * 0.70f);
                    break;

                case "命运系":
                    // 星象盘：八芒星 + 星座连线
                    a = Mathf.Max(a, Star(ang, d, 0.68f, 0.46f, 8, w));
                    a = Mathf.Max(a, Spokes(ang, d, 5, 0.68f, 0.86f, 1.2f) * 0.60f);
                    break;

                case "星辰系":
                    // 星辰：六芒星 + 双层轨道
                    a = Mathf.Max(a, Star(ang, d, 0.70f, 0.34f, 6, w));
                    a = Mathf.Max(a, Ring(d, 0.46f, w) * 0.70f);
                    break;

                case "光明系":
                    // 光：放射光芒 + 光晕
                    a = Mathf.Max(a, Spokes(ang, d, 12, 0.30f, 0.84f, 1.6f));
                    a = Mathf.Max(a, Ring(d, 0.30f, w) * 0.85f);
                    break;

                case "黑暗系":
                    // 暗：螺旋 + 波浪环
                    a = Mathf.Max(a, Spiral(ang, d, 2.0f, 0.05f) * 0.85f);
                    a = Mathf.Max(a, Ring(d - 0.02f * Mathf.Sin(ang * 9f), 0.74f, w) * 0.80f);
                    break;

                case "死亡系":
                    // 死亡：倒三角 + 三点
                    a = Mathf.Max(a, Polygon(ang, d, 0.62f, 3, -Mathf.PI / 2f, w));
                    for (int i = 0; i < 3; i++)
                    {
                        float aa = i * Mathf.PI * 2f / 3f - Mathf.PI / 2f;
                        float dd = Mathf.Sqrt((px - Mathf.Cos(aa) * 0.30f) * (px - Mathf.Cos(aa) * 0.30f)
                                            + (py - Mathf.Sin(aa) * 0.30f) * (py - Mathf.Sin(aa) * 0.30f));
                        a = Mathf.Max(a, Mathf.Clamp01(1f - dd / 0.045f));
                    }
                    break;

                case "生命系":
                    // 生命：花瓣状波浪环 + 内环
                    for (int i = 0; i < 6; i++)
                    {
                        float aa = i * Mathf.PI * 2f / 6f;
                        float dd = Mathf.Sqrt((px - Mathf.Cos(aa) * 0.56f) * (px - Mathf.Cos(aa) * 0.56f)
                                            + (py - Mathf.Sin(aa) * 0.56f) * (py - Mathf.Sin(aa) * 0.56f));
                        a = Mathf.Max(a, Mathf.Clamp01(1f - dd / 0.12f) * 0.60f);
                    }
                    a = Mathf.Max(a, Ring(d, 0.30f, w) * 0.80f);
                    break;

                case "精神系":
                    // 精神：同心环 + 眼形
                    a = Mathf.Max(a, Ring(d, 0.50f, w) * 0.85f);
                    a = Mathf.Max(a, Star(ang, d, 0.34f, 0.20f, 4, w) * 0.80f);
                    break;

                case "时空系":
                    // 时空：12 刻度 + 内螺旋
                    a = Mathf.Max(a, Spokes(ang, d, 12, 0.62f, 0.86f, 1.3f));
                    a = Mathf.Max(a, Spiral(ang, d, 1.4f, 0.06f) * 0.70f);
                    break;

                case "强化系":
                    // 强化：粗六边 + 四向楔
                    a = Mathf.Max(a, Polygon(ang, d, 0.58f, 6, 0f, w * 1.6f));
                    a = Mathf.Max(a, Spokes(ang, d, 4, 0.20f, 0.58f, 3.0f) * 0.75f);
                    break;

                case "自然系":
                    // 自然：藤蔓波浪环 + 三点叶
                    a = Mathf.Max(a, Ring(d - 0.025f * Mathf.Sin(ang * 6f), 0.64f, w));
                    a = Mathf.Max(a, Polygon(ang, d, 0.32f, 5, 0f, w * 0.9f) * 0.70f);
                    break;

                case "神话系":
                    // 神话：符文带 + 六芒星
                    a = Mathf.Max(a, RuneBand(ang, d, 0.70f, 0.82f, 10, w));
                    a = Mathf.Max(a, Star(ang, d, 0.52f, 0.28f, 6, w) * 0.85f);
                    break;

                case "兽化系":
                    // 兽化：三道爪弧（粗短辐条）
                    a = Mathf.Max(a, Spokes(ang, d, 3, 0.30f, 0.80f, 4.5f) * 0.80f);
                    a = Mathf.Max(a, Ring(d, 0.30f, w) * 0.70f);
                    break;

                default:
                    // 未登记大类：退回元素系基础符文
                    a = Mathf.Max(a, Polygon(ang, d, 0.60f, 6, 0f, w));
                    a = Mathf.Max(a, Spokes(ang, d, 6 + t, 0.60f, 0.82f, 1.4f) * 0.70f);
                    break;
            }
            return Mathf.Clamp01(a);
        }

        private static float DomeMotif(string key, float ang, float d)
        {
            float w = 0.016f;
            switch (key)
            {
                case "m1":   // 双环符文带
                    {
                        float a = Mathf.Max(Ring(d, 0.55f, w), Ring(d, 0.86f, w));
                        a = Mathf.Max(a, RuneBand(ang, d, 0.60f, 0.82f, 20, w));
                        a = Mathf.Max(a, Spokes(ang, d, 10, 0.86f, 0.96f, 1.4f) * 0.8f);
                        return a;
                    }
                case "m2":   // 眼形（上下弧 + 中央瞳孔）
                    {
                        float lensTop = Mathf.Clamp01(1f - Mathf.Abs(d * Mathf.Abs(Mathf.Sin(ang)) * 0.9f - 0.55f) / 0.09f);
                        float lensBot = Mathf.Clamp01(1f - Mathf.Abs(d * Mathf.Abs(Mathf.Cos(ang)) * 0.9f - 0.55f) / 0.09f);
                        float pupil = Mathf.Clamp01(1f - Mathf.Abs(d - 0.22f) / 0.07f);
                        return Mathf.Max(Mathf.Max(lensTop, lensBot), pupil);
                    }
                case "m3":   // 六方网格
                    {
                        float cell = 0.22f;
                        float gx = (d * Mathf.Cos(ang)) / cell, gy = (d * Mathf.Sin(ang)) / cell;
                        float hx = Mathf.Abs(Mathf.Repeat(gx, 1f) - 0.5f);
                        float hy = Mathf.Abs(Mathf.Repeat(gy, 1f) - 0.5f);
                        return Mathf.Max(Mathf.Clamp01(1f - hx / 0.12f), Mathf.Clamp01(1f - hy / 0.12f)) * Mathf.Clamp01(1f - d * 0.35f);
                    }
                case "m4":   // 三层环 + 双符文带（12 阶以上主用）
                    {
                        float a = Mathf.Max(Ring(d, 0.30f, w), Mathf.Max(Ring(d, 0.58f, w), Ring(d, 0.88f, w)));
                        a = Mathf.Max(a, RuneBand(ang, d, 0.62f, 0.72f, 24, w) * 0.9f);
                        a = Mathf.Max(a, RuneBand(ang, d, 0.78f, 0.84f, 36, w) * 0.8f);
                        return a;
                    }
                case "m5":   // 方位罗盘（八向刻线 + 指北菱）
                    {
                        float a = Mathf.Max(Ring(d, 0.80f, w), Spokes(ang, d, 8, 0.58f, 0.86f, 1.6f));
                        a = Mathf.Max(a, Star(ang, d, 0.34f, 0.16f, 4, w));
                        return a;
                    }
                case "m6":   // 六芒网格 + 外环
                    {
                        float a = Mathf.Max(Star(ang, d, 0.62f, 0.32f, 6, w), Ring(d, 0.86f, w));
                        float gx = (d * Mathf.Cos(ang)) / 0.18f, gy = (d * Mathf.Sin(ang)) / 0.18f;
                        a = Mathf.Max(a, Mathf.Clamp01(1f - Mathf.Abs(Mathf.Repeat(gx, 1f) - 0.5f) / 0.1f) * 0.35f);
                        a = Mathf.Max(a, Mathf.Clamp01(1f - Mathf.Abs(Mathf.Repeat(gy, 1f) - 0.5f) / 0.1f) * 0.35f);
                        return a;
                    }
                case "m7":   // 缠枝螺旋（木/灵）
                    {
                        float a = Spiral(ang, d, 3.4f, 0.09f);
                        a = Mathf.Max(a, Ring(d, 0.90f, w) * 0.8f);
                        a = Mathf.Max(a, Spokes(ang, d, 6, 0.1f, 0.3f, 1.4f) * 0.6f);
                        return a;
                    }
                case "m8":   // 齿轮阵（机械/星辰）
                    {
                        float a = Mathf.Max(Ring(d, 0.72f, w), Ring(d, 0.40f, w) * 0.9f);
                        a = Mathf.Max(a, Spokes(ang, d, 18, 0.72f, 0.84f, 1.8f));
                        a = Mathf.Max(a, RuneBand(ang, d, 0.20f, 0.34f, 10, w) * 0.7f);
                        return a;
                    }
                case "m10":  // hex crystal lattice + double outer ring
                    {
                        float a = Mathf.Max(Ring(d, 0.92f, w), Ring(d, 0.86f, w) * 0.7f);
                        float gx = (d * Mathf.Cos(ang)) / 0.16f, gy = (d * Mathf.Sin(ang)) / 0.16f;
                        float cell = Mathf.Min(Mathf.Abs(Mathf.Repeat(gx, 1f) - 0.5f), Mathf.Abs(Mathf.Repeat(gy, 1f) - 0.5f));
                        a = Mathf.Max(a, Mathf.Clamp01(1f - cell / 0.10f) * 0.42f);
                        a = Mathf.Max(a, Spokes(ang, d, 12, 0.78f, 0.86f, 1.2f) * 0.8f);
                        return a;
                    }
                case "m11":  // triple concentric rings + 24-segment rune band
                    {
                        float a = Mathf.Max(Ring(d, 0.90f, w), Mathf.Max(Ring(d, 0.66f, w) * 0.9f, Ring(d, 0.42f, w) * 0.8f));
                        a = Mathf.Max(a, RuneBand(ang, d, 0.70f, 0.88f, 24, w) * 0.85f);
                        return a;
                    }
                case "m12":  // star orbit + 4 axis ticks + 8-point star
                    {
                        float a = Mathf.Max(Ring(d, 0.88f, w), Ring(d, 0.30f, w) * 0.9f);
                        a = Mathf.Max(a, Spokes(ang, d, 4, 0.30f, 0.88f, 2.2f) * 0.75f);
                        a = Mathf.Max(a, Star(ang, d, 0.55f, 0.22f, 8, w) * 0.85f);
                        return a;
                    }
                case "m13":  // overgod seal: two interlocked triangles + 24-tooth ring + core
                    {
                        float a = Mathf.Max(Ring(d, 0.94f, w), Ring(d, 0.58f, w) * 0.8f);
                        a = Mathf.Max(a, Star(ang, d, 0.70f, 0.30f, 3, w));
                        a = Mathf.Max(a, Star(ang + Mathf.PI / 3f, d, 0.70f, 0.30f, 3, w) * 0.9f);
                        a = Mathf.Max(a, Spokes(ang, d, 24, 0.86f, 0.94f, 1.4f) * 0.85f);
                        a = Mathf.Max(a, Mathf.Clamp01(1f - d / 0.10f));
                        return a;
                    }
                case "m9":   // 星轨环
                    {
                        float a = Mathf.Max(Ring(d, 0.86f, w), Ring(d, 0.52f, w) * 0.85f);
                        a = Mathf.Max(a, Spokes(ang, d, 4, 0.52f, 0.86f, 2.0f) * 0.8f);
                        a = Mathf.Max(a, Ring(d, 0.14f, w) * 0.9f);
                        return a;
                    }                default:
                    return TierAlpha(6, ang, d);
            }
        }
        private static Sprite Build(string pKey)
        {
            bool domeKey = pKey.Length >= 2 && pKey[0] == 'm' && char.IsDigit(pKey[1]);
            bool tierKey = pKey.Length > 1 && pKey[0] == 't' && char.IsDigit(pKey[1]);
            // v0.40.0：cat:<大类>|<阶>
            string catName = null;
            int catTier = 6;
            if (pKey.StartsWith("cat:", StringComparison.Ordinal))
            {
                int bar = pKey.IndexOf('|');
                if (bar > 4)
                {
                    catName = pKey.Substring(4, bar - 4);
                    int.TryParse(pKey.Substring(bar + 1), out catTier);
                }
            }
            bool catKey = catName != null;
            int tier = 1;
            if (tierKey) int.TryParse(pKey.Substring(1), out tier);

            var tex = new Texture2D(Size, Size, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave
            };
            var px = new Color32[Size * Size];
            float c = (Size - 1) * 0.5f, R = c * 0.96f;
            for (int y = 0; y < Size; y++)
            {
                for (int x = 0; x < Size; x++)
                {
                    float dx = x - c, dy = y - c;
                    float d = Mathf.Sqrt(dx * dx + dy * dy) / R;
                    float ang = Mathf.Atan2(dy, dx);
                    float al = d > 1f ? 0f
                        : (catKey ? CategoryAlpha(catName, catTier, ang, d)
                        : (domeKey ? DomeMotif(pKey, ang, d)
                        : (tierKey ? TierAlpha(tier, ang, d) : ElementAlpha(pKey, ang, d))));
                    px[y * Size + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(Mathf.Clamp01(al) * 255f));
                }
            }
            tex.SetPixels32(px);
            tex.Apply(false, false);
            return Sprite.Create(tex, new Rect(0, 0, Size, Size), new Vector2(0.5f, 0.5f), 100f, 0, SpriteMeshType.FullRect);
        }

        /// <summary>图元键：优先超能大类（cat:大类|阶），其次元素，最后按阶位</summary>
        private static string KeyOf(string pElement, string pCategory, int pTier)
        {
            int t = Mathf.Clamp(pTier, 1, 13);
            if (!string.IsNullOrEmpty(pCategory)) return "cat:" + pCategory + "|" + t;
            return !string.IsNullOrEmpty(pElement) ? pElement : ("t" + t);
        }

        /// <summary>v0.28.69：**场域法阵**——大小由调用方给（跟随领域半径），不再固定。
        /// v0.40.0：基础样式改由超能大类（pCategory）决定，复杂度仍随阶位；
        /// 未传大类时退回原「原素优先、其次阶位」逻辑。</summary>
        public static void ShowDomain(Vector2 pPos, string pElement, Color pColor, int pTier, float pRadius, float pLife = 1.4f, string pCategory = null)
        {
            try
            {
                if (!CombatFxCore.OnScreen(pPos, pRadius + 1f)) return;
                if (pTier < 6) return;   // v0.28.72：场域 6 阶才开，低阶没有场域
                // 场域图案：6/9/12 阶用新增 motif（双环符文带 / 眼形 / 六方网格），其余按原素
                string domeKey = null;
                // v0.29.6：场域图案按阶位轮换（m3~m8）
                if (pTier >= 13) domeKey = "m13";
                else if (pTier == 12) domeKey = "m12";
                else if (pTier == 11) domeKey = "m11";
                else if (pTier == 10) domeKey = "m10";
                else if (pTier >= 9) domeKey = "m5";
                else if (pTier >= 6) domeKey = "m3";

                string key;
                if (!string.IsNullOrEmpty(pCategory))
                {
                    key = KeyOf(pElement, pCategory, pTier);                 // v0.40.0：大类优先
                }
                else
                {
                    key = pTier >= 9 && domeKey != null ? domeKey
                        : (!string.IsNullOrEmpty(pElement) ? pElement : (domeKey ?? ("t" + Mathf.Clamp(pTier, 1, 13))));
                }

                Sprite sp = Get(key);
                if (sp == null) return;
                float diameter = Mathf.Clamp(pRadius * 2f, 2.5f, 40f);   // 与领域半径同尺度
                var p = FxEase.SpawnFadeIn(sp, pPos, 1f / Size, pLife, FxLayer.Ground, 8,
                    new Color(pColor.r, pColor.g, pColor.b, 0.5f), diameter * 0.85f, diameter);
                if (p != null) p.Spin = 3f + pTier * 0.8f;
                // v0.39.28：原素碎屑层——纹章之上再铺一层元素微粒（随领域寿命淡出）
                CombatElementFx.DomainAddon(pPos, pColor, pElement, pRadius, pLife);

                Code.Core.DSDebug.Verbose($"[法阵] 场景=领域 大类={pCategory ?? "无"} 元素={pElement ?? "无"} 阶={pTier} 半径={pRadius:F1} key={key}");
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }
        /// <summary>v0.39.39：取场域纹路 sprite——元素优先（异能小类 → 14 系），
        /// 没有元素才按阶位。走 _cache，调用多少次都只生成一次纹理。</summary>
        public static Sprite GetSprite(string pElement, int pTier)
        {
            try
            {
                string key = !string.IsNullOrEmpty(pElement) ? pElement : ("t" + Mathf.Clamp(pTier, 1, 13));
                return Get(key);
            }
            catch (System.Exception) { return null; }
        }

        /// <summary>在地面淡入纹路；v0.40.0：传了 pCategory 就用大类样式，否则按元素/阶位</summary>
        public static void Show(Vector2 pPos, string pElement, Color pColor, int pTier, float pLife = 0.9f, string pCategory = null)
        {
            try
            {
                if (!CombatFxCore.OnScreen(pPos, 0.8f)) return;
                string key = KeyOf(pElement, pCategory, pTier);
                Sprite sp = Get(key);
                if (sp == null) return;
                int t = Mathf.Clamp(pTier, 1, 13);
                float scale = 1.0f + t * 0.05f;   // v0.28.57：收小，最多约 1.65 格
                var p = FxEase.SpawnFadeIn(sp, pPos, 1f / Size, pLife, FxLayer.Ground, 8,
                    new Color(pColor.r, pColor.g, pColor.b, 0.55f), scale * 0.92f, scale);
                if (p != null) p.Spin = 4f + t;

                Code.Core.DSDebug.Verbose($"[法阵] 场景=地面纹路 大类={pCategory ?? "无"} 元素={pElement ?? "无"} 阶={pTier} key={key}");
            }
            catch (System.Exception e) { Code.Core.DSDebug.Verbose("[异常] " + e.Message); }
        }
    }
}
