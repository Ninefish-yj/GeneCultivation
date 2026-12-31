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

	/// <summary>阶位图鉴降级两栏形态下，进阶路径栏的单列滚动位置（三栏模式不使用）。</summary>
	private Vector2 _realmPathScroll;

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
		_realmPathScroll = Vector2.zero;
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


	private float NavWidth => 136f;
	private float LeftPanelWidth => 246f;
	/// <summary>
	/// 底部信息条高度：设计下限 28 屏素，字号放大到信息条里的字（以及关闭/刷新圆键）装不下时自动顶开。
	/// 口径与 CultivationRankWindow.FooterH 一致，1.0 档仍是 28（LineH(13)=20 + 8 = 28）。
	/// </summary>
	private float FooterH => Mathf.Max(28f, DSGUIStylePool.LineH(13) + UIScale.Px(8f));
	private float _titleBarH = 30f;
	private Vector2 _leftScroll = Vector2.zero;
	private Rect _contentScreenRect;
	private float ContentHeight => Mathf.Max(120f, (_windowRect).height - _titleBarH - FooterH - 12f);

	private Rect LeftScrollArea()
	{
		return new Rect(_contentScreenRect.x + NavWidth, _contentScreenRect.y,
			LeftPanelWidth, Mathf.Max(50f, _contentScreenRect.height));
	}

	private Rect GenericScrollArea()
	{
		return new Rect(_contentScreenRect.x + NavWidth + LeftPanelWidth, _contentScreenRect.y,
			Mathf.Max(50f, _contentScreenRect.width - NavWidth - LeftPanelWidth), Mathf.Max(50f, _contentScreenRect.height));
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


	private bool PillBtn(string text, int font, bool primary = false, float minW = 46f)
	{
		float w = CosmicWidgets.PillW(font, text, minW);
		float h = CosmicWidgets.PillH(font);
		Rect r = GUILayoutUtility.GetRect(w, h, GUILayout.Width(w), GUILayout.Height(h));
		return CosmicWidgets.PillButton(r, text, font, primary);
	}

	private bool PillBtnFill(string text, int font, bool primary = false)
	{
		float h = CosmicWidgets.PillH(font);
		Rect r = GUILayoutUtility.GetRect(10f, h, GUILayout.ExpandWidth(true), GUILayout.Height(h));
		return CosmicWidgets.PillButton(r, text, font, primary);
	}

    }
