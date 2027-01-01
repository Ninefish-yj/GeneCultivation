#if UNIT_TESTS
using System;
using System.Collections.Generic;
using Code.Dimension;
using Xunit;

namespace GeneCultivation.Tests
{
    public class DimensionLiveGridTests
    {
        private static DimensionRleTerrainMap Map(int zonesX = 2)
        {
            var map = new DimensionRleTerrainMap
            {
                ZonesX = zonesX, ZonesY = 1,
                TileIds = new List<string> { "mountains", "soil_low", "shallow_waters" },
                TileArray = new int[64][], TileAmounts = new int[64][]
            };
            for (int y = 0; y < map.HeightTiles; y++)
            {
                map.TileArray[y] = new[] { 1 };
                map.TileAmounts[y] = new[] { map.WidthTiles };
            }
            return map;
        }

        private static bool CanLand(string id) => id == "soil_low" || id == "hills";

        [Fact]
        public void EditsRoundTripWithoutRenumberingOrSharingState()
        {
            var map = Map();
            var grid = new DimensionLiveGrid(map, CanLand);
            var other = new DimensionLiveGrid(map, CanLand);
            Assert.Equal((128, 64), (grid.Width, grid.Height));
            grid.Set(0, 63, "soil_low:grass_low");
            grid.Set(1, 63, "soil_low:grass_low");
            grid.Set(127, 63, "shallow_waters");
            Assert.True(grid.CanStand(0, 63));
            Assert.False(grid.CanStand(127, 63));
            Assert.Equal(new[] { 1 }, map.TileArray[63]);
            grid.WriteTo(map);
            grid.WriteTo(map);
            Assert.Equal(new[] { "mountains", "soil_low", "shallow_waters", "soil_low:grass_low" }, map.TileIds);
            Assert.Equal(new[] { 3, 1, 2 }, map.TileArray[63]);
            Assert.Equal(new[] { 2, 125, 1 }, map.TileAmounts[63]);
            Assert.Equal("soil_low", other.Get(0, 63));
            var restored = new DimensionLiveGrid(map, CanLand);
            Assert.Equal("soil_low:grass_low", restored.Get(0, 63));
            Assert.Equal("shallow_waters", restored.Get(127, 63));
            Assert.True(restored.CanStand(0, 63));
            Assert.False(restored.CanStand(127, 63));
        }

        [Fact]
        public void BlockedEdgeCannotWrapToAnotherRowOrCutAcrossADiagonal()
        {
            var grid = new DimensionLiveGrid(Map(), CanLand);
            grid.Set(126, 0, "mountains");
            grid.Set(127, 1, "shallow_waters");
            Assert.Equal(127, grid.NextCell(127, 18, 42, 53));
            grid.Set(127, 1, "hills");
            Assert.Equal(255, grid.NextCell(127, 18, 42, 53));
            grid.Set(127, 1, "mountains");
            grid.Set(126, 0, "soil_low");
            Assert.Equal(126, grid.NextCell(127, 18, 42, 53));
        }

        [Fact]
        public void PatrolIsRepeatableAfterLoadAndVisitsOnlyCardinalNeighbors()
        {
            var map = Map();
            var grid = new DimensionLiveGrid(map, CanLand);
            grid.WriteTo(map);
            var reloaded = new DimensionLiveGrid(map, CanLand);
            var directions = new HashSet<int>();
            const int start = 3 * 128 + 5;
            for (long tick = 0; tick < 128; tick++)
            {
                int destination = grid.NextCell(start, long.MaxValue, tick, -53);
                directions.Add(destination - start);
                reloaded.NextCell(0, 27, tick, -53);
                Assert.Equal(destination, reloaded.NextCell(start, long.MaxValue, tick, -53));
            }
            Assert.True(directions.SetEquals(new[] { -1, 1, -128, 128 }));
        }

        [Fact]
        public void InvalidPositionsAndMalformedTerrainDoNotMutateTheGrid()
        {
            var map = Map();
            var grid = new DimensionLiveGrid(map, CanLand);
            Assert.False(grid.CanStand(128, 0));
            Assert.False(grid.CanStand(0, -1));
            Assert.Throws<ArgumentOutOfRangeException>(() => grid.Get(0, 64));
            Assert.Throws<ArgumentOutOfRangeException>(() => grid.Set(-1, 0, "hills"));
            Assert.Throws<ArgumentOutOfRangeException>(() => grid.NextCell(-1, 18, 1, 0));
            Assert.Throws<ArgumentOutOfRangeException>(() => grid.NextCell(128 * 64, 18, 1, 0));
            Assert.Throws<ArgumentException>(() => grid.Set(0, 0, ":grass_low"));
            Assert.Throws<InvalidOperationException>(() => grid.WriteTo(Map(1)));
            map.TileAmounts[0][0] = 129;
            Assert.Throws<InvalidOperationException>(() => new DimensionLiveGrid(map, CanLand));
            Assert.Equal("soil_low", grid.Get(0, 0));
        }

        [Fact]
        public void StandabilityIndexTracksEditsAcrossWordBoundaries()
        {
            var grid = new DimensionLiveGrid(Map(), CanLand);
            Assert.True(grid.CanStand(63, 0));
            Assert.True(grid.CanStand(64, 0));
            grid.Set(63, 0, "mountains");
            grid.Set(64, 0, "soil_low:wall_order");
            Assert.False(grid.CanStand(63, 0));
            Assert.False(grid.CanStand(64, 0));
            grid.Set(63, 0, "hills");
            grid.Set(64, 0, "soil_low:grass_low");
            Assert.True(grid.CanStand(63, 0));
            Assert.True(grid.CanStand(64, 0));
        }
    }
}
#endif
