
using System;
using System.Collections.Generic;
using Code.UI;
using System.Reflection;
using Code.Combat;
using Code.Core;
using Code.Data;
using Code.Disaster;
using Code.Realm;
using Code.Sect;
using Code.Traits;
using UnityEngine;

namespace Code.UI
{
    public partial class AbilityCodexPanel
    {
	private void DrawTabDivine()
	{
		_genericScroll = DSTouchScroll.Handle(Code.UI.DSUIScroll.Begin(_genericScroll, GUILayout.Height(ContentHeight)), GenericScrollArea());
		DrawPageIntro(UILocalization.Get("tab_pantheon"), UILocalization.Get("library_pantheon_summary"));

		int ascendedCount = 0;
		int trueGodCount = 0;
		foreach (long activeId in GetActiveIds())
		{
			Actor val = FindActor(activeId);
			if (val == null) continue;
			int realmTier = CultivationData.GetRealmTier(val);
			if (realmTier == 12) trueGodCount++;
			if (realmTier == 13) ascendedCount++;
		}

		GUILayout.BeginVertical(CosmicWidgets.PanelStyle(), GUILayout.ExpandWidth(true));
		DrawMetricPair(string.Format(UILocalization.Get("ascended_count"), ascendedCount),
			string.Format(UILocalization.Get("truegod_count"), trueGodCount), DSUITheme.AccentGold, _currentFontSize);
		GUILayout.EndVertical();
		GUILayout.Space(SpacingMedium);

		float actionWidth = CodexCardWidth;

		// 只有在世的超神级单位可移入圣所。
		DSGUIHelper.ColoredLabel(UILocalization.Get("pantheon_living_overgods"), CosmicCanvas.Gold, _currentFontSize, FontStyle.Bold);
		GUILayout.Space(SpacingMedium);

		bool hasActiveGods = false;
		var seenGodIds = new HashSet<long>();
		foreach (long activeId in GetActiveIds())
		{
			Actor god = FindActor(activeId);
			if (god == null || CultivationData.GetRealmTier(god) < 13 || !seenGodIds.Add(god.getID())) continue;
			hasActiveGods = true;
			GUILayout.BeginVertical(CosmicWidgets.PanelStyle(), GUILayout.ExpandWidth(true));
			int godTier = CultivationData.GetRealmTier(god);
			string displayTitle = Code.Realm.TitleSuffixManager.GetDisplayTitle(god);
			if (!string.IsNullOrEmpty(displayTitle))
			{
				DSGUIHelper.ColoredLabel(displayTitle, DSUITheme.AccentGold, _currentFontSize, FontStyle.Normal,
					GUILayout.ExpandWidth(true));
				GUILayout.Space(SpacingSmall);
			}
			string baseName = Code.Realm.TitleSuffixManager.GetBaseName(god);
			GUILayout.Label(string.Format(UILocalization.Get("codex_true_god_row"), baseName, god.getAge(), UILocalization.Get("Divine_" + godTier + "_name")),
				DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true),
				GUILayout.ExpandWidth(true));
			GUILayout.Space(SpacingSmall);
			if (SizedButton(UILocalization.Get("unit_move_to_sanctuary"), _currentFontSize - 1, true, actionWidth))
			{
				try
				{
					var movedGod = Code.Realm.TrueGodManager.MoveGodToSanctuary(god);
					if (movedGod != null)
					{
						Code.Core.DSNotificationManager.NotifyInfo(UILocalization.Get("unit_move_to_sanctuary_ok"));
					}
					else
					{
						Code.Core.DSNotificationManager.NotifyInfo(UILocalization.Get("unit_move_to_sanctuary_fail"));
					}
				}
				catch (System.Exception ex) { Code.Core.Safe.Report("AbilityCodexPanel", ex); }
			}
			GUILayout.EndVertical();
			GUILayout.Space(SpacingSmall);
		}
		if (!hasActiveGods)
		{
			DSGUIHelper.ColoredLabel(UILocalization.Get("none_label"), DSUITheme.SecondaryText, _currentFontSize - 1);
			GUILayout.Space(SpacingMedium);
		}
		DrawSeparator();

