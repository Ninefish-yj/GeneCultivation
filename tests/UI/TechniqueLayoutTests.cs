using System;
using Code.UI;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>技能栏停靠 + 技巧库响应式布局纯逻辑测试：多分辨率/缩放/安全区下不越界、不压原版面板、子矩形不相交。</summary>
    public class TechniqueLayoutTests
    {
        private static void AssertInside(UiBox inner, UiBox outer, string tag)
        {
            Assert.True(inner.X >= outer.X - 0.02f, tag + " 左越界");
            Assert.True(inner.Y >= outer.Y - 0.02f, tag + " 上越界");
            Assert.True(inner.Right <= outer.Right + 0.02f, tag + " 右越界");
            Assert.True(inner.Bottom <= outer.Bottom + 0.02f, tag + " 下越界");
        }

        [Theory]
        [InlineData(1920f, 1080f)]
        [InlineData(2560f, 1440f)]
        [InlineData(1366f, 768f)]
        [InlineData(1280f, 720f)]
        [InlineData(1024f, 768f)]
        [InlineData(800f, 600f)]
        [InlineData(720f, 1280f)]
        [InlineData(480f, 800f)]
        [InlineData(360f, 640f)]
        public void BarPlacement_NeverOverlapsPanel_AndStaysOnScreen(float sw, float sh)
        {
            float preferred = Math.Clamp(sh / 1080f, 0.8f, 1.9f);
            UiBox panel = TechniqueUiLayout.FallbackPanel(sw, sh, preferred);
            TechniqueBarPlacement p = TechniqueUiLayout.PlaceBar(sw, sh, panel, preferred);
            var screen = new UiBox(0f, 0f, sw, sh);
            AssertInside(p.Bar, screen, "bar");
            AssertInside(p.Library, screen, "lib");
            Assert.True(p.Scale > 0f && p.Scale <= preferred + 0.001f);
            Assert.False(p.Bar.Overlaps(panel), "技能栏压住原版单位面板 " + sw + "x" + sh);
            Assert.False(p.Library.Overlaps(panel), "库按钮压住原版单位面板 " + sw + "x" + sh);
            Assert.False(p.Bar.Overlaps(p.Library), "库按钮压住技能栏");
            Assert.Equal(TechniqueUiLayout.BarWidth(p.Scale), p.Bar.W, 2);
            Assert.Equal(TechniqueUiLayout.BarHeight(p.Scale), p.Bar.H, 2);
            if (p.Mode == TechniqueBarDockMode.Right)
            {
                Assert.True(p.Bar.X >= panel.Right + TechniqueUiLayout.PanelGapRight * p.Scale - 0.05f);
                Assert.True(Math.Abs((p.Bar.Y + p.Bar.H) - panel.Bottom) < 0.05f || p.Bar.Bottom <= sh);
            }
            else
            {
                Assert.True(p.Bar.Y + p.Bar.H <= panel.Y - TechniqueUiLayout.PanelGapAbove * p.Scale + 0.05f);
                float centered = panel.X + (panel.W - p.Bar.W) * 0.5f;
                float clamped = Math.Max(8f * p.Scale, Math.Min(sw - 8f * p.Scale - p.Bar.W, centered));
                Assert.InRange(p.Bar.X, clamped - 0.05f, clamped + 0.05f);
            }
        }

        [Fact]
        public void BarPlacement_WideScreen_DocksRightOfPanel_BottomAligned()
        {
            float sw = 1920f, sh = 1080f, s = 1f;
            UiBox panel = TechniqueUiLayout.FallbackPanel(sw, sh, s);
            TechniqueBarPlacement p = TechniqueUiLayout.PlaceBar(sw, sh, panel, s);
            Assert.Equal(TechniqueBarDockMode.Right, p.Mode);
            Assert.Equal(s, p.Scale, 3);
            Assert.Equal(panel.Right + 12f * s, p.Bar.X, 2);
            Assert.True(p.Bar.X > sw * 0.5f, "应停靠在屏幕右半侧面板右边");
            Assert.True(p.Bar.Y > 800f, "应靠近屏幕底部");
            Assert.Equal(p.Bar.X + p.Bar.W + 8f * s, p.Library.X, 2);
        }

        [Fact]
        public void BarPlacement_PhonePortrait_SwitchesAboveAndShrinks()
        {
            float sw = 720f, sh = 1280f, preferred = 1280f / 1080f;
            UiBox panel = TechniqueUiLayout.FallbackPanel(sw, sh, preferred);
            TechniqueBarPlacement p = TechniqueUiLayout.PlaceBar(sw, sh, panel, preferred);
            Assert.Equal(TechniqueBarDockMode.Above, p.Mode);
            Assert.True(p.Scale < preferred, "竖屏应缩槽位 scale");
            Assert.False(p.Bar.Overlaps(panel));
            Assert.True(p.Library.Y >= p.Bar.Y && p.Library.Bottom <= p.Bar.Bottom + 0.02f);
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
    }
}
