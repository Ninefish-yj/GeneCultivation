using System;
using System.Collections.Generic;

namespace Code.Combat.TerrainRewrite
{
    /// <summary>一次地形改写跑批的纯逻辑状态（离线演示与单测用；运行时适配器同构）。</summary>
    public sealed class TerrainSimOp
    {
        public RewritePlan Plan;
        public TerrainRewriteKind Kind;
        public float RestoreAfterSeconds;
        public bool Persist;
        public int ApplyCursor;
        public int RestoreCursor;
        public bool AppliedDone;
        public float Age;
        public bool Restoring;
        public bool RestoreDone;
        public int AppliedCount;
        public int RestoredCount;
        public readonly List<SimSavedTile> Saved = new List<SimSavedTile>();
        public readonly List<SimSavedTile> RestoreQueue = new List<SimSavedTile>();
    }

    public struct SimSavedTile
    {
        public int X;
        public int Y;
        public TerrainCellState State;
    }

    /// <summary>
    /// 无头地形改写仿真网格：仅存「地块状态」，按 <see cref="TerrainRewriteCore"/> 的规则与取格计划
    /// 逐帧切片改写、到点按快照还原。用于单测验证规则/分帧/还原幂等，以及离线规则演示。
    /// </summary>
    public sealed class TerrainGridSim
    {
        public readonly int W;
        public readonly int H;
        private readonly TerrainCellState[] _cells;
        private readonly TerrainCellState[] _initial;

        public TerrainGridSim(int pW, int pH, bool pDemoMap = true)
        {
            W = Math.Max(1, pW);
            H = Math.Max(1, pH);
            _cells = new TerrainCellState[W * H];
            _initial = new TerrainCellState[W * H];
            if (pDemoMap) BuildDemoMap();
            Array.Copy(_cells, _initial, _cells.Length);
        }

        /// <summary>
        /// 演示地图（确定性）：全陆地 + 一条横贯地图的河带（3 格宽水）+ 右上湖泊（水）+ 左上洼地。
        /// 河带用于演示「跨水面/陆地」与「水↔陆」改写。
        /// </summary>
        private void BuildDemoMap()
        {
            for (int i = 0; i < _cells.Length; i++) _cells[i] = TerrainCellState.Land;
            for (int x = 0; x < W; x++)
            {
                int riverY = 11 + (int)Math.Round(2.1 * Math.Sin(x * 0.34));
                for (int dy = -1; dy <= 1; dy++)
                {
                    int y = riverY + dy;
                    if (x >= 0 && x < W && y >= 0 && y < H) _cells[y * W + x] = TerrainCellState.Water;
                }
            }
            for (int y = 0; y < H; y++)
            {
                for (int x = 0; x < W; x++)
                {
                    float dx = x - (W - 6.5f);
                    float dy = y - 3.5f;
                    if (dx * dx + dy * dy <= 3.2f * 3.2f) _cells[y * W + x] = TerrainCellState.Water;
                    float px = x - 4.5f;
                    float py = y - 3.5f;
                    if (px * px + py * py <= 2.1f * 2.1f) _cells[y * W + x] = TerrainCellState.Pit;
                }
            }
        }

        public TerrainCellState Get(int pX, int pY)
        {
            if (pX < 0 || pY < 0 || pX >= W || pY >= H) return TerrainCellState.Land;
            return _cells[pY * W + pX];
        }

        public void Set(int pX, int pY, TerrainCellState pState)
        {
            if (pX < 0 || pY < 0 || pX >= W || pY >= H) return;
            _cells[pY * W + pX] = pState;
        }

        public void ResetToInitial()
        {
            Array.Copy(_initial, _cells, _cells.Length);
        }

        public bool MatchesInitial()
        {
            for (int i = 0; i < _cells.Length; i++)
                if (_cells[i] != _initial[i]) return false;
            return true;
        }

        public int CountOf(TerrainCellState pState)
        {
            int n = 0;
            for (int i = 0; i < _cells.Length; i++) if (_cells[i] == pState) n++;
            return n;
        }

        public int DiffFromInitial()
        {
            int n = 0;
            for (int i = 0; i < _cells.Length; i++) if (_cells[i] != _initial[i]) n++;
            return n;
        }

        public TerrainSimOp BeginOp(RewritePlan pPlan, float pRestoreAfterSeconds, bool pPersist)
        {
            return new TerrainSimOp
            {
                Plan = pPlan,
                Kind = pPlan.Kind,
                RestoreAfterSeconds = TerrainRewriteCore.ClampRestoreSeconds(pRestoreAfterSeconds),
                Persist = pPersist
            };
        }

        /// <summary>推进一次切片：取不超过 perFrame 个目标格做规则迁移；生效的记快照以便还原。返回本帧生效格数。</summary>
        public int ApplySlice(TerrainSimOp pOp, int pPerFrame)
        {
            if (pOp == null || pOp.Plan == null || pOp.AppliedDone) return 0;
            int count;
            int next = TerrainRewriteCore.NextSlice(pOp.ApplyCursor, pOp.Plan.Count, pPerFrame, out count);
            int changed = 0;
            for (int i = pOp.ApplyCursor; i < next; i++)
            {
                RewriteTile t = pOp.Plan.Tiles[i];
                TerrainCellState cur = Get(t.X, t.Y);
                if (!TerrainRewriteCore.CanApply(pOp.Kind, cur)) continue;
                TerrainCellState nxt = TerrainRewriteCore.NextState(pOp.Kind, cur);
                Set(t.X, t.Y, nxt);
                var saved = new SimSavedTile { X = t.X, Y = t.Y, State = cur };
                pOp.Saved.Add(saved);
                changed++;
            }
            pOp.ApplyCursor = next;
            pOp.AppliedCount += changed;
            if (pOp.ApplyCursor >= pOp.Plan.Count)
            {
                pOp.AppliedDone = true;
                if (!pOp.Persist) pOp.RestoreQueue.AddRange(pOp.Saved);
            }
            return changed;
        }

        /// <summary>推进一次还原切片：从待还原表按快照回写原状态。返回本帧还原格数。</summary>
        public int RestoreSlice(TerrainSimOp pOp, int pPerFrame)
        {
            if (pOp == null || pOp.RestoreDone) return 0;
            int count;
            int next = TerrainRewriteCore.NextSlice(pOp.RestoreCursor, pOp.RestoreQueue.Count, pPerFrame, out count);
            int restored = 0;
            for (int i = pOp.RestoreCursor; i < next; i++)
            {
                SimSavedTile s = pOp.RestoreQueue[i];
                if (Get(s.X, s.Y) == s.State) continue;
                Set(s.X, s.Y, s.State);
                restored++;
            }
            pOp.RestoreCursor = next;
            pOp.RestoredCount += restored;
            if (pOp.RestoreCursor >= pOp.RestoreQueue.Count)
            {
                pOp.RestoreDone = true;
                if (pOp.RestoreQueue.Count > 0) pOp.Restoring = false;
            }
            return restored;
        }
    }
}