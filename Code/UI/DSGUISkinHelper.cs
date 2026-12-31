
using System.Collections.Generic;
using UnityEngine;

namespace Code.UI
{
    public static class DSGUIStylePool
    {
        private static readonly Dictionary<string, GUIStyle> _labelPool = new Dictionary<string, GUIStyle>();
        private static readonly Dictionary<string, GUIStyle> _buttonPool = new Dictionary<string, GUIStyle>();

        public static bool SuppressFontScale;
        private static GUIStyle _box;
        private static bool _boxCached;
        private static float _cachedScale = -999f;

        /// <summary>字号系数变化时让缓存的 GUIStyle 失效重建（只在变化那一帧清空，不会每帧刷新）。</summary>
        public static void Invalidate()
        {
            _cachedScale = -999f;
        }

        private static void EnsureScale()
        {
            float s = SuppressFontScale ? -1f : Mathf.Clamp(Code.Core.GeneCultivationConfig.UiFontScale, 1f, Code.Core.GeneCultivationConfig.MaxFontScale);
            if (Mathf.Abs(_cachedScale - s) > 0.0005f)
            {
                _cachedScale = s;
                _labelPool.Clear();
                _buttonPool.Clear();
                _boxCached = false;
                _box = null;
            }
        }

        /// <summary>直接按像素字号取缓存样式（不再套用一个字号系数）；供已自行乘过缩放的调用方使用。</summary>
        public static GUIStyle LabelExact(int pixelSize, FontStyle fontStyle = FontStyle.Normal,
            bool wordWrap = true, TextAnchor alignment = TextAnchor.UpperLeft)
        {
            EnsureScale();
            if (pixelSize < 1) pixelSize = 1;
            string key = "x" + pixelSize + "|" + (int)fontStyle + "|" + (wordWrap ? 1 : 0) + "|" + (int)alignment;
            GUIStyle style;
            if (!_labelPool.TryGetValue(key, out style))
            {
                style = new GUIStyle(GUI.skin.label)
                {
                    fontSize = pixelSize,
                    fontStyle = fontStyle,
                    wordWrap = wordWrap,
                    alignment = alignment,
                    clipping = TextClipping.Overflow
                };
                style.padding = new RectOffset(0, 0, 0, 0);
                style.margin = new RectOffset(0, 0, 0, 0);
                _labelPool[key] = style;
            }
            return style;
        }

        public static GUIStyle Label(int fontSize, FontStyle fontStyle = FontStyle.Normal,
            bool wordWrap = true, TextAnchor alignment = TextAnchor.UpperLeft)
        {
            EnsureScale();
            if (!SuppressFontScale) fontSize = Code.Core.GeneCultivationConfig.ScaleFont(fontSize);
            string key = fontSize + "|" + (int)fontStyle + "|" + (wordWrap ? 1 : 0) + "|" + (int)alignment;
            GUIStyle style;
            if (!_labelPool.TryGetValue(key, out style))
            {
                style = new GUIStyle(GUI.skin.label)
                {
                    fontSize = fontSize,
                    fontStyle = fontStyle,
                    wordWrap = wordWrap,
                    alignment = alignment,
                    clipping = TextClipping.Overflow
                };
                style.padding = new RectOffset(0, 0, 0, 0);
                style.margin = new RectOffset(0, 0, 0, 0);
                _labelPool[key] = style;
            }
            return style;
        }

        /// <summary>
        /// 富文本版标签样式（含 &lt;b&gt; 等标记的文案）：与 <see cref="Label"/> 同一套字号缩放，
        /// 但 richText 写进缓存键，不去改池里共享实例的属性（改共享实例会污染同字号的所有标签）。
        /// </summary>
        public static GUIStyle LabelRich(int fontSize, FontStyle fontStyle = FontStyle.Normal,
            bool wordWrap = false, TextAnchor alignment = TextAnchor.MiddleLeft)
        {
            EnsureScale();
            if (!SuppressFontScale) fontSize = Code.Core.GeneCultivationConfig.ScaleFont(fontSize);
            string key = "r" + fontSize + "|" + (int)fontStyle + "|" + (wordWrap ? 1 : 0) + "|" + (int)alignment;
            GUIStyle style;
            if (!_labelPool.TryGetValue(key, out style))
            {
                style = new GUIStyle(GUI.skin.label)
                {
                    fontSize = fontSize,
                    fontStyle = fontStyle,
                    wordWrap = wordWrap,
                    alignment = alignment,
                    richText = true,
                    clipping = TextClipping.Overflow
                };
                style.padding = new RectOffset(0, 0, 0, 0);
                style.margin = new RectOffset(0, 0, 0, 0);
                _labelPool[key] = style;
            }
            return style;
        }

