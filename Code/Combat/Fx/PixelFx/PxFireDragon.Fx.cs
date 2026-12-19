using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火龙·升龙的程序层特效（分镜式层级）：
    /// ①地面：灼痕、法阵纹（多层虚线环+星芒连线+旋转符文）、起势焰环、蓄力内聚火星、上升火星；
    /// ②螺旋火卷+碎石：沿地面→龙身螺旋上升的三股火带与碎石；
    /// ③升龙冲刺：3 层轮廓残影 + 月牙焰刃拖尾（外缘粗→细收尖、白黄芯→橙→暗红边）+ 上挑月牙斩弧；
    /// ④顶点爆发：爆燃云团（主体之下）、火焰宝珠环、三层冲击波环、放射光线、碎石飞溅；
    /// ⑤喷息：前端碎环冲击波（火流之下）、扇形火墙 + 火团云 + 飞溅火星碎石；
    /// ⑥冲击帧：白热放射光 + 白热核；⑦收尾余烬飘散。
    /// 全部 PxPainter 逐像素，无 UnityEngine 依赖。
    /// </summary>
    public sealed partial class PxFireDragon
    {
        private const float GroundCx = 200f;
        private const float GroundCy = 378f;
        private const float GroundRx = 74f;
        private const float GroundRy = 15f;

        // ============================ ① 地面：法阵纹 / 焰环 / 蓄力 / 灼痕 ============================

        private void DrawGround(PxPainter p, float ph, float uT, float shX, float shY)
        {
            float gx = GroundCx + shX, gy = GroundCy + shY;

            // 灼痕（持久低位暗红余烬，收尾淡出）
            float scorchA = Smooth(uT / 0.03f) * Smooth((0.995f - uT) / 0.05f);
            if (scorchA > 0.01f)
            {
                for (int i = 0; i < 96; i++)
                {
                    float ang = i * Tau / 96f;
                    float er = 0.86f + 0.14f * (float)Math.Sin(i * 2.3f);
                    int x = (int)(gx + 66f * er * (float)Math.Cos(ang));
                    int y = (int)(gy + 12f * er * (float)Math.Sin(ang));
                    uint c = (i % 7 == 0) ? RED : (i % 3 == 0 ? ORA : DKR);
                    p.Dot(x, y, c, 0.55f * scorchA);
                    if (i % 5 == 0) p.Dot(x, y - 1, DKR, 0.40f * scorchA);
                }
            }

            // 法阵纹：主显 0–0.72，余波期残留微光到 0.99
            float arrMain = Smooth(uT / 0.035f) * (1f - Smooth((uT - 0.60f) / 0.12f));
            float arrRes = Smooth(uT / 0.035f) * Smooth((0.990f - uT) / 0.13f) * 0.42f;
            float Ia = Math.Max(arrMain, arrRes);
            if (Ia > 0.01f)
            {
                float spin = ph * 0.55f + 1.4f * Smooth(uT / 0.16f) + 1.6f * Win(uT, 0.52f, 0.60f, 0.64f, 0.70f) * Smooth((uT - 0.52f) / 0.12f);
                // 外环：旋转虚线
                for (int i = 0; i < 132; i++)
                {
                    if ((i + (int)(spin * 9f)) % 8 >= 5) continue;
                    float ang = i * Tau / 132f + spin;
                    float x = gx + 82f * (float)Math.Cos(ang);
                    float y = gy + 17.5f * (float)Math.Sin(ang);
                    p.Dot(x, y, (i & 1) == 0 ? ORA : RED, Ia * 0.95f);
                }
                // 中环：反向虚线
                for (int i = 0; i < 108; i++)
                {
                    if (i % 6 >= 4) continue;
                    float ang = i * Tau / 108f - spin * 1.5f;
                    float x = gx + 63f * (float)Math.Cos(ang);
                    float y = gy + 13.5f * (float)Math.Sin(ang);
                    p.Dot(x, y, (i & 1) == 0 ? YEL : ORA, Ia * 0.85f);
                }
                // 内环
                for (int i = 0; i < 84; i++)
                {
                    if (i % 5 >= 3) continue;
                    float ang = i * Tau / 84f + spin * 2.2f;
                    float x = gx + 44f * (float)Math.Cos(ang);
                    float y = gy + 9.5f * (float)Math.Sin(ang);
                    p.Dot(x, y, (i & 1) == 0 ? ORA : RED, Ia * 0.80f);
                }
                // 星芒连线（内环四向对角连线）
                for (int k = 0; k < 4; k++)
                {
                    float a0 = k * Tau / 4f + Tau / 8f;
                    for (int t = -9; t <= 9; t++)
                    {
                        if ((t & 1) != 0) continue;
                        float f = t / 9f;
                        float x = gx + 55f * f * (float)Math.Cos(a0);
                        float y = gy + 11.5f * f * (float)Math.Sin(a0);
                        p.Dot(x, y, RED, Ia * 0.55f);
                    }
                }
                // 旋转符文字形（8 枚 2×4 像素小符）
                float runeR = 71f, runeRy = 15f;
                for (int k = 0; k < 8; k++)
                {
                    float ang = k * Tau / 8f + spin * 0.8f;
                    float cx0 = gx + runeR * (float)Math.Cos(ang);
                    float cy0 = gy + runeRy * (float)Math.Sin(ang);
                    for (int gy2 = 0; gy2 < 5; gy2++)
                    {
                        for (int gx2 = 0; gx2 < 3; gx2++)
                        {
                            int h = (k * 37 + gy2 * 13 + gx2 * 7 + ((k >> 1) * 5)) % 7;
                            if (h < 3) continue;
                            p.Dot(cx0 + gx2 - 1f, cy0 + gy2 - 2f, h == 6 ? WHT : (h == 5 ? YEL : ORA), Ia * 0.9f);
                        }
                    }
                }
                // 阵心聚能核
                float chg = Win(uT, 0.0f, 0.06f, 0.135f, 0.23f);
                if (chg > 0.01f)
                {
                    for (int i = 0; i < 24; i++)
                    {
                        float ang = i * Tau / 24f + ph * 3f;
                        float rad = 5f + 3.5f * (float)Math.Sin(ph * 6f + i);
                        p.Dot(gx + rad * (float)Math.Cos(ang), gy + rad * 0.34f * (float)Math.Sin(ang),
                            (i & 1) == 0 ? HOT : YEL, 0.85f * chg);
                    }
                }
            }

            // 蓄力内聚火星：0.005–0.17 由四周向阵心旋汇
            float cw = Win(uT, 0.005f, 0.030f, 0.110f, 0.170f);
            if (cw > 0.01f)
            {
                for (int k = 0; k < 36; k++)
                {
                    float q = uT * 4.2f + k * 0.149f;
                    q -= (float)Math.Floor(q);
                    float ang = k * 1.7f + q * 5.5f;
                    float rad = 96f * (1f - q) * (0.65f + 0.35f * Hash(k));
                    float x = gx + rad * (float)Math.Cos(ang);
                    float y = gy + rad * 0.24f * (float)Math.Sin(ang) + (1f - q) * 2f;
                    p.Dot(x, y, k % 3 == 0 ? HOT : k % 3 == 1 ? YEL : ORA, cw * (0.35f + 0.65f * q));
                }
            }

            // 起势焰环：一圈向上舔动的火苗
            float I = Win(uT, 0.000f, 0.035f, 0.300f, 0.470f) * (0.72f + 0.28f * Smooth(uT / 0.10f));
            if (I > 0.01f)
            {
                for (int i = 0; i < 84; i++)
                {
                    float ang = i * Tau / 84f;
                    float cxs = gx + GroundRx * (float)Math.Cos(ang);
                    float cys = gy + GroundRy * (float)Math.Sin(ang);
                    float flick = 0.55f + 0.45f * (float)Math.Sin(ph * 4f + i * 1.71f);
                    float hgt = (6f + 15f * flick) * I * (0.72f + 0.28f * (float)Math.Sin(ang * 3f + 0.6f));
                    int tip = (int)Math.Round(hgt);
                    for (int k = 0; k < tip; k++)
                    {
                        float tt = k / (float)Math.Max(1, tip);
                        int x = (int)Math.Round(cxs + 1.6f * tt * (float)Math.Sin(ph * 3f + i * 0.9f + k * 0.5f));
                        int y = (int)Math.Round(cys - k);
                        uint c = tt < 0.28f ? ORA : tt < 0.62f ? RED : DKR;
                        if (k == 0 && (i & 1) == 0) c = YEL;
                        p.Dot(x, y, c, 0.85f * I);
                    }
                }
            }

            // 上升火星（起势到冲刺初）
            float uvw = Win(uT, 0.010f, 0.050f, 0.360f, 0.460f);
            if (uvw > 0.01f)
            {
                for (int k = 0; k < 34; k++)
                {
                    float q = uT * 2.0f + k * 0.137f;
                    q -= (float)Math.Floor(q);
                    float bx = GroundCx + 62f * (float)Math.Cos(k * 1.7f);
                    float x = bx + 9f * (float)Math.Sin(q * 5f + k * 1.3f) + shX;
                    float y = GroundCy - q * (48f + (k % 5) * 12f) + shY;
                    if (y < 2f || y > FrameH - 2f) continue;
                    uint c = k % 4 == 0 ? YEL : k % 4 == 1 ? ORA : k % 4 == 2 ? RED : DKR;
                    p.Dot(x, y, c, (1f - q) * 0.85f * uvw);
                }
            }
        }

        // ============================ ② 螺旋火卷 + 碎石 ============================

        private void DrawColumn(PxPainter p, float ph, float uT, Pose pose, float shX, float shY)
        {
            float cw = Win(uT, 0.045f, 0.105f, 0.370f, 0.465f);
            if (cw <= 0.01f) return;
            float baseY = GroundCy + shY;
            float topY = pose.Y + 34f + shY;
            if (topY > baseY - 30f) topY = baseY - 30f;
            if (topY < 40f) topY = 40f;
            float baseX = GroundCx + shX, topX = pose.X + shX;

            // 三股螺旋上升火带（底部暗红→中段橙→顶部金黄/白热）
            for (int s = 0; s < 3; s++)
            {
                float phs = s * Tau / 3f;
                const int steps = 64;
                for (int i = 0; i <= steps; i++)
                {
                    float t = i / (float)steps;
                    float y = baseY + (topY - baseY) * t;
                    float cxs = baseX + (topX - baseX) * t;
                    float rad = 52f * (1f - t) + 20f * t;
                    float ang = t * Tau * 1.75f + phs + ph * 6.2f;
                    float x = cxs + rad * (float)Math.Cos(ang);
                    float yy = y + rad * 0.22f * (float)Math.Sin(ang);
                    if (x < 1f || x > FrameW - 2f || yy < 1f || yy > FrameH - 2f) continue;
                    float lick = 0.55f + 0.45f * (float)Math.Sin(ph * 7f + t * 16f + s * 2.1f);
                    uint c = t < 0.22f ? (i % 3 == 0 ? DKR : RED)
                           : t < 0.55f ? (i % 3 == 0 ? ORA : RED)
                           : t < 0.82f ? (i % 2 == 0 ? YEL : ORA)
                           : (i % 2 == 0 ? HOT : YEL);
                    p.Dot(x, yy, c, cw * lick);
                    if (rad > 28f && (i & 3) == 0) p.Dot(x + 1.5f, yy + 1f, ORA, cw * 0.6f);
                }
            }

            // 碎石：螺旋上升的暗红岩块（2~3px 不规则小块 + 橙色受光面）
            for (int k = 0; k < 14; k++)
            {
                float q = uT * 2.4f + k * 0.173f;
                q -= (float)Math.Floor(q);
                float ang = k * 2.4f + q * 5.2f;
                float rad = 44f * (0.55f + 0.45f * (1f - q));
                float yy = baseY - q * (baseY - topY) * 0.92f - 6f;
                float xx = baseX + (topX - baseX) * q + rad * (float)Math.Cos(ang);
                float y2 = yy + rad * 0.20f * (float)Math.Sin(ang);
                if (xx < 2f || xx > FrameW - 3f || y2 < 2f || y2 > FrameH - 3f) continue;
                float al = cw * (0.55f + 0.45f * (float)Math.Sin(k * 3.1f + ph * 5f));
                if (al <= 0.02f) continue;
                int sz = 2 + (k & 1);
                for (int dy = 0; dy < sz; dy++)
                {
                    for (int dx = 0; dx < sz; dx++)
                    {
                        if (dx == sz - 1 && dy == sz - 1 && ((k + (int)(q * 6f)) & 1) == 0) continue;
                        uint c = (dx == 0 && dy == 0) ? ORA : ((dx + dy == 1) ? RED : DKR);
                        p.Dot(xx + dx, y2 + dy, c, al);
                    }
                }
            }
        }

        // ============================ ③ 残影 + 月牙焰刃拖尾 + 上挑斩弧 ============================

        /// <summary>火柴人式多段残影（smear）：把稍早 1~3 个骨架姿态整条龙身剪影用橙红半透明叠影铺在主体之下（打斗多手臂残影）。</summary>
        private void DrawAfterimages(PxPainter p, float ph, float uT)
        {
            float dashW = Win(uT, 0.205f, 0.250f, 0.450f, 0.505f);
            float riseW = Win(uT, 0.085f, 0.120f, 0.205f, 0.250f);
            float burstW = Win(uT, 0.510f, 0.535f, 0.560f, 0.610f);
            float endW = Win(uT, 0.855f, 0.885f, 0.930f, 0.990f);
            float w = Math.Max(Math.Max(dashW, riseW * 0.85f), Math.Max(burstW * 0.8f, endW * 0.6f));
            if (w <= 0.01f) return;
            int layers = dashW > 0.05f ? 3 : 1;
            float[] lag = { 0.010f, 0.022f, 0.034f };
            float[] alpha = { 0.46f, 0.30f, 0.18f };
            for (int L = 0; L < layers; L++)
            {
                float uu = uT - lag[L];
                if (uu <= 0.01f) continue;
                Pose gp = EvalPose(uu);
                FitPose(uu, ref gp);
                float gIn = Smooth((uu - U_Emerge) / 0.135f);
                float gHi = 1f - Smooth((uu - U_Dissolve) / 0.125f);
                if (gIn <= 0.01f || gHi <= 0.01f) continue;
                DrawGhost(p, gp, uu, gIn, gHi, alpha[L] * w, ph);
            }
        }

        /// <summary>单层骨架姿态残影：按该时刻骨链整条龙身前向散点成橙红单色半透明剪影（Bayer 点阵）。</summary>
        private void DrawGhost(PxPainter p, Pose ps, float uu, float gIn, float gHi, float alpha, float ph)
        {
            if (alpha <= 0.01f) return;
            EvalSkel(uu, _ghQX, _ghQY, _ghTh, out float _len);
            for (int ay = 0; ay < AH; ay++)
            {
                for (int ax = 0; ax < AW; ax++)
                {
                    int i = ay * AW + ax;
                    if (_idx[i] < 0) continue;
                    float ord = _order[i];
                    if (ord >= gIn || ord >= gHi) continue;
                    if (_edgeW[i] < 0.86f) continue;                   // 只取轮廓边缘 → 多段橙红轮廓残影（火柴人多手臂感）
                    SkinPixel(i, ax + 0.5f, ay + 0.5f, _ghQX, _ghQY, _ghTh, out float lx, out float ly);
                    LocalToCanvas(ps, lx, ly, out float wx, out float wy);
                    int x = (int)Math.Floor(wx), y = (int)Math.Floor(wy);
                    if (x < 0 || y < 0 || x >= FrameW || y >= FrameH) continue;
                    uint c = ord < 0.45f ? ORA : (ord < 0.80f ? RED : DKR);
                    p.Dot(x, y, c, Math.Min(1f, alpha * 2.2f));
                }
            }
        }

        /// <summary>速度线：升龙冲刺/炸开时沿冲刺方向（右上）的细长直线段群，交错流过。</summary>
        private void DrawSpeedLines(PxPainter p, float ph, float uT, Pose pose)
        {
            float w = Math.Max(Win(uT, 0.295f, 0.322f, 0.432f, 0.470f), 0.75f * Win(uT, 0.520f, 0.538f, 0.575f, 0.612f));
            if (w <= 0.02f) return;
            float ang = -0.60f;
            float dx = (float)Math.Cos(ang), dy = (float)Math.Sin(ang);
            float nx = -dy, ny = dx;
            for (int k = 0; k < 18; k++)
            {
                float h1 = Hash(k * 7 + 1), h2 = Hash(k * 13 + 5), h3 = Hash(k * 3 + 11);
                float q = uT * 7.5f + h3 * 13f; q -= (float)Math.Floor(q);
                float lat = -96f + 192f * h1;
                float back = 30f + 150f * q + 40f * h2;
                float len = 22f + 46f * h2;
                float cx = pose.X + nx * lat - dx * back;
                float cy = pose.Y + 20f + ny * lat - dy * back;
                float al = w * (0.55f + 0.45f * (float)Math.Sin(q * 3.14159f));
                if (al <= 0.03f) continue;
                int steps = (int)len;
                for (int i = 0; i < steps; i++)
                {
                    float f = i / (float)steps;
                    float x = cx + dx * i, y = cy + dy * i;
                    if (x < 1f || x > FrameW - 2f || y < 1f || y > FrameH - 2f) continue;
                    uint c = f > 0.70f ? WHT : (f > 0.40f ? HOT : YEL);
                    if (f < 0.25f && ((i + k) & 1) == 0) continue;
                    if (al > 0.55f) p.Px(x, y, c); else p.Dot(x, y, c, al);
                    if (k < 6 && f > 0.15f && f < 0.85f) { p.Dot(x + nx, y + ny, ORA, al * 0.7f); }
                }
            }
        }

        /// <summary>月牙焰刃拖尾：沿尾部运动轨迹铺一条“像素刀光”式月牙弧带——根部粗、末端收尖，白黄芯→橙→暗红边，逐帧拖影。</summary>
        private void DrawTrail(PxPainter p, float ph, float uT)
        {
            float w = Math.Max(Win(uT, 0.070f, 0.120f, 0.445f, 0.525f), 0.70f * Win(uT, 0.855f, 0.890f, 0.930f, 0.985f));
            if (w <= 0.01f) return;
            const int N = 26;
            float px0 = 0f, py0 = 0f;
            bool has0 = false;
            for (int j = 0; j < N; j++)
            {
                float uu = uT - j * 0.0027f;
                if (uu <= 0.020f) break;
                Pose tp = EvalPose(uu); FitPose(uu, ref tp);
                if (Smooth((uu - U_Emerge) / 0.135f) < 0.35f) continue;
                EvalSkel(uu, _ghQX, _ghQY, _ghTh, out float _l1);
                ArtPointToCanvas(tp, _ghQX, _ghQY, _ghTh, _tailTipX, _tailTipY, out float cx, out float cy);
                if (!has0) { px0 = cx; py0 = cy; has0 = true; continue; }
                float dx = cx - px0, dy = cy - py0;
                float dlen = (float)Math.Sqrt(dx * dx + dy * dy);
                if (dlen < 0.01f) { px0 = cx; py0 = cy; continue; }
                // 弧带外法向：取背离轨迹弯曲/画面中心的方向，让月牙向外鼓
                float nx = dy / dlen, ny = -dx / dlen;
                if (nx * (px0 - 200f) + ny * (py0 - 200f) < 0f) { nx = -nx; ny = -ny; }
                float k = j / (float)N;
                float half = 16f * (float)Math.Pow(1f - k, 0.72f) * (0.80f + 0.20f * (float)Math.Sin(ph * 3f + j * 0.5f));
                int along = Math.Max(1, (int)(dlen * 1.25f));
                for (int e = 0; e < along; e++)
                {
                    float f = e / (float)along;
                    float bx = px0 + dx * f, by = py0 + dy * f;
                    for (float d = -half; d <= half; d += 1f)
                    {
                        float x = bx + nx * d, y = by + ny * d;
                        if (x < 1f || x > FrameW - 2f || y < 1f || y > FrameH - 2f) continue;
                        float q = Math.Abs(d) / Math.Max(1f, half);
                        uint c = q < 0.30f ? (j < 8 ? HOT : YEL) : q < 0.62f ? ORA : q < 0.86f ? RED : DKR;
                        float al = w * (0.35f + 0.65f * (1f - k)) * (0.85f + 0.15f * (float)Math.Sin(ph * 5f + j + d * 0.2f));
                        if (al > 0.58f) p.Px(x, y, c); else p.Dot(x, y, c, al);
                    }
                }
                px0 = cx; py0 = cy;
            }
            // 沿途散落火星
            for (int k = 0; k < 16; k++)
            {
                float q = uT * 2.8f + k * 0.149f;
                q -= (float)Math.Floor(q);
                float uu = uT - q * 0.055f;
                if (uu <= 0.02f) continue;
                Pose tp = EvalPose(uu); FitPose(uu, ref tp);
                EvalSkel(uu, _ghQX, _ghQY, _ghTh, out float _l2);
                ArtPointToCanvas(tp, _ghQX, _ghQY, _ghTh, _tailTipX - 14f, _tailTipY - 10f, out float tx, out float ty);
                tx += (k % 5 - 2) * 3.0f + 5f * (float)Math.Sin(q * 6f + k);
                ty -= q * 24f + 2f * (float)Math.Sin(k * 2.1f + ph * 3f);
                if (tx < 1f || tx > FrameW - 2f || ty < 1f || ty > FrameH - 2f) continue;
                uint c = k % 3 == 0 ? YEL : k % 3 == 1 ? ORA : RED;
                p.Dot(tx, ty, c, (1f - q) * 0.9f * w);
            }
        }

        /// <summary>上挑月牙斩弧：升龙到顶瞬间在右侧由下向上挥出的大月牙焰刃（刀光式：刃头粗、尾端收尖，白黄芯→橙红→暗红边）。</summary>
        private void DrawSlashArc(PxPainter p, float ph, float uT)
        {
            if (uT <= 0.330f || uT >= 0.545f) return;
            float s = Clamp01((uT - 0.330f) / 0.090f);
            if (s <= 0.001f) return;
            float fade = Smooth((0.545f - uT) / 0.110f) * Smooth(s * 6f);
            if (fade <= 0.01f) return;
            const float aCx = 212f, aCy = 252f, R = 104f;
            float thHead = -1.05f + 3.05f * s;
            float thMin = Math.Max(-1.05f, thHead - 1.35f);
            for (float th = thMin; th <= thHead; th += 0.013f)
            {
                float q = (th - thMin) / Math.Max(0.001f, thHead - thMin);   // 0 尾端(细) → 1 刃头(粗)
                float taperA = (float)Math.Pow(q, 0.75f);
                float taperB = Smooth((thHead - th) / 0.09f);                 // 刃头圆收
                float half = 9.5f * taperA * Math.Min(1f, taperB);
                if (half < 0.5f) continue;
                float cx = aCx + R * (float)Math.Cos(th);
                float cy = aCy - R * (float)Math.Sin(th);
                float nx = (float)Math.Cos(th), ny = -(float)Math.Sin(th);
                for (float d = -half; d <= half; d += 0.8f)
                {
                    float x = cx + nx * d, y = cy + ny * d;
                    if (x < 1f || x > FrameW - 2f || y < 1f || y > FrameH - 2f) continue;
                    float rq = Math.Abs(d) / Math.Max(0.8f, half);
                    uint c = rq < 0.28f ? (q > 0.55f ? HOT : YEL) : rq < 0.60f ? ORA : rq < 0.86f ? RED : DKR;
                    if (fade > 0.55f) p.Px(x, y, c);
                    else p.Dot(x, y, c, fade * (0.82f + 0.18f * (float)Math.Sin(ph * 6f + th * 9f)));
                }
            }
        }

        // ============================ ④ 顶点爆发：爆燃云团 / 宝珠环 / 冲击波 / 放射光 / 碎石 ============================

        private void DrawFirePuff(PxPainter p, float cx, float cy, float R, float alpha, float ph, int seed)
        {
            if (alpha <= 0.02f || R < 2f) return;
            int x0 = (int)(cx - R - 2f), x1 = (int)(cx + R + 2f);
            int y0 = (int)(cy - R - 2f), y1 = (int)(cy + R + 2f);
            if (x0 < 0) x0 = 0; if (y0 < 0) y0 = 0;
            if (x1 > FrameW - 1) x1 = FrameW - 1; if (y1 > FrameH - 1) y1 = FrameH - 1;
            for (int y = y0; y <= y1; y++)
            {
                for (int x = x0; x <= x1; x++)
                {
                    float dx = x - cx, dy = y - cy;
                    float r = (float)Math.Sqrt(dx * dx + dy * dy);
                    if (r > R) continue;
                    float ang = (float)Math.Atan2(dy, dx);
                    float rr = R * (0.80f + 0.20f * (float)Math.Sin(ang * 5f + ph * 5f + seed * 1.7f));
                    if (r > rr) continue;
                    float t = r / rr;
                    uint c = t < 0.34f ? HOT : t < 0.58f ? YEL : t < 0.80f ? ORA : t < 0.93f ? RED : DKR;
                    // 卷云纹亮弧
                    if (t > 0.42f && t < 0.58f && (float)Math.Sin(ang * 3f + r * 0.45f - ph * 4f + seed * 1.3f) > 0.72f) c = ORA;
                    if (alpha > 0.58f) p.Px(x, y, c); else p.Dot(x, y, c, alpha);
                }
            }
        }

        /// <summary>顶点爆燃云团（主体之下炸开的一圈火团云）。</summary>
        private void DrawApexCloud(PxPainter p, float ph, float uT, Pose pose, float shX, float shY)
        {
            float s = (uT - 0.443f) / 0.225f;
            if (s <= 0f || s >= 1.12f) return;
            float grow = 1f - (1f - Math.Min(1f, s)) * (1f - Math.Min(1f, s));
            float fade = s < 0.5f ? 1f : Clamp01(1f - (s - 0.5f) / 0.62f);
            if (fade <= 0.02f) return;
            float cx = pose.X + shX, cy = pose.Y + shY;
            for (int k = 0; k < 6; k++)
            {
                float ang = k * Tau / 6f + 0.35f + 0.28f * (float)Math.Sin(ph * 3f + k);
                float dist = (12f + 46f * grow) * (0.72f + 0.28f * Hash(k + 11));
                float px = cx + dist * (float)Math.Cos(ang);
                float py = cy + dist * 0.84f * (float)Math.Sin(ang) - 8f * grow;
                DrawFirePuff(p, px, py, 13f + 25f * grow, 0.82f * fade, ph, k);
            }
        }

        /// <summary>火焰宝珠环：顶点爆发后绕龙身一圈旋转的发光宝珠（白芯+金环+橙晕）。</summary>
        private void DrawOrbHalo(PxPainter p, float ph, float uT, Pose pose)
        {
            float s = (uT - 0.455f) / 0.200f;
            if (s <= 0f || s >= 1f) return;
            float grow = 1f - (1f - s) * (1f - s);
            float al = s < 0.22f ? Smooth(s / 0.22f) : 1f - Smooth((s - 0.55f) / 0.45f);
            if (al <= 0.02f) return;
            float R = 22f + 52f * grow;
            for (int k = 0; k < 11; k++)
            {
                float ang = k * Tau / 11f + ph * 1.6f;
                float ox = pose.X + R * (float)Math.Cos(ang);
                float oy = pose.Y - 4f + R * 0.78f * (float)Math.Sin(ang);
                float bob = 1.4f * (float)Math.Sin(ph * 5f + k * 1.3f);
                float rr = 2.3f + 1.0f * (float)Math.Sin(ph * 4f + k * 0.9f);
                for (int yy = -3; yy <= 3; yy++)
                {
                    for (int xx = -3; xx <= 3; xx++)
                    {
                        float d = (float)Math.Sqrt(xx * xx + yy * yy);
                        if (d > rr + 0.8f) continue;
                        float x = ox + xx, y = oy + yy + bob;
                        if (x < 1f || x > FrameW - 2f || y < 1f || y > FrameH - 2f) continue;
                        uint c = d < rr * 0.45f ? WHT : d < rr * 0.85f ? HOT : (d < rr + 0.4f ? YEL : ORA);
                        p.Dot(x, y, c, al);
                    }
                }
            }
        }

        /// <summary>喷息前端冲击环（画在火流之下，避免细线横切火流）。</summary>
        private void DrawBreathBurstRing(PxPainter p, float ph, float uT, float fx, float fy)
        {
            float bW = Win(uT, U_Breath, 0.692f, 0.800f, 0.868f);
            if (bW <= 0.01f) return;
            for (int wv = 0; wv < 2; wv++)
            {
                float s = (uT - (0.672f + wv * 0.050f)) / 0.115f;
                if (s <= 0f || s >= 1f) continue;
                float rad = 7f + 40f * s;
                float al = Math.Min(1f, (1f - s) * 1.9f) * (1f - 0.15f * wv) * bW;
                for (int i = 0; i < 120; i++)
                {
                    if (s > 0.78f && (i % 3) != 0) continue;
                    float ang = i * Tau / 120f;
                    float x = fx + rad * (float)Math.Cos(ang);
                    float y = fy + rad * 0.88f * (float)Math.Sin(ang);
                    if (x < 1f || x > FrameW - 2f || y < 1f || y > FrameH - 2f) continue;
                    uint c = (i & 3) == 0 ? HOT : ((i & 1) == 0 ? YEL : ORA);
                    if (al > 0.42f) { p.Px(x, y, c); if ((i & 1) == 0) { p.Px(x, y + 1f, YEL); p.Px(x, y + 2f, ORA); } }
                    else p.Dot(x, y, c, al);
                }
            }
        }

        /// <summary>喷息/顶点之后的顶层：冲击波环、宝珠环、放射光线、碎石飞溅、扇形火墙与前端火团。</summary>
        private void DrawBurstOver(PxPainter p, float ph, float uT, Pose pose, float mouthX, float mouthY, float shX, float shY)
        {
            float ax = pose.X, ay = pose.Y;

            // 顶点冲击波：三层扩散环
            for (int wv = 0; wv < 3; wv++)
            {
                float s = (uT - (0.454f + wv * 0.028f)) / 0.135f;
                if (s <= 0f || s >= 1f) continue;
                float rad = 16f + 126f * s;
                float al = Math.Min(1f, (1f - s) * 1.8f) * (1f - 0.13f * wv);
                for (int i = 0; i < 160; i++)
                {
                    if (s > 0.80f && (i % 3) != 0) continue;
                    float ang = i * Tau / 160f;
                    float x = ax + rad * (float)Math.Cos(ang);
                    float y = ay - 6f + rad * 0.88f * (float)Math.Sin(ang);
                    if (x < 1f || x > FrameW - 2f || y < 1f || y > FrameH - 2f) continue;
                    uint c = (i & 3) == 0 ? HOT : ((i & 1) == 0 ? YEL : ORA);
                    if (al > 0.42f) { p.Px(x, y, c); if ((i & 1) == 0) { p.Px(x, y + 1f, YEL); p.Px(x, y + 2f, ORA); } }
                    else { p.Dot(x, y, c, al); p.Dot(x, y + 1f, ORA, al * 0.7f); }
                }
            }

            // 宝珠环
            DrawOrbHalo(p, ph, uT, pose);

            // 顶点放射光线（0.448–0.560）
            float rayW = Win(uT, 0.446f, 0.462f, 0.500f, 0.570f);
            if (rayW > 0.02f) DrawRays(p, ax, ay, 78f + 86f * Smooth((uT - 0.446f) / 0.09f), rayW * 0.58f);

            // 顶点碎石飞溅
            float dt = (uT - 0.452f) / 0.24f;
            if (dt > 0f && dt < 1f)
            {
                float dax = 180f + shX, day = 200f + shY;
                for (int k = 0; k < 18; k++)
                {
                    float ang = k * 0.349f + Hash(k) * 0.55f;
                    float spd = 92f + 82f * Hash(k + 7);
                    float dist = spd * dt * (1f - 0.22f * dt);
                    float x = dax + (float)Math.Cos(ang) * dist;
                    float y = day + (float)Math.Sin(ang) * dist * 0.85f + 52f * dt * dt;
                    if (x < 2f || x > FrameW - 3f || y < 2f || y > FrameH - 3f) continue;
                    float t2 = Clamp01(dt * 1.35f);
                    float al = (1f - t2 * t2) * 0.95f;
                    if (al <= 0.03f) continue;
                    int sz = 2 + (k % 2);
                    for (int dy = 0; dy < sz; dy++)
                    {
                        for (int dx = 0; dx < sz; dx++)
                        {
                            uint c = (dx == 0 && dy == 0) ? ORA : ((dx + dy == 1) ? RED : DKR);
                            p.Dot(x + dx, y + dy, c, al);
                        }
                    }
                }
            }

            // 喷息：扇形火墙 + 前端火团云 + 飞溅火星碎石
            float bW = Win(uT, 0.668f, 0.705f, 0.795f, 0.862f);
            if (bW > 0.01f)
            {
                float frontK = Smooth((uT - U_Breath) / 0.075f) * (1f - Smooth((uT - 0.800f) / 0.070f));
                float fx = mouthX + DirX * 130f, fy = mouthY + DirY * 130f;
                // 前端火团云（靠前一点）
                for (int k = 0; k < 5; k++)
                {
                    float ang = k * Tau / 5f + 0.4f + 0.30f * (float)Math.Sin(ph * 3f + k);
                    float dist = 12f + 14f * Hash(k + 3);
                    float px = fx + DirX * 10f + (float)Math.Cos(ang) * dist;
                    float py = fy + DirY * 10f + (float)Math.Sin(ang) * 0.85f * dist;
                    DrawFirePuff(p, px, py, 9f + 8f * frontK + 2f * (float)Math.Sin(ph * 4f + k), 0.72f * bW, ph, k + 5);
                }
                // 扇形火墙：7 股参差卷尖火舌向 ±1.05rad 展开（根部在喷流前端，向外扇开）
                float baseAng = (float)Math.Atan2(DirY, DirX);
                for (int k = 0; k < 7; k++)
                {
                    float off = -1.05f + 2.10f * k / 6f;
                    float ang = baseAng + off + 0.08f * (float)Math.Sin(ph * 3f + k * 1.3f);
                    float len = (26f + 18f * Hash(k + 21) + 6f * (float)Math.Sin(ph * 4f + k)) * (0.42f + 0.58f * frontK);
                    int steps = (int)(len * 1.6f);
                    for (int i = 0; i <= steps; i++)
                    {
                        float t = i / (float)Math.Max(1, steps);
                        float curl = (float)Math.Sin(t * 3.0f + ph * 3.5f + k * 1.9f) * 6.0f * t;
                        float px = fx + (float)Math.Cos(ang) * len * t - (float)Math.Sin(ang) * curl;
                        float py = fy + (float)Math.Sin(ang) * len * t + (float)Math.Cos(ang) * curl;
                        if (px < 1f || px > FrameW - 2f || py < 1f || py > FrameH - 2f) continue;
                        uint c = t < 0.20f ? HOT : t < 0.42f ? YEL : t < 0.68f ? ORA : t < 0.88f ? RED : DKR;
                        float al = bW * (0.98f - 0.30f * t);
                        if (al > 0.58f) p.Px(px, py, c); else p.Dot(px, py, c, al);
                        if (t < 0.72f)
                        {
                            float w2 = 1.6f * (1f - t * 0.6f);
                            p.Dot(px + (float)Math.Cos(ang + 1.57f) * w2, py + (float)Math.Sin(ang + 1.57f) * w2, c, al * 0.75f);
                            p.Dot(px - (float)Math.Cos(ang + 1.57f) * w2, py - (float)Math.Sin(ang + 1.57f) * w2, c, al * 0.75f);
                        }
                    }
                }
                // 前端飞溅火星/碎石
                float t3 = (uT - 0.668f) / 0.210f;
                if (t3 > 0f && t3 < 1f)
                {
                    for (int k = 0; k < 14; k++)
                    {
                        float ang = baseAng + (-1.1f + 2.2f * Hash(k + 33)) + 0.1f * (float)Math.Sin(ph * 2.4f + k);
                        float dist = (26f + 58f * Hash(k + 41)) * t3;
                        float x = fx + (float)Math.Cos(ang) * dist;
                        float y = fy + (float)Math.Sin(ang) * dist + 30f * t3 * t3;
                        if (x < 2f || x > FrameW - 3f || y < 2f || y > FrameH - 3f) continue;
                        float al = (1f - t3) * 0.9f;
                        if (k % 3 == 0)
                        {
                            p.Dot(x, y, DKR, al); p.Dot(x + 1f, y, RED, al); p.Dot(x, y + 1f, DKR, al);
                        }
                        else p.Dot(x, y, k % 3 == 1 ? YEL : ORA, al);
                    }
                }
            }
        }

        // ============================ 冲击帧 / 放射光 ============================

        /// <summary>冲击帧：高对比白/亮黄闪——粗放射光芒 + 短星芒 + 白热核（1–2 帧）。</summary>
        private void DrawImpactFlash(PxPainter p, float uT, float cx, float cy, float maxR)
        {
            DrawRays(p, cx, cy, maxR, 1f);
            for (int k = 0; k < 13; k++)
            {
                float ang = k * Tau / 13f + 0.4f;
                float len = maxR * 0.42f * (0.6f + 0.4f * Hash(k + 5));
                uint c = k % 2 == 0 ? WHT : YEL;
                for (float r = 4f; r < len; r += 1f)
                {
                    float x = cx + r * (float)Math.Cos(ang);
                    float y = cy + r * (float)Math.Sin(ang) * 0.9f;
                    if (x < 1f || x > FrameW - 2f || y < 1f || y > FrameH - 2f) continue;
                    p.Px(x, y, c);
                }
            }
            for (int y = (int)cy - 18; y <= (int)cy + 18; y++)
            {
                for (int x = (int)cx - 18; x <= (int)cx + 18; x++)
                {
                    float dx = x - cx, dy = y - cy;
                    float d2 = dx * dx + dy * dy;
                    if (d2 > 324f || x < 1 || x > FrameW - 2 || y < 1 || y > FrameH - 2) continue;
                    if (d2 < 81f) p.Px(x, y, WHT);
                    else if (((x + y) & 1) == 0) p.Px(x, y, HOT);
                }
            }
        }

        private void DrawRays(PxPainter p, float cx, float cy, float maxR, float alpha)
        {
            if (alpha <= 0.02f) return;
            for (int k = 0; k < 28; k++)
            {
                float ang = k * Tau / 28f + 0.17f * (k & 1);
                float len = maxR * (0.52f + 0.48f * Hash(k + 3));
                uint c = k % 3 == 0 ? WHT : k % 3 == 1 ? HOT : YEL;
                for (float r = (alpha >= 0.9f ? 8f : 34f); r < len; r += 1f)
                {
                    float x = cx + r * (float)Math.Cos(ang);
                    float y = cy + r * 0.92f * (float)Math.Sin(ang);
                    if (x < 1f || x > FrameW - 2f || y < 1f || y > FrameH - 2f) continue;
                    if (r > len * 0.58f && ((k + (int)r) & 1) == 0) continue;
                    if (alpha >= 0.60f) p.Px(x, y, c); else p.Dot(x, y, c, alpha);
                }
            }
        }

        // ============================ ⑦ 收势余烬 ============================

        private void DrawDissolveEmbers(PxPainter p, float ph, float uT, Pose pose)
        {
            float pDis = Smooth((uT - U_Dissolve) / 0.125f);
            if (pDis <= 0.01f) return;
            for (int i = 0; i < 34; i++)
            {
                float sd = _emP[i];
                float q = (pDis - sd * 0.62f) / 0.46f;
                if (q <= 0f || q >= 1f) continue;
                float lx = 12f + _emX[i] * 0.58f;
                float ly = 24f + _emY[i] * 0.78f;
                MainArtToCanvas(pose, lx + 0.5f, ly + 0.5f, out float x0, out float y0);
                float x = x0 + 8f * (float)Math.Sin(q * 5f + i * 1.7f) + 7f * q * (sd - 0.5f) * 2f;
                float y = y0 - q * (30f + _emS[i] * 24f);
                if (x < 1 || x > FrameW - 2 || y < 1 || y > FrameH - 2) continue;
                uint c = i % 4 == 0 ? YEL : i % 4 == 1 ? ORA : i % 4 == 2 ? RED : DKR;
                float al = (float)Math.Sin(q * Math.PI) * 0.95f;
                p.Dot(x, y, c, al);
                if (_emZ[i] > 1.5f) p.Dot(x + 1f, y - 1f, c, al * 0.6f);
            }
        }
    }
}