#if UNIT_TESTS
using System.Collections.Generic;
using Xunit;

namespace Code.Dimension
{
    public sealed class DimensionSceneViewChunksTests
    {
        [Fact]
        public void EnteringOnlyDrawsVisibleBlocksAndPanningDoesNotRebuild()
        {
            int calls = 0;
            var view = new DimensionSceneViewChunks(400, 400, (x, y, first) =>
            {
                Assert.True(first);
                calls++;
            });
            view.Draw(0, 0, 15, 15);
            Assert.Equal(32 * 32, calls);
            view.Draw(1, 2, 30, 31);
            Assert.Equal(32 * 32, calls);
            view.Draw(1, 2, 32, 31);
            Assert.Equal(64 * 32, calls);
            view.Draw(-100, -100, 800, 800);
            Assert.Equal(400 * 400, calls);
            view.Draw(-100, -100, 800, 800);
            Assert.Equal(400 * 400, calls);
        }

        [Fact]
        public void UnseenTerrainUsesLatestStateAndClipsPartialBlocks()
        {
            var cells = new HashSet<(int, int)>();
            var view = new DimensionSceneViewChunks(34, 35, (x, y, first) =>
            {
                Assert.True(first);
                Assert.InRange(x, 32, 33);
                Assert.InRange(y, 32, 34);
                Assert.True(cells.Add((x, y)));
            });
            view.Changed(33, 33);
            view.Draw(32, 32, 99, 99);
            Assert.Equal(6, cells.Count);
        }

        [Fact]
        public void CrossBlockEdgeIsRedrawnOnceEvenWhenItsSourceIsOffscreen()
        {
            var changes = new List<(int, int)>();
            var view = new DimensionSceneViewChunks(64, 64, (x, y, first) =>
            {
                if (!first) changes.Add((x, y));
            });
            view.Draw(0, 0, 63, 63);
            view.Draw(0, 0, 30, 30);
            view.Changed(2, 32);
            view.Changed(2, 32);
            view.Draw(0, 0, 30, 30);
            Assert.Equal(new[] { (2, 31) }, changes);
            view.Draw(0, 0, 63, 63);
            view.Draw(0, 0, 63, 63);
            Assert.Equal(new[] { (2, 31), (2, 32) }, changes);
        }

        [Fact]
        public void EditsInTheSameFrameCoalesceIncludingAtTheBottomEdge()
        {
            var changes = new List<(int, int)>();
            var view = new DimensionSceneViewChunks(5, 5, (x, y, first) =>
            {
                if (!first) changes.Add((x, y));
            });
            view.Draw(0, 0, 4, 4);
            view.Changed(1, 1);
            view.Changed(1, 0);
            view.Changed(1, 1);
            view.Draw(0, 0, 4, 4);
            Assert.Equal(2, changes.Count);
            Assert.Contains((1, 1), changes);
            Assert.Contains((1, 0), changes);
        }
    }
}
#endif
