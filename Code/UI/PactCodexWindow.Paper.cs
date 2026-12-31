using UnityEngine;

namespace Code.UI
{
    public partial class PactCodexWindow
    {
        private static Texture2D _paperGrain, _bindingShade;
        private static Texture2D _woodButton, _woodHover, _woodPressed;
        private static GUIStyle _pageButton, _closeButton;

        private static GUIStyle BookButton(int size)
        {
            if (_woodButton == null)
            {
                _woodButton = CosmicCanvas.RoundedTex(24, 5f, BookWoodDark, BookGoldDim, 0.25f);
                _woodHover = CosmicCanvas.RoundedTex(24, 5f, BookWood, BookGold, 0.38f);
                _woodPressed = CosmicCanvas.RoundedTex(24, 5f, BookCoverBg, BookGold, 0.1f);
                _pageButton = _closeButton = null;
            }
            GUIStyle source = DSGUIStylePool.Button(size, FontStyle.Bold);
            GUIStyle style = size == 18 ? _closeButton : _pageButton;
            if (style == null || style.fontSize != source.fontSize)
            {
                style = new GUIStyle(source);
                style.normal.background = _woodButton;
                style.normal.textColor = BookGold;
                style.hover.background = style.focused.background = _woodHover;
                style.active.background = _woodPressed;
                style.active.textColor = BookGold;
                if (size == 18) _closeButton = style;
                else _pageButton = style;
            }
            return style;
        }

        private static void BuildPaper()
        {
            const int size = 128;
            _paperGrain = new Texture2D(size, size, TextureFormat.RGBA32, false)
            {
                hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Repeat,
                filterMode = FilterMode.Bilinear
            };
            var pixels = new Color32[size * size];
            var grain = new System.Random(173);
            for (int i = 0; i < pixels.Length; i++)
            {
                float offset = ((float)grain.NextDouble() - 0.5f) * 0.045f;
                pixels[i] = new Color(BookPaper.r + offset, BookPaper.g + offset, BookPaper.b + offset);
            }
            _paperGrain.SetPixels32(pixels);
            _paperGrain.Apply(false, true);
            _bindingShade = new Texture2D(size, 1, TextureFormat.RGBA32, false)
            {
                hideFlags = HideFlags.HideAndDontSave, wrapMode = TextureWrapMode.Clamp,
                filterMode = FilterMode.Bilinear
            };
            for (int x = 0; x < size; x++)
            {
                float t = x / (size - 1f);
                _bindingShade.SetPixel(x, 0, new Color(BookWoodDark.r, BookWoodDark.g, BookWoodDark.b, 0.34f * t * t));
            }
            _bindingShade.Apply(false, true);
        }

        // 书脊在左页右侧、右页左侧，单页无书脊。角线只占页边空白。
        private static void DrawPaper(Rect page, int spineSide)
        {
            if (Event.current.type != EventType.Repaint) return;
            if (_paperGrain == null || _bindingShade == null) BuildPaper();
            Color saved = GUI.color;
            GUI.color = Color.white;
            GUI.DrawTextureWithTexCoords(page, _paperGrain, new Rect(0f, 0f, page.width / _paperGrain.width, page.height / _paperGrain.height));
            if (spineSide != 0)
            {
                float width = Mathf.Min(24f, page.width * 0.08f);
                Rect shade = new Rect(spineSide > 0 ? page.xMax - width : page.x, page.y, width, page.height);
                GUI.DrawTextureWithTexCoords(shade, _bindingShade, new Rect(spineSide > 0 ? 0f : 1f, 0f, spineSide, 1f));
            }
            GUI.color = saved;
            CosmicCanvas.DrawHLine(new Rect(page.x, page.y, page.width, 1f), BookPaperEdge);
            CosmicCanvas.DrawHLine(new Rect(page.x, page.yMax - 1f, page.width, 1f), BookPaperEdge);
            CosmicCanvas.DrawVLine(new Rect(page.x, page.y, 1f, page.height), BookPaperEdge);
            CosmicCanvas.DrawVLine(new Rect(page.xMax - 1f, page.y, 1f, page.height), BookPaperEdge);
            CosmicCanvas.DrawCornerBrackets(new Rect(page.x + 7f, page.y + 7f, page.width - 14f, page.height - 14f),
                BookGoldDim, 12f, 1f);
        }
    }
}
