// ============================================================
// 单位窗·气力条宿主接入（v0.56.0）
//
// 只做两件事：找到宿主容器 + 找到模板，然后交给 QiBarHub。
// 数值、样式、可见性、清理一律不在这里写——这是与《超神机械师》
// 旧实现（两处各自建条、各自 update）的关键区别。
//
// 宿主一：UnitWindow 内的 UnitBarsElement（当前版本单位窗的条容器）
// 宿主二：SelectedUnitTab.showStatBars（旧版选中单位面板，兼容保留）
// 两者同时存在时，各挂一条但共用同一份数据，值永远一致。
// ============================================================

using System;
using System.Reflection;
using HarmonyLib;
using Code.Core;

namespace Code.UI
{
    /// <summary>宿主一：单位窗（UnitWindow）→ UnitBarsElement 容器。</summary>
    [HarmonyPatch(typeof(UnitWindow), "showStatsRows")]
    public static class UnitWindowQiBarPatch
    {
        [HarmonyPostfix]
        public static void Postfix(UnitWindow __instance)
        {
            if (!GeneCultivationConfig.EnableQiBar) return;
            try
            {
                Actor actor = UnitWindowIntegration.GetUnitActor(__instance);
                if (actor == null || !actor.isAlive()) return;

                UnitBarsElement bars = __instance.GetComponentInChildren<UnitBarsElement>(true);
                if (bars == null) return;

                // 模板传 null：由 Hub 在容器内按 mana → stamina → 任一 统一解析
                QiBarHub.AttachAndRefresh(bars, bars.transform, null, actor);
                QiBarHub.RefreshAll(actor);
            }
            catch (Exception ex)
            {
                DSDebug.Verbose("[QiBar] 单位窗接入异常: " + ex.Message);
            }
        }
    }

    /// <summary>宿主二：旧版选中单位面板 SelectedUnitTab（无此类时按 Harmony 常规跳过）。</summary>
    [HarmonyPatch(typeof(SelectedUnitTab), "showStatBars")]
    public static class SelectedUnitTabQiBarPatch
    {
        private static FieldInfo _manaField;

        [HarmonyPostfix]
        public static void Postfix(SelectedUnitTab __instance, object[] __args)
        {
            if (!GeneCultivationConfig.EnableQiBar) return;
            try
            {
                Actor actor = (__args != null && __args.Length > 0) ? __args[0] as Actor : null;
                if (actor == null || !actor.isAlive()) return;

                StatBar template = ManaTemplate(__instance);
                if (template == null || template.transform.parent == null) return;

                QiBarHub.AttachAndRefresh(__instance, template.transform.parent, template, actor);
                QiBarHub.RefreshAll(actor);
            }
            catch (Exception ex)
            {
                DSDebug.Verbose("[QiBar] 选中单位面板接入异常: " + ex.Message);
            }
        }

        /// <summary>反射 _bar_mana（消耗条样式），FieldInfo 只解析一次。</summary>
        private static StatBar ManaTemplate(SelectedUnitTab pTab)
        {
            if (pTab == null) return null;
            try
            {
                if (_manaField == null)
                {
                    _manaField = typeof(SelectedUnitTab).GetField("_bar_mana",
                        BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);
                }
                return _manaField != null ? _manaField.GetValue(pTab) as StatBar : null;
            }
            catch (Exception)
            {
                return null;
            }
        }
    }
}
