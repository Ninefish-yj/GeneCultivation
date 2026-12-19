using System;

namespace Code.Combat.Fx.PixelFx
{
    // 火龙·升龙 v7 —— 分件 + 关键姿态分镜演出（技能特效口径，不是生物蒙皮）
    public sealed partial class PxFireDragon
    {
        // 关键姿态表：u, hx, hy, angDeg, s0x,s0y, s1x,s1y, ... s5x,s5y, thick, ease
        // ease: 0=Lin 1=InOut 2=Out 3=Snap；同 u 重复两行 = hold 定格
        private static readonly float[] K =
        {
            0.055f, 204f, 272f, -92f, 196f, 300f, 150f, 302f, 152f, 338f, 205f, 348f, 250f, 320f, 240f, 272f, 17f, 2f, // 盘卷成形
            0.150f, 204f, 272f, -92f, 196f, 300f, 150f, 302f, 152f, 338f, 205f, 348f, 250f, 320f, 240f, 272f, 17f, 0f, // hold
            0.175f, 204f, 284f, -92f, 194f, 304f, 160f, 306f, 162f, 334f, 205f, 342f, 238f, 318f, 230f, 284f, 21f, 1f, // 压紧 squash
            0.205f, 204f, 284f, -92f, 194f, 304f, 160f, 306f, 162f, 334f, 205f, 342f, 238f, 318f, 230f, 284f, 21f, 0f, // hold
            0.225f, 232f, 172f, -72f, 206f, 202f, 176f, 244f, 158f, 296f, 188f, 334f, 240f, 322f, 268f, 282f, 17f, 3f, // 昂首
            0.255f, 232f, 172f, -72f, 206f, 202f, 176f, 244f, 158f, 296f, 188f, 334f, 240f, 322f, 268f, 282f, 17f, 0f, // hold
            0.282f, 312f, 118f, -32f, 270f, 146f, 218f, 188f, 168f, 238f, 124f, 296f, 96f, 344f, 58f, 372f, 13f, 3f,  // 弹射
            0.312f, 284f, 140f, -50f, 250f, 166f, 204f, 202f, 160f, 248f, 126f, 300f, 106f, 346f, 72f, 378f, 13f, 0f,  // 弹射拖行
            0.342f, 252f, 88f, -78f, 234f, 130f, 206f, 184f, 168f, 238f, 142f, 296f, 152f, 348f, 196f, 380f, 13f, 3f,  // 冲顶
            0.372f, 268f, 122f, -46f, 240f, 155f, 205f, 205f, 178f, 262f, 196f, 312f, 246f, 326f, 286f, 300f, 14f, 1f, // 回卷
            0.402f, 290f, 196f, 16f, 262f, 196f, 224f, 178f, 186f, 204f, 192f, 250f, 232f, 272f, 272f, 258f, 17f, 3f,  // 顶点盘 C
            0.432f, 290f, 196f, 16f, 262f, 196f, 224f, 178f, 186f, 204f, 192f, 250f, 232f, 272f, 272f, 258f, 17f, 0f,  // hold
            0.458f, 304f, 178f, -14f, 270f, 190f, 226f, 196f, 180f, 214f, 140f, 254f, 126f, 306f, 158f, 350f, 16f, 3f, // 炸开舒展
            0.490f, 290f, 190f, -8f, 258f, 202f, 222f, 224f, 188f, 258f, 158f, 300f, 136f, 340f, 104f, 366f, 16f, 1f,  // 回落
            0.530f, 254f, 160f, -34f, 228f, 186f, 196f, 214f, 168f, 254f, 158f, 300f, 182f, 342f, 224f, 360f, 17f, 1f, // 后弓蓄息
            0.560f, 254f, 160f, -34f, 228f, 186f, 196f, 214f, 168f, 254f, 158f, 300f, 182f, 342f, 224f, 360f, 17f, 0f, // hold
            0.585f, 308f, 198f, 32f, 276f, 204f, 242f, 228f, 212f, 264f, 178f, 302f, 138f, 324f, 96f, 336f, 16f, 3f,   // 前探喷息
            0.620f, 308f, 198f, 32f, 276f, 204f, 242f, 228f, 212f, 264f, 178f, 302f, 138f, 324f, 96f, 336f, 16f, 0f,
            0.680f, 310f, 200f, 34f, 278f, 206f, 244f, 230f, 212f, 266f, 176f, 304f, 134f, 322f, 92f, 330f, 16f, 1f,
            0.740f, 308f, 198f, 32f, 276f, 204f, 242f, 228f, 212f, 264f, 178f, 302f, 138f, 324f, 96f, 336f, 16f, 0f,
            0.790f, 284f, 204f, 18f, 256f, 214f, 222f, 244f, 190f, 282f, 162f, 326f, 122f, 350f, 82f, 344f, 16f, 1f,   // 收势
            0.850f, 258f, 222f, 4f, 232f, 234f, 204f, 262f, 178f, 298f, 158f, 336f, 124f, 360f, 88f, 366f, 15f, 1f,    // 松弛
            0.900f, 258f, 222f, 4f, 232f, 234f, 204f, 262f, 178f, 298f, 158f, 336f, 124f, 360f, 88f, 366f, 12f, 0f,    // 碎裂
        };

