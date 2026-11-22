// ============================================================
// 文件: AbilityCodexPanel.DivineTab.cs
// 职责: 神力页、阶位分布统计与面板构造函数
// ============================================================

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
		// v0.18.95 滚动修复：维度页此前是唯一未包 ScrollView 的页签（内容超窗截断、手机无法滚轮/触屏滑动），
		// 与其它页签统一包 BeginScrollView（共享 _genericScroll，支持滚轮与触屏拖动）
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
		// v0.18.55 修复计数错位：num2=13阶超神级 → ascended_count(超神级)；num=12阶真神级 → truegod_count(真神级)
		GUILayout.Label(string.Format(UILocalization.Get("ascended_count"), num2), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true), GUILayout.ExpandWidth(true));
		GUI.color = DSUITheme.AccentGold;   // v0.59.13：真神计数 金→薄荷（银灰皮肤）
		GUILayout.Label(string.Format(UILocalization.Get("truegod_count"), num), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true), GUILayout.ExpandWidth(true));
		GUI.color = Color.white;
		GUILayout.EndHorizontal();
		GUILayout.Space(SpacingMedium);

		// === 当前世界真神列表 ===
		Rect __tGod = GUILayoutUtility.GetRect(10f, Mathf.Max(20f, DSGUIStylePool.LineH(13)),
			GUILayout.ExpandWidth(true), GUILayout.Height(Mathf.Max(20f, DSGUIStylePool.LineH(13))));
		CosmicWidgets.BlockTitle(__tGod, "当前世界真神级", CosmicCanvas.Gold);
		int rowH = Mathf.CeilToInt(UIScale.RowH(_currentFontSize, 6f));   // v0.59.17：按字体倍率给行高，不再写死
		bool hasActiveGods = false;
		var seenGodIds = new HashSet<long>();   // v0.26.74：同一条记录/同一个单位只渲染一次（防列表重复行）
		GUILayout.BeginVertical(CosmicWidgets.PanelStyle(), (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
		foreach (long activeId in GetActiveIds())
		{
			Actor god = FindActor(activeId);
			if (god != null && CultivationData.GetRealmTier(god) >= 13 && seenGodIds.Add(god.getID()))
			{
				hasActiveGods = true;
				int godTier = CultivationData.GetRealmTier(god);
				// v0.18.57：真神列表拆两行——神名行（只显神名/称号）+ 单位行（纯本名 | 境界 | 岁），
				// 不再混入"神名 - 本名-超神级"整串装饰名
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
				// v0.26.69：每行一个「移入圣所」——原来只有单位窗口里有，且被"有技能才显示"的条件挡住
				GUILayout.BeginHorizontal();
				if (GUILayout.Button(UILocalization.Get("unit_move_to_sanctuary"),
					CosmicWidgets.Pill(_currentFontSize - 1, true),
					GUILayout.ExpandWidth(true), GUILayout.Height(Mathf.Max(24f, DSGUIStylePool.LineH(_currentFontSize - 1) + 12f))))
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
		// v0.26.67：一键补录——把世界内现役 12~13 阶补进跨存档回归池（修复历史数据丢失/未入池）
		if (GUILayout.Button(UILocalization.Get("codex_rebackfill_pool"),
			CosmicWidgets.Pill(_currentFontSize - 1), GUILayout.ExpandWidth(true),
			GUILayout.Height(Mathf.Max(24f, DSGUIStylePool.LineH(_currentFontSize - 1) + 12f))))
		{
			int backfilled = 0;
			try
			{
				if (World.world?.units?.units_only_alive != null)
				{
					foreach (var a in World.world.units.units_only_alive)
					{
						if (a == null || !a.isAlive()) continue;
						if (CultivationData.GetRealmTier(a) != 12) continue;   // v0.26.72：回归池只收真神（12 阶）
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

		// 圣所（真神名单）展示面板唯一归属，调试面板已移除重复
		List<Code.Realm.TrueGodManager.TrueGodData> godsList = Code.Realm.TrueGodManager.GetAllTrueGods();
		Rect __tPan = GUILayoutUtility.GetRect(10f, Mathf.Max(20f, DSGUIStylePool.LineH(13)),
			GUILayout.ExpandWidth(true), GUILayout.Height(Mathf.Max(20f, DSGUIStylePool.LineH(13))));
		CosmicWidgets.BlockTitle(__tPan, string.Format(UILocalization.Get("pantheon_sanctuary_fmt"), godsList?.Count ?? 0), CosmicCanvas.Gold);
		DSGUIHelper.ColoredLabel(UILocalization.Get("pantheon_sanctuary_hint"), DSUITheme.SecondaryText, _currentFontSize - 2, (FontStyle)0);
		int pantheonRowH = Mathf.CeilToInt(UIScale.RowH(_currentFontSize, 6f));   // v0.59.17
		if (godsList != null && godsList.Count > 0)
		{
			GUILayout.BeginVertical(CosmicWidgets.PanelStyle(), (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
			foreach (Code.Realm.TrueGodManager.TrueGodData g in godsList)
			{
				GUILayout.BeginHorizontal((GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height((float)pantheonRowH) });
				GUILayout.Label(string.Format("{0}  |  {1}  |  {2}" + UILocalization.Get("codex_years"), g.Name, UILocalization.GetTierName(g.RealmTier), g.YearsLived), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.MinWidth(200), GUILayout.ExpandWidth(true));
				if (GUILayout.Button(UILocalization.Get("codex_spawn"), CosmicWidgets.Pill(_currentFontSize - 2, true),
					GUILayout.Width(DSGUIStylePool.BtnWidth(64f)), GUILayout.Height(Mathf.Max(pantheonRowH, Code.Core.GeneCultivationConfig.ScaleFont(_currentFontSize) + 8f))))
				{
					try
					{
						// v0.18.95 防重复：世界已有同名存活单位 → 取消放置（记录保留，由玩家手动删除）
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
								// v0.18.96 派遣语义：圣所记录保留（杀一次不会没；同名查重保证同时只有一份在世，战死后可再次派遣）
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
				if (GUILayout.Button(UILocalization.Get("codex_delete"), CosmicWidgets.Pill(_currentFontSize - 2),
					GUILayout.Width(DSGUIStylePool.BtnWidth(64f)), GUILayout.Height(Mathf.Max(pantheonRowH, Code.Core.GeneCultivationConfig.ScaleFont(_currentFontSize) + 8f))))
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

		// v0.18.85 神系回归池（跨存档神名记忆）子区块：展示池内单位，可召回/删除
		// （删除圣所单位时已联动清理回归池同名记录，此处提供独立管理入口）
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
				if (GUILayout.Button(UILocalization.Get("codex_spawn"), CosmicWidgets.Pill(_currentFontSize - 2, true),
					GUILayout.Width(DSGUIStylePool.BtnWidth(64f)), GUILayout.Height(Mathf.Max(pantheonRowH, Code.Core.GeneCultivationConfig.ScaleFont(_currentFontSize) + 8f))))
				{
					try
					{
						// v0.18.95 防重复：世界已有同名存活单位 → 取消召回（记录保留，由玩家手动删除）
						if (Code.Realm.TrueGodManager.IsGodPresentInWorld(g))
						{
							Code.Core.DSNotificationManager.NotifyInfo("「" + g.Name + "」已在世间，无需再召回");
						}
						else
						{
							Actor reinSpawned = Code.Realm.TrueGodManager.SpawnTrueGod(g);
							if (reinSpawned != null && reinSpawned.isAlive())
							{
								// 回归即出池：召回成功删除回归池记录（席位轮换）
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
				if (GUILayout.Button(UILocalization.Get("codex_delete"), CosmicWidgets.Pill(_currentFontSize - 2),
					GUILayout.Width(DSGUIStylePool.BtnWidth(64f)), GUILayout.Height(Mathf.Max(pantheonRowH, Code.Core.GeneCultivationConfig.ScaleFont(_currentFontSize) + 8f))))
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
		// 自动字体大小默认14
		_currentFontSize = 14;
}
    }
}
