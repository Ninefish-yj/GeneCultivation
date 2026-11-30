
using UnityEngine;

namespace Code.UI
{
    public static class DSUITheme
    {
        public static Color WindowBg = new Color(0.12f, 0.13f, 0.16f, 1f);
        public static Color PanelBg = new Color(0.15f, 0.16f, 0.20f, 1f);
        public static Color CardBg = new Color(0.18f, 0.19f, 0.23f, 1f);
        public static Color CardBgActive = new Color(0.31f, 0.29f, 0.23f, 1f);
        public static Color InputBg = new Color(0.10f, 0.11f, 0.14f, 1f);
        public static Color HoverBg = new Color(0.23f, 0.24f, 0.29f, 1f);

                        public static Color EnergyColor = new Color(0.50f, 0.72f, 0.75f, 1f);

        public static Color TitleText = new Color(0.95f, 0.93f, 0.88f, 1f);
        public static Color BodyText = new Color(0.85f, 0.85f, 0.82f, 1f);
        public static Color SecondaryText = new Color(0.66f, 0.67f, 0.66f, 1f);
        public static Color DimText = new Color(0.50f, 0.51f, 0.51f, 1f);

        public static Color AccentBlue = new Color(0.62f, 0.72f, 0.85f, 1f);
        public static Color AccentPurple = new Color(0.58f, 0.54f, 0.74f, 1f);
        public static Color AccentCyan = new Color(0.52f, 0.70f, 0.78f, 1f);
        public static Color AccentGold = new Color(0.88f, 0.78f, 0.55f, 1f);
        public static Color AccentLime = new Color(0.72f, 0.86f, 0.35f, 1f);
        public static Color DangerRed = new Color(0.85f, 0.50f, 0.48f, 1f);
        public static Color SuccessGreen = new Color(0.58f, 0.78f, 0.60f, 1f);
        public static Color WarningOrange = new Color(0.88f, 0.66f, 0.45f, 1f);

        public static Color BorderLight = new Color(0.40f, 0.42f, 0.48f, 1f);
        public static Color BorderDark = new Color(0.22f, 0.23f, 0.27f, 1f);
        public static Color Separator = new Color(0.32f, 0.34f, 0.38f, 0.9f);

        private static Color[] _skinRestore;
        private static readonly Color Mint = new Color(0.910f, 0.784f, 0.478f, 1f);
        private static readonly Color SilverLime = new Color(0.957f, 0.875f, 0.659f, 1f);
        private static readonly Color SilverLine = new Color(0.910f, 0.784f, 0.478f, 1f);

        public static void PushSilver()
        {
            _skinRestore = new Color[]
            {
                WindowBg, PanelBg, CardBg, CardBgActive, InputBg, HoverBg, EnergyColor,
                TitleText, BodyText, SecondaryText, DimText,
                AccentBlue, AccentPurple, AccentCyan, AccentGold, DangerRed, SuccessGreen, WarningOrange,
                BorderLight, BorderDark, Separator, AccentLime
            };
            WindowBg      = new Color(0.043f, 0.027f, 0.078f, 1f);
            PanelBg       = new Color(0.075f, 0.051f, 0.133f, 1f);
            CardBg        = new Color(0.094f, 0.063f, 0.157f, 1f);
            CardBgActive  = new Color(0.165f, 0.125f, 0.063f, 1f);
            InputBg       = new Color(0.031f, 0.020f, 0.063f, 1f);
            HoverBg       = new Color(0.118f, 0.086f, 0.200f, 1f);
            EnergyColor   = Mint;
            TitleText     = new Color(0.902f, 0.882f, 0.941f, 1f);
            BodyText      = new Color(0.718f, 0.690f, 0.784f, 1f);
            SecondaryText = new Color(0.486f, 0.459f, 0.565f, 1f);
            DimText       = new Color(0.306f, 0.282f, 0.376f, 1f);
            AccentBlue    = Mint;
            AccentPurple  = Mint;
            AccentCyan    = Mint;
            AccentGold    = Mint;
            DangerRed     = new Color(0.831f, 0.416f, 0.416f, 1f);
            SuccessGreen  = new Color(0.561f, 0.780f, 0.600f, 1f);
            WarningOrange = new Color(0.878f, 0.659f, 0.416f, 1f);
            BorderLight   = new Color(SilverLine.r, SilverLine.g, SilverLine.b, 0.24f);
            BorderDark    = new Color(SilverLine.r, SilverLine.g, SilverLine.b, 0.10f);
            Separator     = new Color(SilverLine.r, SilverLine.g, SilverLine.b, 0.18f);
            AccentLime    = SilverLime;
            InvalidateTextures();
        }

