#if UNIT_TESTS
using Code.Disaster;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>
    /// 屏障存档纯逻辑（<see cref="BarrierSaveCore"/>）单测：完整度 / 衰减率归一化与快照组装。
    /// </summary>
    public class BarrierSaveCoreTests
    {
        [Theory]
        [InlineData(float.NaN, 100f)]
        [InlineData(-10f, 0f)]
        [InlineData(150f, 100f)]
        [InlineData(87.3f, 87.3f)]
        public void Integrity_IsClampedTo0_100(float input, float expect)
        {
            Assert.Equal(expect, BarrierSaveCore.ClampIntegrity(input), 3);
        }

        [Theory]
        [InlineData(float.NaN, 0f)]
        [InlineData(-2f, 0f)]
        [InlineData(3.14f, 3.14f)]
        public void DecayRate_NegativeOrNaN_NormalizedToZero(float input, float expect)
        {
            Assert.Equal(expect, BarrierSaveCore.ClampDecayRate(input), 3);
        }

        [Fact]
        public void Normalize_CombinesFields_AndPreservesBrokenFlag()
        {
            var s = BarrierSaveCore.Normalize(120f, -1f, true);
            Assert.Equal(100f, s.Integrity, 3);
            Assert.Equal(0f, s.DecayRate, 3);
            Assert.True(s.BrokenApplied);

            var fresh = BarrierSaveCore.Normalize(80f, 2.5f, false);
            Assert.Equal(80f, fresh.Integrity, 3);
            Assert.Equal(2.5f, fresh.DecayRate, 3);
            Assert.False(fresh.BrokenApplied);
        }
    }
}
#endif