        private const int Stride = 18;
        private readonly float[] _pose = new float[Stride];
        private float _shx, _shy;
        private float _mouthX, _mouthY, _headAng;

        // ---------- 姿态求值 ----------

        private void EvalPose(float u, float[] o)
        {
            int n = K.Length / Stride;
            if (u <= K[0]) { Array.Copy(K, 0, o, 0, Stride); return; }
            if (u >= K[(n - 1) * Stride]) { Array.Copy(K, (n - 1) * Stride, o, 0, Stride); return; }
            for (int i = 1; i < n; i++)
            {
                float u1 = K[i * Stride];
                if (u > u1) continue;
                int a = (i - 1) * Stride, b = i * Stride;
                float u0 = K[a];
                float span = u1 - u0;
                float t = span > 1e-6f ? (u - u0) / span : 1f;
                int ez = (int)K[a + 17];
                t = ez == 3 ? PxStick.EaseT(PxStick.Ease.Snap, t) : ez == 2 ? PxStick.EaseT(PxStick.Ease.Out, t) : ez == 1 ? PxStick.EaseT(PxStick.Ease.InOut, t) : t;
                for (int j = 1; j < 17; j++) o[j] = K[a + j] + (K[b + j] - K[a + j]) * t;
                return;
            }
        }

        private float FlashK(float frame)
        {
            // 冲击帧 hold：白闪 2~3 帧
            int f = (int)Math.Floor(frame + 1e-4f);
            if (f == 39) return 0.55f; if (f == 40) return 0.85f; if (f == 41) return 0.35f;
            if (f == 49) return 0.7f; if (f == 50) return 0.5f;
            if (f == 77) return 1f; if (f == 78) return 1f; if (f == 79) return 0.75f; if (f == 80) return 0.35f;
            if (f == 104) return 1f; if (f == 105) return 1f; if (f == 106) return 0.7f; if (f == 107) return 0.3f;
            return 0f;
        }

        private void UpdateShake(float t, float u)
        {
            _shx = _shy = 0f;
            float dx, dy;
            if (u > 0.272f && u < 0.33f) { PxStick.Shake(t, 0.272f * 6f, 0.20f, 4f, 11, out dx, out dy); _shx += dx; _shy += dy; }
            if (u > 0.425f && u < 0.52f) { PxStick.Shake(t, 0.425f * 6f, 0.34f, 5f, 23, out dx, out dy); _shx += dx; _shy += dy; }
            if (u > 0.582f && u < 0.63f) { PxStick.Shake(t, 0.582f * 6f, 0.22f, 4f, 37, out dx, out dy); _shx += dx; _shy += dy; }
        }

        // ---------- 脊线采样 ----------

        private static void SampleSpine(float[] pose, float[][] pts, float[] rr, int n)
        {
            float th = pose[16];
            for (int i = 0; i < n; i++)
            {
                float q = i / (float)(n - 1) * 5f;
                int k = Math.Min(4, (int)q);
                float t = q - k;
                int i0 = Math.Max(0, k - 1), i1 = k, i2 = k + 1, i3 = Math.Min(5, k + 2);
                float t2 = t * t, t3 = t2 * t;
                for (int d = 0; d < 2; d++)
                {
                    float p0 = pose[4 + i0 * 2 + d], p1 = pose[4 + i1 * 2 + d], p2 = pose[4 + i2 * 2 + d], p3 = pose[4 + i3 * 2 + d];
                    pts[i][d] = 0.5f * ((2f * p1) + (-p0 + p2) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 + (-p0 + 3f * p1 - 3f * p2 + p3) * t3);
                }
                float s = i / (float)(n - 1);
                // 躯干粗 → 尾细的轮廓 + 尾焰三股分叉感
                float prof;
                if (s < 0.18f) prof = 0.62f + 0.38f * (s / 0.18f);
                else if (s < 0.62f) prof = 1f - 0.10f * (s - 0.18f) / 0.44f;
                else prof = 0.90f * (1f - 0.80f * PxMath.InOutQuad((s - 0.62f) / 0.38f));
                rr[i] = th * prof * 1.45f;
            }
        }

