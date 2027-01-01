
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
		if (Event.current.type == EventType.Repaint) DimensionTerrainTextures.Prune();
		if (Code.UI.DimensionRealmWindow.IsVisible())
		{
			Code.Core.Safe.Run("AbilityCodexPanel", () => { Code.UI.DimensionRealmWindow.Instance.OnGUI(); });
			return;
		}
		Code.UI.DimensionRealmWindow.DrawTravelHud();

		if (_visible)
		{
			float titleBarH = Mathf.Max(50f, DSGUIStylePool.LineH(17) + 20f);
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
			_windowRect.width = Mathf.Min(_windowRect.width, Screen.width - 12f);
			_windowRect.height = Mathf.Min(_windowRect.height, Screen.height - 12f);
			_windowRect.x = Mathf.Clamp(_windowRect.x, 6f, Screen.width - _windowRect.width - 6f);
			_windowRect.y = Mathf.Clamp(_windowRect.y, 6f, Screen.height - _windowRect.height - 6f);
			Rect titleRect = new Rect(_windowRect.x, _windowRect.y, _windowRect.width, titleBarH);
			Rect closeRect = CosmicWidgets.BrandCloseRect(titleRect);
			CosmicCanvas.DrawBackdrop(_windowRect, 0.86f, 0.12f, 0.10f, _currentTab != Tab.RealmCodex);
			DrawHudFrame(_windowRect);
			CosmicWidgets.BrandBar(titleRect, null, UILocalization.Get("panel_title"), null, null, () => _visible = false);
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

			string footerLeft = UILocalization.Get(TabKeys[(int)_currentTab]);
			if (_currentTab == Tab.RealmCodex) footerLeft += "  ·  " + GetUnlockedRealmCount() + " / 13";
			CosmicWidgets.InfoFooter(new Rect(_windowRect.x, _windowRect.yMax - FooterH, _windowRect.width, FooterH),
				string.IsNullOrEmpty(_statusMessage) ? footerLeft : _statusMessage, null, null, null);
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
				float num5 = mousePosition.x + num3 + 12f <= _windowRect.xMax ? mousePosition.x + 12f : mousePosition.x - num3 - 12f;
				float num6 = mousePosition.y + num4 + 12f <= _windowRect.yMax ? mousePosition.y + 12f : mousePosition.y - num4 - 12f;
				num5 = Mathf.Clamp(num5, _windowRect.x + 5f, _windowRect.xMax - num3 - 5f);
				num6 = Mathf.Clamp(num6, _windowRect.y + 5f, Mathf.Max(_windowRect.y + 5f, _windowRect.yMax - num4 - 5f));
				DSUIRoundArt.DrawFrame(new Rect(num5, num6, num3, num4), DSUITheme.PanelBg, DSUITheme.BorderLight, 6f);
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

		Code.Core.Safe.Run("AbilityCodexPanel", () => { Code.UI.CultivationRankWindow.Instance.OnGUI(); });
	}

	private void DrawWindowContent()
	{
		int num = Mathf.Clamp(Mathf.FloorToInt((_windowRect).width / 60f), 10, 24);
		int num2 = Mathf.Clamp(Mathf.FloorToInt((_windowRect).height / 50f), 10, 24);
		_currentFontSize = Mathf.Min(num, num2);
		using (DSGUISkinInjector.Inject(_currentFontSize))
		{
			if (!IsTabVisible(_currentTab)) _currentTab = Tab.RealmCodex;
			DrawCodexPage(new Rect(0f, 0f, _contentScreenRect.width, _contentScreenRect.height));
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
		GUI.color = CosmicCanvas.Hairline;
		DrawRectBorder(r, 1f);
		GUI.color = prev;
		CosmicCanvas.DrawCornerBrackets(r, CosmicCanvas.Gold, 14f, 2f);
	}

	private void DrawRectBorder(Rect r, float t)
	{
		GUI.DrawTexture(new Rect(r.x, r.y, r.width, t), Texture2D.whiteTexture);
		GUI.DrawTexture(new Rect(r.x, r.yMax - t, r.width, t), Texture2D.whiteTexture);
		GUI.DrawTexture(new Rect(r.x, r.y, t, r.height), Texture2D.whiteTexture);
		GUI.DrawTexture(new Rect(r.xMax - t, r.y, t, r.height), Texture2D.whiteTexture);
	}

	private void DrawArchiveAndList(RealmCodexLayoutPlan plan)
	{
		UiBox list = RealmCodexLayout.ReadingArea(plan);
		if (_currentTab == Tab.Abilities)
		{
			float line = DSGUIStylePool.LineH(_currentFontSize - 2);
			RealmCodexLayout.SplitBody(plan, out var archive, out list,
				Mathf.Max(170f, line * 8f + ScrollGutter() + 24f), Mathf.Max(290f, line * 16f));
			_archiveArea = new Rect(archive.X, archive.Y, archive.W, archive.H);
			GUILayout.BeginArea(_archiveArea);
			try { DrawLeftInfoPanel(); }
			finally { DSUIScroll.CloseAll(); GUILayout.EndArea(); }
		}
		CosmicCanvas.DrawGlassPanel(new Rect(list.X, list.Y, list.W, list.H),
			CosmicCanvas.Panel, CosmicCanvas.Hairline, 10f);
		UiBox inner = RealmCodexLayout.Inset(list, SpacingLarge);
		_listArea = new Rect(inner.X, inner.Y, inner.W, inner.H);
		GUILayout.BeginArea(_listArea);
		try { DrawActiveTabContent(); }
		finally { DSUIScroll.CloseAll(); GUILayout.EndArea(); }
	}

	private void DrawActiveTabContent()
	{
		switch (_currentTab)
		{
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
	}

    }
}
