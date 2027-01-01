using System.Collections.Generic;
using System.IO;
using Newtonsoft.Json.Linq;

namespace Code.Dimension
{
    internal static class DimensionMapStorage
    {
        internal const string Key = "GeneCultivation.dimensions";

        // 存在内嵌数据时，即使空间数为零，也不能混入同一槽位上一张地图遗留的附档。
        internal static JObject Read(IDictionary<string, string> data, string folder)
        {
            if (data != null && data.TryGetValue(Key, out string json))
            {
                if (string.IsNullOrWhiteSpace(json)) throw new InvalidDataException("主图中的维度档案为空");
                var root = JObject.Parse(json);
                if (root["SchemaVersion"]?.Type != JTokenType.Integer ||
                    (int)root["SchemaVersion"] != DimensionRealmRules.SchemaVersion || !(root["Spaces"] is JArray) ||
                    !(root["World"] is JObject))
                    throw new InvalidDataException("主图中的维度档案结构不完整");
                data.Remove(Key);
                return root;
            }
            if (string.IsNullOrEmpty(folder)) return null;
            string path = Path.Combine(folder, "GeneCultivationDim", "meta.json");
            return File.Exists(path) ? JObject.Parse(File.ReadAllText(path)) : null;
        }
    }
}
