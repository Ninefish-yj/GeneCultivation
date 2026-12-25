
using System;
using System.Collections.Generic;
using Code.UI;
using UnityEngine;
using Code.Data;
using Code.Core;
using Code.Dimension;

namespace Code.UI
{
    public partial class DimensionRealmWindow
    {
        private Rect _uiHeaderRect;
        private Rect _uiRailRect;
        private Rect _uiPanelRect;
        private Rect _uiMainRect;
        private readonly List<Rect> _uiChromeRects = new List<Rect>(10);

        private static bool IsPortrait => Screen.height > Screen.width * 1.05f;

        private Rect CloseOrbRect()
        {
            const float s = 46f;
            return new Rect(Screen.width - s - 16f, 16f, s, s);
        }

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
            if (!_uiPanelRect.Contains(local)) return;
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

        private void DrawFlowUI()
        {
            EnsureCosmosStyles();
            float W = Screen.width;
            float H = Screen.height;
            const float margin = 14f;
            float headerH = FlowHeaderHeight(W - margin * 2f);

            _uiHeaderRect = new Rect(margin, margin, W - margin * 2f, headerH);
            _uiChromeRects.Clear();
            _uiChromeRects.Add(_uiHeaderRect);
            _uiChromeRects.Add(CloseOrbRect());

            if (IsPortrait)
            {
                _uiRailRect = new Rect(margin, _uiHeaderRect.yMax + 6f, W - margin * 2f, 58f);
                _uiPanelRect = new Rect(margin, _uiRailRect.yMax + 8f, W - margin * 2f,
                    Mathf.Max(120f, H - _uiRailRect.yMax - margin - 8f));
                _uiMainRect = new Rect(0f, 0f, 0f, 0f);
                _uiChromeRects.Add(_uiRailRect);
                _uiChromeRects.Add(_uiPanelRect);

                HandleTouchScroll();
                DrawHeader(_uiHeaderRect);
                DrawNavPortrait(_uiRailRect);
                DrawPanelContent(_uiPanelRect);
                DrawCloseOrb();
                return;
            }

            float top = _uiHeaderRect.yMax + 8f;
            float railH = Mathf.Max(160f, H - top - margin);
            _uiRailRect = new Rect(margin, top, 122f, railH);
            float panelW = Mathf.Clamp(W * 0.30f, 320f, 420f);
            _uiPanelRect = new Rect(_uiRailRect.xMax + 10f, top, panelW, railH);
            float mainX = _uiPanelRect.xMax + 12f;
            _uiMainRect = new Rect(mainX, top, Mathf.Max(120f, W - mainX - margin), railH);
            _uiChromeRects.Add(_uiRailRect);
            _uiChromeRects.Add(_uiPanelRect);
            _uiChromeRects.Add(_uiMainRect);

            HandleTouchScroll();
            DrawSpaceCanvas(_uiMainRect);
            DrawHeader(_uiHeaderRect);
            DrawNavRail(_uiRailRect);
            DrawPanelContent(_uiPanelRect);
            DrawCloseOrb();
        }

        #region 顶部徽记
        private static int HeaderTitleBase(float pHeaderWidth)
        {
            float chrome = UIScale.Px(2f) + Mathf.Max(54f, UIScale.Px(54f)) + UIScale.Px(12f);
            float textW = Mathf.Max(160f, pHeaderWidth - chrome - 80f);
            return textW >= 330f ? 34 : (textW >= 240f ? 27 : 21);
        }

        private static float FlowHeaderHeight(float pHeaderWidth)
        {
            float titleFont = Code.Core.GeneCultivationConfig.ScaleFont(HeaderTitleBase(pHeaderWidth));
            float statsLh = DSGUIStylePool.LineH(11);
            float titleBottom = -UIScale.Px(2f) + Mathf.Max(titleFont * 1.15f, UIScale.Px(34f));
            float statsY = Mathf.Max(UIScale.Px(38f), titleBottom);
            float ownerY = Mathf.Max(UIScale.Px(58f), statsY + statsLh + UIScale.Px(2f));
            return Mathf.Max(84f, ownerY + statsLh + UIScale.Px(6f));
        }

