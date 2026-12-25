
using System.Collections.Generic;
using UnityEngine;

namespace Code.UI
{
    public partial class AbilityTreeWindow
    {
        private static class Theme
        {
            public static readonly Color InkBg     = new Color(0.050f, 0.050f, 0.054f, 0.97f);
            public static readonly Color NavBg     = new Color(0.050f, 0.050f, 0.054f, 1.00f);
            public static readonly Color PanelBg   = new Color(0.090f, 0.090f, 0.096f, 0.92f);
            public static readonly Color PanelSoft = new Color(0.075f, 0.075f, 0.080f, 0.90f);
            public static readonly Color Border    = new Color(0.300f, 0.300f, 0.315f, 0.70f);
            public static readonly Color BorderDim = new Color(0.170f, 0.170f, 0.180f, 0.65f);
            public static readonly Color TitleText = new Color(0.960f, 0.950f, 0.920f, 1.00f);
            public static readonly Color BodyText  = new Color(0.790f, 0.790f, 0.775f, 1.00f);
            public static readonly Color DimText   = new Color(0.520f, 0.520f, 0.530f, 1.00f);
            public static readonly Color FaintText = new Color(0.380f, 0.380f, 0.390f, 1.00f);
            public static readonly Color AccentRed = new Color(0.800f, 0.205f, 0.180f, 1.00f);
            public static readonly Color LineGray  = new Color(0.260f, 0.260f, 0.275f, 0.45f);
            public static readonly Color InkWater  = new Color(0.930f, 0.920f, 0.890f, 0.045f);
        }

        private static Font _artFont;
        private static bool _artFontTried;

        private static Font ArtFont()
        {
            if (_artFontTried) return _artFont;
            _artFontTried = true;
            try
            {
                _artFont = Font.CreateDynamicFontFromOSFont(new[]
                {
                    "STXingkai", "华文行楷", "STKaiti", "华文楷体",
                    "KaiTi", "楷体", "LiSu", "隶书"
                }, 40);
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("AbilityTreeWindow", __safeEx); _artFont = null; }
            return _artFont;
        }

        private float _styleScale = -1f;

        /// <summary>按缩放档缓存的节点文字样式（字号 = 基准字号 × 缩放），避免每帧新建 GUIStyle。</summary>
        private readonly Dictionary<string, GUIStyle> _scaledStyles = new Dictionary<string, GUIStyle>(24);

        /// <summary>取 <paramref name="pBase"/> 在目标像素字号下的副本；与基准字号相同则直接用基准样式。</summary>
        private GUIStyle ScaledStyle(string pKind, GUIStyle pBase, int pPx)
        {
            if (pBase == null) return null;
            int basePx = pBase.fontSize;
            if (pPx <= 0 || pPx == basePx) return pBase;
            string key = pKind + "|" + pPx;
            GUIStyle s;
            if (_scaledStyles.TryGetValue(key, out s)) return s;
            s = new GUIStyle(pBase) { fontSize = pPx };
            _scaledStyles[key] = s;
            return s;
        }

