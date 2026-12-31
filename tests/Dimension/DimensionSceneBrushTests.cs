#if UNIT_TESTS
using System.Linq;
using Code.Dimension;
using Xunit;

namespace GeneCultivation.Tests
{
    public class DimensionSceneBrushTests
    {
        [Fact]
        public void OnePressCannotPaintAnotherWorldOrHome()
        {
            var a = new DimensionMapRect(256, 0, 64, 64);
            var b = new DimensionMapRect(320, 0, 64, 64);
            var brush = new DimensionSceneBrush();
            Assert.True(brush.Capture(a, 1, true));
            Assert.False(brush.Capture(b, 2, false));
            Assert.False(brush.Capture(null, 3, false));
            Assert.True(brush.Capture(null, 4, true));
            Assert.False(brush.Capture(a, 5, false));
            Assert.True(brush.Capture(b, 6, true));
        }

        [Fact]
        public void InterruptedDragCannotJoinSeparatedPoints()
        {
            var bounds = new DimensionMapRect(64, 0, 64, 64);
            var brush = new DimensionSceneBrush();
            brush.Capture(bounds, 10, true);
            Assert.Single(brush.Stroke("sand", 0, 0, 0, true));
            brush.Capture(bounds, 11, false);
            var cells = brush.Stroke("sand", 5, 0, 0, true).ToList();
            Assert.Contains((5, 0), cells);
            Assert.Contains((2, 0), cells);
            brush.Capture(null, 12, false);
            brush.Capture(bounds, 13, false);
            Assert.Equal((10, 0), Assert.Single(brush.Stroke("sand", 10, 0, 0, true)));
            brush.Capture(bounds, 16, false);
            Assert.Equal((20, 0), Assert.Single(brush.Stroke("sand", 20, 0, 0, true)));
            brush.Capture(bounds, 17, true);
            Assert.Single(brush.Stroke("sand", 30, 0, 0, true));
            Assert.Single(brush.Stroke("hills", 40, 0, 0, true));
            Assert.Single(brush.Stroke("hills", 42, 0, 0, false));
        }

        [Theory]
        [InlineData("pit_deep_ocean", "deep_ocean")]
        [InlineData("pit_close_ocean", "close_ocean")]
        [InlineData("pit_shallow_waters", "shallow_waters")]
        [InlineData("sand", "sand")]
        [InlineData("soil_low", "soil_low")]
        [InlineData("soil_high", "soil_high")]
        [InlineData("hills", "hills")]
        [InlineData("mountains", "mountains")]
        [InlineData("summit", "summit")]
        public void NativeTileToolsWritePersistentTerrain(string tool, string expected)
        {
            Assert.Equal(expected, DimensionSceneBrush.DrawTile(tool));
            Assert.True(DimensionSceneBrush.Editable(expected));
        }

        [Fact]
        public void GrassNeedsBareSoilAndSpecialTilesRemainIntact()
        {
            Assert.Equal("soil_low:grass_low", DimensionSceneBrush.SeedGrass("soil_low"));
            Assert.Equal("soil_high:grass_high", DimensionSceneBrush.SeedGrass("soil_high"));
            Assert.Equal("deep_ocean", DimensionSceneBrush.SeedGrass("deep_ocean"));
            foreach (string id in new[] { "soil_low:wall_iron", "snow_block", "lava0", "border_water" })
            {
                Assert.False(DimensionSceneBrush.Editable(id));
                Assert.Null(DimensionSceneBrush.DrawTile(id));
                Assert.Equal(id, DimensionSceneBrush.SeedGrass(id));
            }
        }
    }
}
#endif
