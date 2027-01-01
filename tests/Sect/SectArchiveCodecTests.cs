#if UNIT_TESTS
using System.Collections.Generic;
using System.IO;
using Code.Sect;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using Xunit;

namespace GeneCultivation.Tests.Sect
{
    public class SectArchiveCodecTests
    {
        [Fact]
        public void LegacySchemaOnlyArchiveGetsExplicitEmptyArrayOnSave()
        {
            var records = SectArchiveCodec.Decode("{\n    \"schema\": 1\n}");
            Assert.Empty(records);
            string saved = SectArchiveCodec.Encode(records);
            var root = JObject.Parse(saved);
            Assert.Equal(1, (int)root["schema"]);
            Assert.Empty(Assert.IsType<JArray>(root["archives"]));
            Assert.Empty(SectArchiveCodec.Decode(saved));
        }

        [Fact]
        public void HomeAndChildKeepIndependentListsAndAllHistoryFields()
        {
            var record = new SectArchive
            {
                Name = "2027-01-01T01:02:03Z", AncestorName = "乌明山",
                AncestorTier = 11, Breaks = 2, BreakYear = 75, DeathYear = 89
            };
            var home = SectArchiveCodec.Encode(new List<SectArchive> { record });
            var child = SectArchiveCodec.Decode("{\"schema\":1}");
            var restored = Assert.Single(SectArchiveCodec.Decode(home));
            Assert.Empty(child);
            Assert.Equal(record.Name, restored.Name);
            Assert.Equal(record.AncestorName, restored.AncestorName);
            Assert.Equal(record.AncestorTier, restored.AncestorTier);
            Assert.Equal(record.Breaks, restored.Breaks);
            Assert.Equal(record.BreakYear, restored.BreakYear);
            Assert.Equal(record.DeathYear, restored.DeathYear);
        }

        [Fact]
        public void BeforeVersioningExistingRecordsRemainReadable()
        {
            var record = Assert.Single(SectArchiveCodec.Decode("{\"archives\":[{\"Name\":\"北方\"}]}"));
            Assert.Equal("北方", record.Name);
        }

        [Theory]
        [InlineData("")]
        [InlineData("{}")]
        [InlineData("{\"schema\":0}")]
        [InlineData("{\"schema\":2}")]
        [InlineData("{\"schema\":2,\"archives\":[]}")]
        [InlineData("{\"schema\":\"1\"}")]
        [InlineData("{\"schema\":null}")]
        [InlineData("{\"schema\":1,\"unknown\":[]}")]
        [InlineData("{\"schema\":1,\"archives\":null}")]
        [InlineData("{\"schema\":1,\"archives\":{}}")]
        [InlineData("{\"schema\":1,\"archives\":[null]}")]
        [InlineData("{\"schema\":1,\"archives\":[{}]}")]
        [InlineData("{\"schema\":1,\"archives\":[{\"Name\":42}]}")]
        public void InvalidArchiveIsNeverTreatedAsEmpty(string json)
        {
            Assert.Throws<InvalidDataException>(() => SectArchiveCodec.Decode(json));
        }

        [Theory]
        [InlineData("{\"schema\":1,")]
        [InlineData("{\"schema\":2,\"schema\":1}")]
        [InlineData("{\"schema\":1}{}")]
        public void BrokenOrAmbiguousJsonIsRejected(string json)
        {
            Assert.ThrowsAny<JsonException>(() => SectArchiveCodec.Decode(json));
        }
    }
}
#endif
