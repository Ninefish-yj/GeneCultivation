using System;

namespace Code.UI
{
    /// <summary>宽屏将标题和详情放在画布左侧，窄屏纵向排列。坐标统一使用 GUI 安全区。</summary>
    internal struct AbilityTreeFrameLayout
    {
        public UiBox Header, Card, Map, Navigation;

        public static AbilityTreeFrameLayout Resolve(UiBox safe, float scale, bool collapsed)
        {
            float gap = Math.Min(24f, Math.Min(safe.W, safe.H) * 0.025f);
            float navW = Math.Min(safe.W * 0.32f,
                Math.Max(Math.Min(310f, safe.W * 0.19f), 192f + 58f * (scale - 1f)));
            float w = safe.W - navW - gap * 2f;
            float h = safe.H - gap * 2f;
            float x = safe.X + gap, y = safe.Y + gap;
            float line = UiFontAutoScale.LineHeight(12, scale);
            float headerH = Math.Min(h * 0.30f, line * 3f + UiFontAutoScale.LineHeight(30, scale) + 22f);
            float noticeH = Math.Min(line + 10f, h * 0.12f);
            bool stacked = w < 552f;
            float cardW = stacked ? w : Math.Min(560f, Math.Max(280f, w * 0.38f));
            float available = h - headerH - noticeH;
            float cardH = stacked ? Math.Min(h * 0.37f, available * 0.58f) : available;
            if (collapsed) cardH = Math.Min(cardH, Math.Max(46f, line + 18f));
            float cardY = y + h - cardH;
            return new AbilityTreeFrameLayout
            {
                Navigation = new UiBox(safe.Right - navW, safe.Y, navW, safe.H),
                Header = new UiBox(x, y, cardW, headerH),
                Card = new UiBox(x, cardY, cardW, cardH),
                Map = stacked
                    ? new UiBox(x, y + headerH, w, available - cardH)
                    : new UiBox(x + cardW + gap, y, w - cardW - gap, h)
            };
        }
    }

    /// <summary>切换分辨率时重算排行窗口尺寸，拖动后仅约束位置。</summary>
    internal static class RankFrameLayout
    {
        // 留出上下各一行，覆盖滚动时的半行与边缘装饰。结束下标不含在范围内。
        internal static (int first, int end) VisibleRows(int count, float offset, float height, float stride)
        {
            int first = Math.Max(0, (int)Math.Floor(offset / stride) - 1);
            int end = Math.Min(count, (int)Math.Ceiling((offset + height) / stride) + 1);
            return (Math.Min(count, first), Math.Max(0, end));
        }

        public static UiBox Resolve(UiBox safe, float scale, float x, float y, bool center)
        {
            float inset = Math.Min(20f, Math.Min(safe.W, safe.H) * 0.025f);
            float w = Math.Min(safe.W - 2f * inset, 760f * scale);
            float h = Math.Min(safe.H - 2f * inset, 600f * scale);
            if (center)
            {
                x = safe.X + (safe.W - w) * 0.5f;
                y = safe.Y + (safe.H - h) * 0.5f;
            }
            return new UiBox(Math.Max(safe.X, Math.Min(safe.Right - w, x)),
                Math.Max(safe.Y, Math.Min(safe.Bottom - h, y)), w, h);
        }
    }
}