		List<Code.Realm.TrueGodManager.TrueGodData> godsList = Code.Realm.TrueGodManager.GetAllTrueGods();
		DSGUIHelper.ColoredLabel(string.Format(UILocalization.Get("pantheon_sanctuary_fmt"), godsList?.Count ?? 0), CosmicCanvas.Gold, _currentFontSize, FontStyle.Bold);
		GUILayout.Space(SpacingSmall);
		DSGUIHelper.ColoredLabel(UILocalization.Get("pantheon_sanctuary_hint"), DSUITheme.SecondaryText, _currentFontSize - 2, FontStyle.Normal);
		GUILayout.Space(SpacingMedium);
		if (godsList != null && godsList.Count > 0)
		{
			foreach (Code.Realm.TrueGodManager.TrueGodData g in godsList)
			{
				GUILayout.BeginVertical(CosmicWidgets.PanelStyle(), GUILayout.ExpandWidth(true));
				GUILayout.Label(string.Format("{0}  |  {1}  |  {2}" + UILocalization.Get("codex_years"), g.Name, UILocalization.GetTierName(g.RealmTier), g.YearsLived),
					DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true),
					GUILayout.ExpandWidth(true));
				float used = 0f;
				GUILayout.Space(SpacingSmall);
				GUILayout.BeginHorizontal();
				if (FlowButton(ref used, actionWidth, UILocalization.Get("codex_spawn"), _currentFontSize - 2, true, 48f))
				{
					try
					{
						if (Code.Realm.TrueGodManager.IsGodPresentInWorld(g))
						{
							Code.Core.DSNotificationManager.NotifyInfo(UILocalization.Format("pantheon_present_notice", g.Name));
						}
						else
						{
							Actor dsPlaced = Code.Realm.TrueGodManager.SpawnTrueGod(g, "sanctuary");
							if (dsPlaced != null && dsPlaced.isAlive())
							{
								Code.Core.DSNotificationManager.NotifyInfo(UILocalization.Format("pantheon_placed_notice", g.Name));
							}
							else
							{
								Code.Core.DSNotificationManager.NotifyInfo(Code.UI.UILocalization.Get("codex_spawn_fail"));
							}
						}
					}
					catch (System.Exception dsSpawnEx)
					{ Code.Core.Safe.Report("AbilityCodexPanel", dsSpawnEx); }
				}
				if (FlowButton(ref used, actionWidth, UILocalization.Get("codex_delete"), _currentFontSize - 2, false, 48f))
				{
					Code.Realm.TrueGodManager.DeleteTrueGod(g.Name, g.OriginWorld);
				}
				GUILayout.EndHorizontal();
				GUILayout.EndVertical();
				GUILayout.Space(SpacingSmall);
			}
		}
		else
		{
			GUILayout.Label(UILocalization.Get("none_label"), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
		}
		DrawSeparator();

		List<Code.Realm.TrueGodManager.TrueGodData> reinList = Code.Realm.TrueGodManager.GetReincarnations();
		DSGUIHelper.ColoredLabel(string.Format(UILocalization.Get("pantheon_reincarnation_fmt"), reinList?.Count ?? 0), CosmicCanvas.Gold, _currentFontSize, FontStyle.Bold);
		GUILayout.Space(SpacingSmall);
		if (SizedButton(UILocalization.Get("codex_rebackfill_pool"), _currentFontSize - 1, true, actionWidth))
		{
			int backfilled = 0;
			try
			{
				if (World.world?.units?.units_only_alive != null)
				{
					foreach (var a in World.world.units.units_only_alive)
					{
						if (a == null || !a.isAlive()) continue;
						if (CultivationData.GetRealmTier(a) != 12) continue;
						Code.Realm.TrueGodManager.AutoEnshrineGod(a);
						backfilled++;
					}
				}
			}
			catch (System.Exception ex) { Code.Core.Safe.Report("AbilityCodexPanel", ex); }
			Code.Core.DSNotificationManager.NotifyInfo(string.Format(UILocalization.Get("codex_rebackfill_done"), backfilled));
		}
		GUILayout.Space(SpacingMedium);
		if (reinList != null && reinList.Count > 0)
		{
			// 面板无选定宗教：解析一个具备主持登神者的宗教用于逐项评估；点击仍走统一仪式服务。
			Religion eligibleReligion = Code.Realm.PantheonRitual.FindEligibleReligion();
			foreach (Code.Realm.TrueGodManager.TrueGodData g in reinList)
			{
				GUILayout.BeginVertical(CosmicWidgets.PanelStyle(), GUILayout.ExpandWidth(true));
				var assessment = Code.Realm.PantheonRitual.Evaluate(eligibleReligion, g);
				string godLabel = Code.Realm.TrueGodManager.GetGodDisplayName(g) + BuildReinStateSuffix(assessment);
				GUILayout.Label(string.Format("{0}  |  {1}", godLabel, UILocalization.GetTierName(g.RealmTier)),
					DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true),
					GUILayout.ExpandWidth(true));
				float used = 0f;
				GUILayout.Space(SpacingSmall);
				GUILayout.BeginHorizontal();
				if (FlowButton(ref used, actionWidth, UILocalization.Get("pantheon_rite_title"), _currentFontSize - 2, true, 48f))
				{
					try
					{
						// 走仪式服务：检查主持者/信徒/能量/冷却/名额/在世，成功扣费降临，失败给可读反馈。
						Code.Realm.PantheonRiteService.AttemptRite(g);
					}
					catch (System.Exception reinEx)
					{ Code.Core.Safe.Report("AbilityCodexPanel", reinEx); }
				}
				if (FlowButton(ref used, actionWidth, UILocalization.Get("codex_delete"), _currentFontSize - 2, false, 48f))
				{
					Code.Realm.TrueGodManager.DeleteReincarnation(g.Name, g.OriginWorld);
				}
				GUILayout.EndHorizontal();
				GUILayout.EndVertical();
				GUILayout.Space(SpacingSmall);
			}
		}
		else
		{
			GUILayout.Label(UILocalization.Get("none_label"), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
		}

		Code.UI.DSUIScroll.End();
	}

	/// <summary>回归池条目状态后缀：可念诵 / 已在世 / 沉寂 N 年 / 条件不足。</summary>
	private static string BuildReinStateSuffix(Code.Realm.PantheonRitual.RiteAssessment assessment)
	{
		if (assessment == null || assessment.God == null) return "";
		switch (assessment.BlockReason)
		{
			case Code.Realm.PantheonRitual.RiteBlockReason.PresentInWorld:
				return "  " + UILocalization.Get("pantheon_row_present");
			case Code.Realm.PantheonRitual.RiteBlockReason.OnCooldown:
				return "  " + UILocalization.Format("pantheon_row_cooldown",
					Code.Realm.TrueGodManager.GetCooldownRemainingYears(assessment.God));
			case Code.Realm.PantheonRitual.RiteBlockReason.None:
				return "  " + UILocalization.Get("pantheon_row_ready");
			default:
				return "  " + UILocalization.Get("pantheon_row_inactive");
		}
	}
    }
}
