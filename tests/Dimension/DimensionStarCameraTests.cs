#if UNIT_TESTS
using System;
using Code.Dimension;
using Xunit;

namespace GeneCultivation.Tests
{
    public class DimensionStarCameraTests
    {
        [Theory]
        [InlineData(-256, 0)]
        [InlineData(0, -160)]
        [InlineData(-256, -160)]
        public void NegativeEdgesAloneActivateTheScene(int x, int y)
        {
            var b = new DimensionCameraBounds(128, 96, x, y, 128, 96);
            Assert.True(b.Extended);
            Assert.Equal((x, y, 128, 96), (b.MinX, b.MinY, b.MaxX, b.MaxY));
            Assert.Equal((float)x, b.ClampX(x - 1));
            Assert.Equal((float)y, b.ClampY(y - 1));
            Assert.Equal(128f, b.ClampX(160));
            Assert.Equal(96f, b.ClampY(128));
        }

        [Theory]
        [InlineData(-18.25f, 43.5f, 0, 43)]
        [InlineData(80.5f, -96.5f, 80, 0)]
        [InlineData(-0.01f, -0.01f, 0, 0)]
        [InlineData(-96f, 200f, 0, 127)]
        [InlineData(400f, -96f, 255, 0)]
        public void ExteriorViewPersistsOnScreenButSavesOnlyHomeCoordinates(float x, float y, int edgeX, int edgeY)
        {
            var b = new DimensionCameraBounds(256, 128, -160, -128, 416, 256);
            Assert.Equal((x, y), (b.ClampX(x), b.ClampY(y)));
            Assert.True(b.OutsideHome(x, y));
            Assert.Equal((edgeX, edgeY), b.HomeTile((int)x, (int)y));
            Assert.Equal((128f, 64f), b.SavePosition(x, y));
            Assert.Equal((0f, 0f), b.SavePosition(0f, 0f));
            Assert.Equal((255.9f, 127.9f), b.SavePosition(255.9f, 127.9f));
        }

        [Fact]
        public void ZoomCoversWestToEastAndSouthToNorth()
        {
            var b = new DimensionCameraBounds(128, 96, -320, -192, 480, 256);
            Assert.Equal(224f, b.ZoomLimit(140, 2f));
            Assert.Equal(400f, b.ZoomLimit(140, 1f));
            Assert.Equal(800f, b.ZoomLimit(140, 0.5f));
            Assert.Equal(450f, b.ZoomLimit(450, 1f));
        }

        [Fact]
        public void InvertedSceneIsRejectedAndPartialBoundsStillContainTheWholeHome()
        {
            Assert.Throws<ArgumentException>(() => new DimensionCameraBounds(128, 128, -5, 0, -6, 128));
            Assert.Throws<ArgumentException>(() => new DimensionCameraBounds(128, 128, 0, -5, 128, -6));
            var b = new DimensionCameraBounds(128, 128, 16, 16, 64, 64);
            Assert.False(b.Extended);
            Assert.Equal((0, 0, 128, 128), (b.MinX, b.MinY, b.MaxX, b.MaxY));
        }

        [Theory]
        [InlineData(-160, 16)]
        [InlineData(16, -160)]
        [InlineData(-160, -160)]
        public void SignedWorldPlacementAndPointerFlooringAgreeAtBothEdges(int x, int y)
        {
            var rect = new DimensionMapRect(x, y, 64, 48);
            var b = new DimensionCameraBounds(128, 96, x, y, rect.Right, rect.Bottom);
            foreach (int localX in new[] { 0, rect.Width - 1 })
            foreach (int localY in new[] { 0, rect.Height - 1 })
            {
                float cx = rect.X + localX + 0.5f, cy = rect.Y + localY + 0.5f;
                int hitX = (int)Math.Floor(b.ClampX(cx)), hitY = (int)Math.Floor(b.ClampY(cy));
                Assert.True(rect.Contains(hitX, hitY));
                Assert.Equal((localX, localY), (hitX - rect.X, hitY - rect.Y));
            }
            Assert.False(rect.Contains(rect.Right, y));
            Assert.False(rect.Contains(x, rect.Bottom));
        }
    }
}
#endif
