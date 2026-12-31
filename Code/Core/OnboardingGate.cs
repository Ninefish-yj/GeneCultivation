using System.Collections.Generic;

namespace Code.Core
{
    /// <summary>
    /// 首次触发一次性提示门纯规则（无 UnityEngine / Actor 依赖，可单测）。
    ///
    /// 用途：新手渐进引导——每个引导要点在本次会话内只提示一次，重复触发不再弹，避免堆字刷屏。
    /// 门状态为会话级静态内存（不写存档、不随新世界重置）；跨存档的"已看过"持久化另走存档层，
    /// 当前模组引导要点均为开局即见的短提示，会话级口径足够。
    /// </summary>
    public static class OnboardingGate
    {
        /// <summary>首次进入世界：一条开局概览提示。</summary>
        public const string KeyFirstWorld = "first_world";

        /// <summary>首次打开超能图鉴页。</summary>
        public const string KeyFirstCodex = "first_codex";

        private static readonly HashSet<string> _shown = new HashSet<string>();

        /// <summary>该要点是否还没提示过。</summary>
        public static bool ShouldShow(string pKey)
        {
            return !string.IsNullOrEmpty(pKey) && !_shown.Contains(pKey);
        }

        /// <summary>登记该要点已提示过。</summary>
        public static void MarkShown(string pKey)
        {
            if (!string.IsNullOrEmpty(pKey)) _shown.Add(pKey);
        }

        /// <summary>若未提示过则登记并返回 true（一次性取走引导位）。</summary>
        public static bool Take(string pKey)
        {
            if (!ShouldShow(pKey)) return false;
            _shown.Add(pKey);
            return true;
        }

        /// <summary>当前已提示要点快照（测试 / 诊断用）。</summary>
        public static IReadOnlyList<string> ShownSnapshot()
        {
            var list = new List<string>(_shown.Count);
            list.AddRange(_shown);
            return list;
        }

        /// <summary>清空引导状态（单测专用；正式流程不调用）。</summary>
        public static void ResetForTests()
        {
            _shown.Clear();
        }
    }
}
