// ============================================================
// 文件: AbilityCodexPanel.Frame.cs
// 职责: 窗口框架——OnGUI 生命周期、缩放拖拽、页签栏与页面分发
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
	private void OnGUI()
	{
		// v0.47.0：IMGUI 绘制成本归因（Layout/Repaint 每帧都会进）
		long perfT0 = Code.Core.PerfMeter.Begin();
		try { OnGUICore(); }
		finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.UiGui, perfT0); }
	}

	private void OnGUICore()
	{
            Code.UI.DSUIScroll.CloseAll();   // v0.26.115：清掉上一帧异常残留的滚动裁剪
		// 如果维度空间窗口可见，跳过超能图鉴面板的绘制，避免上下两层重叠
		if (Code.UI.DimensionRealmWindow.IsVisible())
		{
			// v0.26.90：基因图谱窗口已删除（用户否决，孤儿窗口）
			try { Code.UI.DimensionRealmWindow.Instance.OnGUI(); } catch { }
			return;
		}

		if (_visible)
		{
			try
			{
				// v0.59.13：登神录绘制期间切换银灰 HUD 皮肤，finally 还原（不影响排行榜/超能树）
				DSUITheme.PushSilver();
			// === 图谱式自绘窗口（布局仍为流式）===
			// v0.26.41：标题栏高度按标题实际换行高度给（大字不再被 30px 裁掉）
			GUIStyle titleStyle = DSGUIStylePool.Label(16, FontStyle.Bold);
			float titleTextH = Code.UI.DSUIText.Height(UILocalization.Get("panel_title"), titleStyle, _windowRect.width - 60f);   // v0.26.44：量高宽度与绘制宽度保持一致
			float titleBarH = Mathf.Max(30f, titleTextH + 26f);   // v0.59.13：+副标高（HUD 双行标题）
			_titleBarH = titleBarH;
			Rect titleRect = new Rect(_windowRect.x, _windowRect.y, _windowRect.width, titleBarH);
			Rect closeRect = new Rect(_windowRect.xMax - Mathf.Max(44f, titleBarH + 14f), _windowRect.y + 1f, Mathf.Max(40f, titleBarH - 4f), titleBarH - 2f);
			Event current = Event.current;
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
			// v0.59.13 银灰 HUD：标题栏底边薄荷强调线 + 窗口银发丝描边 + 四角直角括号（corner brackets）
			GUI.color = new Color(DSUITheme.AccentGold.r, DSUITheme.AccentGold.g, DSUITheme.AccentGold.b, 0.55f);
			GUI.DrawTexture(new Rect(titleRect.x, titleRect.yMax - 1f, titleRect.width, 1f), Texture2D.whiteTexture);
			DrawHudFrame(_windowRect, 11f);
			// 双行标题（截图 HORIZON / STELLAR EXODUS 式）：上方小字大写副标，下方主标题 登神录
			GUIStyle subStyle = DSGUIStylePool.Label(Mathf.Max(9, _currentFontSize - 5), FontStyle.Normal, false, TextAnchor.UpperLeft);
			GUI.color = DSUITheme.SecondaryText;
			Code.UI.DSUIText.Draw(new Rect(titleRect.x + 14f, titleRect.y + 4f, titleRect.width - 60f, 16f), "DIVINE  CODEX", subStyle);
			GUI.color = DSUITheme.TitleText;
			Code.UI.DSUIText.Draw(new Rect(titleRect.x + 12f, titleRect.y + 20f, titleRect.width - 60f, titleTextH), UILocalization.Get("panel_title"), titleStyle);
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
			finally
			{
				DSUITheme.Pop();
			}
		}

		// 绘制排行榜独立窗口（v0.27.41：神力栏按钮打开，可拖可关，不与法典面板互斥）
		try { Code.UI.CultivationRankWindow.Instance.OnGUI(); } catch { }
	}

	private void DrawWindowContent()
	{
		// v0.47.0：删掉这里 1 Hz 的 AnnualTickManager.RebuildActiveList()（全图扫描）。
		// 活跃列表已由觉醒/死亡事件增量维护，且排行榜窗口也有自己的 1 Hz 快照；
		// 两个窗口各自重建会造成每秒 2 次全图扫描。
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
		GUI.color = new Color(DSUITheme.BorderLight.r, DSUITheme.BorderLight.g, DSUITheme.BorderLight.b, 0.3f);
		GUI.DrawTexture(new Rect((val).x, (val).y, (val).width, (val).height), (Texture)(object)Texture2D.whiteTexture);
		GUI.color = DSUITheme.AccentGold;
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

		/// <summary>v0.59.13 银灰 HUD：1px 银发丝描边 + 四角直角括号（corner brackets，截图签名元素）。</summary>
		private void DrawHudFrame(Rect r, float bracket)
		{
			Color prev = GUI.color;
			GUI.color = DSUITheme.BorderLight;
			GUI.DrawTexture(new Rect(r.x, r.y, r.width, 1f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.x, r.yMax - 1f, r.width, 1f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.x, r.y, 1f, r.height), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.xMax - 1f, r.y, 1f, r.height), Texture2D.whiteTexture);
			GUI.color = DSUITheme.AccentGold;
			GUI.DrawTexture(new Rect(r.x, r.y, bracket, 2f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.x, r.y, 2f, bracket), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.xMax - bracket, r.y, bracket, 2f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.xMax - 2f, r.y, 2f, bracket), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.x, r.yMax - 2f, bracket, 2f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.x, r.yMax - bracket, 2f, bracket), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.xMax - bracket, r.yMax - 2f, bracket, 2f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.xMax - 2f, r.yMax - bracket, 2f, bracket), Texture2D.whiteTexture);
			GUI.color = prev;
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

			// 背景：实心色块（分段卡）；v0.57.0 补悬停提亮，鼠标扫过时能看出"可点"
			bool hovered = !isActive && Event.current != null && tabRect.Contains(Event.current.mousePosition);
			// v0.59.13：页签底色走银灰皮肤字段（激活=薄荷暗染，悬停/常态=冷灰卡）
			Color tabBg = isActive
				? DSUITheme.CardBgActive
				: (hovered ? DSUITheme.HoverBg : DSUITheme.CardBg);
			GUI.color = tabBg;
			GUI.DrawTexture(tabRect, Texture2D.whiteTexture);
			GUI.color = Color.white;

			// 未选中：底边压 1px 暗线，页签之间不会糊成一条；选中：金色上下边线
			if (isActive)
			{
				GUI.color = DSUITheme.AccentGold;
				GUI.DrawTexture(new Rect(tabRect.x, tabRect.y, tabRect.width, 2f), Texture2D.whiteTexture);
				GUI.DrawTexture(new Rect(tabRect.x, tabRect.yMax - 2f, tabRect.width, 2f), Texture2D.whiteTexture);
				GUI.color = Color.white;
			}
			else
			{
				GUI.color = DSUITheme.Separator;
				GUI.DrawTexture(new Rect(tabRect.x, tabRect.yMax - 1f, tabRect.width, 1f), Texture2D.whiteTexture);
				GUI.color = Color.white;
			}

			// 文字（样式来自池，颜色用 GUI.color）
			GUIStyle ts = DSGUIStylePool.Label(tabFont, isActive ? FontStyle.Bold : FontStyle.Normal, true, TextAnchor.MiddleCenter);
			GUI.color = isActive ? DSUITheme.TitleText : DSUITheme.BodyText;
			GUI.Label(tabRect, UILocalization.Get(TabKeys[(int)tabId]), ts);
			GUI.color = Color.white;
			// v0.59.13 HUD 序号标签（截图 [00] 式）：页签够宽时左上角标薄荷序号
			if (tabW > 56f)
			{
				GUIStyle idxStyle = DSGUIStylePool.Label(Mathf.Max(8, tabFont - 5), FontStyle.Normal, false, TextAnchor.UpperLeft);
				GUI.color = DSUITheme.AccentGold;
				GUI.Label(new Rect(tabRect.x + 5f, tabRect.y + 2f, 22f, 12f), (i + 1).ToString("00"), idxStyle);
				GUI.color = Color.white;
			}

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
		case Tab.Abilities:
			DrawTabAbilities();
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

    }
}
