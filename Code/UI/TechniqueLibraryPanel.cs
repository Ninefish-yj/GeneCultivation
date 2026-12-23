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
    /// 只做「看与绑」，施放仍在技能栏；这样 56 条技巧不至于只在代码里存在。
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

        private int MaxScroll()
        {
            return Mathf.Max(0, _known.Count - VisibleRows);
        }

        /// <summary>保证光标所在行落在当前可视窗口内。</summary>
        private void ClampScroll()
        {
            if (_cursor < _scroll) _scroll = _cursor;
            if (_cursor >= _scroll + VisibleRows) _scroll = _cursor - VisibleRows + 1;
            int max = MaxScroll();
            if (_scroll < 0) _scroll = 0;
            if (_scroll > max) _scroll = max;
        }

        private void BindCursorTo(int pSlot)
        {
            if (_bar == null || _known.Count == 0) return;
            if (_cursor < 0 || _cursor >= _known.Count) return;
            TechniqueDef def = _known[_cursor];
            _bar.BindSlot(pSlot, def.Id);
            try { DSNotificationManager.NotifyInfo("技巧　" + def.NameZh + " 已绑到槽 " + (pSlot + 1)); }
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
            float s = TechniqueBarLayout.Scale;
            float w = 460f * s;
            float titleLh = Mathf.Ceil(FontPx(16, s) * 1.4f);
            float subLh = Mathf.Ceil(FontPx(11, s) * 1.4f);
            float rowH = Mathf.Max(34f * s, Mathf.Ceil(FontPx(13, s) * 1.55f) + 8f * s);
            float headH = titleLh + subLh + 20f * s;
            int shown = Mathf.Min(Mathf.Max(1, _known.Count), VisibleRows);
            float bottomH = Mathf.Max(27f * s, Mathf.Ceil(FontPx(13, s) * 1.5f) + 8f * s);
            float h = headH + shown * rowH + bottomH + 14f * s;
            float x = (Screen.width - w) * 0.5f;
            float y = Mathf.Max(24f * s, (Screen.height - h) * 0.32f);
            Rect box = new Rect(x, y, w, h);
            InputBlocker.ReportWindowRect(box);
            ClampScroll();
            if (Event.current.type == EventType.ScrollWheel && box.Contains(Event.current.mousePosition))
            {
                _scroll += Event.current.delta.y > 0f ? 1 : -1;
                int maxScroll = MaxScroll();
                if (_scroll < 0) _scroll = 0;
                if (_scroll > maxScroll) _scroll = maxScroll;
                Event.current.Use();
            }

            DSUIRoundArt.DrawShadow(new Rect(x, y + 5f * s, w, h), new Color(0f, 0f, 0f, 0.5f), 12f * s);
            DSUIRoundArt.DrawRound(box, new Color(0.08f, 0.09f, 0.12f, 0.97f), 10f * s);
            DSUIRoundArt.DrawRound(Inner(box, 1f * s), new Color(0.34f, 0.30f, 0.24f, 0.6f), 9f * s);

            GUI.Label(new Rect(x + 16f * s, y + 10f * s, w - 52f * s, titleLh), TitleText(), TitleStyle(s));
            GUI.Label(new Rect(x + 16f * s, y + 10f * s + titleLh + 2f * s, w - 32f * s, subLh),
                "点选一条，按 1~9 或点下方槽位绑定；R/Esc 或点 × 关闭", SubStyle(s));

            // 关闭按钮：触屏没有 Esc，必须有个能点掉的。
            Rect closeR = new Rect(x + w - 38f * s, y + 9f * s, Mathf.Max(28f * s, titleLh), Mathf.Max(28f * s, titleLh));
            bool closeHover = closeR.Contains(Event.current.mousePosition);
            DSUIRoundArt.DrawRound(closeR, closeHover ? DSUITheme.HoverBg : DSUITheme.InputBg, 6f * s);
            GUI.Label(closeR, "×", CloseStyle(s));
            if (GUI.Button(closeR, GUIContent.none, GUIStyle.none))
            {
                _open = false;
                Event.current.Use();
                return;
            }

            int firstRow = Mathf.Clamp(_scroll, 0, MaxScroll());
            int lastRow = Mathf.Min(_known.Count, firstRow + VisibleRows);
            for (int i = firstRow; i < lastRow; i++)
            {
                Rect row = new Rect(x + 10f * s, y + headH + (i - firstRow) * rowH, w - 20f * s, rowH - 4f * s);
                DrawRow(i, row, s);
            }

            if (_known.Count == 0)
                GUI.Label(new Rect(x + 16f * s, y + headH + 8f * s, w - 32f * s, 20f * s), "该单位当前没有可列出的技巧", SubStyle(s));

            // 底部九个槽位按钮：手机/触屏点选行之后再点这里，等于按 1~9 绑定。
            float rowY = y + headH + shown * rowH + 3f * s;
            float rowH2 = bottomH;
            float gap = 4f * s;
            float cellW = (w - 20f * s - gap * (TechniqueBarLayout.Slots - 1)) / TechniqueBarLayout.Slots;
            for (int i = 0; i < TechniqueBarLayout.Slots; i++)
            {
                Rect cell = new Rect(x + 10f * s + i * (cellW + gap), rowY, cellW, rowH2);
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

        private string TitleText()
        {
            if (_unit == null) return "技巧";
            string entry = AbilityCodexIdentity.GetId(_unit);
            if (string.IsNullOrEmpty(entry)) return "技巧";
            if (_known.Count <= VisibleRows) return "技巧 · " + _known.Count + " 条";
            int first = Mathf.Clamp(_scroll, 0, MaxScroll());
            int last = Mathf.Min(_known.Count, first + VisibleRows);
            return "技巧 · " + _known.Count + " 条（" + (first + 1) + "-" + last + "）";
        }

        private void DrawRow(int pIndex, Rect pRect, float pScale)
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
            GUI.Label(new Rect(pRect.x + 10f * pScale, pRect.y + 2f * pScale, 26f * pScale, pRect.height - 4f * pScale),
                (pIndex + 1).ToString(), IndexStyle(pScale, tint));

            GUI.Label(new Rect(pRect.x + 38f * pScale, pRect.y + 1f * pScale, 120f * pScale, pRect.height - 2f * pScale),
                def.NameZh, NameStyle(pScale, usable));
            GUI.Label(new Rect(pRect.x + 150f * pScale, pRect.y + 1f * pScale, 130f * pScale, pRect.height - 2f * pScale),
                def.NameEn, SubStyle(pScale));

            string tail = def.Kind + "　" + def.RequireRealmTier + "阶　冷 " + Mathf.RoundToInt(def.Cooldown) + "s";
            GUI.Label(new Rect(pRect.x + pRect.width - 210f * pScale, pRect.y + 1f * pScale, 200f * pScale, pRect.height - 2f * pScale),
                tail, SubRightStyle(pScale));

            if (GUI.Button(pRect, GUIContent.none, GUIStyle.none))
            {
                _cursor = pIndex;
                Event.current.Use();
            }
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