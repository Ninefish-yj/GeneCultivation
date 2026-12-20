using System.Collections.Generic;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 超能纹样图标库（纯数据，无 UnityEngine 依赖）：
    /// 每条超能各配一枚 32×32 单色火焰纹章（实心流线火舌 + 卷涡 + 镂空负形），
    /// 本体只存 0/1 掩码（'#' 实心笔画 / '.' 留白负形），运行时可按条目 Rgb、品质色或专属强调色整体着色。
    /// 点阵源文件：verification/ability_icons/src/batch_*.txt（经 tools/ability_icon_src/flame_kit 生成）；
    /// 由 tools/ability_icons.py gen 生成 AbilityIconArt01.cs ~ AbilityIconArt07.cs。
    /// </summary>
    public static partial class AbilityIconDb
    {
        public const int IconSize = 32;
        public const int LineLength = 32;

        private static readonly string[] _empty = new string[0];
        private static Dictionary<string, string[]> _map;

        /// <summary>每图标专属强调色覆写：缺省 0 表示沿用条目 Rgb / 品质色；火主（主宰）用深红主色。</summary>
        private static readonly Dictionary<string, uint> TintMap = new Dictionary<string, uint>()
        {
            { "sprite_136", 0x9B1C16u }, // 火主：深红主色（亮部暖红金 #E0A34A 由 UI 渐层/高光叠加）
        };

        private static Dictionary<string, string[]> Map
        {
            get
            {
                if (_map == null)
                {
                    Dictionary<string, string[]> map = new Dictionary<string, string[]>(168);
                    AddBatch(map, Ids01, Art01);
                    AddBatch(map, Ids02, Art02);
                    AddBatch(map, Ids03, Art03);
                    AddBatch(map, Ids04, Art04);
                    AddBatch(map, Ids05, Art05);
                    AddBatch(map, Ids06, Art06);
                    AddBatch(map, Ids07, Art07);
                    _map = map;
                }
                return _map;
            }
        }

        /// <summary>取某条超能的纹样图标：返回 32 行字符串（每行 32 字符，'#' 实心 / '.' 留白）；未知 id 返回空数组。</summary>
        public static string[] Get(string pAbilityId)
        {
            if (string.IsNullOrEmpty(pAbilityId)) return _empty;
            string[] rows;
            return Map.TryGetValue(pAbilityId, out rows) ? rows : _empty;
        }

        /// <summary>取某条超能的图标强调色（0xRRGGBB）；0 表示沿用条目 Rgb / 品质色。</summary>
        public static uint GetTint(string pAbilityId)
        {
            uint rgb;
            if (string.IsNullOrEmpty(pAbilityId)) return 0u;
            return TintMap.TryGetValue(pAbilityId, out rgb) ? rgb : 0u;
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