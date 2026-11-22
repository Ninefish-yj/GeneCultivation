// ============================================================
// 文件: AbilityCodexPanel.CodexTabs.cs
// 职责: 图鉴页与统计页——境界卡片、解锁统计、属性概览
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
	private void DrawLeftInfoPanel()
	{
		GUILayout.BeginVertical((GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Width(LeftPanelWidth) });
		// v0.26.46：左栏内容可能超出可见高度（大字），包一层滚动，不再被 Area 裁掉
		_leftScroll = DSTouchScroll.Handle(Code.UI.DSUIScroll.Begin(_leftScroll,
			(GUILayoutOption[])(object)new GUILayoutOption[2] { GUILayout.Width(LeftPanelWidth), GUILayout.Height(ContentHeight) }), LeftScrollArea());
		GUILayout.BeginVertical("box", (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
		// v0.59.14 HUD 小节头：// 前缀副标 + 左对齐页签名（截图左侧档案栏式）
		DSGUIHelper.ColoredLabel("// ARCHIVE", DSUITheme.SecondaryText, Mathf.Max(9, _currentFontSize - 4));
		DSGUIHelper.ColoredLabel(UILocalization.Get(TabKeys[(int)_currentTab]), DSUITheme.TitleText, _currentFontSize + 1, FontStyle.Bold);
		DSGUIHelper.Separator();
		switch (_currentTab)
		{
		case Tab.RealmCodex:
		{
			int unlockedRealmCount = GetUnlockedRealmCount();
			int pct = unlockedRealmCount * 100 / 13;
			// 计数行：左荧光方块图标 + 已解锁数，右对齐 [百分比]（截图 00 / 37.2% 式）
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			Rect iconRect = GUILayoutUtility.GetRect(14f, 14f);
			GUI.color = DSUITheme.AccentLime;
			GUI.DrawTexture(iconRect, Texture2D.whiteTexture);
			GUI.color = Color.white;
			GUIStyle countStyle = DSGUIStylePool.Label(_currentFontSize, FontStyle.Bold, false, TextAnchor.MiddleLeft);
			GUI.color = DSUITheme.TitleText;
			GUILayout.Label(unlockedRealmCount + " / 13", countStyle);
			GUI.color = Color.white;
			GUILayout.FlexibleSpace();
			GUIStyle pctStyle = DSGUIStylePool.Label(_currentFontSize, FontStyle.Bold, false, TextAnchor.MiddleRight);
			GUI.color = DSUITheme.AccentLime;
			GUILayout.Label("[" + pct + "%]", pctStyle);
			GUI.color = Color.white;
			GUILayout.EndHorizontal();
			// 进度条：暗槽 + 荧光填充
			Rect progressBar = GUILayoutUtility.GetRect(210f, 8f);
			GUI.Box(progressBar, "");
			Rect progressFill = new Rect(progressBar.x, progressBar.y, progressBar.width * (float)unlockedRealmCount / 13f, progressBar.height);
			GUI.DrawTexture(progressFill, (Texture)(object)DSUITheme.AccentLimeTexture);
			GUILayout.Space(10f);
			DSGUIHelper.ColoredLabel(UILocalization.CurrentLanguage == "en" ? "Select a realm card to view its details" : UILocalization.Get("codex_click_tier_card"), DSUITheme.SecondaryText, _currentFontSize - 2, (FontStyle)0);
			GUILayout.Space(12f);
			if (_selectedRealmTier > 0)
			{
				int selectedTier = _selectedRealmTier;
				DSGUIHelper.ColoredLabel(GetTierName(selectedTier), DSUITheme.GetTierColor(selectedTier), _currentFontSize - 1, (FontStyle)1);
				GUILayout.Space(6f);
				string realmFeatureDescription = RealmFeatures.GetRealmFeatureDescription(selectedTier);
				if (!string.IsNullOrEmpty(realmFeatureDescription))
				{
					DSGUIHelper.ColoredLabel(realmFeatureDescription, new Color(0.85f, 0.85f, 0.85f, 1f), _currentFontSize - 2, (FontStyle)0);
				}
				GUILayout.Space(8f);
				DrawInfoRow(UILocalization.CurrentLanguage == "en" ? "Combat" : UILocalization.Get("codex_combat"), "x" + RealmFeatures.GetRealmCombatMultiplier(selectedTier).ToString("F1"), "#FF6060");
				DrawInfoRow(UILocalization.CurrentLanguage == "en" ? "Defense" : UILocalization.Get("codex_defense"), "x" + RealmFeatures.GetRealmDefenseMultiplier(selectedTier).ToString("F1"), "#6090FF");
				DrawInfoRow(UILocalization.CurrentLanguage == "en" ? "Cultivation" : UILocalization.Get("codex_cultivation"), "x" + RealmFeatures.GetRealmCultivationEfficiency(selectedTier).ToString("F1"), "#60FF90");
				string realmStatsText = BuildRealmStatsText(selectedTier);
				if (!string.IsNullOrEmpty(realmStatsText))
				{
					GUILayout.Space(6f);
					DSGUIHelper.ColoredLabel(realmStatsText, DSUITheme.BodyText, _currentFontSize - 2, (FontStyle)0);
				}
			}
			break;
		}
		case Tab.Stats:
			DSGUIHelper.ColoredLabel(UILocalization.CurrentLanguage == "en" ? "Global statistics of civilizations and cultivation" : UILocalization.Get("codex_global_stats"), DSUITheme.BodyText, _currentFontSize - 1, (FontStyle)0);
			break;
		case Tab.Abilities:
			DrawAbilityFilterPanel();
			break;
		case Tab.Sect:
			if (!IsTabVisible(Tab.Sect)) break;   // v0.26.28：组织系统关闭时不绘制左栏
			DSGUIHelper.ColoredLabel(UILocalization.CurrentLanguage == "en" ? "Factions and camps across the map" : UILocalization.Get("codex_factions"), DSUITheme.BodyText, _currentFontSize - 1, (FontStyle)0);
			break;
		case Tab.Disaster:
			DSGUIHelper.ColoredLabel(UILocalization.CurrentLanguage == "en" ? "Records of world-threatening disasters" : UILocalization.Get("codex_world_threat"), DSUITheme.BodyText, _currentFontSize - 1, (FontStyle)0);
			break;
		case Tab.Divine:
			DSGUIHelper.ColoredLabel(UILocalization.CurrentLanguage == "en" ? "The final layers of the path to godhood" : UILocalization.Get("codex_singularity_final"), DSUITheme.BodyText, _currentFontSize - 1, (FontStyle)0);
			break;
		}
		GUILayout.EndVertical();
		Code.UI.DSUIScroll.End();
		GUILayout.EndVertical();
	}

	private void DrawTabRealmCodex()
	{
	    GUILayout.Space(2f);
	    int progress = _selectedRealmTier > 0 ? _selectedRealmTier - 1 : Mathf.Max(0, GetUnlockedRealmCount() - 1);
	    Rect chainRect = GUILayoutUtility.GetRect(10f, 30f, GUILayout.ExpandWidth(true), GUILayout.Height(30f));
	    int picked = CosmicWidgets.NodeChain(chainRect, 13, progress, true);
	    if (picked >= 0) _selectedRealmTier = picked + 1;

	    float gridHeight = ContentHeight - 40f;
	    _genericScroll = DSTouchScroll.Handle(Code.UI.DSUIScroll.Begin(_genericScroll,
	        new GUILayoutOption[] { GUILayout.ExpandWidth(true), GUILayout.Height(gridHeight) }), GenericScrollArea());
	    for (int tier = 1; tier <= 13; tier++)
	    {
	        Rect rowRect = GUILayoutUtility.GetRect(10f, 58f, GUILayout.ExpandWidth(true), GUILayout.Height(58f));
	        DrawRealmNode(rowRect, tier);
	        GUILayout.Space(2f);
	    }
	    Code.UI.DSUIScroll.End();
	}

	// v0.47.0：最高阶位 1 秒缓存。原来 GetUnlockedRealmCount 被每张境界卡（13 张）在每个 GUI 事件里各调一次，
	// 每次都是「全图存活单位遍历 + GetRealmTier」，等于每事件 13 遍全图扫描。
	private static float _unlockedRealmCacheAt = -999f;
	private static int _unlockedRealmCache;

	private int GetUnlockedRealmCount()
	{
		float now = Time.realtimeSinceStartup;
		if (now - _unlockedRealmCacheAt < 1f) return _unlockedRealmCache;
		_unlockedRealmCacheAt = now;
		int num = 0;
		try
		{
			if (World.world != null && World.world.units != null)
			{
				foreach (Actor item in (SimSystemManager<Actor, ActorData>)(object)World.world.units)
				{
					if (item != null && item.isAlive())
					{
						int realmTier = CultivationData.GetRealmTier(item);
						if (realmTier > num)
						{
							num = realmTier;
						}
					}
				}
			}
		}
		catch
		{
		}
		_unlockedRealmCache = num;
		return num;
	}

	private void DrawRealmNode(Rect r, int tier)
	{
	    bool unlocked = tier <= GetUnlockedRealmCount();
	    bool active = _selectedRealmTier == tier;
	    string tierText = tier.ToString("00") + " / 13";
	    string tierName = UILocalization.GetTierName(tier);
	    string stateText = unlocked ? Bi("已解锁", "UNLOCKED") : Bi("未解锁", "LOCKED");
	    Color accent = DSUITheme.GetTierColor(tier);
	    if (CosmicWidgets.StageNode(r, tierText, tierName, stateText, unlocked, active, tier == 1, tier == 13, accent))
	        _selectedRealmTier = active ? -1 : tier;
	}

	/// <summary>
	/// 构建境界属性加成文本（读取境界特质的 base_stats，反射兼容原版BaseStats固定属性类）
	/// </summary>
	private string BuildRealmStatsText(int tier)
	{
		try
		{
			string traitId = Code.Traits.TraitManager.GetRealmTraitId(tier);
			if (string.IsNullOrEmpty(traitId)) return "";
			ActorTrait trait = AssetManager.traits.get(traitId);
			if (trait == null || trait.base_stats == null) return "";
			bool en = UILocalization.CurrentLanguage == "en";
			string[][] statDefs = new string[][]
			{
				new string[] { "damage", en ? "Atk" : "攻击" },
				new string[] { "health", en ? "HP" : "生命" },
				new string[] { "speed", en ? "Spd" : "速度" },
				new string[] { "mana", en ? "Mana" : "能量" },
				new string[] { "stamina", en ? "Sta" : "体力" },
				new string[] { "intelligence", en ? "Int" : "智力" },
				new string[] { "warfare", en ? "War" : "战争" },
				new string[] { "range", en ? "Range" : "射程" },
				new string[] { "attack_speed", en ? "AtkSpd" : "攻速" },
				new string[] { "armor", en ? "Armor" : "护甲" },
				new string[] { "lifespan", en ? "Life" : "寿命" }
			};
			System.Text.StringBuilder sb = new System.Text.StringBuilder();
			foreach (string[] statDef in statDefs)
			{
				float val = GetBaseStatValue(trait.base_stats, statDef[0]);
				if (val != 0f)
				{
					if (sb.Length > 0) sb.Append("  ");
					string fmt = (Mathf.Abs(val) >= 1f) ? val.ToString("F0") : val.ToString("F1");
					sb.Append(statDef[1]).Append("+").Append(fmt);
				}
			}
			return sb.ToString();
		}
		catch (System.Exception dsEx)
		{
			Code.Core.DSDebug.Warning("[GeneCultivation] BuildRealmStatsText 异常: " + dsEx.Message);
			return "";
		}
	}

	/// <summary>用反射读取BaseStats中指定属性值（BaseStats不是字典，是固定属性类）</summary>
	private float GetBaseStatValue(object stats, string key)
	{
		try
		{
			if (stats == null) return 0f;
			var prop = stats.GetType().GetProperty(key, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
			if (prop != null)
			{
				object val = prop.GetValue(stats);
				if (val != null) return System.Convert.ToSingle(val);
			}
			var field = stats.GetType().GetField(key, System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
			if (field != null)
			{
				object val = field.GetValue(stats);
				if (val != null) return System.Convert.ToSingle(val);
			}
		}
		catch (System.Exception dsEx) { Code.Core.DSDebug.Warning("[GeneCultivation] GetBaseStatValue 异常: " + dsEx.Message); }
		return 0f;
	}

	private void DrawTabStats()
	{
		_genericScroll = DSTouchScroll.Handle(Code.UI.DSUIScroll.Begin(_genericScroll, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height(ContentHeight) }), GenericScrollArea());
		CultivationStats statsSnapshot = AnnualTickManager.GetStatsSnapshot();
		int num = _currentFontSize + 8;
		int num2 = _currentFontSize + 10;
		float num3 = Mathf.Clamp(((_windowRect).width - NavWidth - LeftPanelWidth) * 0.4f, 180f, 380f);
		GUILayout.Label(string.Format(UILocalization.Get("stats_summary_fmt"), statsSnapshot.TotalCultivators, statsSnapshot.AverageTurbulence), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
		GUILayout.Label(string.Format(UILocalization.Get("last_settlement_fmt"), AnnualTickManager.LastSettledCount, AnnualTickManager.LastSettleDurationMs), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
		if (World.world != null)
		{
			float num4 = (float)World.world.getCurWorldTime();
			int num5 = Mathf.FloorToInt(num4 / 60f) + 1;
			int num6 = Mathf.FloorToInt(num4 % 60f / 5f) + 1;
			if (num6 > 12)
			{
				num6 = 12;
			}
			GUILayout.Label(string.Format(UILocalization.Get("current_year_fmt"), num5, num6), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
		}
		GUILayout.Space(SpacingMedium);
		DrawSeparator();
		GUILayout.Label(UILocalization.Get("realm_distribution"), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
		int[] tierDist = GetTierDist();
		string[] array = new string[13]
		{
			UILocalization.GetTierName(1),
			UILocalization.GetTierName(2),
			UILocalization.GetTierName(3),
			UILocalization.GetTierName(4),
			UILocalization.GetTierName(5),
			UILocalization.GetTierName(6),
			UILocalization.GetTierName(7),
			UILocalization.GetTierName(8),
			UILocalization.GetTierName(9),
			UILocalization.GetTierName(10),
			UILocalization.GetTierName(11),
			UILocalization.GetTierName(12),
			UILocalization.GetTierName(13)
		};
		int num7 = 1;
		for (int i = 0; i < 13; i++)
		{
			if (tierDist[i] > num7)
			{
				num7 = tierDist[i];
			}
		}
		float num8 = Mathf.Clamp(((_windowRect).width - NavWidth - LeftPanelWidth) * 0.3f, 100f, 250f);
		for (int j = 0; j < 13; j++)
		{
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label($"{j + 1,2}. {array[j]}: {tierDist[j]}", DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
			GUI.color = DSUITheme.GetTierColor(j + 1);
			GUILayout.Box("", (GUILayoutOption[])(object)new GUILayoutOption[2]
			{
				GUILayout.Width((float)tierDist[j] / (float)num7 * num8),
				GUILayout.Height(Mathf.Max(8f, (float)(num2 - 6)))
			});
			GUI.color = Color.white;
			GUILayout.EndHorizontal();
		}
		GUILayout.Space(SpacingMedium);
		DrawSeparator();
		GUILayout.Label(string.Format(UILocalization.Get("global_counts_fmt"), SectManager.GetAllSects().Count, DisasterManager.GetRiftCount(), Code.Dimension.DimensionRealmManager.GetInhabitantCount()), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
		GUILayout.Label(string.Format(UILocalization.Get("barrier_status_fmt"), DisasterManager.GetBarrierIntegrity(), DisasterManager.GetBarrierStatus()), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));

		Code.UI.DSUIScroll.End();
	}


    }
}
