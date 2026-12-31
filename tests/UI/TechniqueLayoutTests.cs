#if UNIT_TESTS
using System;
using Code.UI;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>技能栏停靠 + 技巧库响应式布局纯逻辑测试：多分辨率/比例/安全区/面板位置下不越界、不压面板、不重叠。</summary>
    public class TechniqueLayoutTests
    {
        private static void AssertInside(UiBox inner, UiBox outer, string tag)
        {
            Assert.True(inner.X >= outer.X - 0.03f, tag + " 左越界");
            Assert.True(inner.Y >= outer.Y - 0.03f, tag + " 上越界");
            Assert.True(inner.Right <= outer.Right + 0.03f, tag + " 右越界");
            Assert.True(inner.Bottom <= outer.Bottom + 0.03f, tag + " 下越界");
        }

        private static void AssertBarGeometry(TechniqueBarPlacement p, float pref)
        {
            Assert.True(p.Scale >= TechniqueUiLayout.MinScale - 0.0001f, "scale 低于下限");
            Assert.True(p.Scale <= Math.Min(pref, TechniqueUiLayout.MaxScale) + 0.0001f, "scale 超过期望值/上限");
            Assert.Equal(TechniqueUiLayout.BarWidth(p.Scale), p.Bar.W, 2);
            Assert.Equal(TechniqueUiLayout.BarHeight(p.Scale), p.Bar.H, 2);
            Assert.False(p.Bar.Overlaps(p.Library), "库按钮压住技能栏");
        }

        private static void AssertInsideSafe(TechniqueBarPlacement p, string tag)
        {
            AssertInside(p.Bar, p.Safe, tag + " bar");
            AssertInside(p.Library, p.Safe, tag + " lib");
            if (!p.Status.IsDefault) AssertInside(p.Status, p.Safe, tag + " status");
        }

        [Theory]
        [InlineData(1920f, 1080f, 0f, 0f, 1920f, 1080f, 1.0f)]     // 16:9
        [InlineData(2560f, 1440f, 0f, 0f, 2560f, 1440f, 1.0f)]     // 16:9 2K
        [InlineData(2532f, 1170f, 132f, 21f, 2268f, 1113f, 1.35f)] // 19.5:9 横屏刘海
        [InlineData(1024f, 768f, 0f, 0f, 1024f, 768f, 1.0f)]       // 4:3
        [InlineData(800f, 600f, 0f, 0f, 800f, 600f, 1.0f)]         // 4:3 小屏
        [InlineData(1280f, 720f, 0f, 0f, 1280f, 720f, 1.35f)]      // 720p
        [InlineData(1366f, 768f, 0f, 0f, 1366f, 768f, 1.0f)]       // 768p
        [InlineData(720f, 1280f, 0f, 44f, 720f, 1192f, 1.35f)]     // 9:16 竖屏
        [InlineData(360f, 640f, 0f, 24f, 360f, 592f, 1.35f)]       // 窄竖屏
        [InlineData(1080f, 2400f, 0f, 72f, 1080f, 2256f, 1.35f)]   // 高竖屏
        [InlineData(768f, 1024f, 0f, 24f, 768f, 976f, 1.25f)]      // 平板竖屏
        [InlineData(1280f, 800f, 0f, 0f, 1280f, 800f, 1.25f)]      // 平板横屏
        public void DockedBar_AllAspectsAndSafeAreas_StaysInsideSafe_NoOverlap(float sw, float sh,
            float sx, float sy, float ssW, float ssH, float font)
        {
            UiBox safe = TechniqueUiLayout.ScreenSafeArea(sw, sh, sx, sy, ssW, ssH);
            float pref = TechniqueUiLayout.PreferredScale(sh);
            UiBox hud = TechniqueUiLayout.CornerHudReserve(safe, pref, font);
            TechniqueBarPlacement p = TechniqueUiLayout.PlaceDocked(sw, sh, pref, safe, hud, font);

            Assert.Equal(TechniqueBarDockMode.Docked, p.Mode);
            Assert.True(p.Panel.IsDefault, "无面板模式不应假造面板矩形");
            AssertBarGeometry(p, pref);
            AssertInsideSafe(p, sw + "x" + sh);
            Assert.False(p.Bar.Overlaps(hud), "技能栏压住左上角演武/决斗按钮");
            Assert.False(p.Library.Overlaps(hud), "库按钮压住左上角演武/决斗按钮");
            Assert.False(p.Bar.Overlaps(p.Status), "状态条压住技能栏");
            Assert.False(p.Library.Overlaps(p.Status), "状态条压住库按钮");
            Assert.False(p.Status.Overlaps(hud), "状态条压住左上角演武/决斗按钮");

            // 底部居中：栏 + 库按钮整组在安全区内水平居中，底边贴安全区下边距（不再贴着假面板右侧飘）。
            float gap = TechniqueUiLayout.LibGap * p.Scale;
            float groupW = p.Bar.W + gap + p.Library.W;
            float groupCenter = p.Bar.X + groupW * 0.5f;
            Assert.True(Math.Abs(groupCenter - (safe.X + safe.W * 0.5f)) <= 0.1f, "整组未水平居中");
            float margin = TechniqueUiLayout.SafeMargin * p.Scale;
            Assert.True(p.Bar.Bottom <= safe.Bottom - margin + 0.05f, "栏未贴安全区底边");
            Assert.True(p.Bar.Y >= safe.Y + margin - 0.05f, "栏越过安全区顶部");
        }

        [Fact]
        public void PanelRight_OnWideScreen_DocksRightBottomAligned()
        {
            float sw = 1920f, sh = 1080f, pref = 1f;
            UiBox safe = TechniqueUiLayout.FullScreen(sw, sh);
            UiBox hud = TechniqueUiLayout.CornerHudReserve(safe, pref, 1f);
            var panel = new UiBox(610f, 620f, 700f, 430f); // 居中、贴底，右缘 1310
            TechniqueBarPlacement p = TechniqueUiLayout.PlaceBar(sw, sh, panel, pref, safe, hud, 1f);

            Assert.Equal(TechniqueBarDockMode.Right, p.Mode);
            AssertBarGeometry(p, pref);
            AssertInsideSafe(p, "right");
            Assert.False(p.Bar.Overlaps(panel), "右停靠压住原版面板");
            Assert.False(p.Library.Overlaps(panel), "库按钮压住原版面板");
            Assert.False(p.Bar.Overlaps(hud) || p.Library.Overlaps(hud) || p.Status.Overlaps(hud), "右停靠压住左上角按钮");
            Assert.Equal(panel.Right + TechniqueUiLayout.PanelGapRight * p.Scale, p.Bar.X, 2);
            Assert.Equal(panel.Bottom, p.Bar.Bottom, 2);
            Assert.Equal(p.Bar.X + p.Bar.W + TechniqueUiLayout.LibGap * p.Scale, p.Library.X, 2);
            Assert.True(p.Status.Bottom <= p.Bar.Y + 0.01f, "状态条应在栏上方");
        }

        [Fact]
        public void PanelRight_WithLandscapeNotch_StaysOutOfSafeInsets()
        {
            float sw = 2532f, sh = 1170f;
            UiBox safe = TechniqueUiLayout.ScreenSafeArea(sw, sh, 132f, 21f, 2268f, 1113f);
            float pref = TechniqueUiLayout.PreferredScale(sh);
            UiBox hud = TechniqueUiLayout.CornerHudReserve(safe, pref, 1.35f);
            var panel = new UiBox(866f, 560f, 800f, 580f);
            TechniqueBarPlacement p = TechniqueUiLayout.PlaceBar(sw, sh, panel, pref, safe, hud, 1.35f);

            Assert.Equal(TechniqueBarDockMode.Right, p.Mode);
            AssertBarGeometry(p, pref);
            AssertInsideSafe(p, "notch-right");
            Assert.False(p.Bar.Overlaps(panel) || p.Library.Overlaps(panel), "压住原版面板");
        }

        [Fact]
        public void PanelNarrow4By3_SwitchesAbove_CenteredOnPanel()
        {
            float sw = 1024f, sh = 768f;
            float pref = TechniqueUiLayout.PreferredScale(sh);
            UiBox safe = TechniqueUiLayout.FullScreen(sw, sh);
            UiBox hud = TechniqueUiLayout.CornerHudReserve(safe, pref, 1f);
            var panel = new UiBox(200f, 400f, 624f, 350f); // 贴底、约占屏宽 61%
            TechniqueBarPlacement p = TechniqueUiLayout.PlaceBar(sw, sh, panel, pref, safe, hud, 1f);

            Assert.Equal(TechniqueBarDockMode.Above, p.Mode);
            AssertBarGeometry(p, pref);
            AssertInsideSafe(p, "above-4x3");
            Assert.False(p.Bar.Overlaps(panel), "Above 压住面板");
            Assert.False(p.Library.Overlaps(panel), "Above 库按钮压住面板");
            Assert.False(p.Bar.Overlaps(hud) || p.Library.Overlaps(hud) || p.Status.Overlaps(hud), "Above 压住左上角按钮");
            Assert.True(p.Bar.Bottom <= panel.Y - TechniqueUiLayout.PanelGapAbove * p.Scale + 0.05f);
            float centered = panel.X + (panel.W - p.Bar.W) * 0.5f;
            Assert.InRange(p.Bar.X, centered - 0.05f, centered + 0.05f);
        }

        [Fact]
        public void PanelLeft_OnLandscape_DocksRightOfPanel()
        {
            float sw = 1280f, sh = 720f;
            float pref = TechniqueUiLayout.PreferredScale(sh);
            UiBox safe = TechniqueUiLayout.FullScreen(sw, sh);
            UiBox hud = TechniqueUiLayout.CornerHudReserve(safe, pref, 1.35f);
            var panel = new UiBox(20f, 250f, 500f, 320f);
            TechniqueBarPlacement p = TechniqueUiLayout.PlaceBar(sw, sh, panel, pref, safe, hud, 1.35f);

            Assert.Equal(TechniqueBarDockMode.Right, p.Mode);
            AssertBarGeometry(p, pref);
            AssertInsideSafe(p, "panel-left");
            Assert.False(p.Bar.Overlaps(panel) || p.Library.Overlaps(panel), "靠左面板停靠压住面板");
            Assert.True(p.Bar.X >= panel.Right + TechniqueUiLayout.PanelGapRight * p.Scale - 0.05f);
        }

        [Fact]
        public void PanelHalfScreenBottom_SwitchesAbove_AndKeepsStatusInside()
        {
            float sw = 1920f, sh = 1080f, pref = 1f;
            UiBox safe = TechniqueUiLayout.FullScreen(sw, sh);
            UiBox hud = TechniqueUiLayout.CornerHudReserve(safe, pref, 1f);
            var panel = new UiBox(560f, 558f, 800f, 516f); // 半屏高、贴底
            TechniqueBarPlacement p = TechniqueUiLayout.PlaceBar(sw, sh, panel, pref, safe, hud, 1f);

            Assert.Equal(TechniqueBarDockMode.Above, p.Mode);
            AssertBarGeometry(p, pref);
            AssertInsideSafe(p, "half-panel");
            Assert.False(p.Bar.Overlaps(panel) || p.Library.Overlaps(panel), "半屏面板 Above 压住面板");
            Assert.False(p.Status.IsDefault, "状态条未预留");
            Assert.False(p.Status.Overlaps(panel) || p.Status.Overlaps(hud), "状态条压住面板/左上角按钮");
            Assert.True(p.Bar.Y >= TechniqueUiLayout.SafeMargin * p.Scale - 0.05f);
        }

        [Fact]
        public void PanelTallNarrowPortrait_ShrinksScaleUntilAboveFits()
        {
            float sw = 320f, sh = 568f;
            float pref = TechniqueUiLayout.PreferredScale(sh);
            UiBox safe = TechniqueUiLayout.ScreenSafeArea(sw, sh, 0f, 24f, 320f, 520f);
            UiBox hud = TechniqueUiLayout.CornerHudReserve(safe, pref, 1.35f);
            var panel = new UiBox(30f, 200f, 260f, 320f);
            TechniqueBarPlacement p = TechniqueUiLayout.PlaceBar(sw, sh, panel, pref, safe, hud, 1.35f);

            Assert.Equal(TechniqueBarDockMode.Above, p.Mode);
            Assert.True(p.Scale < pref - 0.001f, "窄竖屏高面板应自动缩小槽位");
            Assert.True(p.Scale >= TechniqueUiLayout.MinScale - 0.0001f);
            AssertBarGeometry(p, pref);
            AssertInsideSafe(p, "tall-portrait");
            Assert.False(p.Bar.Overlaps(panel) || p.Library.Overlaps(panel), "竖屏面板 Above 压住面板");
            Assert.False(p.Bar.Overlaps(hud) || p.Library.Overlaps(hud) || p.Status.Overlaps(hud), "竖屏 Above 压住左上角按钮");
            Assert.True(p.Bar.Bottom <= panel.Y - TechniqueUiLayout.PanelGapAbove * p.Scale + 0.05f);
        }

        [Fact]
        public void PanelWide_WithLargeHud_AboveDodgesHudAndStatus()
        {
            float sw = 1920f, sh = 1080f, pref = 1f, font = 3f;
            UiBox safe = TechniqueUiLayout.FullScreen(sw, sh);
            var hud = new UiBox(10f, 10f, 600f, 160f); // 模拟高字体倍率下被撑宽的左上角按钮组
            var panel = new UiBox(0f, 400f, 1350f, 500f); // 很宽，右侧放不下 → 走 Above
            TechniqueBarPlacement p = TechniqueUiLayout.PlaceBar(sw, sh, panel, pref, safe, hud, font);

            Assert.Equal(TechniqueBarDockMode.Above, p.Mode);
            AssertBarGeometry(p, pref);
            AssertInsideSafe(p, "hud-dodge");
            Assert.False(p.Bar.Overlaps(panel) || p.Library.Overlaps(panel), "Above 压住面板");
            Assert.False(p.Bar.Overlaps(hud), "技能栏压住左上角按钮");
            Assert.False(p.Library.Overlaps(hud), "库按钮压住左上角按钮");
            Assert.False(p.Status.Overlaps(hud), "状态条压住左上角按钮");
            Assert.True(p.Bar.X >= hud.Right - 0.05f, "Above 应水平让开左上角按钮组");
        }

        [Fact]
        public void PlaceBar_DefaultPanel_FallsBackToDockedNotFakePanel()
        {
            float sw = 1280f, sh = 720f;
            float pref = TechniqueUiLayout.PreferredScale(sh);
            UiBox safe = TechniqueUiLayout.FullScreen(sw, sh);
            TechniqueBarPlacement viaBar = TechniqueUiLayout.PlaceBar(sw, sh, default(UiBox), pref, safe, default(UiBox), 1f);
            TechniqueBarPlacement viaDock = TechniqueUiLayout.PlaceDocked(sw, sh, pref, safe, default(UiBox), 1f);
            Assert.Equal(TechniqueBarDockMode.Docked, viaBar.Mode);
            Assert.True(viaBar.Panel.IsDefault);
            Assert.Equal(viaDock.Bar.X, viaBar.Bar.X, 2);
            Assert.Equal(viaDock.Bar.Y, viaBar.Bar.Y, 2);
        }

        [Fact]
        public void PreferredScale_LowResolutionsNoHardFloor08_AndCappedAt19()
        {
            Assert.Equal(1f, TechniqueUiLayout.PreferredScale(1080f), 3);
            Assert.Equal(768f / 1080f, TechniqueUiLayout.PreferredScale(768f), 3);
            Assert.Equal(720f / 1080f, TechniqueUiLayout.PreferredScale(720f), 3);
            Assert.True(TechniqueUiLayout.PreferredScale(768f) < 0.8f, "768p 不应被硬抬到 0.8");
            Assert.True(TechniqueUiLayout.PreferredScale(720f) < 0.8f, "720p 不应被硬抬到 0.8");
            Assert.Equal(0.6f, TechniqueUiLayout.PreferredScale(600f), 3);
            Assert.Equal(0.6f, TechniqueUiLayout.PreferredScale(360f), 3);
            Assert.Equal(1440f / 1080f, TechniqueUiLayout.PreferredScale(1440f), 3);
            Assert.Equal(1.9f, TechniqueUiLayout.PreferredScale(2400f), 3);
            Assert.Equal(TechniqueUiLayout.MaxScale, 1.9f, 3);
        }

        [Fact]
        public void SafeArea_ConvertsUnityBottomLeftPixels_ToGuiTopLeft()
        {
            UiBox s = TechniqueUiLayout.ScreenSafeArea(2532f, 1170f, 132f, 21f, 2268f, 1113f);
            Assert.Equal(132f, s.X, 2);
            Assert.Equal(36f, s.Y, 2); // 1170 - (21 + 1113)
            Assert.Equal(2268f, s.W, 2);
            Assert.Equal(1113f, s.H, 2);

            UiBox portrait = TechniqueUiLayout.ScreenSafeArea(720f, 1280f, 0f, 0f, 720f, 1236f);
            Assert.Equal(0f, portrait.X, 2);
            Assert.Equal(44f, portrait.Y, 2);
            Assert.Equal(1236f, portrait.H, 2);

            UiBox bad = TechniqueUiLayout.ScreenSafeArea(800f, 600f, 0f, 0f, 0f, 0f);
            Assert.Equal(new UiBox(0f, 0f, 800f, 600f), bad);
        }

        [Fact]
        public void PanelCorners_WorldToScreenBounds_ConvertToGuiRect()
        {
            UiBox rect;
            Assert.True(TechniqueUiLayout.TryScreenRectToGui(1920f, 1080f, 360f, 100f, 1560f, 1050f, out rect));
            Assert.Equal(360f, rect.X, 2);
            Assert.Equal(30f, rect.Y, 2); // 1080 - 1050
            Assert.Equal(1200f, rect.W, 2);
            Assert.Equal(950f, rect.H, 2);

            UiBox tiny;
            Assert.False(TechniqueUiLayout.TryScreenRectToGui(1920f, 1080f, 10f, 10f, 12f, 12f, out tiny));
            Assert.True(tiny.IsDefault);
        }

        [Fact]
        public void StatusReserve_GrowsWithFontScale_AndCornerHudStaysInSafeArea()
        {
            float r1 = TechniqueUiLayout.StatusReserveHeight(1f, 1f);
            float r3 = TechniqueUiLayout.StatusReserveHeight(1f, 3f);
            Assert.True(r1 > 0f, "状态条预留应大于 0");
            Assert.True(r3 > r1, "字体倍率放大后状态条预留应同步变高");
            UiBox safe = TechniqueUiLayout.ScreenSafeArea(2532f, 1170f, 132f, 21f, 2268f, 1113f);
            UiBox hud = TechniqueUiLayout.CornerHudReserve(safe, 1.083f, 1.35f);
            AssertInside(hud, safe, "corner-hud");
        }

        [Theory]
        [InlineData(1920f, 1080f, 1f, 0f, 0f)]
        [InlineData(2560f, 1440f, 1.333f, 0f, 0f)]
        [InlineData(1366f, 768f, 0.8f, 0f, 0f)]
        [InlineData(1280f, 720f, 0.8f, 0f, 0f)]
        [InlineData(800f, 600f, 0.8f, 0f, 0f)]
        [InlineData(720f, 1280f, 1.185f, 44f, 34f)]
        [InlineData(480f, 800f, 0.8f, 24f, 24f)]
        [InlineData(360f, 640f, 0.8f, 20f, 30f)]
        [InlineData(1024f, 600f, 0.8f, 0f, 0f)]
        public void LibraryLayout_AllRectsInsideWindow_AndDisjoint(float sw, float sh, float pref, float safeTop, float safeBottom)
        {
            TechniqueLibraryLayout L = TechniqueLibraryLayoutCore.Compute(sw, sh, pref, 450, 300, 10, safeTop, safeBottom);
            var screen = new UiBox(0f, safeTop, sw, sh - safeTop - safeBottom);
            AssertInside(L.Window, screen, "window");
            AssertInside(L.Title, L.Window, "title");
            AssertInside(L.Subtitle, L.Window, "subtitle");
            AssertInside(L.Close, L.Window, "close");
            AssertInside(L.ListArea, L.Window, "list");
            AssertInside(L.SlotsArea, L.Window, "slotsArea");
            Assert.False(L.Title.Overlaps(L.Close), "标题压关闭按钮");
            Assert.False(L.Subtitle.Overlaps(L.Close), "副标题压关闭按钮");
            Assert.False(L.ListArea.Overlaps(L.SlotsArea), "列表压底部槽位");

            // 检索行：常驻一行，落在窗口内，位于列表上方，不压列表 / 槽位。
            AssertInside(L.Search, L.Window, "search");
            AssertInside(L.SearchClear, L.Window, "searchClear");
            Assert.True(L.SearchHeight > 0f, "检索行高度预算为 0");
            Assert.True(L.Search.Bottom <= L.ListArea.Y + 0.05f, "检索行压列表");
            Assert.False(L.Search.Overlaps(L.ListArea), "输入框压列表");
            Assert.False(L.SearchClear.Overlaps(L.ListArea), "清除按钮压列表");
            Assert.False(L.Search.Overlaps(L.SearchClear), "输入框压清除按钮");
            Assert.True(L.VisibleRows >= 1 && L.VisibleRows <= TechniqueLibraryLayoutCore.MaxVisibleRows);
            Assert.True(L.RowHeight > 0 && L.TitleFont > 0 && L.RowFont > 0 && L.SlotFont > 0);
            Assert.True(L.FirstRow <= 300 && 300 < L.FirstRow + L.VisibleRows, "光标行不在可视区");
            Assert.True(L.Window.W >= 200f, "窗口宽过窄 " + L.Window.W);

            UiBox prevRow = default(UiBox);
            for (int r = 0; r < L.VisibleRows; r++)
            {
                UiBox row = L.RowBox(r);
                AssertInside(row, L.ListArea, "row" + r);
                if (r > 0) Assert.False(prevRow.Overlaps(row), "行重叠 " + r);
                prevRow = row;
                // 行内列：编号 / 名称 / 英文 / 信息列互不重叠且在行内
                float rowW = L.ListArea.W;
                var idx = new UiBox(L.IndexX, 0f, L.IndexW, 1f);
                var name = new UiBox(L.NameX, 0f, L.NameW, 1f);
                Assert.False(idx.Overlaps(name), "编号压名称");
                Assert.True(L.NameX + L.NameW <= rowW + 0.05f, "名称列溢出");
                if (L.ShowEn)
                {
                    var en = new UiBox(L.EnX, 0f, L.EnW, 1f);
                    Assert.False(name.Overlaps(en), "名称压英文");
                    Assert.True(en.Right <= rowW + 0.05f, "英文列溢出");
                }
                if (L.ShowTail)
                {
                    var tail = new UiBox(L.TailX, 0f, L.TailW, 1f);
                    Assert.True(tail.X >= 0f && tail.Right <= rowW + 0.05f, "信息列溢出");
                    if (L.ShowEn)
                        Assert.True(L.EnX + L.EnW <= tail.X + 0.05f, "英文压信息列");
                    else
                        Assert.True(L.NameX + L.NameW <= tail.X + 0.05f, "名称压信息列");
                }
            }

            UiBox prevSlot = default(UiBox);
            Assert.Equal(9, L.Slots.Length);
            for (int i = 0; i < L.Slots.Length; i++)
            {
                AssertInside(L.Slots[i], L.Window, "slot" + i);
                if (i > 0) Assert.False(prevSlot.Overlaps(L.Slots[i]), "槽位重叠 " + i);
                prevSlot = L.Slots[i];
            }
        }

        [Fact]
        public void LibraryLayout_VisibleRowsAdaptsToHeight_AndScrollingClamps()
        {
            TechniqueLibraryLayout tall = TechniqueLibraryLayoutCore.Compute(1920f, 1400f, 1.2f, 450, 0, 0);
            TechniqueLibraryLayout shortS = TechniqueLibraryLayoutCore.Compute(800f, 420f, 0.8f, 450, 0, 0);
            Assert.True(tall.VisibleRows >= shortS.VisibleRows);
            Assert.True(tall.Window.H <= 1400f && shortS.Window.H <= 420f);

            TechniqueLibraryLayout end = TechniqueLibraryLayoutCore.Compute(1280f, 720f, 0.8f, 450, 449, 99999);
            Assert.Equal(450 - end.VisibleRows, end.FirstRow);
            Assert.True(end.FirstRow <= 449 && 449 < end.FirstRow + end.VisibleRows);

            TechniqueLibraryLayout top = TechniqueLibraryLayoutCore.Compute(1280f, 720f, 0.8f, 450, 0, -50);
            Assert.Equal(0, top.FirstRow);

            TechniqueLibraryLayout empty = TechniqueLibraryLayoutCore.Compute(1280f, 720f, 0.8f, 0, 0, 0);
            Assert.Equal(0, empty.FirstRow);
            Assert.True(empty.VisibleRows >= 1);
            AssertInside(empty.Window, new UiBox(0f, 0f, 1280f, 720f), "empty");
        }

        [Fact]
        public void LibraryLayout_NarrowPhone_HidesSecondaryColumn_NoOverlap()
        {
            TechniqueLibraryLayout narrow = TechniqueLibraryLayoutCore.Compute(360f, 640f, 0.8f, 450, 100, 90, 20f, 30f);
            Assert.True(narrow.Compact);
            Assert.False(narrow.ShowEn);
            Assert.True(narrow.NameW > 20f);
            Assert.False(narrow.Title.Overlaps(narrow.Close));
            Assert.True(narrow.Slots[8].Right <= narrow.Window.Right + 0.05f);
            Assert.True(narrow.Slots[0].X >= narrow.Window.X - 0.05f);
        }

        [Fact]
        public void Library_AlignedControlsAndStableQueryPosition()
        {
            var all = TechniqueLibraryLayoutCore.Compute(960f, 620f, 1.2f, 90, 0, 0, 18f, 30f, true, 48f, 90);
            var hit = TechniqueLibraryLayoutCore.Compute(960f, 620f, 1.2f, 1, 0, 0, 18f, 30f, true, 48f, 90);
            AssertInside(all.Window, new UiBox(48f, 18f, 960f, 572f), "notch");
            Assert.Equal(all.Window, hit.Window);
            Assert.Equal(all.Search, hit.Search);
            Assert.Equal(all.Search.X, all.Title.X, 2);
            Assert.Equal(all.Search.X, all.ListArea.X, 2);
            Assert.Equal(all.Close.Right, all.SearchClear.Right, 2);
            Assert.Equal(all.Close.Right, all.Slots[8].Right, 2);
            Assert.False(all.Subtitle.Overlaps(all.Search));
            Assert.True(all.ShowEn);
            var en = TechniqueLibraryLayoutCore.Compute(960f, 620f, 1.2f, 90, pEnglish: true);
            Assert.False(en.ShowEn);
            Assert.True(en.NameBox.W > all.NameBox.W);
        }

        [Theory]
        [InlineData(360f, 640f, 1.35f)]
        [InlineData(320f, 480f, 1f)]
        [InlineData(430f, 850f, 3f)]
        public void Library_StackedCardDetailsStayInRow(float width, float height, float scale)
        {
            var l = TechniqueLibraryLayoutCore.Compute(width, height, scale, 20, -1, 3, 20, 20);
            Assert.True(l.Compact);
            var row = l.RowBox(0);
            var local = new UiBox(0, 0, row.W, row.H);
            AssertInside(l.DetailBox, local, "detail");
            AssertInside(l.NameBox, local, "name");
            Assert.False(l.DetailBox.Overlaps(l.NameBox));
            Assert.Equal(l.NameBox.X, l.DetailBox.X);
            Assert.Equal(3, l.FirstRow);
            AssertInside(l.SlotsArea, l.Window, "slots");
        }

        [Fact]
        public void LibraryLayout_QueryRow_BudgetsHeightAndCompressesList()
        {
            // 同一屏幕：检索行占用一行高度，可视行数不超过无检索行的情形。
            TechniqueLibraryLayout withQuery = TechniqueLibraryLayoutCore.Compute(1280f, 720f, 0.8f, 120, 0, 0);
            TechniqueLibraryLayout noQuery = TechniqueLibraryLayoutCore.Compute(1280f, 720f, 0.8f, 120, 0, 0, 0f, 0f, false);
            Assert.True(withQuery.SearchHeight > 0f);
            Assert.Equal(0f, noQuery.SearchHeight, 0.01f);
            Assert.False(noQuery.ShowQuery);
            Assert.True(withQuery.VisibleRows <= noQuery.VisibleRows, "检索行不应挤占可视行数以外的空间");
            Assert.True(withQuery.Window.H <= 720f && noQuery.Window.H <= 720f);
            AssertInside(withQuery.ListArea, withQuery.Window, "list");
            AssertInside(noQuery.ListArea, noQuery.Window, "list-noquery");
        }
    }
}
#endif
