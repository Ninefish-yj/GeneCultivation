
using System;
using System.Collections.Generic;
using Code.UI;
using System.Reflection;
using Code.Combat;
using Code.Core;
using Code.Data;
using Code.Disaster;
using Code.Dimension;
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
		DSGUIHelper.Title(UILocalization.Get("dimension_title"), _currentFontSize + 2);
		DSGUIHelper.Separator();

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

		GUILayout.BeginHorizontal();
		DSGUIHelper.ColoredLabel(string.Format(UILocalization.Get("ascended_count"), ascendedCount),
			DSUITheme.AccentGold, _currentFontSize, FontStyle.Normal, GUILayout.ExpandWidth(true));
		DSGUIHelper.ColoredLabel(string.Format(UILocalization.Get("truegod_count"), trueGodCount),
			DSUITheme.AccentGold, _currentFontSize, FontStyle.Normal, GUILayout.ExpandWidth(true));
		GUILayout.EndHorizontal();
		GUILayout.Space(SpacingMedium);

		int rowH = Mathf.CeilToInt(UIScale.RowH(_currentFontSize, 6f));

		// 当前世界 13 阶及以上的真神
		Rect titleActive = GUILayoutUtility.GetRect(10f, Mathf.Max(20f, DSGUIStylePool.LineH(13)),
			GUILayout.ExpandWidth(true), GUILayout.Height(Mathf.Max(20f, DSGUIStylePool.LineH(13))));
		CosmicWidgets.BlockTitle(titleActive, UILocalization.Tr("当前世界真神级", "True Gods in this World"), CosmicCanvas.Gold);

		bool hasActiveGods = false;
		var seenGodIds = new HashSet<long>();
		GUILayout.BeginVertical(CosmicWidgets.PanelStyle(), GUILayout.ExpandWidth(true));
		foreach (long activeId in GetActiveIds())
		{
			Actor god = FindActor(activeId);
			if (god == null || CultivationData.GetRealmTier(god) < 13 || !seenGodIds.Add(god.getID())) continue;
			hasActiveGods = true;
			int godTier = CultivationData.GetRealmTier(god);
			string displayTitle = Code.Realm.TitleSuffixManager.GetDisplayTitle(god);
			if (!string.IsNullOrEmpty(displayTitle))
			{
				GUILayout.BeginHorizontal(GUILayout.Height((float)rowH));
				DSGUIHelper.ColoredLabel(displayTitle, DSUITheme.AccentGold, _currentFontSize, FontStyle.Normal,
					GUILayout.MinWidth(UIScale.Px(220f)), GUILayout.ExpandWidth(true));
				GUILayout.EndHorizontal();
			}
			GUILayout.BeginHorizontal(GUILayout.Height((float)rowH));
			string baseName = Code.Realm.TitleSuffixManager.GetBaseName(god);
			GUILayout.Label(string.Format(UILocalization.Get("codex_true_god_row"), baseName, god.getAge(), UILocalization.Get("Divine_" + godTier + "_name")),
				DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true),
				GUILayout.MinWidth(UIScale.Px(220f)), GUILayout.ExpandWidth(true));
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal();
			if (PillBtnFill(UILocalization.Get("unit_move_to_sanctuary"), _currentFontSize - 1, true))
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
			GUILayout.EndHorizontal();
		}
		if (PillBtnFill(UILocalization.Get("codex_rebackfill_pool"), _currentFontSize - 1))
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

		if (!hasActiveGods)
		{
			GUILayout.Label(UILocalization.Get("codex_no_true_god"), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
		}
		GUILayout.EndVertical();
		GUILayout.Space(SpacingMedium);

		DSGUIHelper.ColoredLabel(UILocalization.Get("dimension_opened"), DSUITheme.AccentGold, _currentFontSize, FontStyle.Normal);

		List<Code.Realm.TrueGodManager.TrueGodData> godsList = Code.Realm.TrueGodManager.GetAllTrueGods();
		Rect titlePan = GUILayoutUtility.GetRect(10f, Mathf.Max(20f, DSGUIStylePool.LineH(13)),
			GUILayout.ExpandWidth(true), GUILayout.Height(Mathf.Max(20f, DSGUIStylePool.LineH(13))));
		CosmicWidgets.BlockTitle(titlePan, string.Format(UILocalization.Get("pantheon_sanctuary_fmt"), godsList?.Count ?? 0), CosmicCanvas.Gold);
		DSGUIHelper.ColoredLabel(UILocalization.Get("pantheon_sanctuary_hint"), DSUITheme.SecondaryText, _currentFontSize - 2, FontStyle.Normal);
		if (godsList != null && godsList.Count > 0)
		{
			GUILayout.BeginVertical(CosmicWidgets.PanelStyle(), GUILayout.ExpandWidth(true));
			foreach (Code.Realm.TrueGodManager.TrueGodData g in godsList)
			{
				GUILayout.BeginHorizontal(GUILayout.Height((float)rowH));
				GUILayout.Label(string.Format("{0}  |  {1}  |  {2}" + UILocalization.Get("codex_years"), g.Name, UILocalization.GetTierName(g.RealmTier), g.YearsLived),
					DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true),
					GUILayout.MinWidth(UIScale.Px(200f)), GUILayout.ExpandWidth(true));
				if (PillBtn(UILocalization.Get("codex_spawn"), _currentFontSize - 2, true, 48f))
				{
					try
					{
						if (Code.Realm.TrueGodManager.IsGodPresentInWorld(g))
						{
							Code.Core.DSNotificationManager.NotifyInfo(UILocalization.Tr("「" + g.Name + "」已在世间行走，无需重复降临", "\"" + g.Name + "\" already walks this world; no need to descend again"));
						}
						else
						{
							Actor dsPlaced = Code.Realm.TrueGodManager.SpawnTrueGod(g, "sanctuary");
							if (dsPlaced != null && dsPlaced.isAlive())
							{
								Code.Core.DSNotificationManager.NotifyInfo(UILocalization.Tr("「" + g.Name + "」自圣所降临世间", "\"" + g.Name + "\" descended from the sanctuary"));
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
				if (PillBtn(UILocalization.Get("codex_delete"), _currentFontSize - 2, false, 48f))
				{
					Code.Realm.TrueGodManager.DeleteTrueGod(g.Name, g.OriginWorld);
				}
				GUILayout.EndHorizontal();
			}
			GUILayout.EndVertical();
		}
		else
		{
			GUILayout.Label(UILocalization.Get("none_label"), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
		}
		GUILayout.Space(SpacingMedium);

		List<Code.Realm.TrueGodManager.TrueGodData> reinList = Code.Realm.TrueGodManager.GetReincarnations();
		Rect titleRein = GUILayoutUtility.GetRect(10f, Mathf.Max(20f, DSGUIStylePool.LineH(13)),
			GUILayout.ExpandWidth(true), GUILayout.Height(Mathf.Max(20f, DSGUIStylePool.LineH(13))));
		CosmicWidgets.BlockTitle(titleRein, string.Format(UILocalization.Get("pantheon_reincarnation_fmt"), reinList?.Count ?? 0), CosmicCanvas.Gold);
		if (reinList != null && reinList.Count > 0)
		{
			// 面板无选定宗教：解析一个具备主持登神者的宗教用于逐项评估；点击仍走统一仪式服务。
			Religion eligibleReligion = Code.Realm.PantheonRitual.FindEligibleReligion();
			GUILayout.BeginVertical(CosmicWidgets.PanelStyle(), GUILayout.ExpandWidth(true));
			foreach (Code.Realm.TrueGodManager.TrueGodData g in reinList)
			{
				var assessment = Code.Realm.PantheonRitual.Evaluate(eligibleReligion, g);
				string godLabel = Code.Realm.TrueGodManager.GetGodDisplayName(g) + BuildReinStateSuffix(assessment);
				GUILayout.BeginHorizontal(GUILayout.Height((float)rowH));
				GUILayout.Label(string.Format("{0}  |  {1}", godLabel, UILocalization.GetTierName(g.RealmTier)),
					DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true),
					GUILayout.MinWidth(UIScale.Px(200f)), GUILayout.ExpandWidth(true));
				if (PillBtn(UILocalization.Get("codex_spawn"), _currentFontSize - 2, true, 48f))
				{
					try
					{
						// 走仪式服务：检查主持者/信徒/能量/冷却/名额/在世，成功扣费降临，失败给可读反馈。
						Code.Realm.PantheonRiteService.AttemptRite(g);
					}
					catch (System.Exception reinEx)
					{ Code.Core.Safe.Report("AbilityCodexPanel", reinEx); }
				}
				if (PillBtn(UILocalization.Get("codex_delete"), _currentFontSize - 2, false, 48f))
				{
					Code.Realm.TrueGodManager.DeleteReincarnation(g.Name, g.OriginWorld);
				}
				GUILayout.EndHorizontal();
			}
			GUILayout.EndVertical();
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