        private static float Lick(float s, float t, int seed)
        {
            float v = 0.5f + 0.5f * (float)Math.Sin(s * 41f - t * 8.5f + seed);
            float w = 0.5f + 0.5f * (float)Math.Sin(s * 79f - t * 13.0f + seed * 2.1f);
            float k = v * v * v * 0.75f + w * w * 0.25f;
            return k * PxMath.Clamp(s * 6f) * (1f - 0.35f * PxMath.Seg(s, 0.75f, 1f));
        }

        // ---------- 火焰缎带躯干 ----------

        private void DrawRibbon(PxPainter p, float[] pose, float t, float alpha, float hotK, bool ghost)
        {
            if (alpha <= 0.01f) return;
            const int N = 96;
            var pts = new float[N][];
            var rr = new float[N];
            for (int i = 0; i < N; i++) pts[i] = new float[2];
            SampleSpine(pose, pts, rr, N);
            float baseFade = p.Fade;
            p.Fade = baseFade * alpha;

            float wav = ghost ? 0.55f : 1f;
            // 多遍绘制：先整条外描边，再逐层内焰（避免逐点圆盘覆盖前点内色）
            int passes = ghost ? 1 : 5;
            for (int pass = 0; pass < passes; pass++)
            {
                for (int i = 0; i < N; i++)
                {
                    float s = i / (float)(N - 1);
                    int im = Math.Max(0, i - 1), ip = Math.Min(N - 1, i + 1);
                    float tx = pts[ip][0] - pts[im][0], ty = pts[ip][1] - pts[im][1];
                    float tl = (float)Math.Sqrt(tx * tx + ty * ty) + 1e-4f;
                    float nx = -ty / tl, ny = tx / tl;
                    float lk = Lick(s, t, 3) * wav;
                    float r = rr[i] * (1f + (ghost ? 0.0f : 0.42f * lk));
                    float off = (ghost ? 0f : r * 0.28f * lk);
                    float cx = pts[i][0] + nx * off + _shx, cy = pts[i][1] + ny * off + _shy;
                    if (r < 0.7f) continue;
                    if (ghost) { p.Disc(cx, cy, r + 0.8f, ORA, 1f); continue; }
                    if (pass == 0) p.Disc(cx, cy, r + 1.7f, OUT, 1f);
                    else if (pass == 1) p.Disc(cx, cy, r, PxColor.Mix(DKR, HOT, hotK * 0.5f), 1f);
                    else if (pass == 2) p.Disc(cx, cy, r * 0.88f, PxColor.Mix(RED, HOT, 0.2f + hotK * 0.5f), 1f);
                    else if (pass == 3) p.Disc(cx, cy, r * 0.68f, PxColor.Mix(ORA, HOT, hotK * 0.6f), 1f);
                    else if (pass == 4)
                    {
                        if (r > 3.0f) p.Disc(cx, cy, r * 0.34f, PxColor.Mix(YEL, WHT, hotK), 1f);
                        if (r > 6.0f) p.Disc(cx, cy, r * 0.15f, PxColor.Mix(HOT, WHT, hotK), 1f);
                    }
                }
            }
            // 背侧焰舌：沿脊线外法向甩出的一排小火舌（渐细圆盘串，外暗红内橙黄）
            if (!ghost)
            {
                for (int k = 0; k < 11; k++)
                {
                    float uq = 0.08f + 0.86f * k / 10f + 0.02f * (float)Math.Sin(t * 6f + k * 1.7f);
                    int i = PxMath.ClampInt((int)(uq * (N - 1)), 2, N - 3);
                    int i2 = Math.Min(N - 1, i + 5);
                    float dx = pts[i2][0] - pts[i][0], dy = pts[i2][1] - pts[i][1];
                    float dl = (float)Math.Sqrt(dx * dx + dy * dy) + 1e-4f;
                    float nx = -dy / dl, ny = dx / dl;
                    if ((k & 1) == 0) { nx = -nx; ny = -ny; }
                    float fl = 0.55f + 0.45f * (float)Math.Sin(t * 9.5f + k * 2.3f);
                    float len = rr[i] * (0.9f + 1.3f * fl);
                    float bx = pts[i][0] + _shx, by = pts[i][1] + _shy;
                    int n = Math.Max(3, (int)(len / 2.4f));
                    for (int pass = 0; pass < 2; pass++)
                    for (int j = 0; j < n; j++)
                    {
                        float q = j / (float)(n - 1);
                        float px = bx + nx * (rr[i] * 0.62f + len * q) + dx / dl * len * 0.25f * q;
                        float py = by + ny * (rr[i] * 0.62f + len * q) + dy / dl * len * 0.25f * q;
                        float tr = rr[i] * 0.34f * (1f - q) + 0.8f;
                        if (pass == 0) p.Disc(px, py, tr + 1.0f, OUT, 1f);
                        else
                        {
                            p.Disc(px, py, tr, q < 0.45f ? ORA : RED, 1f);
                            if (q < 0.55f) p.Disc(px, py, tr * 0.5f, YEL, 1f);
                        }
                    }
                }
            }
            p.Fade = baseFade;
        }

