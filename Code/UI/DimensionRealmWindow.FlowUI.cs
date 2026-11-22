// ============================================================
// 文件: DimensionRealmWindow.FlowUI.cs
// 职责: 维度窗「星海星盘」版式——顶部徽记、左侧菱形导航、信息卡与圆形功能键
// 说明: 面板内容见 Panels.cs，星盘与单位见 Canvas.cs
// ============================================================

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
        private int _navIndex;   // 0 概览 / 1 成员 / 2 功能

        private Rect _uiHeaderRect;
        private Rect _uiRailRect;
        private Rect _uiPanelRect;
        private Rect _uiMainRect;
        private Rect _uiInfoRect;
        private readonly List<Rect> _uiChromeRects = new List<Rect>(10);

        /// <summary>竖屏（高显著大于宽）：手机竖持/窄屏窗口</summary>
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
                case 0: return UILocalization.Get("dim_ui_overview");
                case 1: return UILocalization.Get("dim_ui_members");
                default: return UILocalization.Get("dim_ui_functions");
            }
        }

        /// <summary>手机触控滚动：单指在面板内拖动时直接改滚动位置（IMGUI ScrollView 触屏拖动不可靠）</summary>
        private void HandleTouchScroll()
        {
            if (Input.touchCount != 1) return;
            Touch t = Input.GetTouch(0);
            if (t.phase != TouchPhase.Moved && t.phase != TouchPhase.Stationary) return;
            Vector2 local = new Vector2(t.position.x, Screen.height - t.position.y);   // GUI 屏幕坐标（y 向下）
            if (!_uiPanelRect.Contains(local)) return;
            if (Event.current.type == EventType.MouseDrag) Event.current.Use();
            if (Event.current.type != EventType.Repaint) return;
            // 触屏 deltaPosition.y 向上为正，与 GUI 滚动坐标相反：上滑 = 增大滚动量
            _leftScrollPosition.y = Mathf.Max(0f, _leftScrollPosition.y + t.deltaPosition.y);
        }

        /// <summary>指针是否落在窗口外框/面板上（星图拖拽/缩放的排除区）</summary>
        private bool IsPointerOverChrome(Vector2 p)
        {
            for (int i = 0; i < _uiChromeRects.Count; i++)
                if (_uiChromeRects[i].Contains(p)) return true;
            return false;
        }

        /// <summary>星海版式主入口：横屏 = 左导航 + 面板 + 星盘；竖屏 = 顶栏 + 横导航 + 整列面板</summary>
        private void DrawFlowUI()
        {
            EnsureCosmosStyles();
            if (_selectedActor != null && !IsActorUsable(_selectedActor))
            {
                _selectedActor = null;
                _selectedInhabitantId = -1;
            }
            float W = Screen.width;
            float H = Screen.height;
            const float margin = 14f;
            const float headerH = 84f;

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
                _uiInfoRect = new Rect(0f, 0f, 0f, 0f);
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
            float panelW = Mathf.Clamp(W * 0.26f, 300f, 380f);
            _uiPanelRect = new Rect(_uiRailRect.xMax + 10f, top, panelW, railH);
            float mainX = _uiPanelRect.xMax + 12f;
            _uiMainRect = new Rect(mainX, top, Mathf.Max(120f, W - mainX - margin), railH);
            _uiChromeRects.Add(_uiRailRect);
            _uiChromeRects.Add(_uiPanelRect);

            // 右下圆形功能键：空间够宽横排，窄屏竖排，避免压住左下信息卡
            bool vstack = _uiMainRect.width < 620f;
            const float btn = 58f;
            const float gap = 10f;
            Rect[] orbs = new Rect[3];
            if (vstack)
            {
                float x = _uiMainRect.xMax - btn - 14f;
                float y0 = _uiMainRect.yMax - btn - 14f;
                for (int i = 0; i < 3; i++) orbs[i] = new Rect(x, y0 - i * (btn + gap), btn, btn);
            }
            else
            {
                float y = _uiMainRect.yMax - btn - 14f;
                float x0 = _uiMainRect.xMax - btn - 14f;
                for (int i = 0; i < 3; i++) orbs[i] = new Rect(x0 - i * (btn + gap), y, btn, btn);
            }
            float cardRight = (vstack ? orbs[0].x : orbs[2].x) - 14f;
            float cardW = Mathf.Clamp(cardRight - (_uiMainRect.x + 16f), 180f, 340f);
            _uiInfoRect = cardRight - (_uiMainRect.x + 16f) < 160f
                ? new Rect(0f, 0f, 0f, 0f)   // 极窄横屏：让位给功能键，不显示信息卡
                : new Rect(_uiMainRect.x + 16f, _uiMainRect.yMax - 132f - 16f, cardW, 132f);
            _uiChromeRects.Add(_uiInfoRect);
            for (int i = 0; i < 3; i++) _uiChromeRects.Add(orbs[i]);

            HandleTouchScroll();
            DrawSpaceCanvas(_uiMainRect);
            DrawHeader(_uiHeaderRect);
            DrawNavRail(_uiRailRect);
            DrawPanelContent(_uiPanelRect);
            DrawInfoCard(_uiInfoRect);
            DrawActionOrbs(orbs);
            DrawCloseOrb();
        }

        #region 顶部徽记
        private void DrawHeader(Rect r)
        {
            const float emblemSize = 54f;
            Rect emblem = new Rect(r.x + 2f, r.y + 6f, emblemSize, emblemSize);
            if (Event.current.type == EventType.Repaint)
            {
                DrawTint(new Rect(emblem.x - 22f, emblem.y - 22f, emblemSize + 44f, emblemSize + 44f),
                    _glowTex, new Color(1f, 0.84f, 0.46f, 0.32f));
                DrawTint(emblem, _sparkTex, Cosmic.Gold);
            }

            float textX = emblem.xMax + 12f;
            float textW = Mathf.Max(160f, r.width - (textX - r.x) - 80f);
            // 窄屏（手机竖持）自动缩小书法标题，避免长语言标题被裁切
            int titleSize = textW >= 330f ? 34 : (textW >= 240f ? 27 : 21);
            if (_cosArtTitleStyle.fontSize != titleSize) _cosArtTitleStyle.fontSize = titleSize;
            GUI.color = Cosmic.Text;
            GUI.Label(new Rect(textX, r.y - UIScale.Px(2f), textW, Mathf.Max(UIScale.Px(44f), _cosArtTitleStyle.fontSize * 1.5f)), UILocalization.Get("dim_ui_title"), _cosArtTitleStyle);

            GUI.color = Cosmic.Body;
            string stats = string.Format(UILocalization.Get("dim_window_level"), DimensionRealmManager.GetRealmLevel())
                + "    " + string.Format(UILocalization.Get("dim_window_energy"), DimensionRealmManager.GetRealmEnergy());
            GUI.Label(new Rect(textX + UIScale.Px(2f), r.y + UIScale.Px(38f), textW, DSGUIStylePool.LineH(11)), stats,
                DSGUIStylePool.Label(11, FontStyle.Normal, false, TextAnchor.MiddleLeft));

            string ownerName = DimensionRealmManager.GetOwnerName();
            if (string.IsNullOrEmpty(ownerName)) ownerName = UILocalization.Get("dim_window_owner_none");
            GUI.color = Cosmic.Muted;
            GUI.Label(new Rect(textX + UIScale.Px(2f), r.y + UIScale.Px(58f), textW, DSGUIStylePool.LineH(11)),
                string.Format(UILocalization.Get("dim_window_owner"), ownerName),
                DSGUIStylePool.Label(11, FontStyle.Normal, false, TextAnchor.MiddleLeft));
            GUI.color = Color.white;

            if (Event.current.type == EventType.Repaint)
                DrawGoldFadeLine(new Rect(r.x, r.yMax - 1f, r.width * 0.62f, 1f));
        }
        #endregion

        #region 左侧菱形导航
        private void DrawNavRail(Rect r)
        {
            const float itemH = 62f;
            float y = r.y + 10f;
            for (int i = 0; i < 3; i++)
            {
                Rect item = new Rect(r.x + 4f, y, r.width - 8f, itemH);
                if (DrawNavItem(item, NavLabel(i), _navIndex == i))
                {
                    _navIndex = i;
                    _leftScrollPosition = Vector2.zero;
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
                if (DrawNavCell(cell, NavLabel(i), _navIndex == i))
                {
                    _navIndex = i;
                    _leftScrollPosition = Vector2.zero;
                }
            }
        }

        private bool DrawNavItem(Rect r, string label, bool active)
        {
            bool hover = r.Contains(Event.current.mousePosition);
            Rect dia = new Rect(r.x + 10f, r.y + (r.height - 34f) * 0.5f, 34f, 34f);
            if (active && Event.current.type == EventType.Repaint)
                DrawTint(new Rect(dia.x - 12f, dia.y - 12f, dia.width + 24f, dia.height + 24f),
                    _glowTex, new Color(1f, 0.86f, 0.50f, 0.30f));
            DrawTint(dia, _diamondTex, active ? Cosmic.Gold : (hover ? Cosmic.Body : Cosmic.GoldDim));
            if (active)
                DrawTint(new Rect(dia.x + 10f, dia.y + 10f, 14f, 14f), _diamondTex, new Color(0.03f, 0.02f, 0.06f, 0.95f));

            GUI.color = active ? Cosmic.Gold : (hover ? Cosmic.Text : Cosmic.Muted);
            GUI.Label(new Rect(dia.xMax + 8f, r.y, r.width - dia.width - 22f, r.height), label, _cosNavStyle);
            GUI.color = Color.white;

            if (active) DrawTint(new Rect(r.x, r.yMax - 1f, r.width, 2f), _cosWhiteTex, Cosmic.Gold);
            return GUI.Button(r, GUIContent.none, GUIStyle.none);
        }

        private bool DrawNavCell(Rect r, string label, bool active)
        {
            bool hover = r.Contains(Event.current.mousePosition);
            Rect dia = new Rect(r.center.x - 15f, r.y + 4f, 30f, 30f);
            if (active && Event.current.type == EventType.Repaint)
                DrawTint(new Rect(dia.x - 10f, dia.y - 10f, dia.width + 20f, dia.height + 20f),
                    _glowTex, new Color(1f, 0.86f, 0.50f, 0.30f));
            DrawTint(dia, _diamondTex, active ? Cosmic.Gold : (hover ? Cosmic.Body : Cosmic.GoldDim));
            if (active)
                DrawTint(new Rect(dia.x + 9f, dia.y + 9f, 12f, 12f), _diamondTex, new Color(0.03f, 0.02f, 0.06f, 0.95f));

            GUI.color = active ? Cosmic.Gold : (hover ? Cosmic.Text : Cosmic.Muted);
            GUI.Label(new Rect(r.x, r.y + UIScale.Px(34f), r.width, DSGUIStylePool.LineH(12)), label,
                DSGUIStylePool.Label(12, active ? FontStyle.Bold : FontStyle.Normal, false, TextAnchor.MiddleCenter));
            GUI.color = Color.white;

            if (active) DrawTint(new Rect(r.x + 8f, r.yMax - 2f, r.width - 16f, 2f), _cosWhiteTex, Cosmic.Gold);
            return GUI.Button(r, GUIContent.none, GUIStyle.none);
        }
        #endregion

        #region 信息卡与圆形功能键
        private void DrawInfoCard(Rect r)
        {
            if (r.width <= 1f) return;
            DrawGlassPanel(r);

            bool hasSelection = _selectedActor != null;
            string title;
            string body;
            if (hasSelection)
            {
                title = _selectedActor.getName();
                int tier = CultivationData.GetRealmTier(_selectedActor);
                string state = DimensionRealmManager.IsInDimension(_selectedActor)
                    ? UILocalization.Get("dim_window_status_in_space")
                    : UILocalization.Get("dim_window_status_in_world");
                body = string.Format(UILocalization.Get("dim_window_inhabitant_info"), tier,
                           CultivationData.GetEnergy(_selectedActor)) + "\n" + state;
            }
            else
            {
                title = UILocalization.Get("dim_ui_title");
                body = UILocalization.Get("dim_window_no_selection");
            }

            GUI.color = Cosmic.Gold;
            GUI.Label(new Rect(r.x + UIScale.Px(16f), r.y + UIScale.Px(9f), r.width - UIScale.Px(58f), Mathf.Max(UIScale.Px(26f), _cosCardTitleStyle.fontSize * 1.5f)), title, _cosCardTitleStyle);
            GUI.color = Cosmic.Body;
            float bodyTop = UIScale.Px(38f);
            float bodyH = Mathf.Max(0f, Mathf.Min(DSUIText.Height(body, _cosSmallStyle, r.width - UIScale.Px(32f)), r.height - bodyTop - UIScale.Px(36f)));
            GUI.Label(new Rect(r.x + UIScale.Px(16f), r.y + bodyTop, r.width - UIScale.Px(32f), bodyH), body, _cosSmallStyle);
            GUI.color = Color.white;
            DrawTint(new Rect(r.x, r.y + 10f, 2f, r.height - 20f), _cosWhiteTex, Cosmic.GoldDim);

            // 保留旧版底栏的播报：面板铺满屏幕时仍能看到最近一条
            try
            {
                var recent = Code.Core.DSNotificationManager.GetRecent(1, 30f);
                if (recent != null && recent.Count > 0)
                {
                    GUI.color = new Color(0.95f, 0.90f, 0.60f);
                    GUI.Label(new Rect(r.x + UIScale.Px(16f), r.y + r.height - UIScale.Px(26f), r.width - UIScale.Px(32f), DSGUIStylePool.LineH(11)), recent[0],
                        DSGUIStylePool.Label(11, FontStyle.Normal, false, TextAnchor.MiddleLeft));
                    GUI.color = Color.white;
                }
            }
            catch (Exception) { }

            if (hasSelection)
            {
                Rect xr = new Rect(r.xMax - 40f, r.y + 6f, 30f, 30f);
                if (DrawOrbButton(xr, "×", Cosmic.Danger, 16))
                {
                    _selectedActor = null;
                    _selectedInhabitantId = -1;
                    Event.current.Use();
                }
            }
        }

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

        private void DrawActionOrbs(Rect[] orbs)
        {
            if (DrawOrbButton(orbs[0], UILocalization.Get("dim_window_upgrade"), Cosmic.Gold))
                RunQuickAction(0);
            if (DrawOrbButton(orbs[1], UILocalization.Get("dim_window_charge"), Cosmic.Gold))
                RunQuickAction(1);
            if (DrawOrbButton(orbs[2], UILocalization.Get("dim_window_bonus_tune"), Cosmic.Gold))
                RunQuickAction(2);
        }

        private void RunQuickAction(int pKind)
        {
            try
            {
                if (pKind == 0)
                {
                    if (_selectedActor == null) { Notify(UILocalization.Get("dim_window_need_select")); return; }
                    DimensionRealmManager.UpgradeRealm(_selectedActor);
                }
                else if (pKind == 1)
                {
                    if (_selectedActor == null) { Notify(UILocalization.Get("dim_window_need_select")); return; }
                    DimensionRealmManager.ChargeEnergy(_selectedActor);
                }
                else
                {
                    DimensionRealmManager.CycleCultivationBonus();
                }

                string name = pKind == 0 ? UILocalization.Get("dim_window_upgrade")
                    : pKind == 1 ? UILocalization.Get("dim_window_charge")
                    : UILocalization.Get("dim_window_bonus_tune");
                Notify(UILocalization.Get("dim_window_action_done") + "「" + name + "」");
            }
            catch (Exception e)
            {
                Code.Core.DSDebug.Warning("[维度空间] 快捷操作异常: " + e.Message);
            }
        }

        private static void Notify(string pText)
        {
            try { Code.Core.DSNotificationManager.NotifyInfo(pText); }
            catch (Exception) { }
        }
        #endregion

        #region 按钮反馈与工具
        private static string _fbKey = "";
        private static float _fbTime = -99f;
        private static void Pulse(string pKey) { _fbKey = pKey; _fbTime = Time.time; }
        private static bool Fresh(string pKey) { return _fbKey == pKey && Time.time - _fbTime < 1.2f; }
        private static string Mark(string pKey, string pText) { return Fresh(pKey) ? "✓ " + pText : pText; }

        /// <summary>Actor 是否仍可用（世界切换后 Unity 对象可能已销毁，getName 会 NRE）</summary>
        private static bool IsActorUsable(Actor pActor)
        {
            try
            {
                if (pActor == null) return false;
                if (Code.Data.ActorDataAccessor.GetData(pActor) == null) return false;
                return pActor.isAlive();
            }
            catch (Exception) { return false; }
        }
        #endregion
    }
}
