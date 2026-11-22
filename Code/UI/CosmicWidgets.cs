// ============================================================
// 文件: CosmicWidgets.cs
// 职责: 星海组合部件层——品牌带、节点链、图标轨、玻璃卡行、阶位节点、底部信息条
// 说明: 只接收数据与回调，不查询任何业务状态；页面负责取数、坐标与事件分发。
//       依赖 CosmicCanvas 提供色板/纹理/基础绘制，保证两个窗口视觉同源。
// v0.59.16：所有文字 rect 高度改用 DSGUIStylePool.LineH 计算（不再写死 12/14/16），
//           配合样式池的 TextClipping.Overflow，字体倍率放大后不再上下/左右截断。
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

        /// <summary>供页面复用的衬线标题样式（字号按模组字体倍率缩放）。</summary>
        private static GUIStyle _panelStyle;

        /// <summary>
        /// v0.59.22：星海玻璃面板的容器样式——给 GUILayout.BeginVertical(PanelStyle()) 用。
        /// 替换 Unity 默认 "box"（深灰方角 + 默认内边距），让流式页签与阶位图鉴同一套观感。
        /// </summary>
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

        // ============================================================
        //  v0.59.24 胶囊按钮（自绘，不用 GUIStyle 背景）
        //  为什么不用 GUIStyle + 九段切片：切片的 border 会吃掉文字可用高度，
        //  且 padding 是固定像素，字号一变（或中英文长度不同）就得手调按钮宽度——
        //  之前满页的 BtnWidth(60/70/80/100) 就是这么来的。自绘之后：
        //  宽 = 文字实测 + 内边距（内边距按倍率），高 = 行高 + 内边距，全程自适应。
        // ============================================================

        /// <summary>胶囊按钮的内容宽度：文字实测 + 左右内边距（均随字体倍率）。</summary>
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

        /// <summary>胶囊按钮的高度：行高 + 上下内边距，且不小于设计最小高。</summary>
        public static float PillH(int font)
        {
            return Mathf.Max(UIScale.Px(22f), DSGUIStylePool.LineH(Mathf.Max(8, font)) + UIScale.Px(4f));
        }

        /// <summary>
        /// 自绘胶囊按钮：圆角 = 高度的一半（真胶囊），三态由填充/描边/文字色区分。
        /// 返回是否被点击——调用方自己决定做什么，不做回调闭包（OnGUI 每帧零分配）。
        /// </summary>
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
            Label(new Rect(r.x + UIScale.Px(6f), r.y, Mathf.Max(8f, r.width - UIScale.Px(12f)), r.height), text, st,
                primary ? CosmicCanvas.GoldBright : (hovered ? CosmicCanvas.Text : CosmicCanvas.Body));

            return Clicked(r);
        }

        /// <summary>
        /// v0.59.22：页签内的区块标题——左金色竖条 + 加粗标题。
        /// 替换原来直接甩一行 ColoredLabel 的做法（没有层级，看久了所有行都是一个重量）。
        /// </summary>
        public static void BlockTitle(Rect r, string text, Color c)
        {
            GUIStyle s = DSGUIStylePool.Label(13, FontStyle.Bold, false, TextAnchor.MiddleLeft);
            float lh = DSGUIStylePool.LineH(13);
            CosmicCanvas.DrawVLine(new Rect(r.x, r.y + (r.height - lh) * 0.5f, 2f, lh), c);
            Label(new Rect(r.x + UIScale.Px(10f), r.y, Mathf.Max(20f, r.width - UIScale.Px(10f)), r.height), text, s, c);
        }

        /// <summary>
        /// v0.59.22：列表卡行（圆角玻璃 + 左侧竖条）。超能图鉴等页签原来是无圆角纯色块 + 方角描边。
        /// </summary>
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
            // v0.59.25：字体倍率适配检测——每个调用点只测一次，超限写一条 [UI-LAYOUT] 日志
            Code.UI.UiLayoutAudit.Check(r, style, text, file, line);
            Color prev = GUI.color;
            GUI.color = c;
            GUI.Label(r, text, style);
            GUI.color = prev;
        }

        /// <summary>
        /// 按可用宽度选字号：中文按全角估算（font × 1.05 × 字数），不够就降档；
        /// 避免窄轨（如排行榜 96px 导航）在字体倍率放大后横向溢出或截断。
        /// </summary>
        private static GUIStyle FitLabel(int font, FontStyle fs, TextAnchor anchor, string text, float maxW)
        {
            if (string.IsNullOrEmpty(text) || maxW <= 4f) return DSGUIStylePool.Label(font, fs, false, anchor);
            float need = font * 1.05f * text.Length;
            if (need <= maxW) return DSGUIStylePool.Label(font, fs, false, anchor);
            int f = Mathf.Clamp(Mathf.FloorToInt(font * maxW / need), 8, font);
            return DSGUIStylePool.Label(f, fs, false, anchor);
        }

        // ============================================================
        //  品牌带：左侧菱形标记 + 双行标题，右侧状态代号 + 圆形关闭
        // ============================================================
        public static void BrandBar(Rect r, string eyebrow, string title, string rightTop, string rightBottom, Action onClose)
        {
            // 底边：发丝线 + 中央菱形
            CosmicCanvas.DrawHairlineWithDiamond(new Rect(r.x + 16f, r.yMax - 1f, r.width - 32f, 1f),
                CosmicCanvas.Hairline, 5f);

            // 左侧竖向金色短标记（品牌带签名）
            CosmicCanvas.DrawVLine(new Rect(r.x + 12f, r.y + r.height * 0.26f, 2f, r.height * 0.48f), CosmicCanvas.Gold);

            Rect mark = new Rect(r.x + UIScale.Px(24f), r.y + (r.height - UIScale.Px(16f)) * 0.5f, UIScale.Px(16f), UIScale.Px(16f));
            CosmicCanvas.DrawDiamondGlow(mark, CosmicCanvas.Gold,
                new Color(CosmicCanvas.Gold.r, CosmicCanvas.Gold.g, CosmicCanvas.Gold.b, 0.20f));
            CosmicCanvas.DrawDiamond(new Rect(mark.center.x - 3f, mark.center.y - 3f, 6f, 6f), CosmicCanvas.VoidDeep);

            float tx = mark.xMax + UIScale.Px(12f);
            GUIStyle es = DSGUIStylePool.Label(10, FontStyle.Normal, false, TextAnchor.MiddleLeft);
            GUIStyle ts = Serif(17, TextAnchor.MiddleLeft);
            float eh = DSGUIStylePool.LineH(10);
            float th = Mathf.Max(DSGUIStylePool.LineH(17), r.height * 0.5f);
            float total = eh + th;
            float y0 = r.y + (r.height - total) * 0.5f;
            Label(new Rect(tx, y0, r.width * 0.55f, eh), eyebrow, es, CosmicCanvas.Muted);
            Label(new Rect(tx, y0 + eh, r.width * 0.55f, th), title, ts, CosmicCanvas.GoldBright);

            float bx = r.xMax - 40f;
            if (onClose != null)
            {
                RoundButton(new Rect(bx, r.y + (r.height - 28f) * 0.5f, 28f, 28f), "×", false, onClose);
                bx -= 40f;
            }
            if (!string.IsNullOrEmpty(rightTop) || !string.IsNullOrEmpty(rightBottom))
            {
                GUIStyle rs = DSGUIStylePool.Label(10, FontStyle.Normal, false, TextAnchor.MiddleRight);
                GUIStyle rb = DSGUIStylePool.Label(10, FontStyle.Bold, false, TextAnchor.MiddleRight);
                float rw = Mathf.Max(90f, bx - (tx + r.width * 0.55f) + 40f);
                float lh = DSGUIStylePool.LineH(10);
                Label(new Rect(bx - rw, r.y + r.height * 0.5f - lh - 1f, rw, lh), rightTop, rs, CosmicCanvas.Muted);
                Label(new Rect(bx - rw, r.y + r.height * 0.5f + 1f, rw, lh), rightBottom, rb, CosmicCanvas.GoldDim);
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

        // ============================================================
        //  图标轨单项：菱形 + 中文 + 英文代号，选中金色左线
        // ============================================================
        public static bool NavItem(Rect r, NavEntry entry, bool active, int index, Action onClick)
        {
            bool hovered = Hover(r);

            if (active)
            {
                // 选中：上方 1px 金线 + 玻璃底 + 左侧 3px 竖条
                Color prev = GUI.color;
                GUI.color = CosmicCanvas.PanelActive;
                GUI.DrawTexture(new Rect(r.x + 6f, r.y + 2f, r.width - 6f, r.height - 4f), CosmicCanvas.White);
                GUI.color = prev;
                CosmicCanvas.DrawHLine(new Rect(r.x + 6f, r.y + 2f, r.width - 6f, 1f), CosmicCanvas.HairlineLit);
                CosmicCanvas.DrawVLine(new Rect(r.x + 6f, r.y + 2f, 3f, r.height - 4f), CosmicCanvas.Gold);
            }
            else if (hovered)
            {
                Color prev = GUI.color;
                GUI.color = new Color(1f, 1f, 1f, 0.045f);
                GUI.DrawTexture(new Rect(r.x + 6f, r.y + 2f, r.width - 6f, r.height - 4f), CosmicCanvas.White);
                GUI.color = prev;
            }

            Rect mark = new Rect(r.x + UIScale.Px(18f), r.y + r.height * 0.5f - UIScale.Px(5f), UIScale.Px(10f), UIScale.Px(10f));
            if (active) CosmicCanvas.DrawDiamondGlow(mark, CosmicCanvas.Gold,
                new Color(CosmicCanvas.Gold.r, CosmicCanvas.Gold.g, CosmicCanvas.Gold.b, 0.26f));
            else CosmicCanvas.DrawDiamondOutline(mark, CosmicCanvas.GoldDim, 1f);

            GUIStyle cs = DSGUIStylePool.Label(9, FontStyle.Normal, false, TextAnchor.MiddleLeft);
            float lh = DSGUIStylePool.LineH(13);
            float ch = DSGUIStylePool.LineH(9);
            float total = lh + ch + 2f;
            float ty = r.y + (r.height - total) * 0.5f;

            bool showIndex = index >= 0 && r.width >= UIScale.Px(112f);
            float tx = mark.xMax + UIScale.Px(10f);
            float tw = Mathf.Max(24f, r.xMax - tx - (showIndex ? UIScale.Px(26f) : UIScale.Px(6f)));
            Label(new Rect(tx, ty, tw, lh), entry.Label,
                FitLabel(13, active ? FontStyle.Bold : FontStyle.Normal, TextAnchor.MiddleLeft, entry.Label, tw),
                active ? CosmicCanvas.GoldBright : (hovered ? CosmicCanvas.Body : CosmicCanvas.Muted));
            Label(new Rect(tx, ty + lh + 2f, tw, ch), entry.Code, cs,
                active ? CosmicCanvas.GoldDim : CosmicCanvas.Muted);

            // 右侧序号（01…06），小字弱化，形成"档案编号"感；窄轨不画
            if (showIndex)
            {
                GUIStyle isx = DSGUIStylePool.Label(9, FontStyle.Normal, false, TextAnchor.MiddleRight);
                Label(new Rect(r.xMax - UIScale.Px(26f), ty, UIScale.Px(20f), ch), (index + 1).ToString("00"), isx,
                    active ? CosmicCanvas.GoldDim : CosmicCanvas.Muted);
            }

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
                : top3 ? new Color(0.98f, 0.90f, 0.69f, 0.30f)
                : CosmicCanvas.Hairline;
            Color fill = active ? CosmicCanvas.PanelActive : CosmicCanvas.Panel;
            CosmicCanvas.DrawGlass(r, fill, border, 8f, 1f);
            if (active) CosmicCanvas.DrawVLine(new Rect(r.x + 1f, r.y + 9f, 2f, r.height - 18f), CosmicCanvas.Gold);

            float padL = UIScale.Px(10f);
            int idxFont = Mathf.Clamp(Mathf.RoundToInt(22f * UIScale.Factor), 12, 60);
            GUIStyle istyle = Serif(idxFont, TextAnchor.MiddleLeft);
            float idxW = Mathf.Max(UIScale.Px(36f), idxFont * 1.6f);
            Rect idx = new Rect(r.x + padL, r.y + 4f, idxW, r.height - 8f);
            Label(idx, index, istyle, indexColor);

            float tx = idx.xMax + 4f;
            // 数值胶囊按文字实际宽度算（含"战力 "前缀），避免长文本被压缩截断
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
            float vh = Mathf.Min(r.height - 16f, Mathf.Max(DSGUIStylePool.LineH(11) + 6f, 22f));
            Rect vr = new Rect(r.xMax - vw - padL, r.y + (r.height - 6f - vh) * 0.5f, vw, vh);
            Color vFill = active ? CosmicCanvas.Gold : CosmicCanvas.PanelSoft;
            Color vText = active ? CosmicCanvas.VoidDeep : CosmicCanvas.Gold;
            CosmicCanvas.DrawGlass(vr, vFill, active ? CosmicCanvas.Gold : CosmicCanvas.Hairline, 5f, 1f);
            Label(vr, value, vs, vText);

            ProgressTrack(new Rect(r.x + padL, r.yMax - 5f, r.width - padL * 2f, 2f), progress, accent);

            if (Clicked(r)) return true;
            return false;
        }

        // ============================================================
        //  进度轨：暗槽 + 亮填充 + 末端小菱形
        // ============================================================
        public static void ProgressTrack(Rect r, float ratio, Color accent)
        {
            ratio = Mathf.Clamp01(ratio);
            Color prev = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, 0.055f);
            GUI.DrawTexture(r, CosmicCanvas.White);
            float w = Mathf.Max(3f, r.width * ratio);
            GUI.color = new Color(accent.r, accent.g, accent.b, 0.9f);
            GUI.DrawTexture(new Rect(r.x, r.y, w, r.height), CosmicCanvas.White);
            GUI.color = prev;
            if (ratio > 0.01f && r.height >= 2f)
                CosmicCanvas.DrawDiamond(new Rect(r.x + w - 3f, r.center.y - 3f, 6f, 6f), CosmicCanvas.GoldBright);
        }

        // ============================================================
        //  阶位节点：纵向脊线 + 菱形 + 阶名/状态；选中玻璃底
        //  高度自适应：>=54 三行；40~54 两行；<40 单行，保证任何窗口高度都不截断
        // ============================================================
        public static bool StageNode(Rect r, string tierText, string name, string state,
            bool unlocked, bool active, bool first, bool last, Color accent)
        {
            float cx = r.x + UIScale.Px(17f);
            float cy = r.y + r.height * 0.5f;

            if (active)
            {
                Rect card = new Rect(r.x + 6f, r.y + 1f, r.width - 8f, r.height - 2f);
                // 选中卡：金褐底 + 低对比发丝边（原来用 HairlineLit 0.65，整条边框太抢眼）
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

            float tx = cx + UIScale.Px(16f);
            float tw = Mathf.Max(50f, r.xMax - tx - UIScale.Px(12f));

            GUIStyle ts = DSGUIStylePool.Label(10, FontStyle.Normal, false, TextAnchor.MiddleLeft);
            GUIStyle ns = FitLabel(active ? 16 : 14, active ? FontStyle.Bold : FontStyle.Normal,
                TextAnchor.MiddleLeft, name, tw);
            GUIStyle ss = DSGUIStylePool.Label(11, FontStyle.Normal, false, TextAnchor.MiddleRight);
            float th = DSGUIStylePool.LineH(10);
            float nh = DSGUIStylePool.LineH(active ? 16 : 14);
            float sh = DSGUIStylePool.LineH(11);

            if (r.height >= 54f)
            {
                // 三行：编号 / 阶名 / 状态左对齐
                float total = th + nh + sh;
                float ty = r.y + (r.height - total) * 0.5f;
                Label(new Rect(tx, ty, tw, th), tierText, ts, unlocked ? CosmicCanvas.GoldDim : CosmicCanvas.Muted);
                Label(new Rect(tx, ty + th, tw, nh), name, ns,
                    active ? CosmicCanvas.GoldBright : (unlocked ? CosmicCanvas.Text : CosmicCanvas.Muted));
                Label(new Rect(tx, ty + th + nh, tw, sh), state, DSGUIStylePool.Label(11, FontStyle.Normal, false, TextAnchor.MiddleLeft),
                    active ? CosmicCanvas.GoldDim : CosmicCanvas.Muted);
            }
            else if (r.height >= 40f)
            {
                // 两行：阶名 / 编号 + 状态右对齐
                float total = nh + th;
                float ty = r.y + (r.height - total) * 0.5f;
                Label(new Rect(tx, ty, tw, nh), name, ns,
                    active ? CosmicCanvas.GoldBright : (unlocked ? CosmicCanvas.Text : CosmicCanvas.Muted));
                Label(new Rect(tx, ty + nh, tw * 0.55f, th), tierText, ts, unlocked ? CosmicCanvas.GoldDim : CosmicCanvas.Muted);
                Label(new Rect(tx + tw * 0.45f, ty + nh, tw * 0.55f, th), state, ss,
                    unlocked ? CosmicCanvas.GoldDim : CosmicCanvas.Muted);
            }
            else
            {
                // 单行：阶名 + 状态右对齐
                Label(new Rect(tx, r.y, tw * 0.7f, r.height), name, ns,
                    active ? CosmicCanvas.GoldBright : (unlocked ? CosmicCanvas.Text : CosmicCanvas.Muted));
                Label(new Rect(tx + tw * 0.6f, r.y, tw * 0.4f, r.height), state, ss,
                    unlocked ? CosmicCanvas.GoldDim : CosmicCanvas.Muted);
            }

            if (active && r.height >= 54f)
            {
                // 当前阶右侧刻度块（非文字，避免与状态行打架）
                CosmicCanvas.DrawVLine(new Rect(r.xMax - 9f, r.y + 10f, 2f, r.height - 20f), CosmicCanvas.Gold);
            }

            if (Clicked(r)) return true;
            return false;
        }

        // ============================================================
        //  属性行：左标签 + 右金色数值（中栏详情用）
        // ============================================================
        public static void StatRow(Rect r, string label, string value, Color accent)
        {
            GUIStyle ls = DSGUIStylePool.Label(11, FontStyle.Normal, false, TextAnchor.MiddleLeft);
            GUIStyle vs = DSGUIStylePool.Label(12, FontStyle.Bold, false, TextAnchor.MiddleRight);
            Label(new Rect(r.x, r.y, r.width * 0.55f, r.height), label, ls, CosmicCanvas.Muted);
            Label(new Rect(r.x + r.width * 0.45f, r.y, r.width * 0.55f, r.height), value, vs, accent);
            CosmicCanvas.DrawHLine(new Rect(r.x, r.yMax - 1f, r.width, 1f), new Color(1f, 1f, 1f, 0.05f));
        }

        // ============================================================
        //  底部信息条：左数据 + 右圆形按钮
        // ============================================================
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

            float btn = Mathf.Max(24f, DSGUIStylePool.LineH(13) + UIScale.Px(8f));
            float bx = r.xMax - btn - UIScale.Px(8f);
            if (onClose != null)
            {
                RoundButton(new Rect(bx, r.y + (r.height - btn) * 0.5f, btn, btn), "×", true, onClose);
                bx -= btn + UIScale.Px(8f);
            }
            if (onRefresh != null)
                RoundButton(new Rect(bx, r.y + (r.height - 24f) * 0.5f, 24f, 24f), "↻", false, onRefresh);
        }

        // ============================================================
        //  圆形按钮：主按钮金底深字，次按钮透明金边
        // ============================================================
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

        /// <summary>小节头：左侧 6px 金色短竖条 + 全大写副标。</summary>
        public static void SectionLabel(Rect r, string text)
        {
            GUIStyle s = DSGUIStylePool.Label(10, FontStyle.Normal, false, TextAnchor.MiddleLeft);
            float lh = DSGUIStylePool.LineH(10);
            CosmicCanvas.DrawVLine(new Rect(r.x, r.y + (r.height - lh) * 0.5f, 2f, lh), CosmicCanvas.GoldDim);
            Label(new Rect(r.x + 8f, r.y + (r.height - lh) * 0.5f, Mathf.Max(20f, r.width - 8f), lh),
                text, s, CosmicCanvas.Muted);
        }
    }
}
