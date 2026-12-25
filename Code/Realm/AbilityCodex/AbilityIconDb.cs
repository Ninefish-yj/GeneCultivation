using System.Collections.Generic;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 超能纹章图标库（纯数据，无 UnityEngine 依赖）：
    /// 136 条超能各配一枚 512×512 RGBA 单色火焰纹样 PNG（AI 生图：部落纹身式火焰字纹/纹章印记、
    /// 透明底、全图唯一平涂深红 #9B1C16，无渐变无高光无橙黄），落盘 GameResources/ui/ability_icons/&lt;id&gt;.png。
    /// 生图管线：tools/ability_icon_src/sigil_prompt.py（统一 STYLE + 每枚纹样结构）→ image_gen 逐枚生成
    /// → tools/ability_icon_src/sigil_post.py 归一化 512×512 居中留白并强制填回单色深红；校验见 tools/ability_icons.py validate。
    /// 运行时 UI 走 Code.UI.AbilityIconCache.Get(id)（经 GeneIconCache.GetUiIcon 同一 Sprite 加载路径）。
    /// </summary>
    public static class AbilityIconDb
    {
        /// <summary>PNG 边长（px）。</summary>
        public const int IconSize = 512;

        /// <summary>图标相对 GameResources/ 的目录（含结尾斜杠）。</summary>
        public const string RelDir = "ui/ability_icons/";

        private static readonly string[] Ids =
        {
            "sprite_001", "sprite_002", "sprite_003", "sprite_004", "sprite_005", "sprite_006", "sprite_007", "sprite_008",
            "sprite_009", "sprite_010", "sprite_011", "sprite_012", "sprite_013", "sprite_014", "sprite_015", "sprite_016",
            "sprite_017", "sprite_018", "sprite_019", "sprite_020", "sprite_021", "sprite_022", "sprite_023", "sprite_024",
            "sprite_025", "sprite_026", "sprite_027", "sprite_028", "sprite_029", "sprite_030", "sprite_031", "sprite_032",
            "sprite_033", "sprite_034", "sprite_035", "sprite_036", "sprite_037", "sprite_038", "sprite_039", "sprite_040",
            "sprite_041", "sprite_042", "sprite_043", "sprite_044", "sprite_045", "sprite_046", "sprite_047", "sprite_048",
            "sprite_049", "sprite_050", "sprite_051", "sprite_052", "sprite_053", "sprite_054", "sprite_055", "sprite_056",
            "sprite_057", "sprite_058", "sprite_059", "sprite_060", "sprite_061", "sprite_062", "sprite_063", "sprite_064",
            "sprite_065", "sprite_066", "sprite_067", "sprite_068", "sprite_069", "sprite_070", "sprite_071", "sprite_072",
            "sprite_073", "sprite_074", "sprite_075", "sprite_076", "sprite_077", "sprite_078", "sprite_079", "sprite_080",
            "sprite_081", "sprite_082", "sprite_083", "sprite_084", "sprite_085", "sprite_086", "sprite_087", "sprite_088",
            "sprite_089", "sprite_090", "sprite_091", "sprite_092", "sprite_093", "sprite_094", "sprite_095", "sprite_096",
            "sprite_097", "sprite_098", "sprite_099", "sprite_100", "sprite_101", "sprite_102", "sprite_103", "sprite_104",
            "sprite_105", "sprite_106", "sprite_107", "sprite_108", "sprite_109", "sprite_110", "sprite_111", "sprite_112",
            "sprite_113", "sprite_114", "sprite_115", "sprite_116", "sprite_117", "sprite_118", "sprite_119", "sprite_120",
            "sprite_121", "sprite_122", "sprite_123", "sprite_124", "sprite_125", "sprite_126", "sprite_127", "sprite_128",
            "sprite_129", "sprite_130", "sprite_131", "sprite_132", "sprite_133", "sprite_134", "sprite_135", "sprite_136",
            "sprite_137", "sprite_138", "sprite_139", "sprite_140", "sprite_141", "sprite_142", "sprite_143", "sprite_144",
            "sprite_145",
        };

        private static readonly HashSet<string> _set = new HashSet<string>(Ids);

        /// <summary>取某条超能的图标资源相对路径（不含扩展名，供 GeneIconCache.GetUiIcon 使用）；未知 id 返回空串。</summary>
        public static string GetPath(string pAbilityId)
        {
            return Has(pAbilityId) ? RelDir + pAbilityId : string.Empty;
        }

        /// <summary>图标资源是否登记（136 条图鉴 id 全覆盖）。</summary>
        public static bool Has(string pAbilityId)
        {
            return !string.IsNullOrEmpty(pAbilityId) && _set.Contains(pAbilityId);
        }

        public static int Count { get { return _set.Count; } }
    }
}
