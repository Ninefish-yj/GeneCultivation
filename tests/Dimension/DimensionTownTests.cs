#if UNIT_TESTS
using System;
using Xunit;

namespace Code.Dimension
{
    public class DimensionTownTests
    {
        private static DimensionLiveGrid Grid()
        {
            var map = new SavedMap();
            return new DimensionLiveGrid(new DimensionRleTerrainMap
            {
                ZonesX = 1, ZonesY = 1, TileIds = map.tileMap, TileArray = map.tileArray, TileAmounts = map.tileAmounts
            }, id => id == "soil_low");
        }

        [Fact]
        public void CornerDistrictsClipAtWorldBoundaryAndSurviveReload()
        {
            var town = new DimensionTown(Grid(), 8);
            var restored = new DimensionTown(Grid(), 8);
            var otherWorld = new DimensionTown(Grid(), 8);
            foreach (var zone in town.District(0, 0))
            {
                town.Register(zone.x, zone.y, 1);
                restored.Register(zone.x, zone.y, 1);
            }
            Assert.Equal(1, restored.Owner(15, 15));
            Assert.Equal(-1, restored.Owner(16, 15));
            Assert.False(restored.CanFound(16, 15));
            Assert.True(restored.CanFound(24, 15));
            Assert.True(otherWorld.CanFound(0, 0));
            Assert.Throws<ArgumentException>(() => restored.Register(0, 0, 2));
            Assert.Throws<ArgumentOutOfRangeException>(() => restored.Register(8, 0, 2));
        }

        [Fact]
        public void HousingRequiresEntireFoundationInTerritoryWithAccessibleDoor()
        {
            var grid = Grid();
            var town = new DimensionTown(grid, 8);
            town.Register(0, 0, 3);
            town.Register(1, 0, 4);
            for (int y = 0; y < 8; y++) grid.Set(4, y, "deep_ocean");
            int? Find(int left, int right) => town.Site(1, 0, 3, left, right, 0, 2,
                i => i == 1 + 64, i => i == 2 + 2 * 64);
            Assert.Null(Find(2, 2));
            int home = Find(1, 1).Value;
            Assert.InRange(home % 64, 1, 2);
            Assert.InRange(home / 64, 3, 5);
            Assert.Null(town.Site(8, 0, 3, 1, 1, 0, 2, _ => false, _ => false));
        }

        [Fact]
        public void AddingConstructionRemovesFoodAndGrowthCandidatesImmediately()
        {
            var grid = Grid();
            var blocked = new System.Collections.Generic.HashSet<int>();
            var eco = new DimensionEcology(grid, 0, (_, _) => { }, blocked.Contains);
            eco.Set(0, 1, "soil_low");
            blocked.Add(0);
            blocked.Add(64);
            eco.Occupy(0, 0);
            eco.Occupy(0, 1);
            Assert.Equal(1, eco.GrasslandAt(0));
            eco.Advance(0, 60, _ => { });
            Assert.Equal("soil_low", grid.Get(0, 1));
        }
    }
}
#endif
