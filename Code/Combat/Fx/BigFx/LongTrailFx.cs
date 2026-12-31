using System;
using UnityEngine;
using Code.Combat.Fx.PixelFx;

namespace Code.Combat.Fx.BigFx
{
    /// <summary>
    /// 长时跨格轨迹实体：按 <see cref="TrailPlan"/> 的 Cols×Rows 铺瓦片，逐帧把画家输出刷到各瓦片。
    /// 生命周期绑施法者 / 目标：施法者死亡即收尾；跟随模式下锚点逐帧贴到施法者当前位置。
    /// 目标连锁：节点可绑实体（<see cref="_nodeActors"/>，节点 0 = 施法者、1..N = 各跳目标），
    /// 每帧用实体当前位置刷新节点局部坐标并重建 <see cref="TrailPlan"/>；某跳目标死亡 → 链断在该跳
    /// （<see cref="TrailPlan.StopSegmentExclusive"/> 截断后续段），终点停在最后有效位置。
    /// 画布内推进（逐跳点亮 / 沿线脉冲 / 包络）由 <see cref="PxLongTrailPainter"/> 完成，宿主不移动整条网格。
    /// </summary>
    internal sealed class LongTrailFx : IBigFxEntity
    {
        private TrailPlan _plan;
        private readonly TrailRequest _request;
        private readonly Actor[] _nodeActors;
        private readonly Vector2[] _nodeWorld;
        private readonly int _nodeCount;
        private TiledFxTile[,] _tiles;
        private Vector2 _anchor;
        private readonly Actor _caster;
        private readonly Actor _target;
        private readonly bool _followCaster;
        private readonly PxRenderLayer _layer;
        private int _deadFromNode = -1;
        private float _t;
        private bool _done;

        public Actor Caster { get { return _caster; } }
        public Actor Target { get { return _target; } }
        public Actor[] NodeActors { get { return _nodeActors; } }
        public int TileCount { get { return _tiles == null || _plan == null ? 0 : _plan.Cols * _plan.Rows; } }
        public bool Done { get { return _done; } }

        /// <summary>
        /// 直接构造：<see cref="TrailPlan.Build"/> 返回 null（节点不足 / 请求为空）说明调用方传了非法规格，
        /// 这里抛 <see cref="ArgumentException"/> 让测试/开发期立即暴露。
        /// </summary>
        internal LongTrailFx(TrailRequest pRequest, Vector2 pCastWorldPos, Actor pCaster,
            Actor pTarget, bool pFollowCaster, PxRenderLayer pLayer, Actor[] pNodeActors = null)
        {
            TrailPlan plan = TrailPlan.Build(pRequest);
            if (plan == null) throw new ArgumentException("TrailRequest 节点不足或为空", "pRequest");

            // 节点数按计划截断后的数对齐请求数组（>5 节点按核心口径截断），供逐帧刷新复用。
            int n = plan.NodeCount;
            if (pRequest.NodeX == null || pRequest.NodeX.Length != n)
            {
                pRequest.NodeX = new float[n];
                pRequest.NodeY = new float[n];
                Array.Copy(plan.NodeX, pRequest.NodeX, n);
                Array.Copy(plan.NodeY, pRequest.NodeY, n);
            }

            _plan = plan;
            _request = pRequest;
            _anchor = pCastWorldPos;
            _followCaster = pFollowCaster;
            _layer = pLayer;
            _nodeCount = n;
            if (pNodeActors != null && pNodeActors.Length > 0)
            {
                _nodeActors = new Actor[n];
                for (int i = 0; i < n && i < pNodeActors.Length; i++) _nodeActors[i] = pNodeActors[i];
            }
            // 节点 0 绑施法者：未显式传实体数组时，把单个施法者作为节点 0 记入（非连锁，仅作位置记录）。
            _caster = _nodeActors != null && _nodeActors.Length > 0 ? _nodeActors[0] : pCaster;
            _target = ResolveTarget(_nodeActors, pTarget);

            if (_nodeActors != null)
            {
                _nodeWorld = new Vector2[_nodeCount];
                for (int i = 0; i < _nodeCount; i++)
                {
                    // 初始世界坐标 = 锚点 + 局部画布坐标（px→格，画布 y 向下取负）。
                    _nodeWorld[i] = new Vector2(
                        _anchor.x + _plan.NodeX[i] / TiledFxGeometry.PixelsPerTile,
                        _anchor.y - _plan.NodeY[i] / TiledFxGeometry.PixelsPerTile);
                }
            }

            CreateTiles();
        }

