using System;
using System.Collections.Generic;

namespace Code.Combat.Fx.BigFx
{
    /// <summary>
    /// 长时跨格轨迹规格（纯数据）：节点为局部画布坐标（px，x 向右、y 向下；节点 0 固定在 (0,0)）。
    /// 支持两点直线或 3–5 节点折线；跨 ≥16 格（目标 20–30 格），持续 3–8 秒。
    /// </summary>
    public sealed class TrailRequest
    {
        public float[] NodeX = new[] { 0f, 320f };
        public float[] NodeY = new[] { 0f, 0f };
        public BigFxElement Element = BigFxElement.Thunder;
        public float DurationSeconds = 4f;
        public int Seed = 1;

        /// <summary>逐节点实体绑定标记：true=该节点坐标运行时由实体位置驱动（空槽/死亡退回 NodeX/NodeY）；空或短于节点数按 false 补齐。</summary>
        public bool[] NodeActorBound;

        /// <summary>目标连锁（逐跳点亮）：true 时第 k 段在 SegmentStartSeconds[k] 起亮，false 全线同亮（旧行为）。</summary>
        public bool Sequential;

        /// <summary>逐跳传导窗口占寿命的比例（默认 0.55：前 55% 逐跳接通，后段保持并渐衰）。</summary>
        public float ChainWindow = 0.55f;

        /// <summary>
        /// 按世界格偏移构造「目标连锁」链：节点 0 = 施法者，节点 1..N = 各跳目标（全部按实体绑定）。
        /// 运行时按各实体当前位置逐帧刷新节点坐标；纯逻辑单测可先把位置写进 NodeX/NodeY 再 Build。
        /// </summary>
        public static TrailRequest FromActorChain(float[] pTileX, float[] pTileY, BigFxElement pElement,
            float pDurationSeconds = 4.5f, int pSeed = 1)
        {
            TrailRequest req = FromTileOffsets(pTileX, pTileY, pElement, pDurationSeconds, pSeed);
            req.Sequential = true;
            req.NodeActorBound = new bool[req.NodeX.Length];
            for (int i = 0; i < req.NodeActorBound.Length; i++) req.NodeActorBound[i] = true;
            return req;
        }

        /// <summary>按「世界格偏移」构造节点：tileY 为世界方向（向上为正），这里换算成画布 y 向下。</summary>
        public static TrailRequest FromTileOffsets(float[] pTileX, float[] pTileY, BigFxElement pElement,
            float pDurationSeconds = 4f, int pSeed = 1)
        {
            int n = pTileX != null ? pTileX.Length : 0;
            var req = new TrailRequest
            {
                Element = pElement,
                DurationSeconds = pDurationSeconds,
                Seed = pSeed,
                NodeX = new float[n],
                NodeY = new float[n]
            };
            for (int i = 0; i < n; i++)
            {
                req.NodeX[i] = pTileX[i] * TiledFxGeometry.PixelsPerTile;
                req.NodeY[i] = -(pTileY != null && i < pTileY.Length ? pTileY[i] : 0f) * TiledFxGeometry.PixelsPerTile;
            }
            return req;
        }
    }

    /// <summary>
    /// 长时跨格轨迹的纯逻辑口径：折线加密、包围盒分瓦片、寿命包络（满亮→渐衰）、节点电环半径、
    /// 沿线推进的脉冲位置。运行时宿主与离线渲染共用这一套数字，不各写一份。
    /// </summary>
    public sealed class TrailPlan
    {
        public const int MinNodes = 2;
        public const int MaxNodes = 5;
        public const float MinSpanTiles = 16f;
        public const float TargetSpanMinTiles = 20f;
        public const float MaxSpanTiles = 30f;
        /// <summary>目标连锁（Chained）单链放宽的最长跨度（格）；非连锁仍按 MaxSpanTiles=30。</summary>
        public const float MaxChainSpanTiles = 40f;
        public const float MinDuration = 3f;
        public const float MaxDuration = 8f;
        /// <summary>单段点亮后的爬升时间（秒）。</summary>
        public const float SegmentRampSeconds = 0.12f;
        public const float MinChainWindow = 0.20f;
        public const float MaxChainWindow = 0.70f;
        public const float MarginPx = 40f;
        private const float MinSampleStepPx = 8f;
        private const float MinLengthPx = 1f;

