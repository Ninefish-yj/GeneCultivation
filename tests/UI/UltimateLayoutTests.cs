#if UNIT_TESTS
using System;
using Code.UI;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>
    /// 终极技独立槽位纯规则无头单测：专用键不与技巧栏冲突；槽位矩形落在安全区内、不压技巧栏 / 库按钮 / 状态条 / 原版面板。
    /// 不引用 UnityEngine。
    /// </summary>
    public class UltimateLayoutTests
    {
        [Fact]
        public void DedicatedKey_IsNotInTechniqueBarKeySet()
        {
            Assert.True(UltimateInputMap.DedicatedKeyIsFree());
            Assert.Equal("E", UltimateInputMap.DedicatedKeyLabel);
            Assert.False(UltimateInputMap.IsBarKey("E"));
            Assert.False(UltimateInputMap.IsBarKey("e"));

            // 技巧栏占用：1~9、0、R、F8、F9 共 13 个键位标签。
            Assert.Contains("1", UltimateInputMap.BarKeys);
            Assert.Contains("9", UltimateInputMap.BarKeys);
            Assert.Contains("0", UltimateInputMap.BarKeys);
            Assert.Contains("R", UltimateInputMap.BarKeys);
            Assert.Contains("F8", UltimateInputMap.BarKeys);
            Assert.Contains("F9", UltimateInputMap.BarKeys);
            Assert.Equal(13, UltimateInputMap.BarKeys.Count);
        }

        [Theory]
        [InlineData(1920f, 1080f, 0f, 0f, 1920f, 1080f, 1.0f)]
        [InlineData(2532f, 1170f, 132f, 21f, 2268f, 1113f, 1.35f)]
        [InlineData(1024f, 768f, 0f, 0f, 1024f, 768f, 1.0f)]
        [InlineData(1280f, 720f, 0f, 0f, 1280f, 720f, 1.35f)]
        [InlineData(720f, 1280f, 0f, 44f, 720f, 1192f, 1.35f)]
        [InlineData(360f, 640f, 0f, 24f, 360f, 592f, 1.35f)]
        [InlineData(768f, 1024f, 0f, 24f, 768f, 976f, 1.25f)]
        public void UltimateButton_StaysInSafeArea_AndNeverOverlapsBarLibraryStatusHud(float sw, float sh,
            float sx, float sy, float ssW, float ssH, float font)
        {
            UiBox safe = TechniqueUiLayout.ScreenSafeArea(sw, sh, sx, sy, ssW, ssH);
            float pref = TechniqueUiLayout.PreferredScale(sh);
            UiBox hud = TechniqueUiLayout.CornerHudReserve(safe, pref, font);
            TechniqueBarPlacement place = TechniqueUiLayout.PlaceDocked(sw, sh, pref, safe, hud, font);

            UiBox button = UltimateBarLayout.Compute(sw, sh, place.Panel, place.Bar, place.Library, place.Scale,
                place.Safe, place.Status, hud);

            Assert.True(button.X >= safe.X - 0.03f, "终极槽左越界");
            Assert.True(button.Y >= safe.Y - 0.03f, "终极槽上越界");
            Assert.True(button.Right <= safe.Right + 0.03f, "终极槽右越界");
            Assert.True(button.Bottom <= safe.Bottom + 0.03f, "终极槽下越界");
            Assert.False(button.Overlaps(place.Bar, 0.01f), "终极槽压住技巧栏");
            Assert.False(button.Overlaps(place.Library, 0.01f), "终极槽压住库按钮");
            Assert.False(button.Overlaps(place.Panel, 0.01f), "终极槽压住原版面板");
            Assert.False(button.Overlaps(place.Status, 0.01f), "终极槽压住状态条");
            Assert.False(button.Overlaps(hud, 0.01f), "终极槽压住左上角按钮");

            // 独立槽位：固定边长 60×scale，不与技巧栏共用槽位宽度。
            Assert.Equal(TechniqueUiLayout.BarSlot, 52f, 0.01f);
            Assert.Equal(UltimateBarLayout.UltimateSlot, 60f, 0.01f);
            Assert.Equal(UltimateBarLayout.SlotSize(place.Scale), button.W, 0.02f);
            Assert.Equal(button.W, button.H, 0.02f);
        }

        [Fact]
        public void UltimateButton_WithOpenUnitPanel_AvoidsPanelBarLibraryStatus()
        {
            float sw = 1920f, sh = 1080f, pref = 1f;
            UiBox safe = TechniqueUiLayout.FullScreen(sw, sh);
            UiBox hud = TechniqueUiLayout.CornerHudReserve(safe, pref, 1f);
            var panel = new UiBox(610f, 620f, 700f, 430f);
            TechniqueBarPlacement place = TechniqueUiLayout.PlaceBar(sw, sh, panel, pref, safe, hud, 1f);

            UiBox button = UltimateBarLayout.Compute(sw, sh, place.Panel, place.Bar, place.Library, place.Scale,
                place.Safe, place.Status, hud);
            Assert.True(button.X >= safe.X - 0.03f && button.Y >= safe.Y - 0.03f
                && button.Right <= safe.Right + 0.03f && button.Bottom <= safe.Bottom + 0.03f, "终极槽越界");
            Assert.False(button.Overlaps(panel, 0.01f), "终极槽压住原版面板");
            Assert.False(button.Overlaps(place.Bar, 0.01f), "终极槽压住技巧栏");
            Assert.False(button.Overlaps(place.Library, 0.01f), "终极槽压住库按钮");
            Assert.False(button.Overlaps(place.Status, 0.01f), "终极槽压住状态条");
            Assert.False(button.Overlaps(hud, 0.01f), "终极槽压住左上角按钮");
        }

        [Fact]
        public void UltimateSlot_IsIndependent_NotPartOfNineTechniqueSlots()
        {
            // 技巧栏仍是 9 槽；终极槽是栏外第 1 个独立按钮，不挤占 9 个技巧槽位。
            Assert.Equal(9, TechniqueUiLayout.BarSlots);
            float sw = 1920f, sh = 1080f, s = 1f;
            var panel = new UiBox(610f, 620f, 700f, 430f);
            TechniqueBarPlacement place = TechniqueUiLayout.PlaceBar(sw, sh, panel, s);
            UiBox button = UltimateBarLayout.Compute(sw, sh, panel, place.Bar, place.Library, s,
                place.Safe, place.Status);

            // 9 个技巧槽依次排在栏内；终极槽矩形不落在栏内。
            float slotX = place.Bar.X + TechniqueUiLayout.BarPad * s;
            for (int i = 0; i < TechniqueUiLayout.BarSlots; i++)
            {
                UiBox slot = new UiBox(slotX, place.Bar.Y + TechniqueUiLayout.BarPad * s,
                    TechniqueUiLayout.BarSlot * s, TechniqueUiLayout.BarSlot * s);
                Assert.False(button.Overlaps(slot, 0.01f), "终极槽与第 " + (i + 1) + " 个技巧槽重叠");
                slotX += (TechniqueUiLayout.BarSlot + TechniqueUiLayout.BarGap) * s;
            }
        }
    }
}
#endif
