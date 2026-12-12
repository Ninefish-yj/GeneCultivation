
using System.Collections.Generic;
using Code.Core;

namespace Code.Realm.AbilityCodex
{
    public static partial class AbilityCodexDb
    {
        // 《火本源论篇章》火之九律 9 条为当前全部在册超能；其余系待成篇，0 表示清空态。
        // 数量不符只打 Verbose 日志，不阻碍运行。
        private const int _expectedEntryCount = 9;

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
            if (_all.Count == _expectedEntryCount && _byId.Count == _expectedEntryCount) return;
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
