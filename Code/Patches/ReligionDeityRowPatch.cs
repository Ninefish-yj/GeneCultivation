// ============================================================
// 文件: Code/Patches/ReligionDeityRowPatch.cs
// 职责: 把原版宗教面板里写死的"神明 ?? "换成真实神明。
//
// 原版 ReligionWindow.showStatsRows 最后一行是硬编码占位：
//   showStatRow("deity", "??", ...);   // 原版尚未实现神明机制
//
// 我们的规则：
//   创建者境界 >= 13 且有神名 → 显示神名（本地化单名）
//   创建者境界 >= 11（登神级）→ 显示创建者本人名字
//   其它/创建者已不在/非修炼单位 → 保持原版 "??"
// 只改显示，不写存档、不影响原版逻辑。
// ============================================================

using System;
using HarmonyLib;
using UnityEngine;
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

                string deity = ResolveDeity(religion);
                if (string.IsNullOrEmpty(deity)) return;

                KeyValueField row = FindRow(__instance.transform);
                if (row == null || row.value == null) return;

                row.value.text = deity;
                // 原版占位用 dead_text（灰）；真实神明用正常文本色，便于阅读
                row.value.color = Color.white;
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Verbose("[ReligionDeity] 填充神明行失败: " + e.Message);
            }
        }

        private static string ResolveDeity(Religion religion)
        {
            Actor creator = Code.Data.ActorLookup.ById(religion.data.creator_id);
            if (creator == null) return null;   // 创建者已不在 → 保留 ??

            int tier = Code.Data.CultivationData.GetRealmTier(creator);
            if (tier >= 13)
            {
                string divine = Code.Realm.RealmMechanics.GetLocalizedDivineName(creator);
                if (!string.IsNullOrEmpty(divine)) return divine;
            }
            if (tier >= 11)
            {
                return creator.getName();
            }
            return null;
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
