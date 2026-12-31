
using UnityEngine;

namespace Code.UI
{
    public static class DSUIRoundArt
    {
        private const int TexSize = 64;
        private static Texture2D _round;
        private const int RoundSlice = TexSize / 4;
        private static Texture2D _shadow;
        private static Texture2D _glow;
        private static Texture2D _vgrad;
        private static Texture2D _disc;
        private static Texture2D _ring;

        private static Texture2D Make(int w, int h, System.Func<int, int, float> pAlpha)
        {
            var tex = new Texture2D(w, h, TextureFormat.RGBA32, false)
            {
                filterMode = FilterMode.Bilinear,
                wrapMode = TextureWrapMode.Clamp,
                hideFlags = HideFlags.HideAndDontSave
            };
            var px = new Color32[w * h];
            for (int y = 0; y < h; y++)
            {
                for (int x = 0; x < w; x++)
                {
                    float a = Mathf.Clamp01(pAlpha(x, y));
                    px[y * w + x] = new Color32(255, 255, 255, (byte)Mathf.RoundToInt(a * 255f));
                }
            }
            tex.SetPixels32(px);
            tex.Apply(false, false);
            return tex;
        }

        private static float RoundAlpha(int x, int y, int w, int h, float pRadius)
        {
            float dx = x + 0.5f - Mathf.Clamp(x + 0.5f, pRadius, w - pRadius);
            float dy = y + 0.5f - Mathf.Clamp(y + 0.5f, pRadius, h - pRadius);
            float d = Mathf.Sqrt(dx * dx + dy * dy);
            return Mathf.Clamp01(pRadius - d + 0.5f);
        }

        private static void EnsureBuilt()
        {
            if (_round != null) return;
            _round = Make(TexSize, TexSize, (x, y) => RoundAlpha(x, y, TexSize, TexSize, RoundSlice));
            _shadow = Make(TexSize, TexSize, (x, y) =>
            {
                float c = (TexSize - 1) * 0.5f;
                float dx = (x - c) / c, dy = (y - c) / c;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                return Mathf.Clamp01(1f - d) * Mathf.Clamp01(1f - d);
            });
            _glow = Make(TexSize, TexSize, (x, y) =>
            {
                float c = (TexSize - 1) * 0.5f;
                float dx = (x - c) / c, dy = (y - c) / c;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float v = Mathf.Clamp01(1f - d);
                return v * v * v;
            });
            _vgrad = Make(8, TexSize, (x, y) => 1f - y / (float)(TexSize - 1));

            _disc = Make(TexSize, TexSize, (x, y) => RoundAlpha(x, y, TexSize, TexSize, TexSize * 0.5f));
            _ring = Make(TexSize, TexSize, (x, y) =>
            {
                float c = (TexSize - 1) * 0.5f;
                float dx = (x - c) / c, dy = (y - c) / c;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                return Mathf.Clamp01(1f - Mathf.Abs(d - 0.81f) / 0.19f);
            });
        }

        public static void DrawFrame(Rect rect, Color fill, Color edge, float radius, float thickness = 1f)
        {
            if (Event.current.type != EventType.Repaint) return;
            if (edge.a > 0f && thickness > 0f)
            {
                DrawRound(rect, edge, radius);
                rect = new Rect(rect.x + thickness, rect.y + thickness,
                    rect.width - 2f * thickness, rect.height - 2f * thickness);
                radius = Mathf.Max(0f, radius - thickness);
            }
            DrawRound(rect, fill, radius);
        }

        public static void DrawRound(Rect pRect, Color pColor, float pRadiusPx = 8f)
        {
            if (Event.current.type != EventType.Repaint || pRect.width <= 0f || pRect.height <= 0f) return;
            EnsureBuilt();
            Color old = GUI.color;
            GUI.color = pColor;
            // 源纹理始终切在圆弧终点，目标半径只控制屏幕上的尺寸。
            DrawNine(pRect, _round, RoundSlice / (float)TexSize, pRadiusPx);
            GUI.color = old;
        }

        public static void DrawShadow(Rect pRect, Color pColor, float pSpread = 6f)
        {
            EnsureBuilt();
            Color old = GUI.color;
            GUI.color = pColor;
            GUI.DrawTexture(new Rect(pRect.x - pSpread, pRect.y - pSpread * 0.4f,
                pRect.width + pSpread * 2f, pRect.height + pSpread * 2f), _shadow, ScaleMode.StretchToFill);
            GUI.color = old;
        }

