using System.Collections.Generic;

namespace Code.Combat.Fx.Inscription
{
    /// <summary>
    /// 字环布局纯逻辑（#453）：把外环小篆铭文串、内环卢恩串换算成环上每字的角度/半径比/基准缩放/透明度。
    /// 不依赖 UnityEngine，可在纯逻辑测试工程内校验；几何口径对齐离线样板 seal-circle-preview。
    /// </summary>
    public static class InscriptionRingLayout
    {
        /// <summary>外环字半径比（相对法阵半径 R）。</summary>
        public const float OuterRadiusRatio = 0.88f;
        /// <summary>内环卢恩半径比。</summary>
        public const float InnerRadiusRatio = 0.60f;
        /// <summary>起始角：正上方（-90°）。</summary>
        public const float StartAngle = (float)(-System.Math.PI / 2.0);

        /// <summary>外环本字基准不透明度。</summary>
        public const float OuterAlpha = 0.94f;
        /// <summary>内环卢恩基准不透明度（冷白次级）。</summary>
        public const float InnerAlpha = 0.82f;

        /// <summary>单字布局结果。</summary>
        public readonly struct RingChar
        {
            public readonly char Char;
            public readonly float Angle;
            public readonly float RadiusRatio;
            public readonly float Scale;
            public readonly float Alpha;
            public readonly bool Rune;

            public RingChar(char pChar, float pAngle, float pRadiusRatio, float pScale, float pAlpha, bool pRune)
            {
                Char = pChar;
                Angle = pAngle;
                RadiusRatio = pRadiusRatio;
                Scale = pScale;
                Alpha = pAlpha;
                Rune = pRune;
            }
        }

        /// <summary>外环布局：仅取汉字，剔除非汉字（标点/拉丁字母等），等角排布。</summary>
        public static List<RingChar> Outer(string pZh)
        {
            var chars = new List<char>();
            if (string.IsNullOrEmpty(pZh)) return Build(chars, OuterRadiusRatio, OuterAlpha, false);
            foreach (char ch in pZh)
            {
                if (ch >= '\u4e00' && ch <= '\u9fff') chars.Add(ch);
            }
            return Build(chars, OuterRadiusRatio, OuterAlpha, false);
        }

        /// <summary>内环布局：卢恩串去空白后逐字等角排布，方向与外环相反。</summary>
        public static List<RingChar> Inner(string pRunes)
        {
            var chars = new List<char>();
            if (!string.IsNullOrEmpty(pRunes))
            {
                foreach (char ch in pRunes)
                {
                    if (!char.IsWhiteSpace(ch)) chars.Add(ch);
                }
            }
            return Build(chars, InnerRadiusRatio, InnerAlpha, true);
        }

        private static List<RingChar> Build(List<char> pChars, float pRadiusRatio, float pAlpha, bool pRune)
        {
            var result = new List<RingChar>(pChars.Count);
            int n = pChars.Count;
            if (n == 0) return result;
            float dir = pRune ? -1f : 1f;
            float pi = (float)System.Math.PI;
            for (int i = 0; i < n; i++)
            {
                float angle = StartAngle + dir * (i * pi * 2f / n);
                result.Add(new RingChar(pChars[i], angle, pRadiusRatio, 1f, pAlpha, pRune));
            }
            return result;
        }
    }
}
