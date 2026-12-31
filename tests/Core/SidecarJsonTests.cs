#if UNIT_TESTS
using System;
using System.Collections.Generic;
using System.IO;
using System.Text.Json;
using Code.Core;
using Xunit;

namespace GeneCultivation.Tests.Core
{
    public class SidecarJsonTests : IDisposable
    {
        private readonly string _dir;

        public SidecarJsonTests()
        {
            _dir = Path.Combine(Path.GetTempPath(), "gc_sidecar_json_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_dir);
            DSDebug.ClearStub();
        }

        public void Dispose()
        {
            try { if (Directory.Exists(_dir)) Directory.Delete(_dir, true); } catch { }
        }

        private sealed class SampleDto
        {
            public int Schema { get; set; } = 1;
            public Dictionary<string, string> Names { get; set; } = new Dictionary<string, string>();
        }

        private static string Serialize(SampleDto dto) => JsonSerializer.Serialize(dto);
        private static SampleDto Deserialize(string text) => JsonSerializer.Deserialize<SampleDto>(text);

        [Fact]
        public void LoadOrRebuild_ValidFile_ReturnsContentAndKeepsFile()
        {
            string path = Path.Combine(_dir, "good.json");
            File.WriteAllText(path, "{\"Schema\":1,\"Names\":{\"a\":\"x\"},\"TotalTaken\":1}");

            var dto = SidecarJson.LoadOrRebuild(path, "Test", Deserialize, Serialize);

            Assert.NotNull(dto);
            Assert.Equal(1, dto.Schema);
            Assert.Equal("x", dto.Names["a"]);
            Assert.False(File.Exists(path + SidecarJson.CorruptSuffix));
            Assert.Null(DSDebug.LastWarning);
        }

        [Fact]
        public void LoadOrRebuild_MissingFile_NoBackup_DefaultReturned()
        {
            string path = Path.Combine(_dir, "missing.json");

            var dto = SidecarJson.LoadOrRebuild(path, "Test", Deserialize, Serialize);

            Assert.NotNull(dto);
            Assert.NotNull(dto.Names);
            Assert.False(File.Exists(path));
            Assert.False(File.Exists(path + SidecarJson.CorruptSuffix));
        }

        [Fact]
        public void LoadOrRebuild_MissingFile_WriteDefaultWhenMissing_PersistsCleanDefault()
        {
            string path = Path.Combine(_dir, "missing_write.json");

            var dto = SidecarJson.LoadOrRebuild(path, "Test", Deserialize, Serialize, writeDefaultWhenMissing: true);

            Assert.NotNull(dto);
            Assert.True(File.Exists(path));
            var reread = Deserialize(File.ReadAllText(path));
            Assert.NotNull(reread);
            Assert.NotNull(reread.Names);
        }

        [Fact]
        public void LoadOrRebuild_EmptyFile_BacksUpAndRebuildsClean()
        {
            string path = Path.Combine(_dir, "empty.json");
            File.WriteAllText(path, "");

            var dto = SidecarJson.LoadOrRebuild(path, "Test", Deserialize, Serialize);

            Assert.NotNull(dto);
            Assert.NotNull(dto.Names);
            string backup = path + SidecarJson.CorruptSuffix;
            Assert.True(File.Exists(backup));
            Assert.Equal("", File.ReadAllText(backup));
            // 原路径已重建为干净空表，可再读。
            var reread = Deserialize(File.ReadAllText(path));
            Assert.NotNull(reread);
            Assert.NotNull(reread.Names);
            Assert.Contains("损坏已重建", DSDebug.LastWarning);
        }

        [Fact]
        public void LoadOrRebuild_WhitespaceFile_BacksUpOriginalText()
        {
            string path = Path.Combine(_dir, "blank.json");
            const string blank = "   \r\n\t  ";
            File.WriteAllText(path, blank);

            var dto = SidecarJson.LoadOrRebuild(path, "Test", Deserialize, Serialize);

            Assert.NotNull(dto);
            Assert.Equal(blank, File.ReadAllText(path + SidecarJson.CorruptSuffix));
        }

        [Fact]
        public void LoadOrRebuild_CorruptJson_BackupKeepsBadText_RebuiltClean()
        {
            string path = Path.Combine(_dir, "corrupt.json");
            const string bad = "{ \"Names\": [unclosed, broken !!!";
            File.WriteAllText(path, bad);

            var dto = SidecarJson.LoadOrRebuild(path, "Test", Deserialize, Serialize);

            Assert.NotNull(dto);
            Assert.NotNull(dto.Names);
            string backup = path + SidecarJson.CorruptSuffix;
            Assert.True(File.Exists(backup));
            Assert.Equal(bad, File.ReadAllText(backup));
            var reread = Deserialize(File.ReadAllText(path));
            Assert.NotNull(reread);
            Assert.NotNull(reread.Names);
            Assert.Empty(reread.Names);
        }

        [Fact]
        public void LoadOrRebuild_DeserializeReturnsNull_BacksUpAndRebuilds()
        {
            string path = Path.Combine(_dir, "null_dto.json");
            File.WriteAllText(path, "{\"Schema\":1}");
            Func<string, SampleDto> deserialize = _ => null;

            var dto = SidecarJson.LoadOrRebuild(path, "Test", deserialize, Serialize);

            Assert.NotNull(dto);
            Assert.True(File.Exists(path + SidecarJson.CorruptSuffix));
        }

        [Fact]
        public void LoadOrRebuild_SecondCorruptRun_PreservesFirstBackup()
        {
            string path = Path.Combine(_dir, "repeated.json");
            const string firstBad = "{ broken #1";
            const string secondBad = "{ broken #2";
            File.WriteAllText(path, firstBad);

            SidecarJson.LoadOrRebuild(path, "Test", Deserialize, Serialize);
            File.WriteAllText(path, secondBad);
            SidecarJson.LoadOrRebuild(path, "Test", Deserialize, Serialize);

            string primaryBackup = path + SidecarJson.CorruptSuffix;
            Assert.True(File.Exists(primaryBackup));
            Assert.Equal(firstBad, File.ReadAllText(primaryBackup));
            // 第二次备份带时间戳，未覆盖首份坏文件（主备份之外恰好一份时间戳备份）。
            string[] allBackups = Directory.GetFiles(_dir, Path.GetFileName(path) + SidecarJson.CorruptSuffix + "*");
            string[] timestamped = System.Array.FindAll(allBackups, f => f != primaryBackup);
            Assert.Single(timestamped);
            Assert.Equal(secondBad, File.ReadAllText(timestamped[0]));
        }

        [Fact]
        public void LoadOrRebuild_PathIsDirectory_DoesNotThrow_ReturnsDefault()
        {
            string dirAsPath = Path.Combine(_dir, "is_dir");
            Directory.CreateDirectory(dirAsPath);

            var dto = SidecarJson.LoadOrRebuild(dirAsPath, "Test", Deserialize, Serialize);

            Assert.NotNull(dto);
            Assert.NotNull(dto.Names);
        }
    }
}
#endif
