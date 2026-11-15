// ============================================================
// v0.47.6：用户要求删掉单位头像旁的基因加成小面板
// 整个功能已废弃，HarmonyPatch 留空避免其他地方调用报错
// ============================================================

using System;
using UnityEngine;

namespace Code.UI
{
    /// <summary>已废弃：单位头像旁基因加成小面板（v0.47.6 删除）</summary>
    [HarmonyLib.HarmonyPatch(typeof(UnitWindow), "showStatsRows")]
    public static class UnitAvatarBoostPanel
    {
        [HarmonyLib.HarmonyPostfix]
        public static void Postfix(UnitWindow __instance)
        {
            // 已废弃，什么都不做
        }

        /// <summary>页签激活态同步（已废弃，空实现）</summary>
        public static void SetTabActive(UnitWindow window, bool active)
        {
            // 已废弃，什么都不做
        }
    }

    /// <summary>已废弃：页签切换钩子（v0.47.6 删除）</summary>
    [HarmonyLib.HarmonyPatch(typeof(WindowMetaTabButtonsContainer), "startTabAction")]
    public static class UnitAvatarBoostPanelTabSyncPatch
    {
        [HarmonyLib.HarmonyPostfix]
        public static void Postfix(WindowMetaTabButtonsContainer __instance, WindowMetaTab pTab)
        {
            // 已废弃，什么都不做
        }
    }
}
