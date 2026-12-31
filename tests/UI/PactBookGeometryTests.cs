#if UNIT_TESTS
using Code.UI;
using Xunit;

namespace GeneCultivation.Tests.UI
{
    public class PactBookGeometryTests
    {
        [Theory]
        [InlineData(1920, 1080, 2)]
        [InlineData(720, 480, 2)]
        [InlineData(360, 640, 1)]
        [InlineData(320, 540, 1)]
        [InlineData(820, 360, 1)]
        public void BookKeepsPageAndFooterSeparate(int width, int height, int step)
        {
            var safe = new UiBox(20, 12, width, height);
            var window = PactBookGeometry.FitWindow(safe, default, false);
            Assert.Equal(safe.X + width / 2f, window.X + window.W / 2f);
            Assert.Equal(safe.Y + height / 2f, window.Y + window.H / 2f);
            Assert.True(window.X >= safe.X && window.Right <= safe.Right);
            Assert.True(window.Y >= safe.Y && window.Bottom <= safe.Bottom);
            var book = PactBookGeometry.Compute(window.W, window.H - 46, 36);
            Assert.Equal(step, book.Step);
            Assert.False(book.Left.Overlaps(book.Right));
            Assert.True(book.Paper.Bottom < book.Next.Y);
            Assert.Equal(window.W / 2f, book.Counter.X + book.Counter.W / 2f, 2);
            Assert.True(book.Previous.Right < book.Counter.X);
            Assert.True(book.Counter.Right < book.Next.X);
            Assert.True(book.Next.Right < book.Last.X && book.Last.Right < window.W - 18);
            Assert.True(book.Counter.W > 60f);
            for (int index = 0; index < 21; index++)
                Assert.InRange(index - book.SpreadStart(index, 21), 0, step - 1);
            Assert.Equal(20, book.SpreadStart(30, 21));
            Assert.Equal(step == 2 ? 18 : 19, book.SpreadStart(30, 20));
        }

        [Fact]
        public void BookResizingAndDraggingRespectSafeArea()
        {
            var safe = new UiBox(32f, 16f, 320f, 480f);
            var window = PactBookGeometry.FitWindow(safe, new UiBox(-500, 600, 880, 350), true);
            Assert.Equal(safe.X + 12f, window.X);
            Assert.Equal(safe.Right - 12f, window.Right);
            Assert.Equal(safe.Bottom - 12f, window.Bottom);
            Assert.Equal(350f, window.H);
        }
    }
}
#endif
