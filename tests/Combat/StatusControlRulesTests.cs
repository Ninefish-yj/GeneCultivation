#if UNIT_TESTS
using System.IO;
using System.Text;
using Code.Combat;
using Xunit;

namespace GeneCultivation.Tests.Combat
{
    /// <summary>
    /// 受控状态判定纯规则 + 补丁目标守卫。
    /// 背景：StatusResistPatch 原只挂 string 重载，资产重载可绕过抗性；
    /// 现已改为挂 StatusAsset 重载（string 入口在原版内部解析资产后汇入该重载）。
    /// </summary>
    public class StatusControlRulesTests
    {
        [Theory]
        [InlineData("ds_rooted", true)]
        [InlineData("ds_rooted_extra", true)]
        [InlineData("stunned", true)]
        [InlineData("STUNNED", true)]
        [InlineData("frozen", true)]
        [InlineData("ice_frozen", true)]
        [InlineData("burning", false)]
        [InlineData("weakened", false)]
        [InlineData("slow", false)]
        [InlineData("", false)]
        [InlineData(null, false)]
        public void IsControlStatus_MatchesControlIds(string pId, bool expected)
        {
            Assert.Equal(expected, StatusControlRules.IsControlStatus(pId));
        }

        [Fact]
        public void Patch_TargetsStatusAssetOverload_NotStringOverload()
        {
            string root = RepoRoot();
            string src = File.ReadAllText(Path.Combine(root, "Code", "Combat", "StatusResistPatch.cs"), Encoding.UTF8);

            // 前缀必须挂在 StatusAsset 重载上：string 重载在原版内部解析资产后调用它，
            // 挂资产重载即可同时覆盖两条入口，且只判定一次。
            Assert.Contains("new[] { typeof(StatusAsset), typeof(float), typeof(bool) }", src);
            Assert.DoesNotContain("typeof(string)", src);
            Assert.Contains("pStatusAsset", src);
            Assert.Contains("pStatusAsset.id", src);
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
