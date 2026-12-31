#if UNIT_TESTS
using System.Collections.Generic;
using System.IO;
using System.Reflection;
using Code.Realm;
using Xunit;

namespace GeneCultivation.Tests.Realm
{
    /// <summary>
    /// 克隆体 custom_data 容器拷贝辅助单测：字典逐项复制、引用双向隔离、null/空安全；
    /// 反射层用同形状假容器模拟原版 CustomDataContainer&lt;T&gt;（测试工程不引用原版程序集）。
    /// </summary>
    public class MetamorphosisDataCopyTests
    {
        /// <summary>与原版 CustomDataContainer&lt;T&gt; 同形状：内部 Dictionary 字段名为 dict。</summary>
        private sealed class FakeContainer<T>
        {
            public Dictionary<string, T> dict = new Dictionary<string, T>();
        }

        private static FakeContainer<T> MakeFake<T>(params (string key, T value)[] entries)
        {
            var c = new FakeContainer<T>();
            foreach (var e in entries) c.dict[e.key] = e.value;
            return c;
        }

        // ---------- CloneDictionary ----------

        [Fact]
        public void CloneDictionary_Null_ReturnsNull()
        {
            Assert.Null(MetamorphosisDataCopy.CloneDictionary<int>(null));
        }

        [Fact]
        public void CloneDictionary_Empty_IsIndependentEmptyCopy()
        {
            var source = new Dictionary<string, int>();
            var copy = MetamorphosisDataCopy.CloneDictionary(source);
            Assert.NotNull(copy);
            Assert.Empty(copy);
            Assert.NotSame(source, copy);
        }

        [Fact]
        public void CloneDictionary_KeepsAllEntries()
        {
            var source = new Dictionary<string, int> { ["a"] = 1, ["b"] = 2, ["c"] = 3 };
            var copy = MetamorphosisDataCopy.CloneDictionary(source);
            Assert.Equal(source.Count, copy.Count);
            foreach (var kv in source) Assert.Equal(kv.Value, copy[kv.Key]);
        }

        [Fact]
        public void CloneDictionary_MutatingClone_DoesNotAffectSource()
        {
            var source = new Dictionary<string, string> { ["x"] = "1" };
            var copy = MetamorphosisDataCopy.CloneDictionary(source);
            copy["x"] = "changed";
            copy["y"] = "new";
            Assert.Equal("1", source["x"]);
            Assert.False(source.ContainsKey("y"));
        }

        [Fact]
        public void CloneDictionary_MutatingSource_DoesNotAffectClone()
        {
            var source = new Dictionary<string, float> { ["x"] = 1f };
            var copy = MetamorphosisDataCopy.CloneDictionary(source);
            source["x"] = 99f;
            source["z"] = 5f;
            Assert.Equal(1f, copy["x"], 4);
            Assert.False(copy.ContainsKey("z"));
        }

        // ---------- CloneContainer（反射层） ----------

        [Fact]
        public void CloneContainer_NullSource_ReturnsNull()
        {
            Assert.Null(MetamorphosisDataCopy.CloneContainer(null));
        }

        [Fact]
        public void CloneContainer_CopiesEntries_AndIsolatesReference()
        {
            var source = MakeFake(("a", 10), ("b", 20));
            object cloneObj = MetamorphosisDataCopy.CloneContainer(source);
            Assert.NotNull(cloneObj);
            Assert.NotSame(source, cloneObj);

            var clone = (FakeContainer<int>)cloneObj;
            Assert.Equal(10, clone.dict["a"]);
            Assert.Equal(20, clone.dict["b"]);

            clone.dict["a"] = 999;
            clone.dict["c"] = 30;
            Assert.Equal(10, source.dict["a"]);
            Assert.False(source.dict.ContainsKey("c"));
        }

        [Fact]
        public void CloneContainer_EmptyContainer_ReturnsIndependentEmptyCopy()
        {
            var source = MakeFake<int>();
            var clone = (FakeContainer<int>)MetamorphosisDataCopy.CloneContainer(source);
            Assert.NotNull(clone);
            Assert.NotSame(source, clone);
            Assert.Empty(clone.dict);
        }

        [Fact]
        public void CloneContainer_MissingDictField_ReturnsNull()
        {
            var noField = new { };
            Assert.Null(MetamorphosisDataCopy.CloneContainer(noField));
        }

        // ---------- 源码守卫：补丁不得再把父容器引用直接共享给克隆体 ----------

        [Fact]
        public void Patch_DoesNotShareParentContainerReference()
        {
            string patch = ReadPatchSource();
            // 必须走 CloneContainer 逐项复制
            Assert.Contains("MetamorphosisDataCopy.CloneContainer", patch);
            // 不得再把反射取出的源值原样 SetValue 给克隆体（共享引用写法）
            Assert.DoesNotContain("SetValue(cloneData, val)", patch);
        }

        private static string ReadPatchSource()
        {
            DirectoryInfo dir = new DirectoryInfo(Assembly.GetExecutingAssembly().Location);
            while (dir != null)
            {
                string candidate = Path.Combine(dir.FullName, "Code", "Realm", "MetamorphosisCompatPatch.cs");
                if (File.Exists(candidate)) return File.ReadAllText(candidate, System.Text.Encoding.UTF8);
                dir = dir.Parent;
            }
            throw new FileNotFoundException("找不到 MetamorphosisCompatPatch.cs");
        }
    }
}
#endif
