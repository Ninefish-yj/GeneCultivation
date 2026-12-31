using System;
using UnityEngine;
using Code.Dimension;

namespace Code.UI
{
    public partial class DimensionRealmWindow
    {
        // 统一皮肤：全部颜色/字体/卡片/按钮/边框都取现役公共 DSUITheme + DSGUIStylePool + DSUIRoundArt，
        // 本文件不再保留任何自造紫色宇宙色板、程序化背景/星云/发光贴图或旧 Cosmos 主题分支。

        private static Color Alpha(Color pColor, float pAlpha)
        {
            return new Color(pColor.r, pColor.g, pColor.b, pAlpha);
        }

        private static Rect ToRect(UiBox pBox)
        {
            return new Rect(pBox.X, pBox.Y, pBox.W, pBox.H);
        }

        /// <summary>与公共控件同一套像素字号样式；窗口布局已按字体倍率算好 px，这里不再二次缩放。</summary>
        private GUIStyle Style(int pPx, FontStyle pStyle, TextAnchor pAnchor, bool pWrap = false, bool pArt = false)
        {
            return DSGUIStylePool.LabelExact(Mathf.Max(9, pPx), pStyle, pWrap, pAnchor);
        }

        private float TextW(string pText, int pPx, FontStyle pStyle = FontStyle.Normal, bool pArt = false)
        {
            if (string.IsNullOrEmpty(pText)) return 0f;
            return Style(pPx, pStyle, TextAnchor.MiddleLeft, false).CalcSize(new GUIContent(pText)).x;
        }

        private float TextH(string pText, int pPx, float pWidth, FontStyle pStyle = FontStyle.Normal, bool pArt = false)
        {
            if (string.IsNullOrEmpty(pText)) return pPx * 1.5f;
            return Style(pPx, pStyle, TextAnchor.UpperLeft, true).CalcHeight(new GUIContent(pText), Mathf.Max(10f, pWidth));
        }

        private void DrawText(Rect pRect, string pText, int pPx, Color pColor, TextAnchor pAnchor,
            FontStyle pStyle = FontStyle.Normal, bool pWrap = false, bool pArt = false, bool pShadow = false)
        {
            if (string.IsNullOrEmpty(pText)) return;
            GUIStyle st = Style(pPx, pStyle, pAnchor, pWrap);
            GUI.color = pColor;
            GUI.Label(pRect, pText, st);
            GUI.color = Color.white;
        }

