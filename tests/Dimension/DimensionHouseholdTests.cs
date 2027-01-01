#if UNIT_TESTS
using System.Collections.Generic;
using Xunit;

namespace Code.Dimension
{
    public class DimensionHouseholdTests
    {
        private static ActorData Adult(long id) => new ActorData
        {
            id = id, asset_id = "human", cityID = 3, civ_kingdom_id = 7, age_overgrowth = 20,
            homeBuildingID = 31, nutrition = 100, health = 60
        };

        [Fact]
        public void CoupleReusesFamilyAndWaitsForLocalCooldownEvenAfterReload()
        {
            var a = Adult(1);
            var b = Adult(2);
            var household = new DimensionHouseholds();
            var child = new ActorData { id = 3, created_time = 60 };
            Assert.True(DimensionHouseholds.Compatible(a, b));
            household.RecordBirth(a, b, child, 8, 31, 50);
            Assert.True(DimensionHouseholds.Compatible(a, b));
            Assert.False(DimensionHouseholds.Compatible(a, Adult(4)));
            var loaded = new DimensionHouseholds();
            loaded.Observe(child);
            loaded.Observe(new ActorData { parent_id_1 = a.id, created_time = 30 });
            Assert.False(loaded.Ready(a, 70, 90, 4, 3, 50));
            Assert.False(loaded.Ready(b, 70, 90, 4, 3, 50));
            Assert.True(loaded.Ready(a, 75, 90, 4, 3, 50));
            var second = new ActorData { id = 4, created_time = 75 };
            loaded.RecordBirth(a, b, second, 8, 32, 50);
            Assert.Equal(2, a.births);
            Assert.Equal(2, b.births);
            Assert.Equal(8, second.family);
            Assert.Equal(32, second.homeBuildingID);
            Assert.Equal(a.cityID, second.cityID);
            Assert.Equal(a.civ_kingdom_id, second.civ_kingdom_id);
            Assert.False(loaded.Ready(a, 100, 90, 4, 3, 50));
            a.nutrition = 100;
            Assert.False(loaded.Ready(a, 100, 90, 2, 3, 50));
        }

        [Fact]
        public void AdultOffspringCanStartNewFamilyWithoutLosingParentage()
        {
            var household = new DimensionHouseholds();
            var mother = Adult(1);
            var a = new ActorData { id = 3, nutrition = 100, asset_id = "human" };
            var b = new ActorData { id = 6, nutrition = 100, asset_id = "human" };
            household.RecordBirth(mother, Adult(2), a, 10, 31, 50);
            household.RecordBirth(Adult(4), Adult(5), b, 12, 32, 50);
            Assert.False(household.Ready(a, 17 * 60, 90, 5, 3, 50));
            Assert.True(household.Ready(a, 18 * 60, 90, 5, 3, 50));
            Assert.True(household.Ready(a, 18 * 60, 300, 5, 3, 50));
            Assert.True(DimensionHouseholds.Compatible(a, b));
            var baby = new ActorData { id = 7, created_time = 18 * 60 };
            household.RecordBirth(a, b, baby, 13, 33, 50);
            Assert.Equal(10, a.ancestor_family);
            Assert.Equal(12, b.ancestor_family);
            Assert.Equal(13, baby.ancestor_family);
            Assert.Equal(2, baby.generation);
            Assert.Equal(mother.id, a.parent_id_1);
            Assert.Equal(a.id, baby.parent_id_1);
            Assert.Equal(b.id, baby.parent_id_2);
        }

        [Fact]
        public void RejectsSharedParentSameFamilyDifferentCityOrSubspeciesAndInfertility()
        {
            var a = Adult(2);
            var b = Adult(3);
            a.parent_id_1 = b.parent_id_2 = 9;
            Assert.False(DimensionHouseholds.Compatible(a, b));
            b.parent_id_2 = 10;
            a.family = b.family = 5;
            Assert.False(DimensionHouseholds.Compatible(a, b));
            b.family = 6;
            b.cityID++;
            Assert.False(DimensionHouseholds.Compatible(a, b));
            b.cityID--;
            b.subspecies = 1;
            Assert.False(DimensionHouseholds.Compatible(a, b));
            a.subspecies = 1;
            Assert.True(DimensionHouseholds.Compatible(a, b));
            a.saved_traits = new List<string> { "infertile" };
            Assert.False(new DimensionHouseholds().Ready(a, 100, 80, 5, 3, 50));
        }

        [Fact]
        public void FullHomesCreateDemandUntilACompletedHouseHasSpace()
        {
            var beds = new Dictionary<long, int> { [31] = 0, [32] = -1 };
            Assert.Equal(-1, DimensionHouseholds.Bed(beds, 31, 32));
            beds[39] = 3;
            Assert.Equal(39, DimensionHouseholds.Bed(beds, 31, 32));
            beds[32] = 1;
            Assert.Equal(32, DimensionHouseholds.Bed(beds, 31, 32));
        }

        [Fact]
        public void ForagingUsesOnlyReachableLocalVegetationAndUpdatesEcology()
        {
            var map = new SavedMap();
            var grid = new DimensionLiveGrid(new DimensionRleTerrainMap
            {
                ZonesX = 1, ZonesY = 1, TileIds = map.tileMap, TileArray = map.tileArray, TileAmounts = map.tileAmounts
            }, s => s == "soil_low" || s == "soil_high");
            var town = new DimensionTown(grid, 4);
            town.Register(0, 0, 3);
            town.Register(1, 0, 4);
            for (int y = 0; y < 4; y++)
                for (int x = 0; x < 4; x++) grid.Set(x, y, x == 1 ? "deep_ocean" : "soil_low");
            var ecology = new DimensionEcology(grid, 0, (_, _) => { });
            var occupied = new HashSet<int> { 2 };
            var gather = new DimensionGathering(grid, town, ecology, i => i == 3);
            var a = Adult(1);
            a.x = 3;
            a.y = 1;
            a.nutrition = 0;
            ecology.Set(0, 0, DimensionEcology.Grass);
            ecology.Set(2, 0, DimensionEcology.Grass);
            ecology.Set(3, 0, DimensionEcology.Grass);
            Assert.False(gather.Gather(a, 5, 30, 100, occupied));
            ecology.Set(2, 2, DimensionEcology.HighGrass);
            Assert.True(gather.Gather(a, 2, 30, 100, occupied));
            Assert.Equal("soil_high", grid.Get(2, 2));
            Assert.Equal(30, a.nutrition);
            Assert.Equal(1, a.food_consumed);
            Assert.False(gather.Gather(a, 5, 30, 100, occupied));
        }
    }
}
#endif