        // ---------- 实绘龙首分件（刚性变换，保持清晰） ----------

        private void DrawHead(PxPainter p, float hx, float hy, float angDeg, float t, float alpha, float hotK)
        {
            if (alpha <= 0.01f) return;
            float rad = angDeg * PxStick.Deg;
            float c = (float)Math.Cos(rad), s = (float)Math.Sin(rad);
            const float sc = 1.0f;
            float baseFade = p.Fade;
            p.Fade = baseFade * alpha;
            _headAng = angDeg;
            // 口部世界坐标（立绘 160,92）
            _mouthX = hx + (160f - 160f) * sc + (0f) + _shx;
            _mouthY = hy + _shy;
            _mouthX = hx + (-0f) * c - (-0f) * s + _shx;
            _mouthX = hx + _shx; _mouthY = hy + _shy;
            int x0 = 100, x1 = 200, y0 = 0, y1 = 100;
            for (int y = y0; y <= y1 && y < AH; y++)
            {
                int row = y * AW;
                for (int x = x0; x <= x1 && x < AW; x++)
                {
                    sbyte si = _idx[row + x];
                    if (si < 0) continue;
                    // 长须区（左下细须 x<116,y>62）随呼吸轻摆；角鬃外缘（y<28）微抖
                    float lx = x - 160f, ly = y - 92f;
                    float sway = 0f;
                    if (x < 116 && y > 58) sway = (float)Math.Sin(t * 8.0f + y * 0.12f) * 2.2f * PxMath.Seg(x, 116f, 90f);
                    else if (y < 30) sway = (float)Math.Sin(t * 7.0f + x * 0.10f) * 1.2f;
                    float wx = hx + (lx * c - ly * s) * sc + _shx + sway;
                    float wy = hy + (lx * s + ly * c) * sc + _shy;
                    uint col = _pal[si];
                    if (hotK > 0.02f) col = PxColor.Mix(col, WHT, hotK * 0.85f);
                    p.Dot(wx, wy, col, 1f);
                }
            }
            p.Fade = baseFade;
        }

        // ---------- 喷息火流分件 + 前端扇形火墙 ----------

        private void DrawBreath(PxPainter p, float mouthX, float mouthY, float angDeg, float t, float prog, float alpha)
        {
            if (prog <= 0.01f || alpha <= 0.01f) return;
            float dir = (36f + angDeg * 0.45f) * PxStick.Deg;
            float delta = dir - 45f * PxStick.Deg;
            float c = (float)Math.Cos(delta), s = (float)Math.Sin(delta);
            const float sc = 1.18f;
            float baseFade = p.Fade;
            p.Fade = baseFade * alpha;
            for (int y = 0; y < BH; y++)
            {
                int row = y * BW;
                for (int x = 0; x < BW; x++)
                {
                    sbyte si = _bidx[row + x];
                    if (si < 0) continue;
                    float ax = (x - 1) * sc, ay = (y - 1) * sc;
                    float q = (float)Math.Sqrt(ax * ax + ay * ay) / (132f * sc * 0.96f);
                    if (q > prog) continue;
                    float wob = (float)Math.Sin(q * 14f - t * 20f) * 4.5f * PxMath.Clamp(q * 3f) * (1f - 0.4f * q);
                    float px = ax * c - ay * s + wob * (-s);
                    float py = ax * s + ay * c + wob * c;
                    uint col = _pal[si];
                    float a = 1f;
                    if (q > prog - 0.06f) a = 1f - (q - (prog - 0.06f)) / 0.06f;
                    if (q < 0.06f) a *= 0.45f + q / 0.06f * 0.55f;
                    p.Dot(mouthX + px, mouthY + py, col, a);
                }
            }
            p.Fade = baseFade;

            // 前端扇形火墙：火流尽头的翻卷火舌扇面
            float reach = prog * 132f * sc * 0.92f;
            float fx = mouthX + (float)Math.Cos(dir) * reach;
            float fy = mouthY + (float)Math.Sin(dir) * reach;
            DrawFanWall(p, fx, fy, dir, t, PxMath.Clamp(prog * 1.4f, 0f, 1f), alpha);
        }

