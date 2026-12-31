
using System.Collections.Generic;
using Code.Core;

namespace Code.Realm.AbilityCodex
{
    public static partial class AbilityCodexDb
    {
        // 自进化口径：每条超能永久独立，品质是条目自带属性（显式落在条目上），同 ChainId 仅是同源分组标签。
        // 《火本源论篇章》136 条：九律 9 条（独立单链、品质皆为九律）+ 50 组同源超能 126 条（品质 F~SSS 递减金字塔）
        // + 主超能 1 条（火主 fire_lord_01，统辖全火系，觉醒品质随机 F..SSS/九律/主宰）。
        // 《水之本源论篇章》水之九律 9 条（water_law_01..09，九律彼此并列独立、各为独立单条目链、品质皆为九律）
        // + 水主 1 条（water_lord_01，统辖全水系，品质主宰）+ 同源超能 135 条：泉脉 6 条（water_spring，各自品质 A 级）
        //   + 120 条铺量（sprite_153..272，49 组，与火系 126 条同构 F~SSS 金字塔）
        //   + 驭水链 9 条（sprite_273..281，water_drive，SSS 九阶长链，由 verification/ability/water_spec 生成并入）。
        // 共 435 条（火 145 + 水 145 + 雷 145：雷系 282..426 补满 136 基座 + 9 驭雷链，火系 427..435 补 9 驭火链）。数量不符只打 Verbose 日志，不阻碍运行。
        private const int _expectedEntryCount = 435;

        private static readonly List<AbilityCodexEntry> _all = new List<AbilityCodexEntry>(440);
        private static readonly Dictionary<string, AbilityCodexEntry> _byId =
            new Dictionary<string, AbilityCodexEntry>(440);
        private static readonly Dictionary<AbilitySeries, List<AbilityCodexEntry>> _bySeries =
            new Dictionary<AbilitySeries, List<AbilityCodexEntry>>(12);
        private static readonly Dictionary<string, List<AbilityCodexEntry>> _byChain =
            new Dictionary<string, List<AbilityCodexEntry>>(16);

        static AbilityCodexDb()
        {
            Add(Element);
            Add(ElementF); Add(ElementE); Add(ElementD); Add(ElementCB); Add(ElementASSS);
            Add(ElementWater);
            Add(ElementWaterSample);
            // <<WATER_EXTRA_ADD_START>>
            Add(ElementWaterF); Add(ElementWaterE); Add(ElementWaterD); Add(ElementWaterCB); Add(ElementWaterASSS);
            // <<WATER_EXTRA_ADD_END>>
            Add(ElementThunder);
            // <<THUNDER_FIRE_ADD_START>>
            Add(ElementThunderLaws);
            Add(ElementThunderF);
            Add(ElementThunderE);
            Add(ElementThunderD);
            Add(ElementThunderCB);
            Add(ElementThunderASSS1);
            Add(ElementThunderASSS2);
            Add(ElementThunderDrive);
            Add(ElementFireDrive);
            // <<THUNDER_FIRE_ADD_END>>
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

        /// <summary>同源分组（ChainId）维度：仅作同源归类/展示标签，不参与进化/品质/上限推导。老条目空值归入 legacy_&lt;Series&gt;。</summary>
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
