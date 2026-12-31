using System.Collections.Generic;
using Code.UI;
using UnityEngine;
using Code.Dimension;

namespace Code.UI
{
    public partial class DimensionRealmWindow
    {
        private DimensionRealmLayout _layout;
        private Rect _uiHeaderRect;
        private Rect _uiPanelRect;
        private Rect _uiPanelContentRect;
        private Rect _uiStageRect;
        private Rect _uiTabsRect;
        private Rect _uiDockRect;
        private Rect _uiCloseRect;
        private readonly List<Rect> _uiChromeRects = new List<Rect>(10);

        private static string NavLabel(int pIndex)
        {
            switch (pIndex)
            {
                case 0: return UILocalization.Get("dim_ui_nav_world");
                case 1: return UILocalization.Get("dim_ui_nav_space");
                default: return UILocalization.Get("dim_ui_nav_actions");
            }
        }

        private void HandleTouchScroll()
        {
            if (Input.touchCount != 1) return;
            Touch t = Input.GetTouch(0);
            if (t.phase != TouchPhase.Moved && t.phase != TouchPhase.Stationary) return;
            Vector2 local = new Vector2(t.position.x, Screen.height - t.position.y);
            if (!_uiPanelContentRect.Contains(local)) return;
            if (Event.current.type == EventType.MouseDrag) Event.current.Use();
            if (Event.current.type != EventType.Repaint) return;
            _panelScroll.y = Mathf.Max(0f, _panelScroll.y + t.deltaPosition.y);
        }

        private bool IsPointerOverChrome(Vector2 p)
        {
            for (int i = 0; i < _uiChromeRects.Count; i++)
                if (_uiChromeRects[i].Contains(p)) return true;
            return false;
        }

        private DimensionRealmLayout ResolveLayout()
        {
            float w = Screen.width;
            float h = Screen.height;
            Rect sa = Screen.safeArea;
            UiBox safe = TechniqueUiLayout.ScreenSafeArea(w, h, sa.x, sa.y, sa.width, sa.height);
            float pref = TechniqueUiLayout.PreferredScale(h);
            UiBox hud = TechniqueUiLayout.CornerHudReserve(safe, pref, Code.Core.GeneCultivationConfig.UiFontScale);
            return DimensionRealmLayoutCore.Compute(w, h, safe, hud, (int)_page);
        }

        private void DrawFlowUI()
        {
            DimensionRealmLayout l = ResolveLayout();
            _layout = l;
            if (l.Unit <= 0f || l.Header.IsDefault) return;

            _uiHeaderRect = ToRect(l.Header);
            _uiCloseRect = ToRect(l.Close);
            _uiPanelRect = ToRect(l.Panel);
            _uiPanelContentRect = ToRect(l.PanelContent);
            _uiStageRect = ToRect(l.Stage);
            _uiTabsRect = ToRect(l.Tabs);
            _uiDockRect = ToRect(l.Dock);

            _uiChromeRects.Clear();
            _uiChromeRects.Add(_uiHeaderRect);
            _uiChromeRects.Add(_uiCloseRect);
            _uiChromeRects.Add(_uiPanelRect);
            _uiChromeRects.Add(_uiTabsRect);
            _uiChromeRects.Add(_uiDockRect);

            HandleTouchScroll();
            var spaces = _page == RealmPage.World ? DimensionRealmManager.GetAllSpaces() : null;
            DrawSpaceCanvas(_uiStageRect, spaces);
            DrawPanelShell(l);
            DrawPanelContent(l, spaces);
            DrawTabs(l);
            DrawDock(l);
            DrawHeader(l);
        }

        #region 顶部标题栏（整条避让左上角演武/决斗按钮，关闭按钮并入右侧）
        private void DrawHeader(DimensionRealmLayout pL)
        {
            Rect r = _uiHeaderRect;
            float u = pL.Unit;
            if (Event.current.type == EventType.Repaint)
            {
                CosmicCanvas.DrawHairlineWithDiamond(new Rect(r.x, r.yMax - 1f, r.width, 1f),
                    CosmicCanvas.HairlineLit, 6f * u);
                if (pL.ShowEmblem)
                {
                    Rect mark = ToRect(pL.Emblem);
                    CosmicCanvas.DrawDiamondOutline(mark, CosmicCanvas.GoldDim, 1.5f);
                    DrawDiamondExact(mark.center, mark.width * 0.24f, CosmicCanvas.GoldBright);
                }
            }

            Rect title = ToRect(pL.Title);
            DrawText(title, UILocalization.Get("dim_ui_title"), Mathf.RoundToInt(pL.TitleFontPx),
                CosmicCanvas.GoldBright, TextAnchor.MiddleLeft, FontStyle.Bold);

            if (pL.ShowHeaderStats)
            {
                // 左侧总览已有详细统计。这里仅列当前页和天幕读数，留出完整的标题列。
                string veil = UILocalization.Get("dim_world_veil") + "  " +
                    Mathf.RoundToInt(DimensionRealmManager.GetVeilIntegrity()) + "%";
                Rect stats = ToRect(pL.Stats);
                int px = IPx(15f, 12f);
                float valueW = Mathf.Min(stats.width * 0.64f, TextW(veil, px, FontStyle.Bold));
                float x = stats.xMax - valueW;
                DrawText(new Rect(x, stats.y, valueW, stats.height), veil, px,
                    DimensionRealmManager.IsVeilThin() ? DSUITheme.DangerRed : DSUITheme.AccentGold,
                    TextAnchor.MiddleRight, FontStyle.Bold);
                DrawDiamondExact(new Vector2(x - 18f * u, stats.center.y), 3f * u, CosmicCanvas.GoldDim);
                DrawText(new Rect(stats.x, stats.y, x - stats.x - 36f * u, stats.height),
                    NavLabel((int)_page), px, DSUITheme.BodyText, TextAnchor.MiddleRight);
            }

            DrawCloseButton(ToRect(pL.Close), u);
        }

