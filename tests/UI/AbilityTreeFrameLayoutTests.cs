#if UNIT_TESTS
using Code.UI;
using Xunit;

namespace GeneCultivation.Tests.UI
{
    public class AbilityTreeFrameLayoutTests
    {
        [Fact]
        public void RankScrollDrawsOnlyVisibleRowsAndOneNeighborPerSide()
        {
            Assert.Equal((0, 0), RankFrameLayout.VisibleRows(0, 0, 400, 60));
            Assert.Equal((0, 8), RankFrameLayout.VisibleRows(30000, 0, 400, 60));
            Assert.Equal((999, 1008), RankFrameLayout.VisibleRows(30000, 60012, 400, 60));
            Assert.Equal((29998, 30000), RankFrameLayout.VisibleRows(30000, 29999 * 60, 400, 60));
            Assert.Equal((3, 3), RankFrameLayout.VisibleRows(3, 600, 400, 60));
        }

        [Theory]
        [InlineData(1920, 1080, 1f)]
        [InlineData(1280, 720, 1.5f)]
        [InlineData(1024, 768, 3f)]
        [InlineData(800, 480, 1f)]
        [InlineData(640, 360, 1.35f)]
        [InlineData(480, 800, 1.5f)]
        public void TreeRegionsStayInsideSafeAreaAndNeverOverlap(int width, int height, float scale)
        {
            var safe = new UiBox(32f, 16f, width, height);
            var expanded = AbilityTreeFrameLayout.Resolve(safe, scale, false);
            var collapsed = AbilityTreeFrameLayout.Resolve(safe, scale, true);
            Assert.True(collapsed.Map.H >= expanded.Map.H);
            Assert.True(collapsed.Card.H < expanded.Card.H);
            foreach (var frame in new[] { expanded, collapsed })
            {
                var boxes = new[] { frame.Header, frame.Card, frame.Navigation, frame.Map };
                for (int i = 0; i < boxes.Length; i++)
                {
                    UiBox box = boxes[i];
                    Assert.True(box.W > 0f && box.H > 0f);
                    Assert.True(box.X >= safe.X && box.Y >= safe.Y);
                    Assert.True(box.Right <= safe.Right + 0.01f && box.Bottom <= safe.Bottom + 0.01f);
                    for (int j = 0; j < i; j++) Assert.False(box.Overlaps(boxes[j]));
                }
                Assert.Equal(frame.Card.X, frame.Header.X);
                Assert.Equal(frame.Card.W, frame.Header.W);
            }
        }

        [Fact]
        public void RankWindowFitsSmallScreenAndRestoresPreferredSize()
        {
            var small = new UiBox(42f, 8f, 500f, 340f);
            UiBox compact = RankFrameLayout.Resolve(small, 1.5f, -200f, 900f, false);
            Assert.Equal(small.X, compact.X);
            Assert.Equal(small.Bottom, compact.Bottom);
            Assert.True(compact.Right <= small.Right && compact.Y >= small.Y);
            UiBox desktop = RankFrameLayout.Resolve(new UiBox(0f, 0f, 1920f, 1080f), 1f, compact.X, compact.Y, true);
            Assert.Equal(760f, desktop.W);
            Assert.Equal(600f, desktop.H);
            Assert.Equal(960f, desktop.X + desktop.W / 2f);
            Assert.Equal(540f, desktop.Y + desktop.H / 2f);
        }
    }
}
#endif
