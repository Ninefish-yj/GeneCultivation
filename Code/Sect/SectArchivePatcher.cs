
using System;
using System.Collections.Generic;
using System.IO;
using HarmonyLib;
using UnityEngine;
using Code.Core;
using Code.Realm;

namespace Code.Sect
{
    [Serializable]
    public class SectArchive
    {
        public string Name;
        public string AncestorName;
        public int AncestorTier;
        public int Breaks;
        public int BreakYear;
        public int DeathYear;
    }

    public static class SectArchivePatcher
    {
        private static Harmony _harmony;
        private static bool _initialized = false;

        public static void Init()
        {
            if (_initialized) return;
            _initialized = true;

            try
            {
                _harmony = new Harmony("GeneCultivation.SectArchive");

                var loadMethod = AccessTools.Method(typeof(SaveManager), nameof(SaveManager.loadWorld), new Type[] { typeof(string), typeof(bool) });
                if (loadMethod != null)
                {
                    var postfix = new HarmonyMethod(typeof(SectArchivePatcher), nameof(LoadWorldPostfix));
                    _harmony.Patch(loadMethod, postfix: postfix);
                    DSDebug.Verbose("[SectArchive] loadWorld补丁成功");
                }
                else
                {
                    DSDebug.Warning("[SectArchive] 未找到SaveManager.loadWorld方法");
                }

                var saveMethod = AccessTools.Method(typeof(SaveManager), nameof(SaveManager.saveMapData));
                if (saveMethod != null)
                {
                    var postfix = new HarmonyMethod(typeof(SectArchivePatcher), nameof(SaveMapDataPostfix));
                    _harmony.Patch(saveMethod, postfix: postfix);
                    DSDebug.Verbose("[SectArchive] saveMapData补丁成功");
                }
                else
                {
                    DSDebug.Warning("[SectArchive] 未找到SaveManager.saveMapData方法");
                }
            }
            catch (Exception e)
            { Code.Core.Safe.Report("SectArchivePatcher", e); }
        }

        private static void LoadWorldPostfix(string pPath)
        {
            try
            {
                string saveFolder = GetSaveFolderPath(pPath);
                if (string.IsNullOrEmpty(saveFolder)) return;

                string archiveFile = Path.Combine(saveFolder, "divine_ascension_sect_archives.json");
                var loaded = new List<SectArchive>();
                if (File.Exists(archiveFile))
                {
                    string json = File.ReadAllText(archiveFile);
                    if (!string.IsNullOrEmpty(json))
                    {
                        var wrapper = JsonUtility.FromJson<SerializableSectArchiveList>(json);
                        if (wrapper != null && wrapper.archives != null)
                        {
                            int ver = SidecarSchema.Normalize(wrapper.schema);
                            if (SidecarSchema.IsFuture(wrapper.schema, SerializableSectArchiveList.CurrentSchema))
                                DSDebug.Warning("[SectArchive] 存档 schema v" + ver + " 高于当前 v" + SerializableSectArchiveList.CurrentSchema + "，按当前版本宽容读取");
                            wrapper.schema = ver;
                            loaded = wrapper.archives;
                        }
                    }
                }
                SectManager.SetArchives(SectManager.PruneArchives(loaded));
                DSDebug.Verbose("[SectArchive] 从存档加载组织档案: " + loaded.Count + "条");
            }
            catch (Exception e)
            { Code.Core.Safe.Report("SectArchivePatcher", e); }
        }

        private static void SaveMapDataPostfix(string pFolder)
        {
            try
            {
                string saveFolder = GetSaveFolderPath(pFolder);
                if (string.IsNullOrEmpty(saveFolder)) return;

                var archives = SectManager.GetArchives();
                if (archives == null || archives.Count == 0) return;

                var valid = SectManager.PruneArchives(archives);
                var wrapper = new SerializableSectArchiveList { schema = SerializableSectArchiveList.CurrentSchema, archives = valid };
                string json = JsonUtility.ToJson(wrapper, true);

                string archiveFile = Path.Combine(saveFolder, "divine_ascension_sect_archives.json");
                AtomicFile.WriteAllText(archiveFile, json);
                DSDebug.Verbose("[SectArchive] 保存组织档案到存档: " + valid.Count + "条");
            }
            catch (Exception e)
            { Code.Core.Safe.Report("SectArchivePatcher", e); }
        }

        private static string GetSaveFolderPath(string path)
        {
            try
            {
                if (string.IsNullOrEmpty(path)) return null;
                try
                {
                    var folderMethod = AccessTools.Method(typeof(SaveManager), nameof(SaveManager.folderPath));
                    if (folderMethod != null)
                    {
                        string folder = folderMethod.Invoke(null, new object[] { path }) as string;
                        if (!string.IsNullOrEmpty(folder)) return folder;
                    }
                }
                catch (System.Exception __safeEx) { Code.Core.Safe.Report("SectArchivePatcher", __safeEx); }
                if (Directory.Exists(path)) return path;
                string dir = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir)) return dir;
                return null;
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("SectArchivePatcher", __safeEx); return null; }
        }

        [Serializable]
        private class SerializableSectArchiveList
        {
            public const int CurrentSchema = 1;
            public int schema = CurrentSchema;
            public List<SectArchive> archives;
        }
    }
}
