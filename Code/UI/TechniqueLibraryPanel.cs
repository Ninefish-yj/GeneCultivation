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
    /// 检索：标题下方常驻一行输入框，按中文名 / 英文名 / id / 类型·系列标签实时过滤；光标、滚动、点选、绑槽、开域全部按「过滤后下标 → 原始条目」映射。
    /// </summary>
    public sealed class TechniqueLibraryPanel : MonoBehaviour
    {
        private static TechniqueLibraryPanel _instance;

        private TechniqueBar _bar;
        private Actor _unit;
        private readonly TechniqueQueryView<TechniqueDef> _view = new TechniqueQueryView<TechniqueDef>();
        private bool _open;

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
            if (_instance._open) _instance._view.Clear();
        }

        internal static void Close()
        {
            if (_instance != null) _instance._open = false;
        }

        private void Bind(TechniqueBar pBar, Actor pUnit, List<TechniqueDef> pKnown)
        {
            _bar = pBar;
            _unit = pUnit;
            _view.BindAccessors(
                d => d.NameZh, d => d.NameEn, d => d.Id,
                d => new[] { d.Kind.ToString(), d.Series.ToString() });
            _view.SetSource(pKnown);
        }

        /// <summary>打开时接管按键：1~9 绑定、R/ESC 关闭、上下移动高亮。返回 true 表示已吃掉按键。</summary>
        internal static bool HandleKeys(Actor pUnit, List<TechniqueDef> pKnown)
        {
            if (_instance == null || !_instance._open) return false;
            _instance._unit = pUnit;
            if (pKnown != null) _instance._view.SetSource(pKnown);
            return _instance.HandleKeysImpl();
        }

        private bool HandleKeysImpl()
        {
            if (!_open) return false;

            // 检索输入框聚焦时：按键交给文本编辑，不触发绑定 / 施放；Esc 松开焦点后由 Unity 吃掉。
            if (GUIUtility.keyboardControl != 0)
            {
                if (Input.GetKeyDown(KeyCode.Escape)) GUIUtility.keyboardControl = 0;
                return false;
            }

            if (Input.GetKeyDown(KeyCode.R) || Input.GetKeyDown(KeyCode.Escape))
            {
                _open = false;
                return true;
            }
            if (_view.IsEmpty) return false;

            if (Input.GetKeyDown(KeyCode.UpArrow)) { _view.Cursor = (_view.Cursor + _view.Count - 1) % _view.Count; ClampScroll(); return true; }
            if (Input.GetKeyDown(KeyCode.DownArrow)) { _view.Cursor = (_view.Cursor + 1) % _view.Count; ClampScroll(); return true; }

            // 领域技（注册表合成领域 dm_sprite_XXX）在库里按 F / 回车施放：走 TechniqueCaster 正式路径（校验境界/前置途径/冷却/代价）。
            if ((Input.GetKeyDown(KeyCode.F) || Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter))
                && _view.Cursor >= 0 && _view.Cursor < _view.Count)
            {
                TechniqueDef sel = _view.Selected;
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

        private TechniqueLibraryLayout CurrentLayout(bool followSelection = false)
        {
            UiBox safe = TechniqueBarLayout.SafeArea;
            float scale = Mathf.Max(1f, TechniqueBarLayout.Scale, GeneCultivationConfig.UiFontScale);
            return TechniqueLibraryLayoutCore.Compute(safe.W, Screen.height, scale,
                _view.Count, followSelection ? _view.Cursor : -1, _view.Scroll,
                safe.Y, Screen.height - safe.Bottom, true, safe.X, _view.Source.Count, UILocalization.IsEnglishUI);
        }

        /// <summary>保证光标所在行落在当前可视窗口内（可见行数随屏幕高度动态计算）。</summary>
        private void ClampScroll()
        {
            _view.Scroll = CurrentLayout(true).FirstRow;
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
            if (_bar == null || _view.IsEmpty) return;
            if (_view.Cursor < 0 || _view.Cursor >= _view.Count) return;
            TechniqueDef def = _view.Selected;
            _bar.BindSlot(pSlot, def.Id);
            try { DSNotificationManager.NotifyInfo(UILocalization.Tr("技巧　" + DisplayName(def) + " 已绑到槽 " + (pSlot + 1), "Technique  " + DisplayName(def) + " bound to slot " + (pSlot + 1))); }
            catch (Exception ex) { Code.Core.Safe.Report("TechniqueLibraryPane", ex); }
            _open = false;
        }

        private void OnGUI()
        {
            if (!_open) return;
            // 布局已计入字体倍率，绘制时只应用一次。
            bool previous = DSGUIStylePool.SuppressFontScale;
            DSGUIStylePool.SuppressFontScale = true;
            try { Draw(); }
            catch (Exception ex) { Code.Core.Safe.Report("TechniqueLibraryPane", ex); }
            finally { DSGUIStylePool.SuppressFontScale = previous; }
        }

        private static void SingleLine(Rect rect, string text, GUIStyle style)
        {
            var content = new GUIContent(text);
            if (!string.IsNullOrEmpty(text) && style.CalcSize(content).x > rect.width)
            {
                int left = 0, right = text.Length;
                while (left < right)
                {
                    int n = (left + right + 1) / 2;
                    content.text = text.Substring(0, n) + "…";
                    if (style.CalcSize(content).x <= rect.width) left = n;
                    else right = n - 1;
                }
                if (left > 0 && char.IsHighSurrogate(text[left - 1])) left--;
                content.text = text.Substring(0, left) + "…";
                content.tooltip = text;
            }
            GUI.Label(rect, content, style);
        }

        private void Draw()
        {
            TechniqueLibraryLayout L = CurrentLayout();
            _view.Scroll = L.FirstRow;
            float s = L.Scale;
            Rect box = R(L.Window);
            InputBlocker.ReportWindowRect(box);
            if (Event.current.type == EventType.ScrollWheel && box.Contains(Event.current.mousePosition))
            {
                _view.Scroll += Event.current.delta.y > 0f ? 1 : -1;
                int maxScroll = Mathf.Max(0, _view.Count - L.VisibleRows);
                if (_view.Scroll < 0) _view.Scroll = 0;
                if (_view.Scroll > maxScroll) _view.Scroll = maxScroll;
                Event.current.Use();
            }

            DSUIRoundArt.DrawShadow(new Rect(box.x, box.y + 5f * s, box.width, box.height), new Color(0f, 0f, 0f, 0.5f), 12f * s);
            DSUIRoundArt.DrawFrame(box, DSUITheme.WindowBg, DSUITheme.BorderLight, 10f * s, s);

            SingleLine(R(L.Title), TitleText(L), TitleStyle(s));
            string help = L.Compact
                ? UILocalization.Tr("1–9 绑定   F 开域   R/Esc 关闭", "1–9 Bind   F Domain   R/Esc Close")
                : UILocalization.Tr("选择技巧后，按 1–9 或点击槽位绑定　·　F 开域　·　R/Esc 关闭",
                    "Select a technique   ·   1–9 or click a slot to bind   ·   F Domain   ·   R/Esc Close");
            SingleLine(R(L.Subtitle), help, SubStyle(s));

            // 关闭按钮：触屏没有 Esc，必须有个能点掉的；矩形由响应式布局算好，始终在窗口内。
            Rect closeR = R(L.Close);
            bool closeHover = closeR.Contains(Event.current.mousePosition);
            DSUIRoundArt.DrawFrame(closeR, closeHover ? DSUITheme.HoverBg : DSUITheme.InputBg,
                closeHover ? DSUITheme.AccentBlue : DSUITheme.BorderDark, 6f * s, s);
            GUI.Label(closeR, "×", CloseStyle(s));
            if (GUI.Button(closeR, GUIContent.none, GUIStyle.none))
            {
                _open = false;
                Event.current.Use();
                return;
            }

            DrawQueryRow(L, s);

            int firstRow = L.FirstRow;
            int lastRow = Mathf.Min(_view.Count, firstRow + L.VisibleRows);
            for (int i = firstRow; i < lastRow; i++)
            {
                Rect row = R(L.RowBox(i - firstRow));
                DrawRow(i, row, s, L);
            }

            if (_view.IsEmpty)
            {
                Rect empty = R(L.ListArea);
                empty.xMin += 8f * s;
                empty.xMax -= 8f * s;
                string msg = _view.Source.Count == 0
                    ? UILocalization.Tr("该单位当前没有可列出的技巧", "No techniques available for this unit")
                    : UILocalization.Tr("没有匹配「" + _view.Query + "」的技巧", "No techniques match \"" + _view.Query + "\"");
                SingleLine(empty, msg, SubStyle(s));
            }

            // 底部九个槽位按钮：矩形随可用宽度等分，始终落在窗口内（窄屏自动变窄）。
            for (int i = 0; i < TechniqueBarLayout.Slots; i++)
            {
                Rect cell = R(L.Slots[i]);
                bool hover = cell.Contains(Event.current.mousePosition);
                DSUIRoundArt.DrawFrame(cell, hover ? DSUITheme.HoverBg : DSUITheme.InputBg,
                    hover ? DSUITheme.AccentBlue : DSUITheme.BorderDark, 6f * s, s);
                GUI.Label(cell, (i + 1).ToString(), SlotBtnStyle(s));
                if (GUI.Button(cell, GUIContent.none, GUIStyle.none))
                {
                    BindCursorTo(i);
                    Event.current.Use();
                    return;
                }
            }
        }

        /// <summary>检索行：输入框 + 右侧清除按钮；查询变化即重建过滤集并回顶，清除按钮复位查询 / 光标 / 滚动。</summary>
        private void DrawQueryRow(TechniqueLibraryLayout pLayout, float pScale)
        {
            if (!pLayout.ShowQuery) return;
            Rect searchR = R(pLayout.Search);
            if (string.IsNullOrEmpty(_view.Query)) searchR.xMax = pLayout.SearchClear.Right;
            bool searchHover = searchR.Contains(Event.current.mousePosition);
            DSUIRoundArt.DrawFrame(searchR, searchHover ? DSUITheme.HoverBg : DSUITheme.InputBg,
                searchHover ? DSUITheme.AccentBlue : DSUITheme.BorderDark, 6f * pScale, pScale);

            string prevQuery = _view.Query;
            searchR.xMin += 10f * pScale;
            searchR.xMax -= 10f * pScale;
            GUI.SetNextControlName("GC.Technique.Search");
            string next = GUI.TextField(searchR, prevQuery, QueryStyle(pScale));
            if (string.IsNullOrEmpty(next) && GUI.GetNameOfFocusedControl() != "GC.Technique.Search")
                SingleLine(searchR, UILocalization.Tr("搜索技巧名称、编号或类别", "Search by name, ID or type"), SubStyle(pScale));
            if (next == null) next = string.Empty;
            if (!string.Equals(prevQuery, next, StringComparison.Ordinal))
            {
                _view.SetQuery(next);
                Event.current.Use();
            }

            Rect clearR = R(pLayout.SearchClear);
            bool hasQuery = !string.IsNullOrEmpty(_view.Query);
            if (hasQuery)
            {
                bool clearHover = clearR.Contains(Event.current.mousePosition);
                DSUIRoundArt.DrawFrame(clearR, clearHover ? DSUITheme.HoverBg : DSUITheme.InputBg,
                    clearHover ? DSUITheme.AccentBlue : DSUITheme.BorderDark, 6f * pScale, pScale);
                GUI.Label(clearR, UILocalization.Tr("清除", "Clear"), SlotBtnStyle(pScale));
                if (GUI.Button(clearR, GUIContent.none, GUIStyle.none))
                {
                    _view.Clear();
                    Event.current.Use();
                }
            }
        }

        private static GUIStyle CloseStyle(float pScale)
        {
            return DSGUIStylePool.LabelColored(Mathf.Max(14, Mathf.RoundToInt(18f * pScale)), FontStyle.Bold,
                TextAnchor.MiddleCenter, DSUITheme.BodyText);
        }

        private static GUIStyle SlotBtnStyle(float pScale)
        {
            return DSGUIStylePool.LabelColored(Mathf.Max(12, Mathf.RoundToInt(14f * pScale)), FontStyle.Bold,
                TextAnchor.MiddleCenter, DSUITheme.BodyText);
        }

        private static GUIStyle QueryStyle(float pScale)
        {
            return DSGUIStylePool.LabelColored(Mathf.Max(12, Mathf.RoundToInt(14f * pScale)), FontStyle.Normal,
                TextAnchor.MiddleLeft, DSUITheme.BodyText, false);
        }

        private string TitleText(TechniqueLibraryLayout pLayout)
        {
            if (_unit == null) return UILocalization.Tr("技巧", "Techniques");
            string entry = AbilityCodexIdentity.GetId(_unit);
            if (string.IsNullOrEmpty(entry)) return UILocalization.Tr("技巧", "Techniques");
            int visible = pLayout.VisibleRows;
            if (_view.Count <= visible) return UILocalization.Tr("技巧 · " + _view.Count + " 条", "Techniques · " + _view.Count);
            int first = pLayout.FirstRow;
            int last = Mathf.Min(_view.Count, first + visible);
            return UILocalization.Tr("技巧 · " + _view.Count + " 条（" + (first + 1) + "-" + last + "）", "Techniques · " + _view.Count + " (" + (first + 1) + "-" + last + ")");
        }

        private void DrawRow(int pIndex, Rect pRect, float pScale, TechniqueLibraryLayout pLayout)
        {
            TechniqueDef def = _view.At(pIndex);
            bool cur = pIndex == _view.Cursor;
            bool hover = pRect.Contains(Event.current.mousePosition);
            bool usable = TechniqueDb.CanUse(_unit, def);

            Color bg = cur ? DSUITheme.CardBgActive : hover ? DSUITheme.HoverBg : DSUITheme.CardBg;
            DSUIRoundArt.DrawFrame(pRect, bg, cur ? DSUITheme.AccentGold : hover ? DSUITheme.AccentBlue
                : DSUITheme.BorderDark, 7f * pScale, pScale);

            Color tint = usable
                ? new Color32((byte)(def.Rgb >> 16), (byte)(def.Rgb >> 8), (byte)def.Rgb, 255)
                : new Color(0.42f, 0.41f, 0.40f, 1f);
            GUI.Label(new Rect(pRect.x + pLayout.IndexX, pRect.y + 2f * pScale, pLayout.IndexW, pRect.height - 4f * pScale),
                (pIndex + 1).ToString(), IndexStyle(pScale, tint));

            Rect name = R(pLayout.NameBox);
            name.position += pRect.position;
            SingleLine(name, DisplayName(def), NameStyle(pScale, usable));
            if (pLayout.ShowEn)
                SingleLine(new Rect(pRect.x + pLayout.EnX, pRect.y, pLayout.EnW, pRect.height),
                    def.NameEn, SubStyle(pScale));
            if (pLayout.ShowTail || pLayout.Compact)
            {
                string rageTail = def.RageCost > 0f
                    ? (UILocalization.IsEnglishUI ? "  Rage " + Mathf.RoundToInt(def.RageCost) : "　怒气 " + Mathf.RoundToInt(def.RageCost))
                    : string.Empty;
                string tail = UILocalization.IsEnglishUI
                    ? (TechniqueDb.IsDomain(def) ? "Domain  " : "") + def.Kind + "  T" + def.RequireRealmTier + "  CD " + Mathf.RoundToInt(def.Cooldown) + "s" + rageTail
                    : (TechniqueDb.IsDomain(def) ? "域技　" : "") + def.Kind + "　" + def.RequireRealmTier + "阶　冷 " + Mathf.RoundToInt(def.Cooldown) + "s" + rageTail;
                Rect detail = R(pLayout.DetailBox);
                detail.position += pRect.position;
                SingleLine(detail, tail, pLayout.Compact ? SubStyle(pScale) : SubRightStyle(pScale));
            }

            if (GUI.Button(pRect, GUIContent.none, GUIStyle.none))
            {
                _view.Cursor = pIndex;
                Event.current.Use();
            }
        }

        private static string DisplayName(TechniqueDef pDef)
        {
            if (pDef == null) return string.Empty;
            if (UILocalization.IsEnglishUI && !string.IsNullOrEmpty(pDef.NameEn)) return pDef.NameEn;
            return pDef.NameZh ?? string.Empty;
        }

        private static GUIStyle TitleStyle(float pScale)
        {
            return DSGUIStylePool.LabelColored(Mathf.Max(14, Mathf.RoundToInt(18f * pScale)), FontStyle.Bold,
                TextAnchor.MiddleLeft, DSUITheme.TitleText, false);
        }

        private static GUIStyle SubStyle(float pScale)
        {
            return DSGUIStylePool.LabelColored(Mathf.Max(12, Mathf.RoundToInt(12f * pScale)), FontStyle.Normal,
                TextAnchor.MiddleLeft, DSUITheme.DimText, false);
        }

        private static GUIStyle SubRightStyle(float pScale)
        {
            return DSGUIStylePool.LabelColored(Mathf.Max(12, Mathf.RoundToInt(12f * pScale)), FontStyle.Normal,
                TextAnchor.MiddleRight, DSUITheme.SecondaryText, false);
        }

        private static GUIStyle IndexStyle(float pScale, Color pTint)
        {
            return DSGUIStylePool.LabelColored(Mathf.RoundToInt(12f * pScale), FontStyle.Bold,
                TextAnchor.MiddleCenter, pTint, false);
        }

        private static GUIStyle NameStyle(float pScale, bool pUsable)
        {
            return DSGUIStylePool.LabelColored(Mathf.Max(12, Mathf.RoundToInt(14f * pScale)), FontStyle.Normal,
                TextAnchor.MiddleLeft, pUsable ? DSUITheme.BodyText : DSUITheme.DimText, false);
        }
    }
}
