using System;
using System.IO;
using UnityEngine;

namespace Code.Dimension
{
    public static partial class DimensionRealmManager
    {
        private static string _expansionFolder;
        private static DimensionLayout _expansion;

        internal static bool IsExpansionLoad(string folder)
        {
            return _expansion != null && folder == _expansionFolder;
        }

        private static void BeginExpansion(SavedMap saved, DimensionLayout layout)
        {
            // create() 持有当前世界的对象引用。用原版格式分离快照，并携带统计库，避免无路径加载重建空库。
            string folder = Path.Combine(Application.temporaryCachePath, "GeneCultivation-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(folder);
            _expansionFolder = folder;
            bool queued = false;
            try
            {
                saved.toZip(Path.Combine(folder, "map.wbox"));
                if (!Config.disable_db)
                {
                    SaveManager.saveStatsIn(folder);
                    if (!SaveManager.doesStatsDBExist(folder)) throw new IOException("扩图统计快照写入失败 " + folder);
                }
                SavedMap snapshot = SaveManager.getMapFromPath(folder);
                snapshot.check();
                if (snapshot.width != saved.width || snapshot.height != saved.height)
                    throw new InvalidDataException("扩图快照尺寸与计划不符");
                SmoothLoader.prepare();
                _expansion = layout;
                World.world.save_manager.loadData(snapshot, folder);
                queued = true;
            }
            finally
            {
                if (!queued) ClearExpansionSnapshot();
            }
        }

        private static void CompleteExpansion()
        {
            try
            {
                if (MapBox.width != _expansion.Canvas.CanvasZonesX * DimensionRealMapRules.ZoneTileSize ||
                    MapBox.height != _expansion.Canvas.CanvasZonesY * DimensionRealMapRules.ZoneTileSize)
                    throw new InvalidDataException("扩图重载后的真实地图尺寸与计划不符");
                _expansion.Publish(_world, _spaces);
            }
            finally
            {
                ClearExpansionSnapshot();
            }
        }

        private static void ClearExpansionSnapshot()
        {
            string folder = _expansionFolder;
            _expansionFolder = null;
            _expansion = null;
            File.Delete(Path.Combine(folder, "map.wbox"));
            File.Delete(SaveManager.generateStatsPath(folder));
            Directory.Delete(folder);
        }
    }
}
