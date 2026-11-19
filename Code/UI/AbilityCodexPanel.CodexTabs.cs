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
		DSGUIHelper.Title(UILocalization.Get(TabKeys[(int)_currentTab]), _currentFontSize + 1);
		DSGUIHelper.Separator();
		switch (_currentTab)
		{
		case Tab.RealmCodex:
		{
			int unlockedRealmCount = GetUnlockedRealmCount();
			DSGUIHelper.ColoredLabel(string.Format(UILocalization.Get("collection_progress_fmt"), unlockedRealmCount, unlockedRealmCount * 100 / 13), new Color(0.8f, 0.8f, 0.8f, 1f), _currentFontSize - 1, (FontStyle)0);
			Rect progressBar = GUILayoutUtility.GetRect(210f, 8f);
			GUI.Box(progressBar, "");
			Rect progressFill = new Rect(progressBar.x, progressBar.y, progressBar.width * (float)unlockedRealmCount / 13f, progressBar.height);
			GUI.DrawTexture(progressFill, (Texture)(object)DSUITheme.AccentBlueTexture);
			GUILayout.Space(10f);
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
					DSGUIHelper.ColoredLabel(realmStatsText, new Color(0.75f, 0.85f, 1f, 1f), _currentFontSize - 2, (FontStyle)0);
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
		case Tab.AbilityTree:
			DrawAbilityTreeInfoPanel();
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
		// 顶部标题与收集进度已移入左信息栏（DrawLeftInfoPanel）
		GUILayout.Space(4f);
		// 图谱式：上部卡片网格（全宽2列大卡片）+ 底部详情条
		float gridHeight = ContentHeight - 24f; // 卡片区全高（详情已移入左栏）
		_genericScroll = DSTouchScroll.Handle(Code.UI.DSUIScroll.Begin(_genericScroll, new GUILayoutOption[] { GUILayout.ExpandWidth(true), GUILayout.Height(gridHeight) }), GenericScrollArea());
		int num = 2;
		for (int i = 0; i < 13; i += num)
		{
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			for (int j = 0; j < num && i + j < 13; j++)
			{
				int tier = i + j + 1;
				DrawRealmCardCompact(tier);
				if (j < num - 1 && i + j + 1 < 13)
				{
					GUILayout.Space(16f);
				}
			}
			GUILayout.EndHorizontal();
			GUILayout.Space(16f);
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

	private void DrawRealmCardCompact(int tier)
	{
		Color tierColor = DSUITheme.GetTierColor(tier);
		string tierName = UILocalization.GetTierName(tier);
		bool flag = _selectedRealmTier == tier;
		bool flag2 = tier <= GetUnlockedRealmCount();
		float num = Mathf.Min(290f, ((_windowRect).width - 246f - 40f) / 2f); // 卡片宽（2列大卡片）
		// v0.26.41：卡片高度按「阶位名 + 阶数」的实测换行高算（大字不再把卡片撑爆/裁掉）
		GUIStyle cardBadgeStyle = DSGUIStylePool.Label(18, FontStyle.Bold, false, TextAnchor.MiddleCenter);
		GUIStyle cardNameStyle = DSGUIStylePool.Label(16, FontStyle.Bold, false, TextAnchor.MiddleLeft);
		GUIStyle cardSubStyle = DSGUIStylePool.Label(12, FontStyle.Normal, false, TextAnchor.MiddleLeft);
		string cardSubText = ""; // v0.46.12：去掉"X阶"小字，只保留境界名称
		float cardBadge = Mathf.Max(44f, Code.UI.DSUIText.Height(tier.ToString(), cardBadgeStyle, 300f) + 10f);
		float cardNameH = Code.UI.DSUIText.Height(tierName, cardNameStyle, num - cardBadge - 24f);
		float cardSubH = Code.UI.DSUIText.Height(cardSubText, cardSubStyle, num - cardBadge - 24f);
		float num2 = Mathf.Max(110f, 32f + Mathf.Max(cardBadge, cardNameH + 4f + cardSubH) + 14f);
		Color backgroundColor = GUI.backgroundColor;
		if (flag)
		{
			GUI.backgroundColor = new Color(tierColor.r * 0.4f, tierColor.g * 0.4f, tierColor.b * 0.4f, 1f);
		}
		else if (flag2)
		{
			GUI.backgroundColor = new Color(0.15f, 0.15f, 0.2f, 1f);
		}
		else
		{
			GUI.backgroundColor = new Color(0.08f, 0.08f, 0.1f, 1f);
		}
		Rect rect = GUILayoutUtility.GetRect(num, num2);
		GUI.Box(rect, "");
		GUI.backgroundColor = backgroundColor;
		Rect val = new Rect((rect).x + 12f, (rect).y + 32f, cardBadge, cardBadge);
		GUI.DrawTexture(val, (Texture)(object)DSUITheme.GetTierGradientTexture(tier));
		GUI.color = Color.white;
		Rect val2 = val;
		string text = tier.ToString();
		GUI.color = Color.white;
		GUI.Label(val2, text, cardBadgeStyle);
		GUI.color = Color.white;
		Rect val4 = new Rect((rect).x + 12f + cardBadge + 12f, (rect).y + 32f, num - cardBadge - 34f, cardNameH);
		GUI.color = (Color)(flag2 ? tierColor : new Color(0.5f, 0.5f, 0.5f));
		GUI.Label(val4, tierName, cardNameStyle);
		GUI.color = Color.white;
		Rect val5 = new Rect((rect).x + 12f + cardBadge + 12f, (rect).y + 32f + cardNameH + 4f, num - cardBadge - 34f, cardSubH);
		GUI.color = new Color(0.6f, 0.6f, 0.6f);
		GUI.Label(val5, cardSubText, cardSubStyle);
		GUI.color = Color.white;
		if ((int)Event.current.type == 0 && (rect).Contains(Event.current.mousePosition))
		{
			_selectedRealmTier = (flag ? (-1) : tier);
			Event.current.Use();
		}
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
		float num3 = Mathf.Clamp(((_windowRect).width - 246f) * 0.4f, 180f, 380f);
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
		float num8 = Mathf.Clamp(((_windowRect).width - 246f) * 0.3f, 100f, 250f);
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
