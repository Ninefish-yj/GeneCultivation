#if UNIT_TESTS
using Code.Combat.Fx.PixelFx;
using Code.Core;
using Xunit;

namespace GeneCultivation.Tests
{
    /// <summary>
    /// 帧书缺失/损坏不得再静默：首次缺失打一条 Warning（带文件名/路径），同一本不重复刷屏。
    /// 对应实机"龙口还是旧程序龙、日志一片干净"的静默兜底问题加固。
    /// </summary>
    [Collection("SafeStatic")]
    public class PixelFxFrameBookWarnTests
    {
        [Fact]
        public void MissingBook_ReturnsEmptyAndWarnsOnce()
        {
            DSDebug.ClearStub();
            PxFrameBook.ResetCache();

            PxFrameBook b = PxFrameBook.Get("__no_such_book__");
            Assert.False(b.Ready);
            string first = DSDebug.LastWarning;
            Assert.NotNull(first);
            Assert.Contains("帧书缺失", first);
            Assert.Contains("__no_such_book__", first);

            DSDebug.ClearStub();
            PxFrameBook b2 = PxFrameBook.Get("__no_such_book__");
            Assert.False(b2.Ready);
            Assert.Null(DSDebug.LastWarning); // 去重：同一本缺书不重复警告

            PxFrameBook.ResetCache();
        }
    }
}
#endif