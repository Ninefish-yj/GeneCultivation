#if UNIT_TESTS
using System;
using Code.UI;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>维度空间窗口重设计布局测试：安全区/左上角 HUD 避让/标题栏/页签/Dock/星盘互不重叠与响应式。</summary>
    public class DimensionRealmLayoutTests
    {
        private static void AssertInside(UiBox pInner, UiBox pOuter, string pTag)
        {
            Assert.False(pInner.IsDefault, pTag + " 不应为空矩形");
            Assert.True(pInner.X >= pOuter.X - 0.05f, pTag + " 左越界");
            Assert.True(pInner.Y >= pOuter.Y - 0.05f, pTag + " 上越界");
            Assert.True(pInner.Right <= pOuter.Right + 0.05f, pTag + " 右越界");
            Assert.True(pInner.Bottom <= pOuter.Bottom + 0.05f, pTag + " 下越界");
        }

        private static UiBox Hd(float pW = 76f, float pH = 74f)
        {
            return new UiBox(10f, 10f, pW, pH);
        }

        [Theory]
        [InlineData(2400f, 1080f)] // 20:9 手机横屏
        [InlineData(2532f, 1170f)] // 19.5:9 刘海屏横屏
        [InlineData(1920f, 1080f)] // 16:9 PC
        [InlineData(1280f, 720f)]  // 16:9 720p
        [InlineData(1024f, 768f)]  // 4:3 平板横屏
        [InlineData(1080f, 2400f)] // 20:9 手机竖屏
        [InlineData(768f, 1024f)]  // 4:3 平板竖屏
        public void Compute_AllChromeInsideSafeArea_AndNeverOverlapEachOther(float pW, float pH)
        {
            UiBox safe = new UiBox(0f, 0f, pW, pH);
            UiBox hud = Hd();
            for (int page = 0; page < 3; page++)
            {
                DimensionRealmLayout l = DimensionRealmLayoutCore.Compute(pW, pH, safe, hud, page);
                string tag = pW + "x" + pH + " p" + page;
                Assert.True(l.Unit > 0f, tag + " Unit 无效");
                Assert.False(l.Header.IsDefault, tag + " Header");
                Assert.False(l.Panel.IsDefault, tag + " Panel");
                Assert.False(l.Stage.IsDefault, tag + " Stage");

                // 安全区内
                AssertInside(l.Header, l.Safe, tag + " Header");
                AssertInside(l.Close, l.Header, tag + " Close");
                AssertInside(l.Panel, l.Safe, tag + " Panel");
                AssertInside(l.Stage, l.Safe, tag + " Stage");
                AssertInside(l.Tabs, l.Panel, tag + " Tabs");
                AssertInside(l.PanelContent, l.Panel, tag + " PanelContent");
                AssertInside(l.Dock, l.Stage, tag + " Dock");
                AssertInside(l.DockPrimary, l.Dock, tag + " DockPrimary");
                AssertInside(l.StageInner, l.Stage, tag + " StageInner");
                AssertInside(l.EmptyCard, l.StageInner, tag + " EmptyCard");

                // 标题栏整条避让左上角演武/决斗按钮：不重叠且位于其右侧。
                Assert.False(l.Header.Overlaps(hud), tag + " Header 压住 HUD");
                Assert.True(l.Header.X >= hud.Right + 1f, tag + " Header 未右移避让 HUD");

                // 标题 / 统计 / 徽记 不压关闭按钮。
                if (!l.Title.IsDefault) Assert.True(l.Title.Right <= l.Close.X - 0.5f, tag + " Title 压住 Close");
                if (!l.Emblem.IsDefault) Assert.True(l.Emblem.Right <= l.Title.X, tag + " Emblem 压住 Title");
                if (!l.Stats.IsDefault) Assert.True(l.Stats.X >= l.Title.X - 0.1f, tag + " Stats 与 Title 左对齐");

                // 面板与舞台分离。
                if (l.Landscape) Assert.True(l.Panel.Right <= l.Stage.X + 0.05f, tag + " 横屏 Panel 压 Stage");
                else Assert.True(l.Panel.Y >= l.Stage.Bottom - 0.05f, tag + " 竖屏 Stage 压 Panel");

                // 页签三格：面板底部、从左到右不重叠。
                Assert.NotNull(l.TabCells);
                Assert.Equal(3, l.TabCells.Length);
                for (int i = 0; i < 3; i++)
                {
                    AssertInside(l.TabCells[i], l.Tabs, tag + " Tab" + i);
                    if (i > 0) Assert.False(l.TabCells[i - 1].Overlaps(l.TabCells[i]), tag + " Tab 重叠");
                }
                Assert.True(l.Tabs.Bottom <= l.Panel.Bottom + 0.05f && l.Tabs.Y > l.PanelContent.Bottom, tag + " Tabs 未在内容下方");
                Assert.True(l.Tabs.X < l.Panel.X + l.Panel.W * 0.5f, tag + " Tabs 未靠左");

                // 右下 Dock：靠右靠底，且不压星盘可用区。
                Assert.False(l.StageInner.Overlaps(l.Dock), tag + " StageInner 压住 Dock");
                Assert.True(l.Dock.Right > l.Stage.X + l.Stage.W * 0.65f, tag + " Dock 未靠右");
                Assert.True(l.Dock.Bottom > l.Stage.Y + l.Stage.H * 0.75f, tag + " Dock 未靠底");
                Assert.True(l.DockPrimary.Right >= l.Dock.Right - 8f * l.Unit, tag + " Primary 未填满 Dock 右侧");
                if (page == 0)
                {
                    Assert.True(l.DockSecondary.IsDefault, tag + " 世界页 Dock 只应有一个主按钮");
                }
                else
                {
                    Assert.False(l.DockSecondary.IsDefault, tag + " 详情/操作页应有次按钮");
                    Assert.False(l.DockSecondary.Overlaps(l.DockPrimary), tag + " Dock 按钮重叠");
                    Assert.True(l.DockPrimary.X >= l.DockSecondary.Right + 0.5f, tag + " Primary 应在 Secondary 右侧");
                }

                // 星盘：圆心在 StageInner 内，轨道/核心半径为正且不越出 StarInner。
                Assert.True(l.OrbitRadius > 30f && l.CoreRadius > 10f, tag + " 星盘半径异常");
                Assert.True(l.RingCenterX >= l.StageInner.X && l.RingCenterX <= l.StageInner.Right, tag + " 星盘中心 X");
                Assert.True(l.RingCenterY >= l.StageInner.Y && l.RingCenterY <= l.StageInner.Bottom, tag + " 星盘中心 Y");
                Assert.True(l.OrbitRadius * 1.02f <= l.StageInner.W * 0.5f + 1f, tag + " 星盘横向越界");
                Assert.True(l.OrbitRadius * 1.02f <= l.StageInner.H * 0.5f + 1f, tag + " 星盘纵向越界");
            }
        }

        [Theory]
        [InlineData(2400f, 1080f, true)]
        [InlineData(1920f, 1080f, true)]
        [InlineData(1024f, 768f, true)]
        [InlineData(1080f, 2400f, false)]
        [InlineData(768f, 1024f, false)]
        public void Compute_LandscapeFlag_AndPanelWidthShare(float pW, float pH, bool pLandscape)
        {
            DimensionRealmLayout l = DimensionRealmLayoutCore.Compute(pW, pH, new UiBox(0f, 0f, pW, pH), Hd(), 0);
            Assert.Equal(pLandscape, l.Landscape);
            if (pLandscape)
            {
                Assert.True(l.PanelWidth >= 250f, "横屏面板过窄");
                Assert.True(l.PanelWidth <= 620f * l.Unit + 0.5f, "横屏面板超上限");
                if (pW >= 2400f) Assert.True(l.PanelWidth / pW >= 0.22f, "20:9 面板宽度占比应明显大于旧版 1/6");
            }
            else
            {
                Assert.True(l.Panel.W >= l.Safe.W - 2f * 18f * l.Unit - 1f, "竖屏面板应全宽");
                Assert.True(l.Stage.Y < l.Panel.Y, "竖屏 Stage 应在 Panel 上方");
            }
        }

        [Fact]
        public void Compute_HeaderAvoidsHudEvenWithNotchSafeArea()
        {
            // 2532×1170 刘海屏：GUI 安全区左上/右下各缩进，HUD 从安全区左上起画。
            UiBox safe = new UiBox(132f, 21f, 2268f, 1113f);
            UiBox hud = new UiBox(safe.X + 10f, safe.Y + 10f, 76f, 74f);
            DimensionRealmLayout l = DimensionRealmLayoutCore.Compute(2532f, 1170f, safe, hud, 0);
            Assert.False(l.Header.Overlaps(hud), "Header 压住 HUD");
            Assert.True(l.Header.X >= hud.Right + 13f, "Header 未在 HUD 右侧");
            Assert.True(l.Header.X >= safe.X + 18f * l.Unit - 0.1f, "Header 越过安全区左边距");
            Assert.True(l.Panel.X >= safe.X + 18f * l.Unit - 0.1f, "Panel 未按安全区左缩进");
            Assert.True(l.Stage.Right <= safe.Right + 0.05f, "Stage 越过安全区右边");
        }

        [Fact]
        public void Compute_LargeHudWidensHeaderAvoidance_NoOverlap()
        {
            UiBox safe = new UiBox(0f, 0f, 1920f, 1080f);
            UiBox bigHud = new UiBox(10f, 10f, 260f, 150f);
            DimensionRealmLayout l = DimensionRealmLayoutCore.Compute(1920f, 1080f, safe, bigHud, 0);
            Assert.False(l.Header.Overlaps(bigHud), "大 HUD 下 Header 仍重叠");
            Assert.True(l.Header.X >= bigHud.Right + 10f, "Header 应右移到 HUD 右侧");
            AssertInside(l.Header, safe, "Header");
        }

        [Fact]
        public void Compute_DefaultHudDoesNotPushHeader()
        {
            UiBox safe = new UiBox(0f, 0f, 2400f, 1080f);
            DimensionRealmLayout l = DimensionRealmLayoutCore.Compute(2400f, 1080f, safe, default(UiBox), 1);
            Assert.Equal(safe.X + 18f, l.Header.X, 2);
            Assert.False(l.DockSecondary.IsDefault);
        }

        [Fact]
        public void Compute_NarrowPortraitStillFits_NoOverflow()
        {
            UiBox safe = new UiBox(0f, 0f, 360f, 640f);
            DimensionRealmLayout l = DimensionRealmLayoutCore.Compute(360f, 640f, safe, new UiBox(4f, 4f, 52f, 48f), 2);
            AssertInside(l.Header, safe, "Header");
            AssertInside(l.Panel, safe, "Panel");
            AssertInside(l.Stage, safe, "Stage");
            AssertInside(l.Tabs, l.Panel, "Tabs");
            AssertInside(l.Dock, l.Stage, "Dock");
            AssertInside(l.EmptyCard, l.StageInner, "EmptyCard");
            Assert.True(l.Title.W > 20f, "窄屏标题仍有可用宽度");
            Assert.True(l.DockPrimary.X >= l.DockSecondary.Right, "窄屏 Dock 按钮不重叠");
        }

        [Fact]
        public void Compute_EmptyScreen_ReturnsDegenerateWithoutThrowing()
        {
            DimensionRealmLayout l = DimensionRealmLayoutCore.Compute(0f, 0f, new UiBox(0f, 0f, 0f, 0f), default(UiBox), 0);
            Assert.True(l.Header.IsDefault);
            Assert.True(l.Panel.IsDefault);
            Assert.True(l.Stage.IsDefault);
        }

        [Fact]
        public void SharedHeaderColumnsAndMap_StayOutsideTheWorkingArea()
        {
            foreach (var screen in new[] { (360, 640), (640, 360), (768, 1024), (1024, 768), (1280, 720),
                (1366, 768), (1920, 1080), (2560, 1080), (2560, 1440), (3840, 2160) })
            {
                int w = screen.Item1, h = screen.Item2;
                var safe = new UiBox(0, 0, w, h);
                var hud = Hd();
                var l = DimensionRealmLayoutCore.Compute(w, h, safe, hud);
                AssertInside(l.Title, l.Header, "title");
                Assert.False(l.Panel.Overlaps(hud));
                Assert.False(l.Stage.Overlaps(hud));
                Assert.False(l.PanelContent.Overlaps(l.Tabs));
                AssertInside(l.StageInner, l.Stage, "stage");
                if (l.ShowHeaderStats)
                {
                    AssertInside(l.Stats, l.Header, "stats");
                    Assert.False(l.Stats.Overlaps(l.Title));
                    Assert.False(l.Stats.Overlaps(l.Close));
                }
                if (l.Landscape) Assert.Equal(l.Dock.Bottom, l.Tabs.Bottom, 2);
                if (w >= 1920) Assert.False(l.SideMap.IsDefault);
                if (w <= 768) Assert.True(l.SideMap.IsDefault);
                if (l.SideMap.IsDefault) continue;
                AssertInside(l.SideMap, l.StageInner, "side map");
                Assert.True(l.SideMap.X > l.RingCenterX + l.OrbitRadius * 1.25f);
            }
        }

        [Theory]
        [InlineData(360, 640)]
        [InlineData(640, 360)]
        [InlineData(1024, 768)]
        [InlineData(1920, 1080)]
        [InlineData(2560, 1080)]
        public void OrbitNodes_HaveDistinctPositionsInsideStageEvenAfterTwentySpaces(int w, int h)
        {
            var l = DimensionRealmLayoutCore.Compute(w, h, new UiBox(0, 0, w, h), Hd());
            foreach (int count in new[] { 1, 2, 5, 8, 9, 10, 20, 21, 30, 48, 96 })
            {
                var plan = new DimensionOrbitLayout(l, count);
                for (int i = 0; i < count; ++i)
                {
                    var node = plan.Node(i);
                    AssertInside(node, l.StageInner, "node");
                    Assert.False(node.Overlaps(l.Dock));
                    if (!l.SideMap.IsDefault) Assert.False(node.Overlaps(l.SideMap));
                    for (int j = 0; j < i; ++j)
                        Assert.False(node.Overlaps(plan.Node(j)), $"count={count}, {i} overlaps {j}");
                }
            }
        }

        [Fact]
        public void Compute_PageChangesDockButtonArrangement_NotStarMap()
        {
            UiBox safe = new UiBox(0f, 0f, 2400f, 1080f);
            DimensionRealmLayout w = DimensionRealmLayoutCore.Compute(2400f, 1080f, safe, Hd(), 0);
            DimensionRealmLayout d = DimensionRealmLayoutCore.Compute(2400f, 1080f, safe, Hd(), 1);
            DimensionRealmLayout a = DimensionRealmLayoutCore.Compute(2400f, 1080f, safe, Hd(), 2);
            Assert.Equal(w.StageInner.X, d.StageInner.X, 2);
            Assert.Equal(w.StageInner.X, a.StageInner.X, 2);
            Assert.Equal(w.OrbitRadius, d.OrbitRadius, 2);
            Assert.True(d.DockPrimary.W < w.DockPrimary.W, "详情页 Dock 应让出次按钮宽度");
            Assert.True(a.DockPrimary.W < w.DockPrimary.W, "操作页 Dock 应让出次按钮宽度");
            Assert.True(d.DockSecondary.W < d.DockPrimary.W, "详情页次按钮应窄于主按钮");
        }
    }
}
#endif