        public static void Pop()
        {
            if (_skinRestore == null) return;
            Color[] v = _skinRestore;
            int i = 0;
            WindowBg = v[i++]; PanelBg = v[i++]; CardBg = v[i++]; CardBgActive = v[i++];
            InputBg = v[i++]; HoverBg = v[i++]; EnergyColor = v[i++];
            TitleText = v[i++]; BodyText = v[i++]; SecondaryText = v[i++]; DimText = v[i++];
            AccentBlue = v[i++]; AccentPurple = v[i++]; AccentCyan = v[i++]; AccentGold = v[i++];
            DangerRed = v[i++]; SuccessGreen = v[i++]; WarningOrange = v[i++];
            BorderLight = v[i++]; BorderDark = v[i++]; Separator = v[i++]; AccentLime = v[i++];
            _skinRestore = null;
            InvalidateTextures();
        }

        private static void InvalidateTextures()
        {
            _windowBgTexture = null;
            _cardBgTexture = null;
            _titleBarBgTexture = null;
            _buttonNormalTexture = null;
            _buttonHoverTexture = null;
            _buttonActiveTexture = null;
            _inputBgTexture = null;
            _accentBlueTexture = null;
            _accentLimeTexture = null;
            for (int k = 0; k < _tierGradientTextures.Length; k++) _tierGradientTextures[k] = null;
        }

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
                    _buttonNormalTexture = MakeGradientTexture(new Color(0.28f, 0.30f, 0.36f, 1f), new Color(0.20f, 0.21f, 0.26f, 1f));
                return _buttonNormalTexture;
            }
        }

        public static Texture2D ButtonHoverTexture
        {
            get
            {
                if (_buttonHoverTexture == null)
                    _buttonHoverTexture = MakeGradientTexture(new Color(0.34f, 0.36f, 0.42f, 1f), new Color(0.26f, 0.28f, 0.33f, 1f));
                return _buttonHoverTexture;
            }
        }

        public static Texture2D ButtonActiveTexture
        {
            get
            {
                if (_buttonActiveTexture == null)
                    _buttonActiveTexture = MakeGradientTexture(AccentGold, new Color(0.68f, 0.60f, 0.42f, 1f));
                return _buttonActiveTexture;
            }
        }

        public static Texture2D InputBgTexture
        {
            get
            {
                if (_inputBgTexture == null)
                    _inputBgTexture = MakeSolidTexture(InputBg);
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
            tex.wrapMode = TextureWrapMode.Repeat;
            return tex;
        }

        private static Texture2D MakeGradientTexture(Color top, Color bottom)
        {
            var tex = new Texture2D(4, 4, TextureFormat.RGBA32, false);
            var pixels = new Color[16];
            for (int y = 0; y < 4; y++)
            {
                float t = y / 3f;
                Color c = Color.Lerp(top, bottom, t);
                for (int x = 0; x < 4; x++)
                    pixels[y * 4 + x] = c;
            }
            tex.SetPixels(pixels);
            tex.Apply();
            tex.wrapMode = TextureWrapMode.Repeat;
            return tex;
        }
    }
}



