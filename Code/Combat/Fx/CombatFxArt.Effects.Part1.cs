// ============================================================
// 文件: CombatFxArt.Effects.Part1.cs
// 职责: CombatFxArt 程序化图元·漫画线稿分部（v0.48.1 机械拆分）
// ============================================================

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    internal static partial class CombatFxArt
    {
        /// <summary>集中线（震惊/领域/天威背景）：24 根从中心向外延伸到边缘的细放射线，
        /// 中心留出核心空区，线细而密，构成"一切向焦点汇聚"的漫画压迫感。</summary>
        private static float MangaFocusLinesAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float R = (w - 1) * 0.5f;
            if (dist < R * 0.14f || dist > R * 0.96f) return 0f;
            float ang = Mathf.Atan2(dy, dx);
            const int n = 24;
            float step = Mathf.PI * 2f / n;
            float a = 0f;
            for (int i = 0; i < n; i++)
            {
                float a0 = i * step;
                float da = Mathf.Abs(AngDelta(ang, a0));
                if (da > 0.028f) continue;                              // 细线
                a = Mathf.Max(a, 1f - da / 0.028f);
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>爆裂星芒（爆炸/暴击/大招核心）：白核（硬边亮心）+ 16 根细长锯齿长芒
        /// （每根芒根部宽尖端细、边缘正弦抖动=手绘锯齿感）+ 8 根交错短芒，日漫爆炸符号。</summary>
        private static float MangaBurstStarAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float R = (w - 1) * 0.5f;
            // 白核
            float a = 0f;
            if (dist < R * 0.16f) a = 1f;
            else if (dist < R * 0.20f) a = Mathf.Max(a, 1f - (dist - R * 0.16f) / (R * 0.04f));
            if (dist < R * 0.10f) return 1f;
            float ang = Mathf.Atan2(dy, dx);
            // 长芒 16 根：锯齿边缘（径向正弦抖动）
            for (int i = 0; i < 16; i++)
            {
                float a0 = i * Mathf.PI * 2f / 16f;
                float da = Mathf.Abs(AngDelta(ang, a0));
                float wobble = 0.72f + 0.28f * Mathf.Sin(dist * 0.55f + i * 1.7f);  // 锯齿边
                float halfW = 0.030f * wobble + 0.012f * (1f - dist / R);            // 根部宽尖端细
                if (da > halfW) continue;
                if (dist < R * 0.16f || dist > R * 0.92f) continue;
                float edge = (1f - da / halfW) * Mathf.Min(1f, (R * 0.92f - dist) / (R * 0.08f));
                a = Mathf.Max(a, edge);
            }
            // 交错短芒 8 根（半长，加层）
            for (int i = 0; i < 8; i++)
            {
                float a0 = (i + 0.5f) * Mathf.PI * 2f / 8f;
                float da = Mathf.Abs(AngDelta(ang, a0));
                float halfW = 0.022f;
                if (da > halfW) continue;
                if (dist < R * 0.16f || dist > R * 0.55f) continue;
                a = Mathf.Max(a, (1f - da / halfW) * 0.8f);
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>漫画冲击环（震荡波/威压）：粗高亮圆环 + 环外 24 根放射短线簇
        /// （线长 hash 抖动），环与线构成"咚！"式冲击波符号。</summary>
        private static float MangaImpactRingAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float R = (w - 1) * 0.5f;
            float a = 0f;
            // 粗环
            float rLo = R * 0.44f, rHi = R * 0.52f;
            if (dist >= rLo && dist <= rHi)
                a = Mathf.Max(a, Mathf.Min(1f, Mathf.Min(dist - rLo, rHi - dist) * 3f));
            // 环外放射短线 24 根
            float ang = Mathf.Atan2(dy, dx);
            const int n = 24;
            float step = Mathf.PI * 2f / n;
            for (int i = 0; i < n; i++)
            {
                float a0 = i * step;
                float da = Mathf.Abs(AngDelta(ang, a0));
                float halfW = 0.05f;
                if (da > halfW) continue;
                float r0 = R * 0.52f;
                float r1 = R * (0.58f + Rand01(i, 13) * 0.22f);
                if (dist < r0 || dist > r1) continue;
                a = Mathf.Max(a, (1f - da / halfW) * 0.85f);
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>漫画烟云（爆裂余烬/碰撞烟）：三团 blob 软边圆叠加（左大右小上中），
        /// 中心高光小核，圆团边缘 hash 碎点，日漫爆炸云符号。</summary>
        private static float MangaCloudAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float R = (w - 1) * 0.5f;
            // 三个 blob：中心/左/右（半径递减）
            float[,] blobs =
            {
                { cx - R * 0.30f, cy + R * 0.06f, R * 0.46f },
                { cx + R * 0.26f, cy - R * 0.02f, R * 0.38f },
                { cx + R * 0.02f, cy - R * 0.24f, R * 0.34f }
            };
            float a = 0f;
            for (int b = 0; b < 3; b++)
            {
                float bdx = x - blobs[b, 0], bdy = y - blobs[b, 1];
                float d = Mathf.Sqrt(bdx * bdx + bdy * bdy);
                float r = blobs[b, 2];
                if (d < r)
                    a = Mathf.Max(a, 1f - d / r);
            }
            // 中心高光核
            float cdx = x - cx, cdy = y - cy;
            float cd = Mathf.Sqrt(cdx * cdx + cdy * cdy);
            if (cd < R * 0.12f) a = Mathf.Max(a, 1f);
            else if (cd < R * 0.20f) a = Mathf.Max(a, 1f - (cd - R * 0.12f) / (R * 0.08f));
            return Mathf.Clamp01(a);
        }

        /// <summary>卡通闪电（雷击/天劫）：主 Z 字形粗折线（5 折）+ 双分支细叉，
        /// 线宽 2.6px 亮白，末端渐隐，比原 ThunderBolt 更粗更漫画。</summary>
        private static float ToonBoltAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float a = 0f;
            // 主折线（竖贯画面，锯齿走向）
            float[,] segs =
            {
                { cx - 6f, cy - Rf(w) * 0.78f, cx + 16f, cy - Rf(w) * 0.30f },
                { cx + 16f, cy - Rf(w) * 0.30f, cx - 20f, cy + Rf(w) * 0.12f },
                { cx - 20f, cy + Rf(w) * 0.12f, cx + 14f, cy + Rf(w) * 0.50f },
                { cx + 14f, cy + Rf(w) * 0.50f, cx - 4f, cy + Rf(w) * 0.80f }
            };
            for (int i = 0; i < 4; i++)
                a = Mathf.Max(a, SegGlow(x, y, segs[i, 0], segs[i, 1], segs[i, 2], segs[i, 3], 2.6f));
            // 分支小叉
            a = Mathf.Max(a, SegGlow(x, y, cx + 16f, cy - Rf(w) * 0.30f, cx + 40f, cy - Rf(w) * 0.52f, 1.6f) * 0.8f);
            a = Mathf.Max(a, SegGlow(x, y, cx - 20f, cy + Rf(w) * 0.12f, cx - 42f, cy + Rf(w) * 0.02f, 1.6f) * 0.8f);
            return Mathf.Clamp01(a);
        }

        /// <summary>最大半径辅助。</summary>
        private static float Rf(int w) { return (w - 1) * 0.5f; }

        /// <summary>漫画斩击（刀光/剑气）：粗月牙弧带（内亮外软）+ 尾部 4 根速度短线，
        /// 弧带角度 80°，开口向右，符合右手斩击方向。</summary>
        private static float MangaSlashAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float R = (w - 1) * 0.5f;
            float ang = Mathf.Atan2(dy, dx);
            float a = 0f;
            // 月牙弧带：角度 [20°, 100°]（右下开口），径向 [0.40R, 0.62R]，内亮外软
            float aLo = 20f * Mathf.Deg2Rad, aHi = 100f * Mathf.Deg2Rad;
            if (ang >= aLo && ang <= aHi)
            {
                float rLo = R * 0.40f, rHi = R * 0.62f;
                if (dist >= rLo && dist <= rHi)
                {
                    float core = Mathf.Min(1f, (rHi - dist) / (R * 0.10f));   // 内侧亮
                    float arcFade = Mathf.Min(1f, (ang - aLo) / (R * 0.02f)) * Mathf.Min(1f, (aHi - ang) / (R * 0.02f));
                    a = Mathf.Max(a, core * arcFade);
                }
            }
            // 尾部速度线（月牙右端开口处向后延伸，3 根短斜线）
            for (int i = 0; i < 3; i++)
            {
                float sy = cy + R * 0.30f - i * R * 0.16f;
                float sx = cx + R * 0.58f + i * R * 0.06f;
                a = Mathf.Max(a, SegGlow(x, y, sx, sy, sx + R * (0.16f + i * 0.06f), sy, 1.4f) * 0.7f);
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>网点渐变（漫画阴影/领域/幻境背景）：规则圆点阵列，点径从中心向外渐大，
        /// 形成漫画网点阴影的"渐变密度"质感（纯白 alpha，颜色由渲染器染）。</summary>
        private static float HalftoneAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float R = (w - 1) * 0.5f;
            // 网格点（cell=6px）
            const float cell = 6f;
            float gx = (Mathf.Floor(x / cell) + 0.5f) * cell;
            float gy = (Mathf.Floor(y / cell) + 0.5f) * cell;
            float pdx = x - gx, pdy = y - gy;
            float pd = Mathf.Sqrt(pdx * pdx + pdy * pdy);
            // 点半径：中心 0.9 → 边缘 2.4（向外渐大=阴影渐浓）
            float pr = 0.9f + (dist / R) * 1.5f;
            if (pd < pr) return Mathf.Clamp01(1f - pd / pr);
            return 0f;
        }

        /// <summary>冲刺星（位移/瞬步残影）：12 根超细长芒（比爆裂星更细更长，尖端如针）
        /// + 中心亮核，动漫冲刺拖尾符号。</summary>
        private static float SpeedStarAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float R = (w - 1) * 0.5f;
            float a = 0f;
            if (dist < R * 0.10f) return 1f;
            if (dist > R * 0.94f) return 0f;
            float ang = Mathf.Atan2(dy, dx);
            const int n = 12;
            for (int i = 0; i < n; i++)
            {
                float a0 = i * Mathf.PI * 2f / n;
                float da = Mathf.Abs(AngDelta(ang, a0));
                float halfW = 0.016f + 0.006f * (1f - dist / R);   // 细如针
                if (da > halfW) continue;
                a = Mathf.Max(a, 1f - da / halfW);
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>拟声框（大招定格/效果音框）：12 角锯齿星形外框（内径 0.70R / 外径 0.94R 交替，
        /// 线段描边 2.2px），中心大空区留白，日漫"轰/咚/爆"冲击边框符号。</summary>
        private static float ImpactFrameAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float R = (w - 1) * 0.5f;
            const int n = 12;
            float a = 0f;
            for (int i = 0; i < n; i++)
            {
                float ang1 = i * Mathf.PI * 2f / n - Mathf.PI / 2f;
                float ang2 = (i + 1) * Mathf.PI * 2f / n - Mathf.PI / 2f;
                float r1 = (i % 2 == 0) ? R * 0.70f : R * 0.94f;   // 内外径交替=锯齿
                float r2 = ((i + 1) % 2 == 0) ? R * 0.70f : R * 0.94f;
                float x1 = cx + Mathf.Cos(ang1) * r1, y1 = cy + Mathf.Sin(ang1) * r1;
                float x2 = cx + Mathf.Cos(ang2) * r2, y2 = cy + Mathf.Sin(ang2) * r2;
                a = Mathf.Max(a, SegGlow(x, y, x1, y1, x2, y2, 2.2f));
            }
            return Mathf.Clamp01(a);
        }

        // ---------------------------------------------------------- v0.27.60 第二批漫画图元 --

        /// <summary>漫画火焰（燃烧/火系爆发）：底部宽焰座 + 3 层锯齿焰舌（外焰半透明、
        /// 中焰实亮、内芯白炽），顶端分叉成双焰尖，日漫燃烧符号感。</summary>
        private static float MangaFlameAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.72f;
            float dx = (x - cx) / (w * 0.40f);
            float dy = (y - cy) / (h * 0.42f);
            float a = 0f;
            // 主焰体：心形上尖（火焰主体）
            float body = 1f - Mathf.Sqrt(dx * dx + dy * dy);
            // 顶部双焰尖（两股分叉）
            float tipL = 1f - Mathf.Sqrt((dx + 0.34f) * (dx + 0.34f) + (dy - 0.5f) * (dy - 0.5f) * 1.6f);
            float tipR = 1f - Mathf.Sqrt((dx - 0.34f) * (dx - 0.34f) + (dy - 0.5f) * (dy - 0.5f) * 1.6f);
            float flame = Mathf.Max(body, Mathf.Max(tipL, tipR));
            if (flame > 0f)
            {
                // 外焰（边缘柔）
                a = Mathf.Max(a, flame * 0.5f);
                // 中焰（内圈实亮）
                float mid = 1f - Mathf.Sqrt(dx * dx * 1.6f + dy * dy * 1.8f);
                if (mid > 0f) a = Mathf.Max(a, mid * 0.85f);
                // 白炽内芯（底部核心高光）
                float core = 1f - Mathf.Sqrt(dx * dx * 2.4f + dy * dy * 2.2f) - 0.35f;
                if (core > 0f) a = Mathf.Max(a, core + 0.35f);
            }
            // 底部横向锯齿（焰座边缘刺）
            if (Mathf.Abs(dy + 0.55f) < 0.06f && Mathf.Abs(dx) < 0.55f)
            {
                float saw = 0.55f - Mathf.Abs(dx);
                a = Mathf.Max(a, saw * 2.2f);
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>冰晶碎裂（冰系爆裂）：六角主冰晶（中心棱线 + 中空面）+ 6 根放射碎晶棱刺
        /// （长短交替）+ 尖端小分叉，日漫冰系碎裂符号感。</summary>
        private static float MangaIceBurstAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float R = (w - 1) * 0.5f;
            float ang = Mathf.Atan2(dy, dx);
            float a = 0f;
            // 六角主晶：6 条主棱线（中心到 R*0.5 尖点）
            for (int i = 0; i < 6; i++)
            {
                float a0 = i * Mathf.PI / 3f - Mathf.PI / 2f;
                float tipR = R * 0.52f;
                a = Mathf.Max(a, SegGlow(x, y, cx, cy, cx + Mathf.Cos(a0) * tipR, cy + Mathf.Sin(a0) * tipR, 2.4f));
                // 棱线中段加粗菱形（晶面感）
                float mAng = AngDelta(ang, a0);
                float mDist = Mathf.Abs(mAng) < 0.13f ? 1f : 0f;
                if (mDist > 0f && dist < tipR && dist > R * 0.10f)
                    a = Mathf.Max(a, (1f - Mathf.Abs(mAng) / 0.13f) * 0.5f);
            }
            // 放射碎晶棱刺（长短交替 12 根）
            for (int i = 0; i < 12; i++)
            {
                float a0 = i * Mathf.PI / 6f - Mathf.PI / 2f;
                float len = (i % 2 == 0) ? R * 0.88f : R * 0.66f;
                a = Mathf.Max(a, SegGlow(x, y, cx, cy, cx + Mathf.Cos(a0) * len, cy + Mathf.Sin(a0) * len, 1.1f) * 0.8f);
            }
            // 中心冰核（小六角实心高光）
            if (dist < R * 0.14f) a = Mathf.Max(a, 0.9f);
            return Mathf.Clamp01(a);
        }

        /// <summary>漫画烟圈（击飞"砰"爆散烟）：中心小烟核 + 6 团烟球围绕 + 放射短线
        /// （卡通爆散符号，受击/击飞/瞬移消散）。</summary>
        private static float MangaPoofAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float R = (w - 1) * 0.5f;
            float a = 0f;
            // 中心烟核（实心淡团）
            if (dist < R * 0.22f) a = Mathf.Max(a, 1f - dist / (R * 0.22f));
            // 6 团围绕烟球（半径 0.14R，位于 0.42R 圆周）
            for (int i = 0; i < 6; i++)
            {
                float a0 = i * Mathf.PI / 3f + LinHash(i + 3) * 0.2f;
                float bcx = cx + Mathf.Cos(a0) * R * 0.42f;
                float bcy = cy + Mathf.Sin(a0) * R * 0.42f;
                float bd = Mathf.Sqrt((x - bcx) * (x - bcx) + (y - bcy) * (y - bcy));
                if (bd < R * 0.16f) a = Mathf.Max(a, (1f - bd / (R * 0.16f)) * 0.75f);
            }
            // 放射短线（烟圈外缘 8 根）
            for (int i = 0; i < 8; i++)
            {
                float a0 = i * Mathf.PI / 4f + LinHash(i + 11) * 0.3f;
                float sx = cx + Mathf.Cos(a0) * R * 0.60f;
                float sy = cy + Mathf.Sin(a0) * R * 0.60f;
                float ex = cx + Mathf.Cos(a0) * R * 0.82f;
                float ey = cy + Mathf.Sin(a0) * R * 0.82f;
                a = Mathf.Max(a, SegGlow(x, y, sx, sy, ex, ey, 1.3f) * 0.6f);
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>全屏速度线（瞬移/超高速/大招背景）：64 根全屏放射细线，长度/线宽抖动，
        /// 中心 1/6 留空（主体不被遮挡），日漫速度线背景符号。</summary>
        private static float MangaRingSpeedAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float R = (w - 1) * 0.5f;
            if (dist < R * 0.16f) return 0f;   // 中心留空
            float ang = Mathf.Atan2(dy, dx);
            float a = 0f;
            const int n = 64;
            float step = Mathf.PI * 2f / n;
            for (int i = 0; i < n; i++)
            {
                float a0 = i * step + LinHash(i * 3 + 1) * step * 0.6f;
                float da = Mathf.Abs(AngDelta(ang, a0));
                float halfW = 0.012f + LinHash(i * 5 + 7) * 0.02f;
                if (da > halfW) continue;
                float len = R * (0.40f + LinHash(i * 7 + 13) * 0.55f);
                if (dist > len) continue;
                a = Mathf.Max(a, (1f - dist / len) * (0.45f + LinHash(i * 11 + 5) * 0.4f));
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>拳路爆星（近战重击/突进）：水平直线冲击轨迹（前亮后淡）+ 前端爆裂星
        /// （4 短芒 + 白核），日漫重击符号。</summary>
        private static float MangaPunchStarAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float R = (w - 1) * 0.5f;
            float a = 0f;
            // 冲击轨迹：右向水平线（从 -0.45R 到 +0.5R），前粗后细
            float t = (dx + R * 0.45f) / (R * 0.95f);
            if (t >= 0f && t <= 1f && Mathf.Abs(dy) < R * 0.05f)
            {
                float th = R * (0.10f - t * 0.05f);
                float lineA = Mathf.Clamp01(th + 0.5f - Mathf.Abs(dy));
                a = Mathf.Max(a, lineA * (0.4f + t * 0.55f));
            }
            // 前端爆裂星（白核 + 8 短芒，位于 +0.5R）
            float sx = cx + R * 0.50f, sy = cy;
            float sd = Mathf.Sqrt((x - sx) * (x - sx) + (y - sy) * (y - sy));
            if (sd < R * 0.12f) a = Mathf.Max(a, 1f);
            if (sd > R * 0.12f && sd < R * 0.30f)
            {
                float ang = Mathf.Atan2(y - sy, x - sx);
                const int m = 8;
                for (int i = 0; i < m; i++)
                {
                    float a0 = i * Mathf.PI / 4f + Mathf.PI / 8f;
                    float da = Mathf.Abs(AngDelta(ang, a0));
                    float halfW = 0.07f;
                    if (da <= halfW)
                        a = Mathf.Max(a, (1f - da / halfW) * (1f - (sd - R * 0.12f) / (R * 0.18f)));
                }
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>碎裂纹（护盾破/重创）：中心星形白核 + 6 条放射主裂纹（曲折）+ 10 条
        /// 次级裂纹 + 边缘碎片点，日漫"咔啦"碎裂符号。</summary>
        private static float MangaShatterAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float R = (w - 1) * 0.5f;
            float ang = Mathf.Atan2(dy, dx);
            float a = 0f;
            // 中心星形白核
            if (dist < R * 0.16f) a = Mathf.Max(a, 1f);
            // 6 条放射主裂纹（两段折线，线宽 1.6px）
            for (int i = 0; i < 6; i++)
            {
                float a0 = i * Mathf.PI / 3f + LinHash(i + 5) * 0.25f;
                float midR = R * (0.40f + LinHash(i * 3 + 1) * 0.18f);
                float endR = R * (0.80f + LinHash(i * 7 + 9) * 0.18f);
                float mx = cx + Mathf.Cos(a0 + LinHash(i * 5 + 3) * 0.22f) * midR;
                float my = cy + Mathf.Sin(a0 + LinHash(i * 5 + 3) * 0.22f) * midR;
                a = Mathf.Max(a, SegGlow(x, y, cx, cy, mx, my, 1.6f));
                a = Mathf.Max(a, SegGlow(x, y, mx, my, cx + Mathf.Cos(a0) * endR, cy + Mathf.Sin(a0) * endR, 1.2f) * 0.8f);
            }
            // 10 条次级裂纹（短放射，线宽 1px）
            for (int i = 0; i < 10; i++)
            {
                float a0 = i * Mathf.PI / 5f + LinHash(i + 17) * 0.3f;
                float len = R * (0.42f + LinHash(i * 9 + 23) * 0.30f);
                a = Mathf.Max(a, SegGlow(x, y, cx, cy, cx + Mathf.Cos(a0) * len, cy + Mathf.Sin(a0) * len, 1f) * 0.5f);
            }
            // 边缘碎片点（放射末梢小三角点）
            for (int i = 0; i < 8; i++)
            {
                float a0 = i * Mathf.PI / 4f + LinHash(i * 13 + 31) * 0.4f;
                float fr = R * (0.86f + LinHash(i * 17 + 37) * 0.10f);
                float fx = cx + Mathf.Cos(a0) * fr, fy = cy + Mathf.Sin(a0) * fr;
                float fd = Mathf.Sqrt((x - fx) * (x - fx) + (y - fy) * (y - fy));
                if (fd < 2.2f) a = Mathf.Max(a, 0.9f - fd * 0.3f);
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>光束核心（元气弹/光束大招）：纵向高能光柱（白核 + 中层亮 + 外层淡）
        /// + 两侧锯齿光翼 + 上下收束尖端，日漫光束冲击符号。</summary>
        private static float MangaBeamAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx;
            float dy = y - cy;
            float R = (w - 1) * 0.5f;
            float a = 0f;
            // 主光柱（纵向窄条，宽度 0.22R，中心白核）
            float wHalf = R * 0.11f;
            float core = Mathf.Clamp01(wHalf + 0.8f - Mathf.Abs(dx));
            if (core > 0f)
            {
                float fade = 1f - Mathf.Clamp01(Mathf.Abs(dy) / (h * 0.48f));
                a = Mathf.Max(a, core * (0.35f + 0.65f * fade));
            }
            // 白炽核（更窄更亮）
            float hot = Mathf.Clamp01(wHalf * 0.42f + 0.5f - Mathf.Abs(dx));
            if (hot > 0f) a = Mathf.Max(a, hot);
            // 两侧锯齿光翼（3 段阶梯，离柱越远越短）
            for (int i = 0; i < 3; i++)
            {
                float wingW = R * (0.34f + i * 0.12f);
                float wLen = h * (0.30f + i * 0.13f);
                float xNear = cx + wHalf + wingW * 0.55f;
                float xFar = cx + wHalf + wingW;
                float yTop = cy + wLen, yBot = cy - wLen;
                a = Mathf.Max(a, SegGlow(x, y, xNear, yTop, xFar, yTop, 1.6f) * 0.55f);
                a = Mathf.Max(a, SegGlow(x, y, xNear, yBot, xFar, yBot, 1.6f) * 0.55f);
                a = Mathf.Max(a, SegGlow(x, y, xFar, yTop, xFar, yBot, 1.6f) * 0.55f);
            }
            // 上下收束尖端（锥形）
            if (Mathf.Abs(dx) < R * 0.16f)
            {
                float tipLen = h * 0.42f;
                float tFade = Mathf.Clamp01(1f - Mathf.Abs(dy) / tipLen);
                a = Mathf.Max(a, tFade * 0.6f);
            }
            return Mathf.Clamp01(a);
        }


        // ---- v0.18.74 中式重生成图元函数 ----

    }
}
