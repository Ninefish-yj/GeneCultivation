namespace Code.UI
{
    /// <summary>
    /// 单位面板悬浮提示的纯布局计算（无 UnityEngine 依赖，可单测）：
    /// 首选光标右下侧，越界自动翻到左侧 / 上方，最后夹在屏幕安全边距内。
    /// </summary>
    public static class UnitHintLayout
    {
        public const float DefaultGap = 18f;
        public const float DefaultMargin = 8f;

        public static void Place(float pCursorX, float pCursorY, float pWidth, float pHeight,
            float pScreenW, float pScreenH, out float pX, out float pY,
            float pGap = DefaultGap, float pMargin = DefaultMargin)
        {
            float maxX = pScreenW - pWidth - pMargin;
            if (maxX < pMargin) maxX = pMargin;
            float maxY = pScreenH - pHeight - pMargin;
            if (maxY < pMargin) maxY = pMargin;

            float x = pCursorX + pGap;
            if (x > maxX) x = pCursorX - pGap - pWidth;
            if (x > maxX) x = maxX;
            if (x < pMargin) x = pMargin;

            float y = pCursorY + pGap;
            if (y > maxY) y = pCursorY - pGap - pHeight;
            if (y > maxY) y = maxY;
            if (y < pMargin) y = pMargin;

            pX = x;
            pY = y;
        }

        /// <summary>宽度自适应但设上下限：内容宽夹在 [minWidth, maxWidth] 且不超过屏幕宽减安全边距。</summary>
        public static float ClampWidth(float pIdealWidth, float pMinWidth, float pMaxWidth, float pScreenW, float pMargin = DefaultMargin)
        {
            float cap = pMaxWidth;
            float screenCap = pScreenW - pMargin * 2f;
            if (cap > screenCap) cap = screenCap;
            if (cap < pMinWidth) cap = pMinWidth;
            float w = pIdealWidth;
            if (w < pMinWidth) w = pMinWidth;
            if (w > cap) w = cap;
            return w;
        }
    }
}
