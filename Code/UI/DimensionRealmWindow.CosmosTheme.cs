
using UnityEngine;
using Code.Dimension;

namespace Code.UI
{
    public partial class DimensionRealmWindow
    {
        private static class Cosmic
        {
            public static readonly Color Void       = new Color(0.030f, 0.020f, 0.060f, 1f);
            public static readonly Color Glass      = new Color(0.075f, 0.055f, 0.135f, 0.90f);
            public static readonly Color GlassSoft  = new Color(0.110f, 0.085f, 0.185f, 0.72f);
            public static readonly Color Gold       = new Color(0.930f, 0.790f, 0.470f, 1f);
            public static readonly Color GoldDim    = new Color(0.600f, 0.480f, 0.250f, 1f);
            public static readonly Color GoldFaint  = new Color(0.400f, 0.320f, 0.180f, 0.70f);
            public static readonly Color Text       = new Color(0.960f, 0.935f, 0.870f, 1f);
            public static readonly Color Body       = new Color(0.790f, 0.755f, 0.830f, 1f);
            public static readonly Color Muted      = new Color(0.540f, 0.500f, 0.590f, 1f);
            public static readonly Color Danger     = new Color(0.900f, 0.380f, 0.380f, 1f);
            public static readonly Color Success    = new Color(0.560f, 0.900f, 0.680f, 1f);
            public static readonly Color PurpleGlow = new Color(0.460f, 0.260f, 0.820f, 1f);
        }

        private Texture2D _discTex;
        private Texture2D _ringTex;
        private Texture2D _glowTex;
        private Texture2D _sparkTex;
        private Texture2D _diamondTex;
        private Texture2D _cosWhiteTex;
        private Texture2D _btnNormalTex;
        private Texture2D _btnHoverTex;
        private Texture2D _btnActiveTex;
        private Texture2D _rowNormalTex;
        private Texture2D _rowHoverTex;
        private Texture2D _rowActiveTex;
        private Texture2D _glassSoftTex;

        private GUIStyle _cosArtTitleStyle;
        private GUIStyle _cosPanelTitleStyle;
        private GUIStyle _cosBodyStyle;
        private GUIStyle _cosSmallStyle;
        private GUIStyle _cosGlyphStyle;
        private GUIStyle _cosNavStyle;
        private GUIStyle _cosCardTitleStyle;
        private GUIStyle _cosButtonStyle;
        private GUIStyle _cosRowStyle;
        private GUIStyle _cosRowActiveStyle;
        private GUIStyle _cosDangerStyle;
        private GUIStyle _cosCardStyle;
        private GUIStyle _cosRuleStyle;
        private bool _cosStylesReady;

        private static Font _cosArtFont;
        private static bool _cosArtTried;

        #region 贴图（一次性程序生成）
        private void InitCosmosTextures()
        {
            if (_discTex != null) return;

            _cosWhiteTex = CreateSolidTex(Color.white);
            _discTex = BuildRadialTex(64, 0f);
            _glowTex = BuildRadialTex(64, 2.2f);
            _ringTex = BuildRingTex(64, 0.86f, 0.055f);
            _sparkTex = BuildSparkTex(64);
            _diamondTex = BuildDiamondTex(64);

            _btnNormalTex = CreateSolidTex(new Color(0.130f, 0.100f, 0.210f, 0.92f));
            _btnHoverTex = CreateSolidTex(new Color(0.230f, 0.175f, 0.360f, 0.96f));
            _btnActiveTex = CreateSolidTex(new Color(0.470f, 0.365f, 0.165f, 0.98f));
            _rowNormalTex = CreateSolidTex(new Color(0.105f, 0.080f, 0.175f, 0.55f));
            _rowHoverTex = CreateSolidTex(new Color(0.190f, 0.145f, 0.300f, 0.80f));
            _rowActiveTex = CreateSolidTex(new Color(0.430f, 0.330f, 0.150f, 0.92f));
            _glassSoftTex = CreateSolidTex(new Color(0.090f, 0.070f, 0.150f, 0.70f));
        }

