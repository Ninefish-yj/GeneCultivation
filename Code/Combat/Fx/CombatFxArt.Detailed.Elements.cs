// ============================================================
// 文件: CombatFxArt.Detailed.Elements.cs
// 归属: CombatFxArt（程序化战斗图元工厂）
// 职责: 160px 精细元素图元（设计基准 128）：火焰漩涡/冰莲/雷暴云/水龙卷/风旋/岩刺群/
//       金莲/世界树/圣光轮/深渊裂隙/空间扭曲/魂灯
// 说明: 每个图元均为多层构造（主体填充 + 内部纹样 + 边缘高光 + 微粒/碎屑），
//       只输出 alpha，颜色一律由粒子 Grad 控制。
// ============================================================
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    internal static partial class CombatFxArt
    {
        /// <summary>火焰漩涡：三条对数螺旋焰臂 + 内焰核 + 边缘侵蚀 + 余烬。</summary>
        private static Sprite MakeDetailedFireVortex(int w, int h)
        {
            return MakeDetailed(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                if (r > 1f) return 0f;
                float a = 0f;
                for (int i = 0; i < 3; i++)
                {
                    float phase = ang * 3f + i * (Mathf.PI * 2f / 3f) + Mathf.Log(Mathf.Max(r, 0.10f)) * 2.6f;
                    float k = Mathf.Repeat(phase / (Mathf.PI * 2f), 1f);
                    float lane = Mathf.Min(k, 1f - k);                     // 0 = 臂中心线
                    float halfW = 0.10f + 0.15f * (1f - r);
                    float arm = Mathf.Clamp01(1f - lane / halfW);
                    // 沿臂的焰舌起伏
                    arm *= 0.70f + 0.30f * Mathf.Sin(ang * 9f + r * 14f + i);
                    // 外缘噪声侵蚀
                    float n = Fbm(dx * 6f + i * 1.7f, dy * 6f - i * 1.3f, 4);
                    arm *= Mathf.Clamp01(1f - Mathf.SmoothStep(0.78f, 1f, r) * (1.20f - n));
                    a = Mathf.Max(a, arm * (1f - 0.40f * r));
                }
                // 内焰核
                a = Mathf.Max(a, Mathf.Clamp01(1f - r / 0.22f) * 0.95f);
                // 余烬微粒
                float emb = Fbm(dx * 16f + 3.1f, dy * 16f + 7.7f, 2);
                if (r > 0.25f && emb > 0.66f)
                    a = Mathf.Max(a, (emb - 0.66f) * 3.0f * (1f - r) * 0.9f);
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>冰莲：外 8 瓣 + 内 8 瓣（旋转 22.5°）+ 六棱花心 + 冰裂纹。</summary>
        private static Sprite MakeDetailedIceLotus(int w, int h)
        {
            return MakeDetailed(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float a = 0f;
                // 双层八瓣：宽瓣中部鼓起、瓣尖收锋（莲花轮廓）
                for (int layer = 0; layer < 2; layer++)
                {
                    float rot = layer == 0 ? 0f : Mathf.PI / 8f;
                    float r0 = layer == 0 ? 0.17f : 0.07f;
                    float r1 = layer == 0 ? 0.94f : 0.58f;
                    float half = layer == 0 ? 0.34f : 0.30f;
                    float peak = layer == 0 ? 0.95f : 0.75f;
                    if (r < r0 || r > r1) continue;
                    float stp = Mathf.PI * 2f / 8f;
                    float kk = Mathf.Repeat(ang - rot, stp);
                    float da = Mathf.Abs(kk - stp * 0.5f);
                    float t = (r - r0) / (r1 - r0);
                    float hw = half * Mathf.Pow(Mathf.Sin(Mathf.PI * Mathf.Clamp01(0.10f + t * 0.90f)), 0.40f) + 0.006f;
                    float across = Mathf.Clamp01(1f - da / hw);
                    float facet = 0.70f + 0.30f * Mathf.Cos(Mathf.Min(1f, da / hw) * Mathf.PI);
                    a = Mathf.Max(a, across * facet * peak);
                }
                // 六棱花心
                float coreR = 0.15f * (0.82f + 0.18f * Mathf.Abs(Mathf.Cos(ang * 3f)));
                if (r < coreR) a = Mathf.Max(a, 0.95f);
                // 内圈细环
                a = Mathf.Max(a, DBand(r, 0.245f, 0.012f) * 0.80f);
                // 花瓣脊柱裂纹
                for (int i = 0; i < 8; i++)
                {
                    float da = Mathf.Abs(AngDelta(ang, (i + 0.5f) * Mathf.PI / 4f));
                    if (r > 0.20f && r < 0.60f && da < 0.05f)
                        a = Mathf.Max(a, (1f - da / 0.05f) * 0.32f);
                }
                // 冰屑
                float dust = Fbm(dx * 20f + 9f, dy * 20f - 4f, 2);
                if (dust > 0.74f && r > 0.55f && r < 1f)
                    a = Mathf.Max(a, (dust - 0.74f) * 2.4f * (1f - r));
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>雷暴云：五团并集云体 + 内部涡卷 + 三道落地闪电 + 斜雨丝。</summary>
        private static Sprite MakeDetailedStormCloud(int w, int h)
        {
            float[] ccx = { 0.22f, 0.36f, 0.51f, 0.66f, 0.80f };
            float[] ccy = { 0.65f, 0.74f, 0.78f, 0.73f, 0.64f };
            float[] ccr = { 0.145f, 0.19f, 0.21f, 0.18f, 0.14f };
            float[] boltX = { 0.29f, 0.51f, 0.70f };
            return MakeDetailed(w, h, (x, y) =>
            {
                float u = (x + 0.5f) / w, v = (y + 0.5f) / h;
                float cloud = 0f;
                for (int i = 0; i < 5; i++)
                {
                    float ddx = (u - ccx[i]) / ccr[i];
                    float ddy = (v - ccy[i]) / ccr[i];
                    float dd = Mathf.Sqrt(ddx * ddx + ddy * ddy);
                    cloud = Mathf.Max(cloud, Mathf.Clamp01((1f - dd) / 0.22f));
                }
                float n = Fbm(u * 9f, v * 9f, 4);
                cloud *= Mathf.Clamp01(0.52f + 0.80f * n);
                // 云顶亮、云底压暗
                float a = cloud * (0.52f + 0.36f * Mathf.Clamp01((v - 0.42f) / 0.38f));
                // 内部涡卷暗纹
                if (cloud > 0.20f)
                    a *= 0.74f + 0.26f * Mathf.Abs(Mathf.Sin(u * 26f + v * 14f + n * 6f));
                // 三道落地闪电（云底向下）
                for (int i = 0; i < 3; i++)
                {
                    float bx = boltX[i];
                    float p0x = bx * w, p0y = 0.58f * h;
                    float p1x = (bx + (i - 1) * 0.045f) * w, p1y = 0.44f * h;
                    float p2x = (bx + (i - 1) * 0.015f) * w, p2y = 0.31f * h;
                    float p3x = (bx + (i - 1) * 0.040f) * w, p3y = 0.15f * h;
                    float d = Mathf.Min(
                        SegDist(x, y, p0x, p0y, p1x, p1y),
                        Mathf.Min(
                            SegDist(x, y, p1x, p1y, p2x, p2y),
                            SegDist(x, y, p2x, p2y, p3x, p3y)));
                    float fade = Mathf.Clamp01((0.58f - v) / 0.10f);
                    a = Mathf.Max(a, Mathf.Clamp01(1f - d / 2.2f) * (0.65f + 0.35f * fade));
                    a = Mathf.Max(a, Mathf.Clamp01(1f - d / 6.0f) * 0.24f);
                }
                // 斜雨丝（云下短划线）
                if (v < 0.44f)
                {
                    float lane = Mathf.Repeat(u * 13f + v * 3.4f, 1f);
                    float gate = Mathf.Repeat(v * 9f + Mathf.Floor(u * 13f + v * 3.4f) * 0.37f, 1f);
                    if (lane < 0.055f && gate < 0.55f)
                        a = Mathf.Max(a, 0.45f * (1f - v / 0.44f));
                }
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>水龙卷：上细下粗的旋转水柱 + 拧绞水带 + 底部水花环 + 水珠。</summary>
        private static Sprite MakeDetailedWaterSpout(int w, int h)
        {
            return MakeDetailed(w, h, (x, y) =>
            {
                float u = (x + 0.5f) / w, v = (y + 0.5f) / h;
                float cx = 0.50f + 0.030f * Mathf.Sin(v * 7.5f + 0.6f);
                float hw = 0.050f + 0.33f * Mathf.Pow(Mathf.Clamp01(v), 1.45f);
                float nd = (u - cx) / hw;
                float a = 0f;
                if (Mathf.Abs(nd) < 1.05f)
                {
                    float fill = Mathf.Clamp01((1f - Mathf.Abs(nd)) / 0.18f);
                    float twist = 0.55f + 0.45f * Mathf.Cos(nd * 4.2f + v * 11f);
                    float streak = 0.78f + 0.22f * Mathf.Sin(u * 60f + v * 4f);
                    a = fill * twist * streak * (0.55f + 0.35f * (1f - v));
                    // 左右边缘高光
                    a = Mathf.Max(a, DBand(Mathf.Abs(nd), 0.84f, 0.09f) * fill * 0.9f);
                }
                // 底部水花环
                float bx = (u - 0.5f) / 0.46f;
                float by = (v - 0.05f) / 0.085f;
                float br = Mathf.Sqrt(bx * bx + by * by);
                a = Mathf.Max(a, Mathf.Clamp01(1f - Mathf.Abs(br - 0.85f) / 0.18f) * 0.70f);
                // 水珠
                float hsh = Fbm(u * 18f + 2f, v * 18f - 3f, 2);
                if (hsh > 0.72f && v < 0.92f) a = Mathf.Max(a, (hsh - 0.72f) * 2.4f);
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>风旋：四条螺旋弧带（带端头卷） + 外层风晕 + 细流线。</summary>
        private static Sprite MakeDetailedWindCyclone(int w, int h)
        {
            return MakeDetailed(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                if (r > 1f) return 0f;
                float a = 0f;
                for (int i = 0; i < 4; i++)
                {
                    float rr = 0.28f + i * 0.19f;
                    float st = 0.45f + i * 1.55f;
                    float span = 4.6f - i * 0.55f;
                    float rel = Mathf.Repeat(ang - st + Mathf.PI, Mathf.PI * 2f) - Mathf.PI;
                    if (Mathf.Abs(rel) > span * 0.5f) continue;
                    float fade = Mathf.Clamp01((span * 0.5f - Mathf.Abs(rel)) / 0.55f);
                    float rr2 = rr + 0.05f * rel / Mathf.Max(1e-3f, span);
                    float thin = 0.010f + 0.006f * fade;
                    a = Mathf.Max(a, DBand(r, rr2, thin) * fade * (0.95f - i * 0.05f));
                    a = Mathf.Max(a, DBand(r, rr2, 0.045f) * fade * 0.22f);
                    // 弧端卷头
                    float eAng = st + span * 0.5f;
                    float ex = Mathf.Cos(eAng) * rr;
                    float ey = Mathf.Sin(eAng) * rr;
                    float ed = Mathf.Sqrt((dx - ex) * (dx - ex) + (dy - ey) * (dy - ey));
                    a = Mathf.Max(a, Mathf.Clamp01(1f - ed / 0.035f) * 0.85f);
                }
                // 两条外圈细流线
                a = Mathf.Max(a, DBand(r, 0.94f, 0.006f) * 0.30f);
                a = Mathf.Max(a, DBand(r, 0.10f, 0.012f) * 0.55f);
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>岩刺群：六根高低错落的棱锥岩刺（分面明暗 + 岩缝 + 地面碎石）。</summary>
        private static Sprite MakeDetailedRockSpikes(int w, int h)
        {
            float[] sx = { 0.15f, 0.29f, 0.43f, 0.57f, 0.70f, 0.84f };
            float[] sh = { 0.32f, 0.50f, 0.66f, 0.44f, 0.56f, 0.28f };
            float[] sw = { 0.085f, 0.105f, 0.135f, 0.095f, 0.115f, 0.075f };
            float[] tilt = { -0.02f, 0.012f, -0.015f, 0.02f, -0.01f, 0.015f };
            return MakeDetailed(w, h, (x, y) =>
            {
                float u = (x + 0.5f) / w, v = (y + 0.5f) / h;
                float a = 0f;
                const float baseY = 0.17f;
                // 地面土丘
                if (v < baseY)
                {
                    float mound = Mathf.Clamp01(1f - Mathf.Abs(u - 0.5f) / 0.52f)
                                * Mathf.Clamp01(v / baseY);
                    a = Mathf.Max(a, mound * 0.30f);
                }
                for (int i = 0; i < 6; i++)
                {
                    float t = (v - baseY) / Mathf.Max(1e-3f, sh[i]);
                    if (t <= 0f || t >= 1f) continue;
                    float cxs = sx[i] + tilt[i] * t;
                    float halfW = sw[i] * (1f - t);
                    float off = u - cxs;
                    if (Mathf.Abs(off) > halfW) continue;
                    float body = Mathf.Clamp01((halfW - Mathf.Abs(off)) / (halfW * 0.45f + 0.004f));
                    // 左右分面（硬棱）
                    float facet = off < 0f ? 1.0f : 0.58f;
                    // 岩缝
                    float crack = Fbm(u * 22f + i * 3.3f, v * 18f + i, 3);
                    if (crack < 0.36f) body *= 0.45f;
                    // 棱线高光
                    float edge = DBand(Mathf.Abs(off), halfW * 0.92f, 0.010f);
                    a = Mathf.Max(a, body * facet * 0.82f + edge * 0.85f);
                }
                // 地面碎石
                float rub = Fbm(u * 26f + 5f, v * 26f + 1f, 2);
                if (rub > 0.72f && v < 0.30f) a = Mathf.Max(a, (rub - 0.72f) * 2.2f);
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>金莲：六片剑形金属瓣（硬分面 + 刃缘高光） + 护环 + 六棱宝心 + 铆钉。</summary>
        private static Sprite MakeDetailedMetalLotus(int w, int h)
        {
            return MakeDetailed(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float step = Mathf.PI * 2f / 6f;
                float rel = Mathf.Repeat(ang - (Mathf.PI * 0.5f - step * 0.5f), step) - step * 0.5f;
                float a = 0f;
                if (r > 0.16f && r < 0.94f)
                {
                    float hw = 0.34f * Mathf.Pow(Mathf.Max(0.08f, 1f - r * 0.72f), 0.80f);
                    float pc = Mathf.Abs(rel);
                    if (pc < hw)
                    {
                        float body = Mathf.Clamp01(1f - pc / hw);
                        float facet = rel < 0f ? 1.0f : 0.60f;
                        float edge = DBand(pc, hw * 0.92f, 0.018f);
                        float spine = DBand(rel, 0f, 0.012f) * 0.45f;
                        a = Mathf.Max(a, body * facet * 0.82f + edge * 0.90f + spine * body);
                    }
                }
                // 护环
                a = Mathf.Max(a, DBand(r, 0.21f, 0.022f) * 0.92f);
                // 六棱宝心
                float bossR = 0.115f * (0.84f + 0.16f * Mathf.Abs(Mathf.Cos(ang * 3f)));
                if (r < bossR) a = Mathf.Max(a, 0.95f);
                a = Mathf.Max(a, DBand(r, 0.065f, 0.012f) * 0.95f);
                // 护环铆钉
                for (int i = 0; i < 6; i++)
                {
                    float eAng = i * step + Mathf.PI / 6f;
                    float ex = Mathf.Cos(eAng) * 0.21f;
                    float ey = Mathf.Sin(eAng) * 0.21f;
                    float dd = Mathf.Sqrt((dx - ex) * (dx - ex) + (dy - ey) * (dy - ey));
                    a = Mathf.Max(a, Mathf.Clamp01(1f - dd / 0.022f) * 0.95f);
                }
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>玄冰万刃剑阵：十二柄长短交替的放射冰刃（硬分面 + 棱线高光 + 尖部收锋）+ 中心棱核。</summary>
        private static Sprite MakeDetailedIceBladeArray(int w, int h)
        {
            return MakeDetailed(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float a = 0f;
                const int n = 12;
                float step = Mathf.PI * 2f / n;
                for (int i = 0; i < n; i++)
                {
                    float baseAng = i * step;
                    bool longBlade = i % 2 == 0;
                    float r1 = longBlade ? 0.92f : 0.60f;
                    const float r0 = 0.13f;
                    if (r < r0 || r > r1) continue;
                    float rel = AngDelta(ang, baseAng);
                    float t = (r - r0) / Mathf.Max(1e-4f, r1 - r0);
                    float hw = 0.085f * (1f - t) + 0.004f;
                    float pc = Mathf.Abs(rel);
                    if (pc > hw) continue;
                    float body = Mathf.Clamp01(1f - pc / hw);
                    float facet = rel < 0f ? 1.0f : 0.62f;
                    float edge = DBand(pc, hw * 0.92f, 0.010f);
                    float spine = DBand(rel, 0f, 0.008f) * 0.40f;
                    // 刃尖收锋
                    float tip = Mathf.Clamp01((1f - t) / 0.18f);
                    a = Mathf.Max(a, (body * facet * 0.80f + edge * 0.85f + spine) * tip);
                }
                // 中心棱核
                a = Mathf.Max(a, Mathf.Clamp01(1f - r / 0.13f) * 0.95f);
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>磁极镇域：中心磁极核 + 双护环 + 十八向铁屑辐条汇聚 + 外围散落碎屑。</summary>
        private static Sprite MakeDetailedMagnetField(int w, int h)
        {
            return MakeDetailed(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float a = 0f;
                // 双护环
                a = Mathf.Max(a, DBand(r, 0.20f, 0.020f) * 0.90f);
                a = Mathf.Max(a, DBand(r, 0.30f, 0.016f) * 0.70f);
                // 十八向铁屑辐条（断续汇聚，外侧渐弱）
                const int m = 18;
                float step = Mathf.PI * 2f / m;
                for (int i = 0; i < m; i++)
                {
                    float baseAng = i * step;
                    float rel = AngDelta(ang, baseAng);
                    if (Mathf.Abs(rel) > 0.016f) continue;
                    if (r < 0.24f || r > 0.82f) continue;
                    float t = (r - 0.24f) / 0.58f;
                    float iron = Fbm(dx * 14f + i * 1.9f, dy * 14f - i * 1.3f, 3);
                    if (iron < 0.42f) continue;                       // 断续铁屑
                    float strip = Mathf.Clamp01(1f - Mathf.Abs(rel) / 0.016f);
                    a = Mathf.Max(a, strip * (1f - t * 0.55f) * 0.80f);
                }
                // 外围散落碎屑
                float rub = Fbm(dx * 22f + 4.1f, dy * 22f + 8.3f, 2);
                if (r > 0.55f && rub > 0.70f)
                    a = Mathf.Max(a, (rub - 0.70f) * 2.0f * (1f - r));
                // 中心磁极核
                a = Mathf.Max(a, Mathf.Clamp01(1f - r / 0.10f) * 0.95f);
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>大地裂变：主裂横贯穿 + 两条放射分叉 + 缝缘高光 + 两侧隆起岩块与碎石。</summary>
        private static Sprite MakeDetailedTectonicRift(int w, int h)
        {
            return MakeDetailed(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float a = 0f;
                // 三条裂缝：主轴（横向 0/π）+ 上下分叉
                float[] cracks = { 0f, Mathf.PI, 0.55f, -0.55f, Mathf.PI - 0.55f, Mathf.PI + 0.55f };
                for (int i = 0; i < cracks.Length; i++)
                {
                    float rel = Mathf.Abs(AngDelta(ang, cracks[i]));
                    if (rel > 0.10f) continue;
                    if (r < 0.10f || r > 0.95f) continue;
                    // 裂缝宽度随径向噪声蜿蜒
                    float wig = Fbm(dx * 9f + i * 2.2f, dy * 9f - i * 1.1f, 3);
                    float half = 0.030f + 0.028f * wig;
                    if (rel > half) continue;
                    float seam = Mathf.Clamp01(1f - rel / half);
                    float edge = DBand(rel, half * 0.86f, 0.012f);
                    a = Mathf.Max(a, seam * 0.34f + edge * 0.85f);
                }
                // 两侧隆起岩块（噪声团）
                float mound = Fbm(dx * 7f + 1.7f, dy * 7f + 5.3f, 4);
                if (r > 0.50f)
                {
                    float rise = Mathf.Clamp01((mound - 0.40f) / 0.60f) * Mathf.SmoothStep(0.50f, 0.95f, r);
                    a = Mathf.Max(a, rise * 0.55f);
                }
                // 碎石
                float rub = Fbm(dx * 24f + 6.2f, dy * 24f + 2.9f, 2);
                if (rub > 0.74f) a = Mathf.Max(a, (rub - 0.74f) * 2.2f);
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>沧海倒悬：顶部宽幕下垂收尖（水龙卷上下镜像）+ 顶幕环 + 下垂水珠。</summary>
        private static Sprite MakeDetailedSeaUpsideDown(int w, int h)
        {
            return MakeDetailed(w, h, (x, y) =>
            {
                float u = (x + 0.5f) / w, v = (y + 0.5f) / h;
                float cx = 0.50f + 0.030f * Mathf.Sin((1f - v) * 7.5f + 0.6f);
                float hw = 0.050f + 0.33f * Mathf.Pow(Mathf.Clamp01(1f - v), 1.45f);
                float nd = (u - cx) / hw;
                float a = 0f;
                if (Mathf.Abs(nd) < 1.05f)
                {
                    float fill = Mathf.Clamp01((1f - Mathf.Abs(nd)) / 0.18f);
                    float twist = 0.55f + 0.45f * Mathf.Cos(nd * 4.2f + (1f - v) * 11f);
                    float streak = 0.78f + 0.22f * Mathf.Sin(u * 60f + (1f - v) * 4f);
                    a = fill * twist * streak * (0.55f + 0.35f * v);
                    a = Mathf.Max(a, DBand(Mathf.Abs(nd), 0.84f, 0.09f) * fill * 0.9f);
                }
                // 顶部倒悬水幕环
                float bx = (u - 0.5f) / 0.46f;
                float by = (v - 0.95f) / 0.085f;
                float br = Mathf.Sqrt(bx * bx + by * by);
                a = Mathf.Max(a, Mathf.Clamp01(1f - Mathf.Abs(br - 0.85f) / 0.18f) * 0.70f);
                // 下垂水珠
                float hsh = Fbm(u * 18f + 2f, v * 18f - 3f, 2);
                if (hsh > 0.72f && v > 0.08f) a = Mathf.Max(a, (hsh - 0.72f) * 2.4f);
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>雷狱囚笼：内外双环笼框 + 十二向锁链辐条 + 框沿节点 + 笼内悬停电屑。</summary>
        private static Sprite MakeDetailedThunderPrison(int w, int h)
        {
            return MakeDetailed(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float a = 0f;
                // 笼框双环
                a = Mathf.Max(a, DBand(r, 0.30f, 0.020f) * 0.92f);
                a = Mathf.Max(a, DBand(r, 0.86f, 0.026f) * 0.95f);
                // 十二向锁链辐条（断续电芒）
                const int m = 12;
                float step = Mathf.PI * 2f / m;
                for (int i = 0; i < m; i++)
                {
                    float rel = AngDelta(ang, i * step);
                    if (Mathf.Abs(rel) > 0.014f) continue;
                    if (r < 0.30f || r > 0.86f) continue;
                    float chain = Fbm(dx * 13f + i * 2.1f, dy * 13f - i * 1.7f, 3);
                    if (chain < 0.38f) continue;
                    float strip = Mathf.Clamp01(1f - Mathf.Abs(rel) / 0.014f);
                    a = Mathf.Max(a, strip * 0.80f);
                }
                // 笼框节点
                for (int i = 0; i < m; i++)
                {
                    float eAng = i * step;
                    float ex = Mathf.Cos(eAng) * 0.86f;
                    float ey = Mathf.Sin(eAng) * 0.86f;
                    float dd = Mathf.Sqrt((dx - ex) * (dx - ex) + (dy - ey) * (dy - ey));
                    a = Mathf.Max(a, Mathf.Clamp01(1f - dd / 0.030f) * 0.95f);
                }
                // 笼内悬停电屑
                float spark = Fbm(dx * 20f + 9.4f, dy * 20f + 3.6f, 2);
                if (r < 0.30f && spark > 0.74f) a = Mathf.Max(a, (spark - 0.74f) * 2.0f);
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>静默域：单道完整细外环 + 极弱内晕，中心空寂无核无芒，仅零星悬停微粒。</summary>
        private static Sprite MakeDetailedSilentBurst(int w, int h)
        {
            return MakeDetailed(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                if (r > 1f) return 0f;
                float a = 0f;
                // 单道极细完整外环 + 一圈淡晕
                a = Mathf.Max(a, DBand(r, 0.90f, 0.014f) * 0.90f);
                a = Mathf.Max(a, DBand(r, 0.90f, 0.050f) * 0.16f);
                // 内圈极弱晕（空寂，无内核无芒）
                a = Mathf.Max(a, Mathf.Clamp01(1f - r / 0.70f) * 0.10f);
                // 零星悬停微粒
                float mote = Fbm(dx * 17f + 4.9f, dy * 17f + 7.2f, 2);
                if (mote > 0.78f && r < 0.85f) a = Mathf.Max(a, (mote - 0.78f) * 1.6f);
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>世界树：主干 + 两级递归分枝 + 根系 + 树冠光斑 + 枝端灵光。</summary>
        private static Sprite MakeDetailedWorldTree(int w, int h)
        {
            var segs = new List<float[]>();
            var tips = new List<Vector2>();
            float baseX = w * 0.5f;
            float baseY = h * 0.12f;
            segs.Add(new float[] { baseX, baseY, baseX, h * 0.46f, 9.5f });
            GrowTreeBranch(segs, tips, baseX, h * 0.46f, 0f, h * 0.20f, 3, 5.8f);
            // 根系（五股外张）
            for (int i = 0; i < 5; i++)
            {
                float ex = baseX + (i - 2) * 0.11f * w;
                segs.Add(new float[] { baseX, baseY, ex, baseY - h * 0.055f, 3.2f });
            }
            return MakeDetailed(w, h, (x, y) =>
            {
                float a = 0f;
                for (int i = 0; i < segs.Count; i++)
                {
                    float[] s = segs[i];
                    float d = SegDist(x, y, s[0], s[1], s[2], s[3]);
                    float wide = s[4];
                    float body = Mathf.Clamp01(1f - d / wide);
                    if (body <= 0f) continue;
                    // 树皮纵向纹理（沿枝干走向）
                    float grain = 0.82f + 0.18f * Mathf.Sin((x - s[0]) * 0.75f + (y - s[1]) * 0.12f);
                    a = Mathf.Max(a, body * 0.82f * grain);
                    a = Mathf.Max(a, DBand(d, wide * 0.86f, wide * 0.16f) * 0.95f);
                }
                // 树冠：五团噪声叶簇 + 椭圆冠幅 + 枝端光斑与灵光
                float fx = (x - w * 0.5f) / (w * 0.33f);
                float fy = (y - h * 0.78f) / (h * 0.20f);
                float fd = Mathf.Sqrt(fx * fx + fy * fy);
                float fnoise = Fbm((x - w * 0.5f) * 0.05f, (y - h * 0.78f) * 0.05f, 3);
                float canopy = Mathf.Clamp01((1f - fd) / 0.30f) * Mathf.Clamp01(0.30f + 0.70f * fnoise);
                a = Mathf.Max(a, canopy * 0.30f);
                for (int i = 0; i < 5; i++)
                {
                    float fxc = (i == 1 ? 0.50f : (i == 0 ? 0.31f : (i == 2 ? 0.69f : (i == 3 ? 0.40f : 0.60f))));
                    float fyc = (i < 3 ? 0.80f : 0.69f);
                    float ex = (x - fxc * w) / (w * 0.17f);
                    float ey = (y - fyc * h) / (h * 0.10f);
                    float ee = Mathf.Sqrt(ex * ex + ey * ey);
                    float blob = Mathf.Clamp01((1f - ee) / 0.30f) * Mathf.Clamp01(0.25f + 0.75f * fnoise);
                    a = Mathf.Max(a, blob * 0.34f);
                }
                for (int i = 0; i < tips.Count; i++)
                {
                    Vector2 p = tips[i];
                    float d = Mathf.Sqrt((x - p.x) * (x - p.x) + (y - p.y) * (y - p.y));
                    a = Mathf.Max(a, Mathf.Clamp01(1f - d / (w * 0.09f)) * 0.55f);
                    a = Mathf.Max(a, Mathf.Clamp01(1f - d / 2.4f) * 0.95f);
                }
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>圣光轮：外环 + 24 道外芒 + 8 辐条 + 内环 + 符文刻线 + 八芒核心。</summary>
        private static Sprite MakeDetailedHolyWheel(int w, int h)
        {
            return MakeDetailed(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                if (r > 1f) return 0f;
                float a = 0f;
                // 三层环
                a = Mathf.Max(a, DBand(r, 0.90f, 0.012f));
                a = Mathf.Max(a, DBand(r, 0.72f, 0.024f) * 0.90f);
                a = Mathf.Max(a, DBand(r, 0.30f, 0.016f));
                // 24 道外芒（从外环射出）
                float step24 = Mathf.PI * 2f / 24f;
                float k24 = Mathf.Repeat(ang + Mathf.PI, step24);
                float lane24 = Mathf.Min(k24, step24 - k24);
                if (r > 0.90f && r < 1.0f && lane24 < 0.020f)
                    a = Mathf.Max(a, (1f - (r - 0.90f) / 0.10f) * 0.90f);
                // 8 根辐条（由内环到外环，向心收窄）
                float step8 = Mathf.PI * 2f / 8f;
                float k8 = Mathf.Repeat(ang + Mathf.PI, step8);
                float lane8 = Mathf.Min(k8, step8 - k8) * r;
                if (r > 0.30f && r < 0.72f)
                {
                    float w8 = 0.026f - 0.012f * (r - 0.30f) / 0.42f;
                    a = Mathf.Max(a, Mathf.Clamp01(1f - lane8 / w8) * 0.88f);
                }
                // 辐条之间的光点
                for (int i = 0; i < 8; i++)
                {
                    float eAng = (i + 0.5f) * step8 + Mathf.PI;
                    float ex = Mathf.Cos(eAng) * 0.51f;
                    float ey = Mathf.Sin(eAng) * 0.51f;
                    float dd = Mathf.Sqrt((dx - ex) * (dx - ex) + (dy - ey) * (dy - ey));
                    a = Mathf.Max(a, Mathf.Clamp01(1f - dd / 0.026f) * 0.85f);
                }
                // 符文刻线（16 条短刻线）
                float step16 = Mathf.PI * 2f / 16f;
                float k16 = Mathf.Repeat(ang + Mathf.PI, step16);
                float lane16 = Mathf.Min(k16, step16 - k16) * r;
                if (r > 0.755f && r < 0.845f && lane16 < 0.008f)
                    a = Mathf.Max(a, 0.55f);
                // 核心八芒
                if (r < 0.20f)
                {
                    for (int i = 0; i < 8; i++)
                    {
                        float da = Mathf.Abs(AngDelta(ang, i * step8));
                        if (da < 0.14f && r > 0.03f)
                            a = Mathf.Max(a, (1f - da / 0.14f) * (1f - r / 0.20f) * 0.95f);
                    }
                }
                a = Mathf.Max(a, Mathf.Clamp01(1f - r / 0.045f));
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>深渊裂隙：噪声撕开的竖向裂口 + 亮裂缘 + 外侧触须 + 悬浮碎片。</summary>
        private static Sprite MakeDetailedAbyssRift(int w, int h)
        {
            var tendrils = new List<float[]>();
            for (int i = 0; i < 6; i++)
            {
                float v0 = 0.18f + i * 0.13f;
                float side = (i % 2 == 0) ? -1f : 1f;
                float x0 = 0.5f + side * 0.10f;
                float x1 = x0 + side * 0.10f;
                float y1 = v0 + 0.06f;
                float x2 = x1 + side * 0.06f;
                float y2 = y1 - 0.05f;
                tendrils.Add(new float[] { x0 * w, v0 * h, x1 * w, y1 * h, x2 * w, y2 * h });
            }
            float[] shardU = { 0.10f, 0.88f, 0.16f, 0.84f, 0.22f, 0.90f, 0.30f, 0.78f };
            float[] shardV = { 0.62f, 0.72f, 0.34f, 0.42f, 0.80f, 0.28f, 0.20f, 0.56f };
            float[] shardS = { 5f, 4f, 6f, 5f, 4f, 5f, 4f, 6f };
            return MakeDetailed(w, h, (x, y) =>
            {
                float u = (x + 0.5f) / w, v = (y + 0.5f) / h;
                float half = 0.05f + 0.16f * Mathf.Sin(Mathf.PI * v);
                float nL = Fbm(v * 8f, 0.7f, 3) - 0.5f;
                float nR = Fbm(v * 8f, 5.1f, 3) - 0.5f;
                float l = 0.5f - half + nL * 0.055f;
                float rr = 0.5f + half + nR * 0.055f;
                float a = 0f;
                if (u > l && u < rr)
                {
                    // 内部暗腔（低 alpha）+ 竖向脉络
                    a = 0.16f + 0.10f * Mathf.Sin(v * Mathf.PI);
                    if (Mathf.Abs(Mathf.Sin(v * 23f + u * 7f)) > 0.94f) a = 0.30f;
                }
                float dEdge = Mathf.Min(Mathf.Abs(u - l), Mathf.Abs(rr - u)) * w;
                a = Mathf.Max(a, Mathf.Clamp01(1f - dEdge / 1.4f) * 0.95f);
                a = Mathf.Max(a, Mathf.Clamp01(1f - dEdge / 4.5f) * 0.32f);
                // 外侧触须
                for (int i = 0; i < tendrils.Count; i++)
                {
                    float[] t = tendrils[i];
                    float d1 = SegDist(x, y, t[0], t[1], t[2], t[3]);
                    float d2 = SegDist(x, y, t[2], t[3], t[4], t[5]);
                    a = Mathf.Max(a, Mathf.Clamp01(1f - Mathf.Min(d1, d2) / 1.3f) * 0.65f);
                }
                // 悬浮碎片
                for (int i = 0; i < shardU.Length; i++)
                {
                    float pxp = shardU[i] * w, pyp = shardV[i] * h;
                    float q = Mathf.Abs(x - pxp) + Mathf.Abs(y - pyp);
                    if (q < shardS[i])
                        a = Mathf.Max(a, (1f - q / shardS[i]) * 0.60f);
                }
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>空间扭曲：中心奇点 + 五圈被扭曲/断裂的同心环 + 向内旋的流线。</summary>
        private static Sprite MakeDetailedVoidDistortion(int w, int h)
        {
            return MakeDetailed(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                if (r > 1f) return 0f;
                float a = DBand(r, 0.155f, 0.014f) * 0.95f;
                for (int i = 0; i < 5; i++)
                {
                    float rr0 = 0.24f + i * 0.145f;
                    float warp = 0.045f * Mathf.Sin(ang * 5f + i * 0.9f)
                               + 0.025f * Mathf.Sin(ang * 9f - i * 0.5f);
                    float rr = rr0 + warp;
                    float gap = Mathf.Repeat(ang / (Mathf.PI * 2f) * 3f + i * 0.17f, 1f);
                    float gate = Mathf.Clamp01((0.86f - gap) / 0.10f);
                    a = Mathf.Max(a, DBand(r, rr, 0.013f + 0.003f * i) * gate * (0.90f - i * 0.12f));
                    a = Mathf.Max(a, DBand(r, rr, 0.032f) * gate * 0.20f);
                }
                // 向内旋的流线（角度随半径扭转）
                for (int i = 0; i < 10; i++)
                {
                    float a0 = i * Mathf.PI * 0.2f + r * 2.6f;
                    float da = Mathf.Abs(AngDelta(ang, a0));
                    if (r > 0.18f && r < 0.86f && da * r < 0.008f)
                        a = Mathf.Max(a, 0.50f * (1f - r));
                }
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>魂灯：提环/灯盖/灯笼骨架/内焰/流苏 + 外围魂火飘带与光晕。</summary>
        private static Sprite MakeDetailedSoulLantern(int w, int h)
        {
            var wisps = new List<float[]>();
            for (int i = 0; i < 3; i++)
            {
                float x0 = 0.14f + i * 0.33f;
                float y0 = 0.72f - i * 0.20f;
                wisps.Add(new float[] { x0 * w, y0 * h, (x0 + 0.07f) * w, (y0 + 0.10f) * h,
                                        (x0 + 0.03f) * w, (y0 + 0.20f) * h });
            }
            return MakeDetailed(w, h, (x, y) =>
            {
                float u = (x + 0.5f) / w, v = (y + 0.5f) / h;
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float a = 0f;
                // 光晕（两层淡环）
                a = Mathf.Max(a, DBand(r, 0.36f, 0.020f) * 0.22f);
                a = Mathf.Max(a, DBand(r, 0.42f, 0.012f) * 0.16f);
                // 灯笼主体（腰鼓形，内部透光）
                if (v > 0.50f && v < 0.80f)
                {
                    float t = (v - 0.50f) / 0.30f;
                    float hw = 0.125f + 0.045f * Mathf.Sin(t * Mathf.PI);
                    float off = Mathf.Abs(u - 0.5f);
                    if (off < hw)
                    {
                        a = Mathf.Max(a, 0.30f);
                        a = Mathf.Max(a, DBand(off, hw - 0.008f, 0.012f) * 0.95f);   // 骨架边
                    }
                    // 三根竖骨
                    for (int i = -1; i <= 1; i++)
                    {
                        float rx = 0.5f + i * 0.072f;
                        if (off < hw && Mathf.Abs(u - rx) < 0.007f)
                            a = Mathf.Max(a, 0.80f);
                    }
                    // 横向灯箍
                    if (Mathf.Abs(v - 0.565f) < 0.006f || Mathf.Abs(v - 0.735f) < 0.006f)
                        if (off < hw + 0.006f) a = Mathf.Max(a, 0.85f);
                }
                // 内焰（水滴形 + 焰尾）
                float fx = (u - 0.5f) / 0.052f;
                float fy = (v - 0.650f) / 0.080f;
                float fd = Mathf.Sqrt(fx * fx + fy * fy);
                if (fd < 1f) a = Mathf.Max(a, 0.75f + 0.25f * (1f - fd));
                if (Mathf.Abs(u - 0.5f) < 0.012f && v > 0.66f && v < 0.76f)
                    a = Mathf.Max(a, 0.90f);
                // 上盖（梯形） + 提环
                if (v > 0.80f && v < 0.855f)
                {
                    float t = (v - 0.80f) / 0.055f;
                    float hw = Mathf.Lerp(0.155f, 0.100f, t);
                    if (Mathf.Abs(u - 0.5f) < hw)
                        a = Mathf.Max(a, 0.55f + DBand(Mathf.Abs(u - 0.5f), hw - 0.008f, 0.012f) * 0.40f);
                }
                float loopR = Mathf.Sqrt((u - 0.5f) * (u - 0.5f) + (v - 0.885f) * (v - 0.885f));
                a = Mathf.Max(a, DBand(loopR, 0.030f, 0.008f) * 0.95f);
                // 下盖 + 流苏
                if (v > 0.455f && v < 0.505f)
                {
                    float t = (v - 0.455f) / 0.05f;
                    float hw = Mathf.Lerp(0.095f, 0.135f, t);
                    if (Mathf.Abs(u - 0.5f) < hw) a = Mathf.Max(a, 0.80f);
                }
                for (int i = -1; i <= 1; i++)
                {
                    float tx = 0.5f + i * 0.030f + 0.012f * Mathf.Sin(v * 40f + i);
                    float d2 = SegDist(x, y, tx * w, 0.455f * h, tx * w, 0.300f * h);
                    a = Mathf.Max(a, Mathf.Clamp01(1f - d2 / 1.2f) * 0.75f);
                }
                // 魂火飘带
                for (int i = 0; i < wisps.Count; i++)
                {
                    float[] t = wisps[i];
                    float d1 = SegDist(x, y, t[0], t[1], t[2], t[3]);
                    float d2 = SegDist(x, y, t[2], t[3], t[4], t[5]);
                    a = Mathf.Max(a, Mathf.Clamp01(1f - Mathf.Min(d1, d2) / 1.1f) * 0.50f);
                }
                return Mathf.Clamp01(a);
            });
        }

        // ---------------------------------------------------------------
        // 精细图元公共几何（v0.48.5）
        // ---------------------------------------------------------------

        /// <summary>归一化极坐标：dx/dy ∈ [-1,1]，r 为归一化半径，ang ∈ [-π,π]。</summary>
        private static void DPolar(int x, int y, int w, int h, out float dx, out float dy, out float r, out float ang)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            dx = (x - cx) / ((w - 1) * 0.5f);
            dy = (y - cy) / ((h - 1) * 0.5f);
            r = Mathf.Sqrt(dx * dx + dy * dy);
            ang = Mathf.Atan2(dy, dx);
        }

        /// <summary>软带：|v-c| ≤ half 内线性衰减到 0。</summary>
        private static float DBand(float v, float c, float half)
        {
            if (half <= 1e-5f) return 0f;
            return Mathf.Clamp01(1f - Mathf.Abs(v - c) / half);
        }

        /// <summary>莲花瓣：n 瓣（rot 旋转），r0→r1 伸展，halfAng 为根部半角，peak 为峰值 alpha。</summary>
        private static float DLotusPetal(float r, float ang, int n, float rot, float r0, float r1, float halfAng, float peak)
        {
            if (r < r0 || r > r1) return 0f;
            float step = Mathf.PI * 2f / n;
            float k = Mathf.Repeat(ang - rot, step);
            float da = Mathf.Abs(k - step * 0.5f);
            float t = (r - r0) / Mathf.Max(1e-4f, r1 - r0);
            float hw = halfAng * Mathf.Pow(1f - t, 0.55f) + 0.004f;
            float across = Mathf.Clamp01(1f - da / hw);
            if (across <= 0f) return 0f;
            float facet = 0.72f + 0.28f * Mathf.Cos(da / hw * Mathf.PI);
            return across * facet * peak;
        }

        /// <summary>递归生长世界树枝条（像素坐标，角度 0 = 正上方）。</summary>
        private static void GrowTreeBranch(List<float[]> segs, List<Vector2> tips,
            float x0, float y0, float ang, float len, int depth, float wide)
        {
            float x1 = x0 + Mathf.Sin(ang) * len;
            float y1 = y0 + Mathf.Cos(ang) * len;
            segs.Add(new float[] { x0, y0, x1, y1, wide });
            if (depth <= 0)
            {
                tips.Add(new Vector2(x1, y1));
                return;
            }
            float spread = 0.42f + 0.06f * depth;
            GrowTreeBranch(segs, tips, x1, y1, ang - spread, len * 0.70f, depth - 1, wide * 0.64f);
            GrowTreeBranch(segs, tips, x1, y1, ang + spread, len * 0.70f, depth - 1, wide * 0.64f);
            if (depth >= 2)
                GrowTreeBranch(segs, tips, x1, y1, ang, len * 0.62f, depth - 1, wide * 0.52f);
        }
    }
}
