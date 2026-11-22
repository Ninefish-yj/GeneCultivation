// ============================================================
// 程序化圆角/柔光 UI 贴图（v0.28.31）
// 技术路线：距离场算 alpha 生成贴图 + 九宫格绘制（不依赖任何外部素材）。
//   DrawRound        —— 圆角面板底色
//   DrawRoundOutline —— 圆角描边
//   DrawShadow       —— 柔和投影
//   DrawGlow         —— 外发光（中心到边缘衰减）
//   DrawGradient     —— 竖向渐变条
// 全部在首次调用时生成并缓存，之后零分配。
// ============================================================

using UnityEngine;

namespace Code.UI
{
    public static class DSUIRoundArt
    {
        private const int TexSize = 64;
        private static Texture2D _round;      // 圆角实心
        private static Texture2D _roundLine;  // 圆角描边
        private static Texture2D _shadow;     // 柔和阴影
        private static Texture2D _glow;       // 径向发光
        private static Texture2D _vgrad;      // 竖向渐变（上实下虚）
        private static Texture2D _disc;        // 实心圆
        private static Texture2D _ring;        // 圆环描边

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

        /// <summary>圆角矩形的 alpha（pRadius 为像素半径）</summary>
        private static float RoundAlpha(int x, int y, int w, int h, float pRadius)
        {
            float cx = Mathf.Clamp(x, pRadius, w - 1 - pRadius);
            float cy = Mathf.Clamp(y, pRadius, h - 1 - pRadius);
            float dx = x - cx, dy = y - cy;
            float d = Mathf.Sqrt(dx * dx + dy * dy);
            return Mathf.Clamp01(pRadius - d + 0.5f);
        }

        private static void EnsureBuilt()
        {
            if (_round != null) return;
            const float r = 14f;
            _round = Make(TexSize, TexSize, (x, y) => RoundAlpha(x, y, TexSize, TexSize, r));
            _roundLine = Make(TexSize, TexSize, (x, y) =>
            {
                float d = RoundAlpha(x, y, TexSize, TexSize, r);
                // 外圈 1.5px 描边：alpha 在边沿附近为 1，内部为 0
                float inner = RoundAlpha(x + 2, y + 2, TexSize, TexSize, r) * 0f; // 占位保持可读
                return Mathf.Clamp01(d - inner) * 0f + (d > 0.05f && d < 0.55f ? 1f : 0f);
            });
            _shadow = Make(TexSize, TexSize, (x, y) =>
            {
                float c = (TexSize - 1) * 0.5f;
                float dx = (x - c) / c, dy = (y - c) / c;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                return Mathf.Clamp01(1f - d) * Mathf.Clamp01(1f - d);   // 二次衰减 = 柔光
            });
            _glow = Make(TexSize, TexSize, (x, y) =>
            {
                float c = (TexSize - 1) * 0.5f;
                float dx = (x - c) / c, dy = (y - c) / c;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                float v = Mathf.Clamp01(1f - d);
                return v * v * v;                                       // 三次衰减 = 光晕
            });
            _vgrad = Make(8, TexSize, (x, y) => 1f - y / (float)(TexSize - 1));

            _disc = Make(TexSize, TexSize, (x, y) =>
            {
                float c = (TexSize - 1) * 0.5f;
                float dx = (x - c) / c, dy = (y - c) / c;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                return Mathf.Clamp01(1f - d * 1.03f);   // 边缘留 3% 抗锯齿过渡
            });
            _ring = Make(TexSize, TexSize, (x, y) =>
            {
                float c = (TexSize - 1) * 0.5f;
                float dx = (x - c) / c, dy = (y - c) / c;
                float d = Mathf.Sqrt(dx * dx + dy * dy);
                // 环带落在 0.62~1.0 半径区间，内外缘各留抗锯齿过渡
                return Mathf.Clamp01(1f - Mathf.Abs(d - 0.81f) / 0.19f);
            });
        }

        /// <summary>圆角面板底色（九宫格绘制，拉伸不变形）</summary>
        public static void DrawRound(Rect pRect, Color pColor, float pRadiusPx = 8f, int pCornerPx = 16)
        {
            EnsureBuilt();
            Color old = GUI.color;
            GUI.color = pColor;
            DrawNine(pRect, _round, pCornerPx / (float)TexSize, pRadiusPx);
            GUI.color = old;
        }