        private static Actor ResolveTarget(Actor[] pNodeActors, Actor pFallback)
        {
            if (pNodeActors != null)
            {
                for (int i = pNodeActors.Length - 1; i >= 1; i--)
                {
                    if (pNodeActors[i] != null) return pNodeActors[i];
                }
            }
            return pFallback;
        }

        public void Tick(float pDt)
        {
            if (_done) return;
            _t += Math.Max(0f, pDt);

            if (!Alive(_caster)) { _done = true; return; }
            if (_nodeActors == null && !Alive(_target)) { _done = true; return; }

            if (_followCaster)
            {
                _anchor = FxAnchors.Of(_caster, _anchor);
            }

            if (_nodeActors != null) RefreshActorNodes();

            for (int col = 0; col < _plan.Cols; col++)
            {
                for (int row = 0; row < _plan.Rows; row++)
                {
                    int c = col, r = row;
                    Reposition(c, r);
                    _tiles[c, r].Render(p => PxLongTrailPainter.PaintTile(p, _plan, c, r, _t));
                }
            }

            if (_t >= _plan.DurationSeconds) _done = true;
        }

        /// <summary>用各节点实体的当前位置刷新局部坐标并重建计划（网格尺寸变化时重铺瓦片）。</summary>
        private void RefreshActorNodes()
        {
            for (int i = 0; i < _nodeCount && i < _nodeActors.Length; i++)
            {
                Actor a = _nodeActors[i];
                if (a == null) continue;
                if (Alive(a))
                {
                    _nodeWorld[i] = FxAnchors.Of(a, _nodeWorld[i]);
                }
                else if (i > 0 && _deadFromNode < 0)
                {
                    // 目标中途死亡：链断在该跳，终点停在最后有效位置（_nodeWorld 不再更新），后续段不再点亮。
                    _deadFromNode = i;
                }
            }

            for (int i = 0; i < _nodeCount; i++)
            {
                _request.NodeX[i] = (_nodeWorld[i].x - _anchor.x) * TiledFxGeometry.PixelsPerTile;
                _request.NodeY[i] = -(_nodeWorld[i].y - _anchor.y) * TiledFxGeometry.PixelsPerTile;
            }
            _request.NodeX[0] = 0f;
            _request.NodeY[0] = 0f;

            TrailPlan rebuilt = TrailPlan.Build(_request);
            if (_deadFromNode > 0)
            {
                int cut = Math.Min(_deadFromNode, rebuilt.NodeCount - 1);
                if (cut < rebuilt.StopSegmentExclusive) rebuilt.StopSegmentExclusive = cut;
            }

            bool resize = rebuilt.Cols != _plan.Cols || rebuilt.Rows != _plan.Rows;
            _plan = rebuilt;
            if (resize)
            {
                DisposeTiles();
                CreateTiles();
            }
        }

        private void CreateTiles()
        {
            _tiles = new TiledFxTile[_plan.Cols, _plan.Rows];
            for (int col = 0; col < _plan.Cols; col++)
            {
                for (int row = 0; row < _plan.Rows; row++)
                {
                    var tile = new TiledFxTile(_layer);
                    _tiles[col, row] = tile;
                    Reposition(col, row);
                    tile.SetVisible(true);
                }
            }
        }

        private void DisposeTiles()
        {
            if (_tiles == null) return;
            for (int col = 0; col < _tiles.GetLength(0); col++)
            {
                for (int row = 0; row < _tiles.GetLength(1); row++)
                {
                    if (_tiles[col, row] != null) _tiles[col, row].Dispose();
                }
            }
            _tiles = null;
        }

        /// <summary>瓦片 (col,row) 左上角世界坐标 = 锚点 + 局部网格偏移（px→格 /32，画布 y 向下取负）。</summary>
        private void Reposition(int pCol, int pRow)
        {
            float wx = _anchor.x + (_plan.GridLeft + pCol * TiledFxGeometry.TileW) / TiledFxGeometry.PixelsPerTile;
            float wy = _anchor.y - (_plan.GridTop + pRow * TiledFxGeometry.TileH) / TiledFxGeometry.PixelsPerTile;
            _tiles[pCol, pRow].SetWorldTopLeft(new Vector2(wx, wy));
        }

        private static bool Alive(Actor pActor)
        {
            if (pActor == null) return true;
            return pActor.isAlive();
        }

        public void Dispose()
        {
            DisposeTiles();
        }
    }
}
