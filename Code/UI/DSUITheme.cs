
using UnityEngine;

namespace Code.UI
{
    public static class DSUITheme
    {
        public static readonly Color WindowBg = new Color32(25, 24, 34, 255);
        public static readonly Color PanelBg = new Color32(32, 31, 43, 255);
        public static readonly Color CardBg = new Color32(43, 41, 56, 255);
        public static readonly Color CardBgActive = new Color32(59, 48, 37, 255);
        public static readonly Color InputBg = new Color32(19, 18, 29, 255);
        public static readonly Color HoverBg = new Color32(57, 52, 72, 255);
        public static readonly Color EnergyColor = new Color32(131, 214, 206, 255);

        public static readonly Color TitleText = new Color32(247, 241, 227, 255);
        public static readonly Color BodyText = new Color32(229, 223, 234, 255);
        public static readonly Color SecondaryText = new Color32(195, 187, 207, 255);
        public static readonly Color DimText = new Color32(174, 165, 189, 255);

        public static readonly Color AccentBlue = new Color32(153, 190, 232, 255);
        public static readonly Color AccentPurple = new Color32(194, 165, 239, 255);
        public static readonly Color AccentCyan = new Color32(149, 218, 230, 255);
        public static readonly Color AccentGold = new Color32(232, 200, 122, 255);
        public static readonly Color AccentLime = new Color32(212, 228, 145, 255);
        public static readonly Color DangerRed = new Color32(239, 137, 132, 255);
        public static readonly Color SuccessGreen = new Color32(155, 217, 167, 255);
        public static readonly Color WarningOrange = new Color32(240, 179, 120, 255);

        public static readonly Color BorderLight = new Color32(121, 111, 132, 255);
        public static readonly Color BorderDark = new Color32(75, 69, 90, 255);
        public static readonly Color Separator = new Color32(89, 81, 104, 255);

        public static Color GetTierColor(int tier)
        {
            switch (tier)
            {
                case 1: return new Color(0.55f, 0.70f, 0.90f);
                case 2: return new Color(0.50f, 0.74f, 0.88f);
                case 3: return new Color(0.50f, 0.76f, 0.70f);
                case 4: return new Color(0.56f, 0.78f, 0.60f);
                case 5: return new Color(0.70f, 0.78f, 0.52f);
                case 6: return new Color(0.82f, 0.76f, 0.48f);
                case 7: return new Color(0.85f, 0.68f, 0.46f);
                case 8: return new Color(0.84f, 0.58f, 0.42f);
                case 9: return new Color(0.82f, 0.52f, 0.48f);
                case 10: return new Color(0.80f, 0.50f, 0.60f);
                case 11: return new Color(0.65f, 0.54f, 0.76f);
                case 12: return new Color(0.55f, 0.52f, 0.82f);
                case 13: return new Color(0.88f, 0.80f, 0.55f);
                default: return BodyText;
            }
        }

        private static Texture2D _windowBgTexture;
        private static Texture2D _cardBgTexture;
        private static Texture2D _titleBarBgTexture;
        private static Texture2D _buttonNormalTexture;
        private static Texture2D _buttonHoverTexture;
        private static Texture2D _buttonActiveTexture;
        private static Texture2D _inputBgTexture;

        public static Texture2D WindowBgTexture
        {
            get
            {
                if (_windowBgTexture == null)
                    _windowBgTexture = MakeGradientTexture(
                        Color.Lerp(WindowBg, PanelBg, 0.55f),
                        new Color(WindowBg.r * 0.86f, WindowBg.g * 0.86f, WindowBg.b * 0.90f, 1f));
                return _windowBgTexture;
            }
        }


        public static Texture2D TitleBarBgTexture
        {
            get
            {
                if (_titleBarBgTexture == null)
                    _titleBarBgTexture = MakeGradientTexture(
                        new Color(PanelBg.r * 1.15f, PanelBg.g * 1.15f, PanelBg.b * 1.18f, 1f),
                        new Color(WindowBg.r * 1.05f, WindowBg.g * 1.05f, WindowBg.b * 1.08f, 1f));
                return _titleBarBgTexture;
            }
        }

