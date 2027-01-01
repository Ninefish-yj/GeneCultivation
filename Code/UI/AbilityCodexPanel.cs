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

public partial class AbilityCodexPanel : MonoBehaviour
{
	private enum Tab
	{
		RealmCodex,
		Abilities,
		Stats,
		Sect,
		Disaster,
		Divine
	}

	private bool _visible;

	private Rect _windowRect;

	private bool _isResizing;
		private Vector2 _resizeStartMouse;
		private Vector2 _resizeStartSize;

	private static float MIN_WINDOW_W { get { return Mathf.Min(UIScale.Px(600f), Mathf.Max(320f, Screen.width - 40f)); } }

	private static float MIN_WINDOW_H { get { return Mathf.Min(UIScale.Px(500f), Mathf.Max(280f, Screen.height - 40f)); } }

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


	private Vector2 _genericScroll;

	/// <summary>导航和阶位路径独立滚动，适配小屏及大字号。</summary>
	private Vector2 _realmPathScroll;
	private Vector2 _realmCardsScroll;
	private Vector2 _navScroll;

	private int _selectedRealmTier;


	private string _newSectName;

	private string _selectedSectId;

	private string _statusMessage;

	private float _statusTimer;

	private int _currentFontSize;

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
		_realmCardsScroll = _realmPathScroll = Vector2.zero;
		_selectedRealmTier = -1;
		_newSectName = UILocalization.Get("new_sect_name");
		_statusMessage = "";
		_statusTimer = 0f;
		_currentFontSize = 14;
	}

	private bool _isDragging;

	private Vector2 _dragStartMouse;

	private Vector2 _dragStartWindowPos;

	private static readonly string[] TabNames = new string[6]
	{
		UILocalization.Get("tab_realm_codex"),
		UILocalization.Get("tab_abilities"),
		UILocalization.Get("tab_stats"),
		UILocalization.Get("tab_sect"),
		UILocalization.Get("tab_disaster"),
		UILocalization.Get("tab_dimension")
	};

	private static readonly string[] TabKeys = new string[6] { "tab_realm_codex", "tab_abilities", "tab_stats", "tab_sect", "tab_disaster", "tab_dimension" };

	private static readonly string[] TabCodes = new string[6] { "REALM", "ABIL", "STAT", "SECT", "RIFT", "GOD" };

	private static bool IsTabVisible(Tab tab)
	{
		return tab != Tab.Sect || Code.Core.GeneCultivationConfig.EnableSectSystem;
	}

	private static readonly Tab[] AllTabs = (Tab[])Enum.GetValues(typeof(Tab));

	private static int VisibleTabCount()
	{
		int n = 0;
		for (int i = 0; i < AllTabs.Length; i++)
		{
			if (IsTabVisible(AllTabs[i])) n++;
		}
		return n;
	}

	private static Tab VisibleTabAt(int index)
	{
		int n = 0;
		for (int i = 0; i < AllTabs.Length; i++)
		{
			Tab t = AllTabs[i];
			if (!IsTabVisible(t)) continue;
			if (n == index) return t;
			n++;
		}
		return Tab.RealmCodex;
	}


	private Rect _archiveArea;
	private Rect _listArea;
	private float LeftPanelWidth => _archiveArea.width;
	/// <summary>
	/// 底部信息条高度：设计下限 28 屏素，字号放大到信息条里的字（以及关闭/刷新圆键）装不下时自动顶开。
	/// 口径与 CultivationRankWindow.FooterH 一致，1.0 档仍是 28（LineH(13)=20 + 8 = 28）。
	/// </summary>
	private float FooterH => Mathf.Max(28f, DSGUIStylePool.LineH(13) + UIScale.Px(8f));
	private Vector2 _leftScroll = Vector2.zero;
	private Rect _contentScreenRect;
	private float ContentHeight => _listArea.height;
	private Rect ScreenRect(Rect local) => new Rect(_contentScreenRect.x + local.x, _contentScreenRect.y + local.y, local.width, local.height);
	private Rect LeftScrollArea() => ScreenRect(_archiveArea);
	private Rect GenericScrollArea() => ScreenRect(_listArea);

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

	private void OnDestroy()
	{
		DimensionTerrainTextures.Clear();
	}

	private void Update()
	{
		if (Input.GetKeyDown(KeyCode.Escape) && _visible)
		{
			_visible = false;
		}
		if ((Input.GetKey((KeyCode)304) || Input.GetKey((KeyCode)303)) && Input.GetKeyDown((KeyCode)108))
		{
			_visible = !_visible;
		}
		Code.Core.Safe.Run("AbilityCodexPanel", () => { Code.UI.DimensionRealmWindow.CheckHotkey(); });

		if (_statusTimer > 0f)
		{
			_statusTimer -= Time.deltaTime;
			if (_statusTimer <= 0f)
			{
				_statusMessage = "";
			}
		}
	}


	private float ListWidth => Mathf.Max(1f, _listArea.width - ScrollGutter());
	private float FilterWidth => Mathf.Max(1f, LeftPanelWidth - ScrollGutter() - CosmicWidgets.PanelStyle().padding.horizontal);

	private bool FlowButton(ref float used, float width, string text, int font, bool primary, float minW)
	{
		bool first = used == 0f;
		if (RealmCodexLayout.PlaceAction(width, SpacingSmall, CosmicWidgets.PillW(font, text, minW),
		    ref used, out float button))
		{
			GUILayout.EndHorizontal();
			GUILayout.Space(SpacingSmall);
			GUILayout.BeginHorizontal();
		}
		else if (!first) GUILayout.Space(SpacingSmall);
		return SizedButton(text, font, primary, button);
	}

	private bool PillBtn(string text, int font, bool primary = false, float minW = 46f)
	{
		return SizedButton(text, font, primary, Mathf.Min(ListWidth, CosmicWidgets.PillW(font, text, minW)));
	}

	private bool SizedButton(string text, int font, bool primary, float width)
	{
		float h = CosmicWidgets.PillH(font);
		GUIStyle style = DSGUIStylePool.Label(Mathf.Max(8, font), primary ? FontStyle.Bold : FontStyle.Normal,
			true, TextAnchor.MiddleCenter);
		float pad = Mathf.Min(width * 0.1f, UIScale.Px(10f));
		float textW = width - 2f * pad;
		GUIContent label = new GUIContent(text);
		bool wrap = style.CalcSize(label).x > textW;
		if (wrap) h = Mathf.Max(h, style.CalcHeight(label, textW) + SpacingSmall);
		Rect r = GUILayoutUtility.GetRect(width, h, GUILayout.Width(width), GUILayout.Height(h));
		if (!wrap) return CosmicWidgets.PillButton(r, text, font, primary);
		bool hit = CosmicWidgets.PillButton(r, string.Empty, font, primary);
		Label2(new Rect(r.x + pad, r.y, textW, r.height), text, style,
			primary ? CosmicCanvas.GoldBright : CosmicCanvas.Body);
		return hit;
	}

	private bool PillBtnFill(string text, int font, bool primary = false)
	{
		float h = CosmicWidgets.PillH(font);
		Rect r = GUILayoutUtility.GetRect(10f, h, GUILayout.ExpandWidth(true), GUILayout.Height(h));
		return CosmicWidgets.PillButton(r, text, font, primary);
	}

    }
