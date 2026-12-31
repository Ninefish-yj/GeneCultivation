#if UNIT_TESTS
using System;
using System.Collections.Generic;
using System.IO;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>
    /// 回归守卫：新建世界不得自动从跨存档神系回归池抽取旧档真神（PantheonInjectionPatch 已删除）。
    /// 手动入口（ReturnGodToWorld / 圣所 / 念诵神名）保留。
    /// 说明：测试工程不引用 WorldBox 运行时，无法真跑 finishMakingWorld，
    /// 这里以源码守卫断言"Harmony 钩子不存在 + 手动入口仍在"。
    /// </summary>
    public class PantheonInjectionGuardTests
    {
        private static string RepoRoot([System.Runtime.CompilerServices.CallerFilePath] string pSource = null)
        {
            if (!string.IsNullOrEmpty(pSource))
            {
                string fromSource = Path.GetFullPath(Path.Combine(Path.GetDirectoryName(pSource) ?? "", "..", ".."));
                if (File.Exists(Path.Combine(fromSource, "ModClass.cs"))) return fromSource;
            }
            string dir = AppContext.BaseDirectory;
            for (int i = 0; i < 12 && !string.IsNullOrEmpty(dir); i++)
            {
                if (Directory.Exists(Path.Combine(dir, "Code")) && File.Exists(Path.Combine(dir, "ModClass.cs"))) return dir;
                dir = Path.GetDirectoryName(dir.TrimEnd(Path.DirectorySeparatorChar));
            }
            return null;
        }

        [Fact]
        public void No_Harmony_Patch_Hooks_FinishMakingWorld()
        {
            string root = RepoRoot();
            Assert.NotNull(root);
            var offenders = new List<string>();
            foreach (string file in Directory.GetFiles(Path.Combine(root, "Code"), "*.cs", SearchOption.AllDirectories))
            {
                string src = File.ReadAllText(file);
                if (src.Contains("finishMakingWorld")) offenders.Add(Path.GetRelativePath(root, file));
            }
            Assert.True(offenders.Count == 0, "仍有代码挂在 finishMakingWorld 上: " + string.Join(", ", offenders));

            Assert.False(File.Exists(Path.Combine(root, "Code", "Realm", "PantheonInjectionPatch.cs")));
            string modClass = File.ReadAllText(Path.Combine(root, "ModClass.cs"));
            Assert.DoesNotContain("PantheonInjectionPatch", modClass);
        }

        [Fact]
        public void Manual_Recall_Entries_Are_Preserved()
        {
            string root = RepoRoot();
            string reinc = File.ReadAllText(Path.Combine(root, "Code", "Realm", "TrueGodManager.Reincarnation.cs"));
            Assert.Contains("ReturnGodToWorld", reinc);
            Assert.True(File.Exists(Path.Combine(root, "Code", "Realm", "PantheonSummon.cs")));
            Assert.True(File.Exists(Path.Combine(root, "Code", "Patches", "ReligionDeityRowPatch.cs")));
        }

        [Fact]
        public void New_World_Start_Is_Clean_No_Auto_Pantheon_Notification()
        {
            string root = RepoRoot();
            foreach (string file in Directory.GetFiles(Path.Combine(root, "Code"), "*.cs", SearchOption.AllDirectories))
            {
                string src = File.ReadAllText(file);
                Assert.DoesNotContain("神系回归：上代强者降临新世界", src);
            }
        }
    }
}
#endif
