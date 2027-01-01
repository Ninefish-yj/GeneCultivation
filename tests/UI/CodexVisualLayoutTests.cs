#if UNIT_TESTS
using Code.UI;
using Xunit;

namespace GeneCultivation.Tests.UI
{
    public class CodexVisualLayoutTests
    {
        [Theory]
        [InlineData(320, 220, 1f, true)]
        [InlineData(600, 400, 2f, true)]
        [InlineData(850, 580, 1f, false)]
        [InlineData(1600, 1060, 2.5f, true)]
        public void SinglePaneTabs_UseTheFullBody_AndFiltersRespectMeasuredWidth(float w, float h, float scale, bool stacked)
        {
            var plan = RealmCodexLayout.Compute(w, h, scale, 14 * scale, 10 * scale, 12 * scale,
                10 * scale, 112 * scale, 210 * scale, 120, 206 * scale, 180 * scale, 28 * scale, 38 * scale);
            var body = RealmCodexLayout.ReadingArea(plan);
            Assert.Equal(plan.Cards.X, body.X);
            Assert.Equal(plan.Detail.Right, body.Right, 2);
            Assert.Equal(plan.Nav.Bottom, body.Bottom, 2);
            Assert.False(body.Overlaps(plan.Nav));

            RealmCodexLayout.SplitBody(plan, out var filters, out var list, 180 * scale, 290 * scale);
            Assert.Equal(stacked, list.Y > filters.Y);
            Assert.False(filters.Overlaps(list));
            if (stacked) Assert.Equal(body.W, list.W);
            else
            {
                Assert.True(filters.W >= 180 * scale);
                Assert.True(list.W >= 290 * scale);
                Assert.True(list.W > filters.W);
            }
            var inner = RealmCodexLayout.Inset(list, 16 * scale);
            Assert.True(inner.W > 0 && inner.H > 0);
            Assert.True(inner.X > list.X && inner.Right < list.Right);
            Assert.True(inner.Y > list.Y && inner.Bottom < list.Bottom);
        }

        [Fact]
        public void ActionRows_KeepGap_WrapAtEdge_AndCapOversizeLabels()
        {
            float used = 0;
            Assert.False(RealmCodexLayout.PlaceAction(200, 8, 92, ref used, out _));
            Assert.False(RealmCodexLayout.PlaceAction(200, 8, 100, ref used, out _));
            Assert.Equal(200f, used);
            Assert.True(RealmCodexLayout.PlaceAction(200, 8, 64, ref used, out _));
            Assert.Equal(64f, used);
            Assert.True(RealmCodexLayout.PlaceAction(200, 8, 400, ref used, out float width));
            Assert.Equal(200f, width);
            Assert.Equal(width, used);
        }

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

        [Theory]
        [InlineData(130, 42, 34)]
        [InlineData(220, 86, 52)]
        public void WrappedEntry_ReservesBothMeasuredTextHeights(float width, float titleHeight, float qualityHeight)
        {
            RealmCodexLayout.SplitLabel(width, 10, width + 30, titleHeight, width + 15, qualityHeight,
                out UiBox title, out UiBox quality);
            Assert.Equal(width, title.W);
            Assert.Equal(width, quality.W);
            Assert.Equal(titleHeight + 6, quality.Y);
            Assert.Equal(titleHeight + 6 + qualityHeight, quality.Bottom);
        }

        [Theory]
        [InlineData(100, 1)]
        [InlineData(205, 1)]
        [InlineData(206, 2)]
        [InlineData(311, 2)]
        [InlineData(312, 3)]
        [InlineData(417, 3)]
        [InlineData(418, 4)]
        [InlineData(1200, 4)]
        public void FilterButtons_FillCompleteRowsWithMeasuredGaps(float width, int expected)
        {
            int columns = RealmCodexLayout.SeriesColumns(width, 6, 100);
            Assert.Equal(expected, columns);
            Assert.Equal(0, 12 % columns);
            Assert.True(columns * 100 + (columns - 1) * 6 <= width);
        }

        [Fact]
        public void LongMetric_StacksBothValues_WhenEitherHalfIsTooShort()
        {
            Assert.False(RealmCodexLayout.PairFits(301, 12, 145, 32));
            Assert.False(RealmCodexLayout.PairFits(301, 12, 32, 145));
            Assert.True(RealmCodexLayout.PairFits(302, 12, 145, 32));
        }

        [Theory]
        [InlineData(213, 60, 144, 213)]
        [InlineData(214, 60, 144, 144)]
        [InlineData(504, 60, 144, 434)]
        [InlineData(400, 120, 288, 400)]
        [InlineData(418, 120, 288, 288)]
        public void DetailBody_GetsEntireNextLine_WhenReadingColumnIsTooNarrow(
            float width, float key, float minimum, float body)
        {
            Assert.Equal(body, RealmCodexLayout.FieldBodyWidth(width, 10, key, minimum));
        }
    }
}
#endif
