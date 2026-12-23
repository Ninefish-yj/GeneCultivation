#if UNIT_TESTS
namespace Code.UI
{
    /// <summary>测试专用 GeneIconCache 桩：无 Unity 运行时，模组根目录返回 null，PxFrameBook 回退到程序集/工作目录。</summary>
    internal static class GeneIconCache
    {
        public static string GetModRoot() { return null; }
    }
}
#endif