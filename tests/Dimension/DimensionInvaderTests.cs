#if UNIT_TESTS
using System;
using Xunit;

namespace Code.Dimension
{
    public sealed class DimensionInvaderTests
    {
        private readonly DimensionSpaceRegion _region = new DimensionSpaceRegion
            { AnchorX = 5, AnchorY = 2, GateX = 1, GateY = 2 };
        private readonly ActorData _unit = new ActorData
        {
            id = 7, x = 3, y = 2, health = 19,
            custom_data_float = new CustomDataContainer<float> { ["ds_dimension_invader"] = 1f }
        };
        private readonly DimensionLiveGrid _grid;
        private DimensionOrders _orders = new DimensionOrders();

        public DimensionInvaderTests()
        {
            var map = new SavedMap();
            _grid = new DimensionLiveGrid(new DimensionRleTerrainMap
            {
                ZonesX = 1, ZonesY = 1, TileIds = map.tileMap, TileArray = map.tileArray, TileAmounts = map.tileAmounts
            }, id => id == "soil_low");
        }

        private DimensionInvaderRules.StepResult Step(bool intercepted = false) =>
            DimensionInvaderRules.Step(_unit, _region, _grid, _orders, _ => false, intercepted);

        [Fact]
        public void AdvanceToAnchorThenWithdrawEvenAfterReload()
        {
            Step();
            Step();
            Assert.Equal(_region.AnchorX, _unit.x);
            Step();
            Assert.Equal(4, _unit.x);
            _orders = new DimensionOrders();
            Step();
            Assert.Equal(3, _unit.x);
            Step();
            Step();
            Assert.Equal(_region.GateX, _unit.x);
            Assert.Equal(DimensionInvaderRules.StepResult.Withdrawn, Step());
            Assert.Equal(19, _unit.health);
        }

        [Fact]
        public void InterceptionEndsAdvanceAndDropsOldPath()
        {
            Step();
            Assert.Equal(4, _unit.x);
            var guard = new ActorData { health = 1, x = 5, y = 2 };
            Assert.True(DimensionInvaderRules.InReach(_unit, guard));
            guard.transportID = 12;
            Assert.False(DimensionInvaderRules.InReach(_unit, guard));
            Step(true);
            Assert.Equal(3, _unit.x);
            Assert.Equal(2, _orders.Remaining(7));
        }

        [Fact]
        public void SeveredRouteEndsExpeditionAndDropsSelection()
        {
            _orders.Selected = 7;
            _grid.Set(_region.GateX, _region.GateY, "deep_ocean");
            _grid.Set(_region.AnchorX, _region.AnchorY, "deep_ocean");
            Assert.Equal(DimensionInvaderRules.StepResult.Withdrawn, Step());
            Assert.Null(_orders.Selected);
            Assert.Equal(0, _orders.Remaining(7));
        }

        [Fact]
        public void UnmarkedAndNativeUnitsNeverJoinTemporaryExpedition()
        {
            Assert.False(DimensionInvaderRules.IsTemporary(new ActorData { id = 1 }));
            Assert.True(DimensionInvaderRules.IsTemporary(_unit));
            _unit.cityID = 2;
            Assert.False(DimensionInvaderRules.IsTemporary(_unit));
            _unit.cityID = -1;
            _unit.family = 3;
            Assert.False(DimensionInvaderRules.IsTemporary(_unit));
            _unit.family = -1;
            _unit.subspecies = 9;
            Assert.False(DimensionInvaderRules.IsTemporary(_unit));
            _unit.subspecies = -1;
            _unit.saved_items = new System.Collections.Generic.List<long> { 12 };
            Assert.Throws<InvalidOperationException>(() => Step());
        }
    }
}
#endif
