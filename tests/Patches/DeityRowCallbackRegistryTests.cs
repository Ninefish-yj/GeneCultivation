#if UNIT_TESTS
using System;
using System.IO;
using System.Text;
using Code.Patches;
using Xunit;

namespace GeneCultivation.Tests.Patches
{
    /// <summary>
    /// 神格行回调注册表纯逻辑测试：原回调保留 / 包装 / 恢复 / 防嵌套。
    /// 背景：ReligionDeityRowPatch 原先不可点击时把 on_click_value 置空，抹掉原版 / 其他模组回调；
    /// 现由注册表在接管前记录原回调，包装时先跑原回调，不可点击时恢复。
    /// </summary>
    public class DeityRowCallbackRegistryTests
    {
        private sealed class Row { }

        [Fact]
        public void NullOriginal_NeverTracked_RestoreReturnsNull()
        {
            var reg = new DeityRowCallbackRegistry();
            var row = new Row();
            Assert.False(reg.IsTracked(row));
            Assert.Null(reg.Restore<Action>(row));
        }

        [Fact]
        public void TakeOver_RecordsOriginal_WrapperInvokesOriginalOnce()
        {
            var reg = new DeityRowCallbackRegistry();
            var row = new Row();
            int originalCalls = 0;
            int ritualCalls = 0;
            Action original = () => originalCalls++;

            Action recorded = reg.RecordOriginal(row, original);
            Assert.Same(original, recorded);

            Action wrapper = () =>
            {
                if (recorded != null) recorded.Invoke();
                ritualCalls++;
            };
            wrapper();

            Assert.Equal(1, originalCalls);
            Assert.Equal(1, ritualCalls);
        }

        [Fact]
        public void Restore_AfterTakeOver_ReturnsOriginal_AndUntracks()
        {
            var reg = new DeityRowCallbackRegistry();
            var row = new Row();
            Action original = () => { };
            reg.RecordOriginal(row, original);
            Assert.True(reg.IsTracked(row));

            Action restored = reg.Restore<Action>(row);
            Assert.Same(original, restored);
            Assert.False(reg.IsTracked(row));
            Assert.Null(reg.Restore<Action>(row));
        }

        [Fact]
        public void RepeatTakeOver_DoesNotTreatWrapperAsOriginal_NoNesting()
        {
            var reg = new DeityRowCallbackRegistry();
            var row = new Row();
            int originalCalls = 0;
            Action original = () => originalCalls++;

            Action first = reg.RecordOriginal(row, original);
            Action wrapper1 = () => first.Invoke();

            // 第二次 Postfix 仍处于可点击：当前回调已是 wrapper1，登记表不得把它记成原回调。
            Action second = reg.RecordOriginal(row, wrapper1);
            Assert.Same(original, second);
            Action wrapper2 = () => second.Invoke();

            wrapper2();
            Assert.Equal(1, originalCalls);
        }

        [Fact]
        public void Guard_PatchDoesNotClearCallbackUnconditionally()
        {
            string root = RepoRoot();
            string src = File.ReadAllText(
                Path.Combine(root, "Code", "Patches", "ReligionDeityRowPatch.cs"), Encoding.UTF8);

            Assert.DoesNotContain("on_click_value = null;", src);
            Assert.Contains("RecordOriginal", src);
            Assert.Contains("Restore<UnityAction>", src);
        }

        private static string RepoRoot([System.Runtime.CompilerServices.CallerFilePath] string pSource = null)
        {
            if (!string.IsNullOrEmpty(pSource))
            {
                string fromSource = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(pSource) ?? "", "..", ".."));
                if (File.Exists(Path.Combine(fromSource, "ModClass.cs"))) return fromSource;
            }
            string dir = System.AppContext.BaseDirectory;
            for (int i = 0; i < 12 && !string.IsNullOrEmpty(dir); i++)
            {
                if (Directory.Exists(Path.Combine(dir, "Code")) && File.Exists(Path.Combine(dir, "ModClass.cs"))) return dir;
                dir = Path.GetDirectoryName(dir.TrimEnd(Path.DirectorySeparatorChar));
            }
            throw new DirectoryNotFoundException("找不到仓库根（ModClass.cs）");
        }
    }
}
#endif