        /// <summary>按宽度逐行折行绘制（用于卡片正文，返回绘制后的 y）。</summary>
        private float DrawParagraph(float pX, float pY, float pWidth, string pText, int pPx, Color pColor,
            float pLineH, int pMaxLines = 0, FontStyle pStyle = FontStyle.Normal)
        {
            if (string.IsNullOrEmpty(pText)) return pY;
            GUIStyle st = Style(pPx, pStyle, TextAnchor.UpperLeft, true);
            float h = st.CalcHeight(new GUIContent(pText), Mathf.Max(10f, pWidth));
            if (pMaxLines > 0) h = Mathf.Min(h, pLineH * pMaxLines);
            GUI.color = pColor;
            GUI.Label(new Rect(pX, pY, pWidth, h + 2f), pText, st);
            GUI.color = Color.white;
            return pY + Mathf.Ceil(h);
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

        /// <summary>公共卡片：DSUITheme.CardBg/CardBgActive + BorderLight 圆角，无发光/高光/渐变装饰。</summary>
        private void DrawGlassCard(Rect pRect, float pRadius, bool pElevated = false)
        {
            if (pRect.width <= 0f || pRect.height <= 0f) return;
            Color border = pElevated ? DSUITheme.BorderLight : Alpha(DSUITheme.BorderLight, 0.55f);
            Color fill = pElevated ? DSUITheme.CardBgActive : DSUITheme.CardBg;
            DSUIRoundArt.DrawRound(pRect, border, pRadius, 12);
            Rect inner = new Rect(pRect.x + 1f, pRect.y + 1f, pRect.width - 2f, pRect.height - 2f);
            DSUIRoundArt.DrawRound(inner, fill, Mathf.Max(1f, pRadius - 1f), 12);
        }

        private void DrawChip(Rect pRect, string pText, int pPx, Color pFg, Color pBg, Color pBorder, Color? pDot = null)
        {
            DSUIRoundArt.DrawRound(pRect, pBorder, pRect.height * 0.5f, 12);
            Rect inner = new Rect(pRect.x + 1f, pRect.y + 1f, pRect.width - 2f, pRect.height - 2f);
            DSUIRoundArt.DrawRound(inner, pBg, inner.height * 0.5f, 12);
            float tx = pRect.x + 9f * _layout.Unit;
            if (pDot.HasValue)
            {
                float dr = Mathf.Max(2.2f, 3f * _layout.Unit);
                DSUIRoundArt.DrawDisc(new Rect(tx, pRect.center.y - dr, dr * 2f, dr * 2f), pDot.Value);
                tx += dr * 2f + 5f * _layout.Unit;
            }
            DrawText(new Rect(tx, pRect.y, pRect.xMax - tx - 6f, pRect.height), pText, pPx, pFg, TextAnchor.MiddleLeft, FontStyle.Bold);
        }

        private float ChipWidth(string pText, int pPx, bool pDot = false)
        {
            return TextW(pText, pPx, FontStyle.Bold) + 18f * _layout.Unit + (pDot ? 11f * _layout.Unit : 0f);
        }

        /// <summary>主按钮：公共 CardBgActive/HoverBg + AccentGold 边框与标题字，无渐变/发光。</summary>
        private void DrawPrimaryButton(Rect pRect, string pText, int pPx, bool pHover)
        {
            float radius = Mathf.Min(6f * _layout.Unit, pRect.height * 0.42f);
            DSUIRoundArt.DrawRound(pRect, DSUITheme.AccentGold, radius, 12);
            Rect inner = new Rect(pRect.x + 1f, pRect.y + 1f, pRect.width - 2f, pRect.height - 2f);
            DSUIRoundArt.DrawRound(inner, pHover ? DSUITheme.HoverBg : DSUITheme.CardBgActive, Mathf.Max(1f, radius - 1f), 12);
            DrawText(new Rect(pRect.x + 12f, pRect.y, pRect.width - 24f, pRect.height), pText, pPx,
                DSUITheme.TitleText, TextAnchor.MiddleCenter, FontStyle.Bold);
        }

        /// <summary>次按钮：公共 InputBg/CardBg + BorderLight 边框。</summary>
        private void DrawGhostButton(Rect pRect, string pText, int pPx, bool pHover, bool pActive = false)
        {
            float radius = Mathf.Min(6f * _layout.Unit, pRect.height * 0.42f);
            DSUIRoundArt.DrawRound(pRect, pHover || pActive ? DSUITheme.BorderLight : Alpha(DSUITheme.BorderLight, 0.55f), radius, 12);
            Rect inner = new Rect(pRect.x + 1f, pRect.y + 1f, pRect.width - 2f, pRect.height - 2f);
            DSUIRoundArt.DrawRound(inner, pHover ? DSUITheme.HoverBg : DSUITheme.InputBg, Mathf.Max(1f, radius - 1f), 12);
            DrawText(pRect, pText, pPx, pActive ? DSUITheme.TitleText : DSUITheme.BodyText, TextAnchor.MiddleCenter, FontStyle.Bold);
        }

        private void DrawPillText(Rect pRect, string pText, int pPx, Color pColor, Color pDot)
        {
            DrawChip(pRect, pText, pPx, pColor, DSUITheme.InputBg, Alpha(DSUITheme.BorderLight, 0.65f), pDot);
        }

        private void DrawDiscExact(Vector2 pCenter, float pRadius, Color pColor)
        {
            if (pRadius <= 0.1f) return;
            DSUIRoundArt.DrawDisc(new Rect(pCenter.x - pRadius, pCenter.y - pRadius, pRadius * 2f, pRadius * 2f), pColor);
        }

        private void DrawDiamondExact(Vector2 pCenter, float pHalf, Color pColor)
        {
            if (pHalf <= 0.1f) return;
            DSUIRoundArt.DrawDisc(new Rect(pCenter.x - pHalf, pCenter.y - pHalf, pHalf * 2f, pHalf * 2f), pColor);
        }

        private void DrawRingExact(Vector2 pCenter, float pRadius, Color pColor, float pThicknessScale = 1f)
        {
            if (pRadius <= 0f) return;
            // 公共 DSUIRoundArt 环半径是贴图半宽的 0.81，这里换算成精确视觉半径。
            float half = pRadius / 0.81f;
            DSUIRoundArt.DrawRing(new Rect(pCenter.x - half, pCenter.y - half, half * 2f, half * 2f), pColor);
            if (pThicknessScale > 1.4f)
            {
                float h2 = (pRadius + Mathf.Max(0.8f, pThicknessScale * 0.8f)) / 0.81f;
                DSUIRoundArt.DrawRing(new Rect(pCenter.x - h2, pCenter.y - h2, h2 * 2f, h2 * 2f), Alpha(pColor, pColor.a * 0.55f));
            }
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
