#if UNIT_TESTS
using System;
using System.IO;
using System.Text;
using Code.UI;
using Xunit;

namespace GeneCultivation.Tests.UI
{
    /// <summary>
    /// 超能树布局缓存判定（纯逻辑）+ 源码守卫：
    ///   1. 签名逐字段比较：任一影响布局的状态变化才判定需要重建；相同签名不重建。
    ///   2. <c>DoGUI()</c> 不再无条件 <c>BuildNodes()</c> 清空重建，改走 <c>EnsureLayout()</c> 签名比对；
    ///      节点/连线清空只发生在 <c>BuildNodes()</c> 内。
    ///   3. 影响布局的状态改动处（换视图/展开系/分支/换超能）都调用 <c>InvalidateLayout()</c> 置脏。
    /// </summary>
    public class AbilityTreeLayoutCacheTests
    {
        private static AbilityTreeLayoutSignature BaseSig()
        {
            return new AbilityTreeLayoutSignature
            {
                ActorId = 12345L,
                AbilityId = "ability_fire_007",
                Stage = 2,
                PathMode = true,
                OpenBits = AbilityTreeLayoutCache.EncodeOpen(new[] { false, true, false, false, false, false, false, false, false, false, false, false }),
                OpenBranch = "1:fire",
                English = false
            };
        }

        [Fact]
        public void EncodeOpen_SetsPerIndexBits()
        {
            Assert.Equal(0L, AbilityTreeLayoutCache.EncodeOpen(null));
            Assert.Equal(0L, AbilityTreeLayoutCache.EncodeOpen(new bool[12]));
            long bits = AbilityTreeLayoutCache.EncodeOpen(new[] { true, false, true });
            Assert.Equal(1L | (1L << 2), bits);
            // 位掩码与第 3 系展开一致
            long third = AbilityTreeLayoutCache.EncodeOpen(new[] { false, false, true });
            Assert.Equal(1L << 2, third);
        }

        [Fact]
        public void NeedsRebuild_SameSignature_DoesNotRebuild()
        {
            Assert.False(AbilityTreeLayoutCache.NeedsRebuild(BaseSig(), BaseSig()));
        }

        [Fact]
        public void NeedsRebuild_AnyFieldDiffers_Rebuilds()
        {
            var b = BaseSig();

            var actor = BaseSig(); actor.ActorId = 999L;
            Assert.True(AbilityTreeLayoutCache.NeedsRebuild(b, actor));

            var ability = BaseSig(); ability.AbilityId = "ability_water_012";
            Assert.True(AbilityTreeLayoutCache.NeedsRebuild(b, ability));

            var stage = BaseSig(); stage.Stage = 3;
            Assert.True(AbilityTreeLayoutCache.NeedsRebuild(b, stage));

            var path = BaseSig(); path.PathMode = false;
            Assert.True(AbilityTreeLayoutCache.NeedsRebuild(b, path));

            var open = BaseSig(); open.OpenBits = AbilityTreeLayoutCache.EncodeOpen(new[] { true, false, false });
            Assert.True(AbilityTreeLayoutCache.NeedsRebuild(b, open));

            var branch = BaseSig(); branch.OpenBranch = "";
            Assert.True(AbilityTreeLayoutCache.NeedsRebuild(b, branch));

            var lang = BaseSig(); lang.English = true;
            Assert.True(AbilityTreeLayoutCache.NeedsRebuild(b, lang));
        }

        [Fact]
        public void Guard_DoGUI_RoutesThroughEnsureLayout_NotUnconditionalBuild()
        {
            string core = ReadSource("AbilityTreeWindow.Core.cs");
            string doGui = MethodBody(core, "DoGUI");
            // 绘制入口只走缓存比对，不直接清空重建。
            Assert.Contains("EnsureLayout();", doGui);
            Assert.DoesNotContain("BuildNodes();", doGui);

            string ensure = MethodBody(core, "EnsureLayout");
            Assert.Contains("AbilityTreeLayoutCache.NeedsRebuild", ensure);
            Assert.Contains("BuildNodes();", ensure);
        }

        [Fact]
        public void Guard_ClearNodesAndEdges_OnlyInsideBuildNodes()
        {
            string tree = ReadSource("AbilityTreeWindow.Tree.cs");
            string build = MethodBody(tree, "BuildNodes");
            Assert.Contains("_nodes.Clear();", build);
            Assert.Contains("_edges.Clear();", build);

            // 除 BuildNodes 外，其它文件与方法体不得再直接清空节点/连线列表。
            string rest = tree.Replace(build, string.Empty);
            Assert.DoesNotContain("_nodes.Clear();", rest);
            Assert.DoesNotContain("_edges.Clear();", rest);
        }

        [Theory]
        [InlineData("AbilityTreeWindow.Tree.cs", "OpenOnly")]
        [InlineData("AbilityTreeWindow.Tree.cs", "ToggleBranch")]
        [InlineData("AbilityTreeWindow.Shell.cs", "SetPathMode")]
        [InlineData("AbilityTreeWindow.Shell.cs", "SetFullMap")]
        [InlineData("AbilityTreeWindow.Shell.cs", "TrySwitchAbility")]
        [InlineData("AbilityTreeWindow.Shell.cs", "BackAbility")]
        [InlineData("AbilityTreeWindow.Shell.cs", "OnSeriesClicked")]
        public void Guard_StateMutators_InvalidateLayout(string file, string method)
        {
            string src = ReadSource(file);
            string body = MethodBody(src, method);
            Assert.Contains("InvalidateLayout();", body);
        }

        #region 基础设施

        private static string ReadSource(string fileName)
        {
            string path = Path.Combine(RepoRoot(), "Code", "UI", fileName);
            return File.ReadAllText(path, Encoding.UTF8);
        }

        private static string RepoRoot()
        {
            DirectoryInfo dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                if (File.Exists(Path.Combine(dir.FullName, "Code", "UI", "UIScale.cs"))) return dir.FullName;
                dir = dir.Parent;
            }
            throw new DirectoryNotFoundException("repo root");
        }

        /// <summary>取某个 private 方法的花括号配平方法体（含签名行后第一个大括号段）。</summary>
        private static string MethodBody(string src, string methodName)
        {
            System.Text.RegularExpressions.Regex rx = new System.Text.RegularExpressions.Regex(
                @"(void|bool)\s+" + System.Text.RegularExpressions.Regex.Escape(methodName) + @"\s*\(");
            var m = rx.Match(src);
            Assert.True(m.Success, "未找到方法: " + methodName);
            int sig = m.Index;
            int open = src.IndexOf('{', sig);
            Assert.True(open >= 0, "未找到方法体起始: " + methodName);
            int depth = 0;
            for (int i = open; i < src.Length; i++)
            {
                if (src[i] == '{') depth++;
                else if (src[i] == '}')
                {
                    depth--;
                    if (depth == 0) return src.Substring(sig, i - sig + 1);
                }
            }
            throw new InvalidOperationException("花括号未配平: " + methodName);
        }

        #endregion
    }
}
#endif
