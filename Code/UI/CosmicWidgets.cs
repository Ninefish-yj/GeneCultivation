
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

        private static GUIStyle Serif(int size, TextAnchor anchor)
        {
            int px = Mathf.Clamp(Code.Core.GeneCultivationConfig.ScaleFont(size), 9, 72);
            int key = px * 16 + (int)anchor;
            GUIStyle s;
            if (_serifCache.TryGetValue(key, out s) && s != null) return s;
            s = new GUIStyle(GUI.skin.label)
            {
                fontSize = px,
                alignment = anchor,
                wordWrap = false,
                fontStyle = FontStyle.Normal,
                clipping = TextClipping.Overflow,
                padding = new RectOffset(0, 0, 0, 0)
            };
            Font f = CosmicCanvas.SerifFont;
            if (f != null) s.font = f;
            s.normal.textColor = Color.white;
            _serifCache[key] = s;
            return s;
        }

        private static GUIStyle _panelStyle;

        public static GUIStyle PanelStyle()
        {
            if (_panelStyle == null)
            {
                _panelStyle = new GUIStyle(GUI.skin.box);
                _panelStyle.normal.background = CosmicCanvas.PanelTex;
                _panelStyle.border = new RectOffset(12, 12, 12, 12);
                _panelStyle.padding = new RectOffset(12, 12, 12, 12);
                _panelStyle.margin = new RectOffset(0, 0, 0, 6);
                _panelStyle.overflow = new RectOffset(0, 0, 0, 0);
                _panelStyle.richText = true;
                _panelStyle.normal.textColor = CosmicCanvas.Body;
            }
            return _panelStyle;
        }


        public static float PillW(int font, string text, float minW = 46f)
        {
            int f = Mathf.Max(8, font);
            float tw = 0f;
            if (!string.IsNullOrEmpty(text))
            {
                GUIStyle probe = DSGUIStylePool.Label(f, FontStyle.Normal, false, TextAnchor.MiddleCenter);
                tw = probe.CalcSize(new GUIContent(text)).x;
            }
            return Mathf.Max(UIScale.Px(minW), tw + UIScale.Px(20f));
        }

        public static float PillH(int font)
        {
            return Mathf.Max(UIScale.Px(22f), DSGUIStylePool.LineH(Mathf.Max(8, font)) + UIScale.Px(4f));
        }

        public static bool PillButton(Rect r, string text, int font, bool primary = false)
        {
            if (r.width < 2f || r.height < 2f) return false;
            bool hovered = Hover(r);
            float radius = Mathf.Min(r.height, r.width) * 0.5f;

            Color fill, edge;
            if (primary)
            {
                fill = hovered ? new Color(0.265f, 0.195f, 0.105f, 0.98f) : new Color(0.200f, 0.145f, 0.082f, 0.95f);
                edge = hovered ? CosmicCanvas.GoldBright : CosmicCanvas.Gold;
            }
            else
            {
                fill = hovered ? new Color(0.160f, 0.120f, 0.245f, 0.96f) : new Color(0.100f, 0.075f, 0.165f, 0.92f);
                edge = new Color(CosmicCanvas.Gold.r, CosmicCanvas.Gold.g, CosmicCanvas.Gold.b, hovered ? 0.62f : 0.30f);
            }
            CosmicCanvas.DrawGlass(r, fill, edge, radius, 1f);

            GUIStyle st = DSGUIStylePool.Label(Mathf.Max(8, font),
                primary ? FontStyle.Bold : FontStyle.Normal, false, TextAnchor.MiddleCenter);
            Label(new Rect(r.x + UIScale.Px(6f), r.y, Mathf.Max(UIScale.Px(8f), r.width - UIScale.Px(12f)), r.height), text, st,
                primary ? CosmicCanvas.GoldBright : (hovered ? CosmicCanvas.Text : CosmicCanvas.Body));

            return Clicked(r);
        }

        public static void BlockTitle(Rect r, string text, Color c)
        {
            GUIStyle s = DSGUIStylePool.Label(13, FontStyle.Bold, false, TextAnchor.MiddleLeft);
            float lh = DSGUIStylePool.LineH(13);
            CosmicCanvas.DrawVLine(new Rect(r.x, r.y + (r.height - lh) * 0.5f, 2f, lh), c);
            Label(new Rect(r.x + UIScale.Px(10f), r.y, Mathf.Max(UIScale.Px(20f), r.width - UIScale.Px(10f)), r.height), text, s, c);
        }

        public static void CardRow(Rect r, bool active)
        {
            if (active)
                CosmicCanvas.DrawGlass(r, CosmicCanvas.PanelActive,
                    new Color(CosmicCanvas.Gold.r, CosmicCanvas.Gold.g, CosmicCanvas.Gold.b, 0.34f), 7f, 1f);
            else
                CosmicCanvas.DrawGlass(r, CosmicCanvas.Panel, CosmicCanvas.Hairline, 7f, 1f);
            CosmicCanvas.DrawVLine(new Rect(r.x + 2f, r.y + UIScale.Px(5f), 2f, Mathf.Max(6f, r.height - UIScale.Px(10f))),
                active ? CosmicCanvas.Gold : CosmicCanvas.GoldDim);
        }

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

        private static void Label(Rect r, string text, GUIStyle style, Color c,
            [System.Runtime.CompilerServices.CallerFilePath] string file = "",
            [System.Runtime.CompilerServices.CallerLineNumber] int line = 0)
        {
            if (string.IsNullOrEmpty(text)) return;
            Code.UI.UiLayoutAudit.Check(r, style, text, file, line);
            Color prev = GUI.color;
            GUI.color = c;
            GUI.Label(r, text, style);
            GUI.color = prev;
        }

        internal static GUIStyle FitLabel(int font, FontStyle fs, TextAnchor anchor, string text, float maxW)
        {
            GUIStyle style = DSGUIStylePool.Label(font, fs, false, anchor);
            if (string.IsNullOrEmpty(text) || maxW <= 0f) return style;
            float need = style.CalcSize(new GUIContent(text)).x;
            if (need <= maxW) return style;
            int px = Mathf.Max(8, Mathf.FloorToInt(style.fontSize * maxW / need));
            return DSGUIStylePool.LabelExact(px, fs, false, anchor);
        }

        internal static Rect BrandCloseRect(Rect r)
        {
            float size = Mathf.Min(r.height - 6f, Mathf.Max(28f, DSGUIStylePool.LineH(13) + 6f));
            return new Rect(r.xMax - size - 12f, r.center.y - size * 0.5f, size, size);
        }

        public static void BrandBar(Rect r, string eyebrow, string title, string rightTop, string rightBottom, Action onClose)
        {
            CosmicCanvas.DrawHairlineWithDiamond(new Rect(r.x + 14f, r.yMax - 1f, r.width - 28f, 1f),
                CosmicCanvas.HairlineLit, 5f);
            float size = Mathf.Min(r.height * 0.38f, UIScale.Px(18f));
            Rect mark = new Rect(r.x + 18f, r.center.y - size * 0.5f, size, size);
            CosmicCanvas.DrawDiamondGlow(mark, CosmicCanvas.Gold, CosmicCanvas.Hairline);
            CosmicCanvas.DrawDiamond(new Rect(mark.center.x - 3f, mark.center.y - 3f, 6f, 6f), CosmicCanvas.VoidDeep);

            Rect close = BrandCloseRect(r);
            float x = mark.xMax + 12f;
            float right = onClose != null ? close.x - 12f : r.xMax - 14f;
            bool status = !string.IsNullOrEmpty(rightTop) || !string.IsNullOrEmpty(rightBottom);
            float w = (right - x) * (status ? 0.62f : 1f);
            float smallH = Mathf.Min(DSGUIStylePool.LineH(10), r.height * 0.43f);
            float eyebrowH = string.IsNullOrEmpty(eyebrow) ? 0f : smallH;
            float titleH = Mathf.Min(DSGUIStylePool.LineH(17), r.height - eyebrowH);
            float y = r.center.y - (titleH + eyebrowH) * 0.5f;
            if (eyebrowH > 0f)
                Label(new Rect(x, y, w, eyebrowH), eyebrow,
                    FitLabel(10, FontStyle.Normal, TextAnchor.MiddleLeft, eyebrow, w), CosmicCanvas.Muted);
            GUIStyle heading = Serif(17, TextAnchor.MiddleLeft);
            if (heading.CalcSize(new GUIContent(title)).x > w)
                heading = FitLabel(17, FontStyle.Normal, TextAnchor.MiddleLeft, title, w);
            Label(new Rect(x, y + eyebrowH, w, titleH), title, heading, CosmicCanvas.GoldBright);
            if (status)
            {
                float sx = x + w + 8f;
                float sw = right - sx;
                Label(new Rect(sx, r.center.y - smallH, sw, smallH), rightTop,
                    FitLabel(10, FontStyle.Normal, TextAnchor.MiddleRight, rightTop, sw), CosmicCanvas.Muted);
                Label(new Rect(sx, r.center.y, sw, smallH), rightBottom,
                    FitLabel(10, FontStyle.Bold, TextAnchor.MiddleRight, rightBottom, sw), CosmicCanvas.GoldDim);
            }
            if (onClose != null) RoundButton(close, "×", false, onClose);
        }

        public static int NodeChain(Rect r, int count, int active, bool clickable)
        {
            if (count <= 0) return -1;
            float step = r.width / count;
            float cy = r.y + r.height * 0.5f;
            int picked = -1;

            for (int i = 0; i < count - 1; i++)
            {
                float x1 = r.x + step * (i + 0.5f) + 6f;
                float x2 = r.x + step * (i + 1.5f) - 6f;
                Color line = i < active ? new Color(CosmicCanvas.Gold.r, CosmicCanvas.Gold.g, CosmicCanvas.Gold.b, 0.55f)
                    : CosmicCanvas.Hairline;
                CosmicCanvas.DrawHLine(new Rect(x1, cy, Mathf.Max(0f, x2 - x1), 1f), line);
            }

            for (int i = 0; i < count; i++)
            {
                float x = r.x + step * (i + 0.5f);
                bool on = i <= active;
                bool hovered = Hover(new Rect(x - 11f, r.y, 22f, r.height));
                float s = i == active ? 12f : (hovered ? 11f : 7f);
                Rect nr = new Rect(x - s * 0.5f, cy - s * 0.5f, s, s);
                if (i == active)
                    CosmicCanvas.DrawDiamondGlow(nr, CosmicCanvas.GoldBright,
                        new Color(CosmicCanvas.Gold.r, CosmicCanvas.Gold.g, CosmicCanvas.Gold.b, 0.34f));
                else if (on) CosmicCanvas.DrawDiamond(nr, CosmicCanvas.Gold);
                else CosmicCanvas.DrawDiamondOutline(nr, CosmicCanvas.GoldDim, 1f);

                if (hovered && clickable && Clicked(new Rect(x - 11f, r.y, 22f, r.height)))
                    picked = i;
            }
            return picked;
        }

        public static bool NavItem(Rect r, NavEntry entry, bool active)
        {
            if (Event.current.type == EventType.Repaint)
            {
                bool hover = Hover(r);
                float gap = Mathf.Min(UIScale.Px(6f), r.width * 0.06f);
                Rect card = new Rect(r.x, r.y + 2f, r.width, r.height - 4f);
                if (active || hover)
                    CosmicCanvas.DrawGlass(card, active ? CosmicCanvas.PanelActive : CosmicCanvas.VoidLift,
                        active ? CosmicCanvas.HairlineLit : CosmicCanvas.Hairline, gap);
                if (active)
                    CosmicCanvas.DrawVLine(new Rect(card.x, card.y + gap, 2f, card.height - gap * 2f), CosmicCanvas.Gold);

                float size = Mathf.Min(UIScale.Px(10f), card.width * 0.11f);
                Rect mark = new Rect(card.x + gap * 1.5f, card.center.y - size * 0.5f, size, size);
                if (active) CosmicCanvas.DrawDiamondGlow(mark, CosmicCanvas.GoldBright, CosmicCanvas.Hairline);
                else CosmicCanvas.DrawDiamondOutline(mark, hover ? CosmicCanvas.Gold : CosmicCanvas.GoldDim);

                float x = mark.xMax + gap * 1.5f;
                float width = card.xMax - x - gap;
                FontStyle weight = active ? FontStyle.Bold : FontStyle.Normal;
                GUIStyle style = DSGUIStylePool.Label(13, weight, true, TextAnchor.MiddleLeft);
                GUIContent label = new GUIContent(entry.Label);
                float h = style.CalcHeight(label, width);
                if (h > card.height - 4f || (style.CalcSize(label).x > width && entry.Label.IndexOf(' ') < 0))
                {
                    style = FitLabel(13, weight, TextAnchor.MiddleLeft, entry.Label, width);
                    h = style.CalcHeight(label, width);
                }
                float codeH = DSGUIStylePool.LineH(9);
                bool twoLines = entry.Label != entry.Code && h + codeH + 4f <= card.height;
                float y = card.center.y - (h + (twoLines ? codeH + 2f : 0f)) * 0.5f;
                Label(new Rect(x, y, width, h), entry.Label, style,
                    active ? CosmicCanvas.GoldBright : hover ? CosmicCanvas.Text : CosmicCanvas.Body);
                if (twoLines)
                    Label(new Rect(x, y + h + 2f, width, codeH), entry.Code,
                        FitLabel(9, FontStyle.Normal, TextAnchor.MiddleLeft, entry.Code, width),
                        active ? CosmicCanvas.GoldDim : DSUITheme.DimText);
            }
            return Clicked(r);
        }

        public static bool GlassRow(Rect r, string index, Color indexColor, string title, string subtitle,
            string value, float progress, bool active, bool top3, Color accent)
        {
            Color border = active ? CosmicCanvas.HairlineLit
                : top3 ? new Color(0.98f, 0.90f, 0.69f, 0.30f)
                : CosmicCanvas.Hairline;
            Color fill = active ? CosmicCanvas.PanelActive : CosmicCanvas.Panel;
            CosmicCanvas.DrawGlass(r, fill, border, 8f, 1f);
            if (active) CosmicCanvas.DrawVLine(new Rect(r.x + 1f, r.y + 9f, 2f, r.height - 18f), CosmicCanvas.Gold);

            float padL = UIScale.Px(10f);
            float idxW = UIScale.Px(36f);
            Rect idx = new Rect(r.x + padL, r.y + 4f, idxW, r.height - 8f);
            GUIStyle istyle = Serif(top3 ? 18 : 16, TextAnchor.MiddleCenter);
            if (top3)
            {
                float size = Mathf.Min(idx.width, idx.height);
                Rect medal = new Rect(idx.center.x - size * 0.5f, idx.center.y - size * 0.5f, size, size);
                CosmicCanvas.DrawCornerBrackets(medal, indexColor, size * 0.22f, 1f);
            }
            Label(idx, index, istyle, indexColor);

            float tx = idx.xMax + 4f;
            GUIStyle vs = DSGUIStylePool.Label(11, FontStyle.Bold, false, TextAnchor.MiddleCenter);
            float vTextW = string.IsNullOrEmpty(value) ? 0f : vs.CalcSize(new GUIContent(value)).x;
            float valueW = Mathf.Clamp(vTextW + UIScale.Px(20f),
                UIScale.Px(72f), Mathf.Max(UIScale.Px(72f), r.width * 0.42f));
            float textW = Mathf.Max(60f, r.xMax - tx - valueW - 24f);

            GUIStyle ns = FitLabel(13, active || top3 ? FontStyle.Bold : FontStyle.Normal, TextAnchor.MiddleLeft, title, textW);
            GUIStyle ss = FitLabel(10, FontStyle.Normal, TextAnchor.MiddleLeft, subtitle, textW);
            float nh = DSGUIStylePool.LineH(13);
            float sh = DSGUIStylePool.LineH(10);
            float total = nh + sh + 1f;
            float ty = r.y + (r.height - 6f - total) * 0.5f;
            Label(new Rect(tx, ty, textW, nh), title, ns,
                active ? CosmicCanvas.GoldBright : (top3 ? CosmicCanvas.Text : CosmicCanvas.Body));
            Label(new Rect(tx, ty + nh + 1f, textW, sh), subtitle, ss,
                top3 || active ? CosmicCanvas.Body : CosmicCanvas.Muted);

            float vw = valueW;
            float vh = Mathf.Min(r.height - UIScale.Px(16f), Mathf.Max(DSGUIStylePool.LineH(11) + UIScale.Px(6f), UIScale.Px(22f)));
            Rect vr = new Rect(r.xMax - vw - padL, r.y + (r.height - 6f - vh) * 0.5f, vw, vh);
            Color vFill = active ? CosmicCanvas.Gold : CosmicCanvas.PanelSoft;
            Color vText = active ? CosmicCanvas.VoidDeep : CosmicCanvas.Gold;
            CosmicCanvas.DrawGlass(vr, vFill, active ? CosmicCanvas.Gold : CosmicCanvas.Hairline, 5f, 1f);
            Label(vr, value, FitLabel(11, FontStyle.Bold, TextAnchor.MiddleCenter, value, vr.width - 8f), vText);

            ProgressTrack(new Rect(r.x + padL, r.yMax - 5f, r.width - padL * 2f, 2f), progress, accent);

            if (Clicked(r)) return true;
            return false;
        }

        public static void ProgressTrack(Rect r, float ratio, Color accent)
        {
            ratio = Mathf.Clamp01(ratio);
            Color prev = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, 0.055f);
            GUI.DrawTexture(r, CosmicCanvas.White);
            float w = r.width * ratio;
            if (w > 0f)
            {
                GUI.color = new Color(accent.r, accent.g, accent.b, 0.9f);
                GUI.DrawTexture(new Rect(r.x, r.y, w, r.height), CosmicCanvas.White);
            }
            GUI.color = prev;
            if (w >= 6f && r.height >= 2f)
                CosmicCanvas.DrawDiamond(new Rect(r.x + w - 6f, r.center.y - 3f, 6f, 6f), CosmicCanvas.GoldBright);
        }

        public static bool StageNode(Rect r, string tierText, string name, string state,
            bool unlocked, bool active, bool first, bool last, Color accent)
        {
            float cx = r.x + Mathf.Min(UIScale.Px(17f), r.width * 0.12f);
            float cy = r.y + r.height * 0.5f;

            if (active)
            {
                Rect card = new Rect(r.x + 6f, r.y + 1f, r.width - 8f, r.height - 2f);
                CosmicCanvas.DrawGlass(card, CosmicCanvas.PanelActive,
                    new Color(CosmicCanvas.Gold.r, CosmicCanvas.Gold.g, CosmicCanvas.Gold.b, 0.34f), 7f, 1f);
                CosmicCanvas.DrawVLine(new Rect(card.x + 1f, card.y + 7f, 2f, card.height - 14f), CosmicCanvas.Gold);
            }

            if (!first)
                CosmicCanvas.DrawVLine(new Rect(cx, r.y, 1f, r.height * 0.5f),
                    unlocked ? new Color(CosmicCanvas.Gold.r, CosmicCanvas.Gold.g, CosmicCanvas.Gold.b, 0.55f) : CosmicCanvas.Hairline);
            if (!last)
                CosmicCanvas.DrawVLine(new Rect(cx, cy, 1f, r.height * 0.5f),
                    unlocked ? new Color(CosmicCanvas.Gold.r, CosmicCanvas.Gold.g, CosmicCanvas.Gold.b, 0.55f) : CosmicCanvas.Hairline);

            float s = (active ? 13f : 9f) * Mathf.Clamp(UIScale.Factor, 1f, 2.2f);
            Rect nr = new Rect(cx - s * 0.5f, cy - s * 0.5f, s, s);
            if (active)
                CosmicCanvas.DrawDiamondGlow(nr, CosmicCanvas.GoldBright,
                    new Color(CosmicCanvas.Gold.r, CosmicCanvas.Gold.g, CosmicCanvas.Gold.b, 0.40f));
            else if (unlocked) CosmicCanvas.DrawDiamond(nr, CosmicCanvas.Gold);
            else CosmicCanvas.DrawDiamondOutline(nr, CosmicCanvas.GoldDim, 1f);

            float tx = cx + Mathf.Min(UIScale.Px(16f), r.width * 0.12f);
            float tw = Mathf.Max(1f, r.xMax - tx - Mathf.Min(r.width * 0.08f, UIScale.Px(12f)));
            int font = active ? 16 : 14;
            FontStyle weight = active ? FontStyle.Bold : FontStyle.Normal;
            Color color = active ? CosmicCanvas.GoldBright : unlocked ? CosmicCanvas.Text : CosmicCanvas.Muted;
            Color hint = unlocked ? CosmicCanvas.GoldDim : CosmicCanvas.Muted;
            float nh = DSGUIStylePool.LineH(font);
            float sh = DSGUIStylePool.LineH(10);
            bool stacked = r.height >= nh + sh + 2f;
            float gap = Mathf.Min(8f, tw * 0.06f);
            float stateW = Mathf.Min(tw * 0.42f,
                DSGUIStylePool.Label(10).CalcSize(new GUIContent(state)).x + 2f);
            float nameW = stacked ? tw : tw - stateW - gap;
            float top = stacked ? cy - (nh + sh) * 0.5f : r.y;
            Label(new Rect(tx, top, nameW, stacked ? nh : r.height), name,
                FitLabel(font, weight, TextAnchor.MiddleLeft, name, nameW), color);
            if (stacked)
                Label(new Rect(tx, top + nh, tw - stateW - gap, sh), tierText,
                    FitLabel(10, FontStyle.Normal, TextAnchor.MiddleLeft, tierText, tw - stateW - gap), hint);
            Label(new Rect(tx + tw - stateW, stacked ? top + nh : r.y, stateW, stacked ? sh : r.height),
                state, FitLabel(10, FontStyle.Normal, TextAnchor.MiddleRight, state, stateW), hint);

            if (Clicked(r)) return true;
            return false;
        }

        public static void StatRow(Rect r, string label, string value, Color accent)
        {
            GUIStyle ls = FitLabel(11, FontStyle.Normal, TextAnchor.MiddleLeft, label, r.width * 0.55f);
            GUIStyle vs = FitLabel(12, FontStyle.Bold, TextAnchor.MiddleRight, value, r.width * 0.41f);
            Label(new Rect(r.x, r.y, r.width * 0.55f, r.height), label, ls, CosmicCanvas.Muted);
            Label(new Rect(r.x + r.width * 0.59f, r.y, r.width * 0.41f, r.height), value, vs, accent);
            CosmicCanvas.DrawHLine(new Rect(r.x, r.yMax - 1f, r.width, 1f), new Color(1f, 1f, 1f, 0.05f));
        }

        public static void InfoFooter(Rect r, string left, string right, Action onRefresh, Action onClose)
        {
            CosmicCanvas.DrawHLine(new Rect(r.x, r.y, r.width, 1f), CosmicCanvas.Hairline);
            GUIStyle s = DSGUIStylePool.Label(10, FontStyle.Normal, false, TextAnchor.MiddleLeft);
            float lh = DSGUIStylePool.LineH(10);
            Label(new Rect(r.x + UIScale.Px(18f), r.y + (r.height - lh) * 0.5f, r.width * 0.68f, lh), left, s, CosmicCanvas.Muted);
            if (!string.IsNullOrEmpty(right))
            {
                GUIStyle rs = DSGUIStylePool.Label(10, FontStyle.Bold, false, TextAnchor.MiddleRight);
                Label(new Rect(r.x + r.width * 0.45f, r.y + (r.height - lh) * 0.5f, r.width * 0.55f - 84f, lh),
                    right, rs, CosmicCanvas.GoldDim);
            }

            float btn = Mathf.Max(UIScale.Px(24f), DSGUIStylePool.LineH(13) + UIScale.Px(8f));
            float bx = r.xMax - btn - UIScale.Px(8f);
            if (onClose != null)
            {
                RoundButton(new Rect(bx, r.y + (r.height - btn) * 0.5f, btn, btn), "×", true, onClose);
                bx -= btn + UIScale.Px(8f);
            }
            if (onRefresh != null)
            {
                float rb2 = Mathf.Max(UIScale.Px(24f), DSGUIStylePool.LineH(13) + UIScale.Px(4f));
                RoundButton(new Rect(bx, r.y + (r.height - rb2) * 0.5f, rb2, rb2), "↻", false, onRefresh);
            }
        }

        public static bool RoundButton(Rect r, string glyph, bool primary, Action onClick)
        {
            bool hovered = Hover(r);
            Color prev = GUI.color;
            GUI.color = primary ? (hovered ? CosmicCanvas.GoldBright : CosmicCanvas.Gold)
                : (hovered ? CosmicCanvas.HairlineLit : CosmicCanvas.Hairline);
            GUI.DrawTexture(r, CosmicCanvas.Disc);
            Rect inner = new Rect(r.x + 1.2f, r.y + 1.2f, r.width - 2.4f, r.height - 2.4f);
            GUI.color = primary ? Color.white
                : (hovered ? CosmicCanvas.PanelSoft : new Color(1f, 1f, 1f, 0f));
            GUI.DrawTexture(inner, CosmicCanvas.Disc);
            GUI.color = prev;

            GUIStyle gs = DSGUIStylePool.Label(13, FontStyle.Bold, false, TextAnchor.MiddleCenter);
            Label(r, glyph, gs, primary ? CosmicCanvas.VoidDeep : CosmicCanvas.Gold);

            bool clicked = Clicked(r);
            if (clicked && onClick != null) onClick();
            return clicked;
        }

        public static void SectionLabel(Rect r, string text)
        {
            GUIStyle s = DSGUIStylePool.Label(10, FontStyle.Normal, false, TextAnchor.MiddleLeft);
            float lh = DSGUIStylePool.LineH(10);
            CosmicCanvas.DrawVLine(new Rect(r.x, r.y + (r.height - lh) * 0.5f, 2f, lh), CosmicCanvas.GoldDim);
            Label(new Rect(r.x + UIScale.Px(8f), r.y + (r.height - lh) * 0.5f, Mathf.Max(UIScale.Px(20f), r.width - UIScale.Px(8f)), lh),
                text, s, CosmicCanvas.Muted);
        }
    }
}
