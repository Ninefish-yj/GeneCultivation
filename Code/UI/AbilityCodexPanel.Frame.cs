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
			// v0.59.14：品牌带（参考 STELLAR EXODUS 加载屏）——左 logo 星芒 + 双行标题，右上 SECTOR 状态代号 + 关闭
			GUIStyle titleStyle = CosmicWidgets.SerifTitle(16, TextAnchor.UpperLeft);
			float titleTextH = Code.UI.DSUIText.Height(UILocalization.Get("panel_title"), titleStyle, _windowRect.width - 180f);
			float titleBarH = Mathf.Max(44f, titleTextH + 24f);
			_titleBarH = titleBarH;
			Rect titleRect = new Rect(_windowRect.x, _windowRect.y, _windowRect.width, titleBarH);
			Rect closeRect = new Rect(_windowRect.xMax - Mathf.Max(44f, titleBarH + 14f), _windowRect.y + 1f, Mathf.Max(40f, titleBarH - 2f), titleBarH - 2f);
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
			CosmicCanvas.DrawBackdrop(_windowRect, 0.80f, 0.16f, 0.12f);
			// v0.59.15：品牌带不再铺独立底纹，直接透出星海底
			// v0.59.14：内容区低调程序化星芒/点阵背景（低透明度，不占用列表空间）
			// v0.59.15：内容区由 CosmicCanvas.DrawBackdrop 统一绘制，移除旧点阵背景
			// （旧 DrawStarfield 已移除）
			// 品牌带底边金强调线 + 窗口银发丝描边 + 四角直角括号
			GUI.color = new Color(DSUITheme.AccentLime.r, DSUITheme.AccentLime.g, DSUITheme.AccentLime.b, 0.55f);
			GUI.DrawTexture(new Rect(titleRect.x, titleRect.yMax - 1f, titleRect.width, 1f), Texture2D.whiteTexture);
			DrawHudFrame(_windowRect, 11f);

			// 左侧程序化 logo 星芒
			float logoSize = Mathf.Min(30f, titleBarH - 14f);
			Rect logoRect = new Rect(titleRect.x + 14f, titleRect.y + (titleBarH - logoSize) / 2f, logoSize, logoSize);
			DrawBrandMark(logoRect);

			// 双行标题（logo 右侧）：上方大写副标，下方主标题
			float textX = logoRect.xMax + 12f;
			float textW = Mathf.Max(120f, closeRect.x - textX - 150f);
			GUIStyle subStyle = DSGUIStylePool.Label(Mathf.Max(9, _currentFontSize - 5), FontStyle.Normal, false, TextAnchor.UpperLeft);
			float subH = 14f;
			GUI.color = DSUITheme.SecondaryText;
			Code.UI.DSUIText.Draw(new Rect(textX, titleRect.y + 5f, textW, subH), "DIVINE  CODEX", subStyle);
			GUI.color = DSUITheme.TitleText;
			Code.UI.DSUIText.Draw(new Rect(textX, titleRect.y + 5f + subH, textW, titleTextH), UILocalization.Get("panel_title"), titleStyle);
			GUI.color = Color.white;

			// 右上状态行：SECTOR // 页签代号（银灰）+ 编号（荧光绿），截图 USER // GUEST-SECURE 式
			string code = TabCodes[(int)_currentTab];
			GUIStyle statusStyle = DSGUIStylePool.Label(Mathf.Max(9, _currentFontSize - 5), FontStyle.Normal, false, TextAnchor.UpperRight);
			GUIStyle codeStyle = DSGUIStylePool.Label(Mathf.Max(8, _currentFontSize - 6), FontStyle.Normal, false, TextAnchor.UpperRight);
			float statusW = Mathf.Max(120f, closeRect.x - titleRect.x - 16f);
			Rect statusRect = new Rect(closeRect.x - statusW, titleRect.y + 6f, statusW, titleBarH - 12f);
			GUI.color = DSUITheme.SecondaryText;
			Code.UI.DSUIText.Draw(new Rect(statusRect.x, statusRect.y, statusRect.width, 13f), "SECTOR // " + code, statusStyle);
			GUI.color = DSUITheme.AccentLime;
			Code.UI.DSUIText.Draw(new Rect(statusRect.x, statusRect.y + 14f, statusRect.width, 12f), "SEI-" + ((int)_currentTab + 1).ToString("00") + "A", codeStyle);
			GUI.color = Color.white;

			GUI.color = new Color(0.9f, 0.3f, 0.3f);
			if (CosmicWidgets.RoundButton(new Rect(closeRect.x + (closeRect.width - 28f) * 0.5f, closeRect.y + (closeRect.height - 28f) * 0.5f, 28f, 28f), "×", false, null))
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

			// v0.59.15：底部状态条（三段式收口）——页签代号 + 解锁进度
			string footerLeft = "SECTOR " + TabCodes[(int)_currentTab] + "  ·  " + UILocalization.Get(TabKeys[(int)_currentTab]);
			if (_currentTab == Tab.RealmCodex) footerLeft += "  ·  " + GetUnlockedRealmCount() + " / 13";
			CosmicWidgets.InfoFooter(new Rect(_windowRect.x, _windowRect.yMax - 28f, _windowRect.width, 28f),
				footerLeft, null, null, null);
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
			// v0.59.14：三栏式——左侧竖排导航 + 中间信息栏 + 右侧内容区（参考金蓝主页左分层布局）
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			DrawSideNav();
			GUILayout.Space(SpacingSmall);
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
		GUI.color = DSUITheme.AccentLime;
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
			GUI.color = DSUITheme.AccentLime;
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

	/// <summary>v0.59.14 矩形细边框（调用前先设好 GUI.color）。</summary>
	private void DrawRectBorder(Rect r, float t)
	{
		GUI.DrawTexture(new Rect(r.x, r.y, r.width, t), Texture2D.whiteTexture);
		GUI.DrawTexture(new Rect(r.x, r.yMax - t, r.width, t), Texture2D.whiteTexture);
		GUI.DrawTexture(new Rect(r.x, r.y, t, r.height), Texture2D.whiteTexture);
		GUI.DrawTexture(new Rect(r.xMax - t, r.y, t, r.height), Texture2D.whiteTexture);
	}

	/// <summary>v0.59.14 品牌带左侧程序化 logo：细方框 + 中心十字星芒 + 四角刻度小块。</summary>
	private void DrawBrandMark(Rect r)
	{
		Color prev = GUI.color;
		GUI.color = new Color(DSUITheme.AccentLime.r, DSUITheme.AccentLime.g, DSUITheme.AccentLime.b, 0.85f);
		GUI.DrawTexture(new Rect(r.x, r.y, r.width, 1f), Texture2D.whiteTexture);
		GUI.DrawTexture(new Rect(r.x, r.yMax - 1f, r.width, 1f), Texture2D.whiteTexture);
		GUI.DrawTexture(new Rect(r.x, r.y, 1f, r.height), Texture2D.whiteTexture);
		GUI.DrawTexture(new Rect(r.xMax - 1f, r.y, 1f, r.height), Texture2D.whiteTexture);
		float cx = r.center.x, cy = r.center.y;
		float arm = r.width * 0.26f;
		GUI.color = DSUITheme.TitleText;
		GUI.DrawTexture(new Rect(cx - arm, cy - 0.5f, arm * 2f, 1f), Texture2D.whiteTexture);
		GUI.DrawTexture(new Rect(cx - 0.5f, cy - arm, 1f, arm * 2f), Texture2D.whiteTexture);
		GUI.color = DSUITheme.AccentLime;
		float s = 2f;
		GUI.DrawTexture(new Rect(r.x + 3f, r.y + 3f, s, s), Texture2D.whiteTexture);
		GUI.DrawTexture(new Rect(r.xMax - 3f - s, r.y + 3f, s, s), Texture2D.whiteTexture);
		GUI.DrawTexture(new Rect(r.x + 3f, r.yMax - 3f - s, s, s), Texture2D.whiteTexture);
		GUI.DrawTexture(new Rect(r.xMax - 3f - s, r.yMax - 3f - s, s, s), Texture2D.whiteTexture);
		GUI.color = prev;
	}





		/// <summary>v0.59.14：左侧竖排导航——徽章序号在左、中文页签名 + 英文代号在右（参考金蓝主页左菜单）。</summary>
	private void DrawSideNav()
	{
	    if (!IsTabVisible(_currentTab)) _currentTab = Tab.RealmCodex;
	    int tabCount = VisibleTabCount();

	    GUILayout.BeginVertical(new GUILayoutOption[] { GUILayout.Width(NavWidth), GUILayout.ExpandHeight(true) });

	    Rect capRect = GUILayoutUtility.GetRect(NavWidth, 16f, GUILayout.Width(NavWidth), GUILayout.Height(16f));
	    CosmicWidgets.SectionLabel(capRect, "// NAV");
	    GUILayout.Space(SpacingSmall);

	    for (int i = 0; i < tabCount; i++)
	    {
	        Tab tabId = VisibleTabAt(i);
	        Rect itemRect = GUILayoutUtility.GetRect(NavWidth, 46f, GUILayout.Width(NavWidth), GUILayout.Height(46f));
	        bool isActive = _currentTab == tabId;
	        CosmicWidgets.NavEntry entry = new CosmicWidgets.NavEntry(
	            UILocalization.Get(TabKeys[(int)tabId]), TabCodes[(int)tabId]);
	        if (CosmicWidgets.NavItem(itemRect, entry, isActive, null) && _currentTab != tabId)
	        {
	            _currentTab = tabId;
	            _genericScroll = Vector2.zero;
	            _leftScroll = Vector2.zero;
	        }
	        GUILayout.Space(5f);
	    }

	    GUILayout.EndVertical();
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
