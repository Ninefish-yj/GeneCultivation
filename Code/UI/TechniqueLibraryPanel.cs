using System;
using System.Collections.Generic;
using Code.Core;
using Code.Realm.AbilityCodex;
using UnityEngine;

namespace Code.UI
{
    /// <summary>
    /// 技巧库：选中单位时按 R 打开，列出该单位当前持有的火律下一整表技巧，
    /// 点一条高亮它，再按 1~9 把它绑到对应槽位（绑完自动关闭）。
    /// 常规技巧与领域技都可绑到技能栏（战斗释放）；领域技也可在库里高亮后按 F / 回车直接施放
    /// （领域技为战斗释放招式，玩家主动施放，AI 侧由 TechniqueDomainCast 择机施放；不再自动常驻开域）。这样 136 超能领域与名册技巧都能在战斗中用到。
    /// </summary>
    public sealed class TechniqueLibraryPanel : MonoBehaviour
    {
        private static TechniqueLibraryPanel _instance;

        private TechniqueBar _bar;
        private Actor _unit;
        private List<TechniqueDef> _known = new List<TechniqueDef>();
        private bool _open;
        private int _cursor;
        /// <summary>列表首行下标（主超能技能库可达 450 条，面板只绘制一屏 VisibleRows 行，滚轮/光标自动翻页）。</summary>
        private int _scroll;
        private const int VisibleRows = 12;

        internal static bool IsOpen { get { return _instance != null && _instance._open; } }

        internal static void Toggle(TechniqueBar pBar, Actor pUnit, List<TechniqueDef> pKnown)
        {
            if (_instance == null)
            {
                var go = new GameObject("[GeneCultivation] TechniqueLibrary");
                UnityEngine.Object.DontDestroyOnLoad(go);
                _instance = go.AddComponent<TechniqueLibraryPanel>();
            }
            _instance.Bind(pBar, pUnit, pKnown);
            _instance._open = !_instance._open;
            if (_instance._open) { _instance._cursor = 0; _instance._scroll = 0; }
        }

        internal static void Close()
        {
            if (_instance != null) _instance._open = false;
        }

        private void Bind(TechniqueBar pBar, Actor pUnit, List<TechniqueDef> pKnown)
        {
            _bar = pBar;
            _unit = pUnit;
            _known.Clear();
            if (pKnown != null) _known.AddRange(pKnown);
        }

        /// <summary>打开时接管按键：1~9 绑定、R/ESC 关闭、上下移动高亮。返回 true 表示已吃掉按键。</summary>
        internal static bool HandleKeys(Actor pUnit, List<TechniqueDef> pKnown)
        {
            if (_instance == null || !_instance._open) return false;
            _instance._unit = pUnit;
            if (pKnown != null) _instance._known = pKnown;
            return _instance.HandleKeysImpl();
        }

        private bool HandleKeysImpl()
        {
            if (!_open) return false;
            if (Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.Escape))
            {
                _open = false;
                return true;
            }
            if (_known.Count == 0) return false;

            if (Input.GetKeyDown(KeyCode.UpArrow)) { _cursor = (_cursor + _known.Count - 1) % _known.Count; ClampScroll(); return true; }
            if (Input.GetKeyDown(KeyCode.DownArrow)) { _cursor = (_cursor + 1) % _known.Count; ClampScroll(); return true; }

