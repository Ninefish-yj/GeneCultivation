#if UNIT_TESTS
using System;
using System.IO;
using System.IO.Compression;
using Code.Dimension;
using Xunit;

namespace GeneCultivation.Tests
{
    public class DimensionOverviewTests
    {
        private static byte[] Archive(byte[] bytes, CompressionLevel level = CompressionLevel.Optimal)
        {
            using var target = new MemoryStream();
            using (var stream = new ZLibStream(target, level, true))
                stream.Write(bytes, 0, bytes.Length);
            return target.ToArray();
        }

        [Theory]
        [InlineData(CompressionLevel.NoCompression)]
        [InlineData(CompressionLevel.Fastest)]
        [InlineData(CompressionLevel.SmallestSize)]
        public void OverviewReadsAllBlocksWithoutMutatingArchive(CompressionLevel level)
        {
            byte[] bytes = new byte[100000];
            Array.Fill(bytes, (byte)255);
            bytes[^1] = 17;
            byte[] map = Archive(bytes, level);
            var original = (byte[])map.Clone();
            using var stream = DimensionOverviewTerrain.OpenMap(map);
            Assert.False(stream.CanWrite);
            using var decoded = new MemoryStream();
            stream.CopyTo(decoded);
            Assert.Equal(bytes, decoded.ToArray());
            Assert.Equal(original, map);
        }

        [Fact]
        public void OverviewRejectsMissingOrCorruptZlibData()
        {
            Assert.Throws<InvalidDataException>(() => DimensionOverviewTerrain.OpenMap(null));
            Assert.Throws<InvalidDataException>(() => DimensionOverviewTerrain.OpenMap(Archive(Array.Empty<byte>())));
            byte[] map = Archive(new byte[] { 123, 125 });
            Assert.Throws<InvalidDataException>(() => DimensionOverviewTerrain.OpenMap(map[..5]));
            map[1] ^= 1;
            Assert.Throws<InvalidDataException>(() => DimensionOverviewTerrain.OpenMap(map));
            map[1] ^= 1;
            map[^1] ^= 1;
            Assert.Throws<InvalidDataException>(() => DimensionOverviewTerrain.OpenMap(map));
        }
    }
}
#endif
