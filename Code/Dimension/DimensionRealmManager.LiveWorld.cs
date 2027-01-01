using System;
using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json;
using UnityEngine;

namespace Code.Dimension
{
    public static partial class DimensionRealmManager
    {
        /// <summary>原版 SavedMap 是唯一的归档来源。场景移动和地形编辑直接写入该地图的本地状态。</summary>
        private sealed partial class LiveWorld : IDisposable
        {
            internal readonly UnitDimensionSpace Space;
            internal readonly DimensionMapRect Bounds;
            internal readonly SavedMap Map;
            internal readonly DimensionLiveGrid Grid;
            internal readonly DimensionEcology Ecology;
            internal int Revision { get; private set; }
            private DimensionSceneView _view;
            private readonly HashSet<int> _changedRows = new HashSet<int>();
            private readonly int _seed;
            private readonly Action<long> _step;
            private readonly DimensionStepClock _clock;
            private readonly DimensionWildlife _wildlife;
            private readonly HashSet<int> _protected = new HashSet<int>();
            private double _savedTime = double.NaN;
            private int _savedRevision, _savedCount;
            private readonly HashSet<int> _buildings = new HashSet<int>();

            private readonly DimensionSettlement _settlement;
            private readonly DimensionCivilization _civilization;
            private readonly DimensionCasualties _casualties;
            private readonly DimensionDiplomacy _diplomacy;
            private readonly Predicate<int> _blocked;
            internal readonly DimensionOrders Orders;

            internal LiveWorld(UnitDimensionSpace space) : this(space, OpenScene(space), null) { }

            private LiveWorld(UnitDimensionSpace space, SavedMap map, DimensionOrders orders)
                : this(map, space.Region.TerrainSeed, orders)
            {
                Space = space;
                _settlement.EnableGuardPursuit();
                _casualties = new DimensionCasualties(Map);
                _settlement.EnableLocalCombat(_casualties);
                _diplomacy = new DimensionDiplomacy(Map, Grid, Blocked);
                _civilization = new DimensionCivilization(Map, Grid, Ecology, space.Region, Blocked, RegisterHouse);
                if (orders == null && space.WorldArchive == null)
                    Ecology.Set(space.Region.AnchorX, space.Region.AnchorY, DimensionEcology.Grass);
                RestoreVisitors();
            }

            private static SavedMap OpenScene(UnitDimensionSpace space)
            {
                if (space.WorldArchive != null) return ResizeDestination(space.Region, DecodeWorld(space.WorldArchive));
                var map = NewWorld(space, World.world.map_stats);
                SetTerrain(map, DestinationTerrain(space.Region, null));
                return map;
            }

            // 只更换依赖行宽的索引和视图，扩建不需要把整张图压缩再反序列化。
            internal LiveWorld Expand()
            {
                Advance(0, true);
                Terrain();
                int oldWidth = Grid.Width;
                ResizeDestination(Space.Region, Map);
                Orders.RemapWidth(oldWidth, Space.Region.Width);
                Dispose();
                return new LiveWorld(Space, Map, Orders);
            }

            internal LiveWorld(SavedMap map, int seed, DimensionOrders orders = null)
            {
                Orders = orders ?? new DimensionOrders();
                Map = map;
                _clock = new DimensionStepClock(map.mapStats.world_time);
                _seed = seed;
                Grid = new DimensionLiveGrid(ReadTerrain(Map), CanLand);
                Bounds = new DimensionMapRect(0, 0, Grid.Width, Grid.Height);
                IndexOccupiedCells();
                Ecology = new DimensionEcology(Grid, _seed, Changed, cell => _protected.Contains(cell) || _buildings.Contains(cell));
                _wildlife = new DimensionWildlife(Map, Grid, Ecology, _seed,
                    (x, y) => HasBuilding(x, y) || HasProtectedTile(x, y), Orders.Forget);
                _step = Step;
                _blocked = Blocked;
                _settlement = new DimensionSettlement(Map, Grid, _blocked);
            }

            private void IndexOccupiedCells()
            {
                _protected.UnionWith(Map.fire);
                _protected.UnionWith(Map.frozen_tiles);
                _protected.UnionWith(Map.conwayCreator);
                _protected.UnionWith(Map.conwayEater);
                foreach (var tile in Map.tiles) _protected.Add(tile.tile_id);
                foreach (var building in Map.buildings)
                {
                    if (building.state == BuildingState.Removed) continue;
                    var asset = AssetManager.buildings.get(building.asset_id);
                    if (asset == null || asset.id != building.asset_id)
                        throw new InvalidDataException("维度建筑未注册 " + building.asset_id);
                    var area = asset.fundament;
                    for (int y = Math.Max(0, building.mainY - area.bottom); y <= Math.Min(Grid.Height - 1, building.mainY + area.top); y++)
                        for (int x = Math.Max(0, building.mainX - area.left); x <= Math.Min(Grid.Width - 1, building.mainX + area.right); x++)
                            _buildings.Add(x + y * Grid.Width);
                }
            }

            internal bool HasProtectedTile(int x, int y) => _protected.Contains(x + y * Grid.Width);

            internal bool ApplyDiplomacyPower(string power, int x, int y)
            {
                bool changed = DimensionDiplomacy.ApplyPower(Map, power, x, y);
                if (changed) Revision++;
                return changed;
            }

