using System;
using System.Collections.Generic;

namespace Code.Dimension
{
    /// <summary>在副本中规划本轮布局，只有全部雕刻或原版重载完成后才发布新矩形。</summary>
    public sealed class DimensionLayout
    {
        public readonly WorldDimensionMeta Canvas;
        public readonly bool NeedExpand;
        public readonly List<DimensionRealMapRules.CarveRequest> Carves = new List<DimensionRealMapRules.CarveRequest>();
        private readonly List<UnitDimensionSpace> _planned = new List<UnitDimensionSpace>();

        public DimensionLayout(WorldDimensionMeta world, IEnumerable<UnitDimensionSpace> spaces, int width, int height)
        {
            Canvas = new WorldDimensionMeta
            {
                MainRegion = world.MainRegion?.Clone(), CanvasZonesX = world.CanvasZonesX,
                CanvasZonesY = world.CanvasZonesY, LastLaneBottom = world.LastLaneBottom
            };
            var starts = new Dictionary<long, int>();
            foreach (UnitDimensionSpace space in spaces)
            {
                DimensionSpaceRegion r = space.Region;
                if (r != null && r.Carved)
                {
                    if (!r.IsValid || r.X + r.Width > width || r.Y + r.Height > height ||
                        !r.Contains(r.GateX, r.GateY) || !r.Contains(r.AnchorX, r.AnchorY))
                        throw new InvalidOperationException("已雕刻区域与存档地图不符 " + space.OwnerId);
                    starts.Add(space.OwnerId, r.X + r.Width);
                }
                _planned.Add(new UnitDimensionSpace { OwnerId = space.OwnerId, Size = space.Size, Region = r?.Clone() });
            }
            _planned.Sort((a, b) => a.OwnerId.CompareTo(b.OwnerId));
            NeedExpand = DimensionRealMapRules.LayoutWorld(Canvas, _planned, width, height);
            foreach (UnitDimensionSpace space in _planned)
            {
                DimensionSpaceRegion r = space.Region;
                if (!starts.TryGetValue(space.OwnerId, out int from)) from = r.X;
                if (from < r.X + r.Width)
                    Carves.Add(new DimensionRealMapRules.CarveRequest { Region = r, Seed = r.TerrainSeed, CarveFromX = from });
            }
        }

        public void Publish(WorldDimensionMeta world, Dictionary<long, UnitDimensionSpace> spaces)
        {
            world.MainRegion = Canvas.MainRegion;
            world.CanvasZonesX = Canvas.CanvasZonesX;
            world.CanvasZonesY = Canvas.CanvasZonesY;
            foreach (UnitDimensionSpace plan in _planned)
            {
                UnitDimensionSpace space = spaces[plan.OwnerId];
                // 旧档尚未有真实矩形，原有待处理事件首次布局时沿用锚点落地规则。
                if (space.Region == null && space.PendingEventType != 0)
                {
                    space.PendingEventX = plan.Region.AnchorX;
                    space.PendingEventY = plan.Region.AnchorY;
                }
                plan.Region.Carved = true;
                space.Region = plan.Region;
            }
        }
    }
}
