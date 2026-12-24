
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
            { Code.Core.Safe.Report("ReligionDeityRowPatc", e); }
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
                        Code.UI.UILocalization.Tr("召回仪式", "Recall Rite"),
                        Code.UI.UILocalization.Tr("「" + (string.IsNullOrEmpty(religionName) ? "宗教" : religionName) + "」举行召回仪式，" +
                            "上代强者「" + returned.Name + "」自回归池应召降临！",
                            "\"" + (string.IsNullOrEmpty(religionName) ? "A religion" : religionName) + "\" held a recall rite: " +
                            "ancient champion \"" + returned.Name + "\" answered from the Return Pool!"));
                    Code.Core.DSDebug.Warning("[ReligionDeity] 召回成功: " + returned.Name);
                }
                else
                {
                    Code.Core.DSNotificationManager.NotifyInfo(Code.UI.UILocalization.Tr("召回仪式失败：该神明不在回归池中（或已在世间）。", "Recall failed: this god is not in the Return Pool (or is already in the world)."));
                }
            }
            catch (Exception e)
            { Code.Core.Safe.Report("ReligionDeityRowPatc", e); }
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
