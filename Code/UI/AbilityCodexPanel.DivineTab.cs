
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
		_genericScroll = DSTouchScroll.Handle(Code.UI.DSUIScroll.Begin(_genericScroll, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height(ContentHeight) }), GenericScrollArea());
		DSGUIHelper.Title(UILocalization.Get("dimension_title"), _currentFontSize + 2);
		DSGUIHelper.Separator();
		int num = 0;
		int num2 = 0;
		foreach (long activeId in GetActiveIds())
		{
			Actor val = FindActor(activeId);
			if (val != null)
			{
				int realmTier = CultivationData.GetRealmTier(val);
				if (realmTier == 12)
				{
					num++;
				}
				if (realmTier == 13)
				{
					num2++;
				}
			}
		}
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUI.color = DSUITheme.AccentGold;
		GUILayout.Label(string.Format(UILocalization.Get("ascended_count"), num2), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true), GUILayout.ExpandWidth(true));
		GUI.color = DSUITheme.AccentGold;
		GUILayout.Label(string.Format(UILocalization.Get("truegod_count"), num), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true), GUILayout.ExpandWidth(true));
		GUI.color = Color.white;
		GUILayout.EndHorizontal();
		GUILayout.Space(SpacingMedium);

		Rect __tGod = GUILayoutUtility.GetRect(10f, Mathf.Max(20f, DSGUIStylePool.LineH(13)),
			GUILayout.ExpandWidth(true), GUILayout.Height(Mathf.Max(20f, DSGUIStylePool.LineH(13))));
		CosmicWidgets.BlockTitle(__tGod, "当前世界真神级", CosmicCanvas.Gold);
		int rowH = Mathf.CeilToInt(UIScale.RowH(_currentFontSize, 6f));
		bool hasActiveGods = false;
		var seenGodIds = new HashSet<long>();
		GUILayout.BeginVertical(CosmicWidgets.PanelStyle(), (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
		foreach (long activeId in GetActiveIds())
		{
			Actor god = FindActor(activeId);
			if (god != null && CultivationData.GetRealmTier(god) >= 13 && seenGodIds.Add(god.getID()))
			{
				hasActiveGods = true;
				int godTier = CultivationData.GetRealmTier(god);
				string displayTitle = Code.Realm.TitleSuffixManager.GetDisplayTitle(god);
				if (!string.IsNullOrEmpty(displayTitle))
				{
					GUILayout.BeginHorizontal((GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height((float)rowH) });
					GUI.color = DSUITheme.AccentGold;
					GUILayout.Label(displayTitle, DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.MinWidth(220), GUILayout.ExpandWidth(true));
					GUI.color = Color.white;
					GUILayout.EndHorizontal();
				}
				GUILayout.BeginHorizontal((GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height((float)rowH) });
				string baseName = Code.Realm.TitleSuffixManager.GetBaseName(god);
				GUILayout.Label(string.Format(UILocalization.Get("codex_true_god_row"), baseName, god.getAge(), UILocalization.Get("Divine_" + godTier + "_name")), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.MinWidth(220), GUILayout.ExpandWidth(true));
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
					catch (System.Exception ex) { Code.Core.DSDebug.Warning("[GeneCultivation] 移入圣所异常: " + ex.Message); }
				}
				GUILayout.EndHorizontal();
			}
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
			catch (System.Exception ex) { Code.Core.DSDebug.Warning("[GeneCultivation] 补录入池异常: " + ex.Message); }
			Code.Core.DSNotificationManager.NotifyInfo(string.Format(UILocalization.Get("codex_rebackfill_done"), backfilled));
		}

		if (!hasActiveGods)
		{
			GUILayout.Label(UILocalization.Get("codex_no_true_god"), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
		}
		GUILayout.EndVertical();
		GUILayout.Space(SpacingMedium);
		DSGUIHelper.ColoredLabel(UILocalization.Get("dimension_opened"), DSUITheme.AccentGold, _currentFontSize, (FontStyle)0);

		List<Code.Realm.TrueGodManager.TrueGodData> godsList = Code.Realm.TrueGodManager.GetAllTrueGods();
		Rect __tPan = GUILayoutUtility.GetRect(10f, Mathf.Max(20f, DSGUIStylePool.LineH(13)),
			GUILayout.ExpandWidth(true), GUILayout.Height(Mathf.Max(20f, DSGUIStylePool.LineH(13))));
		CosmicWidgets.BlockTitle(__tPan, string.Format(UILocalization.Get("pantheon_sanctuary_fmt"), godsList?.Count ?? 0), CosmicCanvas.Gold);
		DSGUIHelper.ColoredLabel(UILocalization.Get("pantheon_sanctuary_hint"), DSUITheme.SecondaryText, _currentFontSize - 2, (FontStyle)0);
		int pantheonRowH = Mathf.CeilToInt(UIScale.RowH(_currentFontSize, 6f));
		if (godsList != null && godsList.Count > 0)
		{
			GUILayout.BeginVertical(CosmicWidgets.PanelStyle(), (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
			foreach (Code.Realm.TrueGodManager.TrueGodData g in godsList)
			{
				GUILayout.BeginHorizontal((GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height((float)pantheonRowH) });
				GUILayout.Label(string.Format("{0}  |  {1}  |  {2}" + UILocalization.Get("codex_years"), g.Name, UILocalization.GetTierName(g.RealmTier), g.YearsLived), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.MinWidth(200), GUILayout.ExpandWidth(true));
				if (PillBtn(UILocalization.Get("codex_spawn"), _currentFontSize - 2, true, 48f))
				{
					try
					{
						if (Code.Realm.TrueGodManager.IsGodPresentInWorld(g))
						{
							Code.Core.DSNotificationManager.NotifyInfo("「" + g.Name + "」已在世间行走，无需重复降临");
						}
						else
						{
							Code.Realm.TrueGodManager.TrueGodData dsGod = g;
							Actor dsPlaced = Code.Realm.TrueGodManager.SpawnTrueGod(dsGod, "sanctuary");
							if (dsPlaced != null && dsPlaced.isAlive())
							{
								Code.Core.DSNotificationManager.NotifyInfo("「" + dsGod.Name + "」自圣所降临世间");
							}
							else
							{
								Code.Core.DSNotificationManager.NotifyInfo(Code.UI.UILocalization.Get("codex_spawn_fail"));
							}
						}
					}
					catch (System.Exception dsSpawnEx)
					{
						Code.Core.DSDebug.Warning("[GeneCultivation] 圣所放置真神异常: " + dsSpawnEx.Message);
					}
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

		List<Code.Realm.TrueGodManager.TrueGodData> reinList = Code.Realm.TrueGodManager.GetReincarnations();
		Rect __tRein = GUILayoutUtility.GetRect(10f, Mathf.Max(20f, DSGUIStylePool.LineH(13)),
			GUILayout.ExpandWidth(true), GUILayout.Height(Mathf.Max(20f, DSGUIStylePool.LineH(13))));
		CosmicWidgets.BlockTitle(__tRein, string.Format(UILocalization.Get("pantheon_reincarnation_fmt"), reinList?.Count ?? 0), CosmicCanvas.Gold);
		if (reinList != null && reinList.Count > 0)
		{
			GUILayout.BeginVertical(CosmicWidgets.PanelStyle(), (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
			foreach (Code.Realm.TrueGodManager.TrueGodData g in reinList)
			{
				GUILayout.BeginHorizontal((GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height((float)pantheonRowH) });
				GUILayout.Label(string.Format("{0}  |  {1}", g.Name, UILocalization.GetTierName(g.RealmTier)), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.MinWidth(200), GUILayout.ExpandWidth(true));
				if (PillBtn(UILocalization.Get("codex_spawn"), _currentFontSize - 2, true, 48f))
				{
					try
					{
						if (Code.Realm.TrueGodManager.IsGodPresentInWorld(g))
						{
							Code.Core.DSNotificationManager.NotifyInfo("「" + g.Name + "」已在世间，无需再召回");
						}
						else
						{
							Actor reinSpawned = Code.Realm.TrueGodManager.SpawnTrueGod(g);
							if (reinSpawned != null && reinSpawned.isAlive())
							{
								Code.Realm.TrueGodManager.DeleteReincarnation(g.Name, g.OriginWorld);
								Code.Core.DSNotificationManager.NotifyInfo(Code.UI.UILocalization.Get("codex_spawn_ok"));
							}
							else
							{
								Code.Core.DSNotificationManager.NotifyInfo(Code.UI.UILocalization.Get("codex_spawn_fail"));
							}
						}
					}
					catch (System.Exception reinEx)
					{
						Code.Core.DSDebug.Warning("[GeneCultivation] 回归池召回异常: " + reinEx.Message);
					}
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

	private int[] GetTierDist()
	{
		int[] array = new int[13];
		foreach (long activeId in GetActiveIds())
		{
			Actor val = FindActor(activeId);
			if (val != null)
			{
				int realmTier = CultivationData.GetRealmTier(val);
				if (realmTier >= 1 && realmTier <= 13)
				{
					array[realmTier - 1]++;
				}
			}
		}
		return array;
	}

	public AbilityCodexPanel()
	{
		_visible = false;
		float w0 = Mathf.Min(DEFAULT_W, Screen.width - 40f);
		float h0 = Mathf.Min(DEFAULT_H, Screen.height - 40f);
		_windowRect = new Rect(20f, 20f, Mathf.Max(MIN_WINDOW_W, w0), Mathf.Max(MIN_WINDOW_H, h0));
		_isResizing = false;
		_currentTab = Tab.RealmCodex;
		_listScroll = Vector2.zero;
		_detailScroll = Vector2.zero;
		_genericScroll = Vector2.zero;
		_selectedRealmTier = -1;
		_newSectName = UILocalization.Get("new_sect_name");
		_statusMessage = "";
		_statusTimer = 0f;
		_currentFontSize = 14;
}
    }
}
