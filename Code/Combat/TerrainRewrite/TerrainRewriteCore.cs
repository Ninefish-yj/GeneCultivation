using System;
using System.Collections.Generic;

namespace Code.Combat.TerrainRewrite
{
    /// <summary>地形改写用途：改地形（焦土/岩浆/裂谷）与改水面（水↔陆、水→洼地）。</summary>
    public enum TerrainRewriteKind
    {
        Scorch = 0,
        Lava = 1,
        Rift = 2,
        WaterToLand = 3,
        LandToWater = 4,
        WaterToPit = 5
    }

    /// <summary>纯逻辑口径下的地块状态（运行时映射到 WorldBox TileType/TopTileType/烧灼层）。</summary>
    public enum TerrainCellState
    {
        Land = 0,
        Water = 1,
        Pit = 2,
        Lava = 3,
        Scorched = 4,
        Rift = 5
    }

    public enum RewriteShape
    {
        Circle = 0,
        Arc = 1
    }

    /// <summary>一个待改写目标格：Dist 为到圆心/原点距离（格），Sweep 为推进序 0..1（近→远 / 一端→另一端）。</summary>
    public struct RewriteTile
    {
        public int X;
        public int Y;
        public float Dist;
        public float Sweep;
    }

    /// <summary>一次改写施放的纯数据计划（按 Sweep 升序排好，供分帧批处理顺序消费）。</summary>
    public sealed class RewritePlan
    {
        public RewriteShape Shape;
        public TerrainRewriteKind Kind;
        public float CenterX;
        public float CenterY;
        public float RadiusTiles;
        public float AngleDeg;
        public float HalfAngleDeg;
        public int MapW;
        public int MapH;
        public readonly List<RewriteTile> Tiles = new List<RewriteTile>();
        public int MinX = int.MaxValue, MaxX = int.MinValue, MinY = int.MaxValue, MaxY = int.MinValue;

        public int Count { get { return Tiles.Count; } }
        public int SpanXTiles { get { return Count == 0 ? 0 : MaxX - MinX + 1; } }
        public int SpanYTiles { get { return Count == 0 ? 0 : MaxY - MinY + 1; } }
        /// <summary>最大跨度（格）：Circle 看直径，Arc 看弧弦方向跨度。</summary>
        public int ExtentTiles { get { return Math.Max(SpanXTiles, SpanYTiles); } }
    }

    /// <summary>
    /// 地形改写纯逻辑：用途→状态迁移规则、Circle/Arc 取格计划（不滚概率、全覆盖）、分帧切片与还原时机。
    /// 不依赖 UnityEngine / WorldBox，运行时适配器与离线演示共用同一套规则与取格。
    /// </summary>
    public static class TerrainRewriteCore
    {
        /// <summary>焦土 Circle 烧地半径（格）：直径约 24 格（燎原·焦土 005 焦土母题口径）。</summary>
        public const float ScorchCircleRadiusTiles = 12f;
        /// <summary>浪弧 Arc 冲刷半径（格）：±55° 弧带弦长 ≈ 26 格（跨 24–30 格档，水之九律 143 倾天·大潮 母题放大口径）。</summary>
        public const float WaveArcRadiusTiles = 16f;
        public const float WaveArcHalfAngleDeg = 55f;
        /// <summary>弧带内径比例（与 TerrainDestructionCore 的 Arc 形状同口径：0.55R..R）。</summary>
        public const float WaveArcInnerRatio = 0.55f;

        public const int DefaultTilesPerFrame = 96;
        public const int MinTilesPerFrame = 8;
        public const int MaxTilesPerFrame = 256;

        public const float DefaultRestoreSeconds = 10f;
        public const float MinRestoreSeconds = 0.5f;
        public const float MaxRestoreSeconds = 120f;

        /// <summary>用途落到地块状态上的新状态；不适用则返回原状态（= 不改写）。</summary>
        public static TerrainCellState NextState(TerrainRewriteKind pKind, TerrainCellState pCur)
        {
            switch (pKind)
            {
                case TerrainRewriteKind.Scorch:
                    return pCur == TerrainCellState.Land ? TerrainCellState.Scorched : pCur;
                case TerrainRewriteKind.Lava:
                    return (pCur == TerrainCellState.Land || pCur == TerrainCellState.Scorched)
                        ? TerrainCellState.Lava : pCur;
                case TerrainRewriteKind.Rift:
                    return (pCur == TerrainCellState.Land || pCur == TerrainCellState.Scorched)
                        ? TerrainCellState.Rift : pCur;
                case TerrainRewriteKind.WaterToLand:
                    return (pCur == TerrainCellState.Water || pCur == TerrainCellState.Pit)
                        ? TerrainCellState.Land : pCur;
                case TerrainRewriteKind.LandToWater:
                    return (pCur == TerrainCellState.Land || pCur == TerrainCellState.Scorched)
                        ? TerrainCellState.Water : pCur;
                case TerrainRewriteKind.WaterToPit:
                    return pCur == TerrainCellState.Water ? TerrainCellState.Pit : pCur;
                default:
                    return pCur;
            }
        }

