using System.Collections.Generic;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 旧名册域技行 tq_* → 注册表合成领域 dm_sprite_XXX 的存档迁移映射。
    /// 领域技彻底统一后，旧版本存档里绑定在技巧槽的 17 个旧 tq_ id 按本表改写为新 id；
    /// 只迁移这 17 个已验收领域场（fx 对应 px-tech-dm_sprite_XXX，画面/参数逐像素不变），其余技巧 id 不变。
    /// </summary>
    internal static class TechniqueIdMigration
    {
        private static readonly Dictionary<string, string> OldToNew = Build();

        private static Dictionary<string, string> Build()
        {
            var map = new Dictionary<string, string>(17, System.StringComparer.Ordinal)
            {
                { "tq_liuwen", "dm_sprite_001" },
                { "tq_xuxin", "dm_sprite_002" },
                { "tq_jiaofeng", "dm_sprite_003" },
                { "tq_rongku", "dm_sprite_004" },
                { "tq_yuanhuo", "dm_sprite_005" },
                { "tq_xinlu", "dm_sprite_006" },
                { "tq_buxi", "dm_sprite_008" },
                { "tq_guiwei", "dm_sprite_009" },
                { "tq_lunyan_huanneizhuan", "dm_sprite_036" },
                { "tq_tianlujiangshi_koujie", "dm_sprite_045" },
                { "tq_jiehui_diechang", "dm_sprite_123" },
                { "tq_jieyan_huohuo", "dm_sprite_124" },
                { "tq_jieyanlinshi_sanhuan", "dm_sprite_125" },
                { "tq_fenjie_huojie", "dm_sprite_131" },
                { "tq_yanhuang_wanfu", "dm_sprite_132" },
                { "tq_zhongyan_jinlu", "dm_sprite_134" },
                { "tq_fenshi_jiaotu", "dm_sprite_135" },
            };
            return map;
        }

        /// <summary>旧 id 命中映射返回新 id；未命中原样返回（null/空白原样返回 null）。</summary>
        public static string Migrate(string pOldId)
        {
            if (string.IsNullOrEmpty(pOldId)) return pOldId;
            string next;
            return OldToNew.TryGetValue(pOldId, out next) ? next : pOldId;
        }

        /// <summary>迁移映射条数（恒为 17）。</summary>
        public static int Count { get { return OldToNew.Count; } }
    }
}
