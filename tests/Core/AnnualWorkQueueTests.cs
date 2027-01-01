#if UNIT_TESTS
using Code.Core;
using Xunit;

namespace GeneCultivation.Tests
{
    public class AnnualWorkQueueTests
    {
        [Fact]
        public void ThousandsOfRepeatedIdsStayInOrderWithoutEvictingUnfinishedWork()
        {
            var queue = new AnnualWorkQueue();
            for (int i = 1; i <= 30000; i++) queue.Enqueue(i);
            for (int i = 30000; i >= 1; i--) queue.Enqueue(i, i % 2 == 0);
            for (int i = 1; i <= 30000; i++) queue.Enqueue(i);
            Assert.Equal(30000, queue.Count);
            Assert.Equal(60000, queue.MergedCount);
            for (int i = 1; i <= 30000; i++)
            {
                Assert.Equal((long)i, queue.Dequeue(out bool backfill));
                Assert.Equal(i % 2 == 0, backfill);
            }
            Assert.Equal(0, queue.Count);
        }

        [Fact]
        public void RequeueAndWorldChangeStartWithFreshFlags()
        {
            var queue = new AnnualWorkQueue();
            queue.Enqueue(91, true);
            Assert.Equal(91L, queue.Dequeue(out _));
            queue.Enqueue(91);
            Assert.Equal(91L, queue.Dequeue(out bool flag));
            Assert.False(flag);
            queue.Enqueue(92);
            queue.Enqueue(91, true);
            queue.Enqueue(91);
            Assert.Equal(1, queue.MergedCount);
            queue.Clear();
            Assert.Equal(0, queue.MergedCount);
            queue.Enqueue(91);
            Assert.Equal(91L, queue.Dequeue(out flag));
            Assert.False(flag);
            Assert.Equal(0, queue.Count);
        }

        [Fact]
        public void ALongJobCannotStarveOtherQueuesAcrossFrames()
        {
            var budget = new AnnualFrameBudget();
            for (int i = 0; i < 3 * AnnualFrameBudget.QueueCount; i++)
            {
                budget.Begin(2);
                Assert.True(budget.Next(0, out int queue, out float remaining));
                Assert.Equal(i % AnnualFrameBudget.QueueCount, queue);
                Assert.Equal(2f, remaining);
                Assert.False(budget.Next(3, out _, out _));
            }
        }

        [Fact]
        public void IdleQueuesDoNotConsumeExtraPassesOrResetTime()
        {
            var budget = new AnnualFrameBudget();
            budget.Begin(4);
            for (int i = 0; i < AnnualFrameBudget.QueueCount; i++)
            {
                Assert.True(budget.Next(i * 0.5, out int queue, out float remaining));
                Assert.Equal(i, queue);
                Assert.Equal(4f - i * 0.5f, remaining);
            }
            Assert.False(budget.Next(2, out _, out _));
        }
    }
}
#endif