        private void DrawFanWall(PxPainter p, float fx, float fy, float dir, float t, float k, float alpha)
        {
            if (k <= 0.02f) return;
            float baseFade = p.Fade;
            p.Fade = baseFade * alpha;
            const int tongues = 7;
            for (int i = 0; i < tongues; i++)
            {
                float a = dir + (i - (tongues - 1) * 0.5f) * 0.20f + 0.05f * (float)Math.Sin(t * 11f + i);
                float len = (30f + 34f * PxStick.H(91, i, 1)) * k * (0.8f + 0.2f * (float)Math.Sin(t * 17f + i * 2f));
                float tx = (float)Math.Cos(a), ty = (float)Math.Sin(a);
                int n = (int)(len / 3f);
                for (int j = 0; j < n; j++)
                {
                    float q = j / (float)Math.Max(1, n);
                    float rr = (1f - q) * (5.5f + 3.5f * k);
                    float x = fx + tx * j * 3.2f, y = fy + ty * j * 3.2f;
                    p.Disc(x, y, rr + 1.2f, OUT, 1f);
                    p.Disc(x, y, rr, q < 0.35f ? YEL : q < 0.7f ? ORA : RED, 1f);
                    if (q < 0.3f) p.Disc(x, y, rr * 0.55f, HOT, 1f);
                }
            }
            // 扇面烟云
            DrawFireCloud(p, fx + (float)Math.Cos(dir) * 18f, fy + (float)Math.Sin(dir) * 18f, 34f * k, 1f, 0.95f, 0f, 0.9f);
            p.Fade = baseFade;
        }

        // ---------- 爆燃云团 / 宝珠环 / 冲击波 / 冲击帧 ----------

        private void DrawFireCloud(PxPainter p, float cx, float cy, float r, float age, float alpha, float hotK, float seedK)
        {
            if (alpha <= 0.01f || r < 1f) return;
            float baseFade = p.Fade;
            p.Fade = baseFade * alpha;
            int n = 16;
            for (int i = 0; i < n; i++)
            {
                float ang = PxStick.H(51, i, 1) * PxStick.Tau;
                float rad = r * (0.15f + 0.75f * PxStick.H(51, i, 2)) * (0.55f + 0.45f * age);
                float br = r * (0.22f + 0.24f * PxStick.H(51, i, 3)) * (1.05f - 0.35f * age);
                float x = cx + (float)Math.Cos(ang) * rad, y = cy + (float)Math.Sin(ang) * rad * seedK;
                p.Disc(x, y, br, DKR, 1f);
                p.Disc(x - br * 0.08f, y - br * 0.08f, br * 0.80f, PxColor.Mix(RED, HOT, hotK * 0.4f), 1f);
                p.Disc(x - br * 0.14f, y - br * 0.14f, br * 0.56f, PxColor.Mix(ORA, HOT, hotK * 0.5f), 1f);
                p.Disc(x - br * 0.18f, y - br * 0.18f, br * 0.32f, PxColor.Mix(YEL, WHT, hotK), 1f);
                if (br > 7f) p.Disc(x - br * 0.22f, y - br * 0.22f, br * 0.14f, WHT, 0.85f);
            }
            p.Fade = baseFade;
        }

        private void DrawOrbRing(PxPainter p, float cx, float cy, float r, float t, float alpha)
        {
            if (alpha <= 0.01f) return;
            float baseFade = p.Fade;
            p.Fade = baseFade * alpha;
            const int n = 8;
            for (int i = 0; i < n; i++)
            {
                float a = PxStick.Tau * i / n + t * 0.9f;
                float x = cx + (float)Math.Cos(a) * r, y = cy + (float)Math.Sin(a) * r * 0.72f;
                p.Glow(x, y, 11f, ORA, 0.55f);
                p.Disc(x, y, 5.2f, DKR, 1f);
                p.Disc(x, y, 4.2f, RED, 1f);
                p.Disc(x, y, 2.8f, ORA, 1f);
                p.Disc(x, y, 1.4f, YEL, 1f);
                p.Dot(x - 1f, y - 1f, WHT, 0.9f);
            }
            p.Fade = baseFade;
        }

