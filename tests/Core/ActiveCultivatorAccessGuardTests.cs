#if UNIT_TESTS
using System;
using System.IO;
using System.Text;
using Xunit;

namespace GeneCultivation.Tests.Core
{
    /// <summary>
    /// 年度活跃超能者访问守卫（纯源码扫描，不依赖 Unity / WorldBox）：
    ///   1. <see cref="Code.Realm.TitleSuffixManager.OnAnnualTick"/> 与 DisasterManager.Visuals 不再反射读私有
    ///      <c>_activeCultivatorIds</c>，改走公开 <see cref="Code.Core.AnnualTickManager.GetActiveCultivatorIds()"/>。
    ///   2. SectEvents 招徒候选空间每年度 tick 构建一次（不再逐组织扫全图）；互助/招徒成员列表缓存一次。
    ///   3. SectManager.FindRecruits 单遍收集候选（旧两遍合并为一遍）。
    /// </summary>
    public class ActiveCultivatorAccessGuardTests
    {
        [Fact]
        public void TitleSuffixManager_UsesPublicActiveIds_NoReflectionField()
        {
            string src = ReadSource(Path.Combine("Code", "Realm", "TitleSuffixManager.cs"));
            Assert.DoesNotContain("_activeCultivatorIds", src);
            Assert.DoesNotContain("BindingFlags", src);
            Assert.Contains("AnnualTickManager.GetActiveCultivatorIds()", src);
        }

        [Fact]
        public void DisasterVisuals_UsesPublicActiveIds_NoReflectionField()
        {
            string src = ReadSource(Path.Combine("Code", "Disaster", "DisasterManager.Visuals.cs"));
            Assert.DoesNotContain("_activeCultivatorIds", src);
            Assert.DoesNotContain("BindingFlags", src);
            Assert.Contains("AnnualTickManager.GetActiveCultivatorIds()", src);
        }

        [Fact]
        public void EventHooks_UsesPublicActiveIds_NoReflectionField()
        {
            string src = ReadSource(Path.Combine("Code", "Events", "EventHooks.cs"));
            Assert.DoesNotContain("_activeCultivatorIds", src);
            Assert.Contains("AnnualTickManager.GetActiveCultivatorIds()", src);
        }

        [Fact]
        public void RecruitEvents_CandidatesBuiltOnce_OutsideSectLoop()
        {
            string src = ReadSource(Path.Combine("Code", "Sect", "SectEvents.cs"));
            string recruit = MethodBody(src, "RecruitEvents");
            // 候选列表只在组织遍历之前构建一次；组织循环内不得再扫 units_only_alive。
            Assert.Equal(1, CountOccurrences(recruit, "units_only_alive"));
            Assert.Contains("candidates", recruit);
        }

        [Fact]
        public void AidEvents_MembersCachedOnce_PerSect()
        {
            string src = ReadSource(Path.Combine("Code", "Sect", "SectEvents.cs"));
            string aid = MethodBody(src, "AidEvents");
            // 成员列表在高/低配对之前缓存一次，不再逐配对 FindActor。
            Assert.Contains("members.Add", aid);
            Assert.DoesNotContain("FindActor(lowId)", aid);
        }

        [Fact]
        public void FindRecruits_SinglePass_OneUnitsEnumeration()
        {
            string src = ReadSource(Path.Combine("Code", "Sect", "SectManager.cs"));
            string body = MethodBody(src, "FindRecruits");
            Assert.Equal(1, CountOccurrences(body, "units_only_alive"));
        }

        #region 基础设施

        private static string ReadSource(string relPath)
        {
            string path = Path.Combine(RepoRoot(), relPath);
            return File.ReadAllText(path, Encoding.UTF8);
        }

        private static string RepoRoot()
        {
            DirectoryInfo dir = new DirectoryInfo(AppContext.BaseDirectory);
            while (dir != null)
            {
                if (File.Exists(Path.Combine(dir.FullName, "Code", "Sect", "SectEvents.cs"))) return dir.FullName;
                dir = dir.Parent;
            }
            throw new DirectoryNotFoundException("repo root");
        }

        private static int CountOccurrences(string src, string needle)
        {
            int count = 0, idx = 0;
            while ((idx = src.IndexOf(needle, idx, StringComparison.Ordinal)) >= 0)
            {
                count++;
                idx += needle.Length;
            }
            return count;
        }

        private static string MethodBody(string src, string methodName)
        {
            System.Text.RegularExpressions.Regex rx = new System.Text.RegularExpressions.Regex(
                @"(?:[A-Za-z_][\w<>\[\],\.\?]*\s+)+" + System.Text.RegularExpressions.Regex.Escape(methodName) + @"\s*\(");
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
