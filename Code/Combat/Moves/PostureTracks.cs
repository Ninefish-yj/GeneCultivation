using System;
using System.Collections.Generic;

namespace Code.Combat.Moves
{
    /// <summary>
    /// 九律 47 条技巧的关键姿态轨道表：键 = 技巧 id（tq_*），时间轴按秒对齐各自 PxTech 的演出节拍
    /// （起手/发力/命中/收势）。数据按九律分片在 PostureTracks.&lt;律&gt;.cs，均为纯数据 + 纯数学，可在单测里直接校验。
    /// 九条六阶场域（引火·留温、薪火·续薪、焚风·焦风、熔骨·熔窟、燎原·原火、心火·心炉、焚天·天焚、
    /// 余烬不熄·不熄、涅槃·归位）的盘面特效由 PxTechDomain 承担，姿态轨只覆盖其余 47 条。
    /// </summary>
    public static partial class PostureTracks
    {
        private static readonly Dictionary<string, PostureTrack> Table = Build();

        public static int Count { get { return Table.Count; } }

        public static IEnumerable<KeyValuePair<string, PostureTrack>> All { get { return Table; } }

        public static bool TryGet(string pId, out PostureTrack pTrack)
        {
            if (string.IsNullOrEmpty(pId)) { pTrack = null; return false; }
            return Table.TryGetValue(pId, out pTrack);
        }

        public static PostureTrack Get(string pId)
        {
            PostureTrack t;
            return TryGet(pId, out t) ? t : null;
        }

        private static Dictionary<string, PostureTrack> Build()
        {
            Dictionary<string, PostureTrack> d = new Dictionary<string, PostureTrack>(64, StringComparer.Ordinal);
            AddYinhuo(d);    // 引火 8
            AddXinhuo(d);    // 薪火 6
            AddFenfeng(d);   // 焚风 7
            AddRonggu(d);    // 熔骨 5
            AddLiaoyuan(d);  // 燎原 5
            AddXinHuoXin(d); // 心火 5
            AddFentian(d);   // 焚天 4
            AddYujin(d);     // 余烬不熄 4
            AddNiepan(d);    // 涅槃 3
            return d;
        }

        private static void Put(Dictionary<string, PostureTrack> pTable, string pId, float pDuration, params PostureKey[] pKeys)
        {
            pTable[pId] = new PostureTrack(pId, pDuration, pKeys);
        }
    }
}