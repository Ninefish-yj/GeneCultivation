#if UNIT_TESTS
using System.Collections.Generic;
using Code.Data;
using Code.Dimension;
using Xunit;

namespace GeneCultivation.Tests
{
    public class DimensionResidentIndexTests
    {
        [Fact]
        public void ReadOnlyPopulationScanDoesNotExpandUnrelatedSaveRecords()
        {
            var actor = new Actor();
            CultivationData.SetInDimensionSpace(actor, false);
            Assert.Null(actor.data.custom_data_bool);
            Assert.Null(actor.data.custom_data_float);
            CultivationData.SetInDimensionSpace(actor, true);
            Assert.True(CultivationData.IsInDimensionSpace(actor));
            CultivationData.SetInDimensionSpace(actor, false);
            Assert.False(CultivationData.IsInDimensionSpace(actor));
        }

        [Fact]
        public void KeepsFirstMatchAndRefreshesAfterReleaseSuccessionAndWorldChange()
        {
            var a = new UnitDimensionSpace { OwnerId = 1, Residents = { 3 } };
            var b = new UnitDimensionSpace { OwnerId = 2, Residents = { 3, 4 } };
            var spaces = new Dictionary<long, UnitDimensionSpace> { { 1, a }, { 2, b } };
            var index = new DimensionResidentIndex();
            Assert.Same(a, index.Host(spaces, 3));
            Assert.Null(index.Host(spaces, 5));
            a.Residents.Remove(3);
            index.Invalidate();
            Assert.Same(b, index.Host(spaces, 3));
            DimensionSpaceMigration.TransferOwnership(spaces, b, 3);
            index.Invalidate();
            Assert.Null(index.Host(spaces, 3));
            Assert.Same(b, index.Host(spaces, 4));
            spaces.Clear();
            index.Invalidate();
            Assert.Null(index.Host(spaces, 4));
        }
    }
}
#endif
