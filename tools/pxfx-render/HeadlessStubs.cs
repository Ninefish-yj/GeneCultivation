namespace Code.UI
{
    /// <summary>pxfx-render 离屏渲染桩：无 Unity 运行时，模组根目录返回 null，FindDir 回退到程序集/工作目录。</summary>
    internal static class GeneIconCache
    {
        public static string GetModRoot() { return null; }
    }
}
