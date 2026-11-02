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

	// 自绘窗口拖动状态（基因图谱同款）
	private bool _isDragging;

	private Vector2 _dragStartMouse;

	private Vector2 _dragStartWindowPos;

	private static readonly string[] TabNames = new string[6]
	{
		UILocalization.Get("tab_realm_codex"),
		UILocalization.Get("tab_cultivators"),
		UILocalization.Get("tab_stats"),
		UILocalization.Get("tab_sect"),
		UILocalization.Get("tab_disaster"),
		UILocalization.Get("tab_dimension")
	};

	private static readonly string[] TabKeys = new string[6] { "tab_realm_codex", "tab_cultivators", "tab_stats", "tab_sect", "tab_disaster", "tab_dimension" };

	// v0.26.28：页签可按模组设置隐藏（异能组织关闭 → 隐藏「宗门」页签）
	private static bool IsTabVisible(Tab tab)
	{
		return tab != Tab.Sect || Code.Core.GeneCultivationConfig.EnableSectSystem;
	}

	private static int VisibleTabCount()
	{
		int n = 0;
		foreach (Tab t in Enum.GetValues(typeof(Tab)))
		{
			if (IsTabVisible(t)) n++;
		}
		return n;
	}

	private static Tab VisibleTabAt(int index)
	{
		int n = 0;
		foreach (Tab t in Enum.GetValues(typeof(Tab)))
		{
			if (!IsTabVisible(t)) continue;
			if (n == index) return t;
			n++;
		}
		return Tab.RealmCodex;
	}

	/// <summary>把逻辑像素按倍率放大</summary>

	private float LeftPanelWidth => 246f;
	// v0.26.46：标题栏/页签栏实际占高（内容区高度按它反算，避免超出 Area 被裁）
	private float _titleBarH = 30f;
	private float _tabH = 30f;
	private Vector2 _leftScroll = Vector2.zero;
	private Rect _contentScreenRect;   // v0.26.95：内容区屏幕坐标（触控滚动判定）
	private float _tabBarBottom;        // v0.27.17：页签行底部（局部 y），滚动判定从页签下开始
	private float ContentHeight => Mathf.Max(120f, (_windowRect).height - _titleBarH - _tabH - SpacingSmall * 2f - 18f);

	/// <summary>v0.27.17：左栏滚动判定区域（屏幕坐标）——只滚左栏，不再误触正文。</summary>
	private Rect LeftScrollArea()
	{
		return new Rect(_contentScreenRect.x, _contentScreenRect.y + _tabBarBottom,
			LeftPanelWidth, Mathf.Max(50f, _contentScreenRect.height - _tabBarBottom));
	}

	/// <summary>v0.27.17：页签正文滚动判定区域（屏幕坐标）——左栏右侧，与左栏互不干扰。</summary>
	private Rect GenericScrollArea()
	{
		return new Rect(_contentScreenRect.x + LeftPanelWidth, _contentScreenRect.y + _tabBarBottom,
			Mathf.Max(50f, _contentScreenRect.width - LeftPanelWidth), Mathf.Max(50f, _contentScreenRect.height - _tabBarBottom));
	}

	private float SpacingSmall => Mathf.Max(6f, (float)_currentFontSize * 0.4f);

	private float SpacingMedium => Mathf.Max(10f, (float)_currentFontSize * 0.7f);

	private float SpacingLarge => Mathf.Max(14f, (float)_currentFontSize);

	private void Awake()
	{
		if (_sizeLoaded)
		{
			(_windowRect).width = Mathf.Min(Mathf.Max(_savedWidth, MIN_WINDOW_W), Screen.width - 40f);
			(_windowRect).height = Mathf.Min(Mathf.Max(_savedHeight, MIN_WINDOW_H), Screen.height - 40f);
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
            Code.UI.DSUIScroll.CloseAll();   // v0.26.115：清掉上一帧异常残留的滚动裁剪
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
			// v0.26.90：基因图谱窗口已删除（用户否决，孤儿窗口）
			try { Code.UI.DimensionRealmWindow.Instance.OnGUI(); } catch { }
			return;
		}

		if (_visible)
		{
			Event current = Event.current;
			bool flag = current != null && (_windowRect).Contains(current.mousePosition);
			MouseOverlayBlocker.UpdateBlockArea(_windowRect, flag); // 仅鼠标在窗口内时阻挡 UGUI（离开窗口立即放行地图操作）
			// === 图谱式自绘窗口（布局仍为流式）===
			// v0.26.41：标题栏高度按标题实际换行高度给（大字不再被 30px 裁掉）
			GUIStyle titleStyle = DSGUIStylePool.Label(16, FontStyle.Bold);
			float titleTextH = Code.UI.DSUIText.Height(UILocalization.Get("panel_title"), titleStyle, _windowRect.width - 60f);   // v0.26.44：量高宽度与绘制宽度保持一致
			float titleBarH = Mathf.Max(30f, titleTextH + 14f);
			_titleBarH = titleBarH;
			Rect titleRect = new Rect(_windowRect.x, _windowRect.y, _windowRect.width, titleBarH);
			Rect closeRect = new Rect(_windowRect.xMax - Mathf.Max(44f, titleBarH + 14f), _windowRect.y + 1f, Mathf.Max(40f, titleBarH - 4f), titleBarH - 2f);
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
			Code.UI.DSUIText.Draw(new Rect(titleRect.x + 12f, titleRect.y + 7f, titleRect.width - 60f, titleTextH), UILocalization.Get("panel_title"), titleStyle);
			GUI.color = Color.white;
			GUI.color = new Color(0.9f, 0.3f, 0.3f);
			if (GUI.Button(closeRect, "×", DSGUIStylePool.Button(18, FontStyle.Bold)))
			{
				_visible = false;
				Event.current.Use();
			}
			GUI.color = Color.white;
			Rect contentRect = new Rect(_windowRect.x, _windowRect.y + titleBarH, _windowRect.width, _windowRect.height - titleBarH);
			_contentScreenRect = contentRect;   // v0.26.95：触控滚动判定区域
			GUILayout.BeginArea(contentRect);
			// v0.26.115：内容绘制异常隔离——异常时先关掉所有已开的滚动裁剪，
			// 再关 Area（两者都 try，避免"pushing more GUIClips than popping"每帧刷屏）
			try
			{
				DrawWindowContent();
			}
			catch (Exception ex)
			{
				Code.UI.DSUIScroll.CloseAll();
				Code.Core.DSDebug.Warning("[GeneCultivation] 图鉴内容绘制异常: " + ex.Message);
			}
			try { GUILayout.EndArea(); } catch (Exception) { }
			// 拖动启动检测：放在所有控件绘制之后，控件优先处理点击；
			// 若事件未被控件消费（仍为MouseDown）且鼠标在窗口空白区域（非关闭按钮/非调整手柄），则启动拖动
			Rect resizeHandle = new Rect(_windowRect.xMax - 22f, _windowRect.yMax - 22f, 20f, 20f);
			if (current != null && current.type == EventType.MouseDown && current.button == 0
			    && titleRect.Contains(current.mousePosition)
			    && !closeRect.Contains(current.mousePosition))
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
				// v0.26.37：按实测换行高度算提示框高度（字体倍率放大后不再裁字）
				float num4 = Code.UI.DSUIText.Height(tooltip, GUI.skin.label, num3 - 16f) + 10f;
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
				Code.UI.DSUIText.Draw(new Rect(num5 + 8f, num6 + 5f, num3 - 16f, num4 - 10f), tooltip, GUI.skin.label);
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

		// 绘制超能树窗口（v0.17.2：三系统联动的超能可视化展示；v0.26.90：基因图谱窗口已删除）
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
			// v0.27.17：记录页签行底部，滚动判定区域从页签下开始（避免拖页签误滚）
			_tabBarBottom = GUILayoutUtility.GetLastRect().yMax;
			GUILayout.Space(SpacingSmall);
			// 图谱式：左侧信息栏 + 右侧内容区
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			DrawLeftInfoPanel();
			GUILayout.Space(SpacingSmall);
			GUILayout.BeginVertical((GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
			DrawActiveTabContent();
			GUILayout.EndVertical();
			GUILayout.EndHorizontal();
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
			float maxW = Mathf.Max(MIN_WINDOW_W, Screen.width - (_windowRect).x - 20f);
			float maxH = Mathf.Max(MIN_WINDOW_H, Screen.height - (_windowRect).y - 20f);
			(_windowRect).width = Mathf.Clamp(_resizeStartSize.x + (current.mousePosition.x - _resizeStartMouse.x), MIN_WINDOW_W, maxW);
			(_windowRect).height = Mathf.Clamp(_resizeStartSize.y + (current.mousePosition.y - _resizeStartMouse.y), MIN_WINDOW_H, maxH);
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
		// v0.26.28：按模组设置过滤页签（异能组织关闭时隐藏「宗门」页签）
		if (!IsTabVisible(_currentTab)) _currentTab = Tab.RealmCodex;
		int tabCount = VisibleTabCount();
		// v0.26.36：字号放大时页签高度按"实际显示字号"给（面板本身不缩放），并允许换行
		int shownFont = Code.Core.GeneCultivationConfig.ScaleFont(_currentFontSize);
		float space = 2f;
		float totalW = _windowRect.width - 68f; // 预留语言切换按钮(50+2)
		float tabW = (totalW - (tabCount - 1) * space) / tabCount;
		// v0.26.48：页签字号自动收缩到「最多两行」——否则 5× 时每个页签被挤成 1 字 1 行、还被栏高裁掉
		float labelW = Mathf.Max(24f, tabW - 12f);
		int tabFont = _currentFontSize;
		float tabLabelMaxH = 0f;
		GUIStyle tabStyleProbe = null;
		while (true)
		{
			GUIStyle probe = DSGUIStylePool.Label(tabFont, FontStyle.Bold, true, TextAnchor.MiddleCenter);
			float lineH = probe.lineHeight > 1f ? probe.lineHeight : DSGUIStylePool.Label(tabFont, FontStyle.Bold, true).fontSize;
			float maxH = 0f;
			for (int ti = 0; ti < VisibleTabCount(); ti++)
			{
				string tn = UILocalization.Get(TabKeys[(int)VisibleTabAt(ti)]);
				maxH = Mathf.Max(maxH, Code.UI.DSUIText.Height(tn, probe, labelW));
			}
			tabStyleProbe = probe;
			tabLabelMaxH = maxH;
			if (maxH <= lineH * 2.05f || tabFont <= 8) break;   // 两行以内（或已到最小字号）就停
			tabFont--;
		}
		int tabHeight = Mathf.RoundToInt(Mathf.Max(_currentFontSize + 14f, tabLabelMaxH + 12f));
		_tabH = tabHeight;


		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		for (int i = 0; i < tabCount; i++)
		{
			Tab tabId = VisibleTabAt(i);
			bool isActive = (_currentTab == tabId);
			Rect tabRect = GUILayoutUtility.GetRect(tabW, tabHeight);

			// 背景：实心色块（分段卡）
			Color tabBg = isActive ? new Color(0.31f, 0.29f, 0.23f, 1f) : new Color(0.15f, 0.16f, 0.20f, 1f);
			GUI.color = tabBg;
			GUI.DrawTexture(tabRect, Texture2D.whiteTexture);
			GUI.color = Color.white;

			// 选中：金色描边（顶部+底部细线）
			if (isActive)
			{
				GUI.color = DSUITheme.AccentGold;
				GUI.DrawTexture(new Rect(tabRect.x, tabRect.y, tabRect.width, 2f), Texture2D.whiteTexture);
				GUI.DrawTexture(new Rect(tabRect.x, tabRect.yMax - 2f, tabRect.width, 2f), Texture2D.whiteTexture);
				GUI.color = Color.white;
			}

			// 文字（样式来自池，颜色用 GUI.color）
			GUIStyle ts = DSGUIStylePool.Label(tabFont, isActive ? FontStyle.Bold : FontStyle.Normal, true, TextAnchor.MiddleCenter);
			GUI.color = isActive ? DSUITheme.TitleText : DSUITheme.BodyText;
			GUI.Label(tabRect, UILocalization.Get(TabKeys[(int)tabId]), ts);
			GUI.color = Color.white;

			// 点击检测（左键按下即切换）
			if (Event.current.type == EventType.MouseDown && Event.current.button == 0 && tabRect.Contains(Event.current.mousePosition))
			{
				if (_currentTab != tabId)
				{
					_currentTab = tabId;
					_genericScroll = Vector2.zero;   // v0.26.46：切页签重置滚动，避免顶部文字被上一次滚动位置截掉
					_leftScroll = Vector2.zero;
				}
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
		case Tab.Cultivators:
			DrawTabCultivators();
			break;
		case Tab.Stats:
			DrawTabStats();
			break;
		case Tab.Sect:
			if (!IsTabVisible(Tab.Sect)) break;   // v0.26.28：组织系统关闭时不绘制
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
		// v0.26.41：卡片高度按「阶位名 + 阶数」的实测换行高算（大字不再把卡片撑爆/裁掉）
		GUIStyle cardBadgeStyle = DSGUIStylePool.Label(18, FontStyle.Bold, false, TextAnchor.MiddleCenter);
		GUIStyle cardNameStyle = DSGUIStylePool.Label(16, FontStyle.Bold, false, TextAnchor.MiddleLeft);
		GUIStyle cardSubStyle = DSGUIStylePool.Label(12, FontStyle.Normal, false, TextAnchor.MiddleLeft);
		string cardSubText = string.Format(UILocalization.Get("realm_tier_fmt"), tier);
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

	private void DrawTabCultivators()
	{
		DSGUIHelper.Title(UILocalization.Get("cultivator_list"), _currentFontSize + 2);
		DSGUIHelper.Separator();
		_genericScroll = DSTouchScroll.Handle(Code.UI.DSUIScroll.Begin(_genericScroll, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height(ContentHeight) }), GenericScrollArea());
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
		Code.UI.DSUIScroll.End();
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
		GUILayout.Label(text, DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.MinWidth(40f), GUILayout.ExpandWidth(true));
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


	private void DrawTabSect()
	{
		_genericScroll = DSTouchScroll.Handle(Code.UI.DSUIScroll.Begin(_genericScroll, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height(ContentHeight) }), GenericScrollArea());
		List<SectData> allSects = SectManager.GetAllSects();
		int num = _currentFontSize + 6;
		int num2 = _currentFontSize + 8;
		float num3 = Mathf.Clamp(((_windowRect).width - 246f) * 0.25f, 100f, 200f);
		GUILayout.Label(string.Format(UILocalization.Get("sect_total_fmt"), allSects.Count), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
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
		GUILayout.Label("\ud83c\udfdb\ufe0f " + UILocalization.Get("found_sect_title"), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
		GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
		_newSectName = GUILayout.TextField(_newSectName, (GUILayoutOption[])(object)new GUILayoutOption[2]
		{
			GUILayout.Width(num3),
			GUILayout.Height(Mathf.Max((float)num2, Code.Core.GeneCultivationConfig.ScaleFont(_currentFontSize) + 10f))
		});
		GUI.color = new Color(0.6f, 0.8f, 1f);
		if (GUILayout.Button(UILocalization.Get("random_name"), (GUILayoutOption[])(object)new GUILayoutOption[2]
		{
			GUILayout.Width(80f),
			GUILayout.Height(Mathf.Max((float)num2, Code.Core.GeneCultivationConfig.ScaleFont(_currentFontSize) + 10f))
		}))
		{
			_newSectName = SectManager.GenerateRandomSectName();
		}
		GUI.color = Color.white;
		GUI.color = new Color(0.4f, 1f, 0.6f);
		if (GUILayout.Button(UILocalization.Get("random_found"), (GUILayoutOption[])(object)new GUILayoutOption[2]
		{
			GUILayout.Width(100f),
			GUILayout.Height(Mathf.Max((float)num2, Code.Core.GeneCultivationConfig.ScaleFont(_currentFontSize) + 10f))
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
				SetStatus((sectData != null) ? string.Format(UILocalization.Get("sect_founded_by"), Code.Realm.TitleSuffixManager.GetBaseName(val2), text) : UILocalization.Get("found_fail"));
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
		GUILayout.Label(string.Format("\ud83c\udfdb\ufe0f {0} ({1})", UILocalization.Get("sect_list"), allSects.Count), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
		if (allSects.Count == 0)
		{
			GUILayout.Label(UILocalization.Get("no_sect_hint"), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
		}
		foreach (SectData item2 in allSects)
		{
			GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			// 组织名可点击：点击展开/收起组织详情（含创始人完整称号）
			bool isExpanded = _selectedSectId == item2.Id;
			GUI.color = isExpanded ? new Color(0.4f, 0.8f, 1f) : Color.white;
			if (GUILayout.Button("\ud83c\udfdb\ufe0f <b>" + item2.Name + "</b>" + (isExpanded ? " ▲" : " ▼"), GUI.skin.label, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height(Mathf.Max((float)(num + 4), Code.Core.GeneCultivationConfig.ScaleFont(_currentFontSize) + 8f)) }))
			{
				_selectedSectId = isExpanded ? null : item2.Id;
			}
			GUI.color = Color.white;
			GUILayout.FlexibleSpace();
			GUILayout.EndHorizontal();
			Actor val4 = FindActor(item2.MasterId);
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label(UILocalization.Get("sect_leader"), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
			if (val4 != null)
			{
				GUI.color = new Color(0.4f, 0.8f, 1f);
				if (GUILayout.Button(val4.getName(), (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height(Mathf.Max((float)(num - 2), Code.Core.GeneCultivationConfig.ScaleFont(_currentFontSize) + 8f)) }))
				{
					ActionLibrary.openUnitWindow(val4);
				}
				GUI.color = Color.white;
			}
			else
			{
				GUILayout.Label(UILocalization.Get("none_label"), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
			}
			GUILayout.FlexibleSpace();
			if (!string.IsNullOrEmpty(item2.AncestorName))
			{
				// 列表简洁显示：纯名字+境界，不显示称号（称号在组织详情中显示）
				string founderBaseName = Code.Realm.TitleSuffixManager.ExtractBaseName(item2.AncestorName);
				string founderTierName = (item2.AncestorTier > 0) ? UILocalization.GetTierName(item2.AncestorTier) : "";
				string founderDisplay = string.IsNullOrEmpty(founderTierName) ? founderBaseName : string.Format("{0}（{1}）", founderBaseName, founderTierName);
				GUILayout.Label(string.Format(UILocalization.Get("sect_founder"), founderDisplay), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
			}
			else
			{
				// 传承断裂：创始人名已失传，显示世界观标记（含断裂次数）
				GUILayout.Label(string.Format(UILocalization.Get("sect_founder_lost"), Mathf.Max(1, item2.Breaks)), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
			}
			GUILayout.Label(string.Format(UILocalization.Get("sect_founded"), item2.FoundingYear), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
			GUILayout.Label(string.Format(UILocalization.Get("sect_heritage"), item2.HeritageGen), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
			GUILayout.EndHorizontal();
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label(string.Format(UILocalization.Get("sect_members"), item2.MemberIds.Count), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
			GUILayout.Label(string.Format(UILocalization.Get("sect_contribution"), item2.TotalContribution), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
			GUILayout.EndHorizontal();
			// 展开详情：创始人完整称号（含称号）+ 成员列表
			if (_selectedSectId == item2.Id)
			{
				GUILayout.Space(4f);
				DrawSeparator();
				// 创始人完整称号（含称号，列表中不显示的在这里显示）
				if (!string.IsNullOrEmpty(item2.AncestorName))
				{
					GUILayout.Label(string.Format(UILocalization.Get("sect_founder_full"), item2.AncestorName), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
				}
				// 成员列表
				GUILayout.Label(UILocalization.Get("sect_member_list"), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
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
						if (GUILayout.Button("  " + Code.Realm.TitleSuffixManager.GetBaseName(member) + "（" + memberRankName + "）", GUI.skin.label, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height(Mathf.Max((float)(num - 2), Code.Core.GeneCultivationConfig.ScaleFont(_currentFontSize) + 8f)) }))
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
			Code.UI.DSUIScroll.End();
		}

	private void DrawTabDisaster()
	{
		_genericScroll = DSTouchScroll.Handle(Code.UI.DSUIScroll.Begin(_genericScroll, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height(ContentHeight) }), GenericScrollArea());
		float barrierIntegrity = DisasterManager.GetBarrierIntegrity();
		float barrierDecayRate = DisasterManager.GetBarrierDecayRate();
		List<VoidRift> activeRifts = DisasterManager.GetActiveRifts();
		GUILayout.Label(UILocalization.Get("heaven_barrier"), DSGUIStylePool.Label(12, FontStyle.Bold, true), GUILayout.ExpandWidth(true));
		GUILayout.Label(string.Format(UILocalization.Get("barrier_integrity_fmt"), barrierIntegrity, DisasterManager.GetBarrierStatus()), DSGUIStylePool.Label(10, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
		DrawBar(barrierIntegrity / 100f, (barrierIntegrity >= 60f) ? Color.green : ((barrierIntegrity >= 30f) ? Color.yellow : Color.red));
		GUILayout.Label(string.Format(UILocalization.Get("annual_decay_fmt"), barrierDecayRate), DSGUIStylePool.Label(10, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
		GUILayout.Label(string.Format(UILocalization.Get("rift_threshold"), DisasterManager.GetRiftSpawnThreshold()), DSGUIStylePool.Label(10, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
		GUILayout.Space(12f);
		DrawSeparator();
		GUILayout.Label(string.Format(UILocalization.Get("void_rifts_fmt"), activeRifts.Count), DSGUIStylePool.Label(10, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
		if (activeRifts.Count == 0)
		{
			GUILayout.Label(UILocalization.Get("no_rifts"), DSGUIStylePool.Label(10, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
		}
		else
		{
			foreach (VoidRift item in activeRifts)
			{
				GUILayout.BeginVertical(GUI.skin.box, Array.Empty<GUILayoutOption>());
				GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
				GUILayout.Label(string.Format(UILocalization.Get("rift_info_fmt"), item.Id, item.X, item.Y), DSGUIStylePool.Label(10, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
				GUILayout.FlexibleSpace();
				GUI.color = new Color(0.4f, 0.7f, 1f);
				if (GUILayout.Button(UILocalization.Get("jump_btn"), (GUILayoutOption[])(object)new GUILayoutOption[2]
				{
					GUILayout.Width(70f),
					GUILayout.Height(Mathf.Max(20f, Code.Core.GeneCultivationConfig.ScaleFont(_currentFontSize) + 8f))
				}))
				{
					JumpToPosition(item.X, item.Y);
					SetStatus(string.Format(UILocalization.Get("jump_to_rift"), item.Id));
				}
				GUI.color = Color.white;
				GUILayout.EndHorizontal();
				GUILayout.Label(string.Format(UILocalization.Get("rift_detail_fmt"), item.Power, item.Duration, item.BirthYear), DSGUIStylePool.Label(10, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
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
		GUILayout.Label(UILocalization.Get("disaster_1"), disasterS, GUILayout.ExpandWidth(true));
		GUILayout.Label(UILocalization.Get("disaster_2"), disasterS, GUILayout.ExpandWidth(true));
		GUILayout.Label(UILocalization.Get("disaster_3"), disasterS, GUILayout.ExpandWidth(true));
		GUILayout.Label(UILocalization.Get("disaster_4"), disasterS, GUILayout.ExpandWidth(true));
		Code.UI.DSUIScroll.End();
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
		// v0.26.48：走样式池（跟随字体倍率），高度由文字实测决定，不再写死 num+8
		int num = ((fontSize > 0) ? fontSize : _currentFontSize);
		string text = "<color=#8A8490>" + label + ":</color> <color=" + valueColor + ">" + value + "</color>";
		GUIStyle st = Code.UI.DSGUIStylePool.Label(num, FontStyle.Normal, true);
		st.richText = true;
		GUILayout.Label(text, st, GUILayout.ExpandWidth(true));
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
		GUI.color = new Color(1f, 0.85f, 0.4f);
		GUILayout.Label(string.Format(UILocalization.Get("truegod_count"), num), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true), GUILayout.ExpandWidth(true));
		GUI.color = Color.white;
		GUILayout.EndHorizontal();
		GUILayout.Space(SpacingMedium);

		// === 当前世界真神列表 ===
		DSGUIHelper.ColoredLabel("当前世界真神级", DSUITheme.AccentGold, _currentFontSize, (FontStyle)0);
		int rowH = _currentFontSize + 6;
		bool hasActiveGods = false;
		var seenGodIds = new HashSet<long>();   // v0.26.74：同一条记录/同一个单位只渲染一次（防列表重复行）
		GUILayout.BeginVertical((GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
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
				if (GUILayout.Button(UILocalization.Get("unit_move_to_sanctuary"), DSGUIStylePool.Label(_currentFontSize, FontStyle.Bold, true, TextAnchor.MiddleCenter), GUILayout.ExpandWidth(true)))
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
			DSGUIStylePool.Label(_currentFontSize, FontStyle.Bold, true, TextAnchor.MiddleCenter), GUILayout.ExpandWidth(true)))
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
		DSGUIHelper.ColoredLabel(string.Format(UILocalization.Get("pantheon_sanctuary_fmt"), godsList?.Count ?? 0), DSUITheme.AccentGold, _currentFontSize, (FontStyle)0);
		DSGUIHelper.ColoredLabel(UILocalization.Get("pantheon_sanctuary_hint"), DSUITheme.SecondaryText, _currentFontSize - 2, (FontStyle)0);
		int pantheonRowH = _currentFontSize + 6;
		if (godsList != null && godsList.Count > 0)
		{
			GUILayout.BeginVertical((GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
			foreach (Code.Realm.TrueGodManager.TrueGodData g in godsList)
			{
				GUILayout.BeginHorizontal((GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height((float)pantheonRowH) });
				GUILayout.Label(string.Format("{0}  |  {1}  |  {2}" + UILocalization.Get("codex_years"), g.Name, UILocalization.GetTierName(g.RealmTier), g.YearsLived), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.MinWidth(200), GUILayout.ExpandWidth(true));
				if (GUILayout.Button(UILocalization.Get("codex_spawn"), GUILayout.Width(60), GUILayout.Height(Mathf.Max(pantheonRowH, Code.Core.GeneCultivationConfig.ScaleFont(_currentFontSize) + 8f))))
				{
					try
					{
						// v0.18.95 防重复：世界已有同名存活单位 → 取消放置（记录保留，由玩家手动删除）
						if (Code.Realm.TrueGodManager.IsGodPresentInWorld(g))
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
				if (GUILayout.Button(UILocalization.Get("codex_delete"), GUILayout.Width(60), GUILayout.Height(Mathf.Max(pantheonRowH, Code.Core.GeneCultivationConfig.ScaleFont(_currentFontSize) + 8f))))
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
		DSGUIHelper.ColoredLabel(string.Format(UILocalization.Get("pantheon_reincarnation_fmt"), reinList?.Count ?? 0), DSUITheme.AccentGold, _currentFontSize, (FontStyle)0);
		if (reinList != null && reinList.Count > 0)
		{
			GUILayout.BeginVertical((GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
			foreach (Code.Realm.TrueGodManager.TrueGodData g in reinList)
			{
				GUILayout.BeginHorizontal((GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height((float)pantheonRowH) });
				GUILayout.Label(string.Format("{0}  |  {1}", g.Name, UILocalization.GetTierName(g.RealmTier)), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.MinWidth(200), GUILayout.ExpandWidth(true));
				if (GUILayout.Button(UILocalization.Get("codex_spawn"), GUILayout.Width(60), GUILayout.Height(Mathf.Max(pantheonRowH, Code.Core.GeneCultivationConfig.ScaleFont(_currentFontSize) + 8f))))
				{
					try
					{
						// v0.18.95 防重复：世界已有同名存活单位 → 取消召回（记录保留，由玩家手动删除）
						if (Code.Realm.TrueGodManager.IsGodPresentInWorld(g))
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
				if (GUILayout.Button(UILocalization.Get("codex_delete"), GUILayout.Width(60), GUILayout.Height(Mathf.Max(pantheonRowH, Code.Core.GeneCultivationConfig.ScaleFont(_currentFontSize) + 8f))))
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
		_wasVisible = false;
		float w0 = Mathf.Min(DEFAULT_W, Screen.width - 40f);
		float h0 = Mathf.Min(DEFAULT_H, Screen.height - 40f);
		_windowRect = new Rect(20f, 20f, Mathf.Max(MIN_WINDOW_W, w0), Mathf.Max(MIN_WINDOW_H, h0));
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