        private void DrawArray(PxPainter p, float cx, float cy, float rx, float ry, uint col, float a, float spin)
        {
            if (a <= 0.01f) return;
            PxStick.Ring(p, cx, cy, rx, ry, 2f, col, a * 0.95f);
            PxStick.Ring(p, cx, cy, rx * 0.78f, ry * 0.78f, 1.5f, col, a * 0.7f, 0.045f, spin);
            PxStick.Ring(p, cx, cy, rx * 0.48f, ry * 0.48f, 2f, ORA, a * 0.8f, 0.07f, -spin);
            // 阵纹刻度
            for (int i = 0; i < 24; i++)
            {
                float ang = PxStick.Tau * i / 24f + spin;
                float c = (float)Math.Cos(ang), s = (float)Math.Sin(ang);
                float r0 = i % 3 == 0 ? 0.62f : 0.84f;
                p.Line(cx + c * rx * r0, cy + s * ry * r0, cx + c * rx * 0.97f, cy + s * ry * 0.97f, col, a * 0.8f);
            }
        }

        private void DrawSwirl(PxPainter p, float cx, float cy, float t, float u)
        {
            float env = PxMath.Seg(u, 0.005f, 0.045f) * (1f - PxMath.Seg(u, 0.185f, 0.235f));
            if (env <= 0.01f) return;
            float prog = PxMath.Clamp(u / 0.225f);
            for (int i = 0; i < 46; i++)
            {
                float ph = PxStick.H(7, i, 1);
                float cyc = prog * 1.5f + ph;
                float q = cyc - (float)Math.Floor(cyc);
                float ang = PxStick.H(7, i, 2) * PxStick.Tau + q * 4.2f + t * 2.0f;
                float r = (1f - q) * (60f + 95f * PxStick.H(7, i, 3)) + 10f;
                float x = cx + (float)Math.Cos(ang) * r;
                float y = cy + (float)Math.Sin(ang) * r * 0.55f + (1f - q) * 18f;
                uint col = q < 0.35f ? YEL : q < 0.65f ? ORA : RED;
                p.Dot(x, y, col, env * (0.5f + 0.5f * (1f - q)));
                if (q < 0.6f)
                {
                    float ang0 = ang - 0.16f, r1 = r + 9f;
                    p.Line(x, y, cx + (float)Math.Cos(ang0) * r1, cy + (float)Math.Sin(ang0) * r1 * 0.55f + (1f - q) * 18f, RED, env * 0.5f);
                }
            }
        }

        private void DrawEmbers(PxPainter p, float[] pose, float u, float t)
        {
            float k = PxMath.Seg(u, 0.84f, 0.875f);
            if (k <= 0.01f) return;
            float fade = 1f - PxMath.Seg(u, 0.90f, 0.995f);
            if (fade <= 0.01f) return;
            const int N = 80;
            for (int i = 0; i < N; i++)
            {
                float delay = 0.05f * PxStick.H(33, i, 1);
                float age = PxMath.Clamp((u - 0.84f - delay) / 0.13f);
                if (age <= 0f) continue;
                float which = PxStick.H(33, i, 2);
                int node = Math.Min(5, (int)(which * 6f));
                float bx = pose[4 + node * 2] + PxStick.HS(33, i, 3) * 18f;
                float by = pose[5 + node * 2] + PxStick.HS(33, i, 4) * 18f;
                float ang = PxStick.H(33, i, 5) * PxStick.Tau;
                float spd = 24f + 52f * PxStick.H(33, i, 6);
                float x = bx + (float)Math.Cos(ang) * spd * age + (float)Math.Sin(t * 3f + i) * 4f * age;
                float y = by + (float)Math.Sin(ang) * spd * age * 0.7f - 26f * age;
                float a = fade * (1f - age * 0.55f);
                uint col = age < 0.35f ? YEL : age < 0.65f ? ORA : RED;
                float sz = age < 0.3f ? 2.6f : age < 0.6f ? 2.0f : 1.4f;
                p.Disc(x, y, sz, col, a);
                if (age < 0.5f) p.Dot(x, y, HOT, a * 0.8f);
            }
        }

