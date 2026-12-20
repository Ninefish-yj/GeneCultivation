using System.Collections.Generic;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 技巧库准入口径（纯逻辑，无 UnityEngine/Actor 依赖，可单测）：
    /// 普通超能只认 RequireEntryId == 自身；主超能（各系 *_lord_01，如 fire_lord_01 火主）
    /// 走 <see cref="AbilityHierarchy"/> 上下位关系，涵盖自身 + 全体传递下位超能的技巧（整系技巧库），
    /// 同时兼容既有 RequireEntryId 直接映射。境界门槛由 <see cref="CanUseEntry"/> 单独过滤（不可用仍列出）。
    /// </summary>
    public static class TechniqueLibrary
    {
        public static bool EntryAllowsTechnique(AbilityCodexEntry pEntry, string pRequireEntryId)
        {
            if (pEntry == null || string.IsNullOrEmpty(pRequireEntryId)) return false;
            if (string.Equals(pRequireEntryId, pEntry.Id, System.StringComparison.Ordinal)) return true;
            if (!AbilityHierarchy.IsLordEntry(pEntry)) return false;
            return AbilityHierarchy.IsSubordinate(pEntry.Id, pRequireEntryId);
        }

        public static bool CanUseEntry(AbilityCodexEntry pEntry, int pRealmTier, string pRequireEntryId, int pRequireRealmTier)
        {
            if (pEntry == null || string.IsNullOrEmpty(pRequireEntryId)) return false;
            if (!EntryAllowsTechnique(pEntry, pRequireEntryId)) return false;
            return pRealmTier >= pRequireRealmTier;
        }

        /// <summary>从名册行表里按上下位关系筛出该条目可列出的技巧（保持原顺序、天然去重）。</summary>
        public static void FilterRows(AbilityCodexEntry pEntry, IReadOnlyList<TechniqueRow> pRows, List<TechniqueRow> pOut)
        {
            if (pOut == null) return;
            pOut.Clear();
            if (pEntry == null || pRows == null) return;
            for (int i = 0; i < pRows.Count; i++)
            {
                TechniqueRow r = pRows[i];
                if (!EntryAllowsTechnique(pEntry, r.RequireEntryId)) continue;
                pOut.Add(r);
            }
        }
    }
}
