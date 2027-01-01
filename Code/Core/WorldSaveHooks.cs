using System;
using System.IO;
using Code.Dimension;
using HarmonyLib;

namespace Code.Core
{
    /// <summary>把附档绑定到原版实际载入的目录和成功提交的地图文件。选中槽位可能与当前世界不同。</summary>
    internal static class WorldSaveHooks
    {
        private static string _loadFolder;
        [ThreadStatic] private static string _saveTarget;
        [ThreadStatic] private static bool _capturing;
        [ThreadStatic] private static MapStats _savingStats;

        // Harmony 跳过原方法后仍会执行 postfix。外层槽位使用主世界附档，内部快照使用当前地图附档。
        internal static bool IsSavingVisit => !_capturing && DimensionRealmManager.IsVisiting;

        internal static void CaptureWorld(string folder, bool withPreview)
        {
            if (_capturing) throw new InvalidOperationException("世界快照不能嵌套创建");
            _capturing = true;
            try
            {
                if (withPreview) SaveManager.saveWorldToDirectory(folder);
                else SaveManager.saveMapData(folder);
            }
            finally { _capturing = false; }
        }

        internal static void Init()
        {
            var harmony = new Harmony("GeneCultivation.WorldSaveHooks");
            harmony.Patch(AccessTools.Method(typeof(SaveManager), nameof(SaveManager.loadData)),
                prefix: new HarmonyMethod(typeof(WorldSaveHooks), nameof(BeginLoad)));
            harmony.Patch(AccessTools.Method(typeof(MapBox), nameof(MapBox.addClearWorld)),
                postfix: new HarmonyMethod(typeof(WorldSaveHooks), nameof(QueueTravelTileReset)));
            harmony.Patch(AccessTools.Method(typeof(SaveManager), nameof(SaveManager.saveMapData)),
                prefix: new HarmonyMethod(typeof(WorldSaveHooks), nameof(BeginSave)),
                finalizer: new HarmonyMethod(typeof(WorldSaveHooks), nameof(EndSave)));
            harmony.Patch(AccessTools.Method(typeof(Toolbox), nameof(Toolbox.MoveSafely)),
                postfix: new HarmonyMethod(typeof(WorldSaveHooks), nameof(MapCommitted)));
        }

        private static void BeginLoad(string pPath)
        {
            DimensionRealmManager.ResetLiveWorlds();
            _loadFolder = pPath;
        }

        private static void QueueTravelTileReset(MapBox __instance, int pNextWidth, int pNextHeight)
        {
            if (!DimensionRealmManager.IsTravelLoad(_loadFolder) ||
                !DimensionRealMapRules.NeedsShapeReset(MapBox.width, MapBox.height, pNextWidth, pNextHeight)) return;

            // 与原版顺序一致，排在 clearWorld 之后、setMapSize 之前。
            var clearTiles = AccessTools.Method(typeof(MapBox), "clearTiles")
                ?? throw new MissingMethodException(nameof(MapBox), "clearTiles");
            SmoothLoader.add(() => clearTiles.Invoke(__instance, null), "Clean old Tiles");
        }

        internal static string TakeLoadFolder()
        {
            string folder = _loadFolder;
            _loadFolder = null;
            return folder;
        }

        private static bool BeginSave(string pFolder, bool pCompress, ref SavedMap __result)
        {
            if (IsSavingVisit)
            {
                __result = DimensionRealmManager.SaveVisit(pFolder, pCompress);
                return false;
            }
            _saveTarget = SaveManager.folderPath(pFolder) + (pCompress ? "map.wbox" : "map.wbax");
            // 原版 SavedMap.create 引用活动地图的 MapStats。只在外层存档序列化期间附加总表。
            if (!_capturing)
            {
                _savingStats = World.world.map_stats;
                DimensionRealmManager.WriteDimensions(_savingStats);
            }
            return true;
        }

        private static void EndSave()
        {
            _savingStats?.custom_data?.custom_data_string?.Remove(DimensionMapStorage.Key);
            _savingStats = null;
            _saveTarget = null;
        }

        private static void MapCommitted(string pNewPath, bool __result)
        {
            if (_saveTarget == null || pNewPath != _saveTarget || !__result) return;
            string folder = Path.GetDirectoryName(pNewPath);
            Code.Sect.SectArchivePatcher.Save(folder);
        }
    }
}
