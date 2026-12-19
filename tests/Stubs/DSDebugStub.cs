#if UNIT_TESTS
namespace Code.Core
{
    /// <summary>测试专用 DSDebug 桩：只满足纯逻辑源文件的日志调用。</summary>
    public static class DSDebug
    {
        public static void Verbose(string message) { }
        public static void Warning(string message) { LastWarning = message; }
        public static void Error(string message) { }
        public static string LastWarning;
        public static string LastBreadcrumb;
        public static void Breadcrumb(string level, string message) { LastBreadcrumb = level + ":" + message; }
        public static void ClearStub() { LastWarning = null; LastBreadcrumb = null; }
    }
}
#endif
