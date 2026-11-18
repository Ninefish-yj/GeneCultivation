// ============================================================
// 文件: AbilityCodexDb.cs
// 职责: 汇总十二系 396 条图鉴，提供按 Id / 系列查询与完整性校验。
// ============================================================

using System.Collections.Generic;
using Code.Core;

namespace Code.Realm.AbilityCodex
{
    public static partial class AbilityCodexDb
    {
        private static readonly List<AbilityCodexEntry> _all = new List<AbilityCodexEntry>(396);
        private static readonly Dictionary<string, AbilityCodexEntry> _byId =
            new Dictionary<string, AbilityCodexEntry>(396);
        private static readonly Dictionary<AbilitySeries, List<AbilityCodexEntry>> _bySeries =
            new Dictionary<AbilitySeries, List<AbilityCodexEntry>>(12);

        static AbilityCodexDb()
        {
            Add(Element); Add(Beast); Add(Body); Add(Perception);
            Add(Mind); Add(Space); Add(Time); Add(Life);
            Add(Death); Add(Fate); Add(Machine); Add(Concept);
            Validate();
        }

        private static void Add(AbilityCodexEntry[] pEntries)
        {
            if (pEntries == null) return;
            for (int i = 0; i < pEntries.Length; i++)
            {
                AbilityCodexEntry e = pEntries[i];
                if (e == null) continue;
                _all.Add(e);
                if (!_byId.ContainsKey(e.Id)) _byId[e.Id] = e;
                List<AbilityCodexEntry> list;
                if (!_bySeries.TryGetValue(e.Series, out list))
                {
                    list = new List<AbilityCodexEntry>(33);
                    _bySeries[e.Series] = list;
                }
                list.Add(e);
            }
        }

        private static void Validate()
        {
            if (_all.Count == 396 && _byId.Count == 396) return;
            DSDebug.Verbose("[AbilityCodex] 图鉴条目数量异常：all=" + _all.Count + " ids=" + _byId.Count);
        }

        public static IReadOnlyList<AbilityCodexEntry> All { get { return _all; } }
        public static int Count { get { return _all.Count; } }

        public static AbilityCodexEntry Get(string pId)
        {
            if (string.IsNullOrEmpty(pId)) return null;
            AbilityCodexEntry e;
            return _byId.TryGetValue(pId, out e) ? e : null;
        }

        public static IReadOnlyList<AbilityCodexEntry> BySeries(AbilitySeries pSeries)
        {
            List<AbilityCodexEntry> list;
            return _bySeries.TryGetValue(pSeries, out list) ? list : (IReadOnlyList<AbilityCodexEntry>)System.Array.Empty<AbilityCodexEntry>();
        }
    }
}
