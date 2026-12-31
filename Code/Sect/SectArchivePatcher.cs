
using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using Code.Core;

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
        private const string FileName = "divine_ascension_sect_archives.json";

        // 世界年份在 on_world_loaded 时才有效。无路径的新世界也必须替换上一世界的名单。
        internal static void Load(string folder)
        {
            var loaded = new List<SectArchive>();
            if (!string.IsNullOrEmpty(folder) && File.Exists(Path.Combine(folder, FileName)))
            {
                string json = File.ReadAllText(Path.Combine(folder, FileName));
                var wrapper = JsonUtility.FromJson<SerializableSectArchiveList>(json);
                if (wrapper?.archives == null || SidecarSchema.IsFuture(wrapper.schema, SerializableSectArchiveList.CurrentSchema))
                    throw new InvalidDataException("组织档案格式或版本不受支持 " + folder);
                loaded = wrapper.archives;
            }
            SectManager.SetArchives(SectManager.PruneArchives(loaded));
        }

        internal static void Save(string folder)
        {
            var wrapper = new SerializableSectArchiveList
            {
                schema = SerializableSectArchiveList.CurrentSchema,
                archives = SectManager.PruneArchives(SectManager.GetArchives())
            };
            // 复用槽位时也写空列表，防止旧档案重新出现。
            AtomicFile.WriteAllText(Path.Combine(folder, FileName), JsonUtility.ToJson(wrapper, true));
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