            internal void SelectCountry(string power, int x, int y)
            {
                var result = _diplomaticSelection.Click(Map, power, x, y);
                if (result.changed) Revision++;
                string text = LocalizedTextManager.getText(result.key)
                    .Replace("$kingdom_A$", result.first).Replace("$kingdom_B$", result.second);
                WorldTip.showNow(text, false, "top", 6f);
            }

            private void RegisterHouse(BuildingData building)
            {
                var area = AssetManager.buildings.get(building.asset_id).fundament;
                for (int y = building.mainY - area.bottom; y <= building.mainY + area.top; y++)
                    for (int x = building.mainX - area.left; x <= building.mainX + area.right; x++)
                    {
                        _buildings.Add(x + y * Grid.Width);
                        Ecology.Occupy(x, y);
                    }
                _settlement.Register(building);
                Revision++;
            }

            private void Changed(int x, int y)
            {
                _changedRows.Add(y);
                Revision++;
                _view?.SetCell(x, y);
            }

            internal bool HasBuilding(int x, int y) => _buildings.Contains(x + y * Grid.Width);

            internal bool Blocked(int cell) => _buildings.Contains(cell) || _protected.Contains(cell);

            private void MoveActors(long tick)
            {
                if (Space == null && tick % DimensionEcology.StepsPerSecond != 0) return;
                _settlement.Begin(tick);
                foreach (var data in Map.actors_data)
                {
                    if (Space != null && AdvanceInvader(data)) continue;
                    if (data.health <= 0 || data.transportID > 0 || !Grid.CanStand(data.x, data.y)) continue;
                    var asset = AssetManager.actor_library.get(data.asset_id);
                    if (asset == null || asset.id != data.asset_id) throw new InvalidDataException("未注册的维度单位 " + data.asset_id);
                    if (asset.is_boat || asset.flying || asset.force_ocean_creature || asset.getStatsForOverview()["speed"] <= 0) continue;
                    int cell = data.x + data.y * Grid.Width;
                    int? command = Orders.Step(data.id, cell, Grid, _blocked);
                    // 主图访问期间只结算有明确目标的居民，避免改动无关单位的驻留位置。
                    int? goal = command ?? _settlement.Act(data, tick);
                    if (Space != null && !goal.HasValue) goal = _wildlife.Forage(data, asset, tick);
                    if (Space == null && !goal.HasValue) continue;
                    int next = goal ?? Grid.NextCell(cell, data.id, tick, _seed);
                    if (next == cell || Blocked(next)) continue;
                    data.x = next % Grid.Width;
                    data.y = next / Grid.Width;
                }
                if (Space != null)
                {
                    _casualties.Flush(Orders.Forget);
                    FinishInvaders();
                }
            }

            private void Step(long tick)
            {
                if (Space != null && !IsVisiting) UpdateVisitors(tick);
                if (Space != null) _wildlife.Metabolize(tick);
                if (_civilization != null && tick % DimensionEcology.StepsPerMonth == 0)
                {
                    double now = (double)tick / DimensionEcology.StepsPerSecond;
                    _civilization.Month(now, Visitors);
                    _diplomacy.Month(now);
                }
                MoveActors(tick);
                _wildlife.Step(tick);
            }

            internal void Advance(double elapsed, bool flush = true)
            {
                _clock.Advance(elapsed, flush, Ecology, _step);
                Map.mapStats.world_time = _clock.Current;
            }

            internal void Render(Rect viewport)
            {
                bool visible = viewport.Overlaps(new Rect(Bounds.X, Bounds.Y, Bounds.Width, Bounds.Height));
                if (visible && _view == null) _view = new DimensionSceneView(Grid, Map, _seed);
                _view?.Render(Bounds, Map.mapStats.world_time, visible, Orders.Selected, Visitors, viewport);
            }

            internal DimensionRleTerrainMap Terrain()
            {
                var terrain = ReadTerrain(Map);
                if (_changedRows.Count != 0)
                {
                    Grid.WriteChangedRows(terrain, _changedRows);
                    _changedRows.Clear();
                }
                return terrain;
            }

            internal void Save()
            {
                Advance(0, true);
                if (_savedTime == Map.mapStats.world_time && _savedRevision == Revision && _savedCount == Map.actors_data.Count) return;
                Terrain();
                Map.mapStats.population = Map.actors_data.Count;
                var archive = Space.WorldArchive ?? new DimensionWorldArchive();
                archive.Map = Map.toZip();
                Space.WorldArchive = archive;
                _savedTime = Map.mapStats.world_time;
                _savedRevision = Revision;
                _savedCount = Map.actors_data.Count;
            }

            public void Dispose()
            {
                ReleaseVisitors();
                _view?.Dispose();
            }
        }

        private static SavedMap DecodeWorld(DimensionWorldArchive archive)
        {
            using (var stream = DimensionOverviewTerrain.OpenMap(archive.Map))
            using (var text = new StreamReader(stream))
            using (var reader = new JsonTextReader(text))
            {
                // SavedMap.check 会写全局法则；只有原版真正载入地图时才调用它。
                var map = JsonHelper.reader.Deserialize<SavedMap>(reader);
                if (map?.worldLaws == null || map.mapStats == null || map.width <= 0 || map.height <= 0)
                    throw new InvalidDataException("维度地图缺少世界数据");
                return map;
            }
        }
    }
}
