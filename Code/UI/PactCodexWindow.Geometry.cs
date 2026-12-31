using System;

namespace Code.UI
{
    /// <summary>书页在内容区内排版，翻页和页码始终使用同一跨页数。</summary>
    internal struct PactBookGeometry
    {
        public UiBox Paper, Left, Right, Previous, Next, Last, Counter;
        public float PadX, PadY;
        public int Step => Right.IsDefault ? 1 : 2;

        public static UiBox FitWindow(UiBox safe, UiBox requested, bool positioned)
        {
            const float edge = 12f;
            float w = Math.Min(safe.W - edge * 2f, requested.W > 0f ? Math.Max(360f, requested.W) : 860f);
            float h = Math.Min(safe.H - edge * 2f, requested.H > 0f ? Math.Max(320f, requested.H) : 620f);
            float x = positioned ? Math.Max(safe.X + edge, Math.Min(requested.X, safe.Right - edge - w))
                                 : safe.X + (safe.W - w) * 0.5f;
            float y = positioned ? Math.Max(safe.Y + edge, Math.Min(requested.Y, safe.Bottom - edge - h))
                                 : safe.Y + (safe.H - h) * 0.5f;
            return new UiBox(x, y, w, h);
        }

        public static PactBookGeometry Compute(float width, float height, float barHeight)
        {
            const float inset = 12f;
            float barY = height - barHeight - inset;
            var paper = new UiBox(inset, inset, width - inset * 2f, barY - 2f * inset);
            bool spread = paper.W >= 600f && paper.H >= 270f;
            float pageW = spread ? (paper.W - 18f) / 2f : paper.W;
            float navW = Math.Min(56f, width * 0.13f);
            float lastW = Math.Min(42f, navW);
            float nextX = width - 20f - lastW - 6f - navW;
            float reserve = width - nextX + 6f;
            return new PactBookGeometry
            {
                Paper = paper,
                Left = new UiBox(inset, inset, pageW, paper.H),
                Right = spread ? new UiBox(paper.Right - pageW, inset, pageW, paper.H) : default(UiBox),
                PadX = Math.Min(24f, pageW * 0.06f),
                PadY = Math.Min(20f, paper.H * 0.07f),
                Previous = new UiBox(20f, barY, navW, barHeight),
                Next = new UiBox(nextX, barY, navW, barHeight),
                Last = new UiBox(width - 20f - lastW, barY, lastW, barHeight),
                Counter = new UiBox(reserve, barY, width - reserve * 2f, barHeight)
            };
        }

        public int SpreadStart(int index, int count)
        {
            int page = Math.Max(0, Math.Min(index, count - 1));
            return page - page % Step;
        }
    }
}
