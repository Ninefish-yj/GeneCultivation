#if UNIT_TESTS
namespace Code.UI
{
    /// <summary>测试专用 UILocalization 桩：纯逻辑源文件读取语言开关时的最小实现（默认中文界面）。</summary>
    public static class UILocalization
    {
        public static string CurrentLanguage = "cz";
        public static bool IsEnglishUI = false;
        public static bool IsChinese => !IsEnglishUI;
        public static string Tr(string pZh, string pEn) => IsEnglishUI ? (pEn ?? string.Empty) : (pZh ?? string.Empty);
        public static string Get(string pKey) => pKey ?? string.Empty;
    }
}
#endif