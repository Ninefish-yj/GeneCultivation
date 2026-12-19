#if UNIT_TESTS
namespace Code.Core
{
    /// <summary>测试专用 BootTrace 桩：Safe.Report 熔断时只记录步骤，不写文件。</summary>
    public static class BootTrace
    {
        public static string LastStep;
        public static void Step(string pTag) { LastStep = pTag; }
    }

    /// <summary>测试专用配置桩：只暴露 Safe.Report 读取的严格异常日志开关。</summary>
    public static class GeneCultivationConfig
    {
        public static bool StrictExceptionLog = false;
    }
}
#endif
