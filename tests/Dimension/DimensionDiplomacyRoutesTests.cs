#if UNIT_TESTS
using System.Collections.Generic;
using Xunit;

namespace Code.Dimension
{
    public sealed class DimensionDiplomacyRoutesTests
    {
        private readonly DimensionLiveGrid _grid;
        private readonly HashSet<int> _blocked = new HashSet<int>();
        private readonly DimensionDiplomacyRoutes _routes;
        private int _checks;

        public DimensionDiplomacyRoutesTests()
        {
            var map = new SavedMap();
            _grid = new DimensionLiveGrid(new DimensionRleTerrainMap
            {
                ZonesX = 1, ZonesY = 1, TileIds = map.tileMap, TileArray = map.tileArray,
                TileAmounts = map.tileAmounts
            }, tile => tile != "deep_ocean");
            _routes = new DimensionDiplomacyRoutes(_grid, cell =>
            {
                _checks++;
                return _blocked.Contains(cell);
            });
        }

        private static ActorData Guard(int x, int y) => new ActorData { x = x, y = y };

        [Fact]
        public void DifferentPairsReuseExploredLandInEitherDirection()
        {
            for (int y = 0; y < _grid.Height; y++) _grid.Set(3, y, "deep_ocean");
            _routes.Reset();
            Assert.False(_routes.Connected(Guard(1, 0), Guard(4, 0)));
            int checks = _checks;
            Assert.True(checks > 0);
            Assert.True(_routes.Connected(Guard(0, 2), Guard(2, 3)));
            Assert.False(_routes.Connected(Guard(5, 2), Guard(0, 2)));
            Assert.Equal(checks, _checks);
            Assert.True(_routes.Connected(Guard(4, 1), Guard(5, 2)));
            Assert.False(_routes.Connected(Guard(4, 1), Guard(1, 1)));
            Assert.Equal((_grid.Width - 1) * _grid.Height, _checks);
        }

        [Fact]
        public void ResetReflectsTerrainChangesAndBuildingFootprints()
        {
            var a = Guard(1, 1);
            var b = Guard(3, 1);
            for (int y = 0; y < _grid.Height; y++) _grid.Set(2, y, "soil_low:wall_iron");
            _routes.Reset();
            Assert.False(_routes.Connected(a, b));
            _grid.Set(2, 0, "soil_low");
            _routes.Reset();
            Assert.True(_routes.Connected(b, a));
            _blocked.Add(2);
            _routes.Reset();
            Assert.False(_routes.Connected(a, b));
            _blocked.Clear();
            _routes.Reset();
            Assert.True(_routes.Connected(a, b));
        }

        [Fact]
        public void NoDiagonalShortcutOrRowWrapAndNoInvalidEndpoints()
        {
            _grid.Set(1, 0, "deep_ocean");
            _blocked.Add(_grid.Width);
            _routes.Reset();
            var corner = Guard(0, 0);
            Assert.False(_routes.Connected(corner, Guard(1, 1)));
            Assert.True(_routes.Connected(corner, corner));
            Assert.False(_routes.Connected(Guard(0, 1), Guard(0, 1)));
            Assert.False(_routes.Connected(Guard(1, 0), Guard(1, 0)));
            Assert.False(_routes.Connected(Guard(_grid.Width, 1), Guard(0, 2)));
        }
    }
}
#endif
