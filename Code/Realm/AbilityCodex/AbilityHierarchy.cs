using System;
using System.Collections.Generic;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 超能统辖关系（纯逻辑、无 UnityEngine 依赖，可单测）。
    /// 口径（自进化）：每条超能永久独立，同 ChainId 的条目只是同源并列，不再互为上下位；
    /// 唯一保留的关系是「主超能统辖本系本分支全部超能」：
    ///   1) 每系每个分支可有一条「主超能」根：ChainId 形如 &lt;branch&gt;_lord_01（如 fire_lord_01 火主、water_lord_01 水主），
    ///      本系本分支其余全部超能（含该支九律 9 条、各同源组）都归它统辖；主超能自身无上级。
    ///   2) 普通超能的上级只有本分支主超能（若存在；该分支暂无主超能时无上级）；普通超能不统辖任何条目。
    /// 关系恒为无环、无自反；不跨分支挂根。
    /// 新增其他系/分支主超能时只需在数据里加一行 ChainId=&lt;branch&gt;_lord_01、Quality=主宰、Series=该系，
    /// 本类自动把它识别为该系该分支 root，无需改代码。
    /// </summary>
    public static class AbilityHierarchy
    {
        /// <summary>主超能同源标签命名约定：ChainId 以 _lord_01 结尾（fire_lord_01 / water_lord_01 / ...）。</summary>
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

        /// <summary>是否主超能（命名约定 ..._lord_01）。</summary>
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

        /// <summary>某系某分支的主超能根（没有或该分支暂无主超能则 null；火系=火主、水系=水主）。</summary>
        public static AbilityCodexEntry RootOf(AbilitySeries pSeries, string pBranchId)
        {
            EnsureBuilt();
            AbilityCodexEntry root;
            return _roots.TryGetValue(new AbilityBranchKey(pSeries, pBranchId), out root) ? root : null;
        }

        /// <summary>上级（统辖本条目的主超能）：普通超能 = 本分支主超能；主超能为空。</summary>
        public static IReadOnlyList<AbilityCodexEntry> DirectSuperiors(string pId)
        {
            EnsureBuilt();
            return Lookup(_directSuperiors, pId);
        }

        /// <summary>传递上级（与 <see cref="DirectSuperiors"/> 同集合：统辖链只有一层，不含自身）。</summary>
        public static IReadOnlyList<AbilityCodexEntry> Superiors(string pId)
        {
            EnsureBuilt();
            return Lookup(_superiors, pId);
        }

        /// <summary>直接统辖（主超能 = 本系本分支其余全部超能；普通超能为空）。</summary>
        public static IReadOnlyList<AbilityCodexEntry> DirectSubordinates(string pId)
        {
            EnsureBuilt();
            return Lookup(_directSubordinates, pId);
        }

        /// <summary>传递统辖（与 <see cref="DirectSubordinates"/> 同集合；火主 = 其余 135 条火系超能，水主 = 其余 15 条水系超能）。</summary>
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

        /// <summary>统辖判定（pSuperiorId 是否统辖 pSubordinateId；不含自身）。</summary>
        public static bool IsSubordinate(string pSuperiorId, string pSubordinateId)
        {
            return IsSuperior(pSuperiorId, pSubordinateId);
        }

        /// <summary>图鉴/详情展示行：主超能显示「统辖：N 条本系超能」，普通超能显示「所属：主超能名」（无主超能显示「无」）。</summary>
        public static string SummaryLine(AbilityCodexEntry pEntry)
        {
            if (pEntry == null) return string.Empty;
            return SummaryLine(pEntry.Id);
        }

        public static string SummaryLine(string pId)
        {
            if (string.IsNullOrEmpty(pId)) return string.Empty;
            bool en = Code.UI.UILocalization.IsEnglishUI;
            var sup = DirectSuperiors(pId);
            if (sup.Count > 0)
            {
                var sb = new System.Text.StringBuilder();
                for (int i = 0; i < sup.Count; i++)
                {
                    if (i > 0) sb.Append(en ? ", " : "、");
                    sb.Append(en && !string.IsNullOrEmpty(sup[i].NameEn) ? sup[i].NameEn : sup[i].Name);
                }
                return en ? "Under: " + sb : "所属：" + sb;
            }
            var sub = DirectSubordinates(pId);
            if (sub.Count > 0)
                return en ? "Commands: " + sub.Count + " branch abilities" : "统辖：" + sub.Count + " 条本系超能";
            return en ? "Under: none" : "所属：无";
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
            var supClosure = new Dictionary<string, List<AbilityCodexEntry>>(StringComparer.Ordinal);
            var subClosure = new Dictionary<string, List<AbilityCodexEntry>>(StringComparer.Ordinal);
            var roots = new Dictionary<AbilityBranchKey, AbilityCodexEntry>();

            IReadOnlyList<AbilityCodexEntry> all = AbilityCodexDb.All;
            for (int i = 0; i < all.Count; i++)
            {
                AbilityCodexEntry e = all[i];
                if (e == null || string.IsNullOrEmpty(e.Id) || byId.ContainsKey(e.Id)) continue;
                byId[e.Id] = e;
                directSup[e.Id] = new List<AbilityCodexEntry>(1);
                directSub[e.Id] = new List<AbilityCodexEntry>();
                supClosure[e.Id] = new List<AbilityCodexEntry>(1);
                subClosure[e.Id] = new List<AbilityCodexEntry>();
                var key = new AbilityBranchKey(e.Series, AbilityCodexBranches.BranchIdOf(e));
                if (IsLordEntry(e) && !roots.ContainsKey(key)) roots[key] = e;
            }

            // 统辖关系只有一层：普通超能归本分支主超能统辖（同 ChainId 的同源条目彼此并列，不互挂）。
            foreach (AbilityCodexEntry e in byId.Values)
            {
                if (IsLordEntry(e)) continue;
                AbilityCodexEntry root;
                var key = new AbilityBranchKey(e.Series, AbilityCodexBranches.BranchIdOf(e));
                if (!roots.TryGetValue(key, out root) || root == null || ReferenceEquals(root, e)) continue;
                if (!directSup[e.Id].Contains(root)) directSup[e.Id].Add(root);
                if (!subClosure[e.Id].Contains(root)) supClosure[e.Id].Add(root);
                if (!directSub[root.Id].Contains(e)) directSub[root.Id].Add(e);
                if (!subClosure[root.Id].Contains(e)) subClosure[root.Id].Add(e);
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