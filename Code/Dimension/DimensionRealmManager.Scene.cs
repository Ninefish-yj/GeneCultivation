using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Dimension
{
    public static partial class DimensionRealmManager
    {
        // 继承只改变主人编号。以空间本身为键，避免丢弃尚未保存的地形和单位。
        private static readonly Dictionary<UnitDimensionSpace, LiveWorld> _liveWorlds = new Dictionary<UnitDimensionSpace, LiveWorld>();
        private static readonly List<LiveWorld> _orderedWorlds = new List<LiveWorld>();
        private static double? _lastSceneTime;

        internal static void AdvanceLiveWorlds(double worldTime)
        {
            if (!Config.game_loaded || World.world == null || SmoothLoader.isLoading() || _loading != null) return;
            double elapsed = Math.Max(0, worldTime - (_lastSceneTime ?? worldTime));
            _lastSceneTime = worldTime;
            if (IsVisiting) AdvanceHomeSnapshot();
            ReconcileWorlds(elapsed);
            if (_orderedWorlds.Count == 0) return;
            Camera camera = World.world.camera;
            Vector3 center = camera.transform.position;
            float h = camera.orthographicSize, w = h * camera.aspect;
            var viewport = new Rect(center.x - w, center.y - h, 2 * w, 2 * h);
            foreach (var world in _orderedWorlds) world.Render(viewport);
        }

        private static void ReconcileWorlds(double elapsed)
        {
            bool rearrange = false;
            for (int i = _orderedWorlds.Count - 1; i >= 0; i--)
            {
                var world = _orderedWorlds[i];
                var space = world.Space;
                if (space != VisitingSpace && _spaces.TryGetValue(space.OwnerId, out var member) && member == space)
                {
                    // 新开辟的世界已复制当前时刻，只有上一帧存在的世界需要推进。
                    world.Advance(elapsed);
                    if (world.Bounds.Width == space.Region.Width && world.Bounds.Height == space.Region.Height)
                    {
                        if (i > 0 && _orderedWorlds[i - 1].Space.OwnerId > space.OwnerId) rearrange = true;
                        continue;
                    }
                    world.Save(); // 升级只扩建本图，保留旧坐标上的所有编辑。
                }
                world.Dispose();
                _liveWorlds.Remove(space);
                _orderedWorlds.RemoveAt(i);
                rearrange = true;
            }
            foreach (var space in _spaces.Values)
            {
                if (space == VisitingSpace || _liveWorlds.ContainsKey(space)) continue;
                var world = new LiveWorld(space);
                _liveWorlds.Add(space, world);
                _orderedWorlds.Add(world);
                rearrange = true;
            }
            if (!rearrange) return;
            _orderedWorlds.Sort((a, b) => a.Space.OwnerId.CompareTo(b.Space.OwnerId));
            var places = _orderedWorlds.ConvertAll(world => world.Bounds);
            var bounds = DimensionSceneLayout.Arrange(MapBox.width, MapBox.height, places);
            DimensionSceneCamera.SetBounds(bounds.Right, bounds.Bottom);
        }

        private static void FlushLiveWorlds()
        {
            foreach (var world in _orderedWorlds)
                if (world.Space != VisitingSpace && GetSpace(world.Space.OwnerId) == world.Space) world.Save();
        }

        internal static void ResetLiveWorlds()
        {
            foreach (var world in _orderedWorlds) world.Dispose();
            _orderedWorlds.Clear();
            _liveWorlds.Clear();
            _lastSceneTime = null;
            DimensionSceneCamera.Reset();
        }
    }
}
