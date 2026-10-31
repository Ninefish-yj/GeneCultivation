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

namespace Code.UI;

public class AbilityCodexPanel : MonoBehaviour
{
	private enum Tab
	{
		RealmCodex,
		Pact,          // v0.25.102：协定（序言入口，第 2 位；仅叙事展示，零机制）
		AbilityCodex,
		Cultivators,
		Stats,
		Sect,
		Disaster,
		Divine
	}

	private bool _visible;

	private bool _wasVisible;

	private Rect _windowRect;

	private bool _isResizing;
		private Vector2 _resizeStartMouse;
		private Vector2 _resizeStartSize;

	private const float MIN_WINDOW_W = 600f;

	private const float MIN_WINDOW_H = 500f;

	private const float MAX_WINDOW_W = 1600f;

	private const float MAX_WINDOW_H = 1200f;

	private const float DEFAULT_W = 850f;

	private const float DEFAULT_H = 700f;

	private static float _savedWidth = 850f;

	private static float _savedHeight = 700f;

	private static bool _sizeLoaded = false;


	private const float DOUBLE_CLICK_INTERVAL = 0.3f;

	private Tab _currentTab;

	private Vector2 _listScroll;

	private Vector2 _detailScroll;

	private long _selectedActorId;

	private Vector2 _genericScroll;

	private int _selectedRealmTier;


	private string _newSectName;

	private string _selectedSectId;  // 当前选中展开详情的组织ID

	private string _statusMessage;

	private float _statusTimer;

	private float _lastRescanTime;



	private int _currentFontSize;
	// 样式懒加载缓存（指南铁律：OnGUI 内禁止每帧 new GUIStyle）
	private GUIStyle _periodicDetailStyle;

	// 自绘窗口拖动状态（基因图谱同款）
	private bool _isDragging;

	private Vector2 _dragStartMouse;

	private Vector2 _dragStartWindowPos;

	private static readonly string[] TabNames = new string[8]
	{
		UILocalization.Get("tab_realm_codex"),
		UILocalization.Get("tab_pact"),
		UILocalization.Get("tab_ability_codex"),
		UILocalization.Get("tab_cultivators"),
		UILocalization.Get("tab_stats"),
		UILocalization.Get("tab_sect"),
		UILocalization.Get("tab_disaster"),
		UILocalization.Get("tab_dimension")
	};

	private static readonly string[] TabKeys = new string[8] { "tab_realm_codex", "tab_pact", "tab_ability_codex", "tab_cultivators", "tab_stats", "tab_sect", "tab_disaster", "tab_dimension" };

	private float ContentHeight => Mathf.Max(200f, (_windowRect).height - 130f);

	private float SpacingSmall => Mathf.Max(6f, (float)_currentFontSize * 0.4f);

	private float SpacingMedium => Mathf.Max(10f, (float)_currentFontSize * 0.7f);

	private float SpacingLarge => Mathf.Max(14f, (float)_currentFontSize);

	private void Awake()
	{
		if (_sizeLoaded)
		{
			(_windowRect).width = Mathf.Max(_savedWidth, 600f);
			(_windowRect).height = Mathf.Max(_savedHeight, 500f);
		}
	}

	private void Update()
	{
		// Android返回键(=Esc)关闭（优先于其他快捷键，避免返回键误触开关）
		if (Input.GetKeyDown(KeyCode.Escape) && _visible)
		{
			_visible = false;
		}
		if ((Input.GetKey((KeyCode)304) || Input.GetKey((KeyCode)303)) && Input.GetKeyDown((KeyCode)108))
		{
			_visible = !_visible;
		}
		// 维度空间快捷键检测（Shift+B，原在ModClass.Update中但BasicMod非MonoBehaviour不执行）
		try { Code.UI.DimensionRealmWindow.CheckHotkey(); } catch { }

		// 建筑放置模式处理
		try
		{
// 			Code.UI.BuildPlacementMode.HandleKey();
// 			if (Code.UI.BuildPlacementMode.IsActive && Input.GetMouseButtonDown(0))
			{
				Vector2 mousePos = World.world.getMousePos();
// 				Code.UI.BuildPlacementMode.HandleMouseClick(new Vector3(mousePos.x, 0, mousePos.y));
			}
		}
		catch { }

		// 旧境界建筑王国一次性迁移（读档后首次tick执行，消除小地图图标渲染空引用）
// 		try { Code.Realm.RealmBuildings.MigrateLegacyBuildingKingdoms(); } catch { }
		if (_statusTimer > 0f)
		{
			_statusTimer -= Time.deltaTime;
			if (_statusTimer <= 0f)
			{
				_statusMessage = "";
			}
		}
	}

	private void OnGUI()
	{
		// 建筑放置模式OnGUI
// 		try { Code.UI.BuildPlacementMode.OnGUI(); } catch { }

		if (_visible != _wasVisible)
		{
			if (_visible)
			{
				MouseOverlayBlocker.RequestBlock();
			}
			else
			{
				MouseOverlayBlocker.ReleaseBlock();
			}
			_wasVisible = _visible;
		}
		// 如果维度空间窗口可见，跳过超能图鉴面板的绘制，避免上下两层重叠
		if (Code.UI.DimensionRealmWindow.IsVisible())
		{
			// 仍然绘制基因图谱窗口和维度空间窗口
			GeneGraphWindow.Instance.OnGUI();
			try { Code.UI.DimensionRealmWindow.Instance.OnGUI(); } catch { }
			return;
		}

		if (_visible)
		{
			Event current = Event.current;
			bool flag = current != null && (_windowRect).Contains(current.mousePosition);
			MouseOverlayBlocker.UpdateBlockArea(_windowRect, flag); // 仅鼠标在窗口内时阻挡 UGUI（离开窗口立即放行地图操作）
			// === 图谱式自绘窗口（布局仍为流式）===
			Rect titleRect = new Rect(_windowRect.x, _windowRect.y, _windowRect.width, 30f);
			Rect closeRect = new Rect(_windowRect.xMax - 44f, _windowRect.y + 1f, 40f, 30f);
			// 拖动：MouseDrag/MouseUp 在绘制前处理（不影响控件）
			if (current != null && current.type == EventType.MouseDrag && _isDragging)
			{
				_windowRect.position = _dragStartWindowPos + (current.mousePosition - _dragStartMouse);
				current.Use();
			}
			else if (current != null && current.type == EventType.MouseUp && _isDragging)
			{
				_isDragging = false;
				current.Use();
			}
			GUI.DrawTexture(_windowRect, DSUITheme.WindowBgTexture);
			GUI.DrawTexture(titleRect, DSUITheme.TitleBarBgTexture);
			GUI.color = DSUITheme.TitleText;
			GUI.Label(new Rect(titleRect.x + 12f, titleRect.y + 7f, titleRect.width - 60f, 22f), UILocalization.Get("panel_title"), DSGUIStylePool.Label(16, FontStyle.Bold));
			GUI.color = Color.white;
			GUI.color = new Color(0.9f, 0.3f, 0.3f);
			if (GUI.Button(closeRect, "×", DSGUIStylePool.Button(18, FontStyle.Bold)))
			{
				_visible = false;
				Event.current.Use();
			}
			GUI.color = Color.white;
			Rect contentRect = new Rect(_windowRect.x, _windowRect.y + 30f, _windowRect.width, _windowRect.height - 30f);
			GUILayout.BeginArea(contentRect);
			DrawWindowContent();
			GUILayout.EndArea();
			// 拖动启动检测：放在所有控件绘制之后，控件优先处理点击；
			// 若事件未被控件消费（仍为MouseDown）且鼠标在窗口空白区域（非关闭按钮/非调整手柄），则启动拖动
			Rect resizeHandle = new Rect(_windowRect.xMax - 22f, _windowRect.yMax - 22f, 20f, 20f);
			if (current != null && current.type == EventType.MouseDown && current.button == 0
			    && _windowRect.Contains(current.mousePosition)
			    && !closeRect.Contains(current.mousePosition)
			    && !resizeHandle.Contains(current.mousePosition))
			{
				_isDragging = true;
				_dragStartMouse = current.mousePosition;
				_dragStartWindowPos = _windowRect.position;
				current.Use();
			}
			// tooltip（屏幕坐标，Area 外绘制）
			if (!string.IsNullOrEmpty(GUI.tooltip))
			{
				Vector2 mousePosition = Event.current.mousePosition;
				string tooltip = GUI.tooltip;
				GUIContent val = new GUIContent(tooltip);
				Vector2 val2 = GUI.skin.label.CalcSize(val);
				float num3 = Mathf.Min(val2.x + 16f, (_windowRect).width - 20f);
				float num4 = val2.y + 8f;
				float num5 = mousePosition.x + 12f;
				float num6 = mousePosition.y + 12f;
				if (num5 + num3 > (_windowRect).width - 5f)
				{
					num5 = mousePosition.x - num3 - 12f;
				}
				if (num6 + num4 > (_windowRect).height - 5f)
				{
					num6 = mousePosition.y - num4 - 12f;
				}
				GUI.color = DSUITheme.PanelBg;
				GUI.DrawTexture(new Rect(num5, num6, num3, num4), (Texture)(object)Texture2D.whiteTexture);
				GUI.color = DSUITheme.BorderLight;
				GUI.DrawTexture(new Rect(num5, num6, num3, 1f), (Texture)(object)Texture2D.whiteTexture);
				GUI.DrawTexture(new Rect(num5, num6 + num4 - 1f, num3, 1f), (Texture)(object)Texture2D.whiteTexture);
				GUI.DrawTexture(new Rect(num5, num6, 1f, num4), (Texture)(object)Texture2D.whiteTexture);
				GUI.DrawTexture(new Rect(num5 + num3 - 1f, num6, 1f, num4), (Texture)(object)Texture2D.whiteTexture);
				GUI.color = DSUITheme.BodyText;
				GUI.Label(new Rect(num5 + 8f, num6 + 4f, num3 - 16f, num4 - 8f), tooltip);
				GUI.color = Color.white;
			}
			DrawResizeHandle();
			InputBlocker.ReportWindowRect(_windowRect);
			current = Event.current;
			if (current != null && (_windowRect).Contains(current.mousePosition) && ((int)current.type == 0 || (int)current.type == 1 || (int)current.type == 3 || (int)current.type == 6))
			{
				current.Use();
			}
		}

		// 绘制基因图谱窗口（独立于超能图鉴面板）
		GeneGraphWindow.Instance.OnGUI();

		// 绘制超能树窗口（v0.17.2：三系统联动的超能可视化展示）
		try { PrototypeWindow.Instance.OnGUI(); } catch { }
	}

