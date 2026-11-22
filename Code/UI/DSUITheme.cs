// ============================================================

using UnityEngine;

namespace Code.UI
{
    /// <summary>
    /// 基因修炼UI主题  柔和现代风格
    /// 低饱和深蓝灰背景 + 暖白文字 + 低饱和强调色
    /// </summary>
    public static class DSUITheme
    {
        // === 背景层（柔和深蓝灰，低饱和护眼）===
        // v0.59.13：字段改为可写，支持登神录银灰 HUD 换肤（PushSilver/Pop 快照还原）
        public static Color WindowBg = new Color(0.12f, 0.13f, 0.16f, 1f);      // 窗口底色  深蓝灰
        public static Color PanelBg = new Color(0.15f, 0.16f, 0.20f, 1f);       // 面板底色  中蓝灰
        public static Color CardBg = new Color(0.18f, 0.19f, 0.23f, 1f);        // 卡片底色  亮蓝灰
        public static Color CardBgActive = new Color(0.31f, 0.29f, 0.23f, 1f);   // 选中卡片底色  柔和金褐
        public static Color InputBg = new Color(0.10f, 0.11f, 0.14f, 1f);           // 输入框底色  深蓝灰
        public static Color HoverBg = new Color(0.23f, 0.24f, 0.29f, 1f);        // 悬停底色  亮蓝灰

        // === 体系颜色（柔和）===
                        public static Color EnergyColor = new Color(0.50f, 0.72f, 0.75f, 1f);       // 超能能量  灰青

        // === 文本层（暖白系，替代刺眼金色）===
        public static Color TitleText = new Color(0.95f, 0.93f, 0.88f, 1f);         // 标题文字  米白
        public static Color BodyText = new Color(0.85f, 0.85f, 0.82f, 1f);          // 正文文字  暖白
        public static Color SecondaryText = new Color(0.66f, 0.67f, 0.66f, 1f);     // 次要文字  柔和灰
        public static Color DimText = new Color(0.50f, 0.51f, 0.51f, 1f);           // 最淡文字  暗灰

        // === 强调色（低饱和点缀，少量金色）===
        public static Color AccentBlue = new Color(0.62f, 0.72f, 0.85f, 1f);        // 主强调  柔蓝
        public static Color AccentPurple = new Color(0.58f, 0.54f, 0.74f, 1f);      // 次强调  柔紫
        public static Color AccentCyan = new Color(0.52f, 0.70f, 0.78f, 1f);        // 亮强调  灰青
        public static Color AccentGold = new Color(0.88f, 0.78f, 0.55f, 1f);        // 金色强调  柔金
        public static Color AccentLime = new Color(0.72f, 0.86f, 0.35f, 1f);       // 荧光黄绿  HUD 状态/进度点缀
        public static Color DangerRed = new Color(0.85f, 0.50f, 0.48f, 1f);         // 危险  柔和红
        public static Color SuccessGreen = new Color(0.58f, 0.78f, 0.60f, 1f);      // 成功  柔和绿
        public static Color WarningOrange = new Color(0.88f, 0.66f, 0.45f, 1f);     // 警告  柔和橙

        // === 边框/分割线（柔灰）===
        public static Color BorderLight = new Color(0.40f, 0.42f, 0.48f, 1f);     // 亮色边框  柔灰
        public static Color BorderDark = new Color(0.22f, 0.23f, 0.27f, 1f);        // 深色边框  深灰
        public static Color Separator = new Color(0.32f, 0.34f, 0.38f, 0.9f);       // 分割线  中灰

        // === v0.59.15 星海紫金换肤（登神录）===
        // 深空紫黑底 + 暖金强调，参考星海命途界面。仅在 AbilityCodexPanel 绘制期间
        // PushSilver()，finally 中 Pop() 还原——其它窗口看到默认主题，零影响。
        // 注：方法名沿用 PushSilver（历史调用点），实际皮肤已由银灰改为星海紫金。
        private static Color[] _skinRestore;
        private static readonly Color Mint = new Color(0.910f, 0.784f, 0.478f, 1f);    // #E8C87A 暖金
        private static readonly Color SilverLime = new Color(0.957f, 0.875f, 0.659f, 1f); // #F4DFA8 亮金
        private static readonly Color SilverLine = new Color(0.910f, 0.784f, 0.478f, 1f);  // 金线基色

