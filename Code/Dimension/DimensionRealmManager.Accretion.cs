using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

namespace Code.Dimension
{
    public static partial class DimensionRealmManager
    {
        private static void QueueAccretion(UnitDimensionSpace space)
        {
            if (GetSpace(space.OwnerId) != space)
                throw new InvalidOperationException("不能重复并入已移除的维度 " + space.OwnerId);
            if (_liveWorlds.TryGetValue(space, out var live))
                live.Save();
            else if (space.WorldArchive == null)
            {
                DimensionLayout.Ensure(space);
                using (var fresh = new LiveWorld(space)) fresh.Save();
            }
            // 晋升与崩解可能发生在同一轮结算，比下一次场景尺寸同步更早。
            var map = ResizeDestination(space.Region, DecodeWorld(space.WorldArchive));
            _world.Collapsed.Add(new DimensionWorldArchive { Map = map.toZip() });
        }

        // 先将主图与运行时对象完全分离。多个维度在同一轮崩解时只加载一次。
        // 原版确认目标尺寸后才移除待并入的地图，排队期间存档仍可还原它们。
        private static SavedMap PrepareAccretion(TravelLoad load)
        {
            load.Files.Capture(false);
            var home = load.Files.ReadMap();
            CleanSnapshotTerrain(home);
            var fragments = _world.Collapsed.ConvertAll(DecodeWorld);
            if (home.saveVersion < 8 || fragments.Exists(map => map.saveVersion < 8))
                throw new InvalidDataException("整图合并需要原版分行地形数据");
            var terrain = DimensionAccretion.Merge(ReadTerrain(home), fragments.ConvertAll(ReadTerrain), out var placements);
            if (Math.Max(terrain.WidthTiles, terrain.HeightTiles) > SystemInfo.maxTextureSize)
                throw new InvalidDataException("并图尺寸超出设备纹理上限");
            DimensionTerrainTransfer.Apply(home, fragments, placements, terrain);
            for (int i = 0; i < fragments.Count; i++)
            {
                DimensionDiplomacy.BeforeAccretion(fragments[i]);
                DimensionEntityTransfer.Apply(home, fragments[i], placements[i]);
            }
            SetTerrain(home, terrain);
            load.Absorbed = fragments.Count;
            return home;
        }
    }
}
