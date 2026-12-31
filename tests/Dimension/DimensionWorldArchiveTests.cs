#if UNIT_TESTS
using System;
using System.IO;
using Code.Dimension;
using Xunit;

namespace GeneCultivation.Tests.Dimension
{
    public sealed class DimensionWorldArchiveTests : IDisposable
    {
        private readonly string _root = Directory.CreateDirectory(Path.Combine(
            Path.GetTempPath(), "GeneCultivation-Archive-" + Guid.NewGuid().ToString("N"))).FullName;

        private static readonly string[] Sidecars =
        {
            "divine_ascension_sect_archives.json", "divine_ascension_barrier.json", "divine_ascension_pioneers.json"
        };

        private string CreateWorld(string name, byte marker)
        {
            string folder = Directory.CreateDirectory(Path.Combine(_root, name)).FullName;
            foreach (var file in Sidecars) File.WriteAllText(Path.Combine(folder, file), name + file);
            File.WriteAllBytes(Path.Combine(folder, "map.wbox"), new[] { marker, (byte)1 });
            File.WriteAllBytes(Path.Combine(folder, "map_stats.s3db"), new[] { marker, (byte)2 });
            File.WriteAllBytes(Path.Combine(folder, "preview.png"), new[] { marker, (byte)3 });
            File.WriteAllBytes(Path.Combine(folder, "preview_small.png"), new[] { marker, (byte)4 });
            Directory.CreateDirectory(Path.Combine(folder, "GeneCultivationDim"));
            File.WriteAllText(Path.Combine(folder, "GeneCultivationDim", "meta.json"), name);
            return folder;
        }

        [Fact]
        public void RestoringHomeCompanionsLeavesChildSnapshotAndDimensionIndexSeparate()
        {
            string home = CreateWorld("home", 1);
            string child = CreateWorld("child", 2);
            var original = DimensionWorldArchiveIO.Capture(home, true, true);
            var away = DimensionWorldArchiveIO.Capture(child, false, true);
            DimensionWorldArchiveIO.RestoreCompanions(original, child);
            foreach (var file in Sidecars)
                Assert.Equal("home" + file, File.ReadAllText(Path.Combine(child, file)));
            Assert.Equal(new byte[] { 1, 1 }, original.Map);
            Assert.Equal(new byte[] { 2, 1 }, File.ReadAllBytes(Path.Combine(child, "map.wbox")));
            Assert.Equal(new byte[] { 1, 2 }, File.ReadAllBytes(Path.Combine(child, "map_stats.s3db")));
            Assert.Equal(new byte[] { 1, 3 }, File.ReadAllBytes(Path.Combine(child, "preview.png")));
            Assert.Equal(new byte[] { 1, 4 }, File.ReadAllBytes(Path.Combine(child, "preview_small.png")));
            Assert.Equal("child", File.ReadAllText(Path.Combine(child, "GeneCultivationDim", "meta.json")));
            Assert.Equal("child" + Sidecars[0], away.Organizations);
            Assert.Equal(new byte[] { 2, 2 }, away.Stats);
            Assert.Null(away.Preview);
            Assert.Null(away.SmallPreview);
        }

        [Fact]
        public void SavingWithoutStatisticsClearsOnlyStaleDatabaseInReusedSlot()
        {
            string home = CreateWorld("home", 1);
            string slot = CreateWorld("slot", 2);
            File.Delete(Path.Combine(home, "map_stats.s3db"));
            var snapshot = DimensionWorldArchiveIO.Capture(home, true, false);
            DimensionWorldArchiveIO.RestoreCompanions(snapshot, slot);
            Assert.False(File.Exists(Path.Combine(slot, "map_stats.s3db")));
            Assert.Equal(new byte[] { 2, 1 }, File.ReadAllBytes(Path.Combine(slot, "map.wbox")));
            Assert.Equal("home" + Sidecars[2], File.ReadAllText(Path.Combine(slot, Sidecars[2])));
        }

        [Theory]
        [InlineData("divine_ascension_sect_archives.json")]
        [InlineData("divine_ascension_barrier.json")]
        [InlineData("divine_ascension_pioneers.json")]
        [InlineData("map_stats.s3db")]
        [InlineData("preview_small.png")]
        [InlineData("map.wbox")]
        public void IncompleteCaptureIdentifiesMissingFile(string file)
        {
            string home = CreateWorld("home", 1);
            string missing = Path.Combine(home, file);
            File.Delete(missing);
            var error = Assert.Throws<FileNotFoundException>(() => DimensionWorldArchiveIO.Capture(home, true, true));
            Assert.Equal(missing, error.FileName);
        }

        public void Dispose() => Directory.Delete(_root, true);
    }
}
#endif