	private void DrawWindowContent()
	{
		if (Time.realtimeSinceStartup - _lastRescanTime > 1f)
		{
			_lastRescanTime = Time.realtimeSinceStartup;
			AnnualTickManager.RebuildActiveList();
		}
		int num = Mathf.Clamp(Mathf.FloorToInt((_windowRect).width / 60f), 10, 24);
		int num2 = Mathf.Clamp(Mathf.FloorToInt((_windowRect).height / 50f), 10, 24);
		_currentFontSize = Mathf.Min(num, num2);
		using (DSGUISkinInjector.Inject(_currentFontSize))
		{
			GUILayout.BeginVertical(Array.Empty<GUILayoutOption>());
			DrawTabBar();
			GUILayout.Space(SpacingSmall);
			if (_currentTab != Tab.AbilityCodex)
			{
				// 图谱式：左侧信息栏 + 右侧内容区（谱系表需要全宽，不走此分支）
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				DrawLeftInfoPanel();
				GUILayout.Space(SpacingSmall);
				GUILayout.BeginVertical((GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
				DrawActiveTabContent();
				GUILayout.EndVertical();
				GUILayout.EndHorizontal();
			}
			else
			{
				DrawActiveTabContent();
			}
			GUILayout.EndVertical();
		}

	}

	private void DrawResizeHandle()
	{
			Rect val = new Rect((_windowRect).x + (_windowRect).width - 22f, (_windowRect).y + (_windowRect).height - 22f, 20f, 20f); // 屏幕坐标（Area 外调用）
		Color color = GUI.color;
		GUI.color = new Color(0.3f, 0.4f, 0.6f, 0.3f);
		GUI.DrawTexture(new Rect((val).x, (val).y, (val).width, (val).height), (Texture)(object)Texture2D.whiteTexture);
		GUI.color = new Color(0.6f, 0.75f, 1f, 0.9f);
		for (int i = 0; i < 3; i++)
		{
			GUI.DrawTexture(new Rect((val).x + 4f + (float)(i * 4), (val).yMax - 6f - (float)(i * 4), (float)(14 - i * 4), 2f), (Texture)(object)Texture2D.whiteTexture);
		}
		GUI.color = color;
		Event current = Event.current;
		if ((int)current.type == 0 && (val).Contains(current.mousePosition))
		{
			_isResizing = true;
			_resizeStartMouse = current.mousePosition;
			_resizeStartSize = new Vector2((_windowRect).width, (_windowRect).height);
			current.Use();
		}
		else if ((int)current.type == 3 && _isResizing)
		{
			// 修复：窗口宽高 = 起点宽高 + 鼠标相对增量（原实现把鼠标绝对坐标当宽高  窗口被拉至鼠标位置，巨大窗口盖住地图并被InputBlocker拦截）
			float maxW = Mathf.Max(600f, Screen.width - (_windowRect).x - 20f);
			float maxH = Mathf.Max(500f, Screen.height - (_windowRect).y - 20f);
			(_windowRect).width = Mathf.Clamp(_resizeStartSize.x + (current.mousePosition.x - _resizeStartMouse.x), 600f, maxW);
			(_windowRect).height = Mathf.Clamp(_resizeStartSize.y + (current.mousePosition.y - _resizeStartMouse.y), 500f, maxH);
			current.Use();
		}
		else if ((int)current.type == 1 && _isResizing)
		{
			_isResizing = false;
			_savedWidth = (_windowRect).width;
			_savedHeight = (_windowRect).height;
			_sizeLoaded = true;
			current.Use();
		}
	}

	private void DrawTabBar()
	{
		// 页签栏：实心分段卡（基因图谱风格） 选中=金褐提亮+金色描边，未选中=深蓝灰卡
		int tabCount = TabNames.Length;
		int tabHeight = _currentFontSize + 14;
		float space = 2f;
		float totalW = _windowRect.width - 68f; // 预留语言切换按钮(50+2)
		float tabW = (totalW - (tabCount - 1) * space) / tabCount;

		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		for (int i = 0; i < tabCount; i++)
		{
			bool isActive = (_currentTab == (Tab)i);
			Rect tabRect = GUILayoutUtility.GetRect(tabW, tabHeight);

			// 背景：实心色块（与谱系表格子同款技术）
			Color tabBg = isActive ? new Color(0.31f, 0.29f, 0.23f, 1f) : new Color(0.15f, 0.16f, 0.20f, 1f);
			GUI.color = tabBg;
			GUI.DrawTexture(tabRect, Texture2D.whiteTexture);
			GUI.color = Color.white;

			// 选中：金色描边（顶部+底部细线，同谱系表选中金框风格）
			if (isActive)
			{
				GUI.color = DSUITheme.AccentGold;
				GUI.DrawTexture(new Rect(tabRect.x, tabRect.y, tabRect.width, 2f), Texture2D.whiteTexture);
				GUI.DrawTexture(new Rect(tabRect.x, tabRect.yMax - 2f, tabRect.width, 2f), Texture2D.whiteTexture);
				GUI.color = Color.white;
			}

			// 文字（样式来自池，颜色用 GUI.color）
			GUIStyle ts = DSGUIStylePool.Label(_currentFontSize, isActive ? FontStyle.Bold : FontStyle.Normal, false, TextAnchor.MiddleCenter);
			GUI.color = isActive ? DSUITheme.TitleText : DSUITheme.BodyText;
			GUI.Label(tabRect, UILocalization.Get(TabKeys[i]), ts);
			GUI.color = Color.white;

			// 点击检测（左键按下即切换）
			if (Event.current.type == EventType.MouseDown && Event.current.button == 0 && tabRect.Contains(Event.current.mousePosition))
			{
				_currentTab = (Tab)i;
				_genericScroll = Vector2.zero;
				Event.current.Use();
			}

			if (i < tabCount - 1) GUILayout.Space(space);
		}

		GUILayout.EndHorizontal();
	}
	private void DrawActiveTabContent()
	{
		switch (_currentTab)
		{
		case Tab.RealmCodex:
			DrawTabRealmCodex();
			break;
		case Tab.Pact:
			DrawTabPact();
			break;
		case Tab.AbilityCodex:
			DrawTabAbilityCodex();
			break;
		case Tab.Cultivators:
			DrawTabCultivators();
			break;
		case Tab.Stats:
			DrawTabStats();
			break;
		case Tab.Sect:
			DrawTabSect();
			break;
		case Tab.Disaster:
			DrawTabDisaster();
			break;
		case Tab.Divine:
			DrawTabDivine();
			break;
		}
		if (!string.IsNullOrEmpty(_statusMessage))
		{
			GUILayout.Space(SpacingSmall);
			DSGUIHelper.ColoredLabel(_statusMessage, DSUITheme.SecondaryText, _currentFontSize - 2, (FontStyle)0);
		}
	}

	private void DrawLeftInfoPanel()
	{
		GUILayout.BeginVertical((GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Width(246f) });
		GUILayout.BeginVertical("box", (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Width(246f) });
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
		case Tab.Cultivators:
		{
			if (_selectedActorId >= 0)
			{
				Actor viewActor = FindActor(_selectedActorId);
				if (viewActor != null)
				{
					int realmTier = CultivationData.GetRealmTier(viewActor);
					DSGUIHelper.ColoredLabel(viewActor.getName(), DSUITheme.AccentGold, _currentFontSize, (FontStyle)0);
					GUILayout.Space(4f);
					DrawInfoRow(UILocalization.CurrentLanguage == "en" ? "Realm" : UILocalization.Get("codex_tier"), GetTierName(realmTier), "#FFD700");
					DrawInfoRow(UILocalization.CurrentLanguage == "en" ? "Turbulence" : UILocalization.Get("codex_turbulence"), CultivationData.GetTurbulence(viewActor).ToString("F1"), "#FF6060");
					DrawInfoRow(UILocalization.CurrentLanguage == "en" ? "Energy" : UILocalization.Get("codex_energy"), CultivationData.GetEnergy(viewActor).ToString("F0"), "#7AB8FF");
					string rankName = SectManager.GetRankName(CultivationData.GetSectRank(viewActor));
					if (!string.IsNullOrEmpty(rankName))
					{
						float cultBoost = Code.Core.EnergyTurbulenceCalculator.GetSectCultivationBoost(viewActor);
						if (cultBoost > 0f)
						{
							rankName += string.Format(UILocalization.Get("sect_cult_boost"), Mathf.RoundToInt(cultBoost * 100f));
						}
						DrawInfoRow(UILocalization.CurrentLanguage == "en" ? "Sect" : UILocalization.Get("unit_sect"), rankName, "#FFD37A");
					}
				}
			}
			else
			{
				DSGUIHelper.ColoredLabel(UILocalization.Get("select_cultivator"), DSUITheme.SecondaryText, _currentFontSize - 1, (FontStyle)0);
			}
			break;
		}
		case Tab.Stats:
			DSGUIHelper.ColoredLabel(UILocalization.CurrentLanguage == "en" ? "Global statistics of civilizations and cultivation" : UILocalization.Get("codex_global_stats"), DSUITheme.BodyText, _currentFontSize - 1, (FontStyle)0);
			break;
		case Tab.Sect:
			DSGUIHelper.ColoredLabel(UILocalization.CurrentLanguage == "en" ? "Factions and camps across the map" : UILocalization.Get("codex_factions"), DSUITheme.BodyText, _currentFontSize - 1, (FontStyle)0);
			break;
		case Tab.Disaster:
			DSGUIHelper.ColoredLabel(UILocalization.CurrentLanguage == "en" ? "Records of world-threatening disasters" : UILocalization.Get("codex_world_threat"), DSUITheme.BodyText, _currentFontSize - 1, (FontStyle)0);
			break;
		case Tab.Pact:
            // v0.25.102：左栏只放一句基调，四幕正文在右栏 DrawTabPact
			DSGUIHelper.ColoredLabel(UILocalization.Get("pact_note"), DSUITheme.BodyText, _currentFontSize - 1, (FontStyle)0);
			break;
		case Tab.Divine:
			DSGUIHelper.ColoredLabel(UILocalization.CurrentLanguage == "en" ? "The final layers of the path to godhood" : UILocalization.Get("codex_singularity_final"), DSUITheme.BodyText, _currentFontSize - 1, (FontStyle)0);
			break;
		}
		GUILayout.EndVertical();
		GUILayout.EndVertical();
	}

	private void DrawTabRealmCodex()
	{
		// 顶部标题与收集进度已移入左信息栏（DrawLeftInfoPanel）
		GUILayout.Space(4f);
		// 图谱式：上部卡片网格（全宽2列大卡片）+ 底部详情条
		float gridHeight = ContentHeight - 24f; // 卡片区全高（详情已移入左栏）
		_genericScroll = GUILayout.BeginScrollView(_genericScroll, new GUILayoutOption[] { GUILayout.ExpandWidth(true), GUILayout.Height(gridHeight) });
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
		GUILayout.EndScrollView();

	}

	private int GetUnlockedRealmCount()
	{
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
		return num;
	}

	private void DrawRealmCardCompact(int tier)
	{
		Color tierColor = DSUITheme.GetTierColor(tier);
		string tierName = UILocalization.GetTierName(tier);
		bool flag = _selectedRealmTier == tier;
		bool flag2 = tier <= GetUnlockedRealmCount();
		float num = Mathf.Min(290f, ((_windowRect).width - 246f - 40f) / 2f); // 卡片宽（2列大卡片）
		float num2 = 110f;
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
		Rect val = new Rect((rect).x + 12f, (rect).y + 32f, 44f, 44f);
		GUI.DrawTexture(val, (Texture)(object)DSUITheme.GetTierGradientTexture(tier));
		GUI.color = Color.white;
		Rect val2 = val;
		string text = tier.ToString();
		GUI.color = Color.white;
		GUI.Label(val2, text, DSGUIStylePool.Label(18, (FontStyle)1, false, (TextAnchor)4));
		GUI.color = Color.white;
		Rect val4 = new Rect((rect).x + 68f, (rect).y + 32f, num - 78f, 28f);
		GUI.color = (Color)(flag2 ? tierColor : new Color(0.5f, 0.5f, 0.5f));
		GUI.Label(val4, tierName, DSGUIStylePool.Label(16, (FontStyle)1, false, (TextAnchor)3));
		GUI.color = Color.white;
		Rect val5 = new Rect((rect).x + 68f, (rect).y + 66f, num - 78f, 24f);
		GUI.color = new Color(0.6f, 0.6f, 0.6f);
		GUI.Label(val5, string.Format(UILocalization.Get("realm_tier_fmt"), tier), DSGUIStylePool.Label(12, FontStyle.Normal, false, (TextAnchor)3));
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

	private void DrawTabAbilityCodex()
	{
		// v0.26.0：旧 8×7 谱系表已删除（不做旧兼容）；改为「35 原素基因」两条链平铺 + 选中详情
		DSGUIHelper.Title(UILocalization.Get("ability_codex_title"), _currentFontSize + 2);
		DSGUIHelper.Separator();
		DSGUIHelper.ColoredLabel(UILocalization.Get("ability_periodic_desc"), DSUITheme.SecondaryText, _currentFontSize - 2, FontStyle.Italic);
		GUILayout.Space(6f);
		_genericScroll = GUILayout.BeginScrollView(_genericScroll, new GUILayoutOption[] { GUILayout.ExpandWidth(true), GUILayout.Height(ContentHeight - 168f) });
		DrawGeneChain(ElementDef.ChainEssence);
		GUILayout.Space(12f);
		DrawGeneChain(ElementDef.ChainMechanism);
		GUILayout.Space(8f);
		GUILayout.EndScrollView();
		DrawGeneDetail();
	}

	// ============ 35 原素基因（2 条链平铺，v0.26.0） ============
	private int _selectedPeriodicNumber = 1;

	// v0.26.1：组合查询缓存（基因 id → 关联超能列表，避免 OnGUI 每帧全表扫描）
	private readonly Dictionary<string, List<Code.Realm.Prototype.PrototypeDef>> _comboCache = new Dictionary<string, List<Code.Realm.Prototype.PrototypeDef>>();   // v0.26.0：选中基因序数（链A 1..24 / 链B 25..36）

	private static readonly string[] _chainTitlesZh = new string[] { "链A · 本质原素（决定超能「是什么」）", "链B · 机制原素（决定超能「怎么作用」）" };
	private static readonly string[] _chainTitlesEn = new string[] { "Chain A · Essence (WHAT an ability is)", "Chain B · Mechanism (HOW an ability works)" };

	/// <summary>画一条链：标题 + 位点格（链A 24 位、链B 12 位；神创位 24 留空显示为封印）</summary>
	private void DrawGeneChain(int group)
	{
		bool en = UILocalization.CurrentLanguage == "en";
		int slots = group == ElementDef.ChainEssence ? ElementDef.ChainEssenceSlots : ElementDef.ChainMechanismSlots;
		int perRow = 6;
		float cellW = Mathf.Max(96f, ((_windowRect).width - 96f) / perRow);
		float cellH = 46f;

		GUI.color = group == ElementDef.ChainEssence ? DSUITheme.AccentGold : new Color(0.62f, 0.82f, 1f);
		GUILayout.Label(en ? _chainTitlesEn[group] : _chainTitlesZh[group], DSGUIStylePool.Label(_currentFontSize, FontStyle.Bold));
		GUI.color = Color.white;
		GUILayout.Space(4f);

		for (int i = 1; i <= slots; i++)
		{
			if ((i - 1) % perRow == 0) GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			var elem = ElementDef.GetByGroupPeriod(group, i);
			DrawGeneCell(elem, group, i, cellW, cellH, en);
			if (i % perRow == 0 || i == slots) GUILayout.EndHorizontal();
		}
	}

	/// <summary>单个位点格：编码 + 名称（未定义位点=封印）</summary>
	private void DrawGeneCell(ElementDef.ElementInfo e, int group, int slot, float cellW, float cellH, bool en)
	{
		int number = group == ElementDef.ChainEssence ? slot : ElementDef.ChainEssenceSlots + slot;
		bool selected = _selectedPeriodicNumber == number;
		bool sealedSlot = e == null;

		Color bg = sealedSlot ? new Color(0.16f, 0.14f, 0.14f, 1f)
				 : selected ? new Color(0.45f, 0.38f, 0.20f, 1f)
				 : new Color(0.22f, 0.20f, 0.28f, 1f);
		Rect r = GUILayoutUtility.GetRect(cellW, cellH);
		Color prev = GUI.color;
		GUI.color = bg;
		GUI.DrawTexture(r, Texture2D.whiteTexture);
		GUI.color = prev;
		if (selected)
		{
			GUI.color = DSUITheme.AccentGold;
			GUI.DrawTexture(new Rect(r.x, r.y, r.width, 2f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.x, r.yMax - 2f, r.width, 2f), Texture2D.whiteTexture);
			GUI.color = Color.white;
		}

		GUI.color = sealedSlot ? new Color(0.55f, 0.5f, 0.5f) : new Color(0.75f, 0.78f, 0.85f);
		GUI.Label(new Rect(r.x + 4f, r.y + 1f, 60f, 12f), number.ToString(), DSGUIStylePool.Label(8, FontStyle.Normal, false, TextAnchor.UpperLeft));
		GUI.color = Color.white;

		// v0.26.3：优先画基因图标（GameResources/ui/gene_icons/<id>.png），拿不到退回文字
		Sprite icon = sealedSlot ? null : GeneIconCache.Get(e.Id);
		if (icon != null)
		{
			float pad = 3f;
			float side = cellH - pad * 2f - 12f;
			GUI.DrawTexture(new Rect(r.x + (r.width - side) * 0.5f, r.y + 12f, side, side), icon.texture, ScaleMode.ScaleToFit, true);
		}
		string label = sealedSlot ? (en ? "SEALED" : "封印") : (en ? e.NameEn : e.NameZh);
		if (label.Length > 6) label = label.Substring(0, 6);
		GUI.color = sealedSlot ? new Color(0.6f, 0.55f, 0.55f) : Color.white;
		GUI.Label(new Rect(r.x + 2f, r.y + 13f, cellW - 4f, cellH - 15f), label, DSGUIStylePool.Label(11, FontStyle.Bold, true, TextAnchor.MiddleCenter));
		GUI.color = Color.white;

		if (!sealedSlot && GUI.Button(r, "", GUIStyle.none)) _selectedPeriodicNumber = number;
	}

	/// <summary>选中基因详情（链/位点/名称/描述/效果/解锁条件）</summary>
	private void DrawGeneDetail()
	{
		bool en = UILocalization.CurrentLanguage == "en";
		ElementDef.ElementInfo e = FindElementByNumber(_selectedPeriodicNumber);
		if (_periodicDetailStyle == null)
		{
			_periodicDetailStyle = new GUIStyle(GUI.skin.box);
			_periodicDetailStyle.padding = new RectOffset(10, 10, 6, 6);
		}
		GUILayout.BeginVertical(_periodicDetailStyle, new GUILayoutOption[] { GUILayout.MinHeight(110f) });
		if (e == null)
		{
			DSGUIHelper.ColoredLabel(en ? "Select an essence gene above" : "请在上方选择一个原素基因", DSUITheme.SecondaryText, _currentFontSize - 1, FontStyle.Normal);
			GUILayout.EndVertical();
			return;
		}
		int number = ElementDef.GetNumber(e);
		// v0.26.3：详情顶部展示基因图标（48×48），无图标时仅显示符号
		Sprite detailIcon = GeneIconCache.Get(e.Id);
		if (detailIcon != null)
		{
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label(detailIcon.texture, new GUILayoutOption[] { GUILayout.Width(48f), GUILayout.Height(48f) });
			GUILayout.EndHorizontal();
		}
		bool isEssence = e.Group == ElementDef.ChainEssence;
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUI.color = isEssence ? DSUITheme.AccentGold : new Color(0.62f, 0.82f, 1f);
		GUILayout.Label("[" + number + "] " + e.Symbol, DSGUIStylePool.Label(24, FontStyle.Bold, false, TextAnchor.MiddleCenter), new GUILayoutOption[] { GUILayout.Width(90f) });
		GUI.color = Color.white;
		GUILayout.BeginVertical(Array.Empty<GUILayoutOption>());
		GUILayout.Label(e.NameZh + " / " + e.NameEn, DSGUIStylePool.Label(15, FontStyle.Bold));
		GUI.color = new Color(0.75f, 0.78f, 0.85f);
		GUILayout.Label((isEssence ? (en ? "Chain A · Essence  #" : "链A · 本质  #") : (en ? "Chain B · Mechanism  #" : "链B · 机制  #")) + e.Period
			+ "   ·   " + EffectTypeName(e.EffectType, en) + " +" + e.EffectValue.ToString("0.#")
			+ "   ·   " + UnlockTypeName(e.UnlockType, en), DSGUIStylePool.Label(11));
		GUI.color = Color.white;
		GUILayout.EndVertical();
		GUILayout.EndHorizontal();
		GUILayout.Space(4f);
		GUI.color = new Color(0.9f, 0.9f, 0.9f);
		GUILayout.Label(en ? e.DescEn : e.DescZh, DSGUIStylePool.Label(11, FontStyle.Normal, true));
		GUI.color = Color.white;
		// v0.26.2（P3）：机制基因显示 6 档强度曲线（显形→顶点）
		if (ElementDef.HasTierCurve(e))
		{
			var cb = new System.Text.StringBuilder(en ? "Tiers (ExpressionLevel 0-5): " : "六档强度（表达层级 0-5）：");
			for (int lv = 0; lv < e.EffectValues.Length; lv++)
			{
				if (lv > 0) cb.Append(" → ");
				cb.Append(e.EffectValues[lv].ToString("0.#"));
			}
			DSGUIHelper.ColoredLabel(cb.ToString(), DSUITheme.SecondaryText, _currentFontSize - 2, FontStyle.Normal);
		}		// v0.26.1：组合查询 —— 该原素基因能组合出哪些超能（本质→多超能 / 机制→多超能）
		DrawComboLine(e, en);
		GUILayout.EndVertical();
	}

	/// <summary>v0.26.1：组合行（列出该原素参与组合的超能数量与前几个名字；结果按基因 id 缓存）</summary>
	private void DrawComboLine(ElementDef.ElementInfo e, bool en)
	{
		List<Code.Realm.Prototype.PrototypeDef> list;
		if (!_comboCache.TryGetValue(e.Id, out list))
		{
			list = e.Group == ElementDef.ChainEssence
				? Code.Realm.Prototype.GeneComboBus.AbilitiesOfEssence(e.Id)
				: Code.Realm.Prototype.GeneComboBus.AbilitiesOfMechanism(e.Id);
			_comboCache[e.Id] = list;
		}
		if (list == null || list.Count == 0) return;
		GUILayout.Space(3f);
		DSGUIHelper.ColoredLabel((en ? "Abilities combining this gene: " : "由此原素组合出的超能：") + list.Count
			+ (en ? "" : " 个"), DSUITheme.SecondaryText, _currentFontSize - 2, FontStyle.Normal);
		int show = Mathf.Min(6, list.Count);
		var sb = new System.Text.StringBuilder();
		for (int i = 0; i < show; i++)
		{
			if (i > 0) sb.Append(" / ");
			sb.Append(list[i].NameZh);
		}
		if (list.Count > show) sb.Append(en ? " ..." : " …");
		GUILayout.Label(sb.ToString(), DSGUIStylePool.Label(_currentFontSize - 1, FontStyle.Normal, true));
	}

	/// <summary>效果类型中文/英文短名（仅展示用，枚举原样不动）</summary>
	private static string EffectTypeName(GeneEffectType t, bool en)
	{
		if (en) return t.ToString();
		switch (t)
		{
			case GeneEffectType.AttackBonus: return "攻击加成";
			case GeneEffectType.DefenseBonus: return "防御加成";
			case GeneEffectType.SpeedBonus: return "速度加成";
			case GeneEffectType.HealthBonus: return "生命加成";
			case GeneEffectType.DamageReduction: return "伤害减免";
			case GeneEffectType.Lifesteal: return "吸取";
			case GeneEffectType.SpecialAbility: return "特殊能力";
			default: return t.ToString();
		}
	}

	/// <summary>解锁条件类型短名（仅展示用）</summary>
	private static string UnlockTypeName(GeneUnlockType t, bool en)
	{
		if (en) return t.ToString();
		switch (t)
		{
			case GeneUnlockType.CombatDefense: return "战斗坚守";
			case GeneUnlockType.CombatKills: return "战斗击破";
			case GeneUnlockType.ContinuousCultivation: return "持续修炼";
			case GeneUnlockType.LowCorruption: return "低失控";
			case GeneUnlockType.DeepEnlightenment: return "深度觉醒";
			case GeneUnlockType.Ritual: return "至高仪式";
			case GeneUnlockType.AbilityUses: return "超能施放";
			case GeneUnlockType.EnergyThreshold: return "能量阈值";
			case GeneUnlockType.AgeRequirement: return "岁月淬炼";
			case GeneUnlockType.DomainMaintain: return "领域维持";
			case GeneUnlockType.SourceUnknown: return "本源";
			default: return t.ToString();
		}
	}

	private ElementDef.ElementInfo FindElementByNumber(int number)
	{
		foreach (var elem in ElementDef.AllElements)
		{
			if (ElementDef.GetNumber(elem) == number) return elem;
		}
		return null;
	}

	/// <summary>
	/// v0.25.102：「协定」页——《超能协定》序言四幕（起源/混乱/协定/秩序）。
	/// 纯叙事：不读不写任何数值/判定，文案全部来自 Locales（pact_act_1..4 / pact_note）。
	/// 每幕文案格式：第一行=幕名，其余行=原著原文 + 解说（解说行以 ▸ 开头）。
	/// </summary>
	private void DrawTabPact()
	{
		float contentH = ContentHeight - 8f;
		_genericScroll = GUILayout.BeginScrollView(_genericScroll, new GUILayoutOption[] { GUILayout.ExpandWidth(true), GUILayout.Height(contentH) });
		GUILayout.Space(4f);
		DSGUIHelper.Title(UILocalization.Get("tab_pact"), _currentFontSize + 2);
		GUILayout.Space(SpacingSmall);
		for (int act = 1; act <= 4; act++)
		{
			DrawPactAct(act);
			GUILayout.Space(SpacingMedium);
		}
		DSGUIHelper.Separator();
		GUILayout.Space(SpacingSmall);
		DSGUIHelper.ColoredLabel(UILocalization.Get("pact_note"), DSUITheme.SecondaryText, _currentFontSize - 1, FontStyle.Normal);
		GUILayout.Space(SpacingLarge);
		GUILayout.EndScrollView();
	}

	/// <summary>序言一幕：幕名（金色小标题）+ 原文/解说段落</summary>
	private void DrawPactAct(int pActIndex)
	{
		string raw = UILocalization.Get("pact_act_" + pActIndex);
		if (string.IsNullOrEmpty(raw)) return;
		string[] lines = raw.Split('\n');
		DSGUIHelper.ColoredLabel(lines[0].Trim(), DSUITheme.AccentGold, _currentFontSize, FontStyle.Bold);
		GUILayout.Space(4f);
		for (int i = 1; i < lines.Length; i++)
		{
			string line = lines[i];
			if (string.IsNullOrEmpty(line)) continue;
			bool isNote = line.StartsWith("▸");
			DSGUIHelper.ColoredLabel(line, isNote ? DSUITheme.SecondaryText : DSUITheme.BodyText,
				_currentFontSize - 1, isNote ? FontStyle.Italic : FontStyle.Normal);
			GUILayout.Space(2f);
		}
	}

	private void DrawTabCultivators()
	{
		DSGUIHelper.Title(UILocalization.Get("cultivator_list"), _currentFontSize + 2);
		DSGUIHelper.Separator();
		_genericScroll = GUILayout.BeginScrollView(_genericScroll, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height(ContentHeight) });
		List<long> activeIds = GetActiveIds();
		int count = activeIds.Count;
		int num2 = 0;
		float num3 = 0f;
		foreach (long item in activeIds)
		{
			Actor val = FindActor(item);
			if (val != null)
			{
								{
					num2++;
				}
				num3 += CultivationData.GetTurbulence(val);
			}
		}
		if (count > 0)
		{
			num3 /= (float)count;
		}
		DrawInfoRow(UILocalization.Get("total_cultivators"), count.ToString(), "#FFD700");

		DrawInfoRow(UILocalization.Get("avg_turbulence"), $"{num3:F1}", (num3 >= 70f) ? "#FF6060" : ((num3 >= 50f) ? "#FFD060" : "#80FF80"));
		GUILayout.Space(10f);
		bool en = UILocalization.CurrentLanguage == "en";
		// ===== 前十排行榜（按战力降序） =====
		List<KeyValuePair<long, float>> ranked = new List<KeyValuePair<long, float>>();
		foreach (long item2 in activeIds)
		{
			Actor val2 = FindActor(item2);
			if (val2 != null)
			{
				ranked.Add(new KeyValuePair<long, float>(item2, CalculatePower(val2, CultivationData.GetRealmTier(val2))));
			}
		}
		ranked.Sort((KeyValuePair<long, float> a, KeyValuePair<long, float> b) => b.Value.CompareTo(a.Value));
		int show = Mathf.Min(10, ranked.Count);
		for (int i = 0; i < show; i++)
		{
			Actor val3 = FindActor(ranked[i].Key);
			if (val3 != null)
			{
				DrawCultivatorCard(val3, ranked[i].Key, i + 1, ranked[i].Value);
			}
		}
		if (show == 0)
		{
			DSGUIHelper.ColoredLabel(en ? "No cultivators yet." : UILocalization.Get("codex_no_awakened"), DSUITheme.SecondaryText, _currentFontSize - 1, (FontStyle)0);
		}
		GUILayout.EndScrollView();
	}

	private float CalculatePower(Actor actor, int tier)
	{
		float num = (float)tier * 1000f;
		float qi = CultivationData.GetEnergy(actor);
		float num2 = qi * 1f;
		int num3 = 0;
		float num4 = (float)num3 * 200f;
		float turbulence = CultivationData.GetTurbulence(actor);
		float num5 = turbulence * 5f;
		float num6 = num + num2 + num4 - num5;
		return Mathf.Max(0f, num6);
	}

	private void DrawCultivatorCard(Actor actor, long id, int rank = 0, float power = 0f)
	{
		bool en = UILocalization.CurrentLanguage == "en";
		int realmTier = CultivationData.GetRealmTier(actor);
		float qi = CultivationData.GetEnergy(actor);
		float turbulence = CultivationData.GetTurbulence(actor);
		float qiThreshold = RealmJudge.GetQiThreshold(realmTier + 1);
		bool flag = _selectedActorId == id;
		Color tierColor = DSUITheme.GetTierColor(realmTier);
		Color backgroundColor = GUI.backgroundColor;
		GUI.backgroundColor = (flag ? DSUITheme.CardBgActive : DSUITheme.CardBg);
		GUILayout.BeginVertical((GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
		GUI.backgroundColor = backgroundColor;
		GUILayout.Space(12f);
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		string arg = rank switch
		{
			3 => "#CD7F32", 
			2 => "#C0C0C0", 
			1 => "#FFD700", 
			_ => "#8A8490", 
		};
		string text = ((rank > 0) ? $"<color={arg}>#{rank}</color>  " : "");
		int fontSize = GUI.skin.label.fontSize;
		bool richText = GUI.skin.label.richText;
		GUI.skin.label.fontSize = _currentFontSize;
		GUI.skin.label.richText = true;
		GUILayout.Label(text, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Width(40f) });
		GUI.skin.label.fontSize = fontSize;
		GUI.skin.label.richText = richText;
		GUI.color = tierColor;
		GUILayout.Box("", (GUILayoutOption[])(object)new GUILayoutOption[2]
		{
			GUILayout.Width(4f),
			GUILayout.Height((float)(_currentFontSize + 8))
		});
		GUI.color = Color.white;
		GUILayout.Space(12f);
		DSGUIHelper.ColoredLabel(actor.getName(), flag ? DSUITheme.AccentGold : DSUITheme.BodyText, _currentFontSize, (FontStyle)1);
		GUILayout.FlexibleSpace();
		if (power > 0f)
		{
			DSGUIHelper.ColoredLabel((en ? "Power " : UILocalization.Get("codex_power")) + power.ToString("F0"), new Color(1f, 0.9f, 0.55f), _currentFontSize - 1, (FontStyle)1);
			GUILayout.Space(12f);
		}
		DSGUIHelper.ColoredLabel(string.Format(UILocalization.Get("realm_tier_fmt"), realmTier), tierColor, _currentFontSize - 1, (FontStyle)1);
		GUILayout.Space(12f);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Space(12f);
		DSGUIHelper.ColoredLabel(GetTierName(realmTier), DSUITheme.SecondaryText, _currentFontSize - 2, (FontStyle)0);
		GUILayout.Space(12f);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Space(12f);
		DSGUIHelper.ColoredLabel(UILocalization.Get("qi"), DSUITheme.SecondaryText, _currentFontSize - 3, (FontStyle)0, GUILayout.Width(50f));
		Rect rect = GUILayoutUtility.GetRect(0f, 6f, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
		GUI.color = DSUITheme.PanelBg;
		GUI.DrawTexture(rect, (Texture)(object)Texture2D.whiteTexture);
		float num = Mathf.Clamp01(qi / Mathf.Max(1f, qiThreshold));
		GUI.color = DSUITheme.EnergyColor;
		GUI.DrawTexture(new Rect((rect).x, (rect).y, (rect).width * num, (rect).height), (Texture)(object)Texture2D.whiteTexture);
		GUI.color = Color.white;
		GUILayout.Space(12f);
		GUILayout.EndHorizontal();
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Space(12f);
		DSGUIHelper.ColoredLabel(UILocalization.Get("turbulence"), DSUITheme.SecondaryText, _currentFontSize - 3, (FontStyle)0, GUILayout.Width(50f));
		Rect rect2 = GUILayoutUtility.GetRect(0f, 6f, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
		GUI.color = DSUITheme.PanelBg;
		GUI.DrawTexture(rect2, (Texture)(object)Texture2D.whiteTexture);
		float num2 = Mathf.Clamp01(turbulence / 100f);
		GUI.color = ((turbulence >= 70f) ? Color.red : ((turbulence >= 50f) ? Color.yellow : Color.green));
		GUI.DrawTexture(new Rect((rect2).x, (rect2).y, (rect2).width * num2, (rect2).height), (Texture)(object)Texture2D.whiteTexture);
		GUI.color = Color.white;
		GUILayout.Space(12f);
		GUILayout.EndHorizontal();
		GUILayout.Space(12f);
		GUILayout.EndVertical();
		Rect lastRect = GUILayoutUtility.GetLastRect();
		Event current = Event.current;
		if ((int)current.type == 0 && (lastRect).Contains(current.mousePosition) && current.button == 0)
		{
			_selectedActorId = id;
			try
			{
				// 打开原游戏单位面板（使用ActionLibrary.openUnitWindow，这是WorldBox官方API）
				if (actor != null && actor.isAlive())
				{
					ActionLibrary.openUnitWindow(actor);
				}
			}
			catch (Exception ex)
			{
				DSDebug.Warning("[GeneCultivation] 打开单位面板失败: " + ex.Message);
			}
			current.Use();
		}
		GUILayout.Space(12f);
	}

	private void DrawTabStats()
	{
		_genericScroll = GUILayout.BeginScrollView(_genericScroll, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height(ContentHeight) });
		CultivationStats statsSnapshot = AnnualTickManager.GetStatsSnapshot();
		int num = _currentFontSize + 8;
		int num2 = _currentFontSize + 10;
		float num3 = Mathf.Clamp(((_windowRect).width - 246f) * 0.4f, 180f, 380f);
		GUILayout.Label(string.Format(UILocalization.Get("stats_summary_fmt"), statsSnapshot.TotalCultivators, statsSnapshot.AverageTurbulence), (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height((float)num) });
		GUILayout.Label(string.Format(UILocalization.Get("last_settlement_fmt"), AnnualTickManager.LastSettledCount, AnnualTickManager.LastSettleDurationMs), (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height((float)num) });
		if (World.world != null)
		{
			float num4 = (float)World.world.getCurWorldTime();
			int num5 = Mathf.FloorToInt(num4 / 60f) + 1;
			int num6 = Mathf.FloorToInt(num4 % 60f / 5f) + 1;
			if (num6 > 12)
			{
				num6 = 12;
			}
			GUILayout.Label(string.Format(UILocalization.Get("current_year_fmt"), num5, num6), (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height((float)num) });
		}
		GUILayout.Space(SpacingMedium);
		DrawSeparator();
		GUILayout.Label(UILocalization.Get("realm_distribution"), (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height((float)num) });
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
			GUILayout.Label($"{j + 1,2}. {array[j]}: {tierDist[j]}", (GUILayoutOption[])(object)new GUILayoutOption[2]
			{
				GUILayout.Width(num3),
				GUILayout.Height((float)num2)
			});
			GUI.color = DSUITheme.GetTierColor(j + 1);
			GUILayout.Box("", (GUILayoutOption[])(object)new GUILayoutOption[2]
			{
				GUILayout.Width((float)tierDist[j] / (float)num7 * num8),
				GUILayout.Height((float)(num2 - 6))
			});
			GUI.color = Color.white;
			GUILayout.EndHorizontal();
		}
		GUILayout.Space(SpacingMedium);
		DrawSeparator();
		GUILayout.Label(string.Format(UILocalization.Get("global_counts_fmt"), SectManager.GetAllSects().Count, DisasterManager.GetRiftCount(), Code.Dimension.DimensionRealmManager.GetInhabitantCount()), (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height((float)num) });
		GUILayout.Label(string.Format(UILocalization.Get("barrier_status_fmt"), DisasterManager.GetBarrierIntegrity(), DisasterManager.GetBarrierStatus()), (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height((float)num) });

		// === 分隔线 + 境界建筑建造区 ===
		GUILayout.Space(SpacingMedium);
		DrawSeparator();
		GUILayout.Label("\U0001f3d7\ufe0f 境界建筑", DSGUIStylePool.Label(_currentFontSize, FontStyle.Bold));

		try
		{
// 			if (Code.Core.GeneCultivationConfig.EnableRealmBuildings && World.world != null && World.world.units != null)
			{
				Actor bestBuilder = null;
				float bestEnergy = 0f;
				foreach (var u in World.world.units.units_only_alive)
				{
					if (u == null || !u.isAlive()) continue;
					int tier = Code.Data.CultivationData.GetRealmTier(u);
					if (tier < 3) continue;
					float energy = Code.Data.CultivationData.GetEnergy(u);
					if (energy > bestEnergy) { bestEnergy = energy; bestBuilder = u; }
				}

// 				if (bestBuilder != null)
// 				{
// 					int builderTier = Code.Data.CultivationData.GetRealmTier(bestBuilder);
// 					GUILayout.Label(string.Format("建造者: {0} (T{1}, 能量{2:F0})", bestBuilder.getName(), builderTier, bestEnergy), (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height(20f) });
// 
// // 					var buildings = Code.Realm.RealmBuildings.GetBuildingsForTier(builderTier);
// 					if (buildings != null && buildings.Count > 0)
// 					{
// 						foreach (var bld in buildings)
// 						{
// 							bool canBuild = bestEnergy >= bld.BuildCost;
// 							string btnLabel = string.Format("{0} ({1}{2})", bld.Name, bld.BuildCost, UILocalization.Get("skill_energy_unit"));
// 							GUI.enabled = canBuild;
// 							if (GUILayout.Button(btnLabel, GUILayout.Height(22)))
// 							{
// 								float bx = bestBuilder.current_position.x;
// 								float by = bestBuilder.current_position.y;
// // 								bool success = Code.Realm.RealmBuildings.BuildBuilding(bestBuilder, bld.Id, bx, by);
// 								if (success) DSDebug.Verbose($"[神力栏] {bestBuilder.getName()} 建造了: {bld.Name}");
// 							}
// 							GUI.enabled = true;
// 						}
// 					}
// 					else
// 					{
// 						GUILayout.Label("（当前境界无可建建筑）", (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height(18f) });
// 					}
// 				}
// 				else
// 				{
// 					GUILayout.Label("（没有3阶以上超能者作为建造者）", (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height(18f) });
// 				}
			}
		}
		catch (Exception bldEx)
		{
			DSDebug.Verbose($"[神力栏] 建筑区渲染跳过: {bldEx.Message}");
		}

		GUILayout.EndScrollView();
	}


	private void DrawTabSect()
	{
		_genericScroll = GUILayout.BeginScrollView(_genericScroll, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height(ContentHeight) });
		List<SectData> allSects = SectManager.GetAllSects();
		int num = _currentFontSize + 6;
		int num2 = _currentFontSize + 8;
		float num3 = Mathf.Clamp(((_windowRect).width - 246f) * 0.25f, 100f, 200f);
		GUILayout.Label(string.Format(UILocalization.Get("sect_total_fmt"), allSects.Count), (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height((float)num) });
		int num4 = 0;
		foreach (SectData item in allSects)
		{
			num4 += item.MemberIds.Count;
			}
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		DrawInfoRow("\ud83d\udccb " + UILocalization.Get("total_members"), num4.ToString(), "#FFD700");
		GUILayout.EndHorizontal();
		GUILayout.Space(SpacingMedium);
		DrawSeparator();
		GUILayout.Label("\ud83c\udfdb\ufe0f " + UILocalization.Get("found_sect_title"), (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height((float)num) });
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		_newSectName = GUILayout.TextField(_newSectName, (GUILayoutOption[])(object)new GUILayoutOption[2]
		{
			GUILayout.Width(num3),
			GUILayout.Height((float)num2)
		});
		GUI.color = new Color(0.6f, 0.8f, 1f);
		if (GUILayout.Button(UILocalization.Get("random_name"), (GUILayoutOption[])(object)new GUILayoutOption[2]
		{
			GUILayout.Width(80f),
			GUILayout.Height((float)num2)
		}))
		{
			_newSectName = SectManager.GenerateRandomSectName();
		}
		GUI.color = Color.white;
		GUI.color = new Color(0.4f, 1f, 0.6f);
		if (GUILayout.Button(UILocalization.Get("random_found"), (GUILayoutOption[])(object)new GUILayoutOption[2]
		{
			GUILayout.Width(100f),
			GUILayout.Height((float)num2)
		}))
		{
			List<Actor> list = new List<Actor>();
			foreach (long activeId in GetActiveIds())
			{
				Actor val = FindActor(activeId);
				if (val != null)
				{
					int realmTier = CultivationData.GetRealmTier(val);
					string sectId = CultivationData.GetSectId(val);
					if (realmTier >= 1 && string.IsNullOrEmpty(sectId))
					{
						list.Add(val);
					}
				}
			}
			if (list.Count > 0)
			{
				Actor val2 = list[UnityEngine.Random.Range(0, list.Count)];
				string text = (string.IsNullOrEmpty(_newSectName) || _newSectName == UILocalization.Get("new_sect_name")) ? SectManager.GenerateRandomSectName() : _newSectName;
				SectData sectData = SectManager.FoundSect(val2, text);
				SetStatus((sectData != null) ? string.Format(UILocalization.Get("sect_founded_by"), val2.getName(), text) : UILocalization.Get("found_fail"));
				_newSectName = "";
			}
			else
			{
				SetStatus(UILocalization.Get("no_available_user"));
			}
		}
		GUI.color = Color.white;
		GUILayout.EndHorizontal();
		GUILayout.Space(SpacingMedium);
		DrawSeparator();
		GUILayout.Label(string.Format("\ud83c\udfdb\ufe0f {0} ({1})", UILocalization.Get("sect_list"), allSects.Count), (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height((float)num) });
		if (allSects.Count == 0)
		{
			GUILayout.Label(UILocalization.Get("no_sect_hint"), (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height((float)num) });
		}
		foreach (SectData item2 in allSects)
		{
			GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			// 组织名可点击：点击展开/收起组织详情（含创始人完整称号）
			bool isExpanded = _selectedSectId == item2.Id;
			GUI.color = isExpanded ? new Color(0.4f, 0.8f, 1f) : Color.white;
			if (GUILayout.Button("\ud83c\udfdb\ufe0f <b>" + item2.Name + "</b>" + (isExpanded ? " ▲" : " ▼"), GUI.skin.label, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height((float)(num + 4)) }))
			{
				_selectedSectId = isExpanded ? null : item2.Id;
			}
			GUI.color = Color.white;
			GUILayout.FlexibleSpace();
			GUILayout.EndHorizontal();
			Actor val4 = FindActor(item2.MasterId);
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label(UILocalization.Get("sect_leader"), (GUILayoutOption[])(object)new GUILayoutOption[2]
			{
				GUILayout.Width(50f),
				GUILayout.Height((float)num)
			});
			if (val4 != null)
			{
				GUI.color = new Color(0.4f, 0.8f, 1f);
				if (GUILayout.Button(val4.getName(), (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height((float)(num - 2)) }))
				{
					ActionLibrary.openUnitWindow(val4);
				}
				GUI.color = Color.white;
			}
			else
			{
				GUILayout.Label(UILocalization.Get("none_label"), (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height((float)num) });
			}
			GUILayout.FlexibleSpace();
			if (!string.IsNullOrEmpty(item2.AncestorName))
			{
				// 列表简洁显示：纯名字+境界，不显示称号（称号在组织详情中显示）
				string founderBaseName = Code.Realm.TitleSuffixManager.ExtractBaseName(item2.AncestorName);
				string founderTierName = (item2.AncestorTier > 0) ? UILocalization.GetTierName(item2.AncestorTier) : "";
				string founderDisplay = string.IsNullOrEmpty(founderTierName) ? founderBaseName : string.Format("{0}（{1}）", founderBaseName, founderTierName);
				GUILayout.Label(string.Format(UILocalization.Get("sect_founder"), founderDisplay), (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height((float)num) });
			}
			else
			{
				// 传承断裂：创始人名已失传，显示世界观标记（含断裂次数）
				GUILayout.Label(string.Format(UILocalization.Get("sect_founder_lost"), Mathf.Max(1, item2.Breaks)), (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height((float)num) });
			}
			GUILayout.Label(string.Format(UILocalization.Get("sect_founded"), item2.FoundingYear), (GUILayoutOption[])(object)new GUILayoutOption[2] { GUILayout.Width(95f), GUILayout.Height((float)num) });
			GUILayout.Label(string.Format(UILocalization.Get("sect_heritage"), item2.HeritageGen), (GUILayoutOption[])(object)new GUILayoutOption[2] { GUILayout.Width(95f), GUILayout.Height((float)num) });
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label(string.Format(UILocalization.Get("sect_members"), item2.MemberIds.Count), (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height((float)num) });
			GUILayout.Label(string.Format(UILocalization.Get("sect_contribution"), item2.TotalContribution), (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height((float)num) });
			GUILayout.EndHorizontal();
			// 展开详情：创始人完整称号（含称号）+ 成员列表
			if (_selectedSectId == item2.Id)
			{
				GUILayout.Space(4f);
				DrawSeparator();
				// 创始人完整称号（含称号，列表中不显示的在这里显示）
				if (!string.IsNullOrEmpty(item2.AncestorName))
				{
					GUILayout.Label(string.Format(UILocalization.Get("sect_founder_full"), item2.AncestorName), (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height((float)num) });
				}
				// 成员列表
				GUILayout.Label(UILocalization.Get("sect_member_list"), (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height((float)num) });
				foreach (long memberId in item2.MemberIds)
				{
					Actor member = FindActor(memberId);
					if (member != null)
					{
						int memberRank = Data.CultivationData.GetSectRank(member);
						string memberRankName = memberRank switch
						{
							1 => UILocalization.Get("sect_rank_probation"),
							2 => UILocalization.Get("sect_rank_member"),
							3 => UILocalization.Get("sect_rank_senior"),
							4 => UILocalization.Get("sect_rank_captain"),
							5 => UILocalization.Get("sect_rank_commander"),
							6 => UILocalization.Get("sect_rank_leader"),
							7 => UILocalization.Get("sect_rank_deputy"),
							8 => UILocalization.Get("sect_rank_guardian"),
							9 => UILocalization.Get("sect_rank_advisor"),
							10 => UILocalization.Get("sect_rank_heritor"),
							11 => UILocalization.Get("sect_rank_founder"),
							_ => UILocalization.Get("sect_rank_member")
						};
						GUI.color = new Color(0.4f, 0.8f, 1f);
						if (GUILayout.Button("  " + member.getName() + "（" + memberRankName + "）", GUI.skin.label, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height((float)(num - 2)) }))
						{
							ActionLibrary.openUnitWindow(member);
						}
						GUI.color = Color.white;
					}
				}
			}
			GUILayout.Space(12f);
			GUILayout.EndVertical();
		}
			GUILayout.EndScrollView();
		}

	private void DrawTabDisaster()
	{
		_genericScroll = GUILayout.BeginScrollView(_genericScroll, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height(ContentHeight) });
		float barrierIntegrity = DisasterManager.GetBarrierIntegrity();
		float barrierDecayRate = DisasterManager.GetBarrierDecayRate();
		List<VoidRift> activeRifts = DisasterManager.GetActiveRifts();
		GUILayout.Label(UILocalization.Get("heaven_barrier"), DSGUIStylePool.Label(12, FontStyle.Bold, true));
		GUILayout.Label(string.Format(UILocalization.Get("barrier_integrity_fmt"), barrierIntegrity, DisasterManager.GetBarrierStatus()), DSGUIStylePool.Label(10, FontStyle.Normal, true));
		DrawBar(barrierIntegrity / 100f, (barrierIntegrity >= 60f) ? Color.green : ((barrierIntegrity >= 30f) ? Color.yellow : Color.red));
		GUILayout.Label(string.Format(UILocalization.Get("annual_decay_fmt"), barrierDecayRate), DSGUIStylePool.Label(10, FontStyle.Normal, true));
		GUILayout.Label(string.Format(UILocalization.Get("rift_threshold"), DisasterManager.GetRiftSpawnThreshold()), DSGUIStylePool.Label(10, FontStyle.Normal, true));
		GUILayout.Space(12f);
		DrawSeparator();
		GUILayout.Label(string.Format(UILocalization.Get("void_rifts_fmt"), activeRifts.Count), DSGUIStylePool.Label(10, FontStyle.Normal, true));
		if (activeRifts.Count == 0)
		{
			GUILayout.Label(UILocalization.Get("no_rifts"), DSGUIStylePool.Label(10, FontStyle.Normal, true));
		}
		else
		{
			foreach (VoidRift item in activeRifts)
			{
				GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				GUILayout.Label(string.Format(UILocalization.Get("rift_info_fmt"), item.Id, item.X, item.Y), DSGUIStylePool.Label(10, FontStyle.Normal, true));
				GUILayout.FlexibleSpace();
				GUI.color = new Color(0.4f, 0.7f, 1f);
				if (GUILayout.Button(UILocalization.Get("jump_btn"), (GUILayoutOption[])(object)new GUILayoutOption[2]
				{
					GUILayout.Width(70f),
					GUILayout.Height(20f)
				}))
				{
					JumpToPosition(item.X, item.Y);
					SetStatus(string.Format(UILocalization.Get("jump_to_rift"), item.Id));
				}
				GUI.color = Color.white;
				GUILayout.EndHorizontal();
				GUILayout.Label(string.Format(UILocalization.Get("rift_detail_fmt"), item.Power, item.Duration, item.BirthYear), DSGUIStylePool.Label(10, FontStyle.Normal, true));
				float num = Mathf.Clamp01(item.Power / 100f);
				Rect rect = GUILayoutUtility.GetRect(0f, 6f, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
				GUI.color = new Color(0.2f, 0.1f, 0.3f);
				GUI.DrawTexture(rect, (Texture)(object)Texture2D.whiteTexture);
				GUI.color = Color.Lerp(new Color(0.5f, 0f, 0.8f), new Color(1f, 0.2f, 0.2f), num);
				GUI.DrawTexture(new Rect((rect).x, (rect).y, (rect).width * num, (rect).height), (Texture)(object)Texture2D.whiteTexture);
				GUI.color = Color.white;
				GUILayout.EndVertical();
				GUILayout.Space(10f);
			}
		}
		GUILayout.Space(12f);
		DrawSeparator();
		GUIStyle disasterS = DSGUIStylePool.Label(12, FontStyle.Normal, true);
		GUILayout.Label(UILocalization.Get("disaster_1"), disasterS);
		GUILayout.Label(UILocalization.Get("disaster_2"), disasterS);
		GUILayout.Label(UILocalization.Get("disaster_3"), disasterS);
		GUILayout.Label(UILocalization.Get("disaster_4"), disasterS);
		GUILayout.EndScrollView();
	}

	private bool TipButton(string textKey, string tipKey, params GUILayoutOption[] options)
	{
		return GUILayout.Button(new GUIContent(UILocalization.Get(textKey), UILocalization.Get(tipKey)), options);
	}

	private void DrawSeparator()
	{
		GUILayout.Space(10f);
		Rect rect = GUILayoutUtility.GetRect(0f, 1f, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
		Color color = GUI.color;
		GUI.color = new Color(0.4f, 0.5f, 0.7f, 0.5f);
		GUI.DrawTexture(rect, (Texture)(object)Texture2D.whiteTexture);
		GUI.color = color;
		GUILayout.Space(10f);
	}

	private void DrawInfoRow(string label, string value, string valueColor = "#E8D080", int fontSize = 0)
	{
		int num = ((fontSize > 0) ? fontSize : _currentFontSize);
		string text = "<color=#8A8490>" + label + ":</color> <color=" + valueColor + ">" + value + "</color>";
		int fontSize2 = GUI.skin.label.fontSize;
		bool richText = GUI.skin.label.richText;
		GUI.skin.label.fontSize = num;
		GUI.skin.label.richText = true;
		GUILayout.Label(text, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height((float)(num + 8)) });
		GUI.skin.label.fontSize = fontSize2;
		GUI.skin.label.richText = richText;
	}

	private void DrawBar(float ratio, Color color)
	{
		ratio = Mathf.Clamp01(ratio);
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		GUILayout.Box("", (GUILayoutOption[])(object)new GUILayoutOption[2]
		{
			GUILayout.Width(150f),
			GUILayout.Height(8f)
		});
		Rect lastRect = GUILayoutUtility.GetLastRect();
		GUI.color = color;
		GUI.DrawTexture(new Rect((lastRect).x + 1f, (lastRect).y + 1f, ((lastRect).width - 2f) * ratio, (lastRect).height - 2f), (Texture)(object)Texture2D.whiteTexture);
		GUI.color = Color.white;
		GUILayout.EndHorizontal();
	}

	private void SetStatus(string msg)
	{
		_statusMessage = msg;
		_statusTimer = 3f;
	}


	private static List<long> GetActiveIds()
	{
		FieldInfo field = typeof(AnnualTickManager).GetField("_activeCultivatorIds", BindingFlags.Static | BindingFlags.NonPublic);
		return (field != null) ? ((field.GetValue(null) as List<long>) ?? new List<long>()) : new List<long>();
	}

	private void JumpToActor(Actor actor)
	{
		if (actor == null)
		{
			return;
		}
		try
		{
			JumpToPosition(((BaseSimObject)actor).current_position.x, ((BaseSimObject)actor).current_position.y);
			try
			{
				if (World.world != null && World.world.units != null)
				{
					FieldInfo field = typeof(World).GetField("selected_actor", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
					if (field != null)
					{
						field.SetValue(World.world, actor);
					}
				}
			}
			catch
			{
			}
		}
		catch (Exception ex)
		{
			DSDebug.Warning("[GeneCultivation] JumpToActor Error: " + ex.Message);
		}
	}

	private void JumpToPosition(float x, float y)
	{
		try
		{
			if (Camera.main != null)
			{
				Vector3 position = new Vector3(x, y, ((Component)Camera.main).transform.position.z);
				((Component)Camera.main).transform.position = position;
			}
			if (!(MapBox.instance != null))
			{
				return;
			}
			FieldInfo field = typeof(MapBox).GetField("mainCamera", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
			if (field != null)
			{
				object value = field.GetValue(MapBox.instance);
				Camera val = (Camera)((value is Camera) ? value : null);
				if (val != null)
				{
					((Component)val).transform.position = new Vector3(x, y, ((Component)val).transform.position.z);
				}
			}
		}
		catch (Exception ex)
		{
			DSDebug.Warning("[GeneCultivation] JumpToPosition Error: " + ex.Message);
		}
	}

	private static Actor FindActor(long id)
	{
		return SystemManagerExtensions.FindActorById(id);
	}

	private static string GetTierName(int tier)
	{
		return UILocalization.GetTierName(tier);
	}

	private void DrawTabDivine()
	{
		// v0.18.95 滚动修复：维度页此前是唯一未包 ScrollView 的页签（内容超窗截断、手机无法滚轮/触屏滑动），
		// 与其它页签统一包 BeginScrollView（共享 _genericScroll，支持滚轮与触屏拖动）
		_genericScroll = GUILayout.BeginScrollView(_genericScroll, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height(ContentHeight) });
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
		GUILayout.Label(string.Format(UILocalization.Get("ascended_count"), num2), (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
		GUI.color = new Color(1f, 0.85f, 0.4f);
		GUILayout.Label(string.Format(UILocalization.Get("truegod_count"), num), (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
		GUI.color = Color.white;
		GUILayout.EndHorizontal();
		GUILayout.Space(SpacingMedium);

		// === 当前世界真神列表 ===
		DSGUIHelper.ColoredLabel("当前世界真神级", DSUITheme.AccentGold, _currentFontSize, (FontStyle)0);
		int rowH = _currentFontSize + 6;
		bool hasActiveGods = false;
		GUILayout.BeginVertical((GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
		foreach (long activeId in GetActiveIds())
		{
			Actor god = FindActor(activeId);
			if (god != null && CultivationData.GetRealmTier(god) >= 13)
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
					GUILayout.Label(displayTitle, GUILayout.Width(220));
					GUI.color = Color.white;
					GUILayout.EndHorizontal();
				}
				GUILayout.BeginHorizontal((GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height((float)rowH) });
				string baseName = Code.Realm.TitleSuffixManager.GetBaseName(god);
				GUILayout.Label(string.Format(UILocalization.Get("codex_true_god_row"), baseName, god.getAge(), UILocalization.Get("Divine_" + godTier + "_name")), GUILayout.Width(220));
				GUILayout.EndHorizontal();
			}
		}
		if (!hasActiveGods)
		{
			GUILayout.Label(UILocalization.Get("codex_no_true_god"), GUILayout.Height((float)rowH));
		}
		GUILayout.EndVertical();
		GUILayout.Space(SpacingMedium);
		DSGUIHelper.ColoredLabel(UILocalization.Get("dimension_opened"), DSUITheme.AccentGold, _currentFontSize, (FontStyle)0);

		// 圣所（真神名单）展示面板唯一归属，调试面板已移除重复
		DSGUIHelper.ColoredLabel("圣所（跨存档）", DSUITheme.AccentGold, _currentFontSize, (FontStyle)0);
		List<Code.Realm.TrueGodManager.TrueGodData> godsList = Code.Realm.TrueGodManager.GetAllTrueGods();
		int pantheonRowH = _currentFontSize + 6;
		if (godsList != null && godsList.Count > 0)
		{
			GUILayout.BeginVertical((GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
			foreach (Code.Realm.TrueGodManager.TrueGodData g in godsList)
			{
				GUILayout.BeginHorizontal((GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height((float)pantheonRowH) });
				GUILayout.Label(string.Format("{0}  |  T{1}  |  {2}" + UILocalization.Get("codex_years"), g.Name, g.RealmTier, g.YearsLived), GUILayout.Width(200));
				if (GUILayout.Button(UILocalization.Get("codex_spawn"), GUILayout.Width(60), GUILayout.Height(pantheonRowH)))
				{
					try
					{
						// v0.18.95 防重复：世界已有同名存活单位 → 取消放置（记录保留，由玩家手动删除）
						if (Code.Realm.TrueGodManager.IsNamePresentInWorld(g.Name))
						{
							Code.Core.DSNotificationManager.NotifyInfo("世界中已存在「" + g.Name + "」，已取消放置（防止重复单位）");
						}
						else
						{
							Code.Realm.TrueGodManager.TrueGodData dsGod = g;
							Actor dsPlaced = Code.Realm.TrueGodManager.SpawnTrueGod(dsGod, "sanctuary");
							if (dsPlaced != null && dsPlaced.isAlive())
							{
								// v0.18.96 派遣语义：圣所记录保留（杀一次不会没；同名查重保证同时只有一份在世，战死后可再次派遣）
								Code.Core.DSNotificationManager.NotifyInfo("已派遣「" + dsGod.Name + "」降临当前世界（圣所记录保留，陨落后可再次派遣）");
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
				if (GUILayout.Button(UILocalization.Get("codex_delete"), GUILayout.Width(60), GUILayout.Height(pantheonRowH)))
				{
					Code.Realm.TrueGodManager.DeleteTrueGod(g.Name, g.OriginWorld);
				}
				GUILayout.EndHorizontal();
			}
			GUILayout.EndVertical();
		}
		else
		{
			GUILayout.Label(UILocalization.Get("none_label"), (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height((float)pantheonRowH) });
		}

		// v0.18.85 神系回归池（跨存档神名记忆）子区块：展示池内单位，可召回/删除
		// （删除圣所单位时已联动清理回归池同名记录，此处提供独立管理入口）
		DSGUIHelper.ColoredLabel("神系回归池（跨存档）", DSUITheme.AccentGold, _currentFontSize, (FontStyle)0);
		List<Code.Realm.TrueGodManager.TrueGodData> reinList = Code.Realm.TrueGodManager.GetReincarnations();
		if (reinList != null && reinList.Count > 0)
		{
			GUILayout.BeginVertical((GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
			foreach (Code.Realm.TrueGodManager.TrueGodData g in reinList)
			{
				GUILayout.BeginHorizontal((GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height((float)pantheonRowH) });
				string reinTierName = g.RealmTier >= 13 ? "超神" : (g.RealmTier == 12 ? "真神" : "登神");
				GUILayout.Label(string.Format("{0}  |  {1}  |  T{2}", g.Name, reinTierName, g.RealmTier), GUILayout.Width(200));
				if (GUILayout.Button(UILocalization.Get("codex_spawn"), GUILayout.Width(60), GUILayout.Height(pantheonRowH)))
				{
					try
					{
						// v0.18.95 防重复：世界已有同名存活单位 → 取消召回（记录保留，由玩家手动删除）
						if (Code.Realm.TrueGodManager.IsNamePresentInWorld(g.Name))
						{
							Code.Core.DSNotificationManager.NotifyInfo("世界中已存在「" + g.Name + "」，已取消召回（防止重复单位）");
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
				if (GUILayout.Button(UILocalization.Get("codex_delete"), GUILayout.Width(60), GUILayout.Height(pantheonRowH)))
				{
					Code.Realm.TrueGodManager.DeleteReincarnation(g.Name, g.OriginWorld);
				}
				GUILayout.EndHorizontal();
			}
			GUILayout.EndVertical();
		}
		else
		{
			GUILayout.Label(UILocalization.Get("none_label"), (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height((float)pantheonRowH) });
		}
		GUILayout.EndScrollView();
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
		_wasVisible = false;
		_windowRect = new Rect(20f, 20f, 850f, 700f);
		_isResizing = false;
		_currentTab = Tab.RealmCodex;
		_listScroll = Vector2.zero;
		_detailScroll = Vector2.zero;
		_selectedActorId = -1L;
		_genericScroll = Vector2.zero;
		_selectedRealmTier = -1;
		_newSectName = UILocalization.Get("new_sect_name");
		_statusMessage = "";
		_statusTimer = 0f;
		_lastRescanTime = 0f;
		// 自动字体大小默认14
		_currentFontSize = 14;
}
}






