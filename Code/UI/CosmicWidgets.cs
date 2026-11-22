// ============================================================
// 文件: CosmicWidgets.cs
// 职责: 星海组合部件层——品牌带、节点链、图标轨、玻璃卡行、阶位节点、底部信息条
// 说明: 只接收数据与回调，不查询任何业务状态；页面负责取数、坐标与事件分发。
//       依赖 CosmicCanvas 提供色板/纹理/基础绘制，保证两个窗口视觉同源。
// ============================================================

using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.UI
{
    public static class CosmicWidgets
    {
        public struct NavEntry
        {
            public string Label;
            public string Code;
            public NavEntry(string label, string code) { Label = label; Code = code; }
        }

        private static readonly Dictionary<int, GUIStyle> _serifCache = new Dictionary<int, GUIStyle>(16);

        // === 基础：衬线标题样式（缓存，不污染 DSGUIStylePool）===
        private static GUIStyle Serif(int size, TextAnchor anchor)
        {
            int px = Mathf.Clamp(Code.Core.GeneCultivationConfig.ScaleFont(size), 9, 60);
            int key = px * 16 + (int)anchor;
            GUIStyle s;
            if (_serifCache.TryGetValue(key, out s) && s != null) return s;
            s = new GUIStyle(GUI.skin.label)
            {
                fontSize = px,
                alignment = anchor,
                wordWrap = false,
                fontStyle = FontStyle.Normal
            };
            Font f = CosmicCanvas.SerifFont;
            if (f != null) s.font = f;
            s.normal.textColor = Color.white;
            _serifCache[key] = s;
            return s;
        }

        /// <summary>供页面复用的衬线标题样式（字号按模组字体倍率缩放）。</summary>
        public static GUIStyle SerifTitle(int size, TextAnchor anchor = TextAnchor.UpperLeft)
        {
            return Serif(size, anchor);
        }

        private static bool Hover(Rect r)
        {
            Event e = Event.current;
            return e != null && r.Contains(e.mousePosition);
        }

        private static bool Clicked(Rect r)
        {
            Event e = Event.current;
            if (e == null || e.type != EventType.MouseDown || e.button != 0 || !r.Contains(e.mousePosition)) return false;
            e.Use();
            return true;
        }

        private static void Label(Rect r, string text, GUIStyle style, Color c)
        {
            Color prev = GUI.color;
            GUI.color = c;
            GUI.Label(r, text, style);
            GUI.color = prev;
        }

        // ============================================================
        //  品牌带：左侧菱形标记 + 双行标题，右侧状态代号 + 圆形关闭
        // ============================================================
        public static void BrandBar(Rect r, string eyebrow, string title, string rightTop, string rightBottom, Action onClose)
        {
            CosmicCanvas.DrawHLine(new Rect(r.x, r.yMax - 1f, r.width, 1f), CosmicCanvas.Hairline);

            Rect mark = new Rect(r.x + 14f, r.y + (r.height - 10f) * 0.5f, 10f, 10f);
            CosmicCanvas.DrawDiamond(mark, CosmicCanvas.Gold);

            float tx = mark.xMax + 10f;
            GUIStyle es = DSGUIStylePool.Label(9, FontStyle.Normal, false, TextAnchor.LowerLeft);
            GUIStyle ts = Serif(15, TextAnchor.UpperLeft);
            Label(new Rect(tx, r.y + r.height * 0.16f, r.width * 0.5f, r.height * 0.36f), eyebrow, es, CosmicCanvas.Muted);
            Label(new Rect(tx, r.y + r.height * 0.48f, r.width * 0.5f, r.height * 0.42f), title, ts, CosmicCanvas.GoldBright);

            float bx = r.xMax - 40f;
            if (onClose != null)
            {
                RoundButton(new Rect(bx, r.y + (r.height - 28f) * 0.5f, 28f, 28f), "×", false, onClose);
                bx -= 36f;
            }
            if (!string.IsNullOrEmpty(rightTop) || !string.IsNullOrEmpty(rightBottom))
            {
                GUIStyle rs = DSGUIStylePool.Label(9, FontStyle.Normal, false, TextAnchor.UpperRight);
                float rw = Mathf.Max(80f, bx - tx - 10f);
                Label(new Rect(bx - rw, r.y + r.height * 0.22f, rw, 12f), rightTop, rs, CosmicCanvas.Muted);
                Label(new Rect(bx - rw, r.y + r.height * 0.50f, rw, 12f), rightBottom, rs, CosmicCanvas.GoldDim);
            }
        }

        // ============================================================
        //  节点链：细线串菱形，<=active 实心，>active 空心；可点击
        // ============================================================
        public static int NodeChain(Rect r, int count, int active, bool clickable)
        {
            if (count <= 0) return -1;
            float step = r.width / count;
            float cy = r.y + r.height * 0.5f;
            int picked = -1;

            for (int i = 0; i < count - 1; i++)
            {
                float x1 = r.x + step * (i + 0.5f) + 5f;
                float x2 = r.x + step * (i + 1.5f) - 5f;
                CosmicCanvas.DrawHLine(new Rect(x1, cy, Mathf.Max(0f, x2 - x1), 1f),
                    i < active ? CosmicCanvas.GoldDim : CosmicCanvas.Hairline);
            }

            for (int i = 0; i < count; i++)
            {
                float x = r.x + step * (i + 0.5f);
                bool on = i <= active;
                bool hovered = Hover(new Rect(x - 10f, r.y, 20f, r.height));
                float s = i == active ? 11f : (hovered ? 10f : 7f);
                Rect nr = new Rect(x - s * 0.5f, cy - s * 0.5f, s, s);
                if (on) CosmicCanvas.DrawDiamond(nr, i == active ? CosmicCanvas.GoldBright : CosmicCanvas.Gold);
                else CosmicCanvas.DrawDiamondOutline(nr, CosmicCanvas.GoldDim, 1f);

                if (hovered && clickable && Clicked(new Rect(x - 10f, r.y, 20f, r.height)))
                    picked = i;
            }
            return picked;
        }

        // ============================================================
        //  图标轨单项：菱形 + 中文 + 英文代号，选中金色左线
        // ============================================================
        public static bool NavItem(Rect r, NavEntry entry, bool active, Action onClick)
        {
            bool hovered = Hover(r);
            if (active)
            {
                Color prev = GUI.color;
                GUI.color = CosmicCanvas.PanelSoft;
                GUI.DrawTexture(r, CosmicCanvas.White);
                GUI.color = prev;
                CosmicCanvas.DrawVLine(new Rect(r.x, r.y + 6f, 2f, r.height - 12f), CosmicCanvas.Gold);
            }
            else if (hovered)
            {
                Color prev = GUI.color;
                GUI.color = new Color(1f, 1f, 1f, 0.035f);
                GUI.DrawTexture(r, CosmicCanvas.White);
                GUI.color = prev;
            }

            Rect mark = new Rect(r.x + 12f, r.y + r.height * 0.5f - 4f, 8f, 8f);
            if (active) CosmicCanvas.DrawDiamond(mark, CosmicCanvas.Gold);
            else CosmicCanvas.DrawDiamondOutline(mark, CosmicCanvas.GoldDim, 1f);

            float tx = mark.xMax + 9f;
            float tw = Mathf.Max(20f, r.xMax - tx - 6f);
            GUIStyle ns = DSGUIStylePool.Label(12, active ? FontStyle.Bold : FontStyle.Normal, false, TextAnchor.LowerLeft);
            GUIStyle cs = DSGUIStylePool.Label(9, FontStyle.Normal, false, TextAnchor.UpperLeft);
            Label(new Rect(tx, r.y + r.height * 0.22f, tw, r.height * 0.34f), entry.Label, ns,
                active ? CosmicCanvas.GoldBright : (hovered ? CosmicCanvas.Body : CosmicCanvas.Muted));
            Label(new Rect(tx, r.y + r.height * 0.56f, tw, r.height * 0.26f), entry.Code, cs,
                active ? CosmicCanvas.GoldDim : CosmicCanvas.Muted);

            bool clicked = Clicked(r);
            if (clicked && onClick != null) onClick();
            return clicked;
        }

        // ============================================================
        //  玻璃卡行：序号 + 标题/副标 + 数值胶囊 + 进度轨
        // ============================================================
        public static bool GlassRow(Rect r, string index, Color indexColor, string title, string subtitle,
            string value, float progress, bool active, bool top3, Color accent)
        {
            Color border = active ? CosmicCanvas.HairlineLit
                : top3 ? new Color(0.78f, 0.80f, 0.86f, 0.26f)
                : CosmicCanvas.Hairline;
            Color fill = active ? CosmicCanvas.PanelActive : CosmicCanvas.Panel;
            CosmicCanvas.DrawGlass(r, fill, border, 8f, 1f);
            if (active) CosmicCanvas.DrawVLine(new Rect(r.x + 1f, r.y + 9f, 2f, r.height - 18f), CosmicCanvas.Gold);

            float padL = 10f;
            GUIStyle istyle = Serif(20, TextAnchor.MiddleLeft);
            Rect idx = new Rect(r.x + padL, r.y + 5f, 34f, r.height - 10f);
            Label(idx, index, istyle, indexColor);

            float tx = idx.xMax + 4f;
            float valueW = 78f;
            float textW = Mathf.Max(60f, r.xMax - tx - valueW - 22f);
            GUIStyle ns = DSGUIStylePool.Label(13, active || top3 ? FontStyle.Bold : FontStyle.Normal, false, TextAnchor.LowerLeft);
            GUIStyle ss = DSGUIStylePool.Label(10, FontStyle.Normal, false, TextAnchor.UpperLeft);
            Label(new Rect(tx, r.y + 6f, textW, 18f), title, ns,
                active ? CosmicCanvas.GoldBright : (top3 ? CosmicCanvas.Text : CosmicCanvas.Body));
            Label(new Rect(tx, r.y + 25f, textW, 14f), subtitle, ss,
                top3 || active ? CosmicCanvas.Body : CosmicCanvas.Muted);

            GUIStyle vs = DSGUIStylePool.Label(11, FontStyle.Bold, false, TextAnchor.MiddleCenter);
            float vw = valueW;
            Rect vr = new Rect(r.xMax - vw - padL, r.y + 11f, vw, 20f);
            Color vFill = active ? CosmicCanvas.Gold : CosmicCanvas.PanelSoft;
            Color vText = active ? CosmicCanvas.Void : CosmicCanvas.Gold;
            CosmicCanvas.DrawGlass(vr, vFill, active ? CosmicCanvas.Gold : CosmicCanvas.Hairline, 5f, 1f);
            Label(vr, value, vs, vText);

            float ratio = Mathf.Clamp01(progress);
            Rect track = new Rect(r.x + padL, r.yMax - 5f, r.width - padL * 2f, 2f);
            Color prev = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, 0.05f);
            GUI.DrawTexture(track, CosmicCanvas.White);
            GUI.color = new Color(accent.r, accent.g, accent.b, 0.85f);
            GUI.DrawTexture(new Rect(track.x, track.y, Mathf.Max(4f, track.width * ratio), 2f), CosmicCanvas.White);
            GUI.color = prev;

            if (Clicked(r)) return true;
            return false;
        }

        // ============================================================
        //  阶位节点：纵向脊线 + 菱形 + 阶名/状态；选中玻璃底
        // ============================================================
        public static bool StageNode(Rect r, string tierText, string name, string state,
            bool unlocked, bool active, bool first, bool last, Color accent)
        {
            float cx = r.x + 15f;
            float cy = r.y + r.height * 0.5f;

            if (active)
            {
                Rect card = new Rect(r.x + 6f, r.y, r.width - 6f, r.height);
                CosmicCanvas.DrawGlass(card, CosmicCanvas.PanelActive, CosmicCanvas.HairlineLit, 7f, 1f);
                CosmicCanvas.DrawVLine(new Rect(card.x + 1f, card.y + 8f, 2f, card.height - 16f), CosmicCanvas.Gold);
            }

            if (!first)
                CosmicCanvas.DrawVLine(new Rect(cx, r.y, 1f, r.height * 0.5f),
                    unlocked ? CosmicCanvas.GoldDim : CosmicCanvas.Hairline);
            if (!last)
                CosmicCanvas.DrawVLine(new Rect(cx, cy, 1f, r.height * 0.5f),
                    unlocked ? CosmicCanvas.GoldDim : CosmicCanvas.Hairline);

            float s = active ? 12f : 9f;
            Rect nr = new Rect(cx - s * 0.5f, cy - s * 0.5f, s, s);
            if (unlocked) CosmicCanvas.DrawDiamond(nr, active ? CosmicCanvas.GoldBright : CosmicCanvas.Gold);
            else CosmicCanvas.DrawDiamondOutline(nr, CosmicCanvas.GoldDim, 1f);

            float tx = cx + 14f;
            float tw = Mathf.Max(60f, r.xMax - tx - 10f);
            GUIStyle ts = DSGUIStylePool.Label(9, FontStyle.Bold, false, TextAnchor.LowerLeft);
            GUIStyle ns = DSGUIStylePool.Label(active ? 15 : 13, active ? FontStyle.Bold : FontStyle.Normal, false, TextAnchor.MiddleLeft);
            GUIStyle ss = DSGUIStylePool.Label(10, FontStyle.Normal, false, TextAnchor.UpperLeft);
            Label(new Rect(tx, r.y + r.height * 0.16f, tw, r.height * 0.24f), tierText, ts,
                unlocked ? CosmicCanvas.GoldDim : CosmicCanvas.Muted);
            Label(new Rect(tx, r.y + r.height * 0.34f, tw, r.height * 0.34f), name, ns,
                active ? CosmicCanvas.GoldBright : (unlocked ? CosmicCanvas.Text : CosmicCanvas.Muted));
            Label(new Rect(tx, r.y + r.height * 0.66f, tw, r.height * 0.24f), state, ss,
                active ? CosmicCanvas.GoldDim : CosmicCanvas.Muted);

            if (active)
            {
                GUIStyle tag = DSGUIStylePool.Label(9, FontStyle.Normal, false, TextAnchor.MiddleRight);
                Label(new Rect(r.xMax - 44f, r.y + 6f, 34f, 12f), "当前", tag, CosmicCanvas.GoldDim);
            }

            if (Clicked(r)) return true;
            return false;
        }

        // ============================================================
        //  底部信息条：左数据 + 右圆形按钮
        // ============================================================
        public static void InfoFooter(Rect r, string left, string right, Action onRefresh, Action onClose)
        {
            CosmicCanvas.DrawHLine(new Rect(r.x, r.y, r.width, 1f), CosmicCanvas.Hairline);
            GUIStyle s = DSGUIStylePool.Label(10, FontStyle.Normal, false, TextAnchor.MiddleLeft);
            Label(new Rect(r.x + 4f, r.y, r.width * 0.7f, r.height), left, s, CosmicCanvas.Muted);
            if (!string.IsNullOrEmpty(right))
            {
                GUIStyle rs = DSGUIStylePool.Label(10, FontStyle.Normal, false, TextAnchor.MiddleRight);
                Label(new Rect(r.x + r.width * 0.45f, r.y, r.width * 0.55f - 70f, r.height), right, rs, CosmicCanvas.GoldDim);
            }

            float bx = r.xMax - 32f;
            if (onClose != null)
            {
                RoundButton(new Rect(bx, r.y + (r.height - 26f) * 0.5f, 26f, 26f), "×", true, onClose);
                bx -= 34f;
            }
            if (onRefresh != null)
                RoundButton(new Rect(bx, r.y + (r.height - 26f) * 0.5f, 26f, 26f), "↻", false, onRefresh);
        }

        // ============================================================
        //  圆形按钮：主按钮金底深字，次按钮透明金边
        // ============================================================
        public static bool RoundButton(Rect r, string glyph, bool primary, Action onClick)
        {
            bool hovered = Hover(r);
            Color prev = GUI.color;
            GUI.color = primary ? (hovered ? CosmicCanvas.GoldBright : CosmicCanvas.Gold) : (hovered ? CosmicCanvas.HairlineLit : CosmicCanvas.Hairline);
            GUI.DrawTexture(r, CosmicCanvas.Disc);
            Rect inner = new Rect(r.x + 1.2f, r.y + 1.2f, r.width - 2.4f, r.height - 2.4f);
            GUI.color = primary ? Color.white : (hovered ? CosmicCanvas.PanelSoft : new Color(1f, 1f, 1f, 0f));
            GUI.DrawTexture(inner, CosmicCanvas.Disc);
            GUI.color = prev;

            GUIStyle gs = DSGUIStylePool.Label(13, FontStyle.Bold, false, TextAnchor.MiddleCenter);
            Label(r, glyph, gs, primary ? CosmicCanvas.Void : CosmicCanvas.Gold);

            bool clicked = Clicked(r);
            if (clicked && onClick != null) onClick();
            return clicked;
        }

        public static void SectionLabel(Rect r, string text)
        {
            GUIStyle s = DSGUIStylePool.Label(9, FontStyle.Normal, false, TextAnchor.MiddleLeft);
            Label(r, text, s, CosmicCanvas.Muted);
        }
    }
}
