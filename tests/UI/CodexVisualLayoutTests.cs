#if UNIT_TESTS
using Code.UI;
using Xunit;

namespace GeneCultivation.Tests.UI
{
    public class CodexVisualLayoutTests
    {
        [Theory]
        [InlineData(320, 220, 1f)]
        [InlineData(600, 400, 2.2f)]
        [InlineData(600, 400, 3f)]
        [InlineData(850, 580, 1f)]
        [InlineData(1600, 1060, 2.5f)]
        public void AllTabs_KeepNavigationAndBothContentAreasVisible(float w, float h, float scale)
        {
            var p = RealmCodexLayout.Compute(w, h, scale, 14 * scale, 10 * scale, 12 * scale,
                10 * scale, 112 * scale, 210 * scale, 120, 206 * scale, 180 * scale, 28 * scale, 30 * scale);
            RealmCodexLayout.SplitBody(p, out UiBox archive, out UiBox list);
            foreach (UiBox box in new[] { p.CardTop, p.CardBottom, p.Detail, archive, list })
            {
                Assert.True(box.W > 0 && box.H > 0);
                Assert.True(box.Right <= w && box.Bottom <= h);
                Assert.False(p.Nav.Overlaps(box));
            }
            Assert.False(archive.Overlaps(list));
            Assert.False(p.CardBottom.Overlaps(p.Detail));
            Assert.True(p.DetailContentH >= 28 * scale + 13 * 30 * scale);
            Assert.Equal(p.Detail.H + 0.5f < p.DetailContentH, p.DetailScrollNeeded);
        }

        [Theory]
        [InlineData(640, 240, true, 170, 280, true)]
        [InlineData(1280, 720, false, 170, 280, false)]
        [InlineData(1280, 720, false, 170, 780, true)]
        public void CardStack_ReservesFullTextHeightAndScrollsWithinItsOwnViewport(
            float w, float h, bool mobile, float progressH, float tierH, bool scroll)
        {
            var plan = RealmCodexLayout.Compute(w, h, 1f, 14, 10, 12, 10,
                112, 210, 120, 206, 180, 28, 30, mobile, true);
            float width = plan.Cards.W - (scroll ? 16 : 0);
            RealmCodexLayout.StackCards(plan, width, progressH, tierH, out UiBox top, out UiBox bottom);
            Assert.True(top.H >= progressH && bottom.H >= tierH);
            Assert.Equal(width, bottom.W);
            Assert.Equal(plan.CardBottom.Y - plan.CardTop.Bottom, bottom.Y - top.Bottom, 2);
            float viewH = plan.CardBottom.Bottom - plan.CardTop.Y;
            Assert.Equal(scroll, bottom.Bottom > viewH + 0.5f);
            if (mobile) Assert.True(plan.CardTop.Y + viewH < plan.Detail.Y);
        }

        [Theory]
        [InlineData(140, true)]
        [InlineData(307, true)]
        [InlineData(308, false)]
        [InlineData(460, false)]
        public void EntryNameAndQuality_StaySeparate(float width, bool stacked)
        {
            RealmCodexLayout.SplitLabel(width, 8, 180, 22, 120, 18, out UiBox name, out UiBox meta);
            Assert.False(name.Overlaps(meta));
            Assert.True(name.Right <= width && meta.Right <= width);
            Assert.Equal(stacked, meta.Y > 0);
        }
    }
}
#endif
