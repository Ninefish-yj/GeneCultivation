// ============================================================
// 文件: CombatFxArt.Detailed.Domains.cs
// 归属: CombatFxArt（程序化战斗图元工厂）
// 职责: 160px 精细领域/状态/冲击图元（设计基准 128）：符文曼陀罗/封印阵/治疗花/毒花/
//       时间沙漏/灵魂锁链/血月/星图/玻璃碎裂/复合冲击环/碎屑锥
// 说明: 领域类以线描为主（环/花瓣/符文/辐条），冲击类以裂线/碎片/尘屑为主；
//       全部只输出 alpha，颜色由粒子 Grad 控制。
// ============================================================
using System;
using UnityEngine;

namespace Code.Combat.Fx
{
    internal static partial class CombatFxArt
    {
        /// <summary>符文曼陀罗：五层环 + 十二瓣莲纹 + 24 刻度 + 八组符文短笔 + 八芒核心。</summary>
        private static Sprite MakeDetailedRuneMandal(int w, int h)
        {
            return MakeDetailed(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                if (r > 1f) return 0f;
                float a = 0f;
                a = Mathf.Max(a, DBand(r, 0.94f, 0.010f));
                a = Mathf.Max(a, DBand(r, 0.86f, 0.007f) * 0.75f);
                a = Mathf.Max(a, DBand(r, 0.655f, 0.015f) * 0.90f);
                a = Mathf.Max(a, DBand(r, 0.44f, 0.010f));
                a = Mathf.Max(a, DBand(r, 0.22f, 0.008f) * 0.85f);
                // 十二瓣莲纹
                a = Mathf.Max(a, DLotusPetal(r, ang, 12, 0f, 0.23f, 0.62f, 0.10f, 0.44f));
                // 24 刻度
                float st24 = Mathf.PI * 2f / 24f;
                float k24 = Mathf.Repeat(ang + Mathf.PI, st24);
                float l24 = Mathf.Min(k24, st24 - k24) * r;
                if (r > 0.865f && r < 0.935f && l24 < 0.008f) a = Mathf.Max(a, 0.72f);
                // 八组符文短笔（径向竖笔 + 切向横笔 + 斜笔）
                for (int i = 0; i < 8; i++)
                {
                    float ba = i * Mathf.PI * 0.25f + Mathf.PI * 0.125f;
                    float ca = Mathf.Cos(ba), sa = Mathf.Sin(ba);
                    float rx = dx - 0.755f * ca;
                    float ry = dy - 0.755f * sa;
                    float rad = rx * ca + ry * sa;
                    float tan = -rx * sa + ry * ca;
                    if (Mathf.Abs(rad) < 0.026f && Mathf.Abs(tan) < 0.006f) a = Mathf.Max(a, 0.82f);
                    if (Mathf.Abs(rad - 0.018f) < 0.005f && Mathf.Abs(tan) < 0.016f) a = Mathf.Max(a, 0.70f);
                    if (Mathf.Abs(rad + 0.014f - tan * 0.85f) < 0.005f && Mathf.Abs(tan) < 0.020f)
                        a = Mathf.Max(a, 0.62f);
                }
                // 八根辐条
                float st8 = Mathf.PI * 2f / 8f;
                float k8 = Mathf.Repeat(ang + Mathf.PI, st8);
                float l8 = Mathf.Min(k8, st8 - k8) * r;
                if (r > 0.23f && r < 0.44f && l8 < 0.006f) a = Mathf.Max(a, 0.78f);
                // 八芒核心
                if (r < 0.18f)
                {
                    for (int i = 0; i < 8; i++)
                    {
                        float da = Mathf.Abs(AngDelta(ang, i * st8));
                        if (da < 0.13f)
                            a = Mathf.Max(a, (1f - da / 0.13f) * (1f - r / 0.18f) * 0.90f);
                    }
                }
                a = Mathf.Max(a, Mathf.Clamp01(1f - r / 0.040f));
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>封印阵：方框 + 旋转内方 + 内接圆 + 四向锁链带 + 四枚大符文 + 六棱核心。</summary>
        private static Sprite MakeDetailedSealArray(int w, int h)
        {
            return MakeDetailed(w, h, (x, y) =>
            {
                float u = (x + 0.5f) / w, v = (y + 0.5f) / h;
                float du = u - 0.5f, dv = v - 0.5f;
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float a = 0f;
                // 外方框（双线）
                float sq = Mathf.Max(Mathf.Abs(du), Mathf.Abs(dv));
                a = Mathf.Max(a, DBand(sq, 0.455f, 0.010f));
                a = Mathf.Max(a, DBand(sq, 0.432f, 0.004f) * 0.50f);
                // 四角凸块
                for (int i = -1; i <= 1; i += 2)
                {
                    for (int j = -1; j <= 1; j += 2)
                    {
                        if (Mathf.Abs(du - i * 0.418f) < 0.022f && Mathf.Abs(dv - j * 0.418f) < 0.022f)
                            a = Mathf.Max(a, 0.78f);
                    }
                }
                // 旋转 45° 内方 + 内接圆
                float rot = (Mathf.Abs(du) + Mathf.Abs(dv)) * 0.7071f;
                a = Mathf.Max(a, DBand(rot, 0.300f, 0.009f) * 0.85f);
                a = Mathf.Max(a, DBand(r, 0.235f, 0.009f) * 0.85f);
                // 四向锁链带（横/竖双线 + 链纹）
                if (Mathf.Abs(dv) < 0.016f && Mathf.Abs(du) > 0.235f && Mathf.Abs(du) < 0.435f)
                    a = Mathf.Max(a, DBand(Mathf.Abs(dv), 0.010f, 0.005f) * 0.88f);
                if (Mathf.Abs(du) < 0.016f && Mathf.Abs(dv) > 0.235f && Mathf.Abs(dv) < 0.435f)
                    a = Mathf.Max(a, DBand(Mathf.Abs(du), 0.010f, 0.005f) * 0.88f);
                if (Mathf.Repeat(du * 42f, 1f) < 0.16f && Mathf.Abs(dv) < 0.020f
                    && Mathf.Abs(du) > 0.24f && Mathf.Abs(du) < 0.43f)
                    a = Mathf.Max(a, 0.62f);
                if (Mathf.Repeat(dv * 42f, 1f) < 0.16f && Mathf.Abs(du) < 0.020f
                    && Mathf.Abs(dv) > 0.24f && Mathf.Abs(dv) < 0.43f)
                    a = Mathf.Max(a, 0.62f);
                // 四枚大符文（径向/切向短笔）
                for (int i = 0; i < 4; i++)
                {
                    float ba = i * Mathf.PI * 0.5f;
                    float ca = Mathf.Cos(ba), sa = Mathf.Sin(ba);
                    float rx = dx - 0.365f * ca;
                    float ry = dy - 0.365f * sa;
                    float rad = rx * ca + ry * sa;
                    float tan = -rx * sa + ry * ca;
                    if (Mathf.Abs(rad) < 0.030f && Mathf.Abs(tan) < 0.007f) a = Mathf.Max(a, 0.80f);
                    if (Mathf.Abs(rad - 0.024f) < 0.006f && Mathf.Abs(tan) < 0.022f) a = Mathf.Max(a, 0.68f);
                    if (Mathf.Abs(rad + 0.020f - tan * 1.1f) < 0.006f && Mathf.Abs(tan) < 0.024f)
                        a = Mathf.Max(a, 0.60f);
                }
                // 六棱核心
                float hexR = 0.082f * (0.90f + 0.10f * Mathf.Abs(Mathf.Cos(ang * 3f)));
                if (r < hexR) a = Mathf.Max(a, 0.90f);
                a = Mathf.Max(a, DBand(r, 0.115f, 0.008f) * 0.75f);
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>治疗花：六片圆瓣 + 花心蕊点 + 茎叶 + 外围光星与治疗光环。</summary>
        private static Sprite MakeDetailedHealingBloom(int w, int h)
        {
            float[] sparkX = { 0.16f, 0.82f, 0.20f, 0.78f, 0.50f, 0.88f };
            float[] sparkY = { 0.66f, 0.72f, 0.30f, 0.24f, 0.86f, 0.44f };
            return MakeDetailed(w, h, (x, y) =>
            {
                float u = (x + 0.5f) / w, v = (y + 0.5f) / h;
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float du = u - 0.5f, dv = v - 0.55f;
                float a = 0f;
                // 六片椭圆花瓣（圆头）
                for (int i = 0; i < 6; i++)
                {
                    float ba = i * Mathf.PI / 3f;
                    float ca = Mathf.Cos(ba), sa = Mathf.Sin(ba);
                    float s = du * ca + dv * sa;
                    float q = -du * sa + dv * ca;
                    float ex = (s - 0.19f) / 0.20f;
                    float ey = q / 0.115f;
                    float e = Mathf.Sqrt(ex * ex + ey * ey);
                    if (e < 1f)
                    {
                        a = Mathf.Max(a, 0.62f);
                        a = Mathf.Max(a, DBand(e, 0.96f, 0.06f) * 0.90f);       // 花瓣亮缘
                        a = Mathf.Max(a, DBand(q, 0f, 0.008f) * 0.42f);         // 花脉
                    }
                }
                // 花心
                float cr = Mathf.Sqrt(du * du + dv * dv);
                a = Mathf.Max(a, Mathf.Clamp01(1f - cr / 0.085f));
                a = Mathf.Max(a, DBand(cr, 0.100f, 0.012f) * 0.88f);
                for (int i = 0; i < 8; i++)
                {
                    float ex = Mathf.Cos(i * Mathf.PI * 0.25f) * 0.048f;
                    float ey = Mathf.Sin(i * Mathf.PI * 0.25f) * 0.048f;
                    float dd = Mathf.Sqrt((du - ex) * (du - ex) + (dv - ey) * (dv - ey));
                    a = Mathf.Max(a, Mathf.Clamp01(1f - dd / 0.016f) * 0.80f);
                }
                // 茎（微弯）
                float stemX = 0.5f + 0.025f * Mathf.Sin(v * 6f);
                float sd = Mathf.Abs(u - stemX);
                if (v > 0.10f && v < 0.48f)
                    a = Mathf.Max(a, Mathf.Clamp01(1f - sd / 0.010f) * 0.85f);
                // 两片叶
                for (int i = 0; i < 2; i++)
                {
                    float lx = 0.5f + (i == 0 ? -0.09f : 0.10f);
                    float ly = 0.28f + i * 0.045f;
                    float ex = (u - lx) / 0.075f;
                    float ey = (v - ly) / 0.028f;
                    float e = Mathf.Sqrt(ex * ex + ey * ey);
                    if (e < 1f) a = Mathf.Max(a, 0.55f + DBand(e, 0.92f, 0.10f) * 0.40f);
                }
                // 外围治疗光星（十字星）
                for (int i = 0; i < sparkX.Length; i++)
                {
                    float sx = sparkX[i] * w, sy = sparkY[i] * h;
                    float rdx = x - sx, rdy = y - sy;
                    float dd = Mathf.Sqrt(rdx * rdx + rdy * rdy);
                    if (dd < 8f)
                    {
                        float arm = Mathf.Max(
                            Mathf.Clamp01(1f - Mathf.Abs(rdx) / 0.9f - Mathf.Abs(rdy) / 6.5f),
                            Mathf.Clamp01(1f - Mathf.Abs(rdy) / 0.9f - Mathf.Abs(rdx) / 6.5f));
                        a = Mathf.Max(a, arm * 0.85f);
                    }
                }
                // 治疗光环
                a = Mathf.Max(a, DBand(r, 0.93f, 0.010f) * 0.22f);
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>毒花：五片锯齿轮瓣 + 暗心与毒滴 + 带刺茎 + 毒泡 + 破裂瘴环。</summary>
        private static Sprite MakeDetailedPoisonBloom(int w, int h)
        {
            float[] bx = { 0.20f, 0.78f, 0.30f, 0.72f, 0.86f, 0.14f };
            float[] by = { 0.78f, 0.30f, 0.22f, 0.82f, 0.50f, 0.48f };
            float[] br = { 0.024f, 0.018f, 0.015f, 0.021f, 0.013f, 0.017f };
            return MakeDetailed(w, h, (x, y) =>
            {
                float u = (x + 0.5f) / w, v = (y + 0.5f) / h;
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float du = u - 0.5f, dv = v - 0.55f;
                float a = 0f;
                // 五片锯齿花瓣
                for (int i = 0; i < 5; i++)
                {
                    float ba = i * Mathf.PI * 0.4f - Mathf.PI * 0.5f;
                    float ca = Mathf.Cos(ba), sa = Mathf.Sin(ba);
                    float s = du * ca + dv * sa;
                    float q = -du * sa + dv * ca;
                    float ex = (s - 0.20f) / 0.21f;
                    float ey = q / 0.115f;
                    float e = Mathf.Sqrt(ex * ex + ey * ey);
                    // 锯齿边缘
                    e += 0.055f * Mathf.Sin(Mathf.Atan2(ey, ex) * 9f);
                    if (e < 1f)
                    {
                        a = Mathf.Max(a, 0.60f);
                        a = Mathf.Max(a, DBand(e, 0.95f, 0.05f) * 0.85f);
                    }
                }
                // 暗心 + 毒滴
                float cr = Mathf.Sqrt(du * du + dv * dv);
                if (cr < 0.085f) a = Mathf.Max(a, 0.38f + 0.20f * (1f - cr / 0.085f));
                a = Mathf.Max(a, DBand(cr, 0.098f, 0.010f) * 0.85f);
                for (int i = 0; i < 3; i++)
                {
                    float ox = (i - 1) * 0.045f;
                    float oy = (i == 1 ? 0.008f : -0.020f);
                    float ex = (du - ox) / 0.016f;
                    float ey = (dv - oy) / 0.026f;
                    float e = Mathf.Sqrt(ex * ex + ey * ey);
                    if (e < 1f) a = Mathf.Max(a, 0.95f - 0.3f * e);
                }
                // 带刺茎（S 形折线）
                float stemX = 0.5f + 0.030f * Mathf.Sin(v * 7f);
                if (v > 0.09f && v < 0.50f)
                {
                    a = Mathf.Max(a, Mathf.Clamp01(1f - Mathf.Abs(u - stemX) / 0.009f) * 0.85f);
                    // 刺
                    for (int i = 0; i < 5; i++)
                    {
                        float tv = 0.14f + i * 0.075f;
                        float side = (i % 2 == 0) ? -1f : 1f;
                        float tdx = u - (0.5f + side * 0.012f);
                        float tdy = v - tv;
                        if (Mathf.Abs(tdy) < 0.016f && tdx * side > 0f && tdx * side < 0.030f)
                            a = Mathf.Max(a, 0.75f * (1f - Mathf.Abs(tdy) / 0.016f));
                    }
                }
                // 毒泡
                for (int i = 0; i < bx.Length; i++)
                {
                    float ex = (u - bx[i]) / br[i];
                    float ey = (v - by[i]) / br[i];
                    float e = Mathf.Sqrt(ex * ex + ey * ey);
                    if (e < 1f) a = Mathf.Max(a, 0.35f + DBand(e, 0.88f, 0.12f) * 0.55f);
                }
                // 破裂瘴环
                float gate = Mathf.Clamp01((0.72f - Mathf.Repeat(ang / (Mathf.PI * 2f) * 4f, 1f)) / 0.18f);
                a = Mathf.Max(a, DBand(r, 0.90f, 0.008f) * gate * 0.35f);
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>时间沙漏：上下玻璃球 + 木框竖柱 + 流沙与沙堆 + 沙粒 + 外圈时间刻度。</summary>
        private static Sprite MakeDetailedTimeHourglass(int w, int h)
        {
            return MakeDetailed(w, h, (x, y) =>
            {
                float u = (x + 0.5f) / w, v = (y + 0.5f) / h;
                float du = u - 0.5f;
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float a = 0f;
                // 玻璃球（上下对称）
                float hw = 0f;
                bool inBulb = false;
                if (v > 0.50f && v < 0.88f)
                {
                    hw = 0.020f + 0.200f * (v - 0.50f) / 0.38f;
                    inBulb = Mathf.Abs(du) < hw;
                }
                else if (v > 0.12f && v < 0.50f)
                {
                    hw = 0.020f + 0.200f * (0.50f - v) / 0.38f;
                    inBulb = Mathf.Abs(du) < hw;
                }
                if (inBulb)
                {
                    a = Mathf.Max(a, 0.10f);
                    // 玻璃亮缘（双线）
                    a = Mathf.Max(a, DBand(Mathf.Abs(du), hw - 0.006f, 0.010f) * 0.90f);
                    a = Mathf.Max(a, DBand(Mathf.Abs(du), hw * 0.72f, 0.006f) * 0.30f);
                }
                // 顶部沙（靠颈部的残留）+ 底部沙堆 + 流沙
                if (v > 0.50f && v < 0.66f && Mathf.Abs(du) < hw * 0.92f)
                {
                    a = Mathf.Max(a, 0.55f);
                    float grain = Fbm(u * 24f, v * 24f, 2);
                    if (grain > 0.70f) a = Mathf.Max(a, 0.85f);
                }
                if (v > 0.12f && v < 0.29f && Mathf.Abs(du) < hw * 0.94f)
                {
                    float pile = 0.29f - 0.05f * (1f - Mathf.Abs(du) / (hw + 0.001f));
                    if (v < pile)
                    {
                        a = Mathf.Max(a, 0.60f);
                        float grain = Fbm(u * 24f + 3f, v * 24f + 5f, 2);
                        if (grain > 0.68f) a = Mathf.Max(a, 0.88f);
                    }
                }
                if (v > 0.29f && v < 0.51f && Mathf.Abs(du) < 0.009f)
                    a = Mathf.Max(a, 0.92f);
                // 上下横梁 + 竖柱 + 柱头
                if ((Mathf.Abs(v - 0.885f) < 0.014f || Mathf.Abs(v - 0.115f) < 0.014f) && Mathf.Abs(du) < 0.235f)
                    a = Mathf.Max(a, 0.92f);
                if ((Mathf.Abs(u - 0.265f) < 0.009f || Mathf.Abs(u - 0.735f) < 0.009f) && v > 0.11f && v < 0.89f)
                    a = Mathf.Max(a, 0.88f);
                for (int i = -1; i <= 1; i += 2)
                {
                    float pd = Mathf.Sqrt((u - 0.5f - i * 0.235f) * (u - 0.5f - i * 0.235f)
                                        + (v - 0.885f) * (v - 0.885f));
                    a = Mathf.Max(a, Mathf.Clamp01(1f - pd / 0.020f) * 0.85f);
                }
                // 玻璃裂纹
                float cd = SegDist(x, y, 0.565f * w, 0.780f * h, 0.610f * w, 0.715f * h);
                a = Mathf.Max(a, Mathf.Clamp01(1f - cd / 1.0f) * 0.75f);
                // 外圈时间刻度
                if (r > 0.455f && r < 0.475f)
                {
                    float st = Mathf.PI * 2f / 12f;
                    float k = Mathf.Repeat(ang + Mathf.PI, st);
                    if (Mathf.Min(k, st - k) < 0.030f) a = Mathf.Max(a, 0.45f);
                }
                a = Mathf.Max(a, DBand(r, 0.465f, 0.003f) * 0.20f);
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>灵魂锁链：左右各五节锁链汇向中央断环 + 锁链符文环 + 魂灵光点与尾迹。</summary>
        private static Sprite MakeDetailedSoulChain(int w, int h)
        {
            float[] lx = new float[10];
            float[] ly = new float[10];
            float[] la = new float[10];
            for (int i = 0; i < 5; i++)
            {
                float t = i / 4f;
                lx[i] = (0.06f + 0.38f * t) * w;
                ly[i] = (0.82f - 0.28f * t) * h;
                la[i] = 0.55f + (i % 2) * 1.25f;
                lx[5 + i] = (0.94f - 0.34f * t) * w;
                ly[5 + i] = (0.18f + 0.28f * t) * h;
                la[5 + i] = -0.50f + (i % 2) * 1.25f;
            }
            float[] sx = { 0.17f, 0.29f, 0.72f };
            float[] sy = { 0.60f, 0.34f, 0.78f };
            return MakeDetailed(w, h, (x, y) =>
            {
                float a = 0f;
                // 左右锁链
                for (int i = 0; i < 10; i++)
                {
                    float c = Mathf.Cos(la[i]), s = Mathf.Sin(la[i]);
                    float rx = x - lx[i], ry = y - ly[i];
                    float along = rx * c + ry * s;
                    float across = -rx * s + ry * c;
                    float e = Mathf.Sqrt((along / 7.2f) * (along / 7.2f) + (across / 4.0f) * (across / 4.0f));
                    a = Mathf.Max(a, DBand(e, 1f, 0.30f) * 0.92f);
                }
                // 中央断环（双环）
                float cdx = x - w * 0.52f, cdy = y - h * 0.50f;
                float cd = Mathf.Sqrt(cdx * cdx + cdy * cdy);
                a = Mathf.Max(a, DBand(cd, 0.092f * w, 2.0f) * 0.95f);
                a = Mathf.Max(a, DBand(cd, 0.065f * w, 1.2f) * 0.70f);
                // 断口（右侧留缺）
                if (cdx > 0f && Mathf.Abs(cdy) < 6f && cd < 10f) a *= 0.15f;
                // 锁链符文环
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                a = Mathf.Max(a, DBand(r, 0.30f, 0.008f) * 0.38f);
                float st = Mathf.PI * 2f / 8f;
                float k = Mathf.Repeat(ang + Mathf.PI, st);
                float lane = Mathf.Min(k, st - k) * r;
                if (r > 0.275f && r < 0.335f && lane < 0.010f) a = Mathf.Max(a, 0.55f);
                // 魂灵光点与尾迹
                for (int i = 0; i < 3; i++)
                {
                    float ex = sx[i] * w, ey = sy[i] * h;
                    float dd = Mathf.Sqrt((x - ex) * (x - ex) + (y - ey) * (y - ey));
                    a = Mathf.Max(a, Mathf.Clamp01(1f - dd / 3.2f) * 0.95f);
                    a = Mathf.Max(a, Mathf.Clamp01(1f - dd / 7f) * 0.25f);
                    float td = SegDist(x, y, ex, ey, ex + 0.035f * w, ey + 0.075f * h);
                    a = Mathf.Max(a, Mathf.Clamp01(1f - td / 1.3f) * 0.45f);
                }
                // 飞散的断链片
                float fx = x - w * 0.70f, fy = y - h * 0.66f;
                float fe = Mathf.Sqrt((fx / 8.0f) * (fx / 8.0f) + (fy / 4.5f) * (fy / 4.5f));
                a = Mathf.Max(a, DBand(fe, 1f, 0.30f) * 0.60f);
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>血月：大月盘（明暗渐变 + 陨坑） + 亮月缘 + 云带 + 底部血滴 + 双蝙蝠剪影。</summary>
        private static Sprite MakeDetailedBloodMoon(int w, int h)
        {
            float[] craterX = { 0.42f, 0.56f, 0.64f, 0.46f, 0.58f };
            float[] craterY = { 0.62f, 0.70f, 0.54f, 0.82f, 0.44f };
            float[] craterR = { 0.09f, 0.055f, 0.045f, 0.050f, 0.070f };
            float[] dripX = { 0.38f, 0.53f, 0.66f };
            return MakeDetailed(w, h, (x, y) =>
            {
                float u = (x + 0.5f) / w, v = (y + 0.5f) / h;
                float du = (x - w * 0.5f) / (w * 0.5f);
                float dv = (y - h * 0.57f) / (h * 0.5f);
                float d = Mathf.Sqrt(du * du + dv * dv);
                float a = 0f;
                if (d < 0.62f)
                {
                    float shade = 0.55f + 0.45f * Mathf.Clamp01((du + dv) * 0.55f + 0.50f);
                    a = Mathf.Max(a, shade * 0.85f);
                    for (int i = 0; i < craterX.Length; i++)
                    {
                        float cu = (u - craterX[i]) / craterR[i];
                        float cv = (v - craterY[i]) / craterR[i];
                        if (Mathf.Sqrt(cu * cu + cv * cv) < 1f) a *= 0.55f;
                    }
                    // 月缘亮环
                    a = Mathf.Max(a, DBand(d, 0.605f, 0.014f));
                }
                // 外圈血晕
                a = Mathf.Max(a, DBand(d, 0.685f, 0.022f) * 0.22f);
                // 横向云带（压暗月面）
                if (d < 0.66f)
                {
                    float bandV = 0.15f + 0.10f * Mathf.Sin(u * 12f);
                    if (Mathf.Abs(dv - bandV) < 0.022f) a *= 0.55f;
                }
                // 底部血滴
                for (int i = 0; i < dripX.Length; i++)
                {
                    float dxp = dripX[i] * w;
                    float topY = 0.25f * h;
                    float botY = (0.10f + i * 0.015f) * h;
                    float dd = SegDist(x, y, dxp, topY, dxp, botY);
                    a = Mathf.Max(a, Mathf.Clamp01(1f - dd / 2.2f) * 0.90f);
                    float bulb = Mathf.Sqrt((x - dxp) * (x - dxp) + (y - botY) * (y - botY));
                    a = Mathf.Max(a, Mathf.Clamp01(1f - bulb / 4.2f) * 0.90f);
                }
                // 双蝙蝠剪影（W 形短折线）
                for (int i = 0; i < 2; i++)
                {
                    float bx = (0.76f + i * 0.10f) * w;
                    float by = (0.86f - i * 0.09f) * h;
                    float wing = 8f + i * 2f;
                    float w1 = SegDist(x, y, bx, by, bx - wing, by + wing * 0.55f);
                    float w2 = SegDist(x, y, bx, by, bx + wing, by + wing * 0.55f);
                    a = Mathf.Max(a, Mathf.Clamp01(1f - Mathf.Min(w1, w2) / 1.3f) * 0.70f);
                }
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>星图：十四颗明暗不一的星（十字星芒） + 星座连线 + 破碎星盘刻度 + 星云尘点。</summary>
        private static Sprite MakeDetailedStarChart(int w, int h)
        {
            float[] sx = { 0.50f, 0.30f, 0.68f, 0.20f, 0.42f, 0.60f, 0.80f, 0.36f,
                           0.52f, 0.72f, 0.14f, 0.86f, 0.60f, 0.26f };
            float[] sy = { 0.55f, 0.72f, 0.78f, 0.52f, 0.40f, 0.34f, 0.46f, 0.20f,
                           0.14f, 0.22f, 0.34f, 0.62f, 0.66f, 0.84f };
            float[] ss = { 4.2f, 3.0f, 2.6f, 2.4f, 2.8f, 3.2f, 2.4f, 3.4f,
                           3.8f, 2.2f, 2.0f, 2.0f, 2.2f, 2.4f };
            int[] edges = { 0,1, 0,2, 1,3, 1,4, 4,5, 2,5, 2,8, 5,6,
                            6,9, 8,9, 3,10, 6,11, 0,12, 1,13 };
            return MakeDetailed(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                float a = 0f;
                // 破碎星盘（双环 + 24 刻度）
                a = Mathf.Max(a, DBand(r, 0.90f, 0.006f) * 0.30f);
                a = Mathf.Max(a, DBand(r, 0.74f, 0.005f) * 0.20f);
                float st = Mathf.PI * 2f / 24f;
                float k = Mathf.Repeat(ang + Mathf.PI, st);
                float lane = Mathf.Min(k, st - k) * r;
                if (r > 0.90f && r < 0.955f && lane < 0.007f) a = Mathf.Max(a, 0.38f);
                // 星座连线
                for (int i = 0; i < edges.Length; i += 2)
                {
                    int i0 = edges[i], i1 = edges[i + 1];
                    float d = SegDist(x, y, sx[i0] * w, sy[i0] * h, sx[i1] * w, sy[i1] * h);
                    a = Mathf.Max(a, Mathf.Clamp01(1f - d / 0.75f) * 0.42f);
                }
                // 星星（亮核 + 十字星芒）
                for (int i = 0; i < sx.Length; i++)
                {
                    float rdx = x - sx[i] * w;
                    float rdy = y - sy[i] * h;
                    float dd = Mathf.Sqrt(rdx * rdx + rdy * rdy);
                    if (dd > ss[i] * 2.2f + 2f) continue;
                    a = Mathf.Max(a, Mathf.Clamp01(1f - dd / (ss[i] * 0.9f)));
                    float arm = Mathf.Max(
                        Mathf.Clamp01(1f - Mathf.Abs(rdx) / 0.85f - Mathf.Abs(rdy) / (ss[i] * 1.9f)),
                        Mathf.Clamp01(1f - Mathf.Abs(rdy) / 0.85f - Mathf.Abs(rdx) / (ss[i] * 1.9f)));
                    a = Mathf.Max(a, arm * 0.80f);
                    a = Mathf.Max(a, Mathf.Clamp01(1f - dd / (ss[i] * 2.4f)) * 0.18f);
                }
                // 星云尘点
                float neb = Fbm(dx * 11f + 3f, dy * 11f - 2f, 3);
                if (neb > 0.70f && r < 0.98f) a = Mathf.Max(a, (neb - 0.70f) * 0.9f);
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>玻璃碎裂：偏心冲击点 + 十四条放射裂线 + 蛛网环 + 分块玻璃面 + 飞散碎片。</summary>
        private static Sprite MakeDetailedGlassShatter(int w, int h)
        {
            float ix = w * 0.36f, iy = h * 0.56f;
            const int n = 14;
            float[] angs = new float[n];
            float[] lens = new float[n];
            for (int i = 0; i < n; i++)
            {
                angs[i] = i * Mathf.PI * 2f / n + (Rand01(i, 21) - 0.5f) * 0.30f;
                lens[i] = (0.20f + Rand01(i, 33) * 0.30f) * w;
            }
            float[] chipX = { 0.10f, 0.88f, 0.72f, 0.22f, 0.90f, 0.60f, 0.16f, 0.80f, 0.34f, 0.48f };
            float[] chipY = { 0.86f, 0.80f, 0.14f, 0.10f, 0.42f, 0.88f, 0.42f, 0.22f, 0.90f, 0.06f };
            return MakeDetailed(w, h, (x, y) =>
            {
                float a = 0f;
                float rdx = x - ix, rdy = y - iy;
                float d = Mathf.Sqrt(rdx * rdx + rdy * rdy);
                float pang = Mathf.Atan2(rdy, rdx);
                // 分块玻璃面（按扇区给不同灰度，制造碎块感）
                for (int i = 0; i < n; i++)
                {
                    if ((i * 7) % 3 == 0) continue;
                    int next = (i + 1) % n;
                    float a0 = angs[i], a1 = angs[next];
                    if (a1 < a0) a1 += Mathf.PI * 2f;
                    float pa = pang;
                    if (pa < a0) pa += Mathf.PI * 2f;
                    if (pa > a0 && pa < a1 && d > 0.04f * w && d < 0.34f * w)
                        a = Mathf.Max(a, 0.13f + (i % 3) * 0.05f);
                }
                // 放射主裂纹（近中心粗、远端细）
                for (int i = 0; i < n; i++)
                {
                    float ex = ix + Mathf.Cos(angs[i]) * lens[i];
                    float ey = iy + Mathf.Sin(angs[i]) * lens[i];
                    float dc = SegDist(x, y, ix, iy, ex, ey);
                    float t = Mathf.Clamp01(d / Mathf.Max(1f, lens[i]));
                    float thick = 1.6f - 1.0f * t;
                    a = Mathf.Max(a, Mathf.Clamp01(1f - dc / thick) * 0.95f);
                    a = Mathf.Max(a, Mathf.Clamp01(1f - dc / (thick + 4f)) * 0.20f);
                }
                // 蛛网环（带缺口）
                for (int ring = 1; ring <= 3; ring++)
                {
                    float rr = 0.09f * ring * w;
                    float gate = Mathf.Repeat(pang / (Mathf.PI * 2f) * 9f + ring * 0.27f, 1f);
                    if (gate < 0.70f)
                        a = Mathf.Max(a, DBand(d, rr, 0.7f) * (0.55f - ring * 0.10f));
                }
                // 冲击核心
                a = Mathf.Max(a, Mathf.Clamp01(1f - d / (0.055f * w)) * 0.95f);
                a = Mathf.Max(a, DBand(d, 0.055f * w, 1.6f) * 0.55f);
                // 飞散碎片
                for (int i = 0; i < chipX.Length; i++)
                {
                    float cx = chipX[i] * w, cy = chipY[i] * h;
                    float q = Mathf.Abs(x - cx) + Mathf.Abs(y - cy);
                    if (q < 3.2f) a = Mathf.Max(a, (1f - q / 3.2f) * 0.65f);
                }
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>复合冲击环：三层粗细不同且带断口的冲击环 + 20 道外芒 + 八芒内核 + 环间尘点。</summary>
        private static Sprite MakeDetailedCompositeShockRings(int w, int h)
        {
            return MakeDetailed(w, h, (x, y) =>
            {
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                if (r > 1f) return 0f;
                float a = 0f;
                // 三层环（内厚外薄，各自断口错开）
                for (int i = 0; i < 3; i++)
                {
                    float rr = 0.28f + i * 0.27f;
                    float th = 0.030f - i * 0.008f;
                    float gate = Mathf.Clamp01((0.80f - Mathf.Repeat(ang / (Mathf.PI * 2f) * 5f + i * 0.19f, 1f)) / 0.12f);
                    a = Mathf.Max(a, DBand(r, rr, th) * gate * (0.95f - i * 0.16f));
                    a = Mathf.Max(a, DBand(r, rr, th * 2.4f) * gate * 0.18f);
                }
                // 20 道外芒（向外收针）
                float st20 = Mathf.PI * 2f / 20f;
                float k20 = Mathf.Repeat(ang + Mathf.PI, st20);
                float lane20 = Mathf.Min(k20, st20 - k20) * r;
                if (r > 0.83f && r < 1.0f)
                {
                    float hw = 0.016f * (1f - (r - 0.83f) / 0.17f) + 0.001f;
                    a = Mathf.Max(a, Mathf.Clamp01(1f - lane20 / hw) * 0.75f);
                }
                // 八芒内核
                float st8 = Mathf.PI * 2f / 8f;
                for (int i = 0; i < 8; i++)
                {
                    float da = Mathf.Abs(AngDelta(ang, i * st8));
                    if (da < 0.11f && r > 0.02f && r < 0.24f)
                        a = Mathf.Max(a, (1f - da / 0.11f) * (1f - r / 0.24f) * 0.90f);
                }
                a = Mathf.Max(a, Mathf.Clamp01(1f - r / 0.045f));
                // 环间尘点
                for (int i = 0; i < 12; i++)
                {
                    float eAng = i * Mathf.PI / 6f + 0.26f;
                    float rr = 0.40f + (i % 2) * 0.20f;
                    float ex = Mathf.Cos(eAng) * rr;
                    float ey = Mathf.Sin(eAng) * rr;
                    float dd = Mathf.Sqrt((dx - ex) * (dx - ex) + (dy - ey) * (dy - ey));
                    a = Mathf.Max(a, Mathf.Clamp01(1f - dd / 0.020f) * 0.55f);
                }
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>碎屑锥：右上锥形抛射的二十二枚碎片 + 三道弧状速度线 + 起点尘团。</summary>
        private static Sprite MakeDetailedDebrisCone(int w, int h)
        {
            const int n = 22;
            float[] cxp = new float[n];
            float[] cyp = new float[n];
            float[] csp = new float[n];
            float[] cang = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = i / (n - 1f);
                float spread = (Rand01(i, 17) - 0.5f) * 0.85f;
                float angDir = 0.75f + spread;
                float rad = (0.16f + 0.62f * Mathf.Pow(t, 0.75f)) * w;
                cxp[i] = w * 0.18f + Mathf.Cos(angDir) * rad;
                cyp[i] = h * 0.20f + Mathf.Sin(angDir) * rad;
                csp[i] = 1.6f + Rand01(i, 29) * 2.6f;
                cang[i] = angDir + 0.6f;
            }
            return MakeDetailed(w, h, (x, y) =>
            {
                float a = 0f;
                // 碎片（菱形小块，带分面）
                for (int i = 0; i < n; i++)
                {
                    float q = Mathf.Abs(x - cxp[i]) + Mathf.Abs(y - cyp[i]);
                    if (q < csp[i])
                    {
                        float facet = (x - cxp[i]) < 0f ? 0.90f : 0.55f;
                        a = Mathf.Max(a, (1f - q / csp[i]) * 0.90f * facet);
                    }
                    // 碎片拖尾
                    float td = SegDist(x, y, cxp[i] - Mathf.Cos(cang[i]) * csp[i],
                                              cyp[i] - Mathf.Sin(cang[i]) * csp[i],
                                              cxp[i] - Mathf.Cos(cang[i]) * (csp[i] + 7f),
                                              cyp[i] - Mathf.Sin(cang[i]) * (csp[i] + 7f));
                    a = Mathf.Max(a, Mathf.Clamp01(1f - td / 0.9f) * 0.28f);
                }
                // 三道弧状速度线（以起点为中心的锥形弧）
                float ox = 0.18f * w, oy = 0.20f * h;
                float od = Mathf.Sqrt((x - ox) * (x - ox) + (y - oy) * (y - oy));
                float oa = Mathf.Atan2(y - oy, x - ox);
                float cone = Mathf.Clamp01(1f - Mathf.Abs(AngDelta(oa, 0.75f)) / 0.55f);
                for (int ring = 1; ring <= 3; ring++)
                {
                    float rr = (0.16f + ring * 0.13f) * w;
                    a = Mathf.Max(a, DBand(od, rr, 0.8f) * cone * (0.30f - ring * 0.06f));
                }
                // 起点尘团
                float cd = Mathf.Sqrt((x - ox) * (x - ox) + (y - oy) * (y - oy));
                a = Mathf.Max(a, Mathf.Clamp01(1f - cd / (0.085f * w)) * 0.45f);
                return Mathf.Clamp01(a);
            });
        }
    }
}
