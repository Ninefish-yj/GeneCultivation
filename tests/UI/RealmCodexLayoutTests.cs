#if UNIT_TESTS
using System;
using Code.UI;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>
    /// 登神录阶位图鉴布局纯逻辑测试：三栏 / 两栏降级的阈值边界、区域不出界不重叠、
    /// 单列滚动高度与三栏栅格口径、退化阈值单调性。
    /// </summary>
    public class RealmCodexLayoutTests
    {
        private const float DetailHeadH = 20f;
        private const float DetailRowH = 30f;

        private static RealmCodexLayoutPlan Plan(float areaW, float areaH, float f,
            float navMinW = 0f, float midMinW = 0f, float rightMinW = 120f,
            bool pMobile = false, bool pLandscape = false)
        {
            float padX = 14f * f;
            float padY = 10f * f;
            float gap = 12f * f;
            float cardGap = 10f * f;
            if (navMinW <= 0f) navMinW = 112f * f;
            if (midMinW <= 0f) midMinW = 200f * f;
            float topCap = 206f * f;
            float bottomCap = 180f * f;
            return RealmCodexLayout.Compute(areaW, areaH, f, padX, padY, gap, cardGap,
                navMinW, midMinW, rightMinW, topCap, bottomCap, DetailHeadH, DetailRowH, pMobile, pLandscape);
        }

        private static void AssertInside(UiBox inner, UiBox outer, string tag)
        {
            Assert.True(inner.X >= outer.X - 0.02f, tag + " 左越界");
            Assert.True(inner.Y >= outer.Y - 0.02f, tag + " 上越界");
            Assert.True(inner.Right <= outer.Right + 0.02f, tag + " 右越界");
            Assert.True(inner.Bottom <= outer.Bottom + 0.02f, tag + " 下越界");
        }

        // ---- 阈值边界 ----

        [Theory]
        [InlineData(2.2f, 600f, 700f, RealmCodexLayoutMode.ThreeColumn)]   // 倍率 =2.2：窄屏仍三栏
        [InlineData(1.0f, 600f, 700f, RealmCodexLayoutMode.ThreeColumn)]   // 1.0 窄屏三栏
        [InlineData(2.21f, 1600f, 700f, RealmCodexLayoutMode.DegradedTwoColumn)]  // 倍率超标：宽屏同样降级
        [InlineData(2.21f, 600f, 700f, RealmCodexLayoutMode.DegradedTwoColumn)]
        [InlineData(3.0f, 600f, 700f, RealmCodexLayoutMode.DegradedTwoColumn)]  // 上限 3.0 窄屏：降级两栏
        [InlineData(3.0f, 1600f, 700f, RealmCodexLayoutMode.DegradedTwoColumn)] // 上限 3.0 宽屏：同样降级
        [InlineData(5.0f, 600f, 700f, RealmCodexLayoutMode.DegradedTwoColumn)]
        public void Mode_ThresholdBoundary_MatchesRule(float f, float w, float h, RealmCodexLayoutMode expected)
        {
            RealmCodexLayoutPlan p = Plan(w, h, f);
            Assert.Equal(expected, p.Mode);
        }

        // ---- 移动端 / 横竖屏 ----

        [Theory]
        [InlineData(2340f, 1080f)]   // 手机横屏 2340×1080
        [InlineData(1280f, 720f)]   // 手机横屏 1280×720
        public void MobileLandscape_LowFactor_StillDegrades(float w, float h)
        {
            RealmCodexLayoutPlan p = Plan(w, h, 1.0f, pMobile: true, pLandscape: true);
            Assert.Equal(RealmCodexLayoutMode.DegradedTwoColumn, p.Mode);
        }

        [Fact]
        public void MobilePortrait_StaysThreeColumn()
        {
            RealmCodexLayoutPlan p = Plan(720f, 1280f, 1.0f, pMobile: true, pLandscape: false);
            Assert.Equal(RealmCodexLayoutMode.ThreeColumn, p.Mode);
        }

        [Fact]
        public void DesktopLandscape_LowFactor_StaysThreeColumn()
        {
            RealmCodexLayoutPlan p = Plan(1920f, 1080f, 1.0f, pMobile: false, pLandscape: true);
            Assert.Equal(RealmCodexLayoutMode.ThreeColumn, p.Mode);
        }

        [Fact]
        public void Mode_ThresholdBoundary_AtExactly22_AlwaysThreeColumn()
        {
            // 倍率 ≤2.2 无论多窄都保持三栏（≤2.2 可靠最小窗口放大撑住）。
            foreach (float w in new[] { 320f, 480f, 600f })
            {
                RealmCodexLayoutPlan p = Plan(w, 700f, RealmCodexLayout.DegradeScaleThreshold);
                Assert.Equal(RealmCodexLayoutMode.ThreeColumn, p.Mode);
            }
        }

        // ---- 降级两栏：不出界、不重叠、滚动 ----

        [Fact]
        public void Degraded_AllRegionsInsideArea_Disjoint_AndScrollable()
        {
            RealmCodexLayoutPlan p = Plan(600f, 700f, 2.21f);
            Assert.Equal(RealmCodexLayoutMode.DegradedTwoColumn, p.Mode);

            var area = new UiBox(0f, 0f, 600f, 700f);
            AssertInside(p.Nav, area, "nav");
            AssertInside(p.Cards, area, "cards");
            AssertInside(p.Detail, area, "detail");
            AssertInside(p.CardTop, area, "cardTop");
            AssertInside(p.CardBottom, area, "cardBottom");

            // 左右分栏：导航栏不压卡片列；卡片栈上下排列、不压详情栏。
            Assert.False(p.Nav.Overlaps(p.Cards), "导航栏压卡片列");
            Assert.False(p.CardTop.Overlaps(p.CardBottom), "进度卡压阶位卡");
            Assert.False(p.CardBottom.Overlaps(p.Detail), "阶位卡压详情栏");
            Assert.True(p.CardTop.Bottom <= p.CardBottom.Y + 0.02f, "进度卡未在阶位卡上方");
            Assert.True(p.CardBottom.Bottom <= p.Detail.Y + 0.02f, "阶位卡未在详情栏上方");

            Assert.True(p.Nav.W > 0f && p.Nav.H > 0f);
            Assert.True(p.Cards.W > 0f && p.Cards.H > 0f);
            Assert.True(p.Detail.W > 0f && p.Detail.H > 0f);

            // 单列滚动：内容总高 = 表头 + 13 节点行；超出可视高即需滚动。
            Assert.Equal(DetailHeadH + RealmCodexLayout.RealmTierCount * DetailRowH, p.DetailContentH, 2);
            Assert.True(p.DetailContentH > 0f);
            Assert.True(p.DetailScrollNeeded, "13 行节点超出可视高却未标记需要滚动");
        }

        [Fact]
        public void Degraded_TallEnoughContent_NoScrollFlagWhenFits()
        {
            // 可视区足够高：13 行全部放下，不需要滚动。
            RealmCodexLayoutPlan p = Plan(600f, 1400f, 2.21f);
            Assert.Equal(RealmCodexLayoutMode.DegradedTwoColumn, p.Mode);
            Assert.True(p.DetailContentH >= p.Detail.H - 0.02f);
            Assert.False(p.DetailScrollNeeded);
        }

        // ---- 三栏栅格与现状口径一致 ----

        [Fact]
        public void ThreeColumn_GridMatchesLegacyFormula()
        {
            const float f = 1.0f;
            RealmCodexLayoutPlan p = Plan(1000f, 700f, f);
            Assert.Equal(RealmCodexLayoutMode.ThreeColumn, p.Mode);

            // 与原绝对布局公式逐项对齐：
            // navW = clamp(max(1000*0.16, 112), 112, 260) = 160
            // midW = clamp(max(1000*0.30, 200), 200, 400) = 300
            float padX = 14f, padY = 10f, gap = 12f, cardGap = 10f;
            float navW = 160f, midW = 300f;
            var nav = new UiBox(padX, padY, navW, 700f - padY * 2f);
            var cards = new UiBox(nav.Right + gap, padY, midW, nav.H);
            var detail = new UiBox(cards.Right + gap, padY,
                Math.Max(120f, 1000f - padX - (cards.Right + gap)), nav.H);
            float topH = Math.Min(nav.H * 0.46f, 206f);
            var cardTop = new UiBox(cards.X, cards.Y, cards.W, topH);
            var cardBottom = new UiBox(cards.X, cardTop.Bottom + cardGap, cards.W,
                Math.Max(60f, nav.H - topH - cardGap));

            Assert.Equal(nav.X, p.Nav.X, 2);
            Assert.Equal(nav.Y, p.Nav.Y, 2);
            Assert.Equal(nav.W, p.Nav.W, 2);
            Assert.Equal(nav.H, p.Nav.H, 2);
            Assert.Equal(cards.X, p.Cards.X, 2);
            Assert.Equal(cards.W, p.Cards.W, 2);
            Assert.Equal(detail.X, p.Detail.X, 2);
            Assert.Equal(detail.W, p.Detail.W, 2);
            Assert.Equal(cardTop.Y, p.CardTop.Y, 2);
            Assert.Equal(cardTop.H, p.CardTop.H, 2);
            Assert.Equal(cardBottom.Y, p.CardBottom.Y, 2);
            Assert.Equal(cardBottom.H, p.CardBottom.H, 2);

            // 三栏不滚动：内容高等于可视高，不压栏。
            Assert.False(p.DetailScrollNeeded);
            Assert.Equal(p.Detail.H, p.DetailContentH, 2);
            Assert.False(p.Nav.Overlaps(p.Cards), "导航栏压中栏");
            Assert.False(p.Cards.Overlaps(p.Detail), "中栏压详情栏");
        }

        [Fact]
        public void WideDesktop_HighFactor_Degrades_RegionsDisjoint()
        {
            RealmCodexLayoutPlan p = Plan(1600f, 900f, 2.5f);
            Assert.Equal(RealmCodexLayoutMode.DegradedTwoColumn, p.Mode);
            var area = new UiBox(0f, 0f, 1600f, 900f);
            AssertInside(p.Nav, area, "nav");
            AssertInside(p.Cards, area, "cards");
            AssertInside(p.Detail, area, "detail");
            Assert.False(p.Nav.Overlaps(p.Cards));
            Assert.False(p.CardTop.Overlaps(p.CardBottom));
            Assert.False(p.CardBottom.Overlaps(p.Detail));
            Assert.True(p.DetailContentH > 0f);
            Assert.True(p.DetailScrollNeeded);
        }

        // ---- 阈值单调性 ----

        [Fact]
        public void Monotonic_ByFactor_OneTransitionAtThreshold_IndependentOfWidth()
        {
            foreach (float f in new[] { 1.0f, 1.5f, 2.0f, 2.2f })
            {
                foreach (float w in new[] { 360f, 600f, 1600f })
                {
                    RealmCodexLayoutPlan p = Plan(w, 700f, f);
                    Assert.True(p.Mode == RealmCodexLayoutMode.ThreeColumn, "倍率 ≤2.2 应三栏 f=" + f + " w=" + w);
                }
            }
            foreach (float f in new[] { 2.21f, 2.5f, 3.0f })
            {
                foreach (float w in new[] { 360f, 600f, 1600f })
                {
                    RealmCodexLayoutPlan p = Plan(w, 700f, f);
                    Assert.True(p.Mode == RealmCodexLayoutMode.DegradedTwoColumn, "倍率 >2.2 应降级 f=" + f + " w=" + w);
                }
            }
        }

        [Fact]
        public void Monotonic_ByFactor_NeverDegradesAtOrBelowThreshold()
        {
            foreach (float f in new[] { 1.0f, 1.5f, 2.0f, 2.2f })
            {
                RealmCodexLayoutPlan p = Plan(360f, 600f, f);
                Assert.Equal(RealmCodexLayoutMode.ThreeColumn, p.Mode);
            }
        }

        [Fact]
        public void RequiredThreeColumnWidth_AddsPansMinsAndGaps()
        {
            float w = RealmCodexLayout.RequiredThreeColumnWidth(14f, 12f, 112f, 200f, 120f);
            Assert.Equal(14f * 2f + 112f + 12f + 200f + 12f + 120f, w, 2);
        }
    }
}
#endif
