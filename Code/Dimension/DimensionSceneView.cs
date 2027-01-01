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
        private readonly Grid _terrain;
        private readonly DimensionSceneEntities _entities;
        private readonly Dictionary<string, TileTypeBase> _types = new Dictionary<string, TileTypeBase>();
        private readonly Dictionary<int, Tilemap> _layers = new Dictionary<int, Tilemap>();
        private readonly DimensionLiveGrid _grid;
        private readonly int[] _rendered;
        private readonly HashSet<int> _pendingCells = new HashSet<int>();
        private readonly int _seed;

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
                DrawTerrain();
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

        private Tilemap Layer(TileTypeBase type)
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
            layer = go.GetComponent<Tilemap>();
            layer.tileAnchor = template.GetComponent<Tilemap>().tileAnchor;
            _layers.Add(type.render_z, layer);
            return layer;
        }

        private void DrawTerrain()
        {
            var batches = new Dictionary<Tilemap, List<Vector3Int>>();
            for (int y = 0; y < _grid.Height; y++)
                for (int x = 0; x < _grid.Width; x++)
                {
                    var type = TypeAt(x, y);
                    _rendered[x + y * _grid.Width] = type.render_z;
                    var layer = Layer(type);
                    if (!batches.TryGetValue(layer, out var cells)) batches.Add(layer, cells = new List<Vector3Int>());
                    cells.Add(new Vector3Int(x, y, 0));
                }
            foreach (var pair in batches)
            {
                var cells = pair.Value.ToArray();
                var tiles = new TileBase[cells.Length];
                for (int i = 0; i < cells.Length; i++)
                {
                    var p = cells[i];
                    tiles[i] = Variation(TypeAt(p.x, p.y), p.x, p.y);
                }
                pair.Key.SetTiles(cells, tiles);
            }
        }

        internal void SetCell(int x, int y)
        {
            int i = x + y * _grid.Width;
            if (!_root.activeSelf)
            {
                _pendingCells.Add(i);
                return;
            }
            var type = TypeAt(x, y);
            var point = new Vector3Int(x, y, 0);
            if (_rendered[i] != type.render_z) _layers[_rendered[i]].SetTile(point, null);
            Layer(type).SetTile(point, Variation(type, x, y));
            _rendered[i] = type.render_z;
            if (y > 0 && TypeAt(x, y - 1).force_edge_variation)
            {
                var below = TypeAt(x, y - 1);
                Layer(below).SetTile(new Vector3Int(x, y - 1, 0), Variation(below, x, y - 1));
            }
        }

        internal void Render(DimensionMapRect bounds, double time, bool visible, long? selected,
            System.Collections.Generic.List<ActorData> visitors)
        {
            bool resumed = visible && !_root.activeSelf;
            if (_root.activeSelf != visible) _root.SetActive(visible);
            if (!visible) return;
            if (resumed)
            {
                foreach (int cell in _pendingCells) SetCell(cell % _grid.Width, cell / _grid.Width);
                _pendingCells.Clear();
            }
            _root.transform.position = new Vector3(bounds.X, bounds.Y, 1f);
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