        private void DrawHeader(Rect r)
        {
            float emblemSize = Mathf.Max(54f, UIScale.Px(54f));
            Rect emblem = new Rect(r.x + UIScale.Px(2f), r.y + UIScale.Px(6f), emblemSize, emblemSize);
            if (Event.current.type == EventType.Repaint)
            {
                DrawTint(new Rect(emblem.x - 22f, emblem.y - 22f, emblemSize + 44f, emblemSize + 44f),
                    _glowTex, new Color(1f, 0.84f, 0.46f, 0.32f));
                DrawTint(emblem, _sparkTex, Cosmic.Gold);
            }

            float textX = emblem.xMax + UIScale.Px(12f);
            float textW = Mathf.Max(160f, r.width - (textX - r.x) - 80f);
            int titleSize = Code.Core.GeneCultivationConfig.ScaleFont(HeaderTitleBase(r.width));
            if (_cosArtTitleStyle.fontSize != titleSize) _cosArtTitleStyle.fontSize = titleSize;
            float titleH = Mathf.Max(UIScale.Px(44f), _cosArtTitleStyle.fontSize * 1.5f);
            Rect titleRect = new Rect(textX, r.y - UIScale.Px(2f), textW, titleH);
            GUI.color = Cosmic.Text;
            GUI.Label(titleRect, UILocalization.Get("dim_ui_title"), _cosArtTitleStyle);

            float lineH = DSGUIStylePool.LineH(11);
            float statsY = Mathf.Max(r.y + UIScale.Px(38f), titleRect.y + Mathf.Max(_cosArtTitleStyle.fontSize * 1.15f, UIScale.Px(34f)));

            float veil = DimensionRealmManager.GetVeilIntegrity();
            int spaceCount = DimensionRealmManager.GetSpaceCount();
            int unstable = DimensionRealmManager.GetUnstableSpaceCount();
            string stats = UILocalization.Get("dim_world_veil") + ": "
                + string.Format(UILocalization.Get("dim_world_veil_fmt"), veil)
                + "    " + string.Format(UILocalization.Get("dim_world_space_count_fmt"), spaceCount)
                + "    " + string.Format(UILocalization.Get("dim_world_unstable_count_fmt"), unstable);
            GUI.color = Cosmic.Body;
            GUI.Label(new Rect(textX + UIScale.Px(2f), statsY, textW, lineH), stats,
                DSGUIStylePool.Label(11, FontStyle.Normal, false, TextAnchor.MiddleLeft));

            float ownerY = Mathf.Max(r.y + UIScale.Px(58f), statsY + lineH + UIScale.Px(2f));
            GUI.color = Cosmic.Muted;
            GUI.Label(new Rect(textX + UIScale.Px(2f), ownerY, textW, lineH),
                UILocalization.Get("dim_world_owner"),
                DSGUIStylePool.Label(11, FontStyle.Normal, false, TextAnchor.MiddleLeft));
            GUI.color = Color.white;

            if (Event.current.type == EventType.Repaint)
                DrawGoldFadeLine(new Rect(r.x, r.yMax - 1f, r.width * 0.62f, 1f));
        }
        #endregion

        #region 左侧菱形导航
        private void DrawNavRail(Rect r)
        {
            float itemH = UIScale.FitRow(15, 62f, 12f);
            float y = r.y + UIScale.Px(10f);
            for (int i = 0; i < 3; i++)
            {
                Rect item = new Rect(r.x + 4f, y, r.width - 8f, itemH);
                if (DrawNavItem(item, NavLabel(i), (int)_page == i, NavEnabled(i)))
                {
                    _page = (RealmPage)i;
                    _panelScroll = Vector2.zero;
                }
                y += itemH + 8f;
            }
        }

        private void DrawNavPortrait(Rect r)
        {
            float cellW = r.width / 3f;
            for (int i = 0; i < 3; i++)
            {
                Rect cell = new Rect(r.x + i * cellW, r.y, cellW - 4f, r.height);
                if (DrawNavCell(cell, NavLabel(i), (int)_page == i, NavEnabled(i)))
                {
                    _page = (RealmPage)i;
                    _panelScroll = Vector2.zero;
                }
            }
        }

        /// <summary>详情 / 操作页必须有选中空间；无选中时导航项禁用。</summary>
        private bool NavEnabled(int pIndex)
        {
            if (pIndex == 0) return true;
            return CurrentSpace() != null;
        }

