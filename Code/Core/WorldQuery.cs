
using System.Collections.Generic;

namespace Code.Core
{
    public static class WorldQuery
    {
        public static List<Actor> SnapshotNearby(WorldTile pTile, int pChunkRadius, float pTileRadius = 0f, bool pRandom = false)
        {
            var result = new List<Actor>();
            if (pTile == null) return result;
            try
            {
                foreach (Actor a in Finder.getUnitsFromChunk(pTile, pChunkRadius, pTileRadius, pRandom))
                {
                    if (a != null) result.Add(a);
                }
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("WorldQuery", __safeEx); }
            return result;
        }
    }
}