        public float[] NodeX;
        public float[] NodeY;
        public float[] PathX;
        public float[] PathY;
        public float[] PathS;
        public float LengthPx;
        public float LengthTiles;
        public float MinX, MinY, MaxX, MaxY;
        /// <summary>瓦片网格左上角（局部画布 px）。</summary>
        public float GridLeft, GridTop;
        public int Cols, Rows;
        public float DurationSeconds;
        public BigFxElement Element;
        public int Seed;
        /// <summary>是否按「逐跳点亮」传导（来自 TrailRequest.Sequential）。</summary>
        public bool Chained;
        /// <summary>逐节点实体绑定标记（拷贝自请求；纯逻辑侧只作记录）。</summary>
        public bool[] NodeActorBound;
        /// <summary>各段起点时间（秒），长度 = 节点数 - 1；非连锁时全 0。</summary>
        public float[] SegmentStartSeconds;
        /// <summary>各段直线长度（px），长度 = 节点数 - 1。</summary>
        public float[] SegmentLengthsPx;
        /// <summary>停跳截断：索引 ≥ 本值的段不再点亮（目标中途死亡时由宿主写入；默认 = 段数，即不截断）。</summary>
        public int StopSegmentExclusive;
        public int NodeCount { get { return NodeX != null ? NodeX.Length : 0; } }

        public static TrailPlan Build(TrailRequest pReq)
        {
            if (pReq == null || pReq.NodeX == null || pReq.NodeY == null) return null;
            int n = Math.Min(pReq.NodeX.Length, pReq.NodeY.Length);
            if (n < MinNodes) return null;
            if (n > MaxNodes) n = MaxNodes;

            float duration = PxClamp(pReq.DurationSeconds, MinDuration, MaxDuration);
            if (float.IsNaN(pReq.DurationSeconds) || pReq.DurationSeconds <= 0f) duration = 4f;

            var plan = new TrailPlan
            {
                NodeX = new float[n],
                NodeY = new float[n],
                DurationSeconds = duration,
                Element = pReq.Element,
                Seed = pReq.Seed
            };
            Array.Copy(pReq.NodeX, plan.NodeX, n);
            Array.Copy(pReq.NodeY, plan.NodeY, n);
            // 节点 0 固定为局部原点（起点锚在宿主给的施法点）。
            plan.NodeX[0] = 0f;
            plan.NodeY[0] = 0f;
            plan.Chained = pReq.Sequential;
            plan.NodeActorBound = new bool[n];
            if (pReq.NodeActorBound != null)
            {
                for (int i = 0; i < n && i < pReq.NodeActorBound.Length; i++)
                    plan.NodeActorBound[i] = pReq.NodeActorBound[i];
            }
            plan.Resample();
            plan.BuildChainTimeline(pReq);
            plan.FitGrid();
            return plan;
        }

        /// <summary>算各段长度与逐跳起点：连锁时把寿命前 ChainWindow（夹 20%–70%）均分给各段。</summary>
        private void BuildChainTimeline(TrailRequest pReq)
        {
            int n = NodeCount;
            int segs = Math.Max(0, n - 1);
            SegmentStartSeconds = new float[segs];
            SegmentLengthsPx = new float[segs];
            for (int i = 0; i < segs; i++)
            {
                float dx = NodeX[i + 1] - NodeX[i], dy = NodeY[i + 1] - NodeY[i];
                SegmentLengthsPx[i] = (float)Math.Sqrt(dx * dx + dy * dy);
            }
            StopSegmentExclusive = segs;
            if (!Chained || segs <= 0) return;
            float win = pReq.ChainWindow;
            if (float.IsNaN(win) || win <= 0f) win = 0.55f;
            if (win < MinChainWindow) win = MinChainWindow;
            if (win > MaxChainWindow) win = MaxChainWindow;
            float hop = DurationSeconds * win / segs;
            for (int i = 0; i < segs; i++) SegmentStartSeconds[i] = i * hop;
        }

