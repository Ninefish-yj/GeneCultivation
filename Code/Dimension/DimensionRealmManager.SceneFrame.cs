using UnityEngine;

namespace Code.Dimension
{
    public static partial class DimensionRealmManager
    {
        // 使用已摆放的实时地图。读档首帧、扩建重排时，存档位置与本地地形范围都不能代表显示区域。
        internal static Rect? SceneFrame(UnitDimensionSpace space)
        {
            if (!_liveWorlds.TryGetValue(space, out var world)) return null;
            var bounds = world.Bounds;
            return new Rect(bounds.X, bounds.Y, bounds.Width, bounds.Height);
        }
    }
}
