using System;
using System.Collections.Generic;
using Code.Core;

namespace Code.Combat.TerrainRewrite
{
    /// <summary>地形改写运行时累计统计（不写入存档，仅排障 / 演示读数）。</summary>
    public struct TerrainRewriteStats
    {
        public int OpsStarted;
        public int TilesApplied;
        public int TilesRestored;
        public int SlicesRun;
        public int OpsFinished;
    }

    /// <summary>一条在跑的地形改写批次：计划 + 应用 / 还原游标 + 已记快照。全部只存内存，不写存档。</summary>
    internal sealed class RewriteOp
    {
        public RewritePlan Plan;
        public TerrainRewriteKind Kind;
        public float RestoreAfterSeconds;
        public bool Persist;
        public Actor Caster;
        public int ApplyCursor;
        public int RestoreCursor;
        public float Age;
        public bool AppliedDone;
        public bool Restoring;
        public bool RestoreDone;
        public int AppliedCount;
        public int RestoredCount;
        public readonly List<(int X, int Y, TileSnapshot)> Saved =
            new List<(int, int, TileSnapshot)>();
        public readonly List<(int X, int Y, TileSnapshot)> RestoreQueue =
            new List<(int, int, TileSnapshot)>();
    }

    /// <summary>
    /// 地形改写运行时：分帧批处理应用 + 到点按快照还原。
    /// 由 <see cref="Code.Combat.Fx.CombatFxFramePatch"/> 既有帧拍驱动，时间只吃传入 dt，不读 <see cref="UnityEngine.Time"/>；
    /// 不调用 CombatFxDirector / PxStage，不改任何存档结构。
    /// </summary>
    public static class TerrainRewriteRuntime
    {
        private static readonly List<RewriteOp> _ops = new List<RewriteOp>();
        private static MapBox _boundWorld;
        private static int _tilesPerFrame = TerrainRewriteCore.DefaultTilesPerFrame;
        private static int _nextOpId;

        private static int _opsStarted;
        private static int _tilesApplied;
        private static int _tilesRestored;
        private static int _slicesRun;
        private static int _opsFinished;

        /// <summary>每帧应用 / 还原各处理的格数；set 时按 <see cref="TerrainRewriteCore.ClampPerFrame"/> 夹取。</summary>
        public static int TilesPerFrame
        {
            get { return _tilesPerFrame; }
            set { _tilesPerFrame = TerrainRewriteCore.ClampPerFrame(value); }
        }

        /// <summary>当前未完成的批次数量。</summary>
        public static int PendingOps { get { return _ops.Count; } }

        /// <summary>仅导出仍待还原的地形。切图存档使用副本，运行中的技能继续按原时间推进。</summary>
        internal static IEnumerable<(int X, int Y, string Id)> TemporaryTerrainOrigins()
        {
            foreach (var op in _ops)
            {
                if (op.Persist) continue;
                for (int i = op.RestoreCursor; i < op.Saved.Count; i++)
                {
                    var saved = op.Saved[i];
                    var snap = saved.Item3;
                    string id = snap.Top == null ? snap.Main.id : snap.Main.id + ":" + snap.Top.id;
                    yield return (saved.X, saved.Y, id);
                }
            }
        }

        /// <summary>当前已记快照、尚未还原的格数（持久留存批次计入已改格）。</summary>
        public static int PendingTiles
        {
            get
            {
                int n = 0;
                for (int i = 0; i < _ops.Count; i++) n += _ops[i].Saved.Count;
                return n;
            }
        }

        /// <summary>圆形取格起一批，返回 opId。</summary>
        public static int BeginCircle(float pCenterX, float pCenterY, float pRadiusTiles, TerrainRewriteKind pKind,
            float pRestoreAfterSeconds = TerrainRewriteCore.DefaultRestoreSeconds, bool pPersist = false, Actor pCaster = null)
        {
            BindWorld();
            RewritePlan plan = TerrainRewriteCore.PlanCircle(pCenterX, pCenterY, pRadiusTiles, pKind,
                MapBox.width, MapBox.height);
            return Begin(plan, pRestoreAfterSeconds, pPersist, pCaster);
        }