        /// <summary>第 seg 段在时刻 t 是否已点亮（受 StopSegmentExclusive 停跳截断）。</summary>
        public bool SegmentLit(float pT, int pSeg)
        {
            if (pSeg < 0 || pSeg >= StopSegmentExclusive) return false;
            if (SegmentStartSeconds == null || pSeg >= SegmentStartSeconds.Length) return true;
            return pT >= SegmentStartSeconds[pSeg];
        }

        /// <summary>段内点亮爬升（0..1）：点亮后 SegmentRampSeconds 内拉到满；未点亮/被停跳处为 0。</summary>
        public float SegmentRamp(float pT, int pSeg)
        {
            if (!SegmentLit(pT, pSeg)) return 0f;
            if (SegmentStartSeconds == null || pSeg >= SegmentStartSeconds.Length) return 1f;
            float u = (pT - SegmentStartSeconds[pSeg]) / SegmentRampSeconds;
            if (u <= 0f) return 0f;
            if (u >= 1f) return 1f;
            return u * u * (3f - 2f * u);
        }

        /// <summary>到时刻 t 已点亮的段数（含刚点亮段，受停跳截断）。</summary>
        public int LitSegmentCount(float pT)
        {
            int segs = NodeCount - 1;
            int lit = 0;
            for (int i = 0; i < segs; i++)
            {
                if (SegmentLit(pT, i)) lit++;
            }
            return lit;
        }

        /// <summary>节点是否已激活：节点 0 起势即为真；节点 i 在其前一段点亮后为真。</summary>
        public bool NodeActive(float pT, int pNode)
        {
            if (pNode <= 0) return pT > 0f;
            return SegmentLit(pT, pNode - 1);
        }

        /// <summary>已点亮区段的弧长（px），供脉冲只在已接通段上游走。</summary>
        public float LitArcLengthPx(float pT)
        {
            if (SegmentLengthsPx == null) return LengthPx;
            float acc = 0f;
            for (int i = 0; i < SegmentLengthsPx.Length; i++)
            {
                if (!SegmentLit(pT, i)) break;
                acc += SegmentLengthsPx[i];
            }
            return acc;
        }

        private void Resample()
        {
            float minX = float.MaxValue, minY = float.MaxValue;
            float maxX = float.MinValue, maxY = float.MinValue;
            var xs = new List<float>(64);
            var ys = new List<float>(64);
            var ss = new List<float>(64);
            float acc = 0f;
            xs.Add(NodeX[0]); ys.Add(NodeY[0]); ss.Add(0f);
            for (int i = 0; i < NodeX.Length; i++)
            {
                if (NodeX[i] < minX) minX = NodeX[i];
                if (NodeY[i] < minY) minY = NodeY[i];
                if (NodeX[i] > maxX) maxX = NodeX[i];
                if (NodeY[i] > maxY) maxY = NodeY[i];
                if (i == 0) continue;
                float ax = NodeX[i - 1], ay = NodeY[i - 1];
                float bx = NodeX[i], by = NodeY[i];
                float dx = bx - ax, dy = by - ay;
                float len = (float)Math.Sqrt(dx * dx + dy * dy);
                if (len < MinLengthPx) continue;
                int steps = Math.Max(1, (int)Math.Ceiling(len / MinSampleStepPx));
                for (int k = 1; k <= steps; k++)
                {
                    float u = (float)k / steps;
                    xs.Add(ax + dx * u);
                    ys.Add(ay + dy * u);
                    ss.Add(acc + len * u);
                }
                acc += len;
            }
            LengthPx = acc;
            LengthTiles = acc / TiledFxGeometry.PixelsPerTile;
            PathX = xs.ToArray();
            PathY = ys.ToArray();
            PathS = ss.ToArray();
            MinX = minX; MinY = minY; MaxX = maxX; MaxY = maxY;
        }

        private void FitGrid()
        {
            float left = MinX - MarginPx;
            float top = MinY - MarginPx;
            float width = (MaxX + MarginPx) - left;
            float height = (MaxY + MarginPx) - top;
            GridLeft = left;
            GridTop = top;
            Cols = TiledFxGeometry.ColumnsFor(width);
            Rows = TiledFxGeometry.RowsFor(height);
            // 网格按实际列/行回写像素宽高（画布容器尺寸）。
            GridWidthPx = TiledFxGeometry.StripWidthPx(Cols);
            GridHeightPx = TiledFxGeometry.StripHeightPx(Rows);
        }

