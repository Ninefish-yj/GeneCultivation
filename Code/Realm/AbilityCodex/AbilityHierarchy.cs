using System;
using System.Collections.Generic;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 超能上下位关系（纯逻辑、无 UnityEngine 依赖，可单测）。
    /// 规则（全部由现有数据 ChainId/Tier 推导，不编造跨链关系）：
    ///   1) 每系每个分支可有一条「主超能」根：传承链 Id 形如 &lt;branch&gt;_lord_01（如 fire_lord_01 火主、water_lord_01 水主），
    ///      本系本分支其余全部超能（含该支九律 9 条）都是它的传递下位；主超能自身无上位。
    ///   2) 同一传承链（ChainId）内：Tier 越高越是上位；直接上下位 = 相邻 Tier（Tier+1 / Tier-1）。
    ///   3) 同链链顶（最高 Tier，或无后继的同链末条）的直接上位 = 同分支主超能（若存在；该分支暂无主超能时不挂根，如当前水系样板）。
    /// 关系恒为无环、无自反；每条链的上位只在本分支内汇集，不跨分支挂根。
    /// 新增其他系/分支主超能时只需在数据里加一行 ChainId=&lt;branch&gt;_lord_01、Potential=主宰、Series=该系，
    /// 本类自动把它识别为该系该分支 root，无需改代码。
    /// </summary>
    public static class AbilityHierarchy
    {
        /// <summary>主超能传承链命名约定：Id 以 _lord_01 结尾（fire_lord_01 / water_lord_01 / ...）。</summary>
        public const string LordChainSuffix = "_lord_01";

        private static readonly object _lock = new object();
        private static Dictionary<string, AbilityCodexEntry> _byId;
        private static Dictionary<string, List<AbilityCodexEntry>> _directSuperiors;
        private static Dictionary<string, List<AbilityCodexEntry>> _directSubordinates;
        private static Dictionary<string, List<AbilityCodexEntry>> _superiors;
        private static Dictionary<string, List<AbilityCodexEntry>> _subordinates;
        private static Dictionary<AbilityBranchKey, AbilityCodexEntry> _roots;

        private readonly struct AbilityBranchKey : IEquatable<AbilityBranchKey>
        {
            public readonly AbilitySeries Series;
            public readonly string Branch;

            public AbilityBranchKey(AbilitySeries pSeries, string pBranch)
            {
                Series = pSeries; Branch = pBranch ?? string.Empty;
            }

            public bool Equals(AbilityBranchKey pOther)
            {
                return Series == pOther.Series && string.Equals(Branch, pOther.Branch, StringComparison.Ordinal);
            }

            public override bool Equals(object pObj) { return pObj is AbilityBranchKey && Equals((AbilityBranchKey)pObj); }

            public override int GetHashCode() { return ((int)Series * 397) ^ (Branch != null ? Branch.GetHashCode() : 0); }
        }

        /// <summary>是否主超能传承链（命名约定 ..._lord_01）。</summary>
        public static bool IsLordChain(string pChainId)
        {
            return !string.IsNullOrEmpty(pChainId)
                && pChainId.Length > LordChainSuffix.Length
                && pChainId.EndsWith(LordChainSuffix, StringComparison.Ordinal);
        }

        public static bool IsLordEntry(AbilityCodexEntry pEntry)
        {
            return pEntry != null && IsLordChain(pEntry.ChainKey);
        }

        public static bool IsLordEntry(string pEntryId)
        {
            AbilityCodexEntry e;
            return !string.IsNullOrEmpty(pEntryId) && EnsureBuilt() && _byId.TryGetValue(pEntryId, out e) && IsLordEntry(e);
        }

        /// <summary>某系的主超能根（没有则 null）；无分支的系列按自身取，有分支的系列取登记表首支（火系）。</summary>
        public static AbilityCodexEntry RootOf(AbilitySeries pSeries)
        {
            EnsureBuilt();
            IReadOnlyList<AbilityBranchDef> branches = AbilityCodexBranches.For(pSeries);
            string branchId = branches.Count > 0 ? branches[0].Id : null;
            return RootOf(pSeries, branchId);
        }

        /// <summary>某系某分支的主超能根（没有或该分支暂无主超能则 null，如当前水系样板）。</summary>
        public static AbilityCodexEntry RootOf(AbilitySeries pSeries, string pBranchId)
        {
            EnsureBuilt();
            AbilityCodexEntry root;
            return _roots.TryGetValue(new AbilityBranchKey(pSeries, pBranchId), out root) ? root : null;
        }

        /// <summary>直接上位（同链 Tier+1，链顶则为本系主超能）；主超能为空。</summary>
        public static IReadOnlyList<AbilityCodexEntry> DirectSuperiors(string pId)
        {
            EnsureBuilt();
            return Lookup(_directSuperiors, pId);
        }

        /// <summary>传递上位（沿直接上位逐级向上，不含自身；主超能为空）。</summary>
        public static IReadOnlyList<AbilityCodexEntry> Superiors(string pId)
        {
            EnsureBuilt();
            return Lookup(_superiors, pId);
        }

        /// <summary>直接下位（同链 Tier-1；主超能的直接下位 = 各链链顶与九律 9 条）。</summary>
        public static IReadOnlyList<AbilityCodexEntry> DirectSubordinates(string pId)
        {
            EnsureBuilt();
            return Lookup(_directSubordinates, pId);
        }

        /// <summary>传递下位（全体下级，不含自身；火主 = 其余 135 条火系超能）。</summary>
        public static IReadOnlyList<AbilityCodexEntry> Subordinates(string pId)
        {
            EnsureBuilt();
            return Lookup(_subordinates, pId);
        }

        public static bool IsDirectSuperior(string pSuperiorId, string pSubordinateId)
        {
            if (string.IsNullOrEmpty(pSuperiorId) || string.IsNullOrEmpty(pSubordinateId) || pSuperiorId == pSubordinateId) return false;
            return ContainsId(DirectSuperiors(pSubordinateId), pSuperiorId);
        }

        public static bool IsSuperior(string pSuperiorId, string pSubordinateId)
        {
            if (string.IsNullOrEmpty(pSuperiorId) || string.IsNullOrEmpty(pSubordinateId) || pSuperiorId == pSubordinateId) return false;
            return ContainsId(Superiors(pSubordinateId), pSuperiorId);
        }

        public static bool IsDirectSubordinate(string pSuperiorId, string pSubordinateId)
        {
            return IsDirectSuperior(pSuperiorId, pSubordinateId);
        }

        /// <summary>传递下位判定（pSuperiorId 是 pSubordinateId 的任一上级；不含自身）。</summary>
        public static bool IsSubordinate(string pSuperiorId, string pSubordinateId)
        {
            return IsSuperior(pSuperiorId, pSubordinateId);
        }

        /// <summary>图鉴/详情展示行：「上位：X ｜ 下位：N 条」（上位显示直接上级；主超能上位为「无」）。</summary>
        public static string SummaryLine(AbilityCodexEntry pEntry)
        {
            if (pEntry == null) return string.Empty;
            return SummaryLine(pEntry.Id);
        }

        public static string SummaryLine(string pId)
        {
            if (string.IsNullOrEmpty(pId)) return string.Empty;
            var sup = DirectSuperiors(pId);
            var sub = Subordinates(pId);
            bool en = Code.UI.UILocalization.IsEnglishUI;
            string supText;
            if (sup.Count == 0) supText = en ? "none" : "无";
            else
            {
                var sb = new System.Text.StringBuilder();
                for (int i = 0; i < sup.Count; i++)
                {
                    if (i > 0) sb.Append(en ? ", " : "、");
                    sb.Append(en && !string.IsNullOrEmpty(sup[i].NameEn) ? sup[i].NameEn : sup[i].Name);
                }
                supText = sb.ToString();
            }
            return en
                ? "Superior: " + supText + " | Subordinate: " + sub.Count
                : "上位：" + supText + " ｜ 下位：" + sub.Count + " 条";
        }

        /// <summary>供校验：世界表是否已构建。</summary>
        public static int EntryCount
        {
            get { EnsureBuilt(); return _byId.Count; }
        }

        private static IReadOnlyList<AbilityCodexEntry> Lookup(Dictionary<string, List<AbilityCodexEntry>> pMap, string pId)
        {
            if (string.IsNullOrEmpty(pId) || !EnsureBuilt()) return Array.Empty<AbilityCodexEntry>();
            List<AbilityCodexEntry> list;
            return pMap.TryGetValue(pId, out list) ? list : (IReadOnlyList<AbilityCodexEntry>)Array.Empty<AbilityCodexEntry>();
        }

        private static bool ContainsId(IReadOnlyList<AbilityCodexEntry> pList, string pId)
        {
            for (int i = 0; i < pList.Count; i++)
                if (pList[i] != null && string.Equals(pList[i].Id, pId, StringComparison.Ordinal)) return true;
            return false;
        }

        private static bool EnsureBuilt()
        {
            if (_byId != null) return true;
            lock (_lock)
            {
                if (_byId != null) return true;
                Build();
            }
            return true;
        }

        private static void Build()
        {
            var byId = new Dictionary<string, AbilityCodexEntry>(StringComparer.Ordinal);
            var directSup = new Dictionary<string, List<AbilityCodexEntry>>(StringComparer.Ordinal);
            var directSub = new Dictionary<string, List<AbilityCodexEntry>>(StringComparer.Ordinal);
            var roots = new Dictionary<AbilityBranchKey, AbilityCodexEntry>();

            IReadOnlyList<AbilityCodexEntry> all = AbilityCodexDb.All;
            for (int i = 0; i < all.Count; i++)
            {
                AbilityCodexEntry e = all[i];
                if (e == null || string.IsNullOrEmpty(e.Id) || byId.ContainsKey(e.Id)) continue;
                byId[e.Id] = e;
                directSup[e.Id] = new List<AbilityCodexEntry>(1);
                directSub[e.Id] = new List<AbilityCodexEntry>();
                var key = new AbilityBranchKey(e.Series, AbilityCodexBranches.BranchIdOf(e));
                if (IsLordEntry(e) && !roots.ContainsKey(key)) roots[key] = e;
            }

            // 同链相邻 Tier：Tier 高者为上位。
            var byChain = new Dictionary<string, List<AbilityCodexEntry>>(StringComparer.Ordinal);
            foreach (AbilityCodexEntry e in byId.Values)
            {
                string chain = e.ChainKey ?? string.Empty;
                List<AbilityCodexEntry> list;
                if (!byChain.TryGetValue(chain, out list)) { list = new List<AbilityCodexEntry>(); byChain[chain] = list; }
                list.Add(e);
            }
            foreach (var kv in byChain)
            {
                List<AbilityCodexEntry> list = kv.Value;
                list.Sort((a, b) => a.Tier.CompareTo(b.Tier));
                for (int i = 0; i < list.Count; i++)
                {
                    AbilityCodexEntry lower = list[i];
                    if (IsLordEntry(lower)) continue;
                    AbilityCodexEntry upper = null;
                    for (int j = i + 1; j < list.Count; j++)
                        if (list[j].Tier > lower.Tier) { upper = list[j]; break; }
                    if (upper == null)
                    {
                        AbilityCodexEntry root;
                        var key = new AbilityBranchKey(lower.Series, AbilityCodexBranches.BranchIdOf(lower));
                        if (roots.TryGetValue(key, out root) && !ReferenceEquals(root, lower)) upper = root;
                    }
                    if (upper == null || ReferenceEquals(upper, lower)) continue;
                    if (!directSup[lower.Id].Contains(upper)) directSup[lower.Id].Add(upper);
                    if (!directSub[upper.Id].Contains(lower)) directSub[upper.Id].Add(lower);
                }
            }

            // 传递闭包（带访问集合防环；结构本身 Tier 严格递增无环）。
            var supClosure = new Dictionary<string, List<AbilityCodexEntry>>(StringComparer.Ordinal);
            var subClosure = new Dictionary<string, List<AbilityCodexEntry>>(StringComparer.Ordinal);
            foreach (string id in byId.Keys)
            {
                var visited = new HashSet<string>(StringComparer.Ordinal);
                var queue = new Queue<AbilityCodexEntry>();
                foreach (AbilityCodexEntry s in directSup[id]) queue.Enqueue(s);
                var supList = new List<AbilityCodexEntry>();
                while (queue.Count > 0)
                {
                    AbilityCodexEntry cur = queue.Dequeue();
                    if (cur == null || cur.Id == id || !visited.Add(cur.Id)) continue;
                    supList.Add(cur);
                    List<AbilityCodexEntry> next;
                    if (directSup.TryGetValue(cur.Id, out next))
                        for (int i = 0; i < next.Count; i++) queue.Enqueue(next[i]);
                }
                supClosure[id] = supList;

                visited.Clear();
                queue.Clear();
                foreach (AbilityCodexEntry s in directSub[id]) queue.Enqueue(s);
                var subList = new List<AbilityCodexEntry>();
                while (queue.Count > 0)
                {
                    AbilityCodexEntry cur = queue.Dequeue();
                    if (cur == null || cur.Id == id || !visited.Add(cur.Id)) continue;
                    subList.Add(cur);
                    List<AbilityCodexEntry> next;
                    if (directSub.TryGetValue(cur.Id, out next))
                        for (int i = 0; i < next.Count; i++) queue.Enqueue(next[i]);
                }
                subClosure[id] = subList;
            }

            _roots = roots;
            _directSuperiors = directSup;
            _directSubordinates = directSub;
            _superiors = supClosure;
            _subordinates = subClosure;
            _byId = byId;
        }
    }
}
