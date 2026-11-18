// ============================================================
// 文件: CombatFxArt.Shapes.cs
// 归属: CombatFxArt（程序化战斗图元工厂）
// 职责: 通用几何与元素形态 alpha 函数、斩击/剑气/闪电
// 说明: 由原 CombatFxArt.cs 按职责拆分，方法体与行为未改动。
// ============================================================
using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Combat.Fx
{
    internal static partial class CombatFxArt
    {
        // ---------------------------------------------------------- 图元 --

        /// <summary>五角星：尖角半径 r，谷底半径 0.62r，硬边。</summary>
        private static float Star5At(int x, int y, int w, int h, float r)
        {
            float cx = (w - 1) * 0.5f;
            float cy = (h - 1) * 0.5f;
            float dx = x - cx;
            float dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            if (dist > r) return 0f;
            float theta = Mathf.Atan2(dy, dx) + Mathf.PI / 2f; // 尖角朝上
            float sector = theta % (Mathf.PI * 2f / 5f);
            if (sector > Mathf.PI / 5f) sector -= Mathf.PI * 2f / 5f;
            if (sector < -Mathf.PI / 5f) sector += Mathf.PI * 2f / 5f;
            float rad = r * (0.62f + 0.38f * (1f - Mathf.Abs(sector) / (Mathf.PI / 5f)));
            return dist <= rad ? 1f : 0f;
        }

        /// <summary>菱形斜条（火花）：|dx|+|dy| 距离，边缘 1px 软。</summary>
        private static float Diamond(int x, int y, int w, int h, float t)
        {
            float dx = Mathf.Abs(x - (w - 1) * 0.5f);
            float dy = Mathf.Abs(y - (h - 1) * 0.5f);
            return Mathf.Clamp01(t + 0.5f - (dx + dy));
        }

        /// <summary>细长斜条（火花）：绕中心 45° 的窄矩形。</summary>
        private static float Bar(int x, int y, int w, int h, float half)
        {
            float dx = x - (w - 1) * 0.5f;
            float dy = y - (h - 1) * 0.5f;
            float ux = (dx + dy) * 0.7071f; // 旋转 45°
            float uy = (-dx + dy) * 0.7071f;
            float len = (Mathf.Max(w, h) - 1) * 0.5f;
            if (Mathf.Abs(uy) > len * 0.98f) return 0f;
            return Mathf.Clamp01(half + 0.5f - Mathf.Abs(ux));
        }

        /// <summary>确定性随机斑点（碎石）：hash 阈值。</summary>
        private static float Hash(int x, int y, int seed, float threshold)
        {
            float h = Mathf.Sin(x * 12.9898f + y * 78.233f + seed * 37.719f) * 43758.5453f;
            h = h - Mathf.Floor(h);
            return h < threshold ? 1f : 0f;
        }

        /// <summary>软圆斑：径向渐隐。</summary>
        private static float SoftDot(int x, int y, int w, int h, float r)
        {
            float dx = x - (w - 1) * 0.5f;
            float dy = y - (h - 1) * 0.5f;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            return Mathf.Clamp01(1f - dist / r);
        }

        /// <summary>圆环：d ∈ [r*inner, r*outer]，边缘 1px 软。</summary>
        private static float Ring(int x, int y, int w, int h, float r, float inner, float outer)
        {
            float dx = x - (w - 1) * 0.5f;
            float dy = y - (h - 1) * 0.5f;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float lo = r * inner;
            float hi = r * outer;
            if (dist < lo - 1f || dist > hi) return 0f;
            if (dist < lo) return dist - (lo - 1f);
            if (dist > hi - 1f) return hi - dist;
            return 1f;
        }

        /// <summary>v0.48.4 漫画小爆星（命中/爆点通用）：小亮核 + 8 根长短交错的锥形芒
        /// （根部宽、尖端收针）。原 0.42R 大白核在 64px 下会变成"太阳/齿轮"，已按爆星重绘。</summary>
        private static float MiniBurstAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float R = (w - 1) * 0.5f;
            if (dist > R) return 0f;
            // 亮核：0.18R 内实白，0.18~0.28R 柔和收边
            float a = Mathf.Clamp01((R * 0.28f - dist) / (R * 0.10f));
            // 8 根锥形芒（长短交错）：根部宽、尖端收针
            float ang = Mathf.Atan2(dy, dx);
            float rs = R * 0.12f;
            for (int i = 0; i < 8; i++)
            {
                float re = (i & 1) == 0 ? R * 0.95f : R * 0.70f;
                if (dist < rs || dist > re) continue;
                float t = (dist - rs) / Mathf.Max(0.001f, re - rs);
                float halfW = 0.16f * (1f - 0.80f * t);
                float da = Mathf.Abs(AngDelta(ang, i * Mathf.PI * 0.25f));
                if (da > halfW) continue;
                a = Mathf.Max(a, (1f - da / halfW) * (1f - t) * 0.95f);
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>v0.48.4 星闪：四根主轴尖芒（根部宽、尖端收针）+ 四根 45° 短芒 + 亮核柔晕。
        /// 替换原 9×9 的粗糙十字（4 像素线在放大后就是一个"叉"），48×48 下才是正常的动漫星闪。</summary>
        private static float MangaGlintAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float R = (w - 1) * 0.5f;
            if (dist > R) return 0f;
            float ang = Mathf.Atan2(dy, dx);
            float a = 0f;
            // 四根主轴长芒：根部宽、尖端收针（带柔和的径向衰减）
            for (int i = 0; i < 4; i++)
            {
                float a0 = i * Mathf.PI * 0.5f;
                float da = Mathf.Abs(AngDelta(ang, a0));
                float taper = 0.075f * (0.30f + 0.70f * (1f - dist / R));
                if (taper <= 1e-4f || da > taper) continue;
                float radial = Mathf.SmoothStep(0f, 1f, 1f - dist / R);
                a = Mathf.Max(a, (1f - da / taper) * radial);
            }
            // 四根 45° 短芒（增加层次，不抢主轴）
            for (int i = 0; i < 4; i++)
            {
                float a0 = (i + 0.5f) * Mathf.PI * 0.5f;
                float da = Mathf.Abs(AngDelta(ang, a0));
                float taper = 0.055f * (0.25f + 0.75f * (1f - dist / (R * 0.58f)));
                if (taper <= 1e-4f || da > taper) continue;
                a = Mathf.Max(a, (1f - da / taper) * 0.55f);
            }
            // 亮核 + 柔光晕
            a = Mathf.Max(a, Mathf.Clamp01(1f - dist / (R * 0.14f)));
            a = Mathf.Max(a, 0.22f * Mathf.Clamp01(1f - dist / (R * 0.50f)));
            return Mathf.Clamp01(a);
        }

        /// <summary>奥术光膜护盾（v0.19.5，奥术护盾观感）：
        /// 内部≈0.12 淡光膜（透明不遮人）→ 0.78~1.0 光边渐强到 0.6 → 外缘 1.18 处微晕渐隐。
        /// 圆形罩全身，替代原网格贴图护盾（shield_* 网格观感不符大众认知）。</summary>
        private static float ArcaneShieldAt(int x, int y, int w, int h)
        {
            float dx = x - (w - 1) * 0.5f;
            float dy = y - (h - 1) * 0.5f;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float nd = dist / ((w - 1) * 0.5f);   // 0 中心 ~ 1 边缘
            if (nd > 1.18f) return 0f;
            if (nd < 0.78f) return 0.12f;                                   // 内部淡膜
            if (nd < 1.0f) return 0.12f + 0.48f * (nd - 0.78f) / 0.22f;    // 光边渐强
            return 0.60f * (1.18f - nd) / 0.18f;                            // 外缘微晕渐隐
        }

        // ---------------------------------------------------------- 元素细分图元（v0.19.8）--

        /// <summary>水波：内外双圈扩散环 + 少量水珠点（水系意象，圆形扩散不旋转）。</summary>
        private static float WaterWaveAt(int x, int y, int w, int h)
        {
            float dx = x - (w - 1) * 0.5f;
            float dy = y - (h - 1) * 0.5f;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float nd = dist / ((w - 1) * 0.5f);
            // 外圈（0.62~0.95）+ 内圈（0.30~0.45）扩散环，柔边
            float a = 0f;
            if (nd > 0.62f && nd < 0.95f) a = 0.7f * Mathf.Min(1f, 0.95f - nd) * Mathf.Min(1f, nd - 0.62f) * 9f;
            if (nd > 0.30f && nd < 0.45f) a = Mathf.Max(a, 0.5f * Mathf.Min(1f, 0.45f - nd) * Mathf.Min(1f, nd - 0.30f) * 9f);
            // 水珠点
            if (nd < 0.22f) { float s = Mathf.Sin(x * 7.31f + y * 13.7f) * 0.5f + 0.5f; if (s > 0.75f) a = Mathf.Max(a, 0.4f); }
            return Mathf.Clamp01(a);
        }

        /// <summary>风刃：双交叉弧形刃（绕中心 45° 双弧，风系切割意象）。</summary>
        private static float WindBladeAt(int x, int y, int w, int h)
        {
            float dx = x - (w - 1) * 0.5f;
            float dy = y - (h - 1) * 0.5f;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            if (dist > (w - 1) * 0.48f) return 0f;
            // 双弧：|dx|≈|dy| 斜带（两条 45° 交叉弧）
            float u = Mathf.Abs(dx - dy);
            float v = Mathf.Abs(dx + dy);
            float a = 0f;
            // 弧带 1
            if (u < 2.6f && dist > 4f) a = Mathf.Max(a, 1f - u / 2.6f);
            // 弧带 2（垂直交叉）
            if (v < 2.6f && dist > 4f) a = Mathf.Max(a, 1f - v / 2.6f);
            // 边缘柔化
            float edge = (w - 1) * 0.48f - dist;
            if (edge < 2f) a *= Mathf.Clamp01(edge);
            return Mathf.Clamp01(a * 0.9f);
        }

        /// <summary>雷闪：主锯齿闪电（Z 字形折线，雷系击穿意象）。</summary>
        private static float ThunderBoltAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f;
            float cy = (h - 1) * 0.5f;
            float t = (x - cx) / (w - 1) * 2f;      // -1~1
            float yy = (y - cy) / (h - 1) * 2f;     // -1~1
            // 主闪电：x 从 -0.3 到 0.3 的锯齿折线，粗 1.6px
            float a = 0f;
            float target = 0.5f * Mathf.Sin(t * 9f + 1.3f) * Mathf.Clamp01(1f - Mathf.Abs(t) * 1.5f);
            if (Mathf.Abs(t) < 0.45f)
            {
                float d = Mathf.Abs(yy - target);
                if (d < 0.08f) a = Mathf.Max(a, 1f - d / 0.08f);
            }
            // 分支小叉
            float bt = 0.22f;
            if (Mathf.Abs(t - bt) < 0.1f)
            {
                float d = Mathf.Abs(yy - (target + 0.28f));
                if (d < 0.05f) a = Mathf.Max(a, 1f - d / 0.05f);
            }
            if (Mathf.Abs(t + bt) < 0.1f)
            {
                float d = Mathf.Abs(yy - (target - 0.28f));
                if (d < 0.05f) a = Mathf.Max(a, 1f - d / 0.05f);
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>土块：碎石岩块（随机斑点团，土系厚重意象）。</summary>
        private static float EarthRockAt(int x, int y, int w, int h)
        {
            float dx = x - (w - 1) * 0.5f;
            float dy = y - (h - 1) * 0.5f;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            if (dist > (w - 1) * 0.46f) return 0f;
            // 主体圆团 + 棱角（用菱形距离）
            float q = Mathf.Abs(dx) + Mathf.Abs(dy);
            float a = Mathf.Clamp01(1f - q / ((w - 1) * 0.46f));
            if (a < 0.05f) return 0f;
            // 岩缝（暗线）：q≈某值的窄缝
            float crack = Mathf.Abs(q - (w - 1) * 0.28f);
            if (crack < 1.2f) a *= 0.35f;
            return Mathf.Clamp01(a * 0.85f);
        }

        /// <summary>金属斩刃：月牙金属刃弧（金系锐利意象，与御剑 Blade 区分：更宽弧刃）。</summary>
        private static float MetalSlashAt(int x, int y, int w, int h)
        {
            float dx = x - (w - 1) * 0.5f;
            float dy = y - (h - 1) * 0.5f;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            // 月牙弧：半径带 + 角度带
            if (dist < 6f || dist > (w - 1) * 0.48f) return 0f;
            float ang = Mathf.Atan2(dy, dx);       // -π~π
            float a = 0f;
            // 主弧：角度在 [0.15π, 0.62π]（右上方月牙）
            if (ang > 0.15f * Mathf.PI && ang < 0.62f * Mathf.PI)
            {
                float edge = Mathf.Min(dist - 6f, (w - 1) * 0.48f - dist);
                a = Mathf.Clamp01(edge / 3f) * 0.95f;
            }
            return a;
        }

        /// <summary>圣光：竖向光柱 + 顶部光环（光明系神圣意象）。</summary>
        private static float HolyLightAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f;
            float dx = x - cx;
            float dy = y - (h - 1) * 0.5f;
            float a = 0f;
            // 光柱（中央窄带，纵向渐隐）
            if (Mathf.Abs(dx) < 4f)
            {
                float v = Mathf.Clamp01((h - 1) * 0.48f - Mathf.Abs(dy)) / ((h - 1) * 0.48f);
                a = Mathf.Max(a, (1f - Mathf.Abs(dx) / 4f) * v * 0.9f);
            }
            // 顶部光环（半径 8~13 的圆环）
            float dist = Mathf.Sqrt(dx * dx + (dy + (h - 1) * 0.42f) * (dy + (h - 1) * 0.42f));
            if (dist > 7f && dist < 13f)
            {
                float edge = Mathf.Min(dist - 7f, 13f - dist);
                a = Mathf.Max(a, Mathf.Clamp01(edge / 2.5f) * 0.8f);
            }
            return Mathf.Clamp01(a);
        }

        /// <summary>暗影波：中心暗核 + 外扩暗波（黑暗系吞噬意象，圆形扩散）。</summary>
        private static float ShadowWaveAt(int x, int y, int w, int h)
        {
            float dx = x - (w - 1) * 0.5f;
            float dy = y - (h - 1) * 0.5f;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float nd = dist / ((w - 1) * 0.5f);
            if (nd > 1.0f) return 0f;
            float a = 0f;
            // 暗核（中心实心，柔和）
            if (nd < 0.28f) a = 0.95f * (1f - nd / 0.28f);
            // 外扩波环（0.45~0.85 双环）
            if (nd > 0.45f && nd < 0.60f) a = Mathf.Max(a, 0.6f * Mathf.Min(1f, 0.60f - nd) * 8f);
            if (nd > 0.68f && nd < 0.85f) a = Mathf.Max(a, 0.4f * Mathf.Min(1f, 0.85f - nd) * 8f);
            return Mathf.Clamp01(a);
        }

        // ---------------------------------------------------------- 战斗动作图元（v0.18.70）--

        /// <summary>确定性线性 hash（[0,1)）。</summary>
        private static float LinHash(int seed)
        {
            float h = Mathf.Sin(seed * 12.9898f + 78.233f) * 43758.5453f;
            h = h - Mathf.Floor(h);
            return h;
        }

        /// <summary>点到线段距离。</summary>
        private static float SegDist(int x, int y, float ax, float ay, float bx, float by)
        {
            float px = x, py = y;
            float abx = bx - ax, aby = by - ay;
            float len2 = abx * abx + aby * aby;
            float t = len2 < 0.0001f ? 0f : Mathf.Clamp01(((px - ax) * abx + (py - ay) * aby) / len2);
            float cx = ax + abx * t, cy = ay + aby * t;
            float dx = px - cx, dy = py - cy;
            return Mathf.Sqrt(dx * dx + dy * dy);
        }

        /// <summary>月牙剑弧（御剑横扫）：环形段（角度扇区 ±0.55rad），旋转交给粒子。
        /// v0.27.60 漫画化：主弧带更厚（亮芯+外晕双层）+ 弧尾带 3 根速度短线。</summary>
        private static float SlashAt(int x, int y, int w, int h)
        {
            float cx = (w - 1) * 0.5f, cy = (h - 1) * 0.5f;
            float dx = x - cx, dy = y - cy;
            float dist = Mathf.Sqrt(dx * dx + dy * dy);
            float r = (w - 1) * 0.5f * 0.78f;
            float lo = r * 0.42f, hi = r * 0.72f;
            // v0.48.4：线条宽度按分辨率等比放大（设计稿 33px），提分辨率后世界线宽不变
            float s = (w - 1) / 32f;
            if (dist < lo - s || dist > hi) return 0f;
            float a = Mathf.Atan2(dy, dx);
            if (a < -0.55f || a > 0.55f) return 0f;   // 弧段朝右，旋转/翻转由粒子控制
            // 亮芯（内半）+ 外晕（外半，漫画双层弧）
            float alpha = 1f;
            if (dist < lo) alpha = (dist - (lo - s)) / s;
            if (dist > hi - s) alpha = (hi - dist) / s;
            float arcMid = r * 0.57f;
            float coreB = Mathf.Clamp01(1f - Mathf.Abs(dist - arcMid) / (r * 0.10f));
            alpha = alpha * (0.45f + 0.55f * coreB);
            // 两端渐隐
            float edge = Mathf.Abs(a) > 0.42f ? (0.55f - Mathf.Abs(a)) / 0.13f : 1f;
            float ret = alpha * Mathf.Clamp01(edge);
            // 弧尾速度线（右下角 3 根短斜线，漫画斩击尾迹）
            for (int i = 0; i < 3; i++)
            {
                float sx = cx + r * 0.62f + i * r * 0.06f;
                float sy = cy + r * 0.40f - i * r * 0.12f;
                ret = Mathf.Max(ret, SegGlow(x, y, sx, sy, sx + r * 0.18f + i * r * 0.05f, sy, 1.3f * s) * 0.6f);
            }
            return Mathf.Clamp01(ret);
        }

        /// <summary>飞剑/剑气（长菱形条）：|dx|+3|dy| 窄条，两端尖。</summary>
        private static float BladeAt(int x, int y, int w, int h)
        {
            float dx = Mathf.Abs(x - (w - 1) * 0.5f);
            float dy = Mathf.Abs(y - (h - 1) * 0.5f);
            float t = (w - 1) * 0.5f;
            return Mathf.Clamp01(t + 0.8f - (dx + 3f * dy));
        }

        /// <summary>锯齿闪电（横向折线）：4 段确定性折点，线宽 1.4px。
        /// v0.27.60 漫画化：主干加粗（亮芯 1.6px + 外晕 3px）+ 中段 2 个闪电分支叉。</summary>
        private static float ZapAt(int x, int y, int w, int h)
        {
            float cy = (h - 1) * 0.5f;
            // v0.48.4：线宽按分辨率等比放大（设计稿 13px 高），避免提分辨率后细成一条看不见的线
            float s = (h - 1) / 12f;
            float x0 = 0f, y0 = cy;
            float amp = (h - 1) * 0.5f - 1.5f * s;
            float seg = (w - 1) / 4f;
            float min = 10f * s;
            float coreMin = 10f * s;
            for (int i = 1; i <= 4; i++)
            {
                float nx = seg * i;
                float ny = cy + (LinHash(i * 7 + 13) - 0.5f) * 2f * amp * (i == 4 ? 0.2f : 1f);
                min = Mathf.Min(min, SegDist(x, y, x0, y0, nx, ny));
                coreMin = Mathf.Min(coreMin, SegDist(x, y, x0, y0, nx, ny));
                // 中段分支叉（第 2、3 段各出一条斜叉）
                if (i == 2 || i == 3)
                {
                    float bx = (x0 + nx) * 0.5f;
                    float by = (y0 + ny) * 0.5f;
                    float dir = (LinHash(i * 3 + 5) - 0.5f) > 0f ? 1f : -1f;
                    float ex = bx + seg * 0.4f;
                    float ey = by + dir * amp * 1.1f;
                    min = Mathf.Min(min, SegDist(x, y, bx, by, ex, ey));
                }
                x0 = nx; y0 = ny;
            }
            if (min > 3f * s) return 0f;
            // 亮芯 + 外晕双层
            float glow = Mathf.Clamp01(1f - min / (3f * s));
            float coreA = coreMin <= 1.6f * s ? 1f : Mathf.Clamp01(1.6f - (coreMin - 1.6f * s) * 0.4f / s);
            return Mathf.Clamp01(glow * 0.35f + coreA * 0.8f);
        }

        /// <summary>地面放射裂纹：中心 6 条射线（角度 hash 抖动，线长 11~19px）。
        /// v0.27.60 漫画化：主干 6 条带毛刺分叉 + 中心裂核，裂纹更锐利。</summary>
    }
}
