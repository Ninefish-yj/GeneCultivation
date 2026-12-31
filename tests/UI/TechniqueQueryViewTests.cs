#if UNIT_TESTS
using System.Collections.Generic;
using Code.UI;
using Xunit;

namespace GeneCultivation.Tests.UI
{
    /// <summary>
    /// 技巧库检索视图纯映射测试：过滤后下标 → 原始条目的正确性、查询变化时光标 / 滚动收拢、
    /// 清除复位、越界安全。匹配规则本身由 CodexQueryMatcherTests 覆盖，这里只验视图编排。
    /// </summary>
    public class TechniqueQueryViewTests
    {
        private sealed class Row
        {
            public string Zh;
            public string En;
            public string Id;
            public string[] Tags;
            public Row(string zh, string en, string id, params string[] tags)
            {
                Zh = zh; En = en; Id = id; Tags = tags;
            }
        }

        private static readonly List<Row> Rows = new List<Row>
        {
            new Row("引火", "Kindle Flame", "sprite_001", "fire"),
            new Row("焚天", "Heaven Blaze", "sprite_007", "fire"),
            new Row("归墟之露", "Abyss Dew", "sprite_273", "water"),
        };

        private static TechniqueQueryView<Row> NewView()
        {
            var v = new TechniqueQueryView<Row>();
            v.BindAccessors(r => r.Zh, r => r.En, r => r.Id, r => r.Tags);
            v.SetSource(Rows);
            return v;
        }

        [Fact]
        public void EmptyQuery_KeepsSourceAndOrder()
        {
            var v = NewView();
            Assert.Equal(3, v.Count);
            Assert.Equal("引火", v.At(0).Zh);
            Assert.Equal("焚天", v.At(1).Zh);
            Assert.Equal("归墟之露", v.At(2).Zh);
            Assert.Equal(Rows, v.Source);
        }

        [Fact]
        public void Query_Filters_AndMapsFilteredIndexToSourceRow()
        {
            var v = NewView();
            v.SetQuery("焚");
            Assert.Equal(1, v.Count);
            Row hit = v.At(0);
            Assert.Equal("焚天", hit.Zh);
            Assert.Equal("sprite_007", hit.Id);

            v.SetQuery("273");
            Assert.Single(v.Filtered);
            Assert.Equal("归墟之露", v.At(0).Zh);
        }

        [Fact]
        public void SetQuery_ResetsScroll_AndClampsCursor()
        {
            var v = NewView();
            v.Cursor = 1;
            v.Scroll = 2;

            v.SetQuery("焚"); // 过滤集收缩到 1 条：光标按过滤集下标收拢到 0
            Assert.Equal(0, v.Scroll);
            Assert.Equal(0, v.Cursor);
            Assert.Equal("焚天", v.Selected.Zh);

            v.SetQuery("273"); // 原光标已不在过滤集内 → 收拢到 0
            Assert.Equal(0, v.Cursor);
            Assert.Equal(0, v.Scroll);
            Assert.Equal("归墟之露", v.Selected.Zh);
        }

        [Fact]
        public void Clear_ResetsQueryCursorScroll()
        {
            var v = NewView();
            v.SetQuery("fire");
            v.Cursor = 1;
            v.Scroll = 1;
            v.Clear();

            Assert.Equal(string.Empty, v.Query);
            Assert.Equal(3, v.Count);
            Assert.Equal(0, v.Cursor);
            Assert.Equal(0, v.Scroll);
            Assert.Equal("引火", v.Selected.Zh);
        }

        [Fact]
        public void NoMatch_EmptyView_SelectedIsDefault_AtOutOfRangeSafe()
        {
            var v = NewView();
            v.SetQuery("zzz不存在");
            Assert.True(v.IsEmpty);
            Assert.Null(v.Selected);
            Assert.Null(v.At(0));
            Assert.Null(v.At(-1));
            Assert.Null(v.At(99));
        }

        [Fact]
        public void ReplaceSource_KeepsQueryAndRebuilds()
        {
            var v = NewView();
            v.SetQuery("dew");
            Assert.Single(v.Filtered);

            v.SetSource(new List<Row>
            {
                new Row("引火", "Kindle Flame", "sprite_001", "fire"),
            });
            Assert.Equal("dew", v.Query);
            Assert.Empty(v.Filtered);
        }
    }
}
#endif