        public static Texture2D CardBgTexture
        {
            get
            {
                if (_cardBgTexture == null)
                    _cardBgTexture = MakeGradientTexture(
                        new Color(CardBg.r * 1.08f, CardBg.g * 1.08f, CardBg.b * 1.08f, CardBg.a),
                        new Color(CardBg.r * 0.94f, CardBg.g * 0.94f, CardBg.b * 0.96f, CardBg.a));
                return _cardBgTexture;
            }
        }

        public static Texture2D ButtonNormalTexture
        {
            get
            {
                if (_buttonNormalTexture == null)
                    _buttonNormalTexture = CosmicCanvas.RoundedTex(24, 5f, CardBg, BorderDark, 0.22f);
                return _buttonNormalTexture;
            }
        }

        public static Texture2D ButtonHoverTexture
        {
            get
            {
                if (_buttonHoverTexture == null)
                    _buttonHoverTexture = CosmicCanvas.RoundedTex(24, 5f, HoverBg, AccentBlue, 0.38f);
                return _buttonHoverTexture;
            }
        }

        public static Texture2D ButtonActiveTexture
        {
            get
            {
                if (_buttonActiveTexture == null)
                    _buttonActiveTexture = CosmicCanvas.RoundedTex(24, 5f, CardBgActive, AccentGold, 0.18f);
                return _buttonActiveTexture;
            }
        }

        public static Texture2D InputBgTexture
        {
            get
            {
                if (_inputBgTexture == null)
                    _inputBgTexture = CosmicCanvas.RoundedTex(24, 5f, InputBg, BorderLight, 0f);
                return _inputBgTexture;
            }
        }

        private static Texture2D _accentBlueTexture;
        public static Texture2D AccentBlueTexture
        {
            get
            {
                if (_accentBlueTexture == null)
                    _accentBlueTexture = MakeSolidTexture(AccentBlue);
                return _accentBlueTexture;
            }
        }

        private static Texture2D _accentLimeTexture;
        public static Texture2D AccentLimeTexture
        {
            get
            {
                if (_accentLimeTexture == null)
                    _accentLimeTexture = MakeSolidTexture(AccentLime);
                return _accentLimeTexture;
            }
        }

        private static readonly Texture2D[] _tierGradientTextures = new Texture2D[14];
        public static Texture2D GetTierGradientTexture(int tier)
        {
            if (tier < 1 || tier > 13) tier = 1;
            if (_tierGradientTextures[tier] == null)
            {
                Color tierColor = GetTierColor(tier);
                Color darkColor = new Color(tierColor.r * 0.35f, tierColor.g * 0.35f, tierColor.b * 0.35f, 1f);
                _tierGradientTextures[tier] = MakeGradientTexture(tierColor, darkColor);
            }
            return _tierGradientTextures[tier];
        }

        private static Texture2D MakeSolidTexture(Color color)
        {
            var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
            var pixels = new Color[16];
            for (int i = 0; i < 16; i++) pixels[i] = color;
            tex.SetPixels(pixels);
            tex.Apply();
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.hideFlags = HideFlags.HideAndDontSave;
            return tex;
        }

        private static Texture2D MakeGradientTexture(Color top, Color bottom)
        {
            var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
            var pixels = new Color[16];
            for (int y = 0; y < 4; y++)
            {
                float t = y / 3f;
                Color c = Color.Lerp(bottom, top, t);
                for (int x = 0; x < 4; x++)
                    pixels[y * 4 + x] = c;
            }
            tex.SetPixels(pixels);
            tex.Apply();
            tex.wrapMode = TextureWrapMode.Clamp;
            tex.hideFlags = HideFlags.HideAndDontSave;
            return tex;
        }
    }
}
