// ============================================================
// 文件: AbilityTreeWindow.Theme.cs
// 职责: 墨韵黑白 + 红线高亮的局部色板与 GUIStyle 初始化
// 说明: 色板仅作用于超能树窗口，不改动全局 DSUITheme，避免影响其他面板
// ============================================================

using UnityEngine;

namespace Code.UI
{
    public partial class AbilityTreeWindow
    {
        /// <summary>窗口局部墨韵色板</summary>
        private static class Theme
        {
            public static readonly Color InkBg     = new Color(0.050f, 0.050f, 0.055f, 1.00f);
            public static readonly Color NavBg     = new Color(0.085f, 0.085f, 0.095f, 1.00f);
            public static readonly Color PanelBg   = new Color(0.175f, 0.175f, 0.185f, 1.00f);
            public static readonly Color PanelSoft = new Color(0.135f, 0.135f, 0.145f, 1.00f);
            public static readonly Color Border    = new Color(0.420f, 0.420f, 0.440f, 0.90f);
            public static readonly Color BorderDim = new Color(0.260f, 0.260f, 0.270f, 0.80f);
            public static readonly Color TitleText = new Color(0.930f, 0.910f, 0.860f, 1.00f);
            public static readonly Color BodyText  = new Color(0.820f, 0.820f, 0.800f, 1.00f);
            public static readonly Color DimText   = new Color(0.600f, 0.600f, 0.610f, 1.00f);
            public static readonly Color FaintText = new Color(0.500f, 0.500f, 0.510f, 1.00f);
            public static readonly Color AccentRed = new Color(0.820f, 0.240f, 0.220f, 1.00f);
            public static readonly Color LineGray  = new Color(0.420f, 0.420f, 0.440f, 0.80f);
        }

        private void InitStyles()
        {
            _nodeStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = 12, wordWrap = false };
            _nodeStyle.normal.textColor = Theme.BodyText;

            _titleStyle = new GUIStyle(GUI.skin.label) { fontSize = 18, fontStyle = FontStyle.Bold };
            _titleStyle.normal.textColor = Theme.TitleText;

            _bodyStyle = new GUIStyle(GUI.skin.label) { fontSize = 12, wordWrap = true };
            _bodyStyle.normal.textColor = Theme.BodyText;

            _smallStyle = new GUIStyle(GUI.skin.label) { fontSize = 11, wordWrap = true };
            _smallStyle.normal.textColor = Theme.DimText;

            _navTitleStyle = new GUIStyle(_smallStyle) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
            _navTitleStyle.normal.textColor = Theme.DimText;

            _navItemActive = new GUIStyle(_bodyStyle) { alignment = TextAnchor.MiddleLeft };
            _navItemActive.normal.textColor = Theme.TitleText;

            _navItemNormal = new GUIStyle(_bodyStyle) { alignment = TextAnchor.MiddleLeft };
            _navItemNormal.normal.textColor = Theme.BodyText;
        }
    }
}
