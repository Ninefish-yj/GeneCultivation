using System;
using UnityEngine;
using Code.Combat.Fx.PixelFx;

namespace Code.Combat.Fx.BigFx
{
    /// <summary>
    /// 大尺度浪弧实体：固定 3 列 × 2 行瓦片（768×320 画布），锚点为波峰基准线左端世界点。
    /// 弧头自左向右的前推位移由 <see cref="WaveArcCore.HeadX"/> 在画布内完成，宿主不移动整条网格。
    /// 生命周期绑施法者 / 目标：任一方死亡即收尾。
    /// </summary>
    internal sealed class WaveArcFx : IBigFxEntity
    {
        private readonly WaveArcSpec _spec;
        private readonly TiledFxTile[,] _tiles;
        private readonly Vector2 _anchor;
        private readonly Actor _caster;
        private readonly Actor _target;
        private readonly PxRenderLayer _layer;
        private float _t;
        private bool _done;

        public Actor Caster { get { return _caster; } }
        public Actor Target { get { return _target; } }
        public Actor[] NodeActors { get { return null; } }
        public int TileCount { get { return _tiles == null ? 0 : WaveArcSpec.Cols * WaveArcSpec.Rows; } }
        public bool Done { get { return _done; } }

        internal WaveArcFx(WaveArcSpec pSpec, Vector2 pCastWorldPos, Actor pCaster, Actor pTarget,
            PxRenderLayer pLayer)
        {
            _spec = pSpec;
            _caster = pCaster;
            _target = pTarget;
            _layer = pLayer;
            _anchor = pCastWorldPos;

            _tiles = new TiledFxTile[WaveArcSpec.Cols, WaveArcSpec.Rows];
            for (int col = 0; col < WaveArcSpec.Cols; col++)
            {
                for (int row = 0; row < WaveArcSpec.Rows; row++)
                {
                    var tile = new TiledFxTile(_layer);
                    _tiles[col, row] = tile;
                    Reposition(col, row);
                    tile.SetVisible(true);
                }
            }
        }

        public void Tick(float pDt)
        {
            if (_done) return;
            _t += Math.Max(0f, pDt);

            if (!Alive(_caster) || !Alive(_target))
            {
                _done = true;
                return;
            }

            for (int col = 0; col < WaveArcSpec.Cols; col++)
            {
                for (int row = 0; row < WaveArcSpec.Rows; row++)
                {
                    int c = col, r = row;
                    Reposition(c, r);
                    _tiles[c, r].Render(p => PxWaveArcPainter.PaintTile(
                        p, _spec.Element, _t, _spec.DurationSeconds, _spec.Seed, c, r));
                }
            }

            if (_t >= _spec.DurationSeconds) _done = true;
        }

        /// <summary>
        /// 瓦片 (col,row) 左上角世界坐标：castY + (CrestBaseY - row×160)/32。
        /// 画布 y 向下：GridTopPx = row×160，worldY = castY - (GridTopPx - CrestBaseY)/32。
        /// </summary>
        private void Reposition(int pCol, int pRow)
        {
            float wx = _anchor.x + pCol * TiledFxGeometry.TileW / TiledFxGeometry.PixelsPerTile;
            float wy = _anchor.y + (WaveArcSpec.CrestBaseY - pRow * TiledFxGeometry.TileH) / TiledFxGeometry.PixelsPerTile;
            _tiles[pCol, pRow].SetWorldTopLeft(new Vector2(wx, wy));
        }

        private static bool Alive(Actor pActor)
        {
            if (pActor == null) return true;
            return pActor.isAlive();
        }

        public void Dispose()
        {
            if (_tiles == null) return;
            for (int col = 0; col < WaveArcSpec.Cols; col++)
            {
                for (int row = 0; row < WaveArcSpec.Rows; row++)
                {
                    if (_tiles[col, row] != null) _tiles[col, row].Dispose();
                }
            }
        }
    }
}
