using System;
using System.Collections.Generic;
using System.IO;
using Code.Core;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;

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

    /// <summary>磁盘槽位和维度旅行快照共用的组织历史格式。筛选年份由世界加载后的管理器负责。</summary>
    internal static class SectArchiveCodec
    {
        private const int CurrentSchema = 1;

        internal static string Encode(List<SectArchive> archives)
        {
            if (archives == null) throw new ArgumentNullException(nameof(archives));
            return JsonConvert.SerializeObject(new { schema = CurrentSchema, yearSeconds = SectAnnualRules.WorldYearSeconds, archives }, Formatting.Indented);
        }

        internal static List<SectArchive> Decode(string json)
        {
            if (string.IsNullOrWhiteSpace(json)) throw new InvalidDataException("组织档案内容为空");
            JObject root;
            using (var reader = new JsonTextReader(new StringReader(json)) { DateParseHandling = DateParseHandling.None })
            {
                root = JObject.Load(reader, new JsonLoadSettings { DuplicatePropertyNameHandling = DuplicatePropertyNameHandling.Error });
                if (reader.Read()) throw new InvalidDataException("组织档案根对象后仍有数据");
            }

            var version = root["schema"];
            if (version != null && (version.Type != JTokenType.Integer || (int)version < 0 ||
                SidecarSchema.IsFuture((int)version, CurrentSchema)))
                throw new InvalidDataException("组织档案版本不受支持 " + version);

            // 旧版 JsonUtility 会把空名单写成只含 schema=1 的对象。其他缺字段情形不能当作空名单。
            if (root.Count == 1 && version != null && (int)version == 1) return new List<SectArchive>();
            if (!(root["archives"] is JArray rows))
                throw new InvalidDataException("组织档案缺少 archives 数组");
            var yearSeconds = root["yearSeconds"];
            if (yearSeconds != null && (yearSeconds.Type != JTokenType.Integer || (int)yearSeconds != SectAnnualRules.WorldYearSeconds))
                throw new InvalidDataException("组织档案年份单位不受支持 " + yearSeconds);
            for (int i = 0; i < rows.Count; i++)
            {
                if (!(rows[i] is JObject row) || row[nameof(SectArchive.Name)]?.Type != JTokenType.String ||
                    string.IsNullOrWhiteSpace((string)row[nameof(SectArchive.Name)]))
                    throw new InvalidDataException("组织档案名称无效，记录 " + i);
            }
            var records = rows.ToObject<List<SectArchive>>();
            if (yearSeconds == null)
            {
                for (int i = 0; i < records.Count; i++)
                {
                    SectArchive record = records[i];
                    if (rows[i][nameof(SectArchive.DeathYear)] != null)
                        record.DeathYear = SectAnnualRules.LegacyYear(record.DeathYear);
                    if (record.BreakYear > 0 || (record.Breaks > 0 && rows[i][nameof(SectArchive.BreakYear)] != null))
                        record.BreakYear = SectAnnualRules.LegacyYear(record.BreakYear);
                }
            }
            return records;
        }
    }
}
