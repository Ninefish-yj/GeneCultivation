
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
		_leftScroll = DSTouchScroll.Handle(Code.UI.DSUIScroll.Begin(_leftScroll,
			(GUILayoutOption[])(object)new GUILayoutOption[2] { GUILayout.Width(LeftPanelWidth), GUILayout.Height(_archiveArea.height) }), LeftScrollArea());
		GUILayout.BeginVertical(CosmicWidgets.PanelStyle(), (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.ExpandWidth(true) });
		DSGUIHelper.ColoredLabel(UILocalization.Get(TabKeys[(int)_currentTab]), DSUITheme.TitleText, _currentFontSize + 1, FontStyle.Bold);
		DrawSeparator();
		DrawAbilityFilterPanel();
		GUILayout.EndVertical();
		Code.UI.DSUIScroll.End();
		GUILayout.EndVertical();
	}

	private void DrawPageIntro(string title, string description)
	{
		DSGUIHelper.ColoredLabel(title, CosmicCanvas.GoldBright, _currentFontSize + 2, FontStyle.Bold);
		GUILayout.Space(SpacingSmall);
		DSGUIHelper.ColoredLabel(description, DSUITheme.SecondaryText, _currentFontSize - 1);
		DrawSeparator();
	}

	private void DrawCodexPage(Rect area)
	{
	    if (area.width < 120f || area.height < 100f) return;
	    if (_currentTab == Tab.Home)
	    {
	        DrawLibraryHome(area);
	        return;
	    }

	    float padX = UIScale.Px(14f), padY = UIScale.Px(10f), gap = UIScale.Px(12f);
	    float cardGap = Mathf.Max(SpacingLarge, UIScale.Px(10f));
	    float navMin = Mathf.Max(UIScale.Px(112f), DSGUIStylePool.LineH(13) * 3.6f + UIScale.Px(30f));
	    float midMin = Mathf.Max(UIScale.Px(200f), DSGUIStylePool.LineH(11) * 12f);
	    const float rightMin = 120f;
	    float topCap = UIScale.Px(206f);
	    float bottomCap = UIScale.Px(180f);
	    float detailHeadH = Mathf.Max(18f, DSGUIStylePool.LineH(10) + UIScale.Px(6f)) + 8f;
	    float detailRowH = Mathf.Max(38f, DSGUIStylePool.LineH(16) + 2f * SpacingSmall);

	    // 移动端 / 横屏判定：与 DSConfigManager 的设备口径一致（isMobilePlatform，或触摸 + 高 DPI）；横屏按 Screen 宽 > 高。
	    bool mobile = false, landscape = false;
	    try
	    {
	        mobile = Application.isMobilePlatform || (Input.touchSupported && Screen.dpi > 100f);
	        landscape = Screen.width > Screen.height;
	    }
	    catch (System.Exception ex) { Code.Core.Safe.Report("AbilityCodexPanel", ex); }

	    RealmCodexLayoutPlan plan = RealmCodexLayout.Compute(
	        area.width, area.height, UIScale.Factor,
	        padX, padY, gap, cardGap, navMin, midMin, rightMin,
	        topCap, bottomCap, detailHeadH, detailRowH, mobile, landscape);

	    Rect nav = RealmCodexToRect(plan.Nav, area);
	    DrawRealmNavRail(nav);
	    if (_currentTab == Tab.Home) return;
	    if (_currentTab != Tab.RealmCodex)
	    {
	        DrawArchiveAndList(plan);
	        return;
	    }

	    Rect cards = RealmCodexToRect(plan.Cards, area);
	    Rect detail = RealmCodexToRect(plan.Detail, area);

	    using (CosmicCanvas.ClipScope.Begin(new Rect(area.x, area.y, area.width, area.height)))
	    {
	        Vector2 burst = new Vector2(cards.xMax + cards.width * 0.42f - area.x, nav.y + nav.height * 0.34f - area.y);
	        CosmicCanvas.DrawStarBurst(burst, Mathf.Min(area.width, area.height) * 0.30f, 0.62f);
	    }

	    cards.height = plan.CardBottom.Bottom - plan.CardTop.Y;
	    DrawRealmCards(cards, plan);
	    DrawRealmPathPanel(detail, detailHeadH, detailRowH, plan.DetailScrollNeeded);
	}

	/// <summary>纯逻辑裁定器输出的局部矩形换算为面板绝对矩形（裁定器不依赖 UnityEngine）。</summary>
	private static Rect RealmCodexToRect(UiBox box, Rect area)
	{
	    return new Rect(area.x + box.X, area.y + box.Y, box.W, box.H);
	}

	private void DrawRealmNavRail(Rect r)
	{
	    int count = VisibleTabCount();
	    float ideal = Mathf.Max(50f, DSGUIStylePool.LineH(13) + DSGUIStylePool.LineH(9) + 16f);
	    float height = Mathf.Clamp((r.height + 4f) / count - 4f, Mathf.Max(36f, DSGUIStylePool.LineH(13) + 10f), ideal);
	    float contentH = count * (height + 4f) - 4f;
	    bool scroll = contentH > r.height + 0.5f;
	    float width = scroll ? Mathf.Max(1f, r.width - ScrollGutter()) : r.width;
	    Rect content = new Rect(0f, 0f, width, Mathf.Max(r.height, contentH));
	    _navScroll = DSTouchScroll.Handle(DSUIScroll.BeginGui(r, scroll ? _navScroll : Vector2.zero, content), ScreenRect(r));
	    for (int i = 0; i < count; i++)
	    {
	        Tab tabId = VisibleTabAt(i);
	        Rect itemRect = new Rect(0f, i * (height + 4f), width, height);
	        var entry = new CosmicWidgets.NavEntry(UILocalization.Get(TabKeys[(int)tabId]), TabCodes[(int)tabId]);
	        if (CosmicWidgets.NavItem(itemRect, entry, _currentTab == tabId) && _currentTab != tabId)
	        {
	            SelectChapter(tabId);
	        }
	    }
	    DSUIScroll.End();
	}

	private static float ScrollGutter()
	{
	    GUIStyle bar = GUI.skin.verticalScrollbar;
	    return Mathf.Max(16f, bar.fixedWidth + bar.margin.left + bar.margin.right);
	}

	private void DrawRealmCards(Rect view, RealmCodexLayoutPlan plan)
	{
	    int unlocked = GetUnlockedRealmCount();
	    int tier = _selectedRealmTier > 0 ? _selectedRealmTier : Mathf.Clamp(unlocked, 1, 13);
	    string hint = Bi("选择阶位节点查看详情", "Select a tier to view details");
	    string desc = RealmFeatures.GetRealmFeatureDescription(tier);
	    string stats = BuildRealmStatsText(tier);
	    float width = view.width;
	    MeasureRealmCards(plan, width, hint, desc, stats, out UiBox top, out UiBox bottom);
	    bool scroll = bottom.Bottom > view.height + 0.5f;
	    if (scroll)
	    {
	        width = Mathf.Max(1f, width - ScrollGutter());
	        MeasureRealmCards(plan, width, hint, desc, stats, out top, out bottom);
	    }
	    var content = new Rect(0f, 0f, width, scroll ? bottom.Bottom : view.height);
	    _realmCardsScroll = DSTouchScroll.Handle(
	        DSUIScroll.BeginGui(view, scroll ? _realmCardsScroll : Vector2.zero, content), ScreenRect(view));
	    DrawRealmProgressCard(RealmCodexToRect(top, content), hint);
	    DrawRealmTierCard(RealmCodexToRect(bottom, content), tier, tier <= unlocked, desc, stats);
	    DSUIScroll.End();
	}

	private static float CardPadding(float width) => Mathf.Min(UIScale.Px(16f), width * 0.09f);

	private static float WrappedHeight(string text, int font, float width)
	{
	    if (string.IsNullOrEmpty(text)) return 0f;
	    return DSUIText.Height(text, DSGUIStylePool.Label(font, FontStyle.Normal, true, TextAnchor.UpperLeft), width) + 2f;
	}

	private static void MeasureRealmCards(RealmCodexLayoutPlan plan, float width, string hint, string desc,
	    string stats, out UiBox top, out UiBox bottom)
	{
	    float pad = CardPadding(width);
	    float w = Mathf.Max(1f, width - pad * 2f - 2f);
	    float frame = 2f * pad + 2f + UIScale.Px(18f) + UIScale.Px(4f);
	    float progressH = frame + Mathf.Max(DSGUIStylePool.LineH(17), UIScale.Px(24f))
	        + Mathf.Max(UIScale.Px(46f), DSGUIStylePool.LineH(40))
	        + UIScale.Px(2f) + UIScale.Px(12f) + UIScale.Px(8f) + WrappedHeight(hint, 10, w);
	    float tierH = frame + Mathf.Max(DSGUIStylePool.LineH(20), UIScale.Px(28f))
	        + DSGUIStylePool.LineH(10) + UIScale.Px(8f)
	        + 3f * Mathf.Max(24f, DSGUIStylePool.LineH(12) + UIScale.Px(10f)) + UIScale.Px(10f);
	    if (!string.IsNullOrEmpty(desc)) tierH += WrappedHeight(desc, 11, w) + UIScale.Px(8f);
	    if (!string.IsNullOrEmpty(stats)) tierH += UIScale.Px(18f) + WrappedHeight(stats, 10, w);
	    RealmCodexLayout.StackCards(plan, width, progressH, tierH, out top, out bottom);
	}

	private void DrawRealmProgressCard(Rect r, string hint)
	{
	    CosmicCanvas.DrawGlassPanel(r, CosmicCanvas.Panel, CosmicCanvas.Hairline, 10f);
	    using (CosmicCanvas.ClipScope.Begin(new Rect(r.x + 1f, r.y + 1f, r.width - 2f, r.height - 2f)))
	    {
	        float pad = CardPadding(r.width);
	        float x = pad, w = Mathf.Max(1f, r.width - pad * 2f - 2f), y = pad;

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

	        DrawWrapped(x, ref y, w, hint, 10, CosmicCanvas.Muted);
	    }
	}

	private void DrawRealmTierCard(Rect r, int shownTier, bool isUnlocked, string desc, string stats)
	{
	    CosmicCanvas.DrawGlassPanel(r, CosmicCanvas.Panel, CosmicCanvas.Hairline, 10f);
	    using (CosmicCanvas.ClipScope.Begin(new Rect(r.x + 1f, r.y + 1f, r.width - 2f, r.height - 2f)))
	    {
	        float pad = CardPadding(r.width);
	        float x = pad, w = Mathf.Max(1f, r.width - pad * 2f - 2f), y = pad;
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

	        if (!string.IsNullOrEmpty(desc))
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

	        if (!string.IsNullOrEmpty(stats))
	        {
	            CosmicWidgets.SectionLabel(new Rect(x, y, w, UIScale.Px(14f)), "// BASE STATS");
	            y += UIScale.Px(18f);
	            DrawWrapped(x, ref y, w, stats, 10, CosmicCanvas.Body);
	        }
	    }
	}

	private void DrawRealmPathPanel(Rect r, float headH, float minRowH, bool scroll)
	{
	    // 表头与滚动内容使用相邻矩形，滚动不会将节点画到标题上。
	    headH = Mathf.Min(headH, r.height * 0.38f);
	    string title = UILocalization.Get(TabKeys[(int)Tab.RealmCodex]);
	    string count = GetUnlockedRealmCount().ToString("00") + " / 13";
	    float countW = Mathf.Min(r.width * 0.40f, UIScale.FitTextW(DSGUIStylePool.Label(10, FontStyle.Bold), count, 44f));
	    float titleW = r.width - countW - 4f;
	    Label2(new Rect(r.x, r.y, titleW, headH), title,
	        CosmicWidgets.FitLabel(12, FontStyle.Bold, TextAnchor.MiddleLeft, title, titleW), CosmicCanvas.GoldBright);
	    Label2(new Rect(r.xMax - countW, r.y, countW, headH), count,
	        CosmicWidgets.FitLabel(10, FontStyle.Bold, TextAnchor.MiddleRight, count, countW), CosmicCanvas.GoldDim);
	    CosmicCanvas.DrawHLine(new Rect(r.x, r.y + headH - 1f, r.width, 1f), CosmicCanvas.Hairline);
	    Rect view = new Rect(r.x, r.y + headH, r.width, r.height - headH);
	    float rowH = Mathf.Max(minRowH, view.height / RealmCodexLayout.RealmTierCount);
	    float width = scroll ? Mathf.Max(1f, view.width - ScrollGutter()) : view.width;
	    Rect content = new Rect(0f, 0f, width, scroll ? rowH * RealmCodexLayout.RealmTierCount : view.height);
	    _realmPathScroll = DSTouchScroll.Handle(
	        DSUIScroll.BeginGui(view, scroll ? _realmPathScroll : Vector2.zero, content), ScreenRect(view));
	    int unlocked = GetUnlockedRealmCount();
	    int activeTier = _selectedRealmTier > 0 ? _selectedRealmTier : Mathf.Clamp(unlocked, 1, 13);
	    for (int tier = 1; tier <= RealmCodexLayout.RealmTierCount; tier++)
	        DrawRealmNode(new Rect(0f, (tier - 1) * rowH, width, rowH), tier, activeTier, unlocked);
	    DSUIScroll.End();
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

	private void DrawWrapped(float x, ref float y, float w, string text, int font, Color color)
	{
	    if (string.IsNullOrEmpty(text)) return;
	    GUIStyle st = DSGUIStylePool.Label(font, FontStyle.Normal, true, TextAnchor.UpperLeft);
	    float h = WrappedHeight(text, font, w);
	    Color prev = GUI.color;
	    GUI.color = color;
	    GUI.Label(new Rect(x, y, w, h), text, st);
	    GUI.color = prev;
	    y += h;
	}

	private static void Label2(Rect r, string text, GUIStyle style, Color c)
	{
	    if (string.IsNullOrEmpty(text)) return;
	    Color prev = GUI.color;
	    GUI.color = c;
	    GUI.Label(r, text, style);
	    GUI.color = prev;
	}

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
		catch (System.Exception __safeEx) { Code.Core.Safe.Report("AbilityCodexPanel", __safeEx); }
		_unlockedRealmCache = num;
		return num;
	}

	private string BuildRealmStatsText(int tier)
	{
		try
		{
			string traitId = Code.Traits.TraitManager.GetRealmTraitId(tier);
			if (string.IsNullOrEmpty(traitId)) return "";
			ActorTrait trait = AssetManager.traits.get(traitId);
			if (trait == null || trait.base_stats == null) return "";
			bool en = UILocalization.IsEnglishUI;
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
			Code.Core.Safe.Report("AbilityCodexPanel", dsEx);
			return "";
		}
	}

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
		catch (System.Exception dsEx) { Code.Core.Safe.Report("AbilityCodexPanel", dsEx); }
		return 0f;
	}

	private void DrawTabStats()
	{
		_genericScroll = DSTouchScroll.Handle(Code.UI.DSUIScroll.Begin(_genericScroll, (GUILayoutOption[])(object)new GUILayoutOption[1] { GUILayout.Height(ContentHeight) }), GenericScrollArea());
		DrawPageIntro(UILocalization.Get(TabKeys[(int)Tab.Stats]), Bi(UILocalization.Get("codex_global_stats"), "Global statistics of civilizations and cultivation"));
		GUILayout.BeginVertical(CosmicWidgets.PanelStyle());
		CultivationStats statsSnapshot = AnnualTickManager.GetStatsSnapshot();
		DSGUIHelper.ColoredLabel(string.Format(UILocalization.Get("stats_summary_fmt"),
			statsSnapshot.TotalCultivators, statsSnapshot.AverageTurbulence), DSUITheme.TitleText, _currentFontSize, FontStyle.Bold);
		GUILayout.Space(SpacingSmall);
		DSGUIHelper.ColoredLabel(string.Format(UILocalization.Get("last_settlement_fmt"),
			AnnualTickManager.LastSettledCount, AnnualTickManager.LastSettleDurationMs), DSUITheme.SecondaryText, _currentFontSize - 1);
		if (World.world != null)
		{
			float num4 = (float)World.world.getCurWorldTime();
			int num5 = Mathf.FloorToInt(num4 / 60f) + 1;
			int num6 = Mathf.FloorToInt(num4 % 60f / 5f) + 1;
			if (num6 > 12)
			{
				num6 = 12;
			}
			GUILayout.Space(SpacingSmall);
			GUILayout.Label(string.Format(UILocalization.Get("current_year_fmt"), num5, num6), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
		}
		GUILayout.EndVertical();
		GUILayout.Space(SpacingMedium);
		DSGUIHelper.ColoredLabel(UILocalization.Get("realm_distribution"), CosmicCanvas.Gold, _currentFontSize, FontStyle.Bold);
		GUILayout.Space(SpacingSmall);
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
		GUIStyle rowStyle = DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true);
		float trackW = Mathf.Min(UIScale.Px(250f), ListWidth * 0.38f);
		float nameWidth = ListWidth - trackW - SpacingMedium;
		bool inline = true;
		for (int j = 0; j < array.Length; j++)
		{
			array[j] = $"{j + 1,2}. {array[j]}: {tierDist[j]}";
			if (rowStyle.CalcSize(new GUIContent(array[j])).x > nameWidth) inline = false;
		}
		for (int j = 0; j < 13; j++)
		{
			if (inline) GUILayout.BeginHorizontal();
			GUILayout.Label(array[j], rowStyle, GUILayout.Width(inline ? nameWidth : ListWidth));
			GUILayout.Space(inline ? SpacingMedium : SpacingSmall);
			float barH = UIScale.Px(5f);
			float slotH = inline ? DSGUIStylePool.LineH(_currentFontSize) : barH;
			Rect track = GUILayoutUtility.GetRect(0f, slotH, GUILayout.Width(inline ? trackW : ListWidth), GUILayout.Height(slotH));
			CosmicWidgets.ProgressTrack(new Rect(track.x, track.center.y - barH * 0.5f, track.width, barH),
			    (float)tierDist[j] / num7, DSUITheme.GetTierColor(j + 1));
			if (inline) GUILayout.EndHorizontal();
			GUILayout.Space(inline ? SpacingSmall : SpacingMedium);
		}
		GUILayout.Space(SpacingMedium);
		GUILayout.BeginVertical(CosmicWidgets.PanelStyle());
		GUILayout.Label(string.Format(UILocalization.Get("global_counts_fmt"), SectManager.GetAllSects().Count, DisasterManager.GetRiftCount(), Code.Dimension.DimensionRealmManager.GetInhabitantCount()), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
		GUILayout.Space(SpacingSmall);
		GUILayout.Label(string.Format(UILocalization.Get("barrier_status_fmt"), DisasterManager.GetBarrierIntegrity(), DisasterManager.GetBarrierStatus()), DSGUIStylePool.Label(_currentFontSize, FontStyle.Normal, true), GUILayout.ExpandWidth(true));
		GUILayout.EndVertical();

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


    }
}
