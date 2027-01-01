using HarmonyLib;

namespace Code.UI
{
    // OptionsLibrary 直接把英文传给单字符串重载。只替换该条显示文字，保留原版设置和日志。
    [HarmonyPatch(typeof(WorldTip), nameof(WorldTip.showToolbarText), new[] { typeof(string) })]
    internal static class ExperimentalModeTip
    {
        [HarmonyPrefix]
        internal static void Prefix(ref string __0)
        {
            if (__0 == "Experimental mode is enabled")
                __0 = UILocalization.Get("gc_experimental_mode_enabled");
        }
    }
}
