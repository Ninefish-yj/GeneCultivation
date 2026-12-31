using System;
using System.IO;
using HarmonyLib;

namespace Code.Core
{
    /// <summary>把附档绑定到原版实际载入的目录和成功提交的地图文件。选中槽位可能与当前世界不同。</summary>
    internal static class WorldSaveHooks
    {
        private static string _loadFolder;
        [ThreadStatic] private static string _saveTarget;

        internal static void Init()
        {
            var harmony = new Harmony("GeneCultivation.WorldSaveHooks");
            harmony.Patch(AccessTools.Method(typeof(SaveManager), nameof(SaveManager.loadData)),
                prefix: new HarmonyMethod(typeof(WorldSaveHooks), nameof(BeginLoad)));
            harmony.Patch(AccessTools.Method(typeof(SaveManager), nameof(SaveManager.saveMapData)),
                prefix: new HarmonyMethod(typeof(WorldSaveHooks), nameof(BeginSave)),
                finalizer: new HarmonyMethod(typeof(WorldSaveHooks), nameof(EndSave)));
            harmony.Patch(AccessTools.Method(typeof(Toolbox), nameof(Toolbox.MoveSafely)),
                postfix: new HarmonyMethod(typeof(WorldSaveHooks), nameof(MapCommitted)));
        }

        private static void BeginLoad(string pPath) { _loadFolder = pPath; }

        internal static string TakeLoadFolder()
        {
            string folder = _loadFolder;
            _loadFolder = null;
            return folder;
        }

        private static void BeginSave(string pFolder, bool pCompress)
        {
            _saveTarget = SaveManager.folderPath(pFolder) + (pCompress ? "map.wbox" : "map.wbax");
        }

        private static void EndSave() { _saveTarget = null; }

        private static void MapCommitted(string pNewPath, bool __result)
        {
            if (_saveTarget == null || pNewPath != _saveTarget || !__result) return;
            string folder = Path.GetDirectoryName(pNewPath);
            Code.Dimension.DimensionRealmManager.SaveMetaToDisk(folder);
            Code.Sect.SectArchivePatcher.Save(folder);
        }
    }
}