            // 领域技（真域技行 / 合成领域 dm_sprite_XXX）在库里按 F / 回车施放：走 TechniqueCaster 正式路径（校验境界/前置途径/冷却/代价）。
            if ((Input.GetKeyDown(KeyCode.F) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
                && _cursor >= 0 && _cursor < _known.Count)
            {
                TechniqueDef sel = _known[_cursor];
                if (TechniqueDb.IsDomain(sel))
                {
                    CastDomain(sel);
                    return true;
                }
            }

            for (int i = 0; i < TechniqueBarLayout.Slots; i++)
            {
                bool hit = i == 9
                    ? (Input.GetKeyDown(KeyCode.Alpha0) || Input.GetKeyDown(KeyCode.Keypad0))
                    : (Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1 + i)) || Input.GetKeyDown((KeyCode)((int)KeyCode.Keypad1 + i)));
                if (!hit) continue;
                BindCursorTo(i);
                return true;
            }
            return false;
        }

        private TechniqueLibraryLayout CurrentLayout()
        {
            return TechniqueLibraryLayoutCore.Compute(Screen.width, Screen.height, TechniqueBarLayout.Scale,
                _known.Count, _cursor, _scroll);
        }

        private int MaxScroll()
        {
            return Mathf.Max(0, _known.Count - CurrentLayout().VisibleRows);
        }

        /// <summary>保证光标所在行落在当前可视窗口内（可见行数随屏幕高度动态计算）。</summary>
        private void ClampScroll()
        {
            _scroll = CurrentLayout().FirstRow;
        }

        private static Rect R(UiBox pBox)
        {
            return new Rect(pBox.X, pBox.Y, pBox.W, pBox.H);
        }

        /// <summary>手动开域（六阶域技不占技巧栏，手动入口补在库里）：成败都弹一条提示，不静默。</summary>
        private void CastDomain(TechniqueDef pDef)
        {
            string reason = null;
            bool ok = false;
            if (_unit != null && _unit.isAlive() && pDef != null)
                ok = TechniqueCaster.Cast(_unit, pDef, null, out reason);
            else
                reason = UILocalization.Tr("单位无效", "Invalid unit");
            try
            {
                DSNotificationManager.NotifyInfo(ok
                    ? UILocalization.Tr("开域　" + DisplayName(pDef) + " 已展开", "Domain  " + DisplayName(pDef) + " opened")
                    : UILocalization.Tr("开域　" + (reason ?? "施放失败"), "Domain  " + (reason ?? "cast failed")));
            }
            catch (Exception ex) { Code.Core.Safe.Report("TechniqueLibraryPane", ex); }
        }

        private void BindCursorTo(int pSlot)
        {
            if (_bar == null || _known.Count == 0) return;
            if (_cursor < 0 || _cursor >= _known.Count) return;
            TechniqueDef def = _known[_cursor];
            _bar.BindSlot(pSlot, def.Id);
            try { DSNotificationManager.NotifyInfo(UILocalization.Tr("技巧　" + DisplayName(def) + " 已绑到槽 " + (pSlot + 1), "Technique  " + DisplayName(def) + " bound to slot " + (pSlot + 1))); }
            catch (Exception ex) { Code.Core.Safe.Report("TechniqueLibraryPane", ex); }
            _open = false;
        }

        private void OnGUI()
        {
            if (!_open) return;
            try { Draw(); }
            catch (Exception ex) { Code.Core.Safe.Report("TechniqueLibraryPane", ex); }
        }

        private static int FontPx(int pBase, float pScale)
        {
            return Code.Core.GeneCultivationConfig.ScaleFont(Mathf.Max(1, Mathf.RoundToInt(pBase * pScale)));
        }

        private void Draw()
        {
            TechniqueLibraryLayout L = CurrentLayout();
            _scroll = L.FirstRow;
            float s = L.Scale;
            Rect box = R(L.Window);
            InputBlocker.ReportWindowRect(box);
            if (Event.current.type == EventType.ScrollWheel && box.Contains(Event.current.mousePosition))
            {
                _scroll += Event.current.delta.y > 0f ? 1 : -1;
                int maxScroll = Mathf.Max(0, _known.Count - L.VisibleRows);
                if (_scroll < 0) _scroll = 0;
                if (_scroll > maxScroll) _scroll = maxScroll;
                Event.current.Use();
            }

            DSUIRoundArt.DrawShadow(new Rect(box.x, box.y + 5f * s, box.width, box.height), new Color(0f, 0f, 0f, 0.5f), 12f * s);
            DSUIRoundArt.DrawRound(box, new Color(0.08f, 0.09f, 0.12f, 0.97f), 10f * s);
            DSUIRoundArt.DrawRound(Inner(box, 1f * s), new Color(0.34f, 0.30f, 0.24f, 0.6f), 9f * s);

            GUI.Label(R(L.Title), TitleText(L), TitleStyle(s));
            GUI.Label(R(L.Subtitle),
                UILocalization.IsEnglishUI
                    ? (L.Compact ? "Select then 1~9 / slot to bind; F for domains; R/Esc close"
                                 : "Select a row then 1~9 / a slot below to bind; F opens domains; R/Esc or × closes")
                    : (L.Compact ? "点选按 1~9 / 槽位绑定；域技按 F；R/Esc 关闭"
                                 : "点选一条按 1~9 / 下方槽位绑定；域技按 F 开域；R/Esc 或点 × 关闭"), SubStyle(s));

            // 关闭按钮：触屏没有 Esc，必须有个能点掉的；矩形由响应式布局算好，始终在窗口内。
            Rect closeR = R(L.Close);
            bool closeHover = closeR.Contains(Event.current.mousePosition);
            DSUIRoundArt.DrawRound(closeR, closeHover ? DSUITheme.HoverBg : DSUITheme.InputBg, 6f * s);
            GUI.Label(closeR, "×", CloseStyle(s));
            if (GUI.Button(closeR, GUIContent.none, GUIStyle.none))
            {
                _open = false;
                Event.current.Use();
                return;
            }

            int firstRow = L.FirstRow;
            int lastRow = Mathf.Min(_known.Count, firstRow + L.VisibleRows);
            for (int i = firstRow; i < lastRow; i++)
            {
                Rect row = R(L.RowBox(i - firstRow));
                DrawRow(i, row, s, L);
            }

            if (_known.Count == 0)
            {
                Rect empty = new Rect(L.ListArea.X + 6f * s, L.ListArea.Y + 8f * s,
                    Mathf.Max(10f, L.ListArea.W - 12f * s), Mathf.Max(16f * s, L.RowHeight - 10f * s));
                GUI.Label(empty, UILocalization.Tr("该单位当前没有可列出的技巧", "No techniques available for this unit"), SubStyle(s));
            }

            // 底部九个槽位按钮：矩形随可用宽度等分，始终落在窗口内（窄屏自动变窄）。
            for (int i = 0; i < TechniqueBarLayout.Slots; i++)
            {
                Rect cell = R(L.Slots[i]);
                bool hover = cell.Contains(Event.current.mousePosition);
                DSUIRoundArt.DrawRound(cell, hover ? DSUITheme.HoverBg : DSUITheme.InputBg, 6f * s);
                GUI.Label(cell, (i + 1).ToString(), SlotBtnStyle(s));
                if (GUI.Button(cell, GUIContent.none, GUIStyle.none))
                {
                    BindCursorTo(i);
                    Event.current.Use();
                    return;
                }
            }
        }

        private static GUIStyle CloseStyle(float pScale)
        {
            var style = new GUIStyle(DSGUIStylePool.Label(Mathf.RoundToInt(18f * pScale), FontStyle.Bold));
            style.alignment = TextAnchor.MiddleCenter;
            style.normal.textColor = DSUITheme.BodyText;
            return style;
        }

        private static GUIStyle SlotBtnStyle(float pScale)
        {
            var style = new GUIStyle(DSGUIStylePool.Label(Mathf.RoundToInt(13f * pScale), FontStyle.Bold));
            style.alignment = TextAnchor.MiddleCenter;
            style.normal.textColor = DSUITheme.BodyText;
            return style;
        }

        private string TitleText(TechniqueLibraryLayout pLayout)
        {
            if (_unit == null) return UILocalization.Tr("技巧", "Techniques");
            string entry = AbilityCodexIdentity.GetId(_unit);
            if (string.IsNullOrEmpty(entry)) return UILocalization.Tr("技巧", "Techniques");
            int visible = pLayout != null ? pLayout.VisibleRows : VisibleRows;
            if (_known.Count <= visible) return UILocalization.Tr("技巧 · " + _known.Count + " 条", "Techniques · " + _known.Count);
            int first = pLayout != null ? pLayout.FirstRow : Mathf.Clamp(_scroll, 0, MaxScroll());
            int last = Mathf.Min(_known.Count, first + visible);
            return UILocalization.Tr("技巧 · " + _known.Count + " 条（" + (first + 1) + "-" + last + "）", "Techniques · " + _known.Count + " (" + (first + 1) + "-" + last + ")");
        }

        private void DrawRow(int pIndex, Rect pRect, float pScale, TechniqueLibraryLayout pLayout)
        {
            TechniqueDef def = _known[pIndex];
            bool cur = pIndex == _cursor;
            bool hover = pRect.Contains(Event.current.mousePosition);
            bool usable = TechniqueDb.CanUse(_unit, def);

            Color bg = cur ? DSUITheme.CardBgActive : hover ? DSUITheme.HoverBg : DSUITheme.InputBg;
            DSUIRoundArt.DrawRound(pRect, bg, 7f * pScale);

            Color tint = usable
                ? new Color32((byte)(def.Rgb >> 16), (byte)(def.Rgb >> 8), (byte)def.Rgb, 255)
                : new Color(0.42f, 0.41f, 0.40f, 1f);
            GUI.Label(new Rect(pRect.x + pLayout.IndexX, pRect.y + 2f * pScale, pLayout.IndexW, pRect.height - 4f * pScale),
                (pIndex + 1).ToString(), IndexStyle(pScale, tint));

            if (pLayout.NameW > 0f)
                GUI.Label(new Rect(pRect.x + pLayout.NameX, pRect.y + 1f * pScale, pLayout.NameW, pRect.height - 2f * pScale),
                    DisplayName(def), NameStyle(pScale, usable));
            if (pLayout.ShowEn && pLayout.EnW > 20f && !UILocalization.IsEnglishUI)
                GUI.Label(new Rect(pRect.x + pLayout.EnX, pRect.y + 1f * pScale, pLayout.EnW, pRect.height - 2f * pScale),
                    def.NameEn, SubStyle(pScale));
            if (pLayout.ShowTail && pLayout.TailW > 20f)
            {
                string tail = UILocalization.IsEnglishUI
                    ? (TechniqueDb.IsDomain(def) ? "Domain  " : "") + def.Kind + "  T" + def.RequireRealmTier + "  CD " + Mathf.RoundToInt(def.Cooldown) + "s"
                    : (TechniqueDb.IsDomain(def) ? "域技　" : "") + def.Kind + "　" + def.RequireRealmTier + "阶　冷 " + Mathf.RoundToInt(def.Cooldown) + "s";
                GUI.Label(new Rect(pRect.x + pLayout.TailX, pRect.y + 1f * pScale, pLayout.TailW, pRect.height - 2f * pScale),
                    tail, SubRightStyle(pScale));
            }

            if (GUI.Button(pRect, GUIContent.none, GUIStyle.none))
            {
                _cursor = pIndex;
                Event.current.Use();
            }
        }

        private static string DisplayName(TechniqueDef pDef)
        {
            if (pDef == null) return string.Empty;
            if (UILocalization.IsEnglishUI && !string.IsNullOrEmpty(pDef.NameEn)) return pDef.NameEn;
            return pDef.NameZh ?? string.Empty;
        }

        private static Rect Inner(Rect pRect, float pInset)
        {
            return new Rect(pRect.x + pInset, pRect.y + pInset,
                Mathf.Max(1f, pRect.width - pInset * 2f), Mathf.Max(1f, pRect.height - pInset * 2f));
        }

        private static GUIStyle TitleStyle(float pScale)
        {
            var style = new GUIStyle(DSGUIStylePool.Label(Mathf.RoundToInt(16f * pScale), FontStyle.Bold));
            style.normal.textColor = DSUITheme.TitleText;
            return style;
        }

        private static GUIStyle SubStyle(float pScale)
        {
            var style = new GUIStyle(DSGUIStylePool.Label(Mathf.RoundToInt(11f * pScale)));
            style.normal.textColor = DSUITheme.DimText;
            return style;
        }

        private static GUIStyle SubRightStyle(float pScale)
        {
            var style = new GUIStyle(DSGUIStylePool.Label(Mathf.RoundToInt(11f * pScale)));
            style.alignment = TextAnchor.MiddleRight;
            style.normal.textColor = DSUITheme.DimText;
            return style;
        }

        private static GUIStyle IndexStyle(float pScale, Color pTint)
        {
            var style = new GUIStyle(DSGUIStylePool.Label(Mathf.RoundToInt(14f * pScale), FontStyle.Bold));
            style.alignment = TextAnchor.MiddleCenter;
            style.normal.textColor = pTint;
            return style;
        }

        private static GUIStyle NameStyle(float pScale, bool pUsable)
        {
            var style = new GUIStyle(DSGUIStylePool.Label(Mathf.RoundToInt(13f * pScale)));
            style.normal.textColor = pUsable ? DSUITheme.BodyText : DSUITheme.DimText;
            return style;
        }
    }
}