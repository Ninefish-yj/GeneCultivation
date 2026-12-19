using System.Collections.Generic;
using UnityEngine;

namespace Code.Core
{
    public static class WorldSafe
    {
        public static bool TryGetAliveUnits(out List<Actor> units)
        {
            units = null;
            try
            {
                var world = World.world;
                if (world == null) return false;

                var wu = world.units;
                if (wu == null) return false;

                units = wu.units_only_alive;
                return units != null;
            }
            catch (System.Exception __safeEx)
            { Code.Core.Safe.Report("WorldSafe", __safeEx); units = null; return false; }
        }

        public static MapBox GetWorld()
        {
            try
            {
                return World.world;
            }
            catch (System.Exception __safeEx)
            { Code.Core.Safe.Report("WorldSafe", __safeEx); return null; }
        }

        public static bool IsWorldLoaded()
        {
            try
            {
                return World.world != null && World.world.units != null;
            }
            catch (System.Exception __safeEx)
            { Code.Core.Safe.Report("WorldSafe", __safeEx); return false; }
        }

        public static int GetAliveCount()
        {
            if (TryGetAliveUnits(out var units))
            {
                return units.Count;
            }
            return 0;
        }
    }
}
