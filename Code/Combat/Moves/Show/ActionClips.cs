using System.Collections.Generic;

namespace Code.Combat.Moves
{
    /// <summary>
    /// 技巧 → 动作演出单（<see cref="ActionClip"/>）的登记表。
    /// 目前只登记样板「压薪」（tq_yaxin），其余技巧不登记 = 只走姿态轨，行为不变。
    /// 起用的前提是同名姿态轨存在（PostureTracks）；状态类/领域/增益等没有实体动作的招式不要登记。
    /// </summary>
    public static class ActionClips
    {
        private static readonly Dictionary<string, ActionClip> Table = Build();

        private static Dictionary<string, ActionClip> Build()
        {
            Dictionary<string, ActionClip> d = new Dictionary<string, ActionClip>(32);

            // 压薪（tq_yaxin）：后引蓄势 0.12s → 前压落掌 0.30s → 定帧 0.45s → 回弹 0.62s → 复位 0.90s。
            // 残影取「出发 / 中途 / 临近命中」三个点，越后越淡越小；命中 0.30s 顿 0.06s + 局部压暗一次。
            d["tq_yaxin"] = new ActionClip(
                "tq_yaxin", 0.90f, 0.30f, 0.06f,
                true, 0.20f, 0.08f, 0.22f, 0xFF7A18,
                new[]
                {
                    new ActionGhost(0.12f, 0.00f, 0.02f, 0.30f, 0.98f, 0.55f),
                    new ActionGhost(0.20f, 0.00f, 0.02f, 0.26f, 0.95f, 0.46f),
                    new ActionGhost(0.27f, 0.00f, 0.02f, 0.22f, 0.92f, 0.40f),
                });

            return d;
        }

        /// <summary>已登记演出单的技巧数。</summary>
        public static int Count { get { return Table.Count; } }

        public static bool TryGet(string pTechniqueId, out ActionClip pClip)
        {
            if (!string.IsNullOrEmpty(pTechniqueId)) return Table.TryGetValue(pTechniqueId, out pClip);
            pClip = null;
            return false;
        }
    }
}