        /// <summary>
        /// 带前景色的标签样式（颜色进缓存键）：与 <see cref="Label"/> 同一套字号缩放与底色继承；
        /// 不同前景色各存一份，共享实例上不回改颜色（避免污染同字号其它标签）。
        /// 池随 <see cref="EnsureScale"/> 字号倍率变化整池清空重建，颜色键只在当前倍率内有效。
        /// </summary>
        public static GUIStyle LabelColored(int fontSize, FontStyle fontStyle, TextAnchor alignment,
            Color color, bool wordWrap = true)
        {
            EnsureScale();
            if (!SuppressFontScale) fontSize = Code.Core.GeneCultivationConfig.ScaleFont(fontSize);
            string key = "c" + fontSize + "|" + (int)fontStyle + "|" + (wordWrap ? 1 : 0) + "|" + (int)alignment + "|" + ColorKey(color);
            GUIStyle style;
            if (!_labelPool.TryGetValue(key, out style))
            {
                style = new GUIStyle(GUI.skin.label)
                {
                    fontSize = fontSize,
                    fontStyle = fontStyle,
                    wordWrap = wordWrap,
                    alignment = alignment,
                    clipping = TextClipping.Overflow
                };
                style.normal.textColor = color;
                style.padding = new RectOffset(0, 0, 0, 0);
                style.margin = new RectOffset(0, 0, 0, 0);
                _labelPool[key] = style;
            }
            return style;
        }

        private static int ColorKey(Color c)
        {
            return ((int)(c.a * 255f) << 24)
                 | ((int)(c.r * 255f) << 16)
                 | ((int)(c.g * 255f) << 8)
                 | (int)(c.b * 255f);
        }

        public static GUIStyle Button(int fontSize, FontStyle fontStyle = FontStyle.Normal)
        {
            EnsureScale();
            if (!SuppressFontScale) fontSize = Code.Core.GeneCultivationConfig.ScaleFont(fontSize);
            string key = fontSize + "|" + (int)fontStyle;
            GUIStyle style;
            if (!_buttonPool.TryGetValue(key, out style))
            {
                style = new GUIStyle(GUI.skin.button)
                {
                    fontSize = fontSize,
                    fontStyle = fontStyle,
                    alignment = TextAnchor.MiddleCenter,
                    wordWrap = true,
                    padding = new RectOffset(6, 6, 3, 3)
                };
                StyleButton(style);
                _buttonPool[key] = style;
            }
            return style;
        }

        internal static void StyleButton(GUIStyle style)
        {
            style.border = new RectOffset(6, 6, 6, 6);
            style.normal.background = DSUITheme.ButtonNormalTexture;
            style.normal.textColor = DSUITheme.BodyText;
            style.hover.background = style.focused.background = DSUITheme.ButtonHoverTexture;
            style.hover.textColor = style.focused.textColor = DSUITheme.TitleText;
            style.active.background = DSUITheme.ButtonActiveTexture;
            style.active.textColor = DSUITheme.AccentGold;
        }

        public static float BtnHeight(int baseFont, float pad = 10f)
        {
            int fs = SuppressFontScale ? baseFont : Code.Core.GeneCultivationConfig.ScaleFont(baseFont);
            return fs + pad;
        }

        public static float LineH(int baseFont)
        {
            int fs = SuppressFontScale ? baseFont : Code.Core.GeneCultivationConfig.ScaleFont(baseFont);
            return Mathf.Ceil(fs * 1.45f) + 1f;
        }

        public static Rect Fit(Rect r, string text, GUIStyle style)
        {
            if (string.IsNullOrEmpty(text) || style == null) return r;
            float h = DSUIText.Height(text, style, r.width);
            return new Rect(r.x, r.y, r.width, Mathf.Max(r.height, h + 2f));
        }

        public static float BtnWidth(float baseWidth)
        {
            float s = SuppressFontScale ? 1f : Mathf.Clamp(Code.Core.GeneCultivationConfig.UiFontScale, 1f, Code.Core.GeneCultivationConfig.MaxFontScale);
            return baseWidth * s;
        }

        public static GUIStyle Box()
        {
            EnsureScale();
            GUIStyle style;
            if (!_boxCached)
            {
                style = new GUIStyle(GUI.skin.box);
                _boxCached = true;
                _box = style;
            }
            return _box;
        }
    }

