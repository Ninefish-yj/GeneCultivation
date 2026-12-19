using System.Collections.Generic;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 超能纹样图标库（纯数据，无 UnityEngine 依赖）：
    /// 每条超能各配一枚 24×24 单色镂空徽记，本体只存 0/1 掩码（'#' 实心笔画 / '.' 留白负形），
    /// 运行时可按条目 Rgb 或品质色整体着色。
    /// 点阵源文件：verification/ability_icons/src/batch_*.txt；
    /// 由 tools/ability_icons.py gen 生成 AbilityIconArt01.cs ~ AbilityIconArt06.cs。
    /// </summary>
    public static partial class AbilityIconDb
    {
        public const int IconSize = 24;
        public const int LineLength = 24;

        private static readonly string[] _empty = new string[0];
        private static Dictionary<string, string[]> _map;

        private static Dictionary<string, string[]> Map
        {
            get
            {
                if (_map == null)
                {
                    Dictionary<string, string[]> map = new Dictionary<string, string[]>(160);
                    AddBatch(map, Ids01, Art01);
                    AddBatch(map, Ids02, Art02);
                    AddBatch(map, Ids03, Art03);
                    AddBatch(map, Ids04, Art04);
                    AddBatch(map, Ids05, Art05);
                    AddBatch(map, Ids06, Art06);
                    _map = map;
                }
                return _map;
            }
        }

        /// <summary>取某条超能的纹样图标：返回 24 行字符串（每行 24 字符，'#' 实心 / '.' 留白）；未知 id 返回空数组。</summary>
        public static string[] Get(string pAbilityId)
        {
            if (string.IsNullOrEmpty(pAbilityId)) return _empty;
            string[] rows;
            return Map.TryGetValue(pAbilityId, out rows) ? rows : _empty;
        }

        public static bool Has(string pAbilityId)
        {
            return !string.IsNullOrEmpty(pAbilityId) && Map.ContainsKey(pAbilityId);
        }

        public static int Count { get { return Map.Count; } }

        private static void AddBatch(Dictionary<string, string[]> pMap, string[] pIds, string[][] pArt)
        {
            for (int i = 0; i < pIds.Length && i < pArt.Length; i++) pMap[pIds[i]] = pArt[i];
        }
    }
}