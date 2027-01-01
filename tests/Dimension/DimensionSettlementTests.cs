#if UNIT_TESTS
using System.Collections.Generic;
using Xunit;

namespace Code.Dimension
{
    internal enum UnitProfession { Unit, Warrior, Nothing, King, Leader }
    internal enum BuildingState { Normal, Removed }
    internal enum WarWinner { Nobody, Attacker, Attackers, Defenders, Peace, Merged }
    internal sealed partial class WarData : MetaObjectData
    {
        public WarWinner winner;
        public List<long> list_attackers = new(), list_defenders = new();
    }

    internal sealed class BuildingData
    {
        public BuildingState state = BuildingState.Normal;
        public long id, cityID;
        public string asset_id = "test";
        public int health;
        public double created_time;
        public void addFlag(string key) { Assert.Equal("under_construction", key); constructing = true; }
        public int mainX, mainY, progress;
        public bool constructing;
        public bool hasFlag(string key) => key == "under_construction" && constructing;
        public void removeFlag(string key) { Assert.Equal("under_construction", key); constructing = false; }
        public void change(string key, int n) { Assert.Equal("construction_progress", key); progress += n; }
        public void get(string key, out int n, int initial) => n = progress;
        public void removeInt(string key) { Assert.Equal("construction_progress", key); progress = 0; }
    }

    internal static partial class AssetManager
    {
        internal static readonly TestBuildings buildings = new TestBuildings();
        internal sealed class TestBuildings
        {
            internal TestAsset get(string id) => new TestAsset();
        }
        internal class TestAsset
        {
            public string id => "test";
            public int housing_slots => 3;
            public Dictionary<string, int> base_stats = new() { ["health"] = 50 };
            public (int left, int right, int bottom, int top) fundament => (1, 1, 1, 1);
            public bool has_sprite_construction => true;
            public int construction_progress_needed => 1;
        }
    }

    public sealed class DimensionSettlementTests
    {
        private readonly SavedMap _map = new SavedMap();
        private DimensionSettlement Scene()
        {
            var grid = new DimensionLiveGrid(new DimensionRleTerrainMap {
                ZonesX = 1, ZonesY = 1, TileIds = _map.tileMap, TileArray = _map.tileArray, TileAmounts = _map.tileAmounts
            }, _ => true);
            return new DimensionSettlement(_map, grid, _ => false);
        }

        [Fact]
        public void WorkersApproachTheirOwnSiteAndFinishOnlyOncePerStep()
        {
            var site = new BuildingData { id = 3, cityID = 6, mainX = 6, mainY = 4, constructing = true };
            _map.buildings.Add(site);
            var worker = new ActorData { id = 1, x = 3, y = 4, cityID = 6, profession = UnitProfession.Unit };
            var scene = Scene();
            scene.Begin(4);
            Assert.Equal(4 + 4 * 64, scene.Act(worker, 4));
            worker.x++;
            worker.cityID = 7;
            scene.Act(worker, 4);
            Assert.Equal(0, site.progress);
            worker.cityID = 6;
            scene.Act(worker, 4);
            scene.Act(worker, 4);
            Assert.Equal(1, site.progress);
            Assert.True(site.constructing);
            var restored = Scene();
            restored.Begin(8);
            restored.Act(worker, 8);
            Assert.False(site.constructing);
            Assert.Equal(0, site.progress);
        }

        [Theory]
        [InlineData(true, 2, 1)]
        [InlineData(true, 1, 1)]
        [InlineData(false, 2, 2)]
        public void OnlyActiveOpponentsFightAndDeathsAreLeftToNativeSimulation(bool active, int hp, int expected)
        {
            _map.wars.Add(new WarData { list_attackers = { 1 }, list_defenders = { 2 },
                winner = active ? WarWinner.Nobody : WarWinner.Attacker });
            for (int i = 1; i <= 3; i++)
                _map.actors_data.Add(new ActorData { id = i, x = i, health = hp,
                    profession = UnitProfession.Warrior, civ_kingdom_id = i });
            var scene = Scene();
            scene.Begin(4);
            foreach (var actor in _map.actors_data) scene.Act(actor, 4);
            Assert.Equal(expected, _map.actors_data[0].health);
            Assert.Equal(expected, _map.actors_data[1].health);
            Assert.Equal(hp, _map.actors_data[2].health);
        }
    }
}
#endif
