#if UNIT_TESTS
using System.Collections.Generic;
using System.Linq;
using Xunit;

namespace Code.Dimension
{
    public class DimensionCivilizationTests
    {
        private readonly SavedMap _map = new();
        private readonly List<ActorData> _visitors = new();
        private readonly HashSet<int> _occupied = new();
        private readonly DimensionLiveGrid _grid;
        private readonly DimensionEcology _eco;
        private DimensionCivilization _civ;
        private DimensionDiplomacy _diplomacy;
        private DimensionSettlement _workers;
        private long _tick;

        public DimensionCivilizationTests()
        {
            _grid = new DimensionLiveGrid(new DimensionRleTerrainMap
            {
                ZonesX = 1, ZonesY = 1, TileIds = _map.tileMap, TileArray = _map.tileArray, TileAmounts = _map.tileAmounts
            }, s => s == "soil_low");
            _eco = new DimensionEcology(_grid, 7, (_, _) => { }, _occupied.Contains);
            Reopen();
        }

        private void Reopen()
        {
            _workers = new DimensionSettlement(_map, _grid, _occupied.Contains);
            _workers.EnableGuardPursuit();
            _diplomacy = new DimensionDiplomacy(_map, _grid, _occupied.Contains);
            _civ = new DimensionCivilization(_map, _grid, _eco, new DimensionSpaceRegion(), _occupied.Contains, b =>
            {
                _workers.Register(b);
                for (int y = b.mainY - 1; y <= b.mainY + 1; y++)
                    for (int x = b.mainX - 1; x <= b.mainX + 1; x++)
                    {
                        _occupied.Add(x + 64 * y);
                        _eco.Occupy(x, y);
                    }
            });
        }

        private void Founders(int count, bool registered)
        {
            var asset = AssetManager.actor_library.get("human");
            var species = registered ? new SubspeciesData
            {
                id = 1, species_id = asset.id, saved_chromosome_data = new() { "test" },
                saved_traits = asset.default_subspecies_traits
            } : null;
            if (registered) _map.subspecies.Add(species);
            var profile = new DimensionSceneSpawn.AnimalProfile(asset, species);
            for (int i = 0; i < count; i++)
                DimensionSceneSpawn.AddAnimal(_map, profile, 24 + i % 8, 24 + i / 8, 0, false, true);
        }

        private void Months(int months)
        {
            long end = _tick + months * DimensionEcology.StepsPerMonth;
            _eco.Advance(_tick / 4d, end / 4d, tick =>
            {
                if (tick % DimensionEcology.StepsPerMonth == 0)
                {
                    _civ.Month(tick / 4d, _visitors);
                    _diplomacy.Month(tick / 4d);
                }
                _workers.Begin(tick);
                foreach (var a in _map.actors_data)
                {
                    int start = a.x + a.y * 64;
                    int next = _workers.Act(a, tick) ?? _grid.NextCell(start, a.id, tick, 7);
                    if (_occupied.Contains(next)) continue;
                    a.x = next % 64;
                    a.y = next / 64;
                }
            });
            _tick = end;
        }

        [Theory]
        [InlineData(false)]
        [InlineData(true)]
        public void TownContinuesForThirtyYearsAcrossReopen(bool registered)
        {
            Founders(6, registered);
            Months(12);
            Assert.NotEmpty(_map.families);
            Reopen();
            Months(29 * 12);
            var city = Assert.Single(_map.cities);
            Assert.Single(_map.armies);
            Assert.True(city.leaderID > 0);
            Assert.True(city.total_food_consumed > 0);
            Assert.True(_map.buildings.Count > 2);
            Assert.Contains(_map.families, f => f.total_births > 1);
            Assert.Contains(_map.families, f => f.original_family_1 > 0 && f.original_family_2 > 0);
            Assert.Contains(_map.actors_data, a => a.generation >= 2 && a.homeBuildingID > 0);
            Assert.Equal(_map.families.Count, _map.mapStats.familiesCreated);
            Assert.Equal(_map.actors_data.Count - 6, city.total_births);
            Assert.Equal(city.total_births, _map.families.Sum(f => f.total_births));
            Assert.Equal(city.total_births, Assert.Single(_map.kingdoms).total_births);
            Assert.All(_map.actors_data, a => Assert.Equal(registered ? 1L : -1L, a.subspecies));
            Assert.All(_map.actors_data.GroupBy(a => a.homeBuildingID), h => Assert.InRange(h.Count(), 1, 3));
        }

        [Fact]
        public void BirthLawPreventsSpeculativeConstructionAndReopeningPreservesCooldown()
        {
            Founders(2, false);
            _map.laws["births"].boolVal = false;
            Months(12);
            Assert.Single(_map.buildings);
            Assert.Empty(_map.families);
            _map.laws["births"].boolVal = true;
            Months(1);
            Assert.Equal(3, _map.actors_data.Count);
            Reopen();
            Months(2);
            Assert.Equal(3, _map.actors_data.Count);
            Months(12);
            Assert.True(_map.actors_data.Count > 3);
            Assert.Single(_map.families);
        }
    }
}
#endif
