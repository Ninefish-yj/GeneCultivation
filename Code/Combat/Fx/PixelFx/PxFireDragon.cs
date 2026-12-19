using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火龙（2026-12 东方火龙样板特效，v5 实绘像素立绘 + 程序动画/火焰叠加）：
    /// 主素材是 PxFireDragonArt 中的原创手绘像素风炎龙立绘（201×240、27 色量化 + 1px 深红黑描边）：
    /// 右上龙首朝右下俯冲（火焰鹿角鬃毛、楔形长吻开口獠牙、狭长金目、两条长焰须），
    /// 连续 S 形火焰缎带躯干（颈粗→胸腹宽→尾细），外弧一排向后倒的焰舌，左下分叉焰尾。
    /// 程序层：①按“龙首→龙尾”沿体表弧长测地序做像素灼烧显现/溶解（带亮黄白灼边）；
    /// ②整体缓慢浮动 ±3px；③仅对轮廓外缘焰舌/角鬃/焰须/尾缕做微位移摇曳（主体稳定）；④亮芯热浪高光跳动；
    /// ⑤脉动暖光；⑥口部对齐的五股独立锥形卷尖火舌喷息（亮芯窄、撕裂尖端碎成火星）；⑦四周飘散程序火星焰屑。
    /// 画布 320×260（原点 0,0 局部=画布），3.2s 循环、30fps、dark 底；纯 PxPainter 逐像素，无 UnityEngine 依赖。
    /// </summary>
    public sealed class PxFireDragon : IPxEffect
    {
        public const int FrameW = 320;
        public const int FrameH = 260;
        public const int FrameOx = 0;
        public const int FrameOy = 0;
        public const float Duration = 3.2f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("fire-dragon", "火龙",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "dark");

        private const float Tau = (float)(Math.PI * 2.0);
        private const int AW = PxFireDragonArt.W;
        private const int AH = PxFireDragonArt.H;
        private const int ArtX = 24;       // 立绘左上角在画布上的位置
        private const int ArtY = 8;
        private const int MouthLX = 160;   // 龙口（张开的口腔中心）在立绘内坐标
        private const int MouthLY = 92;
        private const int HeadSeedX = 140; // 测地显现起点（龙首颅心）
        private const int HeadSeedY = 60;

        private static readonly uint OUT = PxColor.Hex("#2a0808");
        private static readonly uint DKR = PxColor.Hex("#a01a14");
        private static readonly uint RED = PxColor.Hex("#f2541d");
        private static readonly uint ORA = PxColor.Hex("#ff9e2e");
        private static readonly uint YEL = PxColor.Hex("#ffe76a");
        private static readonly uint HOT = PxColor.Hex("#fff6b8");
        private static readonly uint WHT = PxColor.Hex("#ffffff");

        // 龙息五股锥形火舌：{偏转角, 长度, 基半宽, 卷曲}
        private static readonly float[] BreathAng = { -0.245f, -0.115f, 0.015f, 0.135f, 0.250f };
        private static readonly float[] BreathLen = { 54f, 70f, 86f, 68f, 50f };
        private static readonly float[] BreathWid = { 5.2f, 6.8f, 8.0f, 6.6f, 4.8f };
        private static readonly float[] BreathCurl = { 0.34f, 0.18f, -0.05f, -0.20f, -0.36f };

        private readonly sbyte[] _idx = new sbyte[AW * AH];
        private readonly float[] _order = new float[AW * AH];
        private readonly float[] _edgeW = new float[AW * AH];
        private readonly float[] _bright = new float[AW * AH];
        private readonly uint[] _pal = PxFireDragonArt.Pal;

        private readonly float[] _emX = new float[38];
        private readonly float[] _emY = new float[38];
        private readonly float[] _emP = new float[38];
        private readonly float[] _emS = new float[38];
        private readonly float[] _emZ = new float[38];

        private float _t;

        public PxFireDragon()
        {
            for (int y = 0; y < AH; y++)
            {
                string row = PxFireDragonArt.Rows[y];
                for (int x = 0; x < AW; x++)
                {
                    sbyte si = PxFireDragonArt.IndexOf(row[x]);
                    int i = y * AW + x;
                    _idx[i] = si;
                    if (si >= 0)
                    {
                        uint c = _pal[si];
                        float lum = (0.5f * (c & 255u) + 0.5f * ((c >> 8) & 255u)) / 255f;
                        _bright[i] = lum;
                    }
                }
            }
            BuildRevealOrder();
            BuildEdgeWeight();
            uint s = 20261219u;
            for (int i = 0; i < _emX.Length; i++)
            {
                s = s * 1664525u + 1013904223u; _emX[i] = 12f + (s >> 8) % 296;
                s = s * 1664525u + 1013904223u; _emY[i] = 24f + (s >> 8) % 206;
                s = s * 1664525u + 1013904223u; _emP[i] = ((s >> 8) & 1023) / 1024f;
                s = s * 1664525u + 1013904223u; _emS[i] = 0.6f + ((s >> 8) & 255) / 255f * 0.9f;
                s = s * 1664525u + 1013904223u; _emZ[i] = ((s >> 8) & 1) == 0 ? 1f : 2f;
            }
        }

        public void Update(float dt) { _t = (_t + dt) % Duration; }

        public void DrawBack(PxPainter p) { }

        // ============================ 预计算：显现顺序 / 边缘权重 ============================

        /// <summary>立绘内沿火焰缎带从龙首向龙尾的测地距离 → 显现/溶解顺序（头 0 → 尾 1），叠像素哈希抖动。</summary>
        private void BuildRevealOrder()
        {
            int n = AW * AH;
            int[] dist = new int[n];
            for (int i = 0; i < n; i++) dist[i] = -1;
            int[] q = new int[n];
            int qh = 0, qt = 0;
            int seed = HeadSeedY * AW + HeadSeedX;
            if (_idx[seed] < 0)
            {
                for (int r = 1; r < 20 && _idx[seed] < 0; r++)
                {
                    for (int dy = -r; dy <= r && _idx[seed] < 0; dy++)
                        for (int dx = -r; dx <= r; dx++)
                        {
                            int xx = HeadSeedX + dx, yy = HeadSeedY + dy;
                            if (xx < 0 || yy < 0 || xx >= AW || yy >= AH) continue;
                            if (_idx[yy * AW + xx] >= 0) { seed = yy * AW + xx; break; }
                        }
                }
            }
            dist[seed] = 0; q[qt++] = seed; int maxD = 0;
            while (qh < qt)
            {
                int cur = q[qh++]; int cx = cur % AW, cy = cur / AW;
                int cd = dist[cur];
                if (cd > maxD) maxD = cd;
                if (cx > 0) { int k = cur - 1; if (_idx[k] >= 0 && dist[k] < 0) { dist[k] = cd + 1; q[qt++] = k; } }
                if (cx < AW - 1) { int k = cur + 1; if (_idx[k] >= 0 && dist[k] < 0) { dist[k] = cd + 1; q[qt++] = k; } }
                if (cy > 0) { int k = cur - AW; if (_idx[k] >= 0 && dist[k] < 0) { dist[k] = cd + 1; q[qt++] = k; } }
                if (cy < AH - 1) { int k = cur + AW; if (_idx[k] >= 0 && dist[k] < 0) { dist[k] = cd + 1; q[qt++] = k; } }
            }
            float inv = 1f / Math.Max(1, maxD);
            for (int y = 0; y < AH; y++)
            {
                for (int x = 0; x < AW; x++)
                {
                    int i = y * AW + x;
                    if (dist[i] < 0) { _order[i] = 2f; continue; }
                    uint h = (uint)(x * 73856093 ^ y * 19349663);
                    float jit = ((h & 255u) / 255f - 0.5f) * 0.06f;
                    _order[i] = Clamp01(dist[i] * inv + jit);
                }
            }
        }

        /// <summary>到轮廓外缘的深度 → 摇曳权重（边缘=1，向内 10px 递减到 0）：只让焰舌/角鬃/焰须/尾缕抖动，主体稳定。</summary>
        private void BuildEdgeWeight()
        {
            int n = AW * AH;
            int[] d = new int[n];
            for (int i = 0; i < n; i++) d[i] = -1;
            int[] q = new int[n];
            int qh = 0, qt = 0;
            for (int y = 0; y < AH; y++)
            {
                for (int x = 0; x < AW; x++)
                {
                    int i = y * AW + x;
                    if (_idx[i] < 0) continue;
                    bool edge = x == 0 || x == AW - 1 || y == 0 || y == AH - 1
                                || _idx[i - 1] < 0 || _idx[i + 1] < 0 || _idx[i - AW] < 0 || _idx[i + AW] < 0;
                    if (edge) { d[i] = 1; q[qt++] = i; }
                }
            }
            while (qh < qt)
            {
                int cur = q[qh++]; int cx = cur % AW, cy = cur / AW;
                int cd = d[cur];
                if (cd >= 12) continue;
                if (cx > 0) { int k = cur - 1; if (_idx[k] >= 0 && d[k] < 0) { d[k] = cd + 1; q[qt++] = k; } }
                if (cx < AW - 1) { int k = cur + 1; if (_idx[k] >= 0 && d[k] < 0) { d[k] = cd + 1; q[qt++] = k; } }
                if (cy > 0) { int k = cur - AW; if (_idx[k] >= 0 && d[k] < 0) { d[k] = cd + 1; q[qt++] = k; } }
                if (cy < AH - 1) { int k = cur + AW; if (_idx[k] >= 0 && d[k] < 0) { d[k] = cd + 1; q[qt++] = k; } }
            }
            for (int i = 0; i < n; i++)
            {
                if (d[i] < 0) { _edgeW[i] = 0f; continue; }
                float w = 1f - (d[i] - 1) / 9f;
                _edgeW[i] = Clamp01(w);
            }
        }

        // ============================ 工具 ============================

        private static float Clamp01(float x) { return x < 0f ? 0f : x > 1f ? 1f : x; }

        private static float Smooth(float x)
        {
            x = Clamp01(x);
            return x * x * (3f - 2f * x);
        }

        private static float Win(float u, float a, float b, float c, float d)
        {
            if (u <= a || u >= d) return 0f;
            if (u < b) return Smooth((u - a) / (b - a));
            if (u <= c) return 1f;
            return Smooth((d - u) / (d - c));
        }

        // ============================ 主绘制 ============================

        public void Draw(PxPainter p)
        {
            float uT = _t / Duration;
            float ph = Tau * uT;
            float rIn = Smooth(uT / 0.085f);
            float rOut = Smooth((1f - uT) / 0.09f);
            float thr = Math.Min(rIn, rOut);
            if (thr <= 0.002f) return;
            bool burning = thr < 0.994f;

            float bobX = 1.4f * (float)Math.Sin(ph + 0.5f);
            float bobY = 3.0f * (float)Math.Sin(ph);
            float pulse = 0.5f + 0.5f * (float)Math.Sin(ph * 2f);

            // 1) 实绘立绘逐像素还原 + 灼烧显现/溶解 + 焰边摇曳 + 热浪高光
            for (int y = 0; y < AH; y++)
            {
                for (int x = 0; x < AW; x++)
                {
                    int i = y * AW + x;
                    if (_idx[i] < 0) continue;
                    float w = _edgeW[i];
                    int sx = x, sy = y;
                    if (w > 0.02f)
                    {
                        float dxw = w * (2.1f * (float)Math.Sin(ph * 2f + y * 0.19f + x * 0.06f) + 0.9f * (float)Math.Sin(ph * 3f + y * 0.07f));
                        float dyw = w * (1.5f * (float)Math.Sin(ph * 3f + x * 0.16f + y * 0.06f + 1.3f));
                        sx = x - (int)Math.Round(dxw);
                        sy = y - (int)Math.Round(dyw);
                        if (sx < 0 || sx >= AW || sy < 0 || sy >= AH) continue;
                    }
                    int si2 = sy * AW + sx;
                    sbyte ci = _idx[si2];
                    if (ci < 0) continue;
                    float ord = _order[si2];
                    if (ord >= thr) continue;
                    uint c = _pal[ci];
                    if (burning && ord > thr - 0.05f)
                    {
                        // 灼烧前沿：亮白/金黄火星边
                        c = ((x + y) & 1) == 0 ? WHT : HOT;
                    }
                    else if (w > 0.25f && _bright[si2] > 0.86f && (float)Math.Sin(y * 0.55f - ph * 4f + x * 0.27f) > 0.94f)
                    {
                        // 亮芯热浪高光：只在贴近焰缘的高亮处偶发跳动，不在主体上拉白线
                        c = HOT;
                    }
                    p.Px(ArtX + x + bobX, ArtY + y + bobY, c);
                }
            }

            // 2) 脉动暖光（写入光照缓冲）
            uint glow = PxColor.Rgb(255, 122, 42);
            float gk = (0.014f + 0.010f * pulse) * thr;
            for (int y = 0; y < AH; y += 3)
            {
                for (int x = 0; x < AW; x += 3)
                {
                    int i = y * AW + x;
                    if (_idx[i] < 0 || _order[i] >= thr || _bright[i] < 0.78f) continue;
                    p.Add((int)(ArtX + x + bobX), (int)(ArtY + y + bobY), glow, gk);
                }
            }
            p.Add((int)(ArtX + 140 + bobX), (int)(ArtY + 60 + bobY), glow, 0.055f * thr);

            // 3) 龙口喷息（程序火舌，与立绘口部对齐）
            DrawBreath(p, ph, uT, bobX, bobY);

            // 4) 四周程序火星/焰屑
            DrawEmbers(p, ph, uT);
        }

        // ============================ 龙息：五股独立锥形卷尖火舌 ============================

        private void DrawBreath(PxPainter p, float ph, float uT, float bobX, float bobY)
        {
            float bk = Win(uT, 0.32f, 0.40f, 0.74f, 0.86f);
            if (bk <= 0.01f) return;
            float baseA = 0.88f + 0.04f * (float)Math.Sin(ph * 2f);
            float bx = (float)Math.Cos(baseA), by = (float)Math.Sin(baseA);
            float mx = ArtX + MouthLX + bobX + bx * 3f;
            float my = ArtY + MouthLY + bobY + by * 3f;
            float grow = 0.30f + 0.70f * bk;

            p.Add((int)(mx + bx * 24f), (int)(my + by * 24f), PxColor.Rgb(255, 140, 46), 0.10f * bk);

            const int N = 18;
            float[] xs = new float[N], ys = new float[N];
            int[] order = { 0, 4, 1, 3, 2 };
            for (int oi = 0; oi < order.Length; oi++)
            {
                int k = order[oi];
                float off = (k - 2) * 0.9f;
                float pxn = -by, pyn = bx;
                float sx = mx + pxn * off, sy = my + pyn * off;
                float ang0 = baseA + BreathAng[k];
                float len = BreathLen[k] * grow * (0.84f + 0.16f * (float)Math.Sin(ph * 2f + k * 1.1f));
                float cx = sx, cy = sy;
                for (int j = 0; j < N; j++)
                {
                    float a = j / (float)(N - 1);
                    float ang = ang0 + BreathCurl[k] * a * a * 1.5f + 0.11f * a * (float)Math.Sin(ph * 2f + k * 1.7f + a * 4.5f);
                    if (j > 0)
                    {
                        cx += (float)Math.Cos(ang) * len / (N - 1);
                        cy += (float)Math.Sin(ang) * len / (N - 1);
                    }
                    xs[j] = cx; ys[j] = cy;
                }
                float maxw = BreathWid[k] * (0.72f + 0.28f * bk) * (0.85f + 0.15f * (float)Math.Sin(ph * 2f + k * 2.3f));
                DrawBreathTongue(p, xs, ys, N, maxw, k * 2.13f + 0.7f, ph);
                // 分叉卷尖：主股 58% 处裂出两条小卷叉
                if (k == 2 || k == 1 || k == 3)
                {
                    for (int f = -1; f <= 1; f += 2)
                    {
                        float[] fx = new float[8]; float[] fy = new float[8];
                        int st = (int)(N * 0.58f);
                        float fa = ang0 + BreathCurl[k] * 0.34f + f * (0.30f + 0.06f * (float)Math.Sin(ph * 2f + k + f));
                        float fx0 = xs[st], fy0 = ys[st];
                        float flen = len * (0.40f + 0.06f * (float)Math.Sin(ph * 2f + k * 3f + f * 2f));
                        for (int j = 0; j < 8; j++)
                        {
                            float a = j / 7f;
                            float ang = fa + f * 0.18f * a + 0.12f * a * (float)Math.Sin(ph * 2f + j + k);
                            if (j > 0)
                            {
                                fx0 += (float)Math.Cos(ang) * flen / 7f;
                                fy0 += (float)Math.Sin(ang) * flen / 7f;
                            }
                            fx[j] = fx0; fy[j] = fy0;
                        }
                        DrawBreathTongue(p, fx, fy, 8, maxw * 0.56f, k * 2.13f + f * 1.9f + 3.1f, ph);
                    }
                }
            }
            // 细碎火粒（沿喷息方向抛散，逐渐升腾熄灭）
            for (int i = 0; i < 16; i++)
            {
                float fp = uT * 3.3f + i * 0.137f;
                fp -= (float)Math.Floor(fp);
                float da = baseA + ((i % 5) - 2) * 0.075f;
                float dist = (5f + fp * 84f) * grow;
                float side = (float)Math.Sin(i * 2.7f + ph * 2f) * (1.5f + fp * 9f);
                float fx = mx + (float)Math.Cos(da) * dist - (float)Math.Sin(da) * side;
                float fy = my + (float)Math.Sin(da) * dist + (float)Math.Cos(da) * side - fp * fp * 9f;
                uint c = i % 4 == 0 ? HOT : i % 4 == 1 ? YEL : i % 4 == 2 ? ORA : RED;
                p.Dot(fx, fy, c, bk * (1f - fp * 0.75f));
                if ((i & 3) == 0) p.Dot(fx + 1f, fy, c, bk * (1f - fp * 0.75f) * 0.7f);
            }
        }

        private void DrawBreathTongue(PxPainter p, float[] xs, float[] ys, int n, float maxw, float seed, float ph)
        {
            float x0 = 1e9f, y0 = 1e9f, x1 = -1e9f, y1 = -1e9f;
            for (int i = 0; i < n; i++)
            {
                float m = maxw + 3f;
                if (xs[i] - m < x0) x0 = xs[i] - m;
                if (ys[i] - m < y0) y0 = ys[i] - m;
                if (xs[i] + m > x1) x1 = xs[i] + m;
                if (ys[i] + m > y1) y1 = ys[i] + m;
            }
            int ix0 = Math.Max(0, (int)x0), iy0 = Math.Max(0, (int)y0);
            int ix1 = Math.Min(FrameW - 1, (int)x1), iy1 = Math.Min(FrameH - 1, (int)y1);
            for (int py = iy0; py <= iy1; py++)
            {
                for (int px = ix0; px <= ix1; px++)
                {
                    float bestD = float.MaxValue, bestA = 0f;
                    for (int i = 0; i < n - 1; i++)
                    {
                        float ax = xs[i], ay = ys[i], bx = xs[i + 1], by = ys[i + 1];
                        float dx = bx - ax, dy = by - ay;
                        float l2 = dx * dx + dy * dy + 1e-5f;
                        float t = ((px - ax) * dx + (py - ay) * dy) / l2;
                        t = t < 0f ? 0f : t > 1f ? 1f : t;
                        float qx = ax + dx * t - px, qy = ay + dy * t - py;
                        float d2 = qx * qx + qy * qy;
                        if (d2 < bestD) { bestD = d2; bestA = (i + t) / (n - 1); }
                    }
                    float a = bestA;
                    float expand = 0.26f + 0.74f * Smooth(a / 0.30f);
                    float taper = a > 0.48f ? (float)Math.Pow(1f - (a - 0.48f) / 0.52f, 0.72f) : 1f;
                    float h = maxw * expand * taper * (1f + 0.16f * (float)Math.Sin(a * 21f - ph * 4f + seed));
                    if (h < 0.35f) continue;
                    float dist = (float)Math.Sqrt(bestD);
                    if (dist > h) continue;
                    if (a > 0.66f)
                    {
                        float tear = (float)Math.Sin(a * 39f - ph * 6f + seed * 2.7f);
                        if (tear > 0.30f && dist > h * 0.42f) continue;
                    }
                    float r = dist / h;
                    uint c;
                    if (a < 0.64f)
                    {
                        if (r < 0.13f) c = HOT;
                        else if (r < 0.24f) c = YEL;
                        else if (r < 0.50f) c = ORA;
                        else if (r < 0.76f) c = RED;
                        else c = DKR;
                    }
                    else
                    {
                        if (r < 0.32f) c = ORA;
                        else if (r < 0.64f) c = RED;
                        else c = DKR;
                    }
                    p.Px(px, py, c);
                }
            }
        }

        // ============================ 程序火星 / 焰屑 ============================

        private void DrawEmbers(PxPainter p, float ph, float uT)
        {
            float life = Smooth(uT / 0.06f) * Smooth((1f - uT) / 0.09f);
            if (life <= 0.01f) return;
            for (int i = 0; i < _emX.Length; i++)
            {
                float uu = uT * _emS[i] + _emP[i];
                uu -= (float)Math.Floor(uu);
                float x = _emX[i] + 7f * (float)Math.Sin(ph + _emP[i] * Tau) + 10f * (_emP[i] - 0.5f) * uu;
                float y = _emY[i] - uu * 18f;
                uint c = (i % 4) == 0 ? YEL : (i % 4) == 1 ? ORA : (i % 4) == 2 ? RED : DKR;
                float al = (0.55f + 0.35f * (float)Math.Sin(ph * 2f + i)) * life;
                p.Dot(x, y, c, al);
                if (_emZ[i] > 1.5f)
                {
                    p.Dot(x + 1f, y, c, al);
                    p.Dot(x, y + 1f, c, al * 0.7f);
                }
            }
        }
    }
}