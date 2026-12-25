using Code.Realm.AbilityCodex;

namespace Code.Dimension
{
    /// <summary>
    /// 维度空间图标库（纯数据，无 UnityEngine 依赖）：
    /// 每一种超能（AbilityIconDb 登记的 sprite_001..sprite_145）各配一枚专属「维度空间图标」，
    /// 落盘 GameResources/ui/dimension_icons/&lt;entryId&gt;.png（由美术管线生成，本类只负责路径映射）。
    /// 口径：维度空间星盘/列表的每个次级空间节点，主图标 = 该空间主人（开辟者）主超能对应的维度空间图标；
    /// 阶段（雏形 / 投影 / 固化）只用节点外环/光环/角标区分，不换主体图标，也不用通用徽记顶替。
    /// 加载走 Code.UI.DimensionIconCache（经 GeneIconCache.GetUiIcon 同一 Sprite 缓存路径）。
    /// 兜底口径：未命中 dimension_icons 时回退 ui/ability_icons/&lt;entryId&gt;（仅兜底，不算正式口径）；
    /// entryId 为空/未知（无主遗迹、继承前旧档未记录超能 id 等）时最终兜底旧图标 ui/ds_dimension_space。
    /// </summary>
    public static class DimensionIconDb
    {
        /// <summary>图标相对 GameResources/ 的目录（含结尾斜杠）。</summary>
        public const string RelDir = "ui/dimension_icons/";

        /// <summary>最终兜底图标（相对 GameResources/，不含扩展名）。</summary>
        public const string FallbackRel = "ui/ds_dimension_space";

        /// <summary>取某条超能对应的维度空间图标相对路径（不含扩展名）；未知 id 返回空串。</summary>
        public static string GetPath(string pEntryId)
        {
            return Has(pEntryId) ? RelDir + pEntryId : string.Empty;
        }

        /// <summary>该超能 id 是否在超能图鉴登记（145 条全覆盖）。</summary>
        public static bool Has(string pEntryId)
        {
            return AbilityIconDb.Has(pEntryId);
        }

        public static int Count { get { return AbilityIconDb.Count; } }

    }
}