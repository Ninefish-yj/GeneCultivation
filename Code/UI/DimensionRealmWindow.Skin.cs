using System;
using UnityEngine;
using Code.Dimension;

namespace Code.UI
{
    public partial class DimensionRealmWindow
    {
        private static Color Alpha(Color pColor, float pAlpha)
        {
            return new Color(pColor.r, pColor.g, pColor.b, pAlpha);
        }

        private static Rect ToRect(UiBox pBox)
        {
            return new Rect(pBox.X, pBox.Y, pBox.W, pBox.H);
        }

        /// <summary>与公共控件同一套像素字号样式；窗口布局已按字体倍率算好 px，这里不再二次缩放。</summary>
        private GUIStyle Style(int pPx, FontStyle pStyle, TextAnchor pAnchor, bool pWrap = false)
        {
            return DSGUIStylePool.LabelExact(Mathf.Max(9, pPx), pStyle, pWrap, pAnchor);
        }

        private float TextW(string pText, int pPx, FontStyle pStyle = FontStyle.Normal)
        {
            if (string.IsNullOrEmpty(pText)) return 0f;
            return Style(pPx, pStyle, TextAnchor.MiddleLeft, false).CalcSize(new GUIContent(pText)).x;
        }

        private float TextH(string pText, int pPx, float pWidth, FontStyle pStyle = FontStyle.Normal)
        {
            if (string.IsNullOrEmpty(pText)) return pPx * 1.5f;
            return Style(pPx, pStyle, TextAnchor.UpperLeft, true).CalcHeight(new GUIContent(pText), Mathf.Max(10f, pWidth));
        }

        private void DrawText(Rect pRect, string pText, int pPx, Color pColor, TextAnchor pAnchor,
            FontStyle pStyle = FontStyle.Normal, bool pWrap = false)
        {
            if (Event.current.type != EventType.Repaint || string.IsNullOrEmpty(pText) || pRect.width < 1f) return;
            GUIStyle st = Style(pPx, pStyle, pAnchor, pWrap);
            GUIContent label = new GUIContent(pText);
            if (!pWrap)
            {
                // 公共样式允许溢出。先按可用宽度适配，极长姓名保留可读字号并在字符边界省略。
                float width = st.CalcSize(label).x;
                if (width > pRect.width)
                {
                    int px = Mathf.Max(10, Mathf.FloorToInt(pPx * pRect.width / width));
                    st = Style(Mathf.Min(px, pPx), pStyle, pAnchor);
                    if (st.CalcSize(label).x > pRect.width)
                    {
                        int lo = 0, hi = pText.Length;
                        while (lo < hi)
                        {
                            int n = (lo + hi + 1) / 2;
                            label.text = pText.Substring(0, n) + "…";
                            if (st.CalcSize(label).x > pRect.width) hi = n - 1;
                            else lo = n;
                        }
                        if (lo > 0 && char.IsHighSurrogate(pText[lo - 1])) lo--;
                        label.text = pText.Substring(0, lo) + "…";
                    }
                }
            }
            Color previous = GUI.color;
            GUI.color = pColor;
            GUI.Label(pRect, label, st);
            GUI.color = previous;
        }

        private void DrawTint(Rect pRect, Texture2D pTex, Color pColor)
        {
            if (pTex == null) throw new InvalidOperationException("DimensionRealmWindow.DrawTint: texture is null");
            if (pRect.width <= 0f || pRect.height <= 0f) return;
            Color old = GUI.color;
            GUI.color = pColor;
            GUI.DrawTexture(pRect, pTex);
            GUI.color = old;
        }

        private void DrawGlassCard(Rect pRect, float pRadius, bool pElevated = false)
        {
            if (Event.current.type != EventType.Repaint || pRect.width <= 0f || pRect.height <= 0f) return;
            Color fill = pElevated ? Color.Lerp(CosmicCanvas.VoidLift, DSUITheme.CardBg, 0.45f) : CosmicCanvas.Panel;
            Color edge = pElevated ? CosmicCanvas.HairlineLit : Alpha(DSUITheme.BorderLight, 0.32f);
            DSUIRoundArt.DrawFrame(pRect, fill, edge, Mathf.Min(pRadius, 8f * _layout.Unit));
        }

