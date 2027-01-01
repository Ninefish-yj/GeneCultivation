using System;
using System.Collections.Generic;

namespace Code.Dimension
{
    /// <summary>黄金角分散方向，矩形间距按地图实际边界计算。坐标只用于场景摆放。</summary>
    internal static class DimensionSceneLayout
    {
        internal const int Gap = 16;
        private const double GoldenAngle = 2.399963229728653;

        internal static DimensionMapRect Arrange(int width, int height, IList<DimensionMapRect> worlds)
        {
            if (width <= 0 || height <= 0) throw new ArgumentOutOfRangeException(nameof(width));
            var placed = new List<DimensionMapRect> { new DimensionMapRect(0, 0, width, height) };
            var pending = new List<DimensionMapRect>();
            // 先占用档案中的位置。插入低编号主人、继承或删除其他地图都不应导致整体移位。
            foreach (var world in worlds)
            {
                if (world.Width < 1 || world.Height < 1) throw new ArgumentException("独立地图需要有效尺寸");
                if (Free(world, placed)) placed.Add(world);
                else pending.Add(world);
            }
            foreach (var world in pending)
            {
                int index = placed.Count - 1;
                double angle = index * GoldenAngle;
                double dx = Math.Cos(angle), dy = Math.Sin(angle);
                double edge = Math.Min(((width + world.Width) * 0.5 + Gap) / Math.Abs(dx),
                    ((height + world.Height) * 0.5 + Gap) / Math.Abs(dy));
                double step = Math.Max(world.Width, world.Height) + Gap;
                double distance = edge + step * (0.15 + 0.42 * (0.5 + 0.5 * Math.Sin(index * 5.13)));
                do
                {
                    world.X = checked((int)Math.Round((width - world.Width) * 0.5 + dx * distance));
                    world.Y = checked((int)Math.Round((height - world.Height) * 0.5 + dy * distance));
                    distance += step * 0.5;
                } while (!Free(world, placed));
                placed.Add(world);
            }
            int minX = 0, minY = 0, maxX = width, maxY = height;
            foreach (var r in placed)
            {
                minX = Math.Min(minX, r.X);
                minY = Math.Min(minY, r.Y);
                maxX = Math.Max(maxX, checked(r.X + r.Width));
                maxY = Math.Max(maxY, checked(r.Y + r.Height));
            }
            return new DimensionMapRect(minX, minY, checked(maxX - minX), checked(maxY - minY));
        }

        private static bool Free(DimensionMapRect r, List<DimensionMapRect> placed)
        {
            foreach (var other in placed)
                if (r.X < (long)other.Right + Gap && other.X < (long)r.X + r.Width + Gap &&
                    r.Y < (long)other.Bottom + Gap && other.Y < (long)r.Y + r.Height + Gap) return false;
            return true;
        }
    }
}
