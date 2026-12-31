#if UNIT_TESTS
using Code.Dimension;
using Xunit;

namespace GeneCultivation.Tests
{
    public class DimensionCameraBoundsTests
    {
        [Fact]
        public void ExteriorDoesNotShrinkTheHomeOrChangeItsTileIndices()
        {
            var b = new DimensionCameraBounds(256, 256, 400, 192);
            Assert.True(b.Extended);
            Assert.Equal((400, 256), (b.MaxX, b.MaxY));
            Assert.Equal((255, 64), b.HomeTile(320, 64));
            Assert.Equal((255, 255), b.HomeTile(401, 280));
            Assert.Equal((0, 0), b.HomeTile(-15, -1));
        }

        [Fact]
        public void SavePreservesHomeViewAndCentersExteriorView()
        {
            var b = new DimensionCameraBounds(256, 128, 544, 320);
            Assert.Equal((123.5f, 65.5f), b.SavePosition(123.5f, 65.5f));
            Assert.Equal((128f, 64f), b.SavePosition(256, 112));
            Assert.Equal((128f, 64f), b.SavePosition(310, 96));
            Assert.Equal((128f, 64f), b.SavePosition(200, 230));
        }

        [Fact]
        public void ZoomCanShowAnEntireSceneWithoutReducingTheNativeLimit()
        {
            var b = new DimensionCameraBounds(256, 256, 1200, 720);
            Assert.Equal(360f, b.ZoomLimit(281, 2));
            Assert.Equal(1200f, b.ZoomLimit(281, 0.5f));
            Assert.Equal(600f, b.ZoomLimit(600, 2));
            Assert.Equal(281f, new DimensionCameraBounds(256, 256, 0, 0).ZoomLimit(281, 0.25f));
        }
    }
}
#endif
