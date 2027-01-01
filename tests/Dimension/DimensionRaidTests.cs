#if UNIT_TESTS
using Code.Dimension;
using Newtonsoft.Json;
using Xunit;

namespace GeneCultivation.Tests
{
    public sealed class DimensionRaidTests
    {
        private static UnitDimensionSpace World(long owner) => new UnitDimensionSpace
        {
            OwnerId = owner, StageEnum = DimensionSpaceStage.Projection, Energy = 1000
        };

        [Fact]
        public void RaidTravelsWithSaveAndStopsOnPeaceOrSuccession()
        {
            var source = World(8);
            var target = World(9);
            var trip = target.Passages.Start(8, 1, 3, 45);
            trip.RaidTargetId = 9;
            var loaded = JsonConvert.DeserializeObject<UnitDimensionSpace>(JsonConvert.SerializeObject(target));
            var saved = Assert.Single(loaded.Passages.Active);
            Assert.True(saved.IsRaid);
            Assert.True(DimensionRaidRules.Valid(saved, source, loaded, true));
            Assert.False(DimensionRaidRules.Valid(saved, source, loaded, false));
            Assert.False(DimensionRaidRules.Ready(loaded, 900));
            Assert.Equal(DimensionSpaceVisualState.Threat, DimensionIconDb.ResolveVisualState(loaded));
            loaded.OwnerId = 10;
            Assert.False(DimensionRaidRules.Valid(saved, source, loaded, true));
            loaded.OwnerId = 9;
            source.OwnerId = 11;
            Assert.False(DimensionRaidRules.Valid(saved, source, loaded, true));
        }

        [Fact]
        public void ReservationsExcludeUnstableRuinsEarlyStagesAndPendingEvents()
        {
            var world = World(8);
            world.LastEventYear = 5;
            int ready = 5 + DimensionRealmRules.SpectacleMinGapYears;
            Assert.False(DimensionRaidRules.Ready(world, ready - 1));
            Assert.True(DimensionRaidRules.Ready(world, ready));
            world.PendingEventType = (int)DimensionPendingEvent.SpaceRift;
            Assert.False(DimensionRaidRules.Ready(world, ready));
            world.PendingEventType = 0;
            world.HeirlessYears = 1;
            Assert.False(DimensionRaidRules.Ready(world, ready));
            world.HeirlessYears = 0;
            world.Stable = false;
            Assert.False(DimensionRaidRules.Ready(world, ready));
            world.Stable = true;
            world.StageEnum = DimensionSpaceStage.Embryo;
            Assert.False(DimensionRaidRules.Ready(world, ready));
        }

        [Fact]
        public void DefenseStopsTransferAndEitherSideCanAttackWithoutCreatingEnergy()
        {
            var a = World(8);
            var b = World(9);
            Assert.Equal(0, DimensionRaidRules.Resolve(a, b, new[] { 12, 11 }));
            Assert.Equal(1000f, b.Energy);
            Assert.Equal(300, DimensionRaidRules.Resolve(a, b, new[] { 12 }));
            Assert.Equal(700f, b.Energy);
            Assert.Equal(1300f, a.Energy);
            Assert.Equal(390, DimensionRaidRules.Resolve(b, a, new[] { 12 }));
            Assert.Equal(2000f, a.Energy + b.Energy);
        }
    }
}
#endif
