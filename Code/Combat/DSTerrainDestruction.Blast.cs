using System;
using System.Collections.Generic;

namespace Code.Combat
{
    public static partial class DSTerrainDestruction
    {
        private struct LavaRecord { public int X; public int Y; public double Time; }
        private static readonly List<LavaRecord> _ourLava = new List<LavaRecord>();

        private static void RegisterOurLava(WorldTile pTile)
        {
            try
            {
                if (pTile == null || World.world == null) return;
                _ourLava.Add(new LavaRecord { X = pTile.pos.x, Y = pTile.pos.y, Time = World.world.getCurWorldTime() });
                if (_ourLava.Count > 4000) _ourLava.RemoveRange(0, 1000);
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("DSTerrain", __safeEx); }
        }

        public static int CoolOldLava()
        {
            int cooled = 0;
            try
            {
                if (World.world == null || _ourLava.Count == 0) return 0;
                float years = Code.Core.GeneCultivationConfig.LavaCoolYears;
                if (years <= 0f) return 0;
                double now = World.world.getCurWorldTime();
                double limit = years * 60.0;
                for (int i = _ourLava.Count - 1; i >= 0; i--)
                {
                    var rec = _ourLava[i];
                    if (now - rec.Time < limit) continue;
                    _ourLava.RemoveAt(i);
                    try
                    {
                        var tile = World.world.GetTileSimple(rec.X, rec.Y);
                        if (tile == null) continue;
                        if (tile.Type != null && !tile.Type.liquid) continue;
                        Code.Core.Safe.Run("DSTerrain", () => { LavaHelper.coolDownLava(tile); });
                        Code.Core.Safe.Run("DSTerrain", () => { LavaHelper.removeLava(tile); });
                        cooled++;
                    }
                    catch (System.Exception __safeEx) { Code.Core.Safe.Report("DSTerrain", __safeEx); }
                }
                if (cooled > 0) Code.Core.DSDebug.Verbose($"[地形冷却] 已冷却 {cooled} 块岩浆（年限 {years:F0} 年）");
            }
            catch (Exception e) { Code.Core.Safe.Report("DSTerrain", e); }
            return cooled;
        }
    }
}