        private bool DrawNavItem(Rect r, string label, bool active, bool enabled)
        {
            bool hover = r.Contains(Event.current.mousePosition);
            Rect dia = new Rect(r.x + 10f, r.y + (r.height - 34f) * 0.5f, 34f, 34f);
            if (active && Event.current.type == EventType.Repaint)
                DrawTint(new Rect(dia.x - 12f, dia.y - 12f, dia.width + 24f, dia.height + 24f),
                    _glowTex, new Color(1f, 0.86f, 0.50f, 0.30f));
            DrawTint(dia, _diamondTex, active ? Cosmic.Gold : (hover ? Cosmic.Body : Cosmic.GoldDim));
            if (active)
                DrawTint(new Rect(dia.x + 10f, dia.y + 10f, 14f, 14f), _diamondTex, new Color(0.03f, 0.02f, 0.06f, 0.95f));

            GUI.color = !enabled ? Cosmic.Muted : (active ? Cosmic.Gold : (hover ? Cosmic.Text : Cosmic.Muted));
            GUI.Label(new Rect(dia.xMax + 8f, r.y, r.width - dia.width - 22f, r.height), label, _cosNavStyle);
            GUI.color = Color.white;

            if (active) DrawTint(new Rect(r.x, r.yMax - 1f, r.width, 2f), _cosWhiteTex, Cosmic.Gold);
            if (!enabled) return false;
            return GUI.Button(r, GUIContent.none, GUIStyle.none);
        }

        private bool DrawNavCell(Rect r, string label, bool active, bool enabled)
        {
            bool hover = r.Contains(Event.current.mousePosition);
            Rect dia = new Rect(r.center.x - 15f, r.y + 4f, 30f, 30f);
            if (active && Event.current.type == EventType.Repaint)
                DrawTint(new Rect(dia.x - 10f, dia.y - 10f, dia.width + 20f, dia.height + 20f),
                    _glowTex, new Color(1f, 0.86f, 0.50f, 0.30f));
            DrawTint(dia, _diamondTex, active ? Cosmic.Gold : (hover ? Cosmic.Body : Cosmic.GoldDim));
            if (active)
                DrawTint(new Rect(dia.x + 9f, dia.y + 9f, 12f, 12f), _diamondTex, new Color(0.03f, 0.02f, 0.06f, 0.95f));

            GUI.color = !enabled ? Cosmic.Muted : (active ? Cosmic.Gold : Cosmic.Text);
            GUI.Label(new Rect(r.x, r.y + UIScale.Px(34f), r.width, DSGUIStylePool.LineH(12)), label,
                DSGUIStylePool.Label(12, active ? FontStyle.Bold : FontStyle.Normal, false, TextAnchor.MiddleCenter));
            GUI.color = Color.white;

            if (active) DrawTint(new Rect(r.x + 8f, r.yMax - 2f, r.width - 16f, 2f), _cosWhiteTex, Cosmic.Gold);
            if (!enabled) return false;
            return GUI.Button(r, GUIContent.none, GUIStyle.none);
        }
        #endregion

        #region 圆形功能键 / 反馈
        private bool DrawOrbButton(Rect r, string label, Color accent, int pFont = 11)
        {
            bool hover = r.Contains(Event.current.mousePosition);
            if (Event.current.type == EventType.Repaint)
                DrawTint(new Rect(r.x - 8f, r.y - 8f, r.width + 16f, r.height + 16f),
                    _glowTex, Alpha(accent, hover ? 0.40f : 0.18f));
            DrawTint(r, _discTex, new Color(0.085f, 0.065f, 0.140f, 0.96f));
            DrawTint(r, _ringTex, Alpha(accent, hover ? 0.95f : 0.65f));

            GUI.color = hover ? accent : Cosmic.Text;
            GUI.Label(new Rect(r.x + 3f, r.y + 3f, r.width - 6f, r.height - 6f), label,
                DSGUIStylePool.Label(pFont, FontStyle.Bold, true, TextAnchor.MiddleCenter));
            GUI.color = Color.white;
            return GUI.Button(r, GUIContent.none, GUIStyle.none);
        }

        private void DrawCloseOrb()
        {
            if (DrawOrbButton(CloseOrbRect(), "×", Cosmic.Danger, 20))
            {
                Hide();
                Event.current.Use();
            }
        }

        private static void Notify(string pText)
        {
            try { Code.Core.DSNotificationManager.NotifyInfo(pText); }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("DimensionRealmWindow", __safeEx); }
        }

        private static string _fbKey = "";
        private static float _fbTime = -99f;
        private static void Pulse(string pKey) { _fbKey = pKey; _fbTime = Time.time; }
        private static bool Fresh(string pKey) { return _fbKey == pKey && Time.time - _fbTime < 1.2f; }
        #endregion
    }
}
