#if UNIT_TESTS
using Code.Core;
using Xunit;

namespace GeneCultivation.Tests.Core
{
    /// <summary>反馈节流：新消息立即放行；相同消息在时间窗内节流，出窗后再次放行。</summary>
    public class FeedbackThrottleTests
    {
        [Fact]
        public void NewMessage_AlwaysShowsImmediately()
        {
            var t = new FeedbackThrottle(0.5f);
            Assert.True(t.ShouldShow("冷却中", 0f));
            // 紧跟一条不同原因：不等节流窗，立即可见。
            Assert.True(t.ShouldShow("怒气不足，无法施放", 0.1f));
        }

        [Fact]
        public void SameMessage_ThrottledWithinGap()
        {
            var t = new FeedbackThrottle(0.5f);
            Assert.True(t.ShouldShow("冷却中", 0f));
            Assert.False(t.ShouldShow("冷却中", 0.2f));
            Assert.False(t.ShouldShow("冷却中", 0.49f));
        }

        [Fact]
        public void SameMessage_ShowsAgainAfterGap()
        {
            var t = new FeedbackThrottle(0.5f);
            Assert.True(t.ShouldShow("冷却中", 0f));
            Assert.False(t.ShouldShow("冷却中", 0.3f));
            Assert.True(t.ShouldShow("冷却中", 0.5f));
        }

        [Fact]
        public void SwitchingMessage_ResetsGap_AndThenThrottlesAgain()
        {
            var t = new FeedbackThrottle(0.5f);
            Assert.True(t.ShouldShow("冷却中", 0f));
            Assert.True(t.ShouldShow("气血不足，无法支付代价", 0.1f));
            // 第二条消息也在窗内重复 → 节流。
            Assert.False(t.ShouldShow("气血不足，无法支付代价", 0.3f));
        }

        [Fact]
        public void Reset_ClearsHistory()
        {
            var t = new FeedbackThrottle(0.5f);
            Assert.True(t.ShouldShow("冷却中", 0f));
            t.Reset();
            Assert.True(t.ShouldShow("冷却中", 0.1f));
        }
    }
}
#endif
