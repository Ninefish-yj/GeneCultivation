#if UNIT_TESTS
using System;
using System.Collections.Generic;
using Code.Dimension;
using Xunit;

namespace GeneCultivation.Tests
{
    public class DimensionSimulationTests
    {
        private static DimensionLiveGrid Grid()
        {
            var map = new DimensionRleTerrainMap
            {
                ZonesX = 1, ZonesY = 1, TileIds = new List<string> { "soil_low" },
                TileArray = new int[64][], TileAmounts = new int[64][]
            };
            for (int y = 0; y < map.HeightTiles; y++)
            {
                map.TileArray[y] = new[] { 0 };
                map.TileAmounts[y] = new[] { map.WidthTiles };
            }
            return new DimensionLiveGrid(map, id => id == "soil_low" || id == "soil_high");
        }

        [Fact]
        public void FastForwardPauseSaveAndReloadMatchContinuousSimulation()
        {
            var edits = new List<(int, int)>();
            var expected = new List<(int, int)>();
            var ticks = new List<long>();
            var baseline = new List<long>();
            var live = new DimensionEcology(Grid(), 7, (x, y) => edits.Add((x, y)));
            var direct = new DimensionEcology(Grid(), 7, (x, y) => expected.Add((x, y)));
            live.Set(12, 12, DimensionEcology.Grass);
            direct.Set(12, 12, DimensionEcology.Grass);
            var clock = new DimensionStepClock(3.125);
            clock.Advance(7, false, live, ticks.Add);
            Assert.Equal(4.125, clock.Current);
            clock.Advance(0, false, live, ticks.Add);
            Assert.Equal(4, ticks.Count);
            clock.Advance(0.125, false, live, ticks.Add);
            Assert.Equal(5.125, clock.Current);
            clock.Advance(0, true, live, ticks.Add);
            Assert.Equal(10.25, clock.Current);
            clock.Advance(0, true, live, ticks.Add);
            new DimensionStepClock(clock.Current).Advance(0.5, false, live, ticks.Add);
            direct.Advance(3.125, 10.75, baseline.Add);
            Assert.Equal(baseline, ticks);
            Assert.Equal(expected, edits);
            Assert.Throws<ArgumentOutOfRangeException>(() => clock.Advance(-1, false, live, ticks.Add));
        }

        [Fact]
        public void GrazersAvoidWaterBuildingsAndOutOfBoundsCells()
        {
            var grid = Grid();
            var eco = new DimensionEcology(grid, 1, (_, _) => { });
            var forage = new DimensionForage(grid, eco, (x, y) => x == 1 && y == 1);
            eco.Set(1, 0, "deep_ocean");
            eco.Set(1, 1, DimensionEcology.Grass);
            eco.Set(2, 0, DimensionEcology.Grass);
            Assert.Null(forage.Find(-1, 0, 8));
            Assert.Null(forage.Find(0, 0, 5));
            Assert.Equal(64, forage.Find(0, 0, 6));
            Assert.Equal(2, forage.Find(2, 0, 0));
            Assert.Throws<InvalidOperationException>(() => forage.Eat(1, 1, 0, 100, 30, 30));
        }

        [Theory]
        [InlineData("soil_low:grass_low", "soil_low", 30)]
        [InlineData("soil_high:grass_high", "soil_high", 40)]
        public void GrazingConsumesOnceAndRegrowthPreservesElevation(string grass, string soil, int food)
        {
            var grid = Grid();
            var eco = new DimensionEcology(grid, 2, (_, _) => { });
            var forage = new DimensionForage(grid, eco, (_, _) => false);
            eco.Set(0, 0, grass);
            Assert.Equal(food, forage.Eat(0, 0, 0, 100, 30, 40));
            Assert.Equal(soil, grid.Get(0, 0));
            Assert.Null(forage.Find(0, 0, 16));
            Assert.Throws<InvalidOperationException>(() => forage.Eat(0, 0, 0, 100, 30, 40));
            eco.Set(1, 0, DimensionEcology.Grass);
            eco.Set(2, 0, "deep_ocean");
            eco.Set(1, 1, "deep_ocean");
            eco.Advance(0, 0.25, _ => { });
            Assert.Equal(grass, grid.Get(0, 0));
            Assert.Equal(100, forage.Eat(0, 0, 90, 100, 30, 40));
        }

        [Fact]
        public void HungerDamageRequiresEmptyNutritionAndEnabledLaw()
        {
            Assert.Equal(0, DimensionForage.Decay(1, 2, 100));
            Assert.Equal(99, DimensionForage.Decay(100, 1, 100));
            Assert.Equal(0, DimensionForage.StarvationLoss(0, false, 100, 0.05f));
            Assert.Equal(0, DimensionForage.StarvationLoss(1, true, 100, 0.05f));
            Assert.Equal(5, DimensionForage.StarvationLoss(0, true, 100, 0.05f));
            Assert.Equal(1, DimensionForage.StarvationLoss(0, true, 5, 0.05f));
        }
    }
}
#endif
