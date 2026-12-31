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
            DrawSpaceCanvas(_uiStageRect);
            DrawPanelShell(l);
            DrawPanelContent(l);
            DrawTabs(l);
            DrawDock(l);
            DrawHeader(l);
        }

        #region 顶部标题栏（整条避让左上角演武/决斗按钮，关闭按钮并入右侧）
        private int TitleFontPx()
        {
            return Mathf.Max(18, Mathf.RoundToInt(_layout.TitleFontPx));
        }

        private void DrawHeader(DimensionRealmLayout pL)
        {
            Rect r = _uiHeaderRect;
            DrawGlassCard(r, 16f * pL.Unit, true);

            if (pL.ShowEmblem)
            {
                Rect eb = ToRect(pL.Emblem);
                Vector2 c = eb.center;
                float er = eb.width * 0.5f;
                DSUIRoundArt.DrawDisc(eb, DSUITheme.InputBg);
                DrawRingExact(c, er, Alpha(DSUITheme.AccentGold, 0.72f));
                DrawWorldCore(c, er * 0.27f, true);
            }

            Rect tr = ToRect(pL.Title);
            int titlePx = TitleFontPx();
            DrawText(tr, UILocalization.Get("dim_ui_title"), titlePx, DSUITheme.TitleText, TextAnchor.MiddleLeft,
                FontStyle.Bold, false, true, true);

            if (pL.ShowHeaderStats)
            {
                float u = pL.Unit;
                int px = Mathf.Max(11, Mathf.RoundToInt(13f * u));
                float chipH = pL.Stats.H;
                float y = pL.Stats.Y;
                float x = pL.Stats.X;
                float limit = pL.Stats.Right;

                float veil = DimensionRealmManager.GetVeilIntegrity();
                bool thin = DimensionRealmManager.IsVeilThin();
                int spaces = DimensionRealmManager.GetSpaceCount();
                int unstable = DimensionRealmManager.GetUnstableSpaceCount();
                int residents = DimensionRealmManager.GetInhabitantCount();

                string sVeil = UILocalization.Get("dim_world_veil") + " " + Mathf.RoundToInt(veil) + "%";
                string sSpaces = UILocalization.Get("dim_world_space_count") + " " + string.Format(UILocalization.Get("dim_world_space_count_fmt"), spaces);
                string sUnstable = string.Format(UILocalization.Get("dim_world_unstable_count_fmt"), unstable);
                string sResidents = string.Format(UILocalization.Get("dim_world_resident_total_fmt"), residents);

                DrawHeaderChip(ref x, y, chipH, limit, sVeil, px, thin ? DSUITheme.DangerRed : DSUITheme.SuccessGreen, thin ? DSUITheme.DangerRed : DSUITheme.SuccessGreen);
                DrawHeaderChip(ref x, y, chipH, limit, sSpaces, px, DSUITheme.BodyText, DSUITheme.AccentGold);
                DrawHeaderChip(ref x, y, chipH, limit, sUnstable, px, unstable > 0 ? DSUITheme.DangerRed : DSUITheme.SuccessGreen,
                    unstable > 0 ? DSUITheme.DangerRed : DSUITheme.SuccessGreen);
                DrawHeaderChip(ref x, y, chipH, limit, sResidents, px, DSUITheme.BodyText, DSUITheme.AccentPurple);
            }

            // 底部渐隐金线
            float lineX = r.x + 18f * pL.Unit;
            float lineW = Mathf.Max(0f, r.width - 36f * pL.Unit);
            DrawTint(new Rect(lineX, r.yMax - 1.3f, lineW, 1.3f), Texture2D.whiteTexture, Alpha(DSUITheme.BorderLight, 0.65f));

            DrawCloseButton(ToRect(pL.Close), pL.Unit);
        }

        private void DrawHeaderChip(ref float pX, float pY, float pH, float pLimit, string pText, int pPx, Color pFg, Color pDot)
        {
            float w = ChipWidth(pText, pPx, true);
            if (pX + w > pLimit) return;
            Rect cr = new Rect(pX, pY, w, pH);
            DrawPillText(cr, pText, pPx, pFg, pDot);
            pX += w + 8f * _layout.Unit;
        }

        private void DrawCloseButton(Rect pRect, float pUnit)
        {
            bool hover = pRect.Contains(Event.current.mousePosition);
            Vector2 c = pRect.center;
            float rad = pRect.width * 0.5f;
            DSUIRoundArt.DrawRound(pRect, hover ? DSUITheme.HoverBg : DSUITheme.InputBg, rad, 12);
            DrawRingExact(c, rad - 0.6f, hover ? DSUITheme.BorderLight : Alpha(DSUITheme.BorderLight, 0.55f));
            int px = Mathf.Max(18, Mathf.RoundToInt(pRect.width * 0.44f));
            DrawText(pRect, "×", px, hover ? DSUITheme.AccentGold : DSUITheme.TitleText, TextAnchor.MiddleCenter, FontStyle.Bold);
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
            for (int i = 0; i < 3 && i < pL.TabCells.Length; i++)
            {
                Rect cell = ToRect(pL.TabCells[i]);
                bool active = (int)_page == i;
                bool enabled = NavEnabled(i);
                bool hover = enabled && cell.Contains(Event.current.mousePosition);
                float radius = 12f * u;
                if (active)
                {
                    DSUIRoundArt.DrawRound(cell, DSUITheme.AccentGold, radius, 12);
                    Rect inner = new Rect(cell.x + 1f, cell.y + 1f, cell.width - 2f, cell.height - 2f);
                    DSUIRoundArt.DrawRound(inner, DSUITheme.CardBgActive, Mathf.Max(1f, radius - 1f), 12);
                }
                else
                {
                    DSUIRoundArt.DrawRound(cell, hover ? DSUITheme.BorderLight : Alpha(DSUITheme.BorderLight, 0.55f), radius, 12);
                    Rect inner = new Rect(cell.x + 1f, cell.y + 1f, cell.width - 2f, cell.height - 2f);
                    DSUIRoundArt.DrawRound(inner, hover ? DSUITheme.HoverBg : DSUITheme.InputBg, Mathf.Max(1f, radius - 1f), 12);
                }
                Color fg = !enabled ? Alpha(DSUITheme.SecondaryText, 0.55f) : (active ? DSUITheme.AccentGold : (hover ? DSUITheme.TitleText : DSUITheme.BodyText));
                float ds = 4.2f * u;
                Vector2 dc = new Vector2(cell.x + 16f * u, cell.center.y);
                DrawDiscExact(dc, ds, enabled ? (active ? DSUITheme.AccentGold : DSUITheme.SecondaryText) : Alpha(DSUITheme.SecondaryText, 0.4f));
                DrawText(new Rect(cell.x + 27f * u, cell.y, cell.width - 30f * u, cell.height),
                    NavLabel(i), px, fg, TextAnchor.MiddleLeft, active ? FontStyle.Bold : FontStyle.Normal);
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
            Rect dock = ToRect(pL.Dock);
            DSUIRoundArt.DrawRound(dock, DSUITheme.BorderLight, 14f * u, 12);
            Rect inner = new Rect(dock.x + 1f, dock.y + 1f, dock.width - 2f, dock.height - 2f);
            DSUIRoundArt.DrawRound(inner, DSUITheme.CardBg, 13f * u, 12);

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
