#if UNIT_TESTS
using System.Collections.Generic;
using Xunit;

namespace Code.Dimension
{
    public sealed class DimensionGuardPursuitTests
    {
        private const int Second = DimensionEcology.StepsPerSecond;
        private readonly SavedMap _map = new SavedMap();
        private readonly HashSet<int> _blocked = new HashSet<int>();
        private readonly DimensionLiveGrid _grid;
        private readonly DimensionSettlement _scene;

        public DimensionGuardPursuitTests()
        {
            _grid = new DimensionLiveGrid(new DimensionRleTerrainMap {
                ZonesX = 1, ZonesY = 1, TileIds = _map.tileMap, TileArray = _map.tileArray, TileAmounts = _map.tileAmounts
            }, tile => tile != "deep_ocean");
            _map.wars.Add(new WarData { list_attackers = { 1 }, list_defenders = { 2 } });
            _scene = new DimensionSettlement(_map, _grid, _blocked.Contains);
        }

        private ActorData Guard(long kingdom, int x, int y)
        {
            var actor = new ActorData {
                id = _map.actors_data.Count + 1, x = x, y = y, health = 4,
                profession = UnitProfession.Warrior, civ_kingdom_id = kingdom
            };
            _map.actors_data.Add(actor);
            return actor;
        }

        [Fact]
        public void SharedRouteBypassesWaterAndBuildingsAndEndsAtMeleeRange()
        {
            var a = Guard(1, 1, 0);
            var b = Guard(1, 1, 1);
            var enemy = Guard(2, 3, 0);
            _grid.Set(2, 0, "deep_ocean");
            _blocked.Add(2 + _grid.Width);
            _scene.EnableGuardPursuit();
            _scene.Begin(Second);
            // 同一纵列的前排先绕行，后排等它让出原格。
            Assert.Equal(1 + 2 * _grid.Width, _scene.Act(b, Second));
            Assert.Equal(1, _scene.Act(a, Second));
            _map.actors_data.Remove(b);
            for (int n = 2; n <= 7; n++)
            {
                _scene.Begin(n * Second);
                int next = _scene.Act(a, n * Second).Value;
                Assert.DoesNotContain(next, _blocked);
                a.x = next % _grid.Width;
                a.y = next / _grid.Width;
                Assert.True(_grid.CanStand(a.x, a.y));
            }
            Assert.Equal(3, a.x);
            Assert.Equal(1, a.y);
            Assert.Equal(3, a.health);
            Assert.Equal(3, enemy.health);
            _scene.Act(enemy, 7 * Second);
            Assert.Equal(3, enemy.health);
        }

        [Fact]
        public void OnlyEnabledMapChasesCurrentWarAndIgnoresNeutralOrTransportedActors()
        {
            var a = Guard(1, 2, 2);
            var neutral = Guard(3, 2, 1);
            Guard(2, 1, 2).transportID = 7;
            Guard(2, 2, 3).health = 1;
            Guard(2, 5, 2);
            _scene.Begin(Second);
            Assert.Null(_scene.Act(a, Second));
            _scene.EnableGuardPursuit();
            _scene.Begin(2 * Second);
            Assert.Equal(3 + 2 * _grid.Width, _scene.Act(a, 2 * Second));
            Assert.Null(_scene.Act(neutral, 2 * Second));
            Assert.Equal(4, a.health);
            _map.wars[0].winner = WarWinner.Attacker;
            _scene.Begin(3 * Second);
            Assert.Null(_scene.Act(a, 3 * Second));
        }

        [Fact]
        public void NoRouteWaitsAndNewOpeningCannotBeClaimedTwice()
        {
            var a = Guard(1, 1, 0);
            var b = Guard(2, 3, 0);
            _scene.EnableGuardPursuit();
            for (int y = 0; y < _grid.Height; y++) _blocked.Add(2 + y * _grid.Width);
            _scene.Begin(Second);
            Assert.Equal(1, _scene.Act(a, Second));
            _blocked.Remove(2);
            _scene.Begin(2 * Second);
            Assert.Equal(2, _scene.Act(a, 2 * Second));
            a.x = 2;
            Assert.Equal(3, _scene.Act(b, 2 * Second));
            Assert.Equal(4, b.health);
            _scene.Begin(3 * Second);
            _scene.Act(a, 3 * Second);
            _scene.Act(b, 3 * Second);
            Assert.Equal(3, a.health);
            Assert.Equal(3, b.health);
        }
    }
}
#endif
