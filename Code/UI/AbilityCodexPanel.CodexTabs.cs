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
		// v0.59.22：Unity 默认 "box"（深灰方角）换成星海玻璃面板，与阶位图鉴同源
		GUILayout.BeginVertical(CosmicWidgets.PanelStyle(), (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
		Rect archiveCap = GUILayoutUtility.GetRect(10f, Mathf.Max(16f, DSGUIStylePool.LineH(9)),
			GUILayout.ExpandWidth(true), GUILayout.Height(Mathf.Max(16f, DSGUIStylePool.LineH(9))));
		CosmicWidgets.SectionLabel(archiveCap, "// ARCHIVE");
		DSGUIHelper.ColoredLabel(UILocalization.Get(TabKeys[(int)_currentTab]), DSUITheme.TitleText, _currentFontSize + 1, FontStyle.Bold);
		DSGUIHelper.Separator();
		switch (_currentTab)
		{
		case Tab.RealmCodex:
		{
			int unlockedRealmCount = GetUnlockedRealmCount();
			int pct = unlockedRealmCount * 100 / 13;
			// 计数行：左荧光方块图标 + 已解锁数，右对齐 [百分比]（截图 00 / 37.2% 式）
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			Rect iconRect = GUILayoutUtility.GetRect(14f, 14f);
			GUI.color = DSUITheme.AccentLime;
			GUI.DrawTexture(iconRect, Texture2D.whiteTexture);
			GUI.color = Color.white;
			GUIStyle countStyle = DSGUIStylePool.Label(_currentFontSize, FontStyle.Bold, false, TextAnchor.MiddleLeft);
			GUI.color = DSUITheme.TitleText;
			GUILayout.Label(unlockedRealmCount + " / 13", countStyle);
			GUI.color = Color.white;
			GUILayout.FlexibleSpace();
			GUIStyle pctStyle = DSGUIStylePool.Label(_currentFontSize, FontStyle.Bold, false, TextAnchor.MiddleRight);
			GUI.color = DSUITheme.AccentLime;
			GUILayout.Label("[" + pct + "%]", pctStyle);
			GUI.color = Color.white;
			GUILayout.EndHorizontal();
			// v0.59.22：进度条改部件（圆角槽 + 金色填充 + 末端菱形），原来用 GUI.Box 的默认皮肤，是个灰方块
			Rect progressBar = GUILayoutUtility.GetRect(210f, Mathf.Max(4f, UIScale.Px(5f)),
				GUILayout.ExpandWidth(true), GUILayout.Height(Mathf.Max(4f, UIScale.Px(5f))));
			CosmicWidgets.ProgressTrack(progressBar, (float)unlockedRealmCount / 13f, CosmicCanvas.Gold);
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
					DSGUIHelper.ColoredLabel(realmStatsText, DSUITheme.BodyText, _currentFontSize - 2, (FontStyle)0);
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
	    // 兜底路径：正常情况下 Frame 会对本页走 DrawRealmCodexPage 的绝对坐标布局
	    DrawRealmCodexPage(new Rect(0f, 0f, _contentScreenRect.width, ContentHeight));
	}

	// ============================================================
	//  v0.59.16 阶位图鉴整页：左导航轨 / 中详情栏 / 右命途链
	//  全部绝对坐标绘制 + 面板内 BeginClip，避免内容溢出到窗口其它区域
	// ============================================================
	private void DrawRealmCodexPage(Rect area)
	{
	    if (area.width < 120f || area.height < 100f) return;
	    // v0.59.17：栏宽随字体倍率增长（文字变大了，栏也必须变宽，否则横向被压扁/截断）
	    float padX = UIScale.Px(14f), padY = UIScale.Px(10f), gap = UIScale.Px(12f);
	    float navMin = Mathf.Max(UIScale.Px(112f), DSGUIStylePool.LineH(13) * 3.6f + UIScale.Px(30f));
	    float navW = Mathf.Clamp(Mathf.Max(area.width * 0.16f, navMin), UIScale.Px(112f), area.width * 0.26f);
	    float midMin = Mathf.Max(UIScale.Px(200f), DSGUIStylePool.LineH(11) * 12f);
	    float midW = Mathf.Clamp(Mathf.Max(area.width * 0.30f, midMin), UIScale.Px(200f), area.width * 0.40f);

	    Rect nav = new Rect(area.x + padX, area.y + padY, navW, area.height - padY * 2f);
	    Rect mid = new Rect(nav.xMax + gap, nav.y, midW, nav.height);
	    Rect right = new Rect(mid.xMax + gap, nav.y, Mathf.Max(120f, area.xMax - padX - (mid.xMax + gap)), nav.height);

	    // v0.59.18：整页只画一枚主星芒，压在中栏/右栏接缝处、面板之下；
	    // 与窗口级星芒二选一，否则两团光环叠成"双眼"。
	    using (CosmicCanvas.ClipScope.Begin(new Rect(area.x, area.y, area.width, area.height)))
	    {
	        Vector2 burst = new Vector2(mid.xMax + midW * 0.42f - area.x, nav.y + nav.height * 0.34f - area.y);
	        CosmicCanvas.DrawStarBurst(burst, Mathf.Min(area.width, area.height) * 0.30f, 0.62f);
	    }

	    DrawRealmNavRail(nav);

	    // 中栏拆成两张卡：上=进度，下=阶位详情（整栏一张卡内容偏上时会留出大片空白）
	    float cardGap = UIScale.Px(10f);
	    float topH = Mathf.Min(nav.height * 0.46f, UIScale.Px(206f));
	    Rect midTop = new Rect(mid.x, mid.y, mid.width, topH);
	    Rect midBottom = new Rect(mid.x, midTop.yMax + cardGap, mid.width,
	        Mathf.Max(60f, mid.height - topH - cardGap));
	    DrawRealmProgressCard(midTop);
	    DrawRealmTierCard(midBottom);

	    DrawRealmPathPanel(right);
	}

	private void DrawRealmNavRail(Rect r)
	{
	    CosmicWidgets.SectionLabel(new Rect(r.x, r.y, r.width, 16f), "// NAV");

	    int tabCount = VisibleTabCount();
	    float top = r.y + DSGUIStylePool.LineH(10) + UIScale.Px(8f);
	    // 行高 = 文字两行（中文 13 + 代号 9）+ 内边距，随倍率增长
	    float itemIdeal = Mathf.Max(UIScale.Px(54f),
	        DSGUIStylePool.LineH(13) + DSGUIStylePool.LineH(9) + UIScale.Px(18f));
	    // 倍率很大时 6 项可能塞不下：按可用高度压缩行高（下限 40），保证 6 个页签都点得到
	    float itemRoom = Mathf.Max(40f, (r.yMax - top - DSGUIStylePool.LineH(9) - UIScale.Px(16f)) / Mathf.Max(1, tabCount) - UIScale.Px(4f));
	    float itemH = Mathf.Min(itemIdeal, itemRoom);
	    for (int i = 0; i < tabCount; i++)
	    {
	        Tab tabId = VisibleTabAt(i);
	        Rect itemRect = new Rect(r.x, top + i * (itemH + 4f), r.width, itemH);
	        if (itemRect.yMax > r.yMax) break;
	        CosmicWidgets.NavEntry entry = new CosmicWidgets.NavEntry(
	            UILocalization.Get(TabKeys[(int)tabId]), TabCodes[(int)tabId]);
	        bool active = _currentTab == tabId;
	        if (CosmicWidgets.NavItem(itemRect, entry, active, i, null) && !active)
	        {
	            _currentTab = tabId;
	            _genericScroll = Vector2.zero;
	            _leftScroll = Vector2.zero;
	        }
	    }

	    // 底部铭牌：当前页签代号，弱化处理
	    GUIStyle foot = DSGUIStylePool.Label(9, FontStyle.Normal, false, TextAnchor.MiddleLeft);
	    float lh = DSGUIStylePool.LineH(9);
	    CosmicCanvas.DrawHLine(new Rect(r.x, r.yMax - lh - 10f, r.width, 1f), CosmicCanvas.Hairline);
	    Label2(new Rect(r.x, r.yMax - lh - 6f, r.width, lh), "PATH // " + TabCodes[(int)_currentTab], foot, CosmicCanvas.Muted);
	}

	/// <summary>中栏上卡：总进度（大数字 + 进度轨 + 引导语）。</summary>
	private void DrawRealmProgressCard(Rect r)
	{
	    CosmicCanvas.DrawGlassPanel(r, CosmicCanvas.Panel, CosmicCanvas.Hairline, 10f);
	    using (CosmicCanvas.ClipScope.Begin(new Rect(r.x + 1f, r.y + 1f, r.width - 2f, r.height - 2f)))
	    {
	        float pad = UIScale.Px(16f);
	        float x = pad, w = Mathf.Max(40f, r.width - pad * 2f), y = pad;

	        CosmicWidgets.SectionLabel(new Rect(x, y, w, UIScale.Px(14f)), "// ARCHIVE");
	        y += UIScale.Px(18f);

	        GUIStyle title = CosmicWidgets.SerifTitle(17, TextAnchor.MiddleLeft);
	        float th = Mathf.Max(DSGUIStylePool.LineH(17), UIScale.Px(24f));
	        Label2(new Rect(x, y, w, th), UILocalization.Get(TabKeys[(int)_currentTab]), title, CosmicCanvas.GoldBright);
	        y += th + UIScale.Px(4f);

	        int unlocked = GetUnlockedRealmCount();
	        int pct = Mathf.Clamp(unlocked * 100 / 13, 0, 100);

	        GUIStyle num = CosmicWidgets.SerifTitle(40, TextAnchor.MiddleLeft);
	        GUIStyle den = DSGUIStylePool.Label(12, FontStyle.Normal, false, TextAnchor.LowerLeft);
	        GUIStyle pctStyle = DSGUIStylePool.Label(12, FontStyle.Bold, false, TextAnchor.MiddleRight);
	        float numH = Mathf.Max(UIScale.Px(46f), DSGUIStylePool.LineH(40));
	        Label2(new Rect(x, y, w * 0.5f, numH), unlocked.ToString(), num, CosmicCanvas.Text);
	        float numW = Mathf.Min(num.CalcSize(new GUIContent(unlocked.ToString())).x, w * 0.45f);
	        float denH = DSGUIStylePool.LineH(12);
	        Label2(new Rect(x + numW + UIScale.Px(6f), y + numH - denH - UIScale.Px(8f), w * 0.2f, denH),
	            "/ 13", den, CosmicCanvas.Muted);
	        Label2(new Rect(x, y + numH - denH - UIScale.Px(4f), w, denH), "[" + pct + "%]", pctStyle, CosmicCanvas.Gold);
	        y += numH + UIScale.Px(2f);

	        CosmicWidgets.ProgressTrack(new Rect(x, y, w, Mathf.Max(3f, UIScale.Px(4f))), unlocked / 13f, CosmicCanvas.Gold);
	        y += UIScale.Px(12f);

	        CosmicCanvas.DrawHairlineWithDiamond(new Rect(x, y, w, 1f), CosmicCanvas.Hairline, UIScale.Px(4f));
	        y += UIScale.Px(8f);

	        DrawWrapped(x, ref y, w, Bi("选择右侧阶位节点查看详情", "Select a tier on the right to view details"), 10, CosmicCanvas.Muted);
	    }
	}

	/// <summary>中栏下卡：选中阶位的名称 / 描述 / 三倍率 / 基础属性。</summary>
	private void DrawRealmTierCard(Rect r)
	{
	    CosmicCanvas.DrawGlassPanel(r, CosmicCanvas.Panel, CosmicCanvas.Hairline, 10f);
	    using (CosmicCanvas.ClipScope.Begin(new Rect(r.x + 1f, r.y + 1f, r.width - 2f, r.height - 2f)))
	    {
	        float pad = UIScale.Px(16f);
	        float x = pad, w = Mathf.Max(40f, r.width - pad * 2f), y = pad;
	        float bottom = r.height - pad;

	        int unlocked = GetUnlockedRealmCount();
	        int shownTier = _selectedRealmTier > 0 ? _selectedRealmTier : Mathf.Clamp(unlocked, 1, 13);
	        bool isUnlocked = shownTier <= unlocked;
	        Color tierColor = DSUITheme.GetTierColor(shownTier);

	        CosmicWidgets.SectionLabel(new Rect(x, y, w, UIScale.Px(14f)), isUnlocked ? "// CURRENT TIER" : "// LOCKED TIER");
	        y += UIScale.Px(18f);

	        GUIStyle tierTitle = CosmicWidgets.SerifTitle(20, TextAnchor.MiddleLeft);
	        float tth = Mathf.Max(DSGUIStylePool.LineH(20), UIScale.Px(28f));
	        Label2(new Rect(x + UIScale.Px(8f), y, w - UIScale.Px(8f), tth),
	            UILocalization.GetTierName(shownTier), tierTitle, isUnlocked ? CosmicCanvas.GoldBright : CosmicCanvas.Body);
	        CosmicCanvas.DrawVLine(new Rect(x, y + UIScale.Px(3f), 2f, tth - UIScale.Px(6f)), tierColor);
	        y += tth + UIScale.Px(4f);

	        float capH = DSGUIStylePool.LineH(10);
	        Label2(new Rect(x + UIScale.Px(8f), y, w - UIScale.Px(8f), capH),
	            shownTier.ToString("00") + " / 13  ·  " + (isUnlocked ? Bi("已解锁", "UNLOCKED") : Bi("未解锁", "LOCKED")),
	            DSGUIStylePool.Label(10, FontStyle.Normal, false, TextAnchor.MiddleLeft), CosmicCanvas.Muted);
	        y += capH + UIScale.Px(8f);

	        string desc = RealmFeatures.GetRealmFeatureDescription(shownTier);
	        if (!string.IsNullOrEmpty(desc) && y < bottom - UIScale.Px(80f))
	        {
	            DrawWrapped(x, ref y, w, desc, 11, isUnlocked ? CosmicCanvas.Body : CosmicCanvas.Muted);
	            y += UIScale.Px(8f);
	        }

	        float rowH = Mathf.Max(24f, DSGUIStylePool.LineH(12) + UIScale.Px(10f));
	        CosmicWidgets.StatRow(new Rect(x, y, w, rowH), Bi("战斗", "COMBAT"),
	            "x" + RealmFeatures.GetRealmCombatMultiplier(shownTier).ToString("F1"), new Color(0.92f, 0.55f, 0.52f));
	        y += rowH;
	        CosmicWidgets.StatRow(new Rect(x, y, w, rowH), Bi("防御", "DEFENSE"),
	            "x" + RealmFeatures.GetRealmDefenseMultiplier(shownTier).ToString("F1"), new Color(0.58f, 0.74f, 0.94f));
	        y += rowH;
	        CosmicWidgets.StatRow(new Rect(x, y, w, rowH), Bi("修炼", "CULTIVATION"),
	            "x" + RealmFeatures.GetRealmCultivationEfficiency(shownTier).ToString("F1"), new Color(0.66f, 0.86f, 0.66f));
	        y += rowH + UIScale.Px(10f);

	        string stats = BuildRealmStatsText(shownTier);
	        if (!string.IsNullOrEmpty(stats) && y < bottom - UIScale.Px(40f))
	        {
	            CosmicWidgets.SectionLabel(new Rect(x, y, w, UIScale.Px(14f)), "// BASE STATS");
	            y += UIScale.Px(18f);
	            DrawWrapped(x, ref y, w, stats, 10, CosmicCanvas.Body);
	        }
	    }
	}

	private void DrawRealmPathPanel(Rect r)
	{
	    // 面板内裁剪：命途链与装饰绝不溢出到中栏
	    using (CosmicCanvas.ClipScope.Begin(r))
	    {
	        Rect local = new Rect(0f, 0f, r.width, r.height);

	        // v0.59.18：主星芒已由 DrawRealmCodexPage 统一画在面板之下，这里只留极淡的轨道环，
	        // 避免同一区域出现两团光环。
	        Vector2 c = new Vector2(local.width * 0.72f, local.height * 0.34f);
	        float rad = Mathf.Min(local.width, local.height) * 0.30f;
	        CosmicCanvas.DrawHalo(c, rad * 1.10f, new Color(CosmicCanvas.Gold.r, CosmicCanvas.Gold.g, CosmicCanvas.Gold.b, 0.07f));

	        // 左侧竖向发丝 + 顶部小节头
	        CosmicCanvas.DrawVLine(new Rect(0f, 0f, 1f, local.height), new Color(1f, 1f, 1f, 0.05f));

	        float headH = Mathf.Max(18f, DSGUIStylePool.LineH(10) + UIScale.Px(6f));
	        CosmicWidgets.SectionLabel(new Rect(4f, 0f, local.width * 0.5f, headH), "// PATH OF ASCENSION");
	        GUIStyle cnt = DSGUIStylePool.Label(10, FontStyle.Bold, false, TextAnchor.MiddleRight);
	        float lh = DSGUIStylePool.LineH(10);
	        int cur = Mathf.Clamp(GetUnlockedRealmCount(), 1, 13);
	        Label2(new Rect(local.width * 0.4f, (headH - lh) * 0.5f, local.width * 0.6f - 4f, lh),
	            cur.ToString("00") + " / 13", cnt, CosmicCanvas.GoldDim);

	        // 13 阶纵向链：按可用高度均分，行高不低于 34（低于则文字降为单行模式）
	        float top = headH + 8f;
	        float avail = Mathf.Max(13f * 26f, local.height - top - 6f);
	        // 下限 26：窗口被拉到最小高度时 13 行也要全部塞下（低于 40 时节点自动降为单行模式）
	        float rowH = Mathf.Clamp(avail / 13f, 26f, 68f);
	        int unlocked = GetUnlockedRealmCount();
	        int activeTier = _selectedRealmTier > 0 ? _selectedRealmTier : Mathf.Clamp(unlocked, 1, 13);

	        for (int tier = 1; tier <= 13; tier++)
	        {
	            Rect row = new Rect(4f, top + (tier - 1) * rowH, local.width - 8f, rowH);
	            if (row.yMax > local.height) break;
	            DrawRealmNode(row, tier, activeTier, unlocked);
	        }
	    }
	}

	private void DrawRealmNode(Rect r, int tier, int activeTier, int unlocked)
	{
	    bool isUnlocked = tier <= unlocked;
	    bool active = tier == activeTier;
	    string tierText = tier.ToString("00") + " / 13";
	    string tierName = UILocalization.GetTierName(tier);
	    string stateText = isUnlocked ? Bi("已解锁", "UNLOCKED") : Bi("未解锁", "LOCKED");
	    Color accent = DSUITheme.GetTierColor(tier);
	    if (CosmicWidgets.StageNode(r, tierText, tierName, stateText, isUnlocked, active,
	        tier == 1, tier == 13, accent))
	    {
	        _selectedRealmTier = (active && _selectedRealmTier == tier) ? -1 : tier;
	    }
	}

	/// <summary>按宽度换行绘制，返回占用高度并推进 y。</summary>
	private void DrawWrapped(float x, ref float y, float w, string text, int font, Color color)
	{
	    if (string.IsNullOrEmpty(text)) return;
	    GUIStyle st = DSGUIStylePool.Label(font, FontStyle.Normal, true, TextAnchor.UpperLeft);
	    float h = DSUIText.Height(text, st, w);
	    Color prev = GUI.color;
	    GUI.color = color;
	    GUI.Label(new Rect(x, y, w, h + 2f), text, st);
	    GUI.color = prev;
	    y += h + 2f;
	}

	private static void Label2(Rect r, string text, GUIStyle style, Color c)
	{
	    if (string.IsNullOrEmpty(text)) return;
	    Color prev = GUI.color;
	    GUI.color = c;
	    GUI.Label(r, text, style);
	    GUI.color = prev;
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
		float num3 = Mathf.Clamp(((_windowRect).width - NavWidth - LeftPanelWidth) * 0.4f, 180f, 380f);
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
		float num8 = Mathf.Clamp(((_windowRect).width - NavWidth - LeftPanelWidth) * 0.3f, 100f, 250f);
		for (int j = 0; j < 13; j++)
		{
			GUILayout.BeginHorizontal(Array.Empty<GUILayoutOption>());
			GUILayout.Label($"{j + 1,2}. {array[j]}: {tierDist[j]}", DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
			float distW = Mathf.Max(2f, (float)tierDist[j] / (float)num7 * num8);
			float distH = Mathf.Max(5f, (float)(num2 - 6));
			Rect distBar = GUILayoutUtility.GetRect(distW, distH, GUILayout.Width(distW), GUILayout.Height(distH));
			CosmicWidgets.ProgressTrack(distBar, 1f, DSUITheme.GetTierColor(j + 1));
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
