// ============================================================
// 文件: Code/Patches/ReligionDeityRowPatch.cs
// 职责: 宗教面板「神明」行 = 真实神明；若神明已陨落且在神系回归池中，
//       点击该行 = 举行"召回仪式"，把它从回归池拉回当前世界。
//
// 原版 ReligionWindow.showStatsRows 最后一行是硬编码占位：
//   showStatRow("deity", "??", ...);   // 原版尚未实现神明机制
//
// 判定规则：
//   创建者存活：>=13 且有神名 → 神名；>=11 → 创建者名字
//   创建者已陨落：回归池里存在同名记录 → 显示其神名/名字，并支持点击召回
//   其它 → 保持原版 "??"
// 只改显示 + 主动召回，不写存档、不影响原版逻辑。
// ============================================================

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
                // 已陨落→金色（可召回）；存活→正常白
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

        /// <summary>解析神明显示文本；summonKey 非空表示可从回归池召回</summary>
        private static void ResolveDeity(Religion religion, out string text, out string summonKey)
        {
            text = null;
            summonKey = null;

            Actor creator = Code.Data.ActorLookup.ById(religion.data.creator_id);
            if (creator != null)
            {
                // v0.47.75：只要单位身上存有神名就优先显示神名（不再限定 13 阶；
                // 12 阶真神若通过回归/其他途径已有神名，也应显示神名）
                string divine = Code.Realm.RealmMechanics.GetLocalizedDivineName(creator);
                if (!string.IsNullOrEmpty(divine)) { text = divine; return; }

                int tier = Code.Data.CultivationData.GetRealmTier(creator);
                if (tier >= 11) { text = creator.getName(); return; }
                return;   // 非修炼单位：保持 ??
            }

            // 创建者已陨落：在神系回归池里按单位名找（创教时记录的是 creator_name）
            string creatorName = religion.data.creator_name;
            if (string.IsNullOrEmpty(creatorName)) return;
            var pool = Code.Realm.TrueGodManager.GetReincarnations();
            if (pool == null) return;
            for (int i = 0; i < pool.Count; i++)
            {
                var god = pool[i];
                if (god == null || !string.Equals(god.Name, creatorName, StringComparison.Ordinal)) continue;
                text = !string.IsNullOrEmpty(god.DivineName) ? god.DivineName : god.Name;
                summonKey = !string.IsNullOrEmpty(god.DivineName) ? god.DivineName : god.Name;
                return;
            }
        }

        /// <summary>召回仪式：从回归池拉回该神明并提示</summary>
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
