using System;

namespace Code.Dimension
{
    /// <summary>区分可移动的场景范围和可索引、可保存的主地图范围。</summary>
    internal readonly struct DimensionCameraBounds
    {
        internal readonly int Width, Height, MaxX, MaxY;
        internal bool Extended => MaxX > Width || MaxY > Height;

        internal DimensionCameraBounds(int width, int height, int maxX, int maxY)
        {
            if (width <= 0 || height <= 0) throw new ArgumentException("相机需要已初始化的主地图");
            if (maxX < 0 || maxY < 0) throw new ArgumentException("维度场景边界不能为负");
            Width = width;
            Height = height;
            MaxX = Math.Max(width, maxX);
            MaxY = Math.Max(height, maxY);
        }

        internal bool OutsideHome(float x, float y) => x >= Width || y >= Height;

        internal (int x, int y) HomeTile(int x, int y) =>
            (Math.Min(Width - 1, Math.Max(0, x)), Math.Min(Height - 1, Math.Max(0, y)));

        // 原版正交相机以视野半高表示缩放上限。居中后应能完整看到主世界和最远的维度。
        internal float ZoomLimit(float original, float aspect)
        {
            if (aspect <= 0) throw new ArgumentOutOfRangeException(nameof(aspect));
            return Extended ? Math.Max(original, Math.Max(MaxX / aspect, MaxY) * 0.5f) : original;
        }

        internal (float x, float y) SavePosition(float x, float y) =>
            OutsideHome(x, y) ? (Width * 0.5f, Height * 0.5f) : (x, y);
    }
}
