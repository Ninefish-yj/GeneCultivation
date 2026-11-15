// ============================================================
// 文件: Code/UI/UnitAvatarBoostPanel.cs
// 职责: 把"基因加成"作为**原版统计行**显示在单位窗口（走 StatsWindow.showStatRow）。
// 说明: v0.47.44 起不再自绘面板——原版行自带图标、字号、配色与 tooltip 挂点；
//       旧的自定义面板节点（DS_AvatarBoostPanel / _v2）在显示时销毁，避免残留。
// ============================================================

using System;
using UnityEngine;
using Code.Core;
using Code.Realm;

namespace Code.UI
{
    /// <summary>单位窗口·基因加成（原版统计行样式）</summary>
    [HarmonyLib.HarmonyPatch(typeof(UnitWindow), "showStatsRows")]
    public static class UnitAvatarBoostPanel
    {
        private const string LegacyPanelA = "DS_AvatarBoostPanel";
        private const string LegacyPanelB = "DS_AvatarBoostPanel_v2";

        /// <summary>只有「遗传学」页签激活时才追加这些行</summary>
        private static bool _tabActive;

        [HarmonyLib.HarmonyPostfix]
        public static void Postfix(UnitWindow __instance)
        {
            try
            {
                if (__instance == null) return;
                CleanupLegacyNodes(__instance);
                if (!_tabActive) return;

                Actor actor = UnitWindowIntegration.GetUnitActor(__instance);
                if (actor == null || !actor.isAlive()) return;
                if (Data.CultivationData.GetRealmTier(actor) <= 0) return;

                AddRow(__instance, "基因·攻击加成", GeneExpressionSystem.GetIndividualEffectSum(actor, GeneEffectType.AttackBonus), "iconAttackRate");
                AddRow(__instance, "基因·防御加成", GeneExpressionSystem.GetIndividualEffectSum(actor, GeneEffectType.DefenseBonus), "iconArmyDefenders");
                AddRow(__instance, "基因·速度加成", GeneExpressionSystem.GetIndividualEffectSum(actor, GeneEffectType.SpeedBonus), null);
                AddRow(__instance, "基因·生命加成", GeneExpressionSystem.GetIndividualEffectSum(actor, GeneEffectType.HealthBonus), "iconHealth");
                AddRow(__instance, "基因·能量加成", GeneExpressionSystem.GetIndividualEffectSum(actor, GeneEffectType.EnergyMaxBonus), null);
            }
            catch (Exception e)
            {
                DSDebug.Warning("[GeneCultivation] 基因加成行异常: " + e.Message);
            }
        }

        /// <summary>页签激活态同步（切到遗传学页时才显示这些行）</summary>
        public static void SetTabActive(UnitWindow window, bool active)
        {
            _tabActive = active;
            try
            {
                if (window != null && active)
                {
                    // 手动刷新一次统计行（页签切换后原版不一定重跑 showStatsRows）
                    var mi = typeof(UnitWindow).GetMethod("showStatsRows",
                        System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic);
                    mi?.Invoke(window, null);
                }
            }
            catch (Exception) { }
        }

        /// <summary>按原版行样式追加一行（icon 不存在时原版会自动隐藏图标）</summary>
        private static void AddRow(UnitWindow window, string label, float value, string iconPath)
        {
            try
            {
                string text = (value > 0.0005f ? "+" : "") + (value * 100f).ToString("F0") + "%";
                window.showStatRow(label, text, MetaType.None, -1L, iconPath);
            }
            catch (Exception) { }
        }

        /// <summary>销毁旧版本自绘面板（热重载/旧存档残留）</summary>
        private static void CleanupLegacyNodes(UnitWindow window)
        {
            try
            {
                var all = window.GetComponentsInChildren<Transform>(true);
                for (int i = 0; i < all.Length; i++)
                {
                    var tr = all[i];
                    if (tr == null) continue;
                    if (tr.name == LegacyPanelA || tr.name == LegacyPanelB)
                    {
                        UnityEngine.Object.Destroy(tr.gameObject);
                    }
                }
            }
            catch (Exception) { }
        }
    }

    /// <summary>页签切换钩子</summary>
    [HarmonyLib.HarmonyPatch(typeof(WindowMetaTabButtonsContainer), "startTabAction")]
    public static class UnitAvatarBoostPanelTabSyncPatch
    {
        [HarmonyLib.HarmonyPostfix]
        public static void Postfix(WindowMetaTabButtonsContainer __instance, WindowMetaTab pTab)
        {
            try
            {
                if (__instance == null) return;
                var window = __instance.GetComponentInParent<UnitWindow>();
                if (window == null) return;
                UnitAvatarBoostPanel.SetTabActive(window, pTab != null && pTab.name == UnitGeneTab.TabName);
            }
            catch { }
        }
    }
}