        private void InitStyles()
        {
            float sc = Code.Core.GeneCultivationConfig.UiFontScale;
            if (_nodeStyle != null && Mathf.Abs(_styleScale - sc) < 0.001f) return;
            _styleScale = sc;
            _scaledStyles.Clear();
            _nodeStyle = new GUIStyle(GUI.skin.label) { alignment = TextAnchor.MiddleCenter, fontSize = Code.Core.GeneCultivationConfig.ScaleFont(12), wordWrap = false };
            _nodeStyle.normal.textColor = Theme.BodyText;

            _titleStyle = new GUIStyle(GUI.skin.label) { fontSize = Code.Core.GeneCultivationConfig.ScaleFont(20), fontStyle = FontStyle.Bold };
            _titleStyle.normal.textColor = Theme.TitleText;

            _bodyStyle = new GUIStyle(GUI.skin.label) { fontSize = Code.Core.GeneCultivationConfig.ScaleFont(13), wordWrap = true };
            _bodyStyle.normal.textColor = Theme.BodyText;

            _smallStyle = new GUIStyle(GUI.skin.label) { fontSize = Code.Core.GeneCultivationConfig.ScaleFont(12), wordWrap = true };
            _smallStyle.normal.textColor = Theme.DimText;

            _navTitleStyle = new GUIStyle(_smallStyle) { fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
            _navTitleStyle.normal.textColor = Theme.DimText;

            _navItemActive = new GUIStyle(_bodyStyle) { alignment = TextAnchor.MiddleLeft };
            _navItemActive.normal.textColor = Theme.TitleText;

            _navItemNormal = new GUIStyle(_bodyStyle) { alignment = TextAnchor.MiddleLeft };
            _navItemNormal.normal.textColor = Theme.BodyText;

            _displayStyle = new GUIStyle(GUI.skin.label) { fontSize = Code.Core.GeneCultivationConfig.ScaleFont(30), fontStyle = FontStyle.Bold, wordWrap = false };
            _displayStyle.normal.textColor = Theme.TitleText;

            _kickerStyle = new GUIStyle(GUI.skin.label) { fontSize = Code.Core.GeneCultivationConfig.ScaleFont(10), fontStyle = FontStyle.Bold, wordWrap = false };
            _kickerStyle.normal.textColor = Theme.AccentRed;

            _indexStyle = new GUIStyle(GUI.skin.label) { fontSize = Code.Core.GeneCultivationConfig.ScaleFont(22), fontStyle = FontStyle.Bold, alignment = TextAnchor.UpperRight };
            _indexStyle.normal.textColor = Theme.FaintText;

            _watermarkStyle = new GUIStyle(GUI.skin.label) { fontSize = Code.Core.GeneCultivationConfig.ScaleFont(200), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleCenter };
            _watermarkStyle.normal.textColor = Color.white;

            _navMenuStyle = new GUIStyle(GUI.skin.label) { fontSize = Code.Core.GeneCultivationConfig.ScaleFont(24), fontStyle = FontStyle.Bold, alignment = TextAnchor.MiddleLeft };
            _navMenuStyle.normal.textColor = Theme.TitleText;

            _nodeLeadStyle = new GUIStyle(_nodeStyle) { fontSize = Code.Core.GeneCultivationConfig.ScaleFont(14), fontStyle = FontStyle.Bold };
            _nodeLeadStyle.normal.textColor = Theme.TitleText;

            _nodeStyleLeft = new GUIStyle(_nodeStyle) { alignment = TextAnchor.MiddleLeft };
            _nodeStyleRight = new GUIStyle(_nodeStyle) { alignment = TextAnchor.MiddleRight };

            _cardHintStyle = new GUIStyle(_bodyStyle) { alignment = TextAnchor.MiddleLeft, fontSize = Code.Core.GeneCultivationConfig.ScaleFont(12), wordWrap = false };
            _cardHintStyle.normal.textColor = Theme.DimText;

            _chevronStyle = new GUIStyle(_bodyStyle) { alignment = TextAnchor.MiddleCenter, fontSize = Code.Core.GeneCultivationConfig.ScaleFont(14), wordWrap = false };
            _chevronStyle.normal.textColor = Theme.AccentRed;

            Font art = ArtFont();
            if (art != null)
            {
                _displayStyle.font = art;
                _watermarkStyle.font = art;
                _navMenuStyle.font = art;
                _titleStyle.font = art;
            }

            DSGUISkinHelper.AllowOverflow(_nodeStyle, _titleStyle, _bodyStyle, _smallStyle, _navTitleStyle,
                _navItemActive, _navItemNormal, _displayStyle, _kickerStyle, _indexStyle, _watermarkStyle,
                _navMenuStyle, _nodeLeadStyle, _nodeStyleLeft, _nodeStyleRight, _cardHintStyle, _chevronStyle);
        }
    }
}
