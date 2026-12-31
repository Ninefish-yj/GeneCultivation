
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
                _buttonPool[key] = style;
            }
            return style;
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
            GUILayout.Box("", GUILayout.ExpandWidth(true), GUILayout.Height(1));
            GUI.color = originalColor;
        }

    }

    public class DSGUISkinInjector : System.IDisposable
    {
        private readonly int _originalFontSize;
        private readonly GUIStyle _originalLabelStyle;
        private readonly GUIStyle _originalButtonStyle;
        private readonly GUIStyle _originalTextFieldStyle;
        private bool _disposed;

        private DSGUISkinInjector(int fontSize)
        {
            fontSize = Code.Core.GeneCultivationConfig.ScaleFont(fontSize);
            _originalFontSize = GUI.skin.label.fontSize;
            _originalLabelStyle = new GUIStyle(GUI.skin.label);
            _originalButtonStyle = new GUIStyle(GUI.skin.button);
            _originalTextFieldStyle = GUI.skin.textField != null ? new GUIStyle(GUI.skin.textField) : null;

            GUI.skin.label.fontSize = fontSize;
            GUI.skin.button.fontSize = fontSize;
            GUI.skin.button.alignment = TextAnchor.MiddleCenter;
            GUI.skin.button.wordWrap = true;
            GUI.skin.button.padding = new RectOffset(6, 6, 3, 3);
            if (GUI.skin.box != null) GUI.skin.box.fontSize = fontSize;
            if (GUI.skin.toggle != null) GUI.skin.toggle.fontSize = fontSize;
            // 输入框也算文本：不跟着放大就会出现"框拉高了、里面还是小字"（宗门名输入框就是这么露的）。
            if (GUI.skin.textField != null) GUI.skin.textField.fontSize = fontSize;
        }

        public static DSGUISkinInjector Inject(int fontSize)
        {
            return new DSGUISkinInjector(fontSize);
        }

        public void Dispose()
        {
            if (_disposed) return;
            _disposed = true;

            GUI.skin.label = _originalLabelStyle;
            GUI.skin.button = _originalButtonStyle;
            GUI.skin.label.fontSize = _originalFontSize;
            if (_originalTextFieldStyle != null) GUI.skin.textField = _originalTextFieldStyle;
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