        // ---------- 主绘制 ----------

        private void DrawBackShow(PxPainter p, float u, float frame)
        {
            float t = _t;
            // 地面法阵：蓄势亮起 → 爆发闪亮 → 收势渐灭
            float arr = PxMath.Seg(u, 0.0f, 0.05f) * (1f - PxMath.Seg(u, 0.86f, 0.985f));
            if (arr > 0.01f)
            {
                float pulse = 0.75f + 0.25f * (float)Math.Sin(t * 13f);
                float burstK = PxMath.Seg(u, 0.42f, 0.45f) * (1f - PxMath.Seg(u, 0.50f, 0.62f));
                DrawArray(p, 200f, 368f, 132f + 12f * burstK, 27f + 3f * burstK, PxColor.Mix(RED, ORA, 0.3f + 0.5f * burstK), arr * pulse * 0.85f, t * 0.5f);
                if (burstK > 0.02f) DrawArray(p, 200f, 368f, 92f, 19f, YEL, arr * burstK * 0.8f, -t * 0.9f);
            }
            DrawSwirl(p, 200f, 292f, t, u);
            // 冲击波环
            DrawShock(p, 0.428f, 200f, 210f, 150f, 100f, 0.30f, maxA: 0.95f, col: ORA);
            DrawShock(p, 0.585f, 318f, 242f, 130f, 80f, 0.28f, maxA: 0.9f, col: ORA);
            DrawShock(p, 0.282f, 250f, 200f, 90f, 150f, 0.18f, maxA: 0.6f, col: RED);
        }

        private void DrawShock(PxPainter p, float u0, float cx, float cy, float r1, float thick, float dur, float maxA, uint col)
        {
            float u = PxMath.Clamp(_t / Duration);
            float q = (u - u0) / dur;
            if (q <= 0f || q >= 1f) return;
            float r = 24f + (r1 - 24f) * PxMath.OutCubic(q);
            float a = maxA * (1f - q) * (1f - q);
            PxStick.Ring(p, cx + _shx, cy + _shy, r, r * 0.72f, thick * (1f - 0.6f * q) + 1f, col, a);
            PxStick.Ring(p, cx + _shx, cy + _shy, r * 0.86f, r * 0.86f * 0.72f, 1.6f, YEL, a * 0.7f);
        }

