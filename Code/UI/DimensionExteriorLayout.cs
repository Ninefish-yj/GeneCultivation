using System;

namespace Code.UI
{
    /// <summary>主地图投影到屏幕后，以地图边长为单位在边界外排列独立世界。</summary>
    internal static class DimensionExteriorLayout
    {
        internal static UiBox Place(UiBox home, bool right, int index, int count, int width, int height)
        {
            if (home.IsDefault || width <= 0 || height <= 0)
                throw new ArgumentException("维度与主世界均须具有有效边界");
            if (index < 0 || index >= count) throw new ArgumentOutOfRangeException(nameof(index));

            // 每列沿主世界边缘排列。空间变多时同时增加行列，避免最后一个空间落在镜头极限以外。
            int across = (int)Math.Ceiling(Math.Sqrt(count / 3d));
            int along = (count - 1) / across + 1;
            int band = index / along;
            int items = Math.Min(along, count - band * along);
            float span = right ? home.H : home.W;
            float step = span / Math.Max(2.5f * across, along);
            float offset = (index % along + 0.5f - items * 0.5f) * step;
            float distance = span * 0.05f + (band + 0.5f) * step;
            float x = right ? home.Right + distance : home.X + home.W * 0.5f + offset;
            float y = right ? home.Y + home.H * 0.5f + offset : home.Y - distance;
            float scale = 0.86f * step / Math.Max(width, height);
            float w = width * scale, h = height * scale;
            return new UiBox(x - w * 0.5f, y - h * 0.5f, w, h);
        }
    }
}
