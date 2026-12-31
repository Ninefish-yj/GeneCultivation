#if UNIT_TESTS
using System.Collections.Generic;
using Code.UI;
using Xunit;

namespace GeneCultivation.Tests.UI
{
    /// <summary>图鉴 / 技巧库名称检索纯规则测试：空查询全命中、中英名 / id / 标签子串、分词 AND、大小写归一、空结果。</summary>
    public class CodexQueryMatcherTests
    {
        private sealed class Row
        {
            public string NameZh;
            public string NameEn;
            public string Id;
            public string[] Tags;
            public Row(string zh, string en, string id, params string[] tags) { NameZh = zh; NameEn = en; Id = id; Tags = tags; }
        }

        private static readonly List<Row> Rows = new List<Row>
        {
            new Row("引火", "Kindle Flame", "sprite_001", "fire", "九律"),
            new Row("焚天", "Heaven Blaze", "sprite_007", "fire"),
            new Row("归墟之露", "Abyss Dew", "sprite_273", "water"),
            new Row("熔骨横扫", "Bone Sweep", "sprite_042", "fire", "melee"),
        };

        [Fact]
        public void EmptyQuery_MatchesAll()
        {
            Assert.Equal(4, CodexQueryMatcher.Filter(Rows, r => r.NameZh, r => r.NameEn, r => r.Id, r => r.Tags, "").Count);
            Assert.Equal(4, CodexQueryMatcher.Filter(Rows, r => r.NameZh, r => r.NameEn, r => r.Id, r => r.Tags, "   ").Count);
            Assert.True(CodexQueryMatcher.Matches(null, "引火", "Kindle Flame", "sprite_001"));
        }

        [Fact]
        public void ChineseName_Substring_Matches()
        {
            var hit = CodexQueryMatcher.Filter(Rows, r => r.NameZh, r => r.NameEn, r => r.Id, r => r.Tags, "焚");
            Assert.Single(hit);
            Assert.Equal("焚天", hit[0].NameZh);
        }

        [Fact]
        public void EnglishName_CaseInsensitive_Matches()
        {
            Assert.True(CodexQueryMatcher.Matches("blaze", "焚天", "Heaven Blaze", "sprite_007"));
            Assert.True(CodexQueryMatcher.Matches("heaven", "焚天", "Heaven Blaze", "sprite_007"));
            Assert.False(CodexQueryMatcher.Matches("blaze", "归墟之露", "Abyss Dew", "sprite_273"));
        }

        [Fact]
        public void Id_Matches()
        {
            var hit = CodexQueryMatcher.Filter(Rows, r => r.NameZh, r => r.NameEn, r => r.Id, r => r.Tags, "273");
            Assert.Single(hit);
            Assert.Equal("归墟之露", hit[0].NameZh);
        }

        [Fact]
        public void Tag_Matches()
        {
            var water = CodexQueryMatcher.Filter(Rows, r => r.NameZh, r => r.NameEn, r => r.Id, r => r.Tags, "water");
            Assert.Single(water);
            Assert.Equal("归墟之露", water[0].NameZh);

            var melee = CodexQueryMatcher.Filter(Rows, r => r.NameZh, r => r.NameEn, r => r.Id, r => r.Tags, "melee");
            Assert.Single(melee);
            Assert.Equal("熔骨横扫", melee[0].NameZh);
        }

        [Fact]
        public void MultipleTokens_AllMustMatch()
        {
            // 两个词元都要在同一条目命中：fire 出现在标签，横扫出现在中文名。
            var hit = CodexQueryMatcher.Filter(Rows, r => r.NameZh, r => r.NameEn, r => r.Id, r => r.Tags, "fire 横扫");
            Assert.Single(hit);
            Assert.Equal("熔骨横扫", hit[0].NameZh);

            // fire 与 dew 不在同一条 → 空结果。
            Assert.Empty(CodexQueryMatcher.Filter(Rows, r => r.NameZh, r => r.NameEn, r => r.Id, r => r.Tags, "fire dew"));
        }

        [Fact]
        public void NoMatch_ReturnsEmpty_AndKeepsOrder()
        {
            Assert.Empty(CodexQueryMatcher.Filter(Rows, r => r.NameZh, r => r.NameEn, r => r.Id, r => r.Tags, "zzz不存在"));
            var all = CodexQueryMatcher.Filter(Rows, r => r.NameZh, r => r.NameEn, r => r.Id, r => r.Tags, "");
            Assert.Equal("引火", all[0].NameZh);
            Assert.Equal("熔骨横扫", all[3].NameZh);
        }

        [Fact]
        public void Normalize_TrimsAndFoldsWhitespace()
        {
            Assert.Equal("kindle flame", CodexQueryMatcher.Normalize("  Kindle   Flame "));
            Assert.Equal("", CodexQueryMatcher.Normalize(null));
            Assert.Equal("", CodexQueryMatcher.Normalize("   "));
        }
    }
}
#endif
