using System;

namespace Code.UI
{
    /// <summary>
    /// 字号缩放纯逻辑（不依赖 Unity，供启动默认值与单测使用）：
    /// · 默认策略：PC 保持 1.0；触屏/移动端按屏幕短边与 DPI 给 1.15 / 1.25 / 1.35 档；
    /// · 用户手动调过 UiFontScale 后不再覆盖（由调用方传 userManual）；
    /// · 最小可读字号：基准字号低于 12 时按 12 计，再乘缩放系数（手机 1.35 档 → 至少 16px 等效）。
    /// </summary>
    public static class UiFontAutoScale
    {
        public const float MinScale = 1.0f;
        /// <summary>字形倍率上限：与 <c>GeneCultivationConfig.MaxFontScale</c>（3.0）对齐，否则 2.0–3.0 区间框放大而字不放大。</summary>
        public const float MaxScale = 3.0f;
        public const int MinBaseFont = 12;

        public static float ClampScale(float pScale)
        {
            if (pScale < MinScale) return MinScale;
            if (pScale > MaxScale) return MaxScale;
            return pScale;
        }

        /// <summary>按设备类型推导默认字号系数。shortSide = min(width, height) 像素，dpi &lt;= 0 视为未知。</summary>
        public static float ComputeDefault(float pShortSide, float pDpi, bool pIsMobile)
        {
            if (!pIsMobile) return 1.0f;
            if (pDpi >= 400f || pShortSide >= 1080f) return 1.35f;
            if (pDpi >= 300f || pShortSide >= 720f) return 1.25f;
            if (pShortSide > 0f || pDpi > 0f) return 1.15f;
            return 1.25f; // 移动端但取不到分辨率时的保守档
        }

        /// <summary>启动解析：用户手动调过 → 尊重用户值；否则用设备推导默认值。</summary>
        public static float ResolveStartup(float pWidth, float pHeight, float pDpi, bool pIsMobile, float pSaved, bool pUserManual)
        {
            if (pUserManual) return ClampScale(pSaved);
            float shortSide = pWidth < pHeight ? pWidth : pHeight;
            return ClampScale(ComputeDefault(shortSide, pDpi, pIsMobile));
        }

        /// <summary>唯一字号换算：基准字号先抬到至少 12，再乘系数并取整。</summary>
        public static int ScaleFont(int pBaseFont, float pScale)
        {
            if (pBaseFont <= 0) return pBaseFont;
            int baseFont = pBaseFont < MinBaseFont ? MinBaseFont : pBaseFont;
            float s = ClampScale(pScale);
            int scaled = (int)Math.Round(baseFont * s);
            return scaled < 6 ? 6 : scaled;
        }

        /// <summary>行高估算（1.45 倍字号 + 1），供布局自检与面板预留高度。</summary>
        public static float LineHeight(int pBaseFont, float pScale)
        {
            int fs = ScaleFont(pBaseFont, pScale);
            return (float)Math.Ceiling(fs * 1.45f) + 1f;
        }

        /// <summary>
        /// 估算一行文本在给定宽度内是否放得下：CJK 字符按 1 字宽、ASCII 按 0.56 字宽粗估。
        /// 返回 true 表示不截断。用于多分辨率×多字号静态自检（不依赖 UnityEngine 文本测量）。
        /// </summary>
        public static bool FitsLine(string pText, float pWidth, int pBaseFont, float pScale)
        {
            if (string.IsNullOrEmpty(pText)) return true;
            int fs = ScaleFont(pBaseFont, pScale);
            double w = 0.0;
            for (int i = 0; i < pText.Length; i++)
            {
                char c = pText[i];
                w += c > 0x2E7F ? fs : fs * 0.56;
            }
            return w <= pWidth + 0.5;
        }

        /// <summary>整块可用高度是否能容纳 pLines 行（每行按 LineHeight 计）。</summary>
        public static bool FitsBlock(int pLines, float pHeight, int pBaseFont, float pScale)
        {
            if (pLines <= 0) return true;
            return LineHeight(pBaseFont, pScale) * pLines <= pHeight + 0.5f;
        }

        /// <summary>
        /// 行高兜底（唯一口径，UIScale.FitRow 与单测共用）：
        /// 取「设计下限（屏幕像素）」与「当前倍率下的行高 + 内边距」的较大者。
        /// 设计下限不乘倍率，所以 1.0 档视觉不变，只在字放大到装不下时才把行顶开。
        /// </summary>
        public static float FitRow(float pDesignMin, int pBaseFont, float pScale, float pPad = 8f)
        {
            if (pDesignMin < 0f) pDesignMin = 0f;
            float lh = LineHeight(pBaseFont, pScale);
            return Math.Max(pDesignMin, lh + pPad * ClampScale(pScale));
        }
    }
}
