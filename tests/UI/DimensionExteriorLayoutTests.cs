#if UNIT_TESTS
using System;
using System.Collections.Generic;
using Code.UI;
using Xunit;

namespace GeneCultivation.Tests
{
    public class DimensionExteriorLayoutTests
    {
        [Theory]
        [InlineData(true)]
        [InlineData(false)]
        public void MapsStayOutsideHomeAndEachOther(bool right)
        {
            var home = new UiBox(480, 90, 800, 800);
            foreach (int count in new[] { 1, 2, 3, 4, 7, 12, 13, 31, 64, 120 })
            {
                var occupied = new List<UiBox>();
                for (int i = 0; i < count; i++)
                {
                    int w = i % 2 == 0 ? 128 : 256;
                    UiBox map = DimensionExteriorLayout.Place(home, right, i, count, w, 128);
                    Assert.False(map.IsDefault);
                    Assert.True(right ? map.X > home.Right : map.Bottom < home.Y);
                    Assert.InRange(map.W / map.H, w / 128f - 0.001f, w / 128f + 0.001f);
                    foreach (UiBox other in occupied) Assert.False(map.Overlaps(other));
                    occupied.Add(map);
                }
            }
        }

        [Fact]
        public void FirstMapIsVisibleWhenZoomedOutAndFollowsTheWorld()
        {
            var home = new UiBox(576, 112, 768, 768);
            UiBox first = DimensionExteriorLayout.Place(home, true, 0, 1, 128, 128);
            Assert.InRange(first.Right, home.Right, 1920f);
            Assert.Equal(496f, first.Y + first.H / 2, 3);
            var moved = new UiBox(2 * home.X - 100, 2 * home.Y + 30, 2 * home.W, 2 * home.H);
            UiBox second = DimensionExteriorLayout.Place(moved, true, 0, 1, 128, 128);
            Assert.Equal(first.X * 2 - 100, second.X, 3);
            Assert.Equal(first.Y * 2 + 30, second.Y, 3);
            Assert.Equal(first.W * 2, second.W, 3);
        }

        [Fact]
        public void NoLayoutWithoutAValidDimension()
        {
            var home = new UiBox(0, 0, 256, 256);
            Assert.Throws<ArgumentOutOfRangeException>(() => DimensionExteriorLayout.Place(home, true, 0, 0, 128, 128));
            Assert.Throws<ArgumentException>(() => DimensionExteriorLayout.Place(home, true, 0, 1, 0, 128));
        }
    }
}
#endif
