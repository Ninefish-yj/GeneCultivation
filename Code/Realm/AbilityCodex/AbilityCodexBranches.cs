using System;
using System.Collections.Generic;

namespace Code.Realm.AbilityCodex
{
    /// <summary>超能系列下的一支子分支（如 元素系 → 火系）。分支按条目 ChainKey 前缀归口，仅作体系展示用。</summary>
    public sealed class AbilityBranchDef
    {
        public readonly AbilitySeries Series;
        public readonly string Id;
        public readonly string NameZh;
        public readonly string NameEn;

        internal AbilityBranchDef(AbilitySeries pSeries, string pId, string pNameZh, string pNameEn)
        {
            Series = pSeries; Id = pId; NameZh = pNameZh; NameEn = pNameEn;
        }

        /// <summary>树节点/选中态用的唯一键：<c>系列序号:分支id</c>。</summary>
        public string Key { get { return (int)Series + ":" + Id; } }
    }

    /// <summary>
    /// 系列 → 分支的登记表。元素系分三支：火系（ChainKey 前缀 fire_）、水系（water_）、雷系（thunder_）；其余系列暂无分支。
    /// 以后给某系补新分支，只需在此登记并在数据里改用对应前缀的 ChainKey。
    /// </summary>
    public static class AbilityCodexBranches
    {
        private static readonly AbilityBranchDef[] ElementBranches =
        {
            new AbilityBranchDef(AbilitySeries.Element, "fire", "火系", "Fire"),
            new AbilityBranchDef(AbilitySeries.Element, "water", "水系", "Water"),
            new AbilityBranchDef(AbilitySeries.Element, "thunder", "雷系", "Thunder"),
        };

        private static readonly AbilityBranchDef[] None = new AbilityBranchDef[0];
        private static readonly Dictionary<string, List<AbilityCodexEntry>> _cache =
            new Dictionary<string, List<AbilityCodexEntry>>(4);

        /// <summary>该系列登记的分支；没有分支的系列返回空表（树上层级直连条目）。</summary>
        public static IReadOnlyList<AbilityBranchDef> For(AbilitySeries pSeries)
        {
            return pSeries == AbilitySeries.Element ? (IReadOnlyList<AbilityBranchDef>)ElementBranches : None;
        }

        public static AbilityBranchDef Find(AbilitySeries pSeries, string pId)
        {
            if (string.IsNullOrEmpty(pId)) return null;
            IReadOnlyList<AbilityBranchDef> list = For(pSeries);
            for (int i = 0; i < list.Count; i++)
                if (list[i].Id == pId) return list[i];
            return null;
        }

        /// <summary>条目归属的分支 id（ChainKey 前缀）；无分支的系返回 null；前缀未登记时归入该系首支，避免条目在树上丢失。</summary>
        public static string BranchIdOf(AbilityCodexEntry pEntry)
        {
            if (pEntry == null) return null;
            IReadOnlyList<AbilityBranchDef> defs = For(pEntry.Series);
            if (defs.Count == 0) return null;
            string chain = pEntry.ChainKey ?? "";
            for (int i = 0; i < defs.Count; i++)
            {
                if (chain.StartsWith(defs[i].Id + "_", StringComparison.Ordinal)) return defs[i].Id;
            }
            return defs[0].Id;
        }

        /// <summary>该分支下的全部条目（保持图鉴登记顺序）。</summary>
        public static IReadOnlyList<AbilityCodexEntry> InBranch(AbilityBranchDef pBranch)
        {
            if (pBranch == null) return Array.Empty<AbilityCodexEntry>();
            List<AbilityCodexEntry> cached;
            if (_cache.TryGetValue(pBranch.Key, out cached)) return cached;
            IReadOnlyList<AbilityCodexEntry> all = AbilityCodexDb.BySeries(pBranch.Series);
            var list = new List<AbilityCodexEntry>(all.Count);
            for (int i = 0; i < all.Count; i++)
                if (BranchIdOf(all[i]) == pBranch.Id) list.Add(all[i]);
            _cache[pBranch.Key] = list;
            return list;
        }
    }
}