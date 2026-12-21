#if UNIT_TESTS
using Code.UI;
using Xunit;

namespace GeneCultivation.Tests.Core
{
    /// <summary>
    /// 换超能历史栈（AbilitySwitchHistory）纯逻辑测试：
    /// 压栈去重、32 条上限丢最旧、空 id 不入栈、peek/back/canBack/clear 语义。
    /// </summary>
    public class AbilitySwitchHistoryTests
    {
        [Fact]
        public void NewStack_IsEmpty_AndCannotBack()
        {
            var h = new AbilitySwitchHistory();
            Assert.Equal(0, h.Count);
            Assert.False(h.CanBack);
            Assert.Null(h.Peek());
            Assert.Null(h.Back());
        }

        [Fact]
        public void Push_ThenPeek_ReturnsLastPushed()
        {
            var h = new AbilitySwitchHistory();
            Assert.True(h.Push("sprite_001"));
            Assert.True(h.Push("sprite_002"));
            Assert.True(h.CanBack);
            Assert.Equal(2, h.Count);
            Assert.Equal("sprite_002", h.Peek());
            Assert.Equal(2, h.Count);   // peek 不弹栈
        }

        [Fact]
        public void Push_EmptyId_IsIgnored()
        {
            var h = new AbilitySwitchHistory();
            Assert.False(h.Push(null));
            Assert.False(h.Push(""));
            Assert.Equal(0, h.Count);
            Assert.False(h.CanBack);
        }

        [Fact]
        public void Push_SameAsTop_IsIgnored()
        {
            var h = new AbilitySwitchHistory();
            h.Push("a");
            Assert.False(h.Push("a"));
            Assert.Equal(1, h.Count);
            // 非相邻重复照常入栈（a → b → a 是合法来回切换）
            h.Push("b");
            Assert.True(h.Push("a"));
            Assert.Equal(3, h.Count);
            Assert.Equal("a", h.Peek());
        }

        [Fact]
        public void Push_Over32_DropsOldest()
        {
            var h = new AbilitySwitchHistory();
            for (int i = 0; i < 40; i++) h.Push("id" + i);
            Assert.Equal(AbilitySwitchHistory.MaxDepth, h.Count);
            var snap = h.Snapshot();
            Assert.Equal("id8", snap[0]);              // 最旧的 id0..id7 被丢
            Assert.Equal("id39", snap[snap.Count - 1]);
        }

        [Fact]
        public void Back_PopsTop_LikeUndo()
        {
            var h = new AbilitySwitchHistory();
            h.Push("fire_old");
            h.Push("fire_mid");
            Assert.Equal("fire_mid", h.Back());
            Assert.Equal("fire_old", h.Peek());
            Assert.Equal("fire_old", h.Back());
            Assert.False(h.CanBack);
            Assert.Null(h.Back());
        }

        [Fact]
        public void Clear_EmptiesStack()
        {
            var h = new AbilitySwitchHistory();
            h.Push("a");
            h.Push("b");
            h.Clear();
            Assert.Equal(0, h.Count);
            Assert.False(h.CanBack);
        }
    }
}
#endif
