using System;

namespace Code.Combat.Fx.PixelFx
{
    /// <summary>
    /// 火龙·升龙（2026-12 东方火龙样板，v5 实绘像素立绘 + 程序动画/火焰 + 升龙动作编排）：
    /// 主素材是 PxFireDragonArt 的原创手绘像素风炎龙立绘（201×240、27 色量化 + 1px 深红黑描边），
    /// 喷息是 PxFireDragonBreathArt 的手绘火焰喷流（与龙同色板）。
    /// 编排（PxFireDragon.Pose.cs，400×400 画布，6.0s / 30fps / 180 帧循环，dark 底）：
    /// 0%–16% 预备蓄势（法阵纹/焰环亮起、火星内聚）→ 16%–32% 盘龙起势（灼烧显现+螺旋火卷碎石上升）
    /// → 32%–46% 升龙冲刺（旋转倾斜急冲、月牙焰刃拖尾+残影+上挑斩弧）
    /// → 46%–65% 顶点爆发/盘踞龙吟（squash→弹起、爆燃云团+火焰宝珠环+冲击波+碎石+震屏）
    /// → 65%–86% 喷息（口前聚能起口、手绘火流伸展摆动、前端扇形火墙+云团爆燃）
    /// → 86%–100% 余波消散（尾→头灼烧溶解、余烬飘散、法阵余光渐熄）。
    /// 顶点爆发与喷息起喷各含 1–2 帧高对比白/亮黄闪冲击帧（放射光+白热化龙身+震屏 2–3px）。
    /// 程序层：旋转/缩放贴图反变换采样（无空洞）、法阵纹、焰环、螺旋火卷、碎石、月牙焰刃、残影、
    /// 冲击波环、爆燃云团、宝珠环、扇形火墙、火星/余烬。纯 PxPainter 逐像素，无 UnityEngine 依赖。
    /// </summary>
    public sealed partial class PxFireDragon : IPxEffect
    {
        public const int FrameW = 400;
        public const int FrameH = 400;
        public const int FrameOx = 0;
        public const int FrameOy = 0;
        public const float Duration = 6.0f;
        public const int Fps = 30;

        public static readonly PxEffectMeta Meta = new PxEffectMeta("fire-dragon", "火龙·升龙",
            FrameW, FrameH, FrameOx, FrameOy, Duration, Fps, "dark");

        private const float Tau = (float)(Math.PI * 2.0);
        private const int AW = PxFireDragonArt.W;
        private const int AH = PxFireDragonArt.H;
        private const int MouthLX = 160;   // 龙口（张开的口腔中心）在立绘内坐标
        private const int MouthLY = 92;
        private const int HeadSeedX = 140; // 测地显现起点（龙首颅心）
        private const int HeadSeedY = 60;

        // 关键时间点（uT 0..1）
        private const float U_Emerge = 0.045f;   // 开始灼烧显现
        private const float U_Breath = 0.655f;   // 喷息起喷 / 冲击帧 B
        private const float U_Dissolve = 0.860f; // 收势溶解

        private static readonly uint OUT = PxColor.Hex("#2a0808");
        private static readonly uint DKR = PxColor.Hex("#a01a14");
        private static readonly uint RED = PxColor.Hex("#f2541d");
        private static readonly uint ORA = PxColor.Hex("#ff9e2e");
        private static readonly uint YEL = PxColor.Hex("#ffe76a");
        private static readonly uint HOT = PxColor.Hex("#fff6b8");
        private static readonly uint WHT = PxColor.Hex("#ffffff");

        // 喷流实绘素材：根部（RootX,RootY）对齐龙口，朝右下 45° 喷出
        private const int BW = PxFireDragonBreathArt.W;
        private const int BH = PxFireDragonBreathArt.H;
        private const float DiagNX = -0.70711f;   // 喷流横向法向
        private const float DiagNY = 0.70711f;
        private const float DirX = 0.70711f;      // 喷流主方向（右下 45°）
        private const float DirY = 0.70711f;