        /// <summary>扇形弧带取格起一批，返回 opId。</summary>
        public static int BeginArc(float pOriginX, float pOriginY, float pRadiusTiles, float pAngleDeg,
            float pHalfAngleDeg, TerrainRewriteKind pKind,
            float pRestoreAfterSeconds = TerrainRewriteCore.DefaultRestoreSeconds, bool pPersist = false, Actor pCaster = null)
        {
            BindWorld();
            RewritePlan plan = TerrainRewriteCore.PlanArc(pOriginX, pOriginY, pRadiusTiles, pAngleDeg, pHalfAngleDeg,
                pKind, MapBox.width, MapBox.height);
            return Begin(plan, pRestoreAfterSeconds, pPersist, pCaster);
        }

        /// <summary>推进一拍：应用切片 → 到点转还原 → 还原切片；本帧有改动只统一重绘计时一次。</summary>
        public static void Tick(float pDt)
        {
            BindWorld();
            if (World.world == null) return;
            if (pDt <= 0f || float.IsNaN(pDt) || float.IsInfinity(pDt)) return;

            bool changedThisFrame = false;
            for (int i = _ops.Count - 1; i >= 0; i--)
            {
                RewriteOp op = _ops[i];
                bool opChanged = ApplySlice(op);
                op.Age += pDt;

                if (!op.Persist && !op.RestoreDone &&
                    TerrainRewriteCore.ShouldRestore(op.Age, op.RestoreAfterSeconds, op.Persist))
                {
                    op.Restoring = true;
                }

                if (op.Restoring)
                {
                    opChanged = RestoreSlice(op) || opChanged;
                }

                if (opChanged) changedThisFrame = true;

                bool finished = op.AppliedDone && (op.Persist || op.RestoreDone);
                if (finished)
                {
                    _ops.RemoveAt(i);
                    _opsFinished++;
                }
            }

            if (changedThisFrame) World.world.resetRedrawTimer();
        }

        /// <summary>摘掉该施法者的全部批次并立刻同步还原其已记快照；返回还原的格数。</summary>
        public static int CancelByCaster(Actor pCaster)
        {
            if (pCaster == null) return 0;
            BindWorld();
            int restored = 0;
            for (int i = _ops.Count - 1; i >= 0; i--)
            {
                RewriteOp op = _ops[i];
                if (!ReferenceEquals(op.Caster, pCaster)) continue;
                restored += RestoreOpNow(op);
                _ops.RemoveAt(i);
                _opsFinished++;
            }
            if (restored > 0 && World.world != null) World.world.resetRedrawTimer();
            return restored;
        }

        /// <summary>立刻还原全部批次快照并清表（不分帧预算；用于清场 / 测试）。</summary>
        public static void RestoreAllNow()
        {
            if (World.world == null) { Clear(); return; }
            int restored = 0;
            for (int i = 0; i < _ops.Count; i++) restored += RestoreOpNow(_ops[i]);
            _ops.Clear();
            if (restored > 0) World.world.resetRedrawTimer();
        }

        /// <summary>清表：直接丢弃运行态，不碰地形（换场 / 读档安全：旧世界已销毁，新世界不误写）。</summary>
        public static void Clear()
        {
            _ops.Clear();
        }

        /// <summary>累计统计快照。</summary>
        public static TerrainRewriteStats SnapshotStats()
        {
            return new TerrainRewriteStats
            {
                OpsStarted = _opsStarted,
                TilesApplied = _tilesApplied,
                TilesRestored = _tilesRestored,
                SlicesRun = _slicesRun,
                OpsFinished = _opsFinished
            };
        }