        public static void DrawGlow(Rect pRect, Color pColor)
        {
            EnsureBuilt();
            Color old = GUI.color;
            GUI.color = pColor;
            GUI.DrawTexture(pRect, _glow, ScaleMode.StretchToFill);
            GUI.color = old;
        }

        public static void DrawDisc(Rect pRect, Color pColor)
        {
            EnsureBuilt();
            Color old = GUI.color;
            GUI.color = pColor;
            GUI.DrawTexture(pRect, _disc, ScaleMode.StretchToFill);
            GUI.color = old;
        }

        // 按屏幕直径分档，共用三种线宽接近一个像素的圆环，避免放大柔边光圈。
        private static readonly Texture2D[] OutlineRings = new Texture2D[3];

        public static void DrawCircleOutline(Vector2 center, float radius, Color color)
        {
            if (Event.current.type != EventType.Repaint || radius <= 0f) return;
            int bucket = radius <= 46f ? 0 : radius <= 130f ? 1 : 2;
            int size = bucket == 0 ? 64 : bucket == 1 ? 160 : 448;
            float mid = size * 0.5f;
            float rim = mid - 2f;
            if (OutlineRings[bucket] == null)
                OutlineRings[bucket] = Make(size, size, (x, y) =>
                {
                    float dx = x + 0.5f - mid, dy = y + 0.5f - mid;
                    return 1.2f - Mathf.Abs(Mathf.Sqrt(dx * dx + dy * dy) - rim);
                });
            float half = radius * mid / rim;
            Color old = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(new Rect(center.x - half, center.y - half, half * 2f, half * 2f), OutlineRings[bucket]);
            GUI.color = old;
        }

        public static void DrawRing(Rect pRect, Color pColor)
        {
            EnsureBuilt();
            Color old = GUI.color;
            GUI.color = pColor;
            GUI.DrawTexture(pRect, _ring, ScaleMode.StretchToFill);
            GUI.color = old;
        }

        public static void DrawGradient(Rect pRect, Color pTop, Color pBottom)
        {
            EnsureBuilt();
            Color old = GUI.color;
            GUI.color = pTop;
            GUI.DrawTexture(new Rect(pRect.x, pRect.y, pRect.width, pRect.height * 0.55f), _vgrad, ScaleMode.StretchToFill, true);
            GUI.color = new Color(pBottom.r, pBottom.g, pBottom.b, pBottom.a * 0.85f);
            GUI.DrawTexture(new Rect(pRect.x, pRect.y + pRect.height * 0.45f, pRect.width, pRect.height * 0.55f), _vgrad, ScaleMode.StretchToFill, true);
            GUI.color = old;
        }

        private static void DrawNine(Rect pRect, Texture2D pTex, float pUv, float pCornerPx)
        {
            float corner = Mathf.Min(pCornerPx, Mathf.Min(pRect.width, pRect.height) * 0.5f);
            float u = Mathf.Clamp01(pUv);
            Blit(new Rect(pRect.x, pRect.y, corner, corner), pTex, 0f, 1f - u, u, u);
            Blit(new Rect(pRect.xMax - corner, pRect.y, corner, corner), pTex, 1f - u, 1f - u, u, u);
            Blit(new Rect(pRect.x, pRect.yMax - corner, corner, corner), pTex, 0f, 0f, u, u);
            Blit(new Rect(pRect.xMax - corner, pRect.yMax - corner, corner, corner), pTex, 1f - u, 0f, u, u);
            float midW = pRect.width - corner * 2f;
            if (midW > 0f)
            {
                Blit(new Rect(pRect.x + corner, pRect.y, midW, corner), pTex, u, 1f - u, 1f - u * 2f, u);
                Blit(new Rect(pRect.x + corner, pRect.yMax - corner, midW, corner), pTex, u, 0f, 1f - u * 2f, u);
            }
            float midH = pRect.height - corner * 2f;
            if (midH > 0f)
            {
                Blit(new Rect(pRect.x, pRect.y + corner, corner, midH), pTex, 0f, u, u, 1f - u * 2f);
                Blit(new Rect(pRect.xMax - corner, pRect.y + corner, corner, midH), pTex, 1f - u, u, u, 1f - u * 2f);
            }
            if (midW > 0f && midH > 0f)
                Blit(new Rect(pRect.x + corner, pRect.y + corner, midW, midH), pTex, u, u, 1f - u * 2f, 1f - u * 2f);
        }

        private static void Blit(Rect pDest, Texture2D pTex, float pU, float pV, float pUW, float pVH)
        {
            GUI.DrawTextureWithTexCoords(pDest, pTex, new Rect(pU, pV, pUW, pVH));
        }
    }
}