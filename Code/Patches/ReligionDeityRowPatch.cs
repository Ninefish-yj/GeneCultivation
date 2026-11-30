
using System;
using HarmonyLib;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Code.Patches
{
    [HarmonyPatch(typeof(ReligionWindow), "showStatsRows")]
    internal static class ReligionDeityRowPatch
    {
        private const string DeityRowName = "[KV] deity";

        private static void Postfix(ReligionWindow __instance)
        {
            try
            {
                Religion religion = SelectedMetas.selected_religion;
                if (religion == null || __instance == null) return;

                string deity;
                string summonKey;
                ResolveDeity(religion, out deity, out summonKey);
                if (string.IsNullOrEmpty(deity)) return;

                KeyValueField row = FindRow(__instance.transform);
                if (row == null || row.value == null) return;

                row.value.text = deity;
                row.value.color = string.IsNullOrEmpty(summonKey) ? Color.white : new Color(1f, 0.85f, 0.35f);

                if (!string.IsNullOrEmpty(summonKey))
                {
                    string key = summonKey;
                    string relName = religion.name;
                    row.on_click_value = new UnityAction(() => PerformRecallRitual(key, relName));
                }
                else
                {
                    row.on_click_value = null;
                }
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[ReligionDeity] 填充神明行失败: " + e.Message);
            }
        }

        private static void ResolveDeity(Religion religion, out string text, out string summonKey)
        {
            text = Code.Realm.ReligionDeityResolver.ResolveDeityName(religion, out summonKey);
        }

        private static void PerformRecallRitual(string summonKey, string religionName)
        {
            try
            {
                if (Code.Core.Safe.PanicMode) return;
                var returned = Code.Realm.TrueGodManager.TrySummonGodByName(summonKey);
                if (returned != null)
                {
                    Code.Core.DSNotificationManager.NotifyMajor(
                        "召回仪式",
                        "「" + (string.IsNullOrEmpty(religionName) ? "宗教" : religionName) + "」举行召回仪式，" +
                        "上代强者「" + returned.Name + "」自回归池应召降临！");
                    Code.Core.DSDebug.Warning("[ReligionDeity] 召回成功: " + returned.Name);
                }
                else
                {
                    Code.Core.DSNotificationManager.NotifyInfo("召回仪式失败：该神明不在回归池中（或已在世间）。");
                }
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Warning("[ReligionDeity] 召回仪式异常: " + e.Message);
            }
        }

        private static KeyValueField FindRow(Transform root)
        {
            KeyValueField[] rows = root.GetComponentsInChildren<KeyValueField>(true);
            for (int i = 0; i < rows.Length; i++)
            {
                if (rows[i] != null && rows[i].gameObject.name == DeityRowName) return rows[i];
            }
            return null;
        }
    }
}
