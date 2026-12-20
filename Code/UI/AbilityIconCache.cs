using UnityEngine;

namespace Code.UI
{
    /// <summary>
    /// 超能火焰纹样图标缓存（512×512 RGBA 单色深红火焰纹样 PNG，AI 生图，透明底）：
    /// <c>AbilityIconDb.GetPath(id)</c> → "ui/ability_icons/&lt;id&gt;" →
    /// <c>GeneIconCache.GetUiIcon(rel)</c>（与基因/UI 图标同一 Sprite 加载路径：
    /// Resources 优先，其次 GameResources/ui/ability_icons/&lt;id&gt;.png 经 NCMS Sprites.LoadSprite）。
    /// 未知 id 或文件缺失返回 null；缺图与命中结果都在 GeneIconCache 内缓存。
    /// </summary>
    public static class AbilityIconCache
    {
        public static Sprite Get(string pAbilityId)
        {
            string rel = Code.Realm.AbilityCodex.AbilityIconDb.GetPath(pAbilityId);
            if (string.IsNullOrEmpty(rel)) return null;
            return GeneIconCache.GetUiIcon(rel);
        }
    }
}