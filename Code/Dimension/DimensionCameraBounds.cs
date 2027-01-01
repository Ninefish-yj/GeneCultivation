using System;

namespace Code.Dimension
{
    /// <summary>区分可移动的场景范围和可索引、可保存的主地图范围。</summary>
    internal readonly struct DimensionCameraBounds
    {
        internal readonly int Width, Height, MinX, MinY, MaxX, MaxY;
        internal bool Extended => MinX < 0 || MinY < 0 || MaxX > Width || MaxY > Height;

        internal DimensionCameraBounds(int width, int height, int maxX, int maxY)
            : this(width, height, 0, 0, maxX, maxY) { }

        internal DimensionCameraBounds(int width, int height, int minX, int minY, int maxX, int maxY)
        {
            if (width <= 0 || height <= 0) throw new ArgumentException("相机需要已初始化的主地图");
            if (maxX < minX || maxY < minY) throw new ArgumentException("维度场景边界顺序错误");
            Width = width;
            Height = height;
            MinX = Math.Min(0, minX);
            MinY = Math.Min(0, minY);
            MaxX = Math.Max(width, maxX);
            MaxY = Math.Max(height, maxY);
        }

        // 镜头中心可停在最外沿，地块索引和存档坐标使用半开区间。
        internal float ClampX(float x) => Math.Min(MaxX, Math.Max(MinX, x));
        internal float ClampY(float y) => Math.Min(MaxY, Math.Max(MinY, y));
        internal bool OutsideHome(float x, float y) => x < 0 || y < 0 || x >= Width || y >= Height;

        internal (int x, int y) HomeTile(int x, int y) =>
            (Math.Min(Width - 1, Math.Max(0, x)), Math.Min(Height - 1, Math.Max(0, y)));

        // 原版正交相机以视野半高表示缩放上限。居中后应能完整看到主世界和最远的维度。
        internal float ZoomLimit(float original, float aspect)
        {
            if (aspect <= 0) throw new ArgumentOutOfRangeException(nameof(aspect));
            if (!Extended) return original;
            float spanX = (float)MaxX - MinX, spanY = (float)MaxY - MinY;
            return Math.Max(original, Math.Max(spanX / aspect, spanY) * 0.5f);
        }

        internal (float x, float y) SavePosition(float x, float y) =>
            OutsideHome(x, y) ? (Width * 0.5f, Height * 0.5f) : (x, y);
    }
}
