using System;

namespace Code.Core
{
    /// <summary>
    /// 重复反馈节流纯规则（无 UnityEngine / Actor 依赖，可单测）。
    ///
    /// 背景：技能栏施放失败时，玩家可能连点同一槽位；旧实现按固定时间窗吞掉所有提示，
    /// 导致「换了一条新的失败原因」也被一起压住，玩家以为没反应。本规则区分两类消息：
    ///   · 与上一条不同的消息：立即放行（新原因必须立刻可见）；
    ///   · 与上一条相同的消息：在时间窗内节流，避免同一条原因刷屏。
    /// 时间戳由调用方传入（秒，单调递增），本类不碰 UnityEngine.Time，便于离线单测。
    /// </summary>
    public sealed class FeedbackThrottle
    {
        private readonly float _gapSeconds;
        private string _lastMessage;
        private float _lastTime = float.NegativeInfinity;

        public FeedbackThrottle(float pGapSeconds = 0.5f)
        {
            _gapSeconds = pGapSeconds < 0f ? 0f : pGapSeconds;
        }

        /// <summary>判断这条反馈此刻是否应展示；调用方据此决定是否弹出提示。</summary>
        public bool ShouldShow(string pMessage, float pNow)
        {
            bool same = string.Equals(pMessage, _lastMessage, StringComparison.Ordinal);
            if (!same)
            {
                _lastMessage = pMessage;
                _lastTime = pNow;
                return true;
            }
            if (float.IsNegativeInfinity(_lastTime) || pNow - _lastTime >= _gapSeconds)
            {
                _lastTime = pNow;
                return true;
            }
            return false;
        }

        /// <summary>重置到无历史状态（单测 / 新世界用）。</summary>
        public void Reset()
        {
            _lastMessage = null;
            _lastTime = float.NegativeInfinity;
        }
    }
}