        public static void PushSilver()
        {
            _skinRestore = new Color[]
            {
                WindowBg, PanelBg, CardBg, CardBgActive, InputBg, HoverBg, EnergyColor,
                TitleText, BodyText, SecondaryText, DimText,
                AccentBlue, AccentPurple, AccentCyan, AccentGold, DangerRed, SuccessGreen, WarningOrange,
                BorderLight, BorderDark, Separator, AccentLime
            };
            WindowBg      = new Color(0.043f, 0.027f, 0.078f, 1f);   // #0B0714 深空紫黑
            PanelBg       = new Color(0.075f, 0.051f, 0.133f, 1f);   // #130D22
            CardBg        = new Color(0.094f, 0.063f, 0.157f, 1f);   // #181028
            CardBgActive  = new Color(0.165f, 0.125f, 0.063f, 1f);   // 激活：金褐暗染
            InputBg       = new Color(0.031f, 0.020f, 0.063f, 1f);   // #080510
            HoverBg       = new Color(0.118f, 0.086f, 0.200f, 1f);   // #1E1633
            EnergyColor   = Mint;
            TitleText     = new Color(0.902f, 0.882f, 0.941f, 1f);   // #E6E1F0 米白
            BodyText      = new Color(0.718f, 0.690f, 0.784f, 1f);   // #B7B0C8
            SecondaryText = new Color(0.486f, 0.459f, 0.565f, 1f);   // #7C7590
            DimText       = new Color(0.306f, 0.282f, 0.376f, 1f);   // #4E4860
            AccentBlue    = Mint;
            AccentPurple  = Mint;
            AccentCyan    = Mint;
            AccentGold    = Mint;
            DangerRed     = new Color(0.831f, 0.416f, 0.416f, 1f);
            SuccessGreen  = new Color(0.561f, 0.780f, 0.600f, 1f);
            WarningOrange = new Color(0.878f, 0.659f, 0.416f, 1f);
            BorderLight   = new Color(SilverLine.r, SilverLine.g, SilverLine.b, 0.24f);  // 金发丝边
            BorderDark    = new Color(SilverLine.r, SilverLine.g, SilverLine.b, 0.10f);
            Separator     = new Color(SilverLine.r, SilverLine.g, SilverLine.b, 0.18f);
            AccentLime    = SilverLime;    // 状态点/进度/序号 亮金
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

        /// <summary>换肤后清空缓存纹理，使 getter 按新颜色重建（懒加载，仅重建一次）。</summary>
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

        // === 境界颜色（13阶柔和渐变，低饱和护眼）===
        public static Color GetTierColor(int tier)
        {
            switch (tier)
            {
                case 1: return new Color(0.55f, 0.70f, 0.90f);      // 超能者  柔雾蓝
                case 2: return new Color(0.50f, 0.74f, 0.88f);      // 共振者  灰青
                case 3: return new Color(0.50f, 0.76f, 0.70f);      // 强化者  青绿
                case 4: return new Color(0.56f, 0.78f, 0.60f);      // 突变者  柔绿
                case 5: return new Color(0.70f, 0.78f, 0.52f);      // 调控者  黄绿
                case 6: return new Color(0.82f, 0.76f, 0.48f);      // 场域者  柔金
                case 7: return new Color(0.85f, 0.68f, 0.46f);      // 具象者  柔橙
                case 8: return new Color(0.84f, 0.58f, 0.42f);      // 干涉者  陶土
                case 9: return new Color(0.82f, 0.52f, 0.48f);      // 解析者  柔和红
                case 10: return new Color(0.80f, 0.50f, 0.60f);     // 使徒级  柔玫红
                case 11: return new Color(0.65f, 0.54f, 0.76f);     // 登神级  柔紫
                case 12: return new Color(0.55f, 0.52f, 0.82f);     // 真神级  柔蓝紫
                case 13: return new Color(0.88f, 0.80f, 0.55f);     // 真神  柔金
                default: return BodyText;
            }
        }

        // === 纹理生成（运行时创建渐变纹理，无需外部贴图）===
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
                    // v0.57.0：纯色 → 竖向微渐变（上亮下暗）+ 顶部 1px 高光，
                    // 大面积平涂会显得像"贴纸"，一点点明暗差就能把窗口从背景里"立"起来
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
                    // v0.57.0：标题栏改为上亮下暗的竖向渐变，并在底边压一条暗线，
                    // 与内容区拉开层次（原来与窗口同色，标题栏"浮"不起来）
                    // v0.59.13：改为从 PanelBg/WindowBg 字段派生，换肤时自动跟随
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
                    // v0.57.0：卡片同样给一道极浅的竖向渐变，避免一整块死色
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

        // 蓝色强调纹理（用于进度条等）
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

        // 荧光绿强调纹理（HUD 进度条/状态填充）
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

        // 根据境界获取渐变纹理（用于境界卡片图标）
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

        // === 纹理生成工具 ===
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



