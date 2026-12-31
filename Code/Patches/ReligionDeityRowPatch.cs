
using System;
using HarmonyLib;
using UnityEngine;
using UnityEngine.Events;

namespace Code.Patches
{
	/// <summary>
	/// 宗教窗口「[KV] deity」行：显示信仰对象，并在条件满足时可点击发起神名念诵。
	/// 条件逐项评估由 <see cref="Code.Realm.PantheonRitual"/> 负责，仪式流程由
	/// <see cref="Code.Realm.PantheonRiteService"/> 负责，本补丁只做 UI 接线。
	/// </summary>
	[HarmonyPatch(typeof(ReligionWindow), nameof(ReligionWindow.showStatsRows))]
	internal static class ReligionDeityRowPatch
	{
		private const string DeityRowName = "[KV] deity";

		/// <summary>
		/// 原回调登记表：接管前先记下原版 / 其他模组挂的回调，包装时先跑原回调再跑念诵；
		/// 不可点击时恢复原回调，不再无条件置空。
		/// </summary>
		private static readonly DeityRowCallbackRegistry _callbacks = new DeityRowCallbackRegistry();

		private static void Postfix(ReligionWindow __instance)
		{
			try
			{
				Religion religion = SelectedMetas.selected_religion;
				if (religion == null || __instance == null) return;

				Code.Realm.TrueGodManager.TrueGodData god =
					Code.Realm.ReligionDeityResolver.ResolveDeity(religion, out string deity);
				if (string.IsNullOrEmpty(deity)) return;

				KeyValueField row = FindRow(__instance.transform);
				if (row == null || row.value == null) return;

				bool clickable = false;
				string statusSuffix = "";
				if (god != null)
				{
					var assessment = Code.Realm.PantheonRitual.Evaluate(religion, god);
					clickable = assessment.AllConditionsMet;
					statusSuffix = BuildStatusSuffix(assessment);
				}

				row.value.text = string.IsNullOrEmpty(statusSuffix) ? deity : deity + statusSuffix;
				row.value.color = clickable ? new Color(1f, 0.85f, 0.35f) : Color.white;

				if (clickable)
				{
					Code.Realm.TrueGodManager.TrueGodData godRef = god;
					UnityAction original = _callbacks.RecordOriginal(row, row.on_click_value);
					row.on_click_value = new UnityAction(() =>
					{
						if (original != null) original.Invoke();
						PerformRecallRitual(religion, godRef);
					});
				}
				else
				{
					// 恢复接管前记录的原回调；从未接管过时为 null，不抹掉其他来源已挂的回调。
					row.on_click_value = _callbacks.Restore<UnityAction>(row);
				}
			}
			catch (Exception e)
			{ Code.Core.Safe.Report("ReligionDeityRowPatc", e); }
		}

		/// <summary>在行名后附加简短状态（已在世 / 冷却中 / 暂不可念诵）。</summary>
		private static string BuildStatusSuffix(Code.Realm.PantheonRitual.RiteAssessment assessment)
		{
			switch (assessment.BlockReason)
			{
				case Code.Realm.PantheonRitual.RiteBlockReason.PresentInWorld:
					return "  " + Code.UI.UILocalization.Get("pantheon_row_present");
				case Code.Realm.PantheonRitual.RiteBlockReason.OnCooldown:
					return "  " + Code.UI.UILocalization.Format("pantheon_row_cooldown",
						Code.Realm.TrueGodManager.GetCooldownRemainingYears(assessment.God));
				case Code.Realm.PantheonRitual.RiteBlockReason.None:
					return "  " + Code.UI.UILocalization.Get("pantheon_row_ready");
				default:
					return "  " + Code.UI.UILocalization.Get("pantheon_row_inactive");
			}
		}

		private static void PerformRecallRitual(Religion religion, Code.Realm.TrueGodManager.TrueGodData god)
		{
			try
			{
				if (Code.Core.Safe.PanicMode) return;
				if (religion == null || god == null) return;
				Code.Realm.PantheonRiteService.RiteOutcome outcome = Code.Realm.PantheonRiteService.AttemptRite(religion, god);
				Code.Core.DSDebug.Warning($"[ReligionDeity] 念诵结果: {outcome}");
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
