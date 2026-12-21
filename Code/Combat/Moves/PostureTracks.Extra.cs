using System;
using System.Collections.Generic;
using static Code.Combat.Moves.PostureTrack;

namespace Code.Combat.Moves
{
    /// <summary>
    /// 九律 47 条之外的技巧姿态轨（独立表，不污染 PostureTracks 47 条计数）：
    /// 目前承载炎龙降等扩展技巧的出招动作，时间轴与各自 PxTech 演出节拍对齐。
    /// </summary>
    public static partial class PostureTracks
    {
        private static readonly Dictionary<string, PostureTrack> ExtraTable = BuildExtra();

        public static int ExtraCount { get { return ExtraTable.Count; } }

        public static bool TryGetExtra(string pId, out PostureTrack pTrack)
        {
            if (string.IsNullOrEmpty(pId)) { pTrack = null; return false; }
            return ExtraTable.TryGetValue(pId, out pTrack);
        }

        private static Dictionary<string, PostureTrack> BuildExtra()
        {
            Dictionary<string, PostureTrack> d = new Dictionary<string, PostureTrack>(8, StringComparer.Ordinal);

            // 炎龙降·龙口（1.95s）：沉腰后坐蓄势(0.24) → 一步前倾猛劈甩出(0.34 发力帧，火龙同一帧从刀弧前端窜出)
            // → 劈势定格(0.42) → 余势前探(0.66) → 命中帧微沉(0.80) → 收势回稳(1.25→1.60)。
            d["tq_yanlongjiang_longkou"] = new PostureTrack("tq_yanlongjiang_longkou", 1.95f,
                Rest(0f, PostureEase.Linear),
                K(0.10f, -8f, 1.08f, 0.90f, -0.06f, 0f, PostureEase.OutQuad),
                K(0.24f, -15f, 1.16f, 0.82f, -0.15f, 0f, PostureEase.InOut),
                K(0.30f, -12f, 1.17f, 0.80f, -0.11f, 0f, PostureEase.InQuad),
                K(0.34f, 26f, 0.82f, 1.22f, 0.44f, 0.03f, PostureEase.InQuad),
                K(0.42f, 21f, 0.88f, 1.14f, 0.36f, 0f, PostureEase.Linear),
                K(0.66f, 17f, 0.91f, 1.10f, 0.28f, 0f, PostureEase.InOut),
                K(0.80f, 15f, 0.93f, 1.07f, 0.24f, 0f, PostureEase.Linear),
                K(1.25f, 6f, 0.98f, 1.02f, 0.10f, 0f, PostureEase.InOut),
                K(1.60f, -1f, 1.01f, 1.00f, -0.01f, 0f, PostureEase.OutBack),
                Rest(1.95f, PostureEase.InOut));
            return d;
        }
    }
}
