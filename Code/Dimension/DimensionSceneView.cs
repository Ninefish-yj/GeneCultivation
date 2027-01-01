using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Code.Dimension
{
    /// <summary>场景独占地形网格和绘制层。原版地块只读，所有坐标都是本地坐标。</summary>
    internal sealed class DimensionSceneView : IDisposable
    {
        private readonly GameObject _root;
        private bool _visible;
        private readonly Grid _terrain;
        private readonly DimensionSceneEntities _entities;
        private readonly Dictionary<string, TileTypeBase> _types = new Dictionary<string, TileTypeBase>();
        private readonly Dictionary<int, LayerBatch> _layers = new Dictionary<int, LayerBatch>();
        private readonly DimensionLiveGrid _grid;
        private readonly int[] _rendered;
        private readonly DimensionSceneViewChunks _chunks;
        private readonly int _seed;
        private int _originX = int.MinValue, _originY;

        internal DimensionSceneView(DimensionLiveGrid grid, SavedMap map, int seed)
        {
            _grid = grid;
            _seed = seed;
            _rendered = new int[checked(grid.Width * grid.Height)];
            var source = World.world.tilemap.GetComponent<Grid>();
            _root = new GameObject("Dimension " + map.mapStats.name) { layer = World.world.gameObject.layer };
            _root.SetActive(false);
            try
            {
                // 原版把网格和地块同时缩放。实体挂在未缩放的世界根节点，每格仍占一个世界单位。
                var terrain = new GameObject("Terrain", typeof(Grid)) { layer = source.gameObject.layer };
                terrain.transform.SetParent(_root.transform, false);
                terrain.transform.localScale = source.transform.lossyScale;
                _terrain = terrain.GetComponent<Grid>();
                _terrain.cellSize = source.cellSize;
                _terrain.cellGap = source.cellGap;
                _chunks = new DimensionSceneViewChunks(grid.Width, grid.Height, DrawCell);
                _entities = new DimensionSceneEntities(_root.transform, map);
            }
            finally
            {
                if (_entities == null) Dispose();
            }
        }

        private TileTypeBase TypeAt(int x, int y)
        {
            string id = _grid.Get(x, y);
            if (_types.TryGetValue(id, out var type)) return type;
            int split = id.IndexOf(':');
            string key = id.Substring(split + 1);
            type = split < 0 ? (TileTypeBase)AssetManager.tiles.get(key) : AssetManager.top_tiles.get(key);
            if (type == null || type.id != key || type.sprites == null || type.sprites._tiles.Count == 0)
                throw new InvalidOperationException("维度地块没有已注册的原版绘制资源 " + id);
            _types.Add(id, type);
            return type;
        }

        private TileBase Variation(TileTypeBase type, int x, int y)
        {
            if (type.force_edge_variation && y + 1 < _grid.Height && TypeAt(x, y + 1) != type)
                return type.sprites.getVariation(type.force_edge_variation_frame);
            uint index = unchecked((uint)(_seed ^ x * 73856093 ^ y * 19349663));
            return type.sprites.getVariation((int)(index % type.sprites._tiles.Count));
        }

        private LayerBatch Layer(TileTypeBase type)
        {
            if (_layers.TryGetValue(type.render_z, out var layer)) return layer;
            var template = World.world.tilemap._prefab_tilemap_layer;
            var go = new GameObject(type.draw_layer_name, typeof(Tilemap), typeof(TilemapRenderer)) { layer = template.gameObject.layer };
            go.transform.SetParent(_terrain.transform, false);
            var renderer = go.GetComponent<TilemapRenderer>();
            var original = template.GetComponent<TilemapRenderer>();
            renderer.sortingLayerID = original.sortingLayerID;
            renderer.sortingOrder = type.render_z;
            renderer.sortOrder = original.sortOrder;
            renderer.sharedMaterial = LibraryMaterials.instance.dict[type.material];
            var tilemap = go.GetComponent<Tilemap>();
            tilemap.tileAnchor = template.GetComponent<Tilemap>().tileAnchor;
            layer = new LayerBatch(tilemap);
            _layers.Add(type.render_z, layer);
            return layer;
        }

        // SetTiles 使用整组数组。按图层复用定长缓冲，避免全图坐标列表和再次逐格查地形。
        private sealed class LayerBatch
        {
            private const int Capacity = 2048;
            private readonly Tilemap _map;
            private readonly Vector3Int[] _points = new Vector3Int[Capacity];
            private readonly TileBase[] _tiles = new TileBase[Capacity];
            private int _count;

            internal LayerBatch(Tilemap map) => _map = map;

            internal void Add(Vector3Int point, TileBase tile)
            {
                _points[_count] = point;
                _tiles[_count++] = tile;
                if (_count == Capacity) Flush();
            }

            internal void Flush()
            {
                if (_count == 0) return;
                if (_count == Capacity) _map.SetTiles(_points, _tiles);
                else if (_count <= 8)
                {
                    for (int i = 0; i < _count; i++) _map.SetTile(_points[i], _tiles[i]);
                }
                else
                {
                    var points = new Vector3Int[_count];
                    var tiles = new TileBase[_count];
                    Array.Copy(_points, points, _count);
                    Array.Copy(_tiles, tiles, _count);
                    _map.SetTiles(points, tiles);
                }
                _count = 0;
            }
        }

        internal void SetCell(int x, int y) => _chunks.Changed(x, y);

        private void DrawCell(int x, int y, bool first)
        {
            int i = x + y * _grid.Width;
            var type = TypeAt(x, y);
            var point = new Vector3Int(x, y, 0);
            if (!first && _rendered[i] != type.render_z) _layers[_rendered[i]].Add(point, null);
            Layer(type).Add(point, Variation(type, x, y));
            _rendered[i] = type.render_z;
        }

        internal void Render(DimensionMapRect bounds, double time, bool visible, long? selected,
            System.Collections.Generic.List<ActorData> visitors, Rect viewport)
        {
            bool resumed = visible && !_visible;
            if (_visible != visible)
            {
                _root.SetActive(visible);
                _visible = visible;
            }
            if (!visible) return;
            if (_originX != bounds.X || _originY != bounds.Y)
            {
                _originX = bounds.X;
                _originY = bounds.Y;
                _root.transform.position = new Vector3(bounds.X, bounds.Y, 1f);
            }
            // 摄像机边缘多画一圈，保留越过格子边界的地形轮廓。
            _chunks.Draw(Mathf.FloorToInt(viewport.xMin - bounds.X) - 1,
                Mathf.FloorToInt(viewport.yMin - bounds.Y) - 1,
                Mathf.CeilToInt(viewport.xMax - bounds.X),
                Mathf.CeilToInt(viewport.yMax - bounds.Y));
            foreach (var batch in _layers.Values) batch.Flush();
            _entities.Render(time, selected, visitors, resumed);
        }

        public void Dispose()
        {
            if (_root == null) return;
            _root.SetActive(false);
            UnityEngine.Object.Destroy(_root);
        }
    }
}