        private static Texture2D BuildRadialTex(int pSize, float pSoftPower)
        {
            Color32[] px = new Color32[pSize * pSize];
            float half = pSize * 0.5f;
            for (int y = 0; y < pSize; y++)
            {
                for (int x = 0; x < pSize; x++)
                {
                    float dx = (x + 0.5f - half) / half;
                    float dy = (y + 0.5f - half) / half;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float a;
                    if (pSoftPower <= 0f) a = Mathf.Clamp01((1f - d) * 7f);
                    else a = d >= 1f ? 0f : Mathf.Pow(1f - d, pSoftPower);
                    px[y * pSize + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(a) * 255f));
                }
            }
            return UploadTex(pSize, px);
        }

        private static Texture2D BuildRingTex(int pSize, float pRadius, float pThickness)
        {
            Color32[] px = new Color32[pSize * pSize];
            float half = pSize * 0.5f;
            for (int y = 0; y < pSize; y++)
            {
                for (int x = 0; x < pSize; x++)
                {
                    float dx = (x + 0.5f - half) / half;
                    float dy = (y + 0.5f - half) / half;
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float a = Mathf.Clamp01(1f - Mathf.Abs(d - pRadius) / pThickness);
                    a = a * a * (3f - 2f * a);
                    px[y * pSize + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(a) * 255f));
                }
            }
            return UploadTex(pSize, px);
        }

        private static Texture2D BuildSparkTex(int pSize)
        {
            Color32[] px = new Color32[pSize * pSize];
            float half = pSize * 0.5f;
            for (int y = 0; y < pSize; y++)
            {
                for (int x = 0; x < pSize; x++)
                {
                    float dx = Mathf.Abs((x + 0.5f - half) / half);
                    float dy = Mathf.Abs((y + 0.5f - half) / half);
                    float d = Mathf.Sqrt(dx * dx + dy * dy);
                    float core = Mathf.Clamp01(1f - d / 0.34f);
                    float hStreak = Mathf.Clamp01(1f - dy / 0.09f) * Mathf.Clamp01(1f - dx);
                    float vStreak = Mathf.Clamp01(1f - dx / 0.09f) * Mathf.Clamp01(1f - dy);
                    float a = Mathf.Max(core * core * 0.95f, Mathf.Max(hStreak, vStreak));
                    px[y * pSize + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(a) * 255f));
                }
            }
            return UploadTex(pSize, px);
        }

        private static Texture2D BuildDiamondTex(int pSize)
        {
            Color32[] px = new Color32[pSize * pSize];
            float half = pSize * 0.5f;
            for (int y = 0; y < pSize; y++)
            {
                for (int x = 0; x < pSize; x++)
                {
                    float dx = Mathf.Abs((x + 0.5f - half) / half);
                    float dy = Mathf.Abs((y + 0.5f - half) / half);
                    float a = Mathf.Clamp01((1f - (dx + dy)) * 6f);
                    px[y * pSize + x] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(a) * 255f));
                }
            }
            return UploadTex(pSize, px);
        }

        private static Texture2D UploadTex(int pSize, Color32[] pPixels)
        {
            Texture2D t = new Texture2D(pSize, pSize, TextureFormat.RGBA32, false);
            t.filterMode = FilterMode.Bilinear;
            t.SetPixels32(pPixels);
            t.Apply();
            return t;
        }
        #endregion

        #region 样式（窗口级缓存）
        private static Font CosmosArtFont()
        {
            if (_cosArtTried) return _cosArtFont;
            _cosArtTried = true;
            try
            {
                _cosArtFont = Font.CreateDynamicFontFromOSFont(new[]
                {
                    "STXingkai", "华文行楷", "STKaiti", "华文楷体",
                    "KaiTi", "楷体", "LiSu", "隶书"
                }, 40);
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("DimensionRealmWindow", __safeEx); _cosArtFont = null; }
            return _cosArtFont;
        }

        private float _cosStylesScale = -1f;

        private void EnsureCosmosStyles()
        {
            float sc = Code.Core.GeneCultivationConfig.UiFontScale;
            if (_cosStylesReady && Mathf.Abs(_cosStylesScale - sc) < 0.001f) return;
            _cosStylesScale = sc;
            if (_btnNormalTex == null) InitCosmosTextures();
            _cosStylesReady = true;

            Font art = CosmosArtFont();

            _cosArtTitleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = Code.Core.GeneCultivationConfig.ScaleFont(34),
                fontStyle = FontStyle.Bold,
                wordWrap = false,
                alignment = TextAnchor.MiddleLeft
            };
            if (art != null) _cosArtTitleStyle.font = art;

            _cosPanelTitleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = Code.Core.GeneCultivationConfig.ScaleFont(21),
                fontStyle = FontStyle.Bold,
                wordWrap = true,
                alignment = TextAnchor.MiddleLeft
            };
            if (art != null) _cosPanelTitleStyle.font = art;

            _cosBodyStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = Code.Core.GeneCultivationConfig.ScaleFont(13),
                wordWrap = true,
                alignment = TextAnchor.UpperLeft
            };

            _cosSmallStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = Code.Core.GeneCultivationConfig.ScaleFont(12),
                wordWrap = true,
                alignment = TextAnchor.UpperLeft
            };

            _cosGlyphStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = Code.Core.GeneCultivationConfig.ScaleFont(13),
                wordWrap = false,
                alignment = TextAnchor.MiddleCenter
            };

            _cosNavStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = Code.Core.GeneCultivationConfig.ScaleFont(15),
                wordWrap = false,
                alignment = TextAnchor.MiddleLeft
            };

            _cosCardTitleStyle = new GUIStyle(GUI.skin.label)
            {
                fontSize = Code.Core.GeneCultivationConfig.ScaleFont(17),
                fontStyle = FontStyle.Bold,
                wordWrap = false,
                alignment = TextAnchor.MiddleLeft
            };
            if (art != null) _cosCardTitleStyle.font = art;

            _cosButtonStyle = new GUIStyle(GUI.skin.button)
            {
                fontSize = Code.Core.GeneCultivationConfig.ScaleFont(12),
                fontStyle = FontStyle.Bold,
                wordWrap = true,
                alignment = TextAnchor.MiddleCenter,
                padding = new RectOffset(6, 6, 4, 4),
                margin = new RectOffset(0, 0, 0, 0),
                border = new RectOffset(0, 0, 0, 0)
            };
            _cosButtonStyle.normal.background = _btnNormalTex;
            _cosButtonStyle.normal.textColor = Cosmic.Text;
            _cosButtonStyle.hover.background = _btnHoverTex;
            _cosButtonStyle.hover.textColor = Cosmic.Gold;
            _cosButtonStyle.active.background = _btnActiveTex;
            _cosButtonStyle.active.textColor = Cosmic.Void;

            _cosRowStyle = new GUIStyle(_cosButtonStyle)
            {
                fontSize = Code.Core.GeneCultivationConfig.ScaleFont(13),
                wordWrap = false,
                alignment = TextAnchor.MiddleLeft,
                padding = new RectOffset(10, 6, 2, 2)
            };
            _cosRowStyle.normal.background = _rowNormalTex;
            _cosRowStyle.normal.textColor = Cosmic.Text;
            _cosRowStyle.hover.background = _rowHoverTex;
            _cosRowStyle.hover.textColor = Cosmic.Gold;

            _cosRowActiveStyle = new GUIStyle(_cosRowStyle);
            _cosRowActiveStyle.normal.background = _rowActiveTex;
            _cosRowActiveStyle.normal.textColor = Cosmic.Void;
            _cosRowActiveStyle.hover.background = _rowActiveTex;
            _cosRowActiveStyle.hover.textColor = Cosmic.Void;

            _cosDangerStyle = new GUIStyle(_cosButtonStyle);
            _cosDangerStyle.normal.textColor = Cosmic.Danger;
            _cosDangerStyle.hover.textColor = Cosmic.Danger;

            _cosCardStyle = new GUIStyle(GUI.skin.box)
            {
                padding = new RectOffset(12, 12, 10, 10),
                border = new RectOffset(0, 0, 0, 0),
                margin = new RectOffset(0, 0, 0, 8)
            };
            _cosCardStyle.normal.background = _glassSoftTex;

            _cosRuleStyle = new GUIStyle(GUI.skin.box)
            {
                padding = new RectOffset(0, 0, 0, 0),
                border = new RectOffset(0, 0, 0, 0),
                margin = new RectOffset(0, 0, 0, 0)
            };
            _cosRuleStyle.normal.background = _cosWhiteTex;

            DSGUISkinHelper.AllowOverflow(_cosArtTitleStyle, _cosPanelTitleStyle, _cosBodyStyle, _cosSmallStyle,
                _cosGlyphStyle, _cosNavStyle, _cosCardTitleStyle, _cosButtonStyle, _cosRowStyle,
                _cosRowActiveStyle, _cosDangerStyle);
        }
        #endregion

        #region 基础绘制
        private static Color Alpha(Color pColor, float pAlpha)
        {
            return new Color(pColor.r, pColor.g, pColor.b, pAlpha);
        }

        private void DrawTint(Rect pRect, Texture2D pTex, Color pColor)
        {
            if (pTex == null) return;
            Color old = GUI.color;
            GUI.color = pColor;
            GUI.DrawTexture(pRect, pTex);
            GUI.color = old;
        }

        private void DrawGlassPanel(Rect pRect)
        {
            DrawTint(pRect, _cosWhiteTex, Cosmic.Glass);
            Color line = Cosmic.GoldFaint;
            DrawTint(new Rect(pRect.x, pRect.y, pRect.width, 1f), _cosWhiteTex, line);
            DrawTint(new Rect(pRect.x, pRect.yMax - 1f, pRect.width, 1f), _cosWhiteTex, line);
            DrawTint(new Rect(pRect.x, pRect.y, 1f, pRect.height), _cosWhiteTex, line);
            DrawTint(new Rect(pRect.xMax - 1f, pRect.y, 1f, pRect.height), _cosWhiteTex, line);

            Color gold = Cosmic.Gold;
            DrawTint(new Rect(pRect.x, pRect.y, 16f, 2f), _cosWhiteTex, gold);
            DrawTint(new Rect(pRect.x, pRect.y, 2f, 16f), _cosWhiteTex, gold);
            DrawTint(new Rect(pRect.xMax - 16f, pRect.y, 16f, 2f), _cosWhiteTex, gold);
            DrawTint(new Rect(pRect.xMax - 2f, pRect.y, 2f, 16f), _cosWhiteTex, gold);
            DrawTint(new Rect(pRect.x, pRect.yMax - 2f, 16f, 2f), _cosWhiteTex, gold);
            DrawTint(new Rect(pRect.x, pRect.yMax - 16f, 2f, 16f), _cosWhiteTex, gold);
            DrawTint(new Rect(pRect.xMax - 16f, pRect.yMax - 2f, 16f, 2f), _cosWhiteTex, gold);
            DrawTint(new Rect(pRect.xMax - 2f, pRect.yMax - 16f, 2f, 16f), _cosWhiteTex, gold);
        }

        private void DrawGoldRule(Rect pRect)
        {
            DrawTint(pRect, _cosWhiteTex, Cosmic.GoldFaint);
        }

        private void DrawGoldFadeLine(Rect pRect)
        {
            DrawTint(pRect, _cosWhiteTex, new Color(0.60f, 0.48f, 0.25f, 0.35f));
        }

        private void DrawRingAt(Vector2 pCenter, float pRadius, Color pColor)
        {
            if (pRadius <= 0f) return;
            DrawTint(new Rect(pCenter.x - pRadius, pCenter.y - pRadius, pRadius * 2f, pRadius * 2f), _ringTex, pColor);
        }

        /// <summary>按空间节点绘制主图标：主人主超能对应的维度空间图标（DimensionIconCache 两级兜底）。</summary>
        private void DrawSpaceIcon(Rect pRect, UnitDimensionSpace pSpace)
        {
            Sprite sprite = DimensionIconCache.Get(pSpace);
            DrawSpriteRect(pRect, sprite, Color.white);
        }

        private void DrawSpriteRect(Rect pRect, Sprite pSprite, Color pColor)
        {
            if (pSprite == null) return;
            Texture2D tex = pSprite.texture;
            if (tex == null) return;
            Rect tr = pSprite.textureRect;
            Rect uv = new Rect(tr.x / tex.width, tr.y / tex.height, tr.width / tex.width, tr.height / tex.height);
            Color old = GUI.color;
            GUI.color = pColor;
            GUI.DrawTextureWithTexCoords(pRect, tex, uv);
            GUI.color = old;
        }

        private void DrawSpoke(Vector2 pCenter, float pAngleDeg, float pLength, float pThickness, Color pColor)
        {
            Matrix4x4 old = GUI.matrix;
            GUIUtility.RotateAroundPivot(pAngleDeg, pCenter);
            DrawTint(new Rect(pCenter.x - pLength * 0.5f, pCenter.y - pThickness * 0.5f, pLength, pThickness), _cosWhiteTex, pColor);
            GUI.matrix = old;
        }
        #endregion
    }
}
