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

	// v0.59.25：最小窗口尺寸随字体倍率提高。
	//   字号调到 2× 时，同样的三栏内容需要约 2× 的画布；仍把下限锁在 600×500，
	//   内容就只能靠溢出/重叠来"挤"——这是高倍率下布局被破坏的结构性原因。
	//   上限仍受屏幕约束（Mathf.Min），手机屏上不会撑出屏幕外。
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

	private int _selectedRealmTier;


	private string _newSectName;

	private string _selectedSectId;  // 当前选中展开详情的组织ID

	private string _statusMessage;

	private float _statusTimer;

	private int _currentFontSize;

	// 自绘窗口拖动状态（基因图谱同款）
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

	// v0.59.14：品牌带右上状态行用的英文短代号（截图 SECTOR // 式），不参与本地化
	private static readonly string[] TabCodes = new string[6] { "REALM", "ABIL", "STAT", "SECT", "RIFT", "GOD" };

	// v0.26.28：页签可按模组设置隐藏（异能组织关闭 → 隐藏「宗门」页签）
	private static bool IsTabVisible(Tab tab)
	{
		return tab != Tab.Sect || Code.Core.GeneCultivationConfig.EnableSectSystem;
	}

	// v0.47.0：页签枚举静态缓存。原来 VisibleTabCount/VisibleTabAt 每次都 Enum.GetValues（新建数组 + 逐项装箱），
	// 页签字号自适应循环里每轮要调十几次，是 OnGUI 里的高频小分配。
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

	/// <summary>把逻辑像素按倍率放大</summary>

	private float NavWidth => 136f;       // v0.59.14：左侧竖排导航栏宽（徽章图标 + 页签名）
	private float LeftPanelWidth => 246f;
	// v0.59.16：底部状态条固定占高，内容区不再与之重叠
	private const float FooterH = 28f;
	// v0.26.46：标题栏实际占高（内容区高度按它反算，避免超出 Area 被裁）
	private float _titleBarH = 30f;
	private Vector2 _leftScroll = Vector2.zero;
	private Rect _contentScreenRect;   // v0.26.95：内容区屏幕坐标（触控滚动判定）
	private float ContentHeight => Mathf.Max(120f, (_windowRect).height - _titleBarH - FooterH - 12f);   // v0.59.16：扣掉底部状态条

	/// <summary>v0.27.17：信息栏滚动判定区域（屏幕坐标）——导航栏右侧，只滚信息栏，不再误触正文。</summary>
	private Rect LeftScrollArea()
	{
		return new Rect(_contentScreenRect.x + NavWidth, _contentScreenRect.y,
			LeftPanelWidth, Mathf.Max(50f, _contentScreenRect.height));
	}

	/// <summary>v0.27.17：页签正文滚动判定区域（屏幕坐标）——信息栏右侧，与信息栏互不干扰。</summary>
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

	// ============================================================
	//  v0.59.24 自适应胶囊按钮
	//  宽度 = 文字实测 + 内边距（都随字体倍率），不再出现 BtnWidth(60/70/80/100)
	//  这种写死值——那种写法在中英文切换或倍率上调时必歪。
	// ============================================================

	/// <summary>胶囊按钮：宽度按自身文字实测，占一行。</summary>
	private bool PillBtn(string text, int font, bool primary = false, float minW = 46f)
	{
		float w = CosmicWidgets.PillW(font, text, minW);
		float h = CosmicWidgets.PillH(font);
		Rect r = GUILayoutUtility.GetRect(w, h, GUILayout.Width(w), GUILayout.Height(h));
		return CosmicWidgets.PillButton(r, text, font, primary);
	}

	/// <summary>胶囊按钮：撑满当前可用宽度（整行主操作）。</summary>
	private bool PillBtnFill(string text, int font, bool primary = false)
	{
		float h = CosmicWidgets.PillH(font);
		Rect r = GUILayoutUtility.GetRect(10f, h, GUILayout.ExpandWidth(true), GUILayout.Height(h));
		return CosmicWidgets.PillButton(r, text, font, primary);
	}

    }
