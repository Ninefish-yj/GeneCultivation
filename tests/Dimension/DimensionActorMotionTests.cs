#if UNIT_TESTS
using Code.Dimension;
using Xunit;

namespace GeneCultivation.Tests
{
    public sealed class DimensionActorMotionTests
    {
        [Fact]
        public void MotionUsesWorldTickPhaseAndPausesWithoutDrift()
        {
            var motion = new DimensionActorMotion();
            const double origin = 123456789d;
            Assert.True(motion.Sample(3, 5, origin + 0.20, false));
            motion.Sample(4, 4, origin + 0.25, false);
            Assert.True(motion.Walking);
            Assert.Equal(1, motion.Direction);
            Assert.Equal(3f, motion.X);
            Assert.True(motion.Sample(4, 4, origin + 0.375, false));
            Assert.Equal(3.5f, motion.X);
            Assert.Equal(4.5f, motion.Y);
            Assert.False(motion.Sample(4, 4, origin + 0.375, false));
            Assert.Equal(3.5f, motion.X);
            motion.Sample(3, 4, origin + 0.50, false);
            Assert.Equal(4f, motion.X);
            Assert.Equal(4f, motion.Y);
            Assert.Equal(-1, motion.Direction);
            motion.Sample(3, 4, origin + 0.68, false);
            motion.Sample(3, 4, origin + 0.75, false);
            Assert.False(motion.Walking);
            Assert.Equal(3f, motion.X);
        }

        [Theory]
        [InlineData(4, 0.26, true)]  // 地图重新可见
        [InlineData(4, 0.19, false)] // 时间倒退
        [InlineData(4, 0.21, false)] // 同拍传送
        [InlineData(4, 0.63, false)] // 跳拍
        [InlineData(9, 0.26, false)] // 跨越多格
        public void DiscontinuityPlacesActorAtCurrentTile(int x, double time, bool resumed)
        {
            var motion = new DimensionActorMotion();
            motion.Sample(3, 5, 0.20, false);
            motion.Sample(x, 5, time, resumed);
            Assert.Equal((float)x, motion.X);
            Assert.Equal(5f, motion.Y);
            Assert.False(motion.Walking);
        }

        [Fact]
        public void NewMapDoesNotInheritPreviousWalk()
        {
            var motion = new DimensionActorMotion();
            motion.Sample(1, 2, 0.20, false);
            motion.Sample(2, 2, 0.35, false);
            Assert.True(motion.Walking);
            motion.Sample(2, 2, 0.35, true);
            Assert.Equal(2f, motion.X);
            Assert.False(motion.Walking);
            var otherMap = new DimensionActorMotion();
            Assert.True(otherMap.Sample(0, 0, 0.35, false));
            Assert.Equal(0f, otherMap.X);
            Assert.False(otherMap.Walking);
        }
    }
}
#endif
