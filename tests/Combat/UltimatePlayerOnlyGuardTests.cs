#if UNIT_TESTS
using System;
using System.Collections.Generic;
using System.IO;
using Xunit;

namespace GeneCultivation.Tests.Combat
{
    /// <summary>
    /// E1 玩家独占守卫（2026-12-28 裁定）：终极技只由玩家操控单位手动释放。
    /// 源码守卫：战斗 AI / 选招链路不得引用 UltimateCaster；Ultimate 目录内不得读怒气（B1 不耗怒气）。
    /// API 本身保留，供后续首领战演进。测试工程不引用运行时，以源码扫描代替。
    /// </summary>
    public class UltimatePlayerOnlyGuardTests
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
        public void UltimateCaster_IsNotReferencedByCombatAi_OrAutoCastChain()
        {
            string root = RepoRoot();
            Assert.NotNull(root);
            var offenders = new List<string>();

            foreach (string file in Directory.GetFiles(Path.Combine(root, "Code", "Combat", "AI"), "*.cs", SearchOption.AllDirectories))
            {
                string src = File.ReadAllText(file);
                if (src.Contains("UltimateCaster") || src.Contains("UltimateDirector"))
                    offenders.Add(Path.GetRelativePath(root, file));
            }
            Assert.True(offenders.Count == 0, "AI 链路引用了终极技入口: " + string.Join(", ", offenders));
        }

        [Fact]
        public void UltimateCaster_OnlyWiredToPlayerUiBar()
        {
            string root = RepoRoot();
            Assert.NotNull(root);
            var wired = new List<string>();
            foreach (string file in Directory.GetFiles(Path.Combine(root, "Code"), "*.cs", SearchOption.AllDirectories))
            {
                string rel = Path.GetRelativePath(root, file);
                if (rel.Replace('\\', '/').StartsWith("Code/Combat/Moves/Ultimate/")) continue;
                if (File.ReadAllText(file).Contains("UltimateCaster"))
                    wired.Add(rel.Replace('\\', '/'));
            }
            // 接线点只有玩家 UI 的 UltimateBar；其余位置不得直接施放。
            Assert.True(wired.Count == 1, "终极技施放入口接线点: " + string.Join(", ", wired));
            Assert.Equal("Code/UI/UltimateBar.cs", wired[0]);
        }

        [Fact]
        public void UltimateFolder_DoesNotReadRageSystem_B1NoRageCost()
        {
            string root = RepoRoot();
            Assert.NotNull(root);
            var offenders = new List<string>();
            foreach (string file in Directory.GetFiles(Path.Combine(root, "Code", "Combat", "Moves", "Ultimate"), "*.cs", SearchOption.AllDirectories))
            {
                string src = File.ReadAllText(file);
                // 只查实际调用（类型限定名 / 扣减方法），注释里的「不读 RageSystem」不计。
                if (src.Contains("RageSystem.") || src.Contains("TrySpend") || src.Contains("rage"))
                    offenders.Add(Path.GetRelativePath(root, file));
            }
            Assert.True(offenders.Count == 0, "终极技读了怒气: " + string.Join(", ", offenders));
        }
    }
}
#endif