        private void DrawPrimaryButton(Rect rect, string text, int px, bool hover)
        {
            DSUIRoundArt.DrawFrame(rect, hover ? DSUITheme.CardBgActive : CosmicCanvas.PanelActive,
                hover ? CosmicCanvas.GoldBright : CosmicCanvas.Gold, 7f * _layout.Unit);
            DrawText(new Rect(rect.x + 8f, rect.y, rect.width - 16f, rect.height),
                text, px, CosmicCanvas.GoldBright, TextAnchor.MiddleCenter, FontStyle.Bold);
        }

        private void DrawGhostButton(Rect rect, string text, int px, bool hover)
        {
            DSUIRoundArt.DrawFrame(rect, hover ? DSUITheme.HoverBg : CosmicCanvas.Panel,
                hover ? CosmicCanvas.HairlineLit : CosmicCanvas.Hairline, 7f * _layout.Unit);
            DrawText(new Rect(rect.x + 6f, rect.y, rect.width - 12f, rect.height),
                text, px, DSUITheme.BodyText, TextAnchor.MiddleCenter);
        }

        private void DrawDiscExact(Vector2 pCenter, float pRadius, Color pColor)
        {
            if (pRadius <= 0.1f) return;
            DSUIRoundArt.DrawDisc(new Rect(pCenter.x - pRadius, pCenter.y - pRadius, pRadius * 2f, pRadius * 2f), pColor);
        }

        private void DrawDiamondExact(Vector2 pCenter, float pHalf, Color pColor)
        {
            if (pHalf <= 0.1f) return;
            CosmicCanvas.DrawDiamond(new Rect(pCenter.x - pHalf, pCenter.y - pHalf, pHalf * 2f, pHalf * 2f), pColor);
        }

        private void DrawRingExact(Vector2 pCenter, float pRadius, Color pColor)
        {
            if (pRadius <= 0f) return;
            if (pRadius >= 20f)
            {
                DSUIRoundArt.DrawCircleOutline(pCenter, pRadius, pColor);
                return;
            }
            float half = pRadius / 0.81f;
            DSUIRoundArt.DrawRing(new Rect(pCenter.x - half, pCenter.y - half, half * 2f, half * 2f), pColor);
        }

        private void DrawLine(Vector2 pA, Vector2 pB, float pWidth, Color pColor)
        {
            Vector2 d = pB - pA;
            float len = d.magnitude;
            if (len <= 0.01f) return;
            float ang = Mathf.Atan2(d.y, d.x) * Mathf.Rad2Deg;
            Matrix4x4 old = GUI.matrix;
            GUIUtility.RotateAroundPivot(ang, pA);
            DrawTint(new Rect(pA.x, pA.y - pWidth * 0.5f, len, pWidth), Texture2D.whiteTexture, pColor);
            GUI.matrix = old;
        }

        private void DrawArc(Vector2 pCenter, float pRadius, float pStartRad, float pSpanRad, float pWidth, Color pColor)
        {
            int steps = Mathf.Max(4, Mathf.CeilToInt(Mathf.Abs(pSpanRad) * 14f));
            Vector2 prev = Vector2.zero;
            for (int i = 0; i <= steps; i++)
            {
                float a = pStartRad + pSpanRad * (i / (float)steps);
                Vector2 cur = new Vector2(pCenter.x + Mathf.Cos(a) * pRadius, pCenter.y + Mathf.Sin(a) * pRadius);
                if (i > 0) DrawLine(prev, cur, pWidth, pColor);
                prev = cur;
            }
        }

        private void DrawSpriteRect(Rect pRect, Sprite pSprite, Color pColor)
        {
            if (pSprite == null) throw new InvalidOperationException("DimensionRealmWindow.DrawSpriteRect: sprite is null");
            Texture2D tex = pSprite.texture;
            if (tex == null) throw new InvalidOperationException("DimensionRealmWindow.DrawSpriteRect: sprite texture is null");
            Rect tr = pSprite.textureRect;
            Rect uv = new Rect(tr.x / tex.width, tr.y / tex.height, tr.width / tex.width, tr.height / tex.height);
            Color old = GUI.color;
            GUI.color = pColor;
            GUI.DrawTextureWithTexCoords(pRect, tex, uv);
            GUI.color = old;
        }
    }
}
