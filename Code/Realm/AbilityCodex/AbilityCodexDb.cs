
using System.Collections.Generic;
using Code.Core;

namespace Code.Realm.AbilityCodex
{
    public static partial class AbilityCodexDb
    {
        // 《火本源论篇章》136 条：九律 9 条（独立单链、品质皆为九律）+ 50 条传承链 126 条（品质 F~SSS 递减金字塔）
        // + 主超能 1 条（火主 fire_lord_01，全火系最高上位，觉醒品质随机 F..SSS/九律/主宰）。
        // 《水之本源论篇章》样板 9 条（水之九律 water_law_01..09，独立单链、品质皆为九律）；126 条传承链与 1 条水主待样板验收后再扩。
        // 共 145 条。数量不符只打 Verbose 日志，不阻碍运行。
        private const int _expectedEntryCount = 145;

        private static readonly List<AbilityCodexEntry> _all = new List<AbilityCodexEntry>(396);
        private static readonly Dictionary<string, AbilityCodexEntry> _byId =
            new Dictionary<string, AbilityCodexEntry>(396);
        private static readonly Dictionary<AbilitySeries, List<AbilityCodexEntry>> _bySeries =
            new Dictionary<AbilitySeries, List<AbilityCodexEntry>>(12);
        private static readonly Dictionary<string, List<AbilityCodexEntry>> _byChain =
            new Dictionary<string, List<AbilityCodexEntry>>(16);

        static AbilityCodexDb()
        {
            Add(Element);
            Add(ElementF); Add(ElementE); Add(ElementD); Add(ElementCB); Add(ElementASSS);
            Add(ElementWater);
            Add(Beast); Add(Body); Add(Perception);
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
                string chain = e.ChainKey;
                List<AbilityCodexEntry> clist;
                if (!_byChain.TryGetValue(chain, out clist))
                {
                    clist = new List<AbilityCodexEntry>(9);
                    _byChain[chain] = clist;
                }
                clist.Add(e);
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

        /// <summary>传承链（ChainId）维度：同链 Tier 连续，进化与潜力均沿链推导。老条目空值归入 legacy_&lt;Series&gt;。</summary>
        public static IReadOnlyList<AbilityCodexEntry> ByChain(string pChainId)
        {
            if (string.IsNullOrEmpty(pChainId)) return System.Array.Empty<AbilityCodexEntry>();
            List<AbilityCodexEntry> list;
            return _byChain.TryGetValue(pChainId, out list) ? list : (IReadOnlyList<AbilityCodexEntry>)System.Array.Empty<AbilityCodexEntry>();
        }

        public static IReadOnlyList<AbilityCodexEntry> BySeries(AbilitySeries pSeries)
        {
            List<AbilityCodexEntry> list;
            return _bySeries.TryGetValue(pSeries, out list) ? list : (IReadOnlyList<AbilityCodexEntry>)System.Array.Empty<AbilityCodexEntry>();
        }
    }
}
