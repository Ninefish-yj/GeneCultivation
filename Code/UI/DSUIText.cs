
using UnityEngine;

namespace Code.UI
{
    public static class DSUIText
    {
        public static float Height(string text, GUIStyle style, float width)
        {
            if (string.IsNullOrEmpty(text)) return 0f;
            if (style == null) style = GUI.skin != null ? GUI.skin.label : null;
            if (style == null) return 0f;

            bool oldWrap = style.wordWrap;
            style.wordWrap = true;
            float h = style.CalcHeight(new GUIContent(text), Mathf.Max(1f, width));
            style.wordWrap = oldWrap;
            return Mathf.Max(1f, h);
        }

        public static float Draw(Rect rect, string text, GUIStyle style)
        {
            float measured = Height(text, style, rect.width);
            float drawHeight = Mathf.Max(rect.height, measured);
            GUI.Label(new Rect(rect.x, rect.y, rect.width, drawHeight), text, style);
            return drawHeight;
        }
    }
}