        private void DrawShow(PxPainter p, float u, float frame)
        {
            float t = _t;
            UpdateShake(t, u);
            float hotK = FlashK(frame);
            float alpha = PxMath.Seg(u, 0.045f, 0.085f) * (1f - PxMath.Seg(u, 0.87f, 0.935f));
            EvalPose(u, _pose);

            // 1) 速度线（爆发弹射 / 喷息冲刺）
            float spDash = PxMath.Seg(u, 0.268f, 0.288f) * (1f - PxMath.Seg(u, 0.35f, 0.385f));
            if (spDash > 0.02f)
                PxStick.SpeedLines(p, 200f + _shx, 230f + _shy, 0.78f, -0.62f, 300f, 210f, 18, 5, YEL, spDash * 0.85f);
            float spBreath = PxMath.Seg(u, 0.58f, 0.60f) * (1f - PxMath.Seg(u, 0.72f, 0.78f));
            if (spBreath > 0.02f)
                PxStick.SpeedLines(p, 300f + _shx, 240f + _shy, 0.78f, 0.62f, 170f, 120f, 10, 17, HOT, spBreath * 0.75f);

            // 2) 多段残影 smear（弹射与冲顶窗口）
            float sm = PxMath.Seg(u, 0.272f, 0.286f) * (1f - PxMath.Seg(u, 0.36f, 0.392f));
            if (sm > 0.03f)
            {
                float[] gp = new float[Stride];
                PxStick.Smear(p, u, 0.052f, 3, 0.55f, uu =>
                {
                    float vv = PxMath.Clamp(uu, 0f, 1f);
                    EvalPose(vv, gp);
                    float fade = p.Fade;
                    DrawRibbon(p, gp, t - 0.05f, sm * 0.75f, 0f, true);
                    float oldX = _mouthX, oldY = _mouthY, oldShx = _shx, oldShy = _shy;
                    _shx = oldShx; _shy = oldShy;
                    // 残影龙头：仅橙色剪影（压暗调色板）
                    DrawGhostHead(p, gp, sm * 0.8f);
                    p.Fade = fade;
                });
            }

            // 3) 月牙焰刃（弹射 / 冲顶拖尾）
            float cr = PxMath.Seg(u, 0.272f, 0.29f) * (1f - PxMath.Seg(u, 0.36f, 0.395f));
            if (cr > 0.03f)
            {
                float sweep = PxMath.Seg(u, 0.275f, 0.36f);
                float a0 = -1.9f + sweep * 1.1f;
                PxStick.Crescent(p, 212f + _shx, 214f + _shy, 132f, a0, a0 + 1.25f, 15f, 0.9f, WHT, YEL, ORA, cr * 0.95f, 3, 0.09f, 0.55f);
                PxStick.Crescent(p, 186f + _shx, 246f + _shy, 96f, a0 + 0.5f, a0 + 1.5f, 10f, 0.85f, HOT, ORA, RED, cr * 0.8f, 2, 0.10f, 0.5f);
            }

            // 4) 躯干火焰缎带 + 龙首
            float breathProg = PxMath.Seg(u, 0.585f, 0.645f) * (1f - PxMath.Seg(u, 0.752f, 0.792f));
            bool breathing = breathProg > 0.01f;
            DrawRibbon(p, _pose, t, alpha, hotK, false);
            if (breathing)
            {
                // 喷息时前半身稳住、后段甩尾：按时间给尾部一点附加甩动
                float tail = 6f * (float)Math.Sin(t * 10f);
                _pose[14] += tail; _pose[15] -= tail * 0.4f;
            }
            DrawHead(p, _pose[1], _pose[2], _pose[3], t, alpha, hotK);

            // 5) 喷息火流 + 前探咬合冲击帧（龙头前探的咬合闪光）
            if (breathing && alpha > 0.02f)
                DrawBreath(p, _mouthX, _mouthY, _headAng, t, breathProg, alpha);

            // 6) 炸开爆燃云团 / 宝珠环（顶点 0.43~0.53）
            float bq = (u - 0.43f) / 0.115f;
            if (bq > 0f && bq < 1f && !breathing)
            {
                float cloudA = 1f - PxMath.Seg(bq, 0.55f, 1f);
                DrawFireCloud(p, 224f + _shx, 208f + _shy, 74f + 20f * bq, bq, cloudA * 0.95f, hotK, 1f);
                if (bq > 0.12f && bq < 0.85f)
                    DrawOrbRing(p, 224f + _shx, 206f + _shy, 56f + 78f * PxMath.OutQuad(bq), t, (1f - PxMath.Seg(bq, 0.6f, 0.85f)) * 0.95f);
            }

            // 7) 冲击帧（白闪锯齿爆 + 放射线）
            int fi = (int)Math.Floor(frame + 1e-4f);
            PxStick.Impact(p, 232f + _shx, 178f + _shy, t, 39f / 30f, 36f, 1f, WHT, YEL, HOT, 61, 8, 0.14f);
            PxStick.Impact(p, 252f + _shx, 180f + _shy, t, 49f / 30f, 42f, 1f, WHT, YEL, ORA, 62, 9, 0.15f);
            PxStick.Impact(p, 214f + _shx, 206f + _shy, t, 77f / 30f, 128f, 1f, WHT, HOT, YEL, 63, 12, 0.26f);
            PxStick.Impact(p, 330f + _shx, 244f + _shy, t, 104f / 30f, 70f, 0.95f, WHT, HOT, YEL, 64, 11, 0.22f);

            // 8) 碎裂余烬
            DrawEmbers(p, _pose, u, t);

        }

        private void DrawGhostHead(PxPainter p, float[] gp, float alpha)
        {
            float rad = gp[3] * PxStick.Deg;
            float c = (float)Math.Cos(rad), s = (float)Math.Sin(rad);
            float hx = gp[1] + _shx, hy = gp[2] + _shy;
            float baseFade = p.Fade;
            p.Fade = baseFade * alpha;
            for (int y = 0; y <= 100 && y < AH; y++)
            {
                int row = y * AW;
                for (int x = 100; x <= 200 && x < AW; x++)
                {
                    if (_idx[row + x] < 0) continue;
                    if (((x + y) & 1) != 0) continue;
                    float lx = x - 160f, ly = y - 92f;
                    float wx = hx + lx * c - ly * s;
                    float wy = hy + lx * s + ly * c;
                    p.Disc(wx, wy, 0.8f, ORA, alpha * 0.85f);
                }
            }
            p.Fade = baseFade;
        }
    }
}