        private void DrawCloseButton(Rect pRect, float pUnit)
        {
            bool hover = pRect.Contains(Event.current.mousePosition);
            DSUIRoundArt.DrawFrame(pRect, hover ? DSUITheme.HoverBg : CosmicCanvas.Panel,
                hover ? DSUITheme.AccentGold : CosmicCanvas.Hairline, pRect.width * 0.5f);
            DrawText(pRect, "×", Mathf.Max(18, Mathf.RoundToInt(22f * pUnit)),
                hover ? CosmicCanvas.GoldBright : DSUITheme.BodyText, TextAnchor.MiddleCenter);
            if (GUI.Button(pRect, GUIContent.none, GUIStyle.none))
            {
                Hide();
                Event.current.Use();
            }
        }
        #endregion

        #region 面板底部页签（左下操作区）
        private bool NavEnabled(int pIndex)
        {
            if (pIndex == 0) return true;
            return CurrentSpace() != null;
        }

        private void DrawTabs(DimensionRealmLayout pL)
        {
            float u = pL.Unit;
            int px = Mathf.Max(13, Mathf.RoundToInt(16f * u));
            Rect tabs = ToRect(pL.Tabs);
            DSUIRoundArt.DrawRound(tabs, CosmicCanvas.VoidDeep, 7f * u);
            for (int i = 0; i < 3 && i < pL.TabCells.Length; i++)
            {
                Rect cell = ToRect(pL.TabCells[i]);
                bool active = (int)_page == i;
                bool enabled = NavEnabled(i);
                bool hover = enabled && cell.Contains(Event.current.mousePosition);
                if (active || hover)
                    DSUIRoundArt.DrawFrame(cell, active ? CosmicCanvas.PanelActive : DSUITheme.HoverBg,
                        active ? CosmicCanvas.HairlineLit : CosmicCanvas.Hairline, 7f * u);
                Color fg = !enabled ? DSUITheme.DimText : active ? CosmicCanvas.GoldBright : DSUITheme.BodyText;
                DrawText(new Rect(cell.x + 4f * u, cell.y, cell.width - 8f * u, cell.height),
                    NavLabel(i), px, fg, TextAnchor.MiddleCenter, active ? FontStyle.Bold : FontStyle.Normal);
                if (enabled && GUI.Button(cell, GUIContent.none, GUIStyle.none))
                {
                    _page = (RealmPage)i;
                    _panelScroll = Vector2.zero;
                    Event.current.Use();
                }
            }
        }
        #endregion

        #region 右下操作 Dock
        private void DrawDock(DimensionRealmLayout pL)
        {
            float u = pL.Unit;
            int px = Mathf.Max(13, Mathf.RoundToInt(17f * u));
            if (Event.current.type == EventType.Repaint)
                CosmicCanvas.DrawHairlineWithDiamond(new Rect(pL.StageInner.X, pL.Dock.Y - 12f * u,
                    pL.StageInner.W, 1f), CosmicCanvas.Hairline, 5f);

            if (!pL.DockSecondary.IsDefault)
            {
                Rect sec = ToRect(pL.DockSecondary);
                bool hover = sec.Contains(Event.current.mousePosition);
                string label = _page == RealmPage.Detail ? UILocalization.Get("dim_ui_back_world") : UILocalization.Get("dim_ui_nav_space");
                DrawGhostButton(sec, label, px, hover);
                if (GUI.Button(sec, GUIContent.none, GUIStyle.none))
                {
                    _page = _page == RealmPage.Detail ? RealmPage.World : RealmPage.Detail;
                    _panelScroll = Vector2.zero;
                    Event.current.Use();
                }
            }

            Rect pri = ToRect(pL.DockPrimary);
            bool pHover = pri.Contains(Event.current.mousePosition);
            string pText;
            if (_page == RealmPage.World) pText = UILocalization.Get("dim_ui_view_selected");
            else if (_page == RealmPage.Detail) pText = UILocalization.Get("dim_ui_nav_actions");
            else pText = UILocalization.Get("dim_ui_back_world");
            DrawPrimaryButton(pri, pText, px, pHover);
            if (GUI.Button(pri, GUIContent.none, GUIStyle.none))
            {
                if (_page == RealmPage.World)
                {
                    ViewSelectedActorSpace();
                }
                else if (_page == RealmPage.Detail)
                {
                    _page = RealmPage.Actions;
                    _panelScroll = Vector2.zero;
                }
                else
                {
                    _page = RealmPage.World;
                    _panelScroll = Vector2.zero;
                }
                Event.current.Use();
            }
        }
        #endregion

        #region 反馈
        private static void Notify(string pText)
        {
            Code.Core.DSNotificationManager.NotifyInfo(pText);
        }

        private static string _fbKey = "";
        private static float _fbTime = -99f;
        private static void Pulse(string pKey) { _fbKey = pKey; _fbTime = Time.time; }
        private static bool Fresh(string pKey) { return _fbKey == pKey && Time.time - _fbTime < 1.2f; }
        #endregion
    }
}
