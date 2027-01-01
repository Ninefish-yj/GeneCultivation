#if UNIT_TESTS
using System;
using System.Collections.Generic;
using System.Linq;
using Code.Dimension;
using Xunit;

namespace GeneCultivation.Tests
{
    public class DimensionAccretionTests
    {
        private static DimensionRleTerrainMap Plain(int width, int height, string id)
        {
            var map = new DimensionRleTerrainMap
            {
                ZonesX = width, ZonesY = height, TileIds = new List<string> { id },
                TileArray = new int[height * 64][], TileAmounts = new int[height * 64][]
            };
            for (int y = 0; y < map.HeightTiles; y++)
            {
                map.TileArray[y] = new[] { 0 };
                map.TileAmounts[y] = new[] { map.WidthTiles };
            }
            return map;
        }

        [Fact]
        public void MixedSizesKeepHomeStrideAndReturnOffsetsInFragmentOrder()
        {
            var home = Plain(3, 2, "soil_low:grass_low");
            var fragments = new[]
            {
                Plain(1, 2, "hills"), Plain(2, 1, "soil_high:jungle_high"),
                Plain(1, 1, "sand"), Plain(1, 1, "mountains")
            };
            // 同一编号在不同来源中意义不同，标记非对称位置以检查偏移和方向。
            fragments[1].TileIds.Add("shallow_waters");
            fragments[1].TileArray[13] = new[] { 0, 1, 0 };
            fragments[1].TileAmounts[13] = new[] { 91, 1, 36 };
            var merged = DimensionAccretion.Merge(home, fragments, out var rects);
            Assert.Equal((3, 4), (merged.ZonesX, merged.ZonesY));
            Assert.Equal(new[] { (0, 128), (64, 128), (64, 192), (128, 192) },
                rects.Select(r => (r.X, r.Y)).ToArray());
            var rows = DimensionRealMapRules.DecodeRows(merged, null);
            var original = new DimensionMapRect(0, 0, home.WidthTiles, home.HeightTiles);
            for (int y = 0; y < home.HeightTiles; y++)
                Assert.All(rows[y], tile => Assert.Equal(home.TileIds[0], tile));
            for (int i = 0; i < fragments.Length; i++)
            {
                var src = fragments[i];
                var rect = rects[i];
                Assert.Equal((src.WidthTiles, src.HeightTiles), (rect.Width, rect.Height));
                Assert.False(rect.Intersects(original));
                for (int j = 0; j < i; j++) Assert.False(rect.Intersects(rects[j]));
                var expected = DimensionRealMapRules.DecodeRows(src, null);
                for (int y = 0; y < rect.Height; y++)
                    Assert.Equal(expected[y], rows[y + rect.Y].Skip(rect.X).Take(rect.Width).ToArray());
            }
            Assert.DoesNotContain("deep_ocean", merged.TileIds);
        }

        [Fact]
        public void WiderFragmentUsesRightStripAndOnlyUnusedCellsBecomeOcean()
        {
            var home = Plain(2, 1, "sand");
            var fragments = new[] { Plain(1, 1, "sand"), Plain(4, 1, "soil_low:grass_low") };
            var merged = DimensionAccretion.Merge(home, fragments, out var rects);
            Assert.Equal((4, 2), (merged.ZonesX, merged.ZonesY));
            Assert.Equal((128, 0), (rects[0].X, rects[0].Y));
            Assert.Equal((0, 64), (rects[1].X, rects[1].Y));
            Assert.Equal(new[] { "sand", "deep_ocean", "soil_low:grass_low" }, merged.TileIds);
            Assert.Equal(new[] { 0, 1 }, merged.TileArray[63]);
            Assert.Equal(new[] { 192, 64 }, merged.TileAmounts[63]);
            Assert.Equal(new[] { 2 }, merged.TileArray[64]);
            Assert.Equal(new[] { 256 }, merged.TileAmounts[64]);
        }

        [Fact]
        public void EmptyBatchProducesIndependentRowsAndDeduplicatesIdenticalLayers()
        {
            var home = Plain(1, 2, "soil_low:grass_low");
            home.TileIds.Add(home.TileIds[0]);
            home.TileArray[0] = new[] { 0, 1 };
            home.TileAmounts[0] = new[] { 34, 30 };
            var merged = DimensionAccretion.Merge(home, new DimensionRleTerrainMap[0], out var rects);
            Assert.Empty(rects);
            Assert.Equal((1, 2), (merged.ZonesX, merged.ZonesY));
            Assert.Single(merged.TileIds);
            Assert.Equal(new[] { 64 }, merged.TileAmounts[0]);
            merged.TileAmounts[1][0] = 1;
            Assert.Equal(64, home.TileAmounts[1][0]);
            Assert.Equal(new[] { 34, 30 }, home.TileAmounts[0]);
        }

        [Fact]
        public void InvalidRunOrPaletteIndexCannotBleedIntoAdjacentFragment()
        {
            var home = Plain(2, 1, "sand");
            var part = Plain(1, 1, "hills");
            part.TileAmounts[63][0] = 65;
            Assert.Throws<InvalidOperationException>(() => DimensionAccretion.Merge(home, new[] { part }, out _));
            part.TileAmounts[63][0] = 64;
            part.TileArray[0][0] = 1;
            Assert.Throws<InvalidOperationException>(() => DimensionAccretion.Merge(home, new[] { part }, out _));
            Assert.Equal(new[] { "sand" }, home.TileIds);
        }

        [Fact]
        public void RejectsCombinedAreaOverflowBeforeAllocatingTileBuffers()
        {
            var home = Plain(262144, 1, "sand");
            var part = Plain(262144, 1, "hills");
            Assert.Throws<InvalidOperationException>(() => DimensionAccretion.Merge(home, new[] { part }, out _));
        }
    }
}
#endif
