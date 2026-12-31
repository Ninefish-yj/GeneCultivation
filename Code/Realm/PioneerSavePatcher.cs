
using System;
using System.Collections.Generic;
using System.IO;
using HarmonyLib;
using UnityEngine;
using Code.Core;

namespace Code.Realm
{
    public static class PioneerSavePatcher
    {
        private static Harmony _harmony;
        private static bool _initialized = false;
        private static string _currentSaveFolder = null;

        public static void Init()
        {
            if (_initialized) return;
            _initialized = true;

            try
            {
                _harmony = new Harmony("GeneCultivation.PioneerSave");

                var loadMethod = AccessTools.Method(typeof(SaveManager), nameof(SaveManager.loadWorld), new System.Type[] { typeof(string), typeof(bool) });
                if (loadMethod != null)
                {
                    var postfix = new HarmonyMethod(typeof(PioneerSavePatcher), nameof(LoadWorldPostfix));
                    _harmony.Patch(loadMethod, postfix: postfix);
                    DSDebug.Verbose("[PioneerSave] loadWorld补丁成功");
                }
                else
                {
                    DSDebug.Warning("[PioneerSave] 未找到SaveManager.loadWorld方法");
                }

                var saveMethod = AccessTools.Method(typeof(SaveManager), nameof(SaveManager.saveMapData));
                if (saveMethod != null)
                {
                    var postfix = new HarmonyMethod(typeof(PioneerSavePatcher), nameof(SaveMapDataPostfix));
                    _harmony.Patch(saveMethod, postfix: postfix);
                    DSDebug.Verbose("[PioneerSave] saveMapData补丁成功");
                }
                else
                {
                    DSDebug.Warning("[PioneerSave] 未找到SaveManager.saveMapData方法");
                }
            }
            catch (Exception e)
            { Code.Core.Safe.Report("PioneerSavePatcher", e); }
        }

        private static void LoadWorldPostfix(string pPath)
        {
            try
            {
                _currentSaveFolder = GetSaveFolderPath(pPath);
                if (string.IsNullOrEmpty(_currentSaveFolder)) return;

                Code.Realm.RealmJudge.MarkLoadedFromSave();

                string pioneerFile = Path.Combine(_currentSaveFolder, "divine_ascension_pioneers.json");
                if (File.Exists(pioneerFile))
                {
                    string json = File.ReadAllText(pioneerFile);
                    if (!string.IsNullOrEmpty(json))
                    {
                        var dict = JsonUtility.FromJson<SerializablePioneerDict>(json);
                        if (dict != null && dict.keys != null)
                        {
                            int ver = SidecarSchema.Normalize(dict.schema);
                            if (SidecarSchema.IsFuture(dict.schema, SerializablePioneerDict.CurrentSchema))
                                DSDebug.Warning("[PioneerSave] 存档 schema v" + ver + " 高于当前 v" + SerializablePioneerDict.CurrentSchema + "，按当前版本宽容读取");
                            dict.schema = ver;
                            Code.Realm.RealmJudge.ClearPioneersInternal();
                            for (int i = 0; i < dict.keys.Count && i < dict.values.Count; i++)
                            {
                                Code.Realm.RealmJudge.SetPioneerInternal(dict.keys[i], dict.values[i]);
                            }
                            DSDebug.Verbose("[PioneerSave] 从存档加载先驱者数据: " + dict.keys.Count + "条");
                        }
                    }
                }
                else
                {
                    Code.Realm.RealmJudge.ClearPioneersInternal();
                    DSDebug.Verbose("[PioneerSave] 新存档，先驱者数据已清空");
                }
            }
            catch (Exception e)
            { Code.Core.Safe.Report("PioneerSavePatcher", e); }
        }

        private static void SaveMapDataPostfix(string pFolder)
        {
            try
            {
                string saveFolder = GetSaveFolderPath(pFolder);
                if (string.IsNullOrEmpty(saveFolder)) return;

                var pioneers = Code.Realm.RealmJudge.GetAllPioneersInternal();
                if (pioneers == null || pioneers.Count == 0) return;

                var dict = new SerializablePioneerDict();
                dict.schema = SerializablePioneerDict.CurrentSchema;
                dict.keys = new List<int>(pioneers.Keys);
                dict.values = new List<string>(pioneers.Values);
                string json = JsonUtility.ToJson(dict, true);

                string pioneerFile = Path.Combine(saveFolder, "divine_ascension_pioneers.json");
                AtomicFile.WriteAllText(pioneerFile, json);
                DSDebug.Verbose("[PioneerSave] 保存先驱者数据到存档: " + pioneers.Count + "条");
            }
            catch (Exception e)
            { Code.Core.Safe.Report("PioneerSavePatcher", e); }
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
                catch (System.Exception __safeEx) { Code.Core.Safe.Report("PioneerSavePatcher", __safeEx); }

                if (Directory.Exists(path)) return path;

                string dir = Path.GetDirectoryName(path);
                if (!string.IsNullOrEmpty(dir) && Directory.Exists(dir)) return dir;

                return null;
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("PioneerSavePatcher", __safeEx); return null; }
        }

        [Serializable]
        private class SerializablePioneerDict
        {
            public const int CurrentSchema = 1;
            public int schema = CurrentSchema;
            public List<int> keys;
            public List<string> values;
        }
    }
}


