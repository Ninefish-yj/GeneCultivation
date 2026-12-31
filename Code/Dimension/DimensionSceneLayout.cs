using System;
using System.Collections.Generic;

namespace Code.Dimension
{
    /// <summary>以原版地格为单位，在活动地图右侧分列放置各个独立坐标系。</summary>
    internal static class DimensionSceneLayout
    {
        internal const int Gap = 16;

        internal static DimensionMapRect Arrange(int width, int height, IList<DimensionMapRect> worlds)
        {
            if (width <= 0 || height <= 0) throw new ArgumentOutOfRangeException(nameof(width));
            var bounds = new DimensionMapRect(0, 0, width, height);
            int x = checked(width + Gap), y = 0;
            foreach (var world in worlds)
            {
                if (world.Width < 1 || world.Height < 1) throw new ArgumentException("独立地图需要有效尺寸");
                if (y > 0 && checked(y + world.Height) > height)
                {
                    x = checked(bounds.Right + Gap);
                    y = 0;
                }
                world.X = x;
                world.Y = y;
                bounds.Width = Math.Max(bounds.Width, checked(x + world.Width));
                bounds.Height = Math.Max(bounds.Height, checked(y + world.Height));
                y = checked(world.Bottom + Gap);
            }
            if (worlds.Count == 1) worlds[0].Y = Math.Max(0, (height - worlds[0].Height) / 2);
            return bounds;
        }
    }
}