        /// <summary>该用途对当前状态是否生效（决定是否记快照、是否计入被改格数）。</summary>
        public static bool CanApply(TerrainRewriteKind pKind, TerrainCellState pCur)
        {
            return NextState(pKind, pCur) != pCur;
        }

        /// <summary>Circle 取格（焦土烧地）：半径内全覆盖、按到圆心距离由内向外排序。</summary>
        public static RewritePlan PlanCircle(float pCx, float pCy, float pRadiusTiles, TerrainRewriteKind pKind,
            int pMapW, int pMapH)
        {
            var plan = new RewritePlan
            {
                Shape = RewriteShape.Circle,
                Kind = pKind,
                CenterX = pCx,
                CenterY = pCy,
                RadiusTiles = pRadiusTiles,
                MapW = pMapW,
                MapH = pMapH
            };
            if (pRadiusTiles <= 0f || pMapW <= 0 || pMapH <= 0) return plan;

            int minX = Math.Max(0, (int)Math.Floor(pCx - pRadiusTiles));
            int maxX = Math.Min(pMapW - 1, (int)Math.Ceiling(pCx + pRadiusTiles));
            int minY = Math.Max(0, (int)Math.Floor(pCy - pRadiusTiles));
            int maxY = Math.Min(pMapH - 1, (int)Math.Ceiling(pCy + pRadiusTiles));
            var tmp = new List<RewriteTile>(512);
            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    float dx = x - pCx;
                    float dy = y - pCy;
                    float dist = (float)Math.Sqrt(dx * dx + dy * dy);
                    if (dist >= pRadiusTiles) continue;
                    tmp.Add(new RewriteTile { X = x, Y = y, Dist = dist, Sweep = dist / pRadiusTiles });
                }
            }
            tmp.Sort((a, b) =>
            {
                int c = a.Dist.CompareTo(b.Dist);
                if (c != 0) return c;
                c = a.Y.CompareTo(b.Y);
                return c != 0 ? c : a.X.CompareTo(b.X);
            });
            for (int i = 0; i < tmp.Count; i++)
            {
                RewriteTile t = tmp[i];
                plan.Tiles.Add(t);
                if (t.X < plan.MinX) plan.MinX = t.X;
                if (t.X > plan.MaxX) plan.MaxX = t.X;
                if (t.Y < plan.MinY) plan.MinY = t.Y;
                if (t.Y > plan.MaxY) plan.MaxY = t.Y;
            }
            return plan;
        }

        /// <summary>
        /// Arc 取格（浪弧冲刷）：以原点为圆心、朝向 angleDeg 的 ±halfAngleDeg 弧带（内径 0.55R..R），
        /// 按扫掠方向（角度升序）排序，供分帧「一端扫到另一端」。
        /// </summary>
        public static RewritePlan PlanArc(float pOriginX, float pOriginY, float pRadiusTiles, float pAngleDeg,
            float pHalfAngleDeg, TerrainRewriteKind pKind, int pMapW, int pMapH)
        {
            var plan = new RewritePlan
            {
                Shape = RewriteShape.Arc,
                Kind = pKind,
                CenterX = pOriginX,
                CenterY = pOriginY,
                RadiusTiles = pRadiusTiles,
                AngleDeg = pAngleDeg,
                HalfAngleDeg = pHalfAngleDeg,
                MapW = pMapW,
                MapH = pMapH
            };
            if (pRadiusTiles <= 0f || pHalfAngleDeg <= 0f || pMapW <= 0 || pMapH <= 0) return plan;

            float inner = pRadiusTiles * WaveArcInnerRatio;
            int minX = Math.Max(0, (int)Math.Floor(pOriginX - pRadiusTiles));
            int maxX = Math.Min(pMapW - 1, (int)Math.Ceiling(pOriginX + pRadiusTiles));
            int minY = Math.Max(0, (int)Math.Floor(pOriginY - pRadiusTiles));
            int maxY = Math.Min(pMapH - 1, (int)Math.Ceiling(pOriginY + pRadiusTiles));
            var tmp = new List<RewriteTile>(512);
            var ang = new List<float>(512);
            for (int y = minY; y <= maxY; y++)
            {
                for (int x = minX; x <= maxX; x++)
                {
                    float dx = x - pOriginX;
                    float dy = y - pOriginY;
                    float dist = (float)Math.Sqrt(dx * dx + dy * dy);
                    if (dist >= pRadiusTiles || dist < inner) continue;
                    float a = (float)(Math.Atan2(dy, dx) * 180.0 / Math.PI);
                    if (Math.Abs(DeltaAngleDeg(a, pAngleDeg)) > pHalfAngleDeg) continue;
                    float order = (DeltaAngleDeg(a, pAngleDeg) + pHalfAngleDeg) / (2f * pHalfAngleDeg);
                    tmp.Add(new RewriteTile { X = x, Y = y, Dist = dist, Sweep = order });
                    ang.Add(order);
                }
            }
            // 稳定排序：先按扫掠序，同序按到原点距离由近到远。
            var idx = new List<int>(tmp.Count);
            for (int i = 0; i < tmp.Count; i++) idx.Add(i);
            idx.Sort((i, j) =>
            {
                int c = tmp[i].Sweep.CompareTo(tmp[j].Sweep);
                if (c != 0) return c;
                c = tmp[i].Dist.CompareTo(tmp[j].Dist);
                if (c != 0) return c;
                c = tmp[i].Y.CompareTo(tmp[j].Y);
                return c != 0 ? c : tmp[i].X.CompareTo(tmp[j].X);
            });
            for (int k = 0; k < idx.Count; k++)
            {
                RewriteTile t = tmp[idx[k]];
                plan.Tiles.Add(t);
                if (t.X < plan.MinX) plan.MinX = t.X;
                if (t.X > plan.MaxX) plan.MaxX = t.X;
                if (t.Y < plan.MinY) plan.MinY = t.Y;
                if (t.Y > plan.MaxY) plan.MaxY = t.Y;
            }
            return plan;
        }

        /// <summary>分帧切片：从 cursor 起取不超过 perFrame 个目标格，返回新 cursor。</summary>
        public static int NextSlice(int pCursor, int pTotal, int pPerFrame, out int pCount)
        {
            if (pCursor < 0) pCursor = 0;
            if (pTotal <= 0 || pCursor >= pTotal) { pCount = 0; return pTotal < 0 ? 0 : pTotal; }
            int budget = Math.Max(1, pPerFrame);
            pCount = Math.Min(budget, pTotal - pCursor);
            return pCursor + pCount;
        }

        public static int ClampPerFrame(int pPerFrame)
        {
            if (pPerFrame < MinTilesPerFrame) return MinTilesPerFrame;
            if (pPerFrame > MaxTilesPerFrame) return MaxTilesPerFrame;
            return pPerFrame;
        }

        public static float ClampRestoreSeconds(float pSeconds)
        {
            if (float.IsNaN(pSeconds) || pSeconds <= 0f) return DefaultRestoreSeconds;
            if (pSeconds < MinRestoreSeconds) return MinRestoreSeconds;
            if (pSeconds > MaxRestoreSeconds) return MaxRestoreSeconds;
            return pSeconds;
        }

        /// <summary>是否到点该还原：持久留存（Persist）永不自动还原；到达秒数后再还原。</summary>
        public static bool ShouldRestore(float pAgeSeconds, float pRestoreAfterSeconds, bool pPersist)
        {
            if (pPersist) return false;
            if (pRestoreAfterSeconds <= 0f) return false;
            return pAgeSeconds >= pRestoreAfterSeconds;
        }

        public static int ExpectedFrames(int pTotal, int pPerFrame)
        {
            if (pTotal <= 0) return 0;
            int budget = Math.Max(1, pPerFrame);
            return (pTotal + budget - 1) / budget;
        }

        public static float RepeatDeg(float pValue, float pLength)
        {
            if (pLength <= 0f) return 0f;
            float r = pValue % pLength;
            return r < 0f ? r + pLength : r;
        }

        public static float DeltaAngleDeg(float pA, float pB)
        {
            return RepeatDeg(pA - pB + 180f, 360f) - 180f;
        }
    }
}