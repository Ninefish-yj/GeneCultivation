using UnityEngine;

namespace Code.UI
{
    public partial class AbilityCodexPanel
    {
        private float CodexCardWidth => Mathf.Max(1f, ListWidth - CosmicWidgets.PanelStyle().padding.horizontal);

        private void DrawMetricPair(string first, string second, Color color, int font)
        {
            GUIStyle style = DSGUIStylePool.Label(font, FontStyle.Normal, true);
            float gap = SpacingLarge;
            float width = CodexCardWidth;
            bool inline = RealmCodexLayout.PairFits(width, gap,
                Mathf.Ceil(style.CalcSize(new GUIContent(first)).x),
                Mathf.Ceil(style.CalcSize(new GUIContent(second)).x));
            float itemWidth = inline ? (width - gap) * 0.5f : width;
            if (inline) GUILayout.BeginHorizontal();
            DSGUIHelper.ColoredLabel(first, color, font, FontStyle.Normal, GUILayout.Width(itemWidth));
            GUILayout.Space(inline ? gap : SpacingSmall);
            DSGUIHelper.ColoredLabel(second, color, font, FontStyle.Normal, GUILayout.Width(itemWidth));
            if (inline) GUILayout.EndHorizontal();
        }
    }
}