        public float GridWidthPx;
        public float GridHeightPx;

        /// <summary>是否落在「跨 16–30 格、持续 3–8 秒、2–5 节点」的规格口径内。</summary>
        public bool WithinSpec
        {
            get
            {
                float maxSpan = Chained ? MaxChainSpanTiles : MaxSpanTiles;
                return NodeCount >= MinNodes && NodeCount <= MaxNodes
                    && LengthTiles >= MinSpanTiles && LengthTiles <= maxSpan
                    && DurationSeconds >= MinDuration && DurationSeconds <= MaxDuration;
            }
        }

        /// <summary>寿命包络：极短起势（0.10s）→ 满亮保持到 40% → 平滑渐衰到 0（「持续 4s 渐衰」）。</summary>
        public static float Envelope(float pT, float pDuration)
        {
            if (pDuration <= 0f || pT <= 0f || pT >= pDuration) return 0f;
            float rise = Math.Min(0.10f, pDuration * 0.08f);
            float k = pT < rise ? pT / rise : 1f;
            float holdEnd = pDuration * 0.40f;
            if (pT <= holdEnd) return k;
            float u = (pT - holdEnd) / (pDuration - holdEnd);
            if (u > 1f) u = 1f;
            float smooth = u * u * (3f - 2f * u);
            return k * (1f - smooth);
        }

        /// <summary>节点电环半径（px）：随包络外扩，保证静态帧也能一眼看出节点。</summary>
        public static float NodeRingRadiusPx(float pT, float pDuration)
        {
            return 13f + 9f * Envelope(pT, pDuration);
        }

        /// <summary>沿线推进的电荷脉冲弧长位置（px）：每 1.2s 走完整条链，用于「活链」而非静贴。</summary>
        public static float PulseArcPx(float pT, float pLengthPx, float pPeriod = 1.2f)
        {
            if (pLengthPx <= 0f || pPeriod <= 0f) return 0f;
            float u = pT / pPeriod;
            u -= (float)Math.Floor(u);
            return u * pLengthPx;
        }

        /// <summary>按弧长取折线上的点（超出范围夹到端点）。</summary>
        public bool PointAt(float pArcPx, out float pX, out float pY)
        {
            pX = 0f; pY = 0f;
            if (PathX == null || PathX.Length == 0) return false;
            if (pArcPx <= 0f) { pX = PathX[0]; pY = PathY[0]; return true; }
            int last = PathX.Length - 1;
            if (pArcPx >= PathS[last]) { pX = PathX[last]; pY = PathY[last]; return true; }
            for (int i = 1; i <= last; i++)
            {
                if (PathS[i] < pArcPx) continue;
                float seg = PathS[i] - PathS[i - 1];
                float u = seg <= 0f ? 0f : (pArcPx - PathS[i - 1]) / seg;
                pX = PathX[i - 1] + (PathX[i] - PathX[i - 1]) * u;
                pY = PathY[i - 1] + (PathY[i] - PathY[i - 1]) * u;
                return true;
            }
            pX = PathX[last]; pY = PathY[last];
            return true;
        }

        /// <summary>节点是否落在指定瓦片格内（供画家按瓦片裁剪前快速判断）。</summary>
        public bool NodeInTile(int pNode, int pCol, int pRow)
        {
            if (pNode < 0 || pNode >= NodeCount) return false;
            float gx = NodeX[pNode] - GridLeft;
            float gy = NodeY[pNode] - GridTop;
            return gx >= pCol * TiledFxGeometry.TileW && gx < (pCol + 1) * TiledFxGeometry.TileW
                && gy >= pRow * TiledFxGeometry.TileH && gy < (pRow + 1) * TiledFxGeometry.TileH;
        }

        private static float PxClamp(float v, float lo, float hi)
        {
            if (v < lo) return lo;
            if (v > hi) return hi;
            return v;
        }
    }
}