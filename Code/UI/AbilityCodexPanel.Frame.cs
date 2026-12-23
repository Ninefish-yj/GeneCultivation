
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
		long perfT0 = Code.Core.PerfMeter.Begin();
		try { OnGUICore(); }
		finally { Code.Core.PerfMeter.End(Code.Core.PerfMeter.Section.UiGui, perfT0); }
	}

	private void OnGUICore()
	{
            Code.UI.DSUIScroll.CloseAll();
		if (Code.UI.DimensionRealmWindow.IsVisible())
		{
			Code.Core.Safe.Run("AbilityCodexPanel", () => { Code.UI.DimensionRealmWindow.Instance.OnGUI(); });
			return;
		}

		if (_visible)
		{
			try
			{
				DSUITheme.PushSilver();
			GUIStyle titleStyle = CosmicWidgets.SerifTitle(16, TextAnchor.UpperLeft);
			float titleTextH = Code.UI.DSUIText.Height(UILocalization.Get("panel_title"), titleStyle, _windowRect.width - 180f);
			float titleBarH = Mathf.Max(44f, titleTextH + 24f);
			_titleBarH = titleBarH;
			Rect titleRect = new Rect(_windowRect.x, _windowRect.y, _windowRect.width, titleBarH);
			Rect closeRect = new Rect(_windowRect.xMax - Mathf.Max(44f, titleBarH + 14f), _windowRect.y + 1f, Mathf.Max(40f, titleBarH - 2f), titleBarH - 2f);
			Event current = Event.current;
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
			CosmicCanvas.DrawBackdrop(_windowRect, 0.86f, 0.12f, 0.10f, _currentTab != Tab.RealmCodex);
			GUI.color = new Color(DSUITheme.AccentLime.r, DSUITheme.AccentLime.g, DSUITheme.AccentLime.b, 0.55f);
			GUI.DrawTexture(new Rect(titleRect.x, titleRect.yMax - 1f, titleRect.width, 1f), Texture2D.whiteTexture);
			DrawHudFrame(_windowRect);

			float logoSize = Mathf.Min(30f, titleBarH - 14f);
			Rect logoRect = new Rect(titleRect.x + 14f, titleRect.y + (titleBarH - logoSize) / 2f, logoSize, logoSize);
			DrawBrandMark(logoRect);

			float textX = logoRect.xMax + 12f;
			float textW = Mathf.Max(120f, closeRect.x - textX - 150f);
			GUIStyle subStyle = DSGUIStylePool.Label(Mathf.Max(9, _currentFontSize - 5), FontStyle.Normal, false, TextAnchor.UpperLeft);
			float subH = DSGUIStylePool.LineH(Mathf.Max(9, _currentFontSize - 5));
			GUI.color = DSUITheme.SecondaryText;
			Code.UI.DSUIText.Draw(new Rect(textX, titleRect.y + 5f, textW, subH), "DIVINE  CODEX", subStyle);
			GUI.color = DSUITheme.TitleText;
			Code.UI.DSUIText.Draw(new Rect(textX, titleRect.y + 5f + subH, textW, titleTextH), UILocalization.Get("panel_title"), titleStyle);
			GUI.color = Color.white;

			string code = TabCodes[(int)_currentTab];
			GUIStyle statusStyle = DSGUIStylePool.Label(Mathf.Max(9, _currentFontSize - 5), FontStyle.Normal, false, TextAnchor.UpperRight);
			GUIStyle codeStyle = DSGUIStylePool.Label(Mathf.Max(8, _currentFontSize - 6), FontStyle.Normal, false, TextAnchor.UpperRight);
			float statusW = Mathf.Max(120f, closeRect.x - titleRect.x - 16f);
			float statusLh = DSGUIStylePool.LineH(Mathf.Max(9, _currentFontSize - 5));
			float codeLh = DSGUIStylePool.LineH(Mathf.Max(8, _currentFontSize - 6));
			float statusTotal = statusLh + codeLh;
			Rect statusRect = new Rect(closeRect.x - statusW, titleRect.y + (titleBarH - statusTotal) * 0.5f, statusW, statusTotal);
			GUI.color = DSUITheme.SecondaryText;
			Code.UI.DSUIText.Draw(new Rect(statusRect.x, statusRect.y, statusRect.width, statusLh), "SECTOR // " + code, statusStyle);
			GUI.color = DSUITheme.AccentLime;
			Code.UI.DSUIText.Draw(new Rect(statusRect.x, statusRect.y + statusLh, statusRect.width, codeLh), "SEI-" + ((int)_currentTab + 1).ToString("00") + "A", codeStyle);
			GUI.color = Color.white;

			GUI.color = new Color(0.9f, 0.3f, 0.3f);
			// 关闭圆键：28 屏素是设计下限，字号放大后按键里的「×」（基准 13）要跟着变大，否则 2.0 档会顶满。
			float closeBtn = Mathf.Max(28f, DSGUIStylePool.LineH(13) + UIScale.Px(4f));
			if (CosmicWidgets.RoundButton(new Rect(closeRect.x + (closeRect.width - closeBtn) * 0.5f, closeRect.y + (closeRect.height - closeBtn) * 0.5f, closeBtn, closeBtn), "×", false, null))
			{
				_visible = false;
				Event.current.Use();
			}
			GUI.color = Color.white;
			Rect contentRect = new Rect(_windowRect.x, _windowRect.y + titleBarH, _windowRect.width,
				Mathf.Max(80f, _windowRect.height - titleBarH - FooterH));
			_contentScreenRect = contentRect;
			GUILayout.BeginArea(contentRect);
			try
			{
				DrawWindowContent();
			}
			catch (Exception ex)
			{
				Code.UI.DSUIScroll.CloseAll();
				Code.Core.Safe.Report("AbilityCodexPanel", ex);
			}
			Code.Core.Safe.Run("AbilityCodexPanel", () => { GUILayout.EndArea(); });

			string footerLeft = "SECTOR " + TabCodes[(int)_currentTab] + "  ·  " + UILocalization.Get(TabKeys[(int)_currentTab]);
			if (_currentTab == Tab.RealmCodex) footerLeft += "  ·  " + GetUnlockedRealmCount() + " / 13";
			CosmicWidgets.InfoFooter(new Rect(_windowRect.x, _windowRect.yMax - FooterH, _windowRect.width, FooterH),
				footerLeft, null, null, null);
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
			if (!string.IsNullOrEmpty(GUI.tooltip))
			{
				Vector2 mousePosition = Event.current.mousePosition;
				string tooltip = GUI.tooltip;
				// 提示框字号必须跟面板同一套倍率：原来借用 GUI.skin.label（原版 skin，不跟 UiFontScale），
				// 大字号下提示框是唯一"小字"，所以这里改走 DSGUIStylePool.Label 的缩放样式。
				GUIStyle tipStyle = DSGUIStylePool.Label(Mathf.Max(10, _currentFontSize - 2), FontStyle.Normal, true, TextAnchor.UpperLeft);
				GUIContent val = new GUIContent(tooltip);
				Vector2 val2 = tipStyle.CalcSize(val);
				float num3 = Mathf.Min(val2.x + 16f, (_windowRect).width - 20f);
				float num4 = Code.UI.DSUIText.Height(tooltip, tipStyle, num3 - 16f) + 10f;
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
				Code.UI.DSUIText.Draw(new Rect(num5 + 8f, num6 + 5f, num3 - 16f, num4 - 10f), tooltip, tipStyle);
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

		Code.Core.Safe.Run("AbilityCodexPanel", () => { Code.UI.CultivationRankWindow.Instance.OnGUI(); });
	}

	private void DrawWindowContent()
	{
		int num = Mathf.Clamp(Mathf.FloorToInt((_windowRect).width / 60f), 10, 24);
		int num2 = Mathf.Clamp(Mathf.FloorToInt((_windowRect).height / 50f), 10, 24);
		_currentFontSize = Mathf.Min(num, num2);
		using (DSGUISkinInjector.Inject(_currentFontSize))
		{
			if (_currentTab == Tab.RealmCodex)
			{
				DrawRealmCodexPage(new Rect(0f, 0f, _contentScreenRect.width, _contentScreenRect.height));
				return;
			}
			GUILayout.BeginVertical(Array.Empty<GUILayoutOption>());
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
			Rect val = new Rect((_windowRect).x + (_windowRect).width - 22f, (_windowRect).y + (_windowRect).height - 22f, 20f, 20f);
		Color color = GUI.color;
		bool hot = val.Contains(Event.current != null ? Event.current.mousePosition : Vector2.zero);
		GUI.color = hot ? CosmicCanvas.Gold : new Color(CosmicCanvas.Gold.r, CosmicCanvas.Gold.g, CosmicCanvas.Gold.b, 0.35f);
		for (int i = 0; i < 3; i++)
		{
			GUI.DrawTexture(new Rect(val.xMax - 4f - (float)(i * 5), val.yMax - 4f - (float)(i * 5), (float)(4 + i * 5), 1f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(val.xMax - 4f - (float)(i * 5), val.yMax - 4f - (float)(i * 5), 1f, (float)(4 + i * 5)), Texture2D.whiteTexture);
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

		private void DrawHudFrame(Rect r)
		{
			Color prev = GUI.color;
			GUI.color = new Color(CosmicCanvas.Gold.r, CosmicCanvas.Gold.g, CosmicCanvas.Gold.b, 0.22f);
			GUI.DrawTexture(new Rect(r.x, r.y, r.width, 1f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.x, r.yMax - 1f, r.width, 1f), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.x, r.y, 1f, r.height), Texture2D.whiteTexture);
			GUI.DrawTexture(new Rect(r.xMax - 1f, r.y, 1f, r.height), Texture2D.whiteTexture);
			GUI.color = prev;
		}

	private void DrawRectBorder(Rect r, float t)
	{
		GUI.DrawTexture(new Rect(r.x, r.y, r.width, t), Texture2D.whiteTexture);
		GUI.DrawTexture(new Rect(r.x, r.yMax - t, r.width, t), Texture2D.whiteTexture);
		GUI.DrawTexture(new Rect(r.x, r.y, t, r.height), Texture2D.whiteTexture);
		GUI.DrawTexture(new Rect(r.xMax - t, r.y, t, r.height), Texture2D.whiteTexture);
	}

	private void DrawBrandMark(Rect r)
	{
		float s = Mathf.Min(r.width, r.height);
		Rect mark = new Rect(r.center.x - s * 0.42f, r.center.y - s * 0.42f, s * 0.84f, s * 0.84f);
		CosmicCanvas.DrawDiamondGlow(mark, CosmicCanvas.Gold,
			new Color(CosmicCanvas.Gold.r, CosmicCanvas.Gold.g, CosmicCanvas.Gold.b, 0.22f));
		CosmicCanvas.DrawDiamond(new Rect(mark.center.x - s * 0.14f, mark.center.y - s * 0.14f, s * 0.28f, s * 0.28f),
			CosmicCanvas.VoidDeep);
	}

	private void DrawSideNav()
	{
	    if (!IsTabVisible(_currentTab)) _currentTab = Tab.RealmCodex;
	    int tabCount = VisibleTabCount();

	    GUILayout.BeginVertical(new GUILayoutOption[] { GUILayout.Width(NavWidth), GUILayout.ExpandHeight(true) });

	    Rect capRect = GUILayoutUtility.GetRect(NavWidth, Mathf.Max(16f, DSGUIStylePool.LineH(9)),
	        GUILayout.Width(NavWidth), GUILayout.Height(Mathf.Max(16f, DSGUIStylePool.LineH(9))));
	    CosmicWidgets.SectionLabel(capRect, "// NAV");
	    GUILayout.Space(SpacingSmall);

	    float navItemH = Mathf.Max(46f, DSGUIStylePool.LineH(13) + DSGUIStylePool.LineH(8) + 18f);
	    for (int i = 0; i < tabCount; i++)
	    {
	        Tab tabId = VisibleTabAt(i);
	        Rect itemRect = GUILayoutUtility.GetRect(NavWidth, navItemH, GUILayout.Width(NavWidth), GUILayout.Height(navItemH));
	        bool isActive = _currentTab == tabId;
	        CosmicWidgets.NavEntry entry = new CosmicWidgets.NavEntry(
	            UILocalization.Get(TabKeys[(int)tabId]), TabCodes[(int)tabId]);
	        if (CosmicWidgets.NavItem(itemRect, entry, isActive, i, null) && _currentTab != tabId)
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
			if (!IsTabVisible(Tab.Sect)) break;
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