    public static class DSGUIHelper
    {
        public static void ColoredLabel(string text, Color color, int fontSize = 12, FontStyle fontStyle = FontStyle.Normal, params GUILayoutOption[] options)
        {
            Color originalColor = GUI.color;
            GUI.color = color;
            GUILayout.Label(text, DSGUIStylePool.Label(fontSize, fontStyle, true), options);
            GUI.color = originalColor;
        }

        public static void Title(string text, int fontSize = 16)
        {
            Color originalColor = GUI.color;
            GUI.color = DSUITheme.TitleText;
            GUILayout.Label(text, DSGUIStylePool.Label(fontSize, FontStyle.Bold, true, TextAnchor.MiddleCenter), GUILayout.ExpandWidth(true));
            GUI.color = originalColor;
        }

        public static void Separator()
        {
            Color originalColor = GUI.color;
            GUI.color = DSUITheme.Separator;
            Rect line = GUILayoutUtility.GetRect(1f, 1f, GUILayout.ExpandWidth(true));
            GUI.DrawTexture(line, Texture2D.whiteTexture);
            GUI.color = originalColor;
        }

    }

    public class DSGUISkinInjector : System.IDisposable
    {
        private readonly GUISkin _skin;
        private readonly GUIStyle _label, _button, _box, _toggle, _field;
        private bool _disposed;

        private DSGUISkinInjector(int fontSize)
        {
            fontSize = Code.Core.GeneCultivationConfig.ScaleFont(fontSize);
            _skin = GUI.skin;
            _label = _skin.label;
            _button = _skin.button;
            _box = _skin.box;
            _toggle = _skin.toggle;
            _field = _skin.textField;

            if (_cached == null || !_cached.Matches(this, fontSize))
                _cached = new WindowStyles(this, fontSize);
            _skin.label = _cached.Label;
            _skin.button = _cached.Button;
            _skin.box = _cached.Box;
            _skin.toggle = _cached.Toggle;
            _skin.textField = _cached.Field;
        }

        // Layout、输入和 Repaint 共享同一组副本。原皮肤或字号更换时重新生成。
        private static WindowStyles _cached;
        private sealed class WindowStyles
        {
            private readonly GUIStyle _label, _button, _box, _toggle, _field;
            internal readonly GUIStyle Label, Button, Box, Toggle, Field;

            internal bool Matches(DSGUISkinInjector source, int fontSize)
            {
                return Label.fontSize == fontSize && _label == source._label && _button == source._button
                    && _box == source._box && _toggle == source._toggle && _field == source._field
                    && Button.normal.background != null;
            }

            internal WindowStyles(DSGUISkinInjector source, int fontSize)
            {
                _label = source._label;
                _button = source._button;
                _box = source._box;
                _toggle = source._toggle;
                _field = source._field;
                Label = new GUIStyle(_label) { fontSize = fontSize };
                Toggle = new GUIStyle(_toggle) { fontSize = fontSize };
                Button = new GUIStyle(_button)
                {
                    fontSize = fontSize, alignment = TextAnchor.MiddleCenter,
                    wordWrap = true, padding = new RectOffset(6, 6, 3, 3)
                };
                DSGUIStylePool.StyleButton(Button);
                Field = new GUIStyle(_field) { fontSize = fontSize, border = new RectOffset(6, 6, 6, 6) };
                Field.normal.background = Field.hover.background = DSUITheme.InputBgTexture;
                Field.active.background = Field.focused.background = DSUITheme.ButtonHoverTexture;
                Field.normal.textColor = Field.hover.textColor = DSUITheme.BodyText;
                Field.active.textColor = Field.focused.textColor = DSUITheme.TitleText;
                Box = new GUIStyle(_box) { fontSize = fontSize, border = new RectOffset(12, 12, 12, 12) };
                Box.normal.background = CosmicCanvas.PanelTex;
                Box.normal.textColor = DSUITheme.BodyText;
            }
        }

        public static DSGUISkinInjector Inject(int fontSize)
        {
            return new DSGUISkinInjector(fontSize);
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            _skin.label = _label;
            _skin.button = _button;
            _skin.box = _box;
            _skin.toggle = _toggle;
            _skin.textField = _field;
        }
    }
    public static class DSGUISkinHelper
    {
        public static bool SuppressFontScale
        {
            get { return DSGUIStylePool.SuppressFontScale; }
            set { DSGUIStylePool.SuppressFontScale = value; DSGUIStylePool.Invalidate(); }
        }

        public static void AllowOverflow(params GUIStyle[] styles)
        {
            if (styles == null) return;
            for (int i = 0; i < styles.Length; i++)
            {
                if (styles[i] == null) continue;
                styles[i].clipping = TextClipping.Overflow;
            }
        }
    }
}