        private static int Begin(RewritePlan pPlan, float pRestoreAfterSeconds, bool pPersist, Actor pCaster)
        {
            var op = new RewriteOp
            {
                Plan = pPlan,
                Kind = pPlan.Kind,
                RestoreAfterSeconds = TerrainRewriteCore.ClampRestoreSeconds(pRestoreAfterSeconds),
                Persist = pPersist,
                Caster = pCaster
            };
            _ops.Add(op);
            _opsStarted++;
            return ++_nextOpId;
        }

        /// <summary>应用一片切片：读快照 → 改写 → 生效才记快照。返回本帧是否有改动。</summary>
        private static bool ApplySlice(RewriteOp pOp)
        {
            if (pOp.AppliedDone) return false;
            int count;
            int next = TerrainRewriteCore.NextSlice(pOp.ApplyCursor, pOp.Plan.Count, _tilesPerFrame, out count);
            if (count > 0) _slicesRun++;
            bool changed = false;

            for (int k = pOp.ApplyCursor; k < next; k++)
            {
                RewriteTile tileTarget = pOp.Plan.Tiles[k];
                WorldTile tile = World.world.GetTileSimple(tileTarget.X, tileTarget.Y);
                TileSnapshot snap;
                if (!TerrainRewriteAdapter.TryRead(tile, out snap)) continue;
                if (TerrainRewriteAdapter.Apply(tile, pOp.Kind, null))
                {
                    pOp.Saved.Add((tileTarget.X, tileTarget.Y, snap));
                    pOp.AppliedCount++;
                    _tilesApplied++;
                    changed = true;
                }
            }

            pOp.ApplyCursor = next;
            if (pOp.ApplyCursor >= pOp.Plan.Count)
            {
                pOp.AppliedDone = true;
                // 持久留存永不还原：待还原表直接清空；其余把已记快照排入还原队列。
                if (pOp.Persist) pOp.RestoreQueue.Clear();
                else pOp.RestoreQueue.AddRange(pOp.Saved);
            }
            return changed;
        }

        /// <summary>还原一片切片：按快照回写。返回本帧是否有改动。</summary>
        private static bool RestoreSlice(RewriteOp pOp)
        {
            if (pOp.RestoreDone) return false;
            int count;
            int next = TerrainRewriteCore.NextSlice(pOp.RestoreCursor, pOp.RestoreQueue.Count, _tilesPerFrame, out count);
            if (count > 0) _slicesRun++;
            bool changed = false;

            for (int k = pOp.RestoreCursor; k < next; k++)
            {
                var saved = pOp.RestoreQueue[k];
                WorldTile tile = World.world.GetTileSimple(saved.X, saved.Y);
                if (TerrainRewriteAdapter.Restore(tile, saved.Item3))
                {
                    pOp.RestoredCount++;
                    _tilesRestored++;
                    changed = true;
                }
            }

            pOp.RestoreCursor = next;
            if (pOp.RestoreCursor >= pOp.RestoreQueue.Count) pOp.RestoreDone = true;
            return changed;
        }

        /// <summary>立刻还原一条批次的全部快照（含未排入 RestoreQueue 的已改格），返回还原格数。</summary>
        private static int RestoreOpNow(RewriteOp pOp)
        {
            if (World.world == null) return 0;
            var source = pOp.RestoreQueue.Count > 0 ? pOp.RestoreQueue : pOp.Saved;
            int restored = 0;
            for (int i = 0; i < source.Count; i++)
            {
                var saved = source[i];
                WorldTile tile = World.world.GetTileSimple(saved.X, saved.Y);
                if (TerrainRewriteAdapter.Restore(tile, saved.Item3)) restored++;
            }
            pOp.Saved.Clear();
            pOp.RestoreQueue.Clear();
            pOp.RestoreDone = true;
            return restored;
        }

        /// <summary>世界切换清场：与 PxStage 同款；世界为 null 时清表并返回（只丢表，不回写地形）。</summary>
        private static void BindWorld()
        {
            MapBox world = World.world;
            if (!ReferenceEquals(world, _boundWorld))
            {
                _boundWorld = world;
                Clear();
            }
        }
    }
}
