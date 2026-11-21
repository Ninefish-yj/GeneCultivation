// ============================================================
// 文件: CombatFxArt.Detailed.Weapons.cs
// 归属: CombatFxArt（程序化战斗图元工厂）
// 职责: 160px 精细兵器/动作图元（设计基准 128）：枪刺/弓张/锤击/匕首连击/鞭击/锁链钩/盾击/剑雨
// 说明: 兵刃 = 双线杆身 + 分面刃身 + 刃缘高光 + 缠绕纹；动作 = 兵刃 + 速度线 + 冲击碎屑。
// ============================================================
using System;
using UnityEngine;

namespace Code.Combat.Fx
{
    internal static partial class CombatFxArt
    {
        /// <summary>枪刺：斜向长枪（杆身双线 + 缠绕握把 + 分面枪头 + 护环 + 尾部速度线）。</summary>
        private static Sprite MakeDetailedSpearThrust(int w, int h)
        {
            float ax = w * 0.07f, ay = h * 0.08f;
            float bx = w * 0.95f, by = h * 0.93f;
            float vx = bx - ax, vy = by - ay;
            float len = Mathf.Sqrt(vx * vx + vy * vy);
            float ux = vx / len, uy = vy / len;
            return MakeDetailed(w, h, (x, y) =>
            {
                float s = ((x - ax) * ux + (y - ay) * uy) / len;      // 0..1 沿枪身
                float q = -(x - ax) * uy + (y - ay) * ux;             // 像素横向偏移
                float a = 0f;
                if (s > 0.08f && s < 0.88f)
                {
                    a = Mathf.Max(a, DBand(q, 0f, 1.7f) * 0.95f);                      // 杆芯
                    a = Mathf.Max(a, Mathf.Clamp01(1f - (Mathf.Abs(q) - 1.7f) / 1.4f) * 0.35f); // 外晕
                    if (s > 0.16f && s < 0.34f && Mathf.Abs(q) < 3.8f)
                    {
                        float wrap = Mathf.Repeat(s * 46f + q * 0.22f, 1f);
                        if (wrap < 0.30f) a = Mathf.Max(a, 0.80f);                     // 缠绕握把
                    }
                }
                // 枪头：菱形刃（中脊 + 刃缘）
                if (s > 0.82f)
                {
                    float t = Mathf.Clamp01((s - 0.82f) / 0.18f);
                    float hw = 5.8f * (1f - t);
                    if (Mathf.Abs(q) < hw)
                    {
                        a = Mathf.Max(a, 0.85f);
                        a = Mathf.Max(a, DBand(q, 0f, 0.9f));
                        a = Mathf.Max(a, DBand(Mathf.Abs(q), hw * 0.92f, 0.9f));
                    }
                }
                // 护环
                if (Mathf.Abs(s - 0.82f) < 0.016f && Mathf.Abs(q) < 6.2f)
                    a = Mathf.Max(a, 0.92f);
                // 尾部速度线
                for (int i = 0; i < 3; i++)
                {
                    float off = 6f + i * 4f;
                    if (s > 0.10f && s < 0.55f)
                        a = Mathf.Max(a, Mathf.Clamp01(1f - Mathf.Abs(q - off) / 1.1f) * 0.42f * (0.55f - s));
                }
                // 枪尖冲击星
                float tdx = x - w * 0.95f, tdy = y - h * 0.93f;
                float td = Mathf.Sqrt(tdx * tdx + tdy * tdy);
                if (td < 10f)
                {
                    float k = Mathf.Abs(Mathf.Cos(Mathf.Atan2(tdy, tdx) * 4f));
                    a = Mathf.Max(a, Mathf.Clamp01(1f - td / 10f) * Mathf.Clamp01(k * 1.6f - 0.2f) * 0.80f);
                }
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>弓张：反曲弓身双线 + 拉满的弓弦 V + 搭箭 + 箭羽 + 弦后速度线。</summary>
        private static Sprite MakeDetailedBowDraw(int w, int h)
        {
            return MakeDetailed(w, h, (x, y) =>
            {
                float u = (x + 0.5f) / w, v = (y + 0.5f) / h;
                float a = 0f;
                // 弓身：抛物线弯梁（中段最弯，两端回收）
                if (v > 0.10f && v < 0.90f)
                {
                    float bend = 1f - Mathf.Pow((v - 0.5f) / 0.40f, 2f);
                    float arcX = 0.325f - 0.175f * Mathf.Clamp01(bend);
                    float off = Mathf.Abs(u - arcX);
                    float th = 0.011f * (0.65f + 0.35f * Mathf.Clamp01(bend));
                    a = Mathf.Max(a, DBand(off, 0f, th) * 0.95f);
                    a = Mathf.Max(a, DBand(off, th * 0.72f, th * 0.34f) * 0.55f);     // 木纹亮边
                    // 弓梢外翻小弯
                    if ((v < 0.16f || v > 0.84f) && off < 0.030f)
                        a = Mathf.Max(a, 0.85f);
                }
                // 弓弦（两条拉满的斜线）
                float sx = 0.470f, sy = 0.500f;
                float d1 = SegDist(x, y, 0.300f * w, 0.150f * h, sx * w, sy * h);
                float d2 = SegDist(x, y, 0.300f * w, 0.850f * h, sx * w, sy * h);
                a = Mathf.Max(a, Mathf.Clamp01(1f - Mathf.Min(d1, d2) / 0.85f) * 0.90f);
                // 箭杆
                float dArrow = SegDist(x, y, sx * w, sy * h, 0.905f * w, sy * h);
                a = Mathf.Max(a, Mathf.Clamp01(1f - dArrow / 1.2f) * 0.95f);
                // 箭头
                if (u > 0.905f && u < 0.985f && Mathf.Abs(v - 0.5f) < 0.030f * (1f - (u - 0.905f) / 0.08f))
                    a = Mathf.Max(a, 0.95f);
                // 箭羽（三道斜短线）
                for (int i = 0; i < 3; i++)
                {
                    float fx = (0.487f + i * 0.014f) * w;
                    float fy = (0.5f + (i - 1) * 0.020f) * h;
                    float dd = SegDist(x, y, fx, fy, fx + 0.020f * w, fy + 0.016f * h);
                    a = Mathf.Max(a, Mathf.Clamp01(1f - dd / 1.3f) * 0.85f);
                }
                // 弦后速度线
                for (int i = 0; i < 3; i++)
                {
                    float ly = (0.455f + i * 0.045f) * h;
                    if (x > 0.10f * w && x < 0.30f * w)
                        a = Mathf.Max(a, Mathf.Clamp01(1f - Mathf.Abs(y - ly) / 0.9f) * 0.40f);
                }
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>锤击：斜置方头重锤（分面 + 束带 + 铆钉 + 缠柄） + 落点冲击环/裂纹/碎屑。</summary>
        private static Sprite MakeDetailedHammerSmash(int w, int h)
        {
            float ang = -0.38f;
            float ca = Mathf.Cos(ang), sa = Mathf.Sin(ang);
            float hcx = w * 0.68f, hcy = h * 0.72f;
            float hx = w * 0.185f, hy = h * 0.095f, rad = 7f;
            float ix = w * 0.17f, iy = h * 0.18f;
            float[] crackAng = { 0.15f, 0.85f, 1.55f, 2.25f, 2.95f };
            float[] crackLen = { 16f, 22f, 14f, 20f, 12f };
            return MakeDetailed(w, h, (x, y) =>
            {
                float a = 0f;
                // 锤头：旋转圆角矩形
                float lx = (x - hcx) * ca + (y - hcy) * sa;
                float ly = -(x - hcx) * sa + (y - hcy) * ca;
                float qx = Mathf.Abs(lx) - (hx - rad);
                float qy = Mathf.Abs(ly) - (hy - rad);
                float outside = Mathf.Sqrt(Mathf.Max(qx, 0f) * Mathf.Max(qx, 0f)
                                         + Mathf.Max(qy, 0f) * Mathf.Max(qy, 0f))
                              + Mathf.Min(Mathf.Max(qx, qy), 0f) - rad;
                if (outside < 0f)
                {
                    float body = Mathf.Clamp01(-outside / 1.4f);
                    float facet = ly < 0f ? 1.0f : 0.62f;
                    if (Mathf.Abs(lx) < 3.2f) body *= 0.55f;                 // 中缝束带阴影
                    a = Mathf.Max(a, body * facet * 0.90f);
                    a = Mathf.Max(a, Mathf.Clamp01((outside + 2.2f) / 2.2f) * 0.85f); // 外缘高光
                    // 四颗铆钉
                    for (int i = -1; i <= 1; i += 2)
                    {
                        for (int j = -1; j <= 1; j += 2)
                        {
                            float rx = i * hx * 0.60f, ry = j * hy * 0.45f;
                            if (Mathf.Abs(lx - rx) + Mathf.Abs(ly - ry) < 3.6f)
                                a = Mathf.Max(a, 0.95f);
                        }
                    }
                }
                // 锤柄（锥形）
                float dh = SegDist(x, y, hcx - hx, hcy + hy, ix, iy);
                float tH = Mathf.Clamp01((x - ix) / Mathf.Max(1f, hcx - hx - ix));
                a = Mathf.Max(a, Mathf.Clamp01(1f - dh / (2.4f + 2.4f * tH)) * 0.90f);
                // 缠柄纹
                float rs = ((x - ix) + (y - iy)) * 0.5f;
                if (Mathf.Repeat(rs * 0.55f, 1f) < 0.22f && dh < 3.4f)
                    a = Mathf.Max(a, 0.85f);
                // 落点冲击环
                float ir = Mathf.Sqrt((x - ix) * (x - ix) + (y - iy) * (y - iy));
                a = Mathf.Max(a, DBand(ir, 24f, 2.2f) * 0.70f);
                a = Mathf.Max(a, DBand(ir, 36f, 1.6f) * 0.40f);
                // 放射裂纹
                for (int i = 0; i < crackAng.Length; i++)
                {
                    float ex = ix + Mathf.Cos(crackAng[i]) * crackLen[i];
                    float ey = iy + Mathf.Sin(crackAng[i]) * crackLen[i];
                    float dc = SegDist(x, y, ix, iy, ex, ey);
                    a = Mathf.Max(a, Mathf.Clamp01(1f - dc / 1.1f) * 0.75f);
                }
                // 碎屑
                for (int i = 0; i < 6; i++)
                {
                    float ex = ix + Mathf.Cos(i * 1.047f + 0.3f) * (18f + i * 3f);
                    float ey = iy + Mathf.Sin(i * 1.047f + 0.3f) * (16f + i * 2.5f);
                    float q = Mathf.Abs(x - ex) + Mathf.Abs(y - ey);
                    if (q < 3.2f) a = Mathf.Max(a, 0.65f);
                }
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>匕首连击：三把交错匕首（分面刃 + 护手 + 缠绕柄） + 背景斩弧 + 交击火花。</summary>
        private static Sprite MakeDetailedDaggerCombo(int w, int h)
        {
            float[] ccx = { 0.28f, 0.62f, 0.46f };
            float[] ccy = { 0.30f, 0.44f, 0.70f };
            float[] cca = { -0.55f, 0.55f, 1.35f };
            float[] ccs = { 0.85f, 1.00f, 0.80f };
            return MakeDetailed(w, h, (x, y) =>
            {
                float a = 0f;
                // 背景三道斩弧
                DPolar(x, y, w, h, out float dx, out float dy, out float r, out float ang);
                for (int i = 0; i < 3; i++)
                {
                    float rr = 0.42f + i * 0.13f;
                    float rel = Mathf.Repeat(ang - (0.2f + i * 1.9f) + Mathf.PI, Mathf.PI * 2f) - Mathf.PI;
                    float span = 2.2f - i * 0.35f;
                    if (Mathf.Abs(rel) < span * 0.5f)
                    {
                        float fade = Mathf.Clamp01((span * 0.5f - Mathf.Abs(rel)) / 0.25f);
                        a = Mathf.Max(a, DBand(r, rr, 0.010f) * fade * 0.38f);
                    }
                }
                // 三把匕首
                for (int i = 0; i < 3; i++)
                {
                    float c = Mathf.Cos(cca[i]), s = Mathf.Sin(cca[i]);
                    float rx = x - ccx[i] * w, ry = y - ccy[i] * h;
                    float along = (rx * c + ry * s) / ccs[i];
                    float across = (-rx * s + ry * c) / ccs[i];
                    a = Mathf.Max(a, DBlade(along, across, 34f, 4.4f, 6.4f, 11f));
                }
                // 交击火花（中心十字星）
                float cdx = x - w * 0.47f, cdy = y - h * 0.48f;
                float cd = Mathf.Sqrt(cdx * cdx + cdy * cdy);
                if (cd < 16f)
                {
                    float k = Mathf.Abs(Mathf.Cos(Mathf.Atan2(cdy, cdx) * 4f));
                    a = Mathf.Max(a, Mathf.Clamp01(1f - cd / 16f) * Mathf.Clamp01(k * 1.8f - 0.3f) * 0.85f);
                }
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>鞭击：S 形九节鞭（宽度渐细） + 握把 + 两道拖影 + 鞭梢音爆星。</summary>
        private static Sprite MakeDetailedWhipLash(int w, int h)
        {
            float[] px = { 0.10f, 0.20f, 0.33f, 0.48f, 0.62f, 0.72f, 0.76f, 0.72f, 0.62f, 0.54f, 0.52f, 0.56f, 0.62f, 0.64f };
            float[] py = { 0.10f, 0.22f, 0.32f, 0.30f, 0.22f, 0.30f, 0.44f, 0.56f, 0.66f, 0.76f, 0.84f, 0.88f, 0.84f, 0.76f };
            return MakeDetailed(w, h, (x, y) =>
            {
                float a = 0f;
                int n = px.Length;
                for (int i = 0; i < n - 1; i++)
                {
                    float wgt = 1f - i / (float)(n - 1);
                    float d = SegDist(x, y, px[i] * w, py[i] * h, px[i + 1] * w, py[i + 1] * h);
                    float width = 1.0f + 4.4f * wgt * wgt;
                    a = Mathf.Max(a, Mathf.Clamp01(1f - d / width) * (0.55f + 0.45f * wgt));
                    // 拖影（右侧偏移）
                    float de = SegDist(x, y, px[i] * w + 9f, py[i] * h, px[i + 1] * w + 9f, py[i + 1] * h);
                    a = Mathf.Max(a, Mathf.Clamp01(1f - de / 1.1f) * 0.20f * wgt);
                }
                // 握把
                float hd = SegDist(x, y, px[0] * w, py[0] * h, px[1] * w, py[1] * h);
                a = Mathf.Max(a, Mathf.Clamp01(1f - hd / 5.2f) * 0.92f);
                // 握把缠纹
                float hs = ((x - px[0] * w) + (y - py[0] * h)) * 0.5f;
                if (hd < 5.2f && Mathf.Repeat(hs * 0.55f, 1f) < 0.24f) a = Mathf.Max(a, 0.85f);
                // 鞭梢音爆星 + 双环
                float tx = px[n - 1] * w, ty = py[n - 1] * h;
                float td = Mathf.Sqrt((x - tx) * (x - tx) + (y - ty) * (y - ty));
                if (td < 15f)
                {
                    float k = Mathf.Abs(Mathf.Cos(Mathf.Atan2(y - ty, x - tx) * 5f));
                    a = Mathf.Max(a, Mathf.Clamp01(1f - td / 15f) * Mathf.Clamp01(k * 1.7f - 0.35f) * 0.85f);
                }
                a = Mathf.Max(a, DBand(td, 11f, 1.0f) * 0.55f);
                a = Mathf.Max(a, DBand(td, 19f, 0.9f) * 0.30f);
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>锁链钩：八节链环（交替朝向）+ 三叉倒钩 + 钩尖火花。</summary>
        private static Sprite MakeDetailedChainHook(int w, int h)
        {
            int n = 8;
            float[] lx = new float[n];
            float[] ly = new float[n];
            float[] la = new float[n];
            for (int i = 0; i < n; i++)
            {
                float t = i / (n - 1f);
                lx[i] = (0.10f + 0.66f * t + 0.05f * Mathf.Sin(t * Mathf.PI)) * w;
                ly[i] = (0.12f + 0.70f * t - 0.06f * Mathf.Sin(t * Mathf.PI * 2f)) * h;
                float dxdt = 0.66f + 0.05f * Mathf.PI * Mathf.Cos(t * Mathf.PI);
                float dydt = 0.70f - 0.12f * Mathf.PI * Mathf.Cos(t * Mathf.PI * 2f);
                la[i] = Mathf.Atan2(dydt, dxdt) + (i % 2 == 0 ? Mathf.PI * 0.5f : 0f);
            }
            return MakeDetailed(w, h, (x, y) =>
            {
                float a = 0f;
                for (int i = 0; i < n; i++)
                {
                    float c = Mathf.Cos(la[i]), s = Mathf.Sin(la[i]);
                    float rx = x - lx[i], ry = y - ly[i];
                    float along = rx * c + ry * s;
                    float across = -rx * s + ry * c;
                    float e = Mathf.Sqrt((along / 7.4f) * (along / 7.4f) + (across / 4.0f) * (across / 4.0f));
                    a = Mathf.Max(a, DBand(e, 1f, 0.30f) * 0.95f);
                }
                // 钩身
                float hs = SegDist(x, y, lx[n - 1], ly[n - 1], 0.88f * w, 0.90f * h);
                a = Mathf.Max(a, Mathf.Clamp01(1f - hs / 3.0f) * 0.95f);
                // 三叉倒钩
                float b1 = SegDist(x, y, 0.88f * w, 0.90f * h, 0.955f * w, 0.845f * h);
                float b2 = SegDist(x, y, 0.955f * w, 0.845f * h, 0.870f * w, 0.805f * h);
                float b3 = SegDist(x, y, 0.88f * w, 0.90f * h, 0.815f * w, 0.955f * h);
                float b4 = SegDist(x, y, 0.815f * w, 0.955f * h, 0.760f * w, 0.885f * h);
                a = Mathf.Max(a, Mathf.Clamp01(1f - Mathf.Min(b1, b2) / 2.2f) * 0.95f);
                a = Mathf.Max(a, Mathf.Clamp01(1f - Mathf.Min(b3, b4) / 2.2f) * 0.95f);
                // 钩尖火花
                float td = Mathf.Sqrt((x - 0.88f * w) * (x - 0.88f * w) + (y - 0.90f * h) * (y - 0.90f * h));
                if (td < 12f)
                {
                    float k = Mathf.Abs(Mathf.Cos(Mathf.Atan2(y - 0.90f * h, x - 0.88f * w) * 4f));
                    a = Mathf.Max(a, Mathf.Clamp01(1f - td / 12f) * Mathf.Clamp01(k * 1.5f - 0.2f) * 0.75f);
                }
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>盾击：鸢形盾（分面盾面 + 双线盾缘 + 中央盾徽） + 左侧冲击裂纹/冲击环/速度线。</summary>
        private static Sprite MakeDetailedShieldBash(int w, int h)
        {
            return MakeDetailed(w, h, (x, y) =>
            {
                float u = (x + 0.5f) / w, v = (y + 0.5f) / h;
                float a = 0f;
                float t = Mathf.Clamp01((v - 0.18f) / 0.54f);
                float halfW = 0.19f * Mathf.Pow(t, 0.62f);
                float off = Mathf.Abs(u - 0.5f);
                if (v > 0.18f && v < 0.72f && off < halfW)
                {
                    a = Mathf.Max(a, 0.48f);
                    // 竖向分面（中央棱线）
                    a = Mathf.Max(a, Mathf.Clamp01(1f - off / (halfW * 0.55f + 0.001f)) * 0.26f);
                    // 双线盾缘
                    a = Mathf.Max(a, DBand(off, halfW - 0.006f, 0.012f) * 0.95f);
                    a = Mathf.Max(a, DBand(off, halfW * 0.72f, 0.008f) * 0.55f);
                }
                // 盾顶横梁
                if (Mathf.Abs(v - 0.715f) < 0.012f && off < 0.205f) a = Mathf.Max(a, 0.90f);
                // 中央盾徽（圆 + 环 + 十字）
                float bx = (u - 0.5f) / 0.060f, by = (v - 0.455f) / 0.060f;
                float br = Mathf.Sqrt(bx * bx + by * by);
                if (br < 1f) a = Mathf.Max(a, 0.92f);
                a = Mathf.Max(a, DBand(br, 1.28f, 0.16f) * 0.85f);
                if (Mathf.Abs(u - 0.5f) < 0.006f && Mathf.Abs(v - 0.455f) < 0.050f) a = Mathf.Max(a, 0.80f);
                // 左侧冲击裂纹（从盾左缘向内）
                float ix = 0.315f * w, iy = 0.470f * h;
                for (int i = 0; i < 4; i++)
                {
                    float ea = 0.35f + i * 0.55f;
                    float el = 10f + i * 2.5f;
                    float dc = SegDist(x, y, ix, iy, ix + Mathf.Cos(ea) * el, iy + Mathf.Sin(ea) * el);
                    a = Mathf.Max(a, Mathf.Clamp01(1f - dc / 1.0f) * 0.75f);
                }
                // 冲击环
                float ir = Mathf.Sqrt((x - ix) * (x - ix) + (y - iy) * (y - iy));
                a = Mathf.Max(a, DBand(ir, 20f, 1.6f) * 0.50f);
                a = Mathf.Max(a, DBand(ir, 30f, 1.2f) * 0.28f);
                // 盾后速度线
                for (int i = 0; i < 3; i++)
                {
                    float ly = (0.400f + i * 0.070f) * h;
                    if (x > 0.02f * w && x < 0.17f * w)
                        a = Mathf.Max(a, Mathf.Clamp01(1f - Mathf.Abs(y - ly) / 1.0f) * 0.42f);
                }
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>剑雨：十一柄斜落长剑（高低错落） + 下落速度线 + 底部两处落地爆点。</summary>
        private static Sprite MakeDetailedSwordRain(int w, int h)
        {
            int n = 11;
            float[] scx = new float[n];
            float[] scy = new float[n];
            float[] sca = new float[n];
            float[] scs = new float[n];
            for (int i = 0; i < n; i++)
            {
                scx[i] = (0.10f + (i % 4) * 0.265f + ((i / 4) % 2) * 0.10f) * w;
                scy[i] = (0.28f + (i / 4) * 0.245f + (i % 3) * 0.035f) * h;
                sca[i] = 0.92f + ((i % 3) - 1) * 0.10f;
                scs[i] = 0.62f + (i % 4) * 0.13f;
            }
            return MakeDetailed(w, h, (x, y) =>
            {
                float a = 0f;
                for (int i = 0; i < n; i++)
                {
                    float c = Mathf.Cos(sca[i]), s = Mathf.Sin(sca[i]);
                    float rx = x - scx[i], ry = y - scy[i];
                    float along = (rx * c + ry * s) / scs[i];
                    float across = (-rx * s + ry * c) / scs[i];
                    a = Mathf.Max(a, DBlade(along, across, 30f, 3.4f, 5.0f, 9f));
                    // 剑后速度线
                    float sd = SegDist(x, y, scx[i] - c * 34f * scs[i], scy[i] - s * 34f * scs[i],
                                             scx[i] - c * 62f * scs[i], scy[i] - s * 62f * scs[i]);
                    a = Mathf.Max(a, Mathf.Clamp01(1f - sd / 0.9f) * 0.28f);
                }
                // 落地爆点（两处放射短线 + 尘环）
                float[] bx = { 0.30f, 0.66f };
                for (int k = 0; k < 2; k++)
                {
                    float bxp = bx[k] * w, byp = 0.06f * h;
                    float d = Mathf.Sqrt((x - bxp) * (x - bxp) + (y - byp) * (y - byp));
                    if (d < 22f)
                    {
                        float ang2 = Mathf.Atan2(y - byp, x - bxp);
                        float kk = Mathf.Abs(Mathf.Cos(ang2 * 4f));
                        a = Mathf.Max(a, Mathf.Clamp01(1f - d / 22f) * Mathf.Clamp01(kk * 1.6f - 0.25f) * 0.65f);
                    }
                    a = Mathf.Max(a, DBand(d, 14f, 1.4f) * 0.35f);
                    a = Mathf.Max(a, Mathf.Clamp01(1f - d / 9f) * 0.22f);
                }
                return Mathf.Clamp01(a);
            });
        }

        /// <summary>兵刃局部形状（像素单位）：s 沿轴（负=刃身，0=护手，正=柄），q 横向。
        /// 刃身左右硬分面 + 中脊亮线 + 刃缘高光。</summary>
        private static float DBlade(float s, float q, float bladeLen, float bladeW, float guard, float grip)
        {
            float a = 0f;
            if (s <= 1f && s >= -bladeLen)
            {
                float t = Mathf.Clamp01(-s / Mathf.Max(1e-4f, bladeLen));
                float hw = bladeW * (1f - t) * (1f - t) + 0.24f;
                float across = Mathf.Clamp01(1f - Mathf.Abs(q) / hw);
                float facet = q < 0f ? 0.98f : 0.60f;
                float spine = DBand(q, 0f, 0.55f) * 0.35f;
                a = Mathf.Max(a, across * facet + spine * across);
                a = Mathf.Max(a, DBand(Mathf.Abs(q), hw * 0.94f, 0.50f) * across);
            }
            if (Mathf.Abs(s) < 1.4f && Mathf.Abs(q) < guard) a = Mathf.Max(a, 0.92f);
            if (s > 0.5f && s < 0.5f + grip && Mathf.Abs(q) < Mathf.Max(0.6f, bladeW * 0.40f))
                a = Mathf.Max(a, 0.72f);
            return Mathf.Clamp01(a);
        }
    }
}
