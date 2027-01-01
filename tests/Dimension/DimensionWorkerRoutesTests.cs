#if UNIT_TESTS
using System.Collections.Generic;
using Xunit;

namespace Code.Dimension
{
    public sealed class DimensionWorkerRoutesTests
    {
        private const int Second = DimensionEcology.StepsPerSecond;
        private readonly SavedMap _map = new SavedMap();
        private readonly DimensionLiveGrid _grid;
        private readonly HashSet<int> _blocked = new HashSet<int>();

        public DimensionWorkerRoutesTests()
        {
            _grid = new DimensionLiveGrid(new DimensionRleTerrainMap
            {
                ZonesX = 1, ZonesY = 1, TileIds = _map.tileMap, TileArray = _map.tileArray,
                TileAmounts = _map.tileAmounts
            }, tile => tile != "deep_ocean");
        }

        private BuildingData House(int x, bool building = true)
        {
            var b = new BuildingData
            {
                id = _map.buildings.Count + 1, mainX = x, mainY = 1, cityID = 7, constructing = building
            };
            _map.buildings.Add(b);
            for (int y = 0; y <= 2; y++)
                for (int i = x - 1; i <= x + 1; i++) _blocked.Add(i + y * _grid.Width);
            return b;
        }

        private ActorData Worker(int x, int y)
        {
            var a = new ActorData
            {
                id = _map.actors_data.Count + 1, x = x, y = y, cityID = 7, health = 10,
                profession = UnitProfession.Unit
            };
            _map.actors_data.Add(a);
            return a;
        }

        [Fact]
        public void GuardReturnsAfterPeaceAndCannotBuildFromACoworkersCell()
        {
            var home = House(6, false);
            House(14);
            var worker = Worker(10, 1);
            var guard = Worker(10, 1);
            guard.profession = UnitProfession.Warrior;
            guard.civ_kingdom_id = 2;
            guard.homeBuildingID = home.id;
            var scene = new DimensionSettlement(_map, _grid, _blocked.Contains);
            scene.EnableGuardPursuit();
            long tick = DimensionEcology.StepsPerMonth;
            scene.Begin(tick);
            Assert.Equal(11, scene.Act(worker, tick).Value % _grid.Width);
            Assert.Equal(9, scene.Act(guard, tick).Value % _grid.Width);
        }

        [Fact]
        public void WorkersDetourTogetherAndOnlyBuildOncePerSecond()
        {
            var site = House(6);
            var a = Worker(1, 0);
            var b = Worker(1, 0);
            _grid.Set(2, 0, "deep_ocean");
            _blocked.Add(2 + _grid.Width);
            var scene = new DimensionSettlement(_map, _grid, _blocked.Contains);
            scene.Begin(Second);
            Assert.Null(scene.Act(a, Second)); // 主图快照不启用维度寻路。
            scene.EnableGuardPursuit();
            for (int n = 1; n <= 7; n++)
            {
                scene.Begin(n * Second);
                int next = scene.Act(a, n * Second).Value;
                Assert.Equal(next, scene.Act(b, n * Second));
                Assert.DoesNotContain(next, _blocked);
                a.x = b.x = next % _grid.Width;
                a.y = b.y = next / _grid.Width;
                Assert.True(_grid.CanStand(a.x, a.y));
                if (n == 6) Assert.Equal(1, site.progress);
            }
            Assert.False(site.constructing);
            Assert.Equal(4, a.x);
            Assert.Equal(2, a.y);
        }

        [Fact]
        public void AnIslandSiteDoesNotPreventNewConstructionOrClaimTheOtherCrew()
        {
            House(5);
            var a = Worker(12, 1);
            for (int y = 0; y < _grid.Height; y++) _grid.Set(10, y, "deep_ocean");
            var routes = new DimensionWorkerRoutes(_grid, _blocked.Contains);
            bool Reachable() => routes.HasReachableSite(_map.buildings, _map.actors_data, 7);
            Assert.False(Reachable());
            _grid.Set(10, 1, "soil_low");
            Assert.True(Reachable());
            _blocked.Add(10 + _grid.Width);
            Assert.False(Reachable());
            var scene = new DimensionSettlement(_map, _grid, _blocked.Contains);
            scene.EnableGuardPursuit();
            var local = House(15);
            scene.Register(local);
            Assert.True(Reachable());
            a.transportID = 8;
            Assert.False(Reachable());
            a.transportID = -1;
            scene.Begin(Second);
            Assert.Equal(13 + _grid.Width, scene.Act(a, Second));
            local.state = BuildingState.Removed;
            Assert.False(Reachable());
        }

        [Fact]
        public void HomeRoutesRespectTheReturnMonthAndReactToChangingTerrain()
        {
            var home = House(6, false);
            var a = Worker(1, 0);
            a.homeBuildingID = home.id;
            var scene = new DimensionSettlement(_map, _grid, _blocked.Contains);
            scene.EnableGuardPursuit();
            scene.Begin(0);
            Assert.Null(scene.Act(a, 0));
            int tick = DimensionEcology.StepsPerMonth;
            scene.Begin(tick);
            Assert.Equal(2, scene.Act(a, tick));
            _grid.Set(2, 0, "deep_ocean");
            tick += Second;
            scene.Begin(tick);
            Assert.Equal(1 + _grid.Width, scene.Act(a, tick));
            _grid.Set(2, 0, "soil_low");
            tick += Second;
            scene.Begin(tick);
            Assert.Equal(2, scene.Act(a, tick));
            a.cityID++;
            scene.Begin(tick + Second);
            Assert.Null(scene.Act(a, tick + Second));
        }

        [Fact]
        public void SearchWorkDependsOnWorkerCellsNotResidentCount()
        {
            House(6);
            Worker(3, 1);
            int visits = 0;
            var scene = new DimensionSettlement(_map, _grid, cell =>
            {
                visits++;
                return _blocked.Contains(cell);
            });
            scene.EnableGuardPursuit();
            scene.Begin(Second);
            int one = visits;
            Assert.InRange(one, 1, 64);
            for (int i = 0; i < 100; i++) Worker(3, 1);
            visits = 0;
            scene.Begin(2 * Second);
            Assert.Equal(one, visits);
        }
    }
}
#endif
