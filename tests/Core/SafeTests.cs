#if UNIT_TESTS
using System;
using Code.Core;
using Xunit;

namespace GeneCultivation.Tests.Core
{
    [Collection("SafeStatic")]
    public class SafeTests
    {
        [Fact]
        public void Run_SwallowsExceptionAndReportsTag()
        {
            Safe.Reset();
            DSDebug.ClearStub();
            bool ran = false;
            Safe.Run("TestMod", () => { ran = true; throw new InvalidOperationException("boom"); });
            Assert.True(ran);
            Assert.Equal(1, Safe.CountOf("TestMod"));
            Assert.Contains("TestMod", DSDebug.LastWarning);
            Assert.Contains("boom", DSDebug.LastWarning);
        }

        [Fact]
        public void RunGeneric_ReturnsValueOrFallback()
        {
            Safe.Reset();
            int ok = Safe.Run("TestGeneric", () => 42, -1);
            int fallback = Safe.Run("TestGeneric", () => { throw new InvalidOperationException("x"); }, -1);
            Assert.Equal(42, ok);
            Assert.Equal(-1, fallback);
            Assert.Equal(1, Safe.CountOf("TestGeneric"));
        }

        [Fact]
        public void Report_StrictExceptionLog_WritesBreadcrumb()
        {
            Safe.Reset();
            DSDebug.ClearStub();
            GeneCultivationConfig.StrictExceptionLog = false;
            Safe.Report("TestStrict", new InvalidOperationException("quiet"));
            Assert.Null(DSDebug.LastBreadcrumb);

            GeneCultivationConfig.StrictExceptionLog = true;
            try
            {
                Safe.Report("TestStrict", new InvalidOperationException("loud"));
                Assert.NotNull(DSDebug.LastBreadcrumb);
                Assert.Contains("TestStrict", DSDebug.LastBreadcrumb);
                Assert.Contains("loud", DSDebug.LastBreadcrumb);
            }
            finally
            {
                GeneCultivationConfig.StrictExceptionLog = false;
            }
        }

        [Fact]
        public void Report_CountsPerTag_AreTracked()
        {
            Safe.Reset();
            DSDebug.ClearStub();
            Safe.Report("TagA", new InvalidOperationException("a"));
            Safe.Report("TagA", new InvalidOperationException("a2"));
            Safe.Report("TagB", new InvalidOperationException("b"));
            Assert.Equal(2, Safe.CountOf("TagA"));
            Assert.Equal(1, Safe.CountOf("TagB"));
            Assert.Equal(0, Safe.CountOf("NoSuchTag"));
            Assert.True(Safe.Counters.ContainsKey("TagA"));
        }
    }
}
#endif