        /// <summary>柔和投影（比面板大一圈，向下偏移）</summary>
        public static void DrawShadow(Rect pRect, Color pColor, float pSpread = 6f)
        {
            EnsureBuilt();
            Color old = GUI.color;
            GUI.color = pColor;
            GUI.DrawTexture(new Rect(pRect.x - pSpread, pRect.y - pSpread * 0.4f,
                pRect.width + pSpread * 2f, pRect.height + pSpread * 2f), _shadow, ScaleMode.StretchToFill);
            GUI.color = old;
        }

        /// <summary>外发光（发光层，通常画在元素背后）</summary>
        public static void DrawGlow(Rect pRect, Color pColor)
        {
            EnsureBuilt();
            Color old = GUI.color;
            GUI.color = pColor;
            GUI.DrawTexture(pRect, _glow, ScaleMode.StretchToFill);
            GUI.color = old;
        }

        /// <summary>实心圆盘（方形矩形内按距离场裁成圆）</summary>
        public static void DrawDisc(Rect pRect, Color pColor)
        {
            EnsureBuilt();
            Color old = GUI.color;
            GUI.color = pColor;
            GUI.DrawTexture(pRect, _disc, ScaleMode.StretchToFill);
            GUI.color = old;
        }

        /// <summary>圆环描边（方形矩形内按距离场裁成环带）</summary>
        public static void DrawRing(Rect pRect, Color pColor)
        {
            EnsureBuilt();
            Color old = GUI.color;
            GUI.color = pColor;
            GUI.DrawTexture(pRect, _ring, ScaleMode.StretchToFill);
            GUI.color = old;
        }

        /// <summary>竖向渐变（上实下虚，用于标题栏/分隔）</summary>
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

        /// <summary>九宫格：四角固定、四边拉伸、中心拉伸</summary>
        private static void DrawNine(Rect pRect, Texture2D pTex, float pUv, float pCornerPx)
        {
            float corner = Mathf.Min(pCornerPx, Mathf.Min(pRect.width, pRect.height) * 0.5f);
            float u = Mathf.Clamp01(pUv);
            // 四角
            Blit(new Rect(pRect.x, pRect.y, corner, corner), pTex, 0f, 1f - u, u, u);
            Blit(new Rect(pRect.xMax - corner, pRect.y, corner, corner), pTex, 1f - u, 1f - u, u, u);
            Blit(new Rect(pRect.x, pRect.yMax - corner, corner, corner), pTex, 0f, 0f, u, u);
            Blit(new Rect(pRect.xMax - corner, pRect.yMax - corner, corner, corner), pTex, 1f - u, 0f, u, u);
            // 上下边（横向拉伸）
            float midW = pRect.width - corner * 2f;
            if (midW > 0f)
            {
                Blit(new Rect(pRect.x + corner, pRect.y, midW, corner), pTex, u, 1f - u, 1f - u * 2f, u);
                Blit(new Rect(pRect.x + corner, pRect.yMax - corner, midW, corner), pTex, u, 0f, 1f - u * 2f, u);
            }
            // 左右边
            float midH = pRect.height - corner * 2f;
            if (midH > 0f)
            {
                Blit(new Rect(pRect.x, pRect.y + corner, corner, midH), pTex, 0f, u, u, 1f - u * 2f);
                Blit(new Rect(pRect.xMax - corner, pRect.y + corner, corner, midH), pTex, 1f - u, u, u, 1f - u * 2f);
            }
            // 中心
            if (midW > 0f && midH > 0f)
                Blit(new Rect(pRect.x + corner, pRect.y + corner, midW, midH), pTex, u, u, 1f - u * 2f, 1f - u * 2f);
        }

        private static void Blit(Rect pDest, Texture2D pTex, float pU, float pV, float pUW, float pVH)
        {
            GUI.DrawTextureWithTexCoords(pDest, pTex, new Rect(pU, pV, pUW, pVH));
        }
    }
}