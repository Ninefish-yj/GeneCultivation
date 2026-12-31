using System;
using System.IO;
using Code.Core;

namespace Code.Dimension
{
    public static partial class DimensionRealmManager
    {
        private static DimensionRleTerrainMap ReadTerrain(SavedMap map)
        {
            return new DimensionRleTerrainMap
            {
                ZonesX = map.width, ZonesY = map.height, TileIds = map.tileMap,
                TileArray = map.tileArray, TileAmounts = map.tileAmounts
            };
        }

        private static SavedMap NewWorld(UnitDimensionSpace space, MapStats source)
        {
            var map = new SavedMap
            {
                saveVersion = Config.WORLD_SAVE_VERSION,
                mapStats = new MapStats
                {
                    name = GetOwnerDisplayName(space) + " · " + GetStageName(space),
                    life_dna = source.life_dna, world_time = source.world_time,
                    world_age_id = source.world_age_id, world_age_slot_index = source.world_age_slot_index,
                    world_ages_slots = (string[])source.world_ages_slots.Clone(),
                    world_age_started_at = source.world_age_started_at,
                    same_world_age_started_at = source.same_world_age_started_at,
                    current_world_ages_duration = source.current_world_ages_duration,
                    current_age_progress = source.current_age_progress
                }
            };
            map.init();
            return map;
        }

        private static void SetTerrain(SavedMap map, DimensionRleTerrainMap terrain)
        {
            map.width = terrain.ZonesX;
            map.height = terrain.ZonesY;
            map.tileMap = terrain.TileIds;
            map.tileArray = terrain.TileArray;
            map.tileAmounts = terrain.TileAmounts;
        }

        /// <summary>预览和进入使用相同的生成规则，尺寸未变时保留玩家修改后的地形。</summary>
        private static DimensionRleTerrainMap DestinationTerrain(DimensionSpaceRegion region, DimensionRleTerrainMap old)
        {
            if (old != null && old.WidthTiles == region.Width && old.HeightTiles == region.Height) return old;
            return DimensionLayout.BuildTerrain(region, ResolveRuntimePalette(), old);
        }

        /// <summary>切换前已归档实时场景。开辟当帧就进入时，沿用同一套初始化和锚点播种逻辑。</summary>
        private static SavedMap OpenDestination(UnitDimensionSpace space, DimensionWorldFiles files)
        {
            var region = space.Region;
            if (space.WorldArchive == null)
            {
                using (var fresh = new LiveWorld(space))
                {
                    fresh.Terrain();
                    return fresh.Map;
                }
            }

            SavedMap map = files.Restore(space.WorldArchive);
            return ResizeDestination(region, map);
        }

        private static SavedMap ResizeDestination(DimensionSpaceRegion region, SavedMap map)
        {
            var old = ReadTerrain(map);
            DimensionRleTerrainMap terrain = DestinationTerrain(region, old);
            if (ReferenceEquals(terrain, old)) return map;
            int w = old.WidthTiles, h = old.HeightTiles, next = terrain.WidthTiles;
            map.fire = DimensionLayout.RemapIndices(map.fire, w, h, next);
            map.frozen_tiles = DimensionLayout.RemapIndices(map.frozen_tiles, w, h, next);
            map.conwayEater = DimensionLayout.RemapIndices(map.conwayEater, w, h, next);
            map.conwayCreator = DimensionLayout.RemapIndices(map.conwayCreator, w, h, next);
            SetTerrain(map, terrain);
            return map;
        }

        /// <summary>v4 已经把不同世界的实体存进同一张图。仅读取区域地形，保留原图和实体引用关系。</summary>
        private static void ImportLegacyRegions()
        {
            SavedMap source = null;
            foreach (var space in _spaces.Values)
            {
                var old = space.Region;
                if (old == null || !old.Carved) continue;
                if (_world.MainRegion == null || !_world.MainRegion.IsValid ||
                    old.X < _world.MainRegion.Right || old.Y < _world.MainRegion.Bottom)
                    throw new InvalidDataException("旧维度与原始主世界边界冲突 " + space.OwnerId);
                if (source == null)
                {
                    source = new SavedMap();
                    source.create();
                }
                DimensionLayout.Ensure(space);
                var terrain = DimensionLayout.ExtractLegacy(ReadTerrain(source), old, space.Region, ResolveRuntimePalette());
                var map = NewWorld(space, source.mapStats);
                SetTerrain(map, terrain);
                using (var files = new DimensionWorldFiles())
                    space.WorldArchive = new DimensionWorldArchive { Map = files.Encode(map) };
            }
            if (source != null) DSDebug.Verbose("[维度空间] 已分离旧区域地形，保留玩家原图、单位与建筑");
        }
    }
}
