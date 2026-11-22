// ============================================================

using System.Collections.Generic;
using UnityEngine;

namespace Code.UI
{
    /// <summary>
    /// GUI样式池（指南铁律：OnGUI 内禁止 new GUIStyle，懒加载缓存一次）。
    /// 按 (fontSize|fontStyle|wordWrap|alignment) 分档缓存共享样式。
    /// 注意：样式不带 textColor（颜色一律用 GUI.color 设置），避免共享样式颜色污染。
    /// 仅允许在 OnGUI / Draw 绘制路径内调用（new GUIStyle 读 GUI.skin）。
    /// </summary>
    public static class DSGUIStylePool
    {
        private static readonly Dictionary<string, GUIStyle> _labelPool = new Dictionary<string, GUIStyle>();
        private static readonly Dictionary<string, GUIStyle> _buttonPool = new Dictionary<string, GUIStyle>();

        /// <summary>v0.26.42：整窗用 GUI.matrix 缩放时置 true——文字不再叠加字号倍率（避免二次放大）</summary>
        public static bool SuppressFontScale;
        private static GUIStyle _box;
        private static bool _boxCached;

        public static GUIStyle Label(int fontSize, FontStyle fontStyle = FontStyle.Normal,
            bool wordWrap = true, TextAnchor alignment = TextAnchor.UpperLeft)
        {
            // v0.26.29：模组设置里的字体倍率（1.0~5.0×），按倍率后的字号做缓存键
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
                    // v0.59.16：固定 rect 高度普遍按 1.0 倍字号写死，字体倍率调大后会被上下裁切；
                    // 统一改为允许溢出绘制（宁可压到相邻元素，也不吃掉笔画）。
                    clipping = TextClipping.Overflow
                };
                // 只清掉排版内边距，避免 skin 默认 padding 把可绘区再压小一圈
                style.padding = new RectOffset(0, 0, 0, 0);
                style.margin = new RectOffset(0, 0, 0, 0);
                _labelPool[key] = style;
            }
            return style;
        }

        public static GUIStyle Button(int fontSize, FontStyle fontStyle = FontStyle.Normal)
        {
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

        /// <summary>按钮自适应行高：按缩放后字号 + 上下内边距给保底高度，替代写死的 22/24/26/28。</summary>
        public static float BtnHeight(int baseFont, float pad = 10f)
        {
            int fs = SuppressFontScale ? baseFont : Code.Core.GeneCultivationConfig.ScaleFont(baseFont);
            return fs + pad;
        }

        /// <summary>
        /// v0.59.16：单行文字实际占高（含行距）。所有「固定高度 rect + 文字」的地方都应该用它算高度，
        /// 不要再写死 12/14/16/18——字体倍率放大后写死高度就是上下截断的直接原因。
        /// </summary>
        public static float LineH(int baseFont)
        {
            int fs = SuppressFontScale ? baseFont : Code.Core.GeneCultivationConfig.ScaleFont(baseFont);
            return Mathf.Ceil(fs * 1.45f) + 1f;
        }

        /// <summary>v0.59.16：在固定 rect 内按「实测高度」给文字留够空间（高度不足时向下扩展）。</summary>
        public static Rect Fit(Rect r, string text, GUIStyle style)
        {
            if (string.IsNullOrEmpty(text) || style == null) return r;
            float h = DSUIText.Height(text, style, r.width);
            return new Rect(r.x, r.y, r.width, Mathf.Max(r.height, h + 2f));
        }

        /// <summary>固定窄按钮宽度随字体倍率缩放，替代写死的 60/70/80/100。</summary>
        public static float BtnWidth(float baseWidth)
        {
            float s = SuppressFontScale ? 1f : Mathf.Clamp(Code.Core.GeneCultivationConfig.UiFontScale, 1f, Code.Core.GeneCultivationConfig.MaxFontScale);
            return baseWidth * s;
        }

        /// <summary>box 样式（皮肤默认，不改任何属性）</summary>
        public static GUIStyle Box()
        {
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

    /// <summary>
    /// GUI辅助工具类
    /// 提供统一的彩色标签、标题、分隔线等绘制方法
    /// </summary>
    public static class DSGUIHelper
    {
        /// <summary>
        /// 绘制彩色标签
        /// </summary>
        /// <param name="text">文本内容</param>
        /// <param name="color">文本颜色</param>
        /// <param name="fontSize">字体大小</param>
        /// <param name="fontStyle">字体样式</param>
        /// <param name="options">布局选项</param>
        public static void ColoredLabel(string text, Color color, int fontSize = 12, FontStyle fontStyle = FontStyle.Normal, params GUILayoutOption[] options)
        {
            Color originalColor = GUI.color;
            GUI.color = color;
            GUILayout.Label(text, DSGUIStylePool.Label(fontSize, fontStyle, true), options);
            GUI.color = originalColor;
        }

        /// <summary>
        /// 绘制标题
        /// </summary>
        /// <param name="text">标题文本</param>
        /// <param name="fontSize">字体大小</param>
        public static void Title(string text, int fontSize = 16)
        {
            Color originalColor = GUI.color;
            GUI.color = DSUITheme.TitleText; // 柔和米白
            GUILayout.Label(text, DSGUIStylePool.Label(fontSize, FontStyle.Bold, true, TextAnchor.MiddleCenter), GUILayout.ExpandWidth(true));   // v0.26.41：标题允许换行，窄栏大字不再横向裁切
            GUI.color = originalColor;
        }

        /// <summary>
        /// 绘制分隔线
        /// </summary>
        public static void Separator()
        {
            Color originalColor = GUI.color;
            GUI.color = DSUITheme.Separator;
            GUILayout.Box("", GUILayout.ExpandWidth(true), GUILayout.Height(1));
            GUI.color = originalColor;
        }

    }

    /// <summary>
    /// GUI皮肤注入器
    /// 用于在using块中临时修改GUI皮肤的字体大小，自动恢复
    /// </summary>
    public class DSGUISkinInjector : System.IDisposable
    {
        private readonly int _originalFontSize;
        private readonly GUIStyle _originalLabelStyle;
        private readonly GUIStyle _originalButtonStyle;
        private bool _disposed;

        private DSGUISkinInjector(int fontSize)
        {
            // v0.26.29：皮肤注入同样吃字体倍率
            fontSize = Code.Core.GeneCultivationConfig.ScaleFont(fontSize);
            _originalFontSize = GUI.skin.label.fontSize;
            _originalLabelStyle = new GUIStyle(GUI.skin.label);
            _originalButtonStyle = new GUIStyle(GUI.skin.button);

            GUI.skin.label.fontSize = fontSize;
            GUI.skin.button.fontSize = fontSize;
            GUI.skin.button.alignment = TextAnchor.MiddleCenter;
            GUI.skin.button.wordWrap = true;
            GUI.skin.button.padding = new RectOffset(6, 6, 3, 3);
            if (GUI.skin.box != null) GUI.skin.box.fontSize = fontSize;
            if (GUI.skin.toggle != null) GUI.skin.toggle.fontSize = fontSize;
        }

        /// <summary>
        /// 注入字体大小
        /// </summary>
        /// <param name="fontSize">临时字体大小</param>
        /// <returns>注入器对象，用于using块自动恢复</returns>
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
        }
    }
    /// <summary>
    /// v0.34.6：兼容层。0.33.10+ 的窗口代码写作 DSGUISkinHelper.SuppressFontScale，
    /// 实际开关仍在 DSGUIStylePool 上（未被提交的版本里该类被改名）。这里做属性转发，行为完全一致。
    /// </summary>
    public static class DSGUISkinHelper
    {
        public static bool SuppressFontScale
        {
            get { return DSGUIStylePool.SuppressFontScale; }
            set { DSGUIStylePool.SuppressFontScale = value; }
        }

        /// <summary>
        /// v0.59.16：给自建样式批量开「允许溢出」。字体倍率调大后，写死高度的 rect 会把
        /// 中文笔画上下切掉；开启后宁可压到相邻元素也不丢字。自建样式的窗口在初始化末尾调一次即可。
        /// </summary>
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
