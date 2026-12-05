#if UNIT_TESTS
using Code.Data;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    /// <summary>
    /// 铭文注册表（#453）纯数据查表校验：396 条按编号/中文名双索引，phrase 带卢恩串、none 留空。
    /// </summary>
    public class InscriptionRegistryTests
    {
        [Fact]
        public void Count_Is396()
        {
            Assert.Equal(396, InscriptionRegistry.Count);
        }

        [Fact]
        public void ByName_PhraseEntry_FieldsMatch()
        {
            Assert.True(InscriptionRegistry.TryGetByName("余烬复燃", out var entry));
            Assert.Equal("001", entry.Num);
            Assert.Equal("Emberkindle", entry.NameEn);
            Assert.Contains("圣火", entry.Zh);
            Assert.False(string.IsNullOrEmpty(entry.Runes));
        }

        [Fact]
        public void ByNum_MatchesSameEntry()
        {
            Assert.True(InscriptionRegistry.TryGetByNum("001", out var byNum));
            Assert.True(InscriptionRegistry.TryGetByName("余烬复燃", out var byName));
            Assert.Same(byNum, byName);
        }

        [Fact]
        public void NoneEntry_RunesEmpty()
        {
            Assert.True(InscriptionRegistry.TryGetByNum("016", out var entry));
            Assert.Equal("盐蚀", entry.Name);
            Assert.Equal("", entry.Runes);
        }

        [Theory]
        [InlineData("不存在的条目")]
        [InlineData("")]
        public void MissingName_ReturnsFalse(string pName)
        {
            Assert.False(InscriptionRegistry.TryGetByName(pName, out _));
        }

        [Fact]
        public void MissingNum_ReturnsFalse()
        {
            Assert.False(InscriptionRegistry.TryGetByNum("999", out _));
        }

        [Fact]
        public void Resolve_ByName_HitsEntry()
        {
            Assert.True(InscriptionRegistry.TryResolve("余烬复燃", "sprite_001", out var entry));
            Assert.Equal("001", entry.Num);
        }

        [Fact]
        public void Resolve_FallsBackToEntryIdNum_WhenNameMisses()
        {
            Assert.True(InscriptionRegistry.TryResolve(null, "sprite_016", out var entry));
            Assert.Equal("盐蚀", entry.Name);
            Assert.Equal("016", entry.Num);
        }

        [Theory]
        [InlineData("不存在的条目", "sprite_999")]
        [InlineData(null, null)]
        [InlineData("", "")]
        public void Resolve_Missing_ReturnsFalse(string pName, string pId)
        {
            Assert.False(InscriptionRegistry.TryResolve(pName, pId, out _));
        }
    }
}
#endif