        private readonly sbyte[] _idx = new sbyte[AW * AH];
        private readonly float[] _order = new float[AW * AH];
        private readonly float[] _edgeW = new float[AW * AH];
        private readonly float[] _bright = new float[AW * AH];
        private readonly uint[] _pal = PxFireDragonArt.Pal;
        private readonly sbyte[] _bidx = new sbyte[BW * BH];
        private readonly float[] _bA = new float[BW * BH];
        private readonly float[] _bW = new float[BW * BH];
        private float _bLen = 1f;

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
            BuildSkeleton();
            BuildBreathData();
            uint s = 20261219u;
            for (int i = 0; i < _emX.Length; i++)
            {
                s = s * 1664525u + 1013904223u; _emX[i] = 16f + (s >> 8) % 368;
                s = s * 1664525u + 1013904223u; _emY[i] = 30f + (s >> 8) % 336;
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

        /// <summary>确定性伪随机 0..1（碎片/火星用，避免每帧分配）。</summary>
        private static float Hash(int k)
        {
            float v = (float)Math.Sin(k * 127.1f + 311.7f) * 43758.5453f;
            return v - (float)Math.Floor(v);
        }

        // ============================ 主绘制 ============================

        public void Draw(PxPainter p)
        {
            float uT = _t / Duration;
            float ph = Tau * uT;
            Pose pose = EvalPose(uT);
            FitPose(uT, ref pose);

            // 冲击帧（1–2 帧高对比白/亮黄闪）：顶点爆发、喷息起喷
            bool flashA = uT >= 0.4455f && uT < 0.4568f;
            bool flashB = uT >= 0.6530f && uT < 0.6642f;
            bool flash = flashA || flashB;
            float flashK = flash ? 1f : 0f;

            // 震屏：顶点急停、冲击帧、盘踞爆发、喷息起口；最大约 3px
            float shakeK = 0.9f * Win(uT, 0.405f, 0.435f, 0.450f, 0.485f)
                         + 1.0f * Win(uT, 0.452f, 0.478f, 0.520f, 0.565f)
                         + 1.0f * Win(uT, 0.650f, 0.672f, 0.700f, 0.745f)
                         + 1.0f * flashK;
            float shX = shakeK * 1.55f * (float)Math.Sin(ph * 17f + 1.1f);
            float shY = shakeK * 1.45f * (float)Math.Sin(ph * 23f + 0.3f);
            pose.X += shX; pose.Y += shY;

            float rIn = Smooth((uT - U_Emerge) / 0.135f);          // 起势：龙首→龙尾灼烧显现
            float pDis = Smooth((uT - U_Dissolve) / 0.125f);       // 收势：尾→头灼烧溶解
            float hiThr = 1f - pDis * 1.02f;

            // 1) 地面法阵纹 / 焰环 / 蓄力内聚火星 / 灼痕（最底层）
            DrawGround(p, ph, uT, shX, shY);
            // 2) 螺旋火卷 + 碎石（主体之下）
            DrawColumn(p, ph, uT, pose, shX, shY);
            // 3) 残影层 + 月牙焰刃拖尾（主体之下）
            DrawAfterimages(p, ph, uT);
            DrawSpeedLines(p, ph, uT, pose);
            DrawTrail(p, ph, uT);
            // 4) 顶点爆燃云团（主体之下）
            DrawApexCloud(p, ph, uT, pose, shX, shY);
            // 5) 主体：实绘立绘按姿态反变换采样（旋转/缩放无空洞）+ 显现/溶解/焰边摇曳（冲击帧白热化）
            DrawSprite(p, pose, ph, uT, rIn, hiThr, flash);
            // 6) 上挑月牙斩弧（主体之上，刀光式焰刃）
            DrawSlashArc(p, ph, uT);
            // 7) 喷息前端冲击环（火流之下）+ 龙口喷息（手绘火流素材 + 程序伸展/摆动/撕裂/火星）
            MainArtToCanvas(pose, MouthLX + 0.5f, MouthLY + 0.5f, out float mouthX, out float mouthY);
            DrawBreathBurstRing(p, ph, uT, mouthX + DirX * 130f, mouthY + DirY * 130f);
            DrawBreath(p, ph, uT, pose, mouthX, mouthY);
            // 8) 脉动暖光（光照缓冲）
            uint glow = PxColor.Rgb(255, 122, 42);
            float vis = Math.Min(rIn, Clamp01(hiThr));
            float pulse = 0.5f + 0.5f * (float)Math.Sin(ph * 2f);
            if (vis > 0.01f)
            {
                PoseToCanvas(pose, HeadSeedX, HeadSeedY, out float gx, out float gy);
                p.Add((int)gx, (int)gy, glow, (0.055f + 0.02f * pulse) * vis);
                PoseToCanvas(pose, PivotX, PivotY, out float cx2, out float cy2);
                p.Add((int)cx2, (int)cy2, glow, (0.02f + 0.012f * pulse) * vis);
            }
            // 9) 顶点/喷息冲击环、宝珠环、放射光、碎石、扇形火墙与前端火团
            DrawBurstOver(p, ph, uT, pose, mouthX, mouthY, shX, shY);
            if (flashA) DrawImpactFlash(p, uT, pose.X, pose.Y, 170f);
            if (flashB) DrawImpactFlash(p, uT, mouthX + DirX * 96f, mouthY + DirY * 96f, 120f);
            // 10) 四周火星 + 收尾余烬
            DrawEmbers(p, ph, uT, shX, shY);
            DrawDissolveEmbers(p, ph, uT, pose);
        }

        /// <summary>
        /// 主体立绘：骨骼关键姿态前向散点。每颗立绘像素经骨段刚性变换+关节窄带混合落到画布（最近邻整数落点），
        /// 保持像素颗粒；落点覆盖后再做 1px 空洞回填（左右/上下夹住才填，不破外轮廓）。
        /// 含显现/溶解阈值、焰边摇曳与冲击帧白热化。
        /// </summary>
        private void DrawSprite(PxPainter p, Pose pose, float ph, float uT, float rIn, float hiThr, bool flash)
        {
            if (rIn <= 0.002f || hiThr <= 0.002f) return;
            EvalSkel(uT, _skQX, _skQY, _skTh, out float _len);
            _stamp++;
            int minX = FrameW, minY = FrameH, maxX = -1, maxY = -1;
            for (int ay = 0; ay < AH; ay++)
            {
                for (int ax = 0; ax < AW; ax++)
                {
                    int i = ay * AW + ax;
                    if (_idx[i] < 0) continue;
                    float ord = _order[i];
                    if (ord >= rIn || ord >= hiThr) continue;
                    float px = ax + 0.5f, py = ay + 0.5f;
                    float w = _edgeW[i];
                    if (w > 0.02f)
                    {
                        px += w * (1.6f * (float)Math.Sin(ph * 2f + ay * 0.19f + ax * 0.06f) + 0.7f * (float)Math.Sin(ph * 3f + ay * 0.07f));
                        py += w * (1.1f * (float)Math.Sin(ph * 3f + ax * 0.16f + ay * 0.06f + 1.3f));
                    }
                    SkinPixel(i, px, py, _skQX, _skQY, _skTh, out float lx, out float ly);
                    LocalToCanvas(pose, lx, ly, out float wx, out float wy);
                    int x = (int)Math.Floor(wx), y = (int)Math.Floor(wy);
                    if (x < 0 || y < 0 || x >= FrameW || y >= FrameH) continue;
                    uint col;
                    if (flash)
                    {
                        float br = _bright[i];
                        col = br > 0.56f ? WHT : br > 0.34f ? HOT : br > 0.16f ? YEL : ORA;
                    }
                    else
                    {
                        col = _pal[_idx[i]];
                        if ((ord > rIn - 0.05f) || (ord > hiThr - 0.05f))
                        {
                            col = ((x + y) & 1) == 0 ? WHT : HOT;
                        }
                        else if (w > 0.25f && _bright[i] > 0.86f && (float)Math.Sin(ay * 0.55f - ph * 4f + ax * 0.27f) > 0.94f)
                        {
                            col = HOT;
                        }
                    }
                    int ci = y * FrameW + x;
                    _covStamp[ci] = _stamp; _covCol[ci] = col;
                    p.Px(x, y, col);
                    if (x < minX) minX = x; if (x > maxX) maxX = x;
                    if (y < minY) minY = y; if (y > maxY) maxY = y;
                }
            }
            if (maxX < minX) return;
            // 1px 空洞回填（两遍）：仅当左右或上下两侧均被覆盖才填，保持外轮廓完整
            for (int pass = 0; pass < 2; pass++)
            {
                int x0 = Math.Max(1, minX - 1), x1 = Math.Min(FrameW - 2, maxX + 1);
                int y0 = Math.Max(1, minY - 1), y1 = Math.Min(FrameH - 2, maxY + 1);
                for (int y = y0; y <= y1; y++)
                {
                    for (int x = x0; x <= x1; x++)
                    {
                        int ci = y * FrameW + x;
                        if (_covStamp[ci] == _stamp) continue;
                        int l = ci - 1, r = ci + 1, u = ci - FrameW, d = ci + FrameW;
                        bool lc = _covStamp[l] == _stamp, rc = _covStamp[r] == _stamp;
                        bool uc = _covStamp[u] == _stamp, dc = _covStamp[d] == _stamp;
                        if (!((lc && rc) || (uc && dc))) continue;
                        uint col = uc ? _covCol[u] : (lc ? _covCol[l] : (dc ? _covCol[d] : _covCol[r]));
                        _covStamp[ci] = _stamp; _covCol[ci] = col;
                        p.Px(x, y, col);
                    }
                }
            }
        }

        // ============================ 龙息：实绘火焰喷流 + 程序驱动 ============================

        /// <summary>解码喷流点阵 → 沿对角轴的进度 a(0 根→1 尖)、外缘权重、流长。</summary>
        private void BuildBreathData()
        {
            int rootSum = PxFireDragonBreathArt.RootX + PxFireDragonBreathArt.RootY;
            int maxSum = rootSum + 1;
            for (int y = 0; y < BH; y++)
            {
                string row = PxFireDragonBreathArt.Rows[y];
                for (int x = 0; x < BW; x++)
                {
                    sbyte si = PxFireDragonArt.IndexOf(row[x]);
                    _bidx[y * BW + x] = si;
                    if (si >= 0 && x + y > maxSum) maxSum = x + y;
                }
            }
            _bLen = (maxSum - rootSum) * 0.70711f;
            for (int y = 0; y < BH; y++)
                for (int x = 0; x < BW; x++)
                    _bA[y * BW + x] = Clamp01((x + y - rootSum) / (float)Math.Max(1, maxSum - rootSum));
            int n = BW * BH;
            int[] d = new int[n];
            for (int i = 0; i < n; i++) d[i] = -1;
            int[] q = new int[n];
            int qh = 0, qt = 0;
            for (int y = 0; y < BH; y++)
            {
                for (int x = 0; x < BW; x++)
                {
                    int i = y * BW + x;
                    if (_bidx[i] < 0) continue;
                    bool edge = x == 0 || x == BW - 1 || y == 0 || y == BH - 1
                                || _bidx[i - 1] < 0 || _bidx[i + 1] < 0 || _bidx[i - BW] < 0 || _bidx[i + BW] < 0;
                    if (edge) { d[i] = 1; q[qt++] = i; }
                }
            }
            while (qh < qt)
            {
                int cur = q[qh++]; int cx = cur % BW, cy = cur / BW;
                int cd = d[cur];
                if (cd >= 7) continue;
                if (cx > 0) { int k = cur - 1; if (_bidx[k] >= 0 && d[k] < 0) { d[k] = cd + 1; q[qt++] = k; } }
                if (cx < BW - 1) { int k = cur + 1; if (_bidx[k] >= 0 && d[k] < 0) { d[k] = cd + 1; q[qt++] = k; } }
                if (cy > 0) { int k = cur - BW; if (_bidx[k] >= 0 && d[k] < 0) { d[k] = cd + 1; q[qt++] = k; } }
                if (cy < BH - 1) { int k = cur + BW; if (_bidx[k] >= 0 && d[k] < 0) { d[k] = cd + 1; q[qt++] = k; } }
            }
            for (int i = 0; i < n; i++)
                _bW[i] = d[i] < 0 ? 0f : Clamp01(1f - (d[i] - 1) / 5f);
        }

        /// <summary>
        /// 喷息（u 0.655–0.878）：手绘火焰喷流沿口→右下 45° 伸展。
        /// 起喷 0.655→0.730 沿轴裁切拉长（前沿不规则锯齿+白热边+火星）；0.730→0.800 持续喷吐、整体轻摆、焰边撕裂；
        /// 0.800→0.878 前端断流散尽。根部锚定当前姿态的立绘口腔，贴近口腔 26px 内的龙首前景像素遮住根部。
        /// </summary>
        private void DrawBreath(PxPainter p, float ph, float uT, Pose pose, float mx, float my)
        {
            float pExt = Smooth((uT - U_Breath) / 0.075f);
            float pEnd = 1f - Smooth((uT - 0.800f) / 0.078f);
            float front = Math.Min(pExt, pEnd);
            if (front <= 0.01f) return;
            float alphaK = Smooth((uT - U_Breath) / 0.030f) * (uT <= 0.825f ? 1f : Smooth((0.878f - uT) / 0.053f));
            if (alphaK <= 0.01f) return;

            float rX = mx - 2f, rY = my - 2f;          // rX+RootX = mx-1：根部略缩进嘴内
            float bk = Math.Min(1f, pExt * 1.1f) * pEnd;

            // 暖光跟随喷流中段
            p.Add((int)(rX + DirX * 42f), (int)(rY + DirY * 42f), PxColor.Rgb(255, 140, 46), 0.11f * bk * alphaK);
            p.Add((int)(rX + DirX * 86f), (int)(rY + DirY * 86f), PxColor.Rgb(255, 120, 40), 0.08f * bk * alphaK * front);

            bool burning = pExt < 0.995f || pEnd < 0.995f;
            for (int y = 0; y < BH; y++)
            {
                for (int x = 0; x < BW; x++)
                {
                    int i = y * BW + x;
                    if (_bidx[i] < 0) continue;
                    float a = _bA[i];
                    float frontJ = front + 0.060f * (float)Math.Sin(x * 0.33f + y * 0.41f + ph * 5f)
                                          + 0.030f * (float)Math.Sin(x * 0.71f - y * 0.23f - ph * 7f);
                    if (a > frontJ) continue;
                    float w = _bW[i];
                    int sx = x, sy = y;
                    if (w > 0.02f)
                    {
                        sx = x - (int)Math.Round(w * 1.8f * (float)Math.Sin(ph * 3f + y * 0.31f + x * 0.14f));
                        sy = y - (int)Math.Round(w * 1.4f * (float)Math.Sin(ph * 2f + x * 0.27f + y * 0.11f + 1.1f));
                        if (sx < 0 || sx >= BW || sy < 0 || sy >= BH) continue;
                        if (_bidx[sy * BW + sx] < 0 || _bA[sy * BW + sx] > frontJ) continue;
                    }
                    if (a > 0.52f && w > 0.42f)
                    {
                        // 撕裂缺口：相位含垂直轴坐标 (x-y)，只在外缘咬出局部缺口，不横切火流成直线
                        float tear = (float)Math.Sin(a * 22f - ph * 5f + (x - y) * 0.58f + x * 0.13f);
                        if (tear > 0.72f && (a > frontJ - 0.10f || a > 0.82f)) continue;
                    }
                    uint c = _pal[_bidx[sy * BW + sx]];
                    if (burning && a > frontJ - 0.035f && ((x * 3 + y * 5) & 3) == 0) c = ((x + y) & 1) == 0 ? WHT : HOT;

                    // 整体轻摆：按行水平抖动（同一行内 x 连续平移 1:1，永不跳采样），杜绝对角/纵向直线缝
                    float rowAmp = 1.2f + 2.4f * (y / 132f);
                    int rowShift = (int)Math.Round(rowAmp * (float)Math.Sin(ph * 2.4f + y * 0.058f - 0.5f));
                    int cx = (int)rX + x + rowShift;
                    int cy = (int)rY + y;
                    if (cx < 0 || cy < 0 || cx >= FrameW || cy >= FrameH) continue;
                    // 口部让位：贴近口腔 26px 内的龙首前景像素遮住喷流根部
                    float ddx = cx - mx, ddy = cy - my;
                    if (ddx * ddx + ddy * ddy < 676f)
                    {
                        if (CanvasToArt(pose, cx + 0.5f, cy + 0.5f, out int ax, out int ay) && _idx[ay * AW + ax] >= 0) continue;
                    }
                    p.Dot(cx, cy, c, alphaK);
                }
            }

            // 前端散裂的程序火星/碎焰颗粒
            for (int i = 0; i < 24; i++)
            {
                float fp = uT * 3.4f + i * 0.137f;
                fp -= (float)Math.Floor(fp);
                float spd = 0.65f + 0.5f * ((i * 37 % 11) / 10f);
                float reach = _bLen * front * (0.42f + 0.60f * spd * fp);
                if (reach > 148f) reach = 148f;
                float lat = (float)Math.Sin(i * 2.7f + ph * 2f) * (4f + fp * 18f);
                float px = rX + DirX * reach + DiagNX * lat;
                float py = rY + DirY * reach + DiagNY * lat - fp * fp * 13f;
                if (px < 2f || px > FrameW - 3f || py < 2f || py > FrameH - 3f) continue;
                uint c = i % 4 == 0 ? HOT : i % 4 == 1 ? YEL : i % 4 == 2 ? ORA : RED;
                float al = alphaK * (1f - fp * 0.8f) * front;
                if (al <= 0.02f) continue;
                p.Dot(px, py, c, al);
                if ((i & 3) == 0) p.Dot(px + 1f, py, c, al * 0.7f);
            }
        }

        // ============================ 程序火星 / 焰屑 ============================

        private void DrawEmbers(PxPainter p, float ph, float uT, float shX, float shY)
        {
            float life = Smooth(uT / 0.06f) * Smooth((1f - uT) / 0.09f);
            if (life <= 0.01f) return;
            for (int i = 0; i < _emX.Length; i++)
            {
                float uu = uT * _emS[i] + _emP[i];
                uu -= (float)Math.Floor(uu);
                float x = _emX[i] + shX + 8f * (float)Math.Sin(ph + _emP[i] * Tau) + 12f * (_emP[i] - 0.5f) * uu;
                float y = _emY[i] + shY - uu * 20f;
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