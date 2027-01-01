
using System.Collections.Generic;
using System.IO;
using Code.Core;

namespace Code.Sect
{
    public static class SectArchivePatcher
    {
        private const string FileName = "divine_ascension_sect_archives.json";

        // 世界年份在 on_world_loaded 时才有效。无路径的新世界也必须替换上一世界的名单。
        internal static void Load(string folder)
        {
            var loaded = new List<SectArchive>();
            if (!string.IsNullOrEmpty(folder) && File.Exists(Path.Combine(folder, FileName)))
            {
                loaded = SectArchiveCodec.Decode(File.ReadAllText(Path.Combine(folder, FileName)));
            }
            SectManager.SetArchives(SectManager.PruneArchives(loaded));
        }

        internal static void Save(string folder)
        {
            // 复用槽位时也写空列表，防止旧档案重新出现。
            var records = SectManager.PruneArchives(SectManager.GetArchives());
            AtomicFile.WriteAllText(Path.Combine(folder, FileName), SectArchiveCodec.Encode(records));
        }
    }
}
