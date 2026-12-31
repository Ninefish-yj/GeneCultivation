
using System;
using System.Reflection;
using HarmonyLib;
using UnityEngine;
using Code.Core;

namespace Code.UI
{
    [HarmonyPatch(typeof(UnitWindow), nameof(UnitWindow.showStatsRows))]
    public static class UnitWindowAbilityEnergyBarPatch
    {
        private static Type _barsType;
        private static bool _typeResolved;

        [HarmonyPostfix]
        public static void Postfix(UnitWindow __instance)
        {
            if (!GeneCultivationConfig.EnableAbilityEnergyBar) return;
            try
            {
                Actor actor = UnitWindowIntegration.GetUnitActor(__instance);
                if (actor == null || !actor.isAlive()) return;

                Component bars = FindBarsElement(__instance);
                if (bars == null) return;

                AbilityEnergyBarRegistry.AttachAndRefresh(bars, bars.transform, null, actor);
                AbilityEnergyBarRegistry.RefreshAll(actor);
            }
            catch (Exception ex)
            { Code.Core.Safe.Report("AbilityEnergyBarPatc", ex); }
        }

        private static Component FindBarsElement(UnitWindow pWindow)
        {
            if (pWindow == null) return null;
            if (!_typeResolved)
            {
                _typeResolved = true;
                _barsType = AccessTools.TypeByName("UnitBarsElement");
                if (_barsType != null && !typeof(Component).IsAssignableFrom(_barsType)) _barsType = null;
            }
            if (_barsType == null) return null;
            try { return pWindow.GetComponentInChildren(_barsType, true) as Component; }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("AbilityEnergyBarPatc", __safeEx); return null; }
        }
    }

    [HarmonyPatch]
    public static class SelectedUnitTabAbilityEnergyBarPatch
    {
        private static Type _tabType;
        private static FieldInfo _manaField;

        public static bool Prepare()
        {
            _tabType = AccessTools.TypeByName("SelectedUnitTab");
            return _tabType != null;
        }

        [HarmonyTargetMethod]
        public static MethodBase TargetMethod()
        {
            if (_tabType == null) _tabType = AccessTools.TypeByName("SelectedUnitTab");
            // 字面量例外：SelectedUnitTab 是运行期通过 TypeByName 解析的原版内部类型，编译期不可见，无法 nameof。
            return _tabType == null ? null : AccessTools.Method(_tabType, "showStatBars");
        }

        [HarmonyPostfix]
        public static void Postfix(object __instance, object[] __args)
        {
            if (!GeneCultivationConfig.EnableAbilityEnergyBar) return;
            try
            {
                Component host = __instance as Component;
                if (host == null) return;

                Actor actor = (__args != null && __args.Length > 0) ? __args[0] as Actor : null;
                if (actor == null || !actor.isAlive()) return;

                StatBar template = ManaTemplate(host);
                if (template == null || template.transform.parent == null) return;

                AbilityEnergyBarRegistry.AttachAndRefresh(host, template.transform.parent, template, actor);
                AbilityEnergyBarRegistry.RefreshAll(actor);
            }
            catch (Exception ex)
            { Code.Core.Safe.Report("AbilityEnergyBarPatc", ex); }
        }

        private static StatBar ManaTemplate(Component pTab)
        {
            if (pTab == null) return null;
            try
            {
                if (_manaField == null)
                {
                    _manaField = pTab.GetType().GetField("_bar_mana",
                        BindingFlags.NonPublic | BindingFlags.Public | BindingFlags.Instance);
                }
                return _manaField != null ? _manaField.GetValue(pTab) as StatBar : null;
            }
            catch (System.Exception __safeEx)
            { Code.Core.Safe.Report("AbilityEnergyBarPatc", __safeEx); return null; }
        }
    }
}
