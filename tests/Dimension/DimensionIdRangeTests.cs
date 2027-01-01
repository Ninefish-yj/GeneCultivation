#if UNIT_TESTS
using System;
using Code.Dimension;
using Xunit;

namespace GeneCultivation.Tests
{
    public class DimensionIdRangeTests
    {
        [Fact]
        public void TwoFragmentsKeepFamilyReferencesAndReserveHistoricalNumbers()
        {
            var first = new DimensionIdRange(100, 7);
            Assert.Equal(100, first.Map(1));
            Assert.Equal(100, first.Map(1));
            Assert.Equal(106, first.Next);
            Assert.Equal(108, first.Map(9));
            var second = new DimensionIdRange(first.Next, 10);
            Assert.Equal(109, second.Map(1));
            Assert.Equal(-1, second.Map(-1));
            Assert.Equal(0, second.Map(0));
            Assert.Equal(118, second.Next);
        }

        [Fact]
        public void ReferencesCannotWrapIntoExistingIds()
        {
            Assert.Throws<OverflowException>(() => new DimensionIdRange(long.MaxValue, 2));
            Assert.Throws<OverflowException>(() => new DimensionIdRange(1, 2).Map(long.MaxValue));
        }
    }
}
#endif
