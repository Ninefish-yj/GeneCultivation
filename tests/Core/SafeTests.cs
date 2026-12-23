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

        [Fact]
        public void Report_SuppressedCount_AppearsOnNextLog()
        {
            Safe.Reset();
            DSDebug.ClearStub();
            for (int i = 0; i < 4; i++) Safe.Report("TestBurst", new InvalidOperationException("b" + i));
            Assert.Equal(4, Safe.CountOf("TestBurst"));
            // 前 3 次逐条打；第 4 次被 300s 限流压掉，LastWarning 仍是第 3 次
            Assert.Contains("第3次", DSDebug.LastWarning);
            Safe.ExpireThrottleForTests();
            Safe.Report("TestBurst", new InvalidOperationException("b4"));
            Assert.Contains("第5次", DSDebug.LastWarning);
            Assert.Contains("累计", DSDebug.LastWarning);
        }

        [Fact]
        public void Report_PanicMode_RecoversWithSummary()
        {
            Safe.Reset();
            DSDebug.ClearStub();
            float old = Safe.PanicRecoverSec;
            Safe.PanicRecoverSec = 0f;
            try
            {
                for (int i = 0; i < 200; i++) Safe.Report("Storm", new InvalidOperationException("s"));
                Assert.True(Safe.PanicMode);
                Assert.Contains("熔断", DSDebug.LastWarning);
                Safe.Report("Storm", new InvalidOperationException("s2"));
                Assert.False(Safe.PanicMode);
                Assert.Contains("熔断解除", DSDebug.LastWarning);
            }
            finally { Safe.PanicRecoverSec = old; }
        }
    }
}
#endif
