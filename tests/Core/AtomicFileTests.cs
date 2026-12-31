#if UNIT_TESTS
using System;
using System.IO;
using System.Text.Json;
using Code.Core;
using Xunit;

namespace GeneCultivation.Tests.Core
{
    public class AtomicFileTests : IDisposable
    {
        private readonly string _dir;

        public AtomicFileTests()
        {
            _dir = Path.Combine(Path.GetTempPath(), "gc_atomic_test_" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(_dir);
        }

        public void Dispose()
        {
            try { if (Directory.Exists(_dir)) Directory.Delete(_dir, true); } catch { }
        }

        [Fact]
        public void WriteAllText_TargetMissing_CreatesFileWithoutTmpResidue()
        {
            string path = Path.Combine(_dir, "sub", "new.json");
            AtomicFile.WriteAllText(path, "{\"a\":1}");

            Assert.True(File.Exists(path));
            Assert.Equal("{\"a\":1}", File.ReadAllText(path));
            Assert.False(File.Exists(path + AtomicFile.TempSuffix));
        }

        [Fact]
        public void WriteAllText_TargetExists_OverwritesWithoutTmpResidue()
        {
            string path = Path.Combine(_dir, "old.json");
            File.WriteAllText(path, "OLD");

            AtomicFile.WriteAllText(path, "NEW");

            Assert.Equal("NEW", File.ReadAllText(path));
            Assert.False(File.Exists(path + AtomicFile.TempSuffix));
        }

        [Fact]
        public void WriteAllText_ReplaceFails_CleansTmpAndThrows()
        {
            // 目标路径是一个已存在的目录：tmp 能写成功，替换/移动阶段必然失败。
            string targetDir = Path.Combine(_dir, "target_is_dir");
            Directory.CreateDirectory(targetDir);
            string tmp = targetDir + AtomicFile.TempSuffix;

            Assert.ThrowsAny<Exception>(() => AtomicFile.WriteAllText(targetDir, "DATA"));

            Assert.False(File.Exists(tmp));
            Assert.True(Directory.Exists(targetDir));
        }

        private class OldSidecarDto
        {
            public const int CurrentSchema = 1;
            public int schema { get; set; } = CurrentSchema;
            public float BarrierIntegrity { get; set; }
        }

        [Fact]
        public void OldDto_MissingSchema_DefaultsToV1AndStaysReadable()
        {
            // 旧档 JSON 没有 schema 字段：反序列化后保持默认 1，内容字段可读。
            var oldDto = JsonSerializer.Deserialize<OldSidecarDto>("{\"BarrierIntegrity\":42.5}");

            Assert.NotNull(oldDto);
            Assert.Equal(OldSidecarDto.CurrentSchema, oldDto.schema);
            Assert.Equal(42.5f, oldDto.BarrierIntegrity);
            Assert.Equal(1, SidecarSchema.Normalize(0));
            Assert.Equal(1, SidecarSchema.Normalize(oldDto.schema));
        }

        [Fact]
        public void SchemaHelpers_NormalizeAndDetectFuture()
        {
            Assert.Equal(1, SidecarSchema.Normalize(0));
            Assert.Equal(1, SidecarSchema.Normalize(-1));
            Assert.Equal(2, SidecarSchema.Normalize(2));
            Assert.False(SidecarSchema.IsFuture(0, 1));
            Assert.False(SidecarSchema.IsFuture(1, 1));
            Assert.True(SidecarSchema.IsFuture(2, 1));
        }
    }
}
#endif