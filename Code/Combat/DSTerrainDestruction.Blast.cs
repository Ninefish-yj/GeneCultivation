
using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Core;

namespace Code.Combat
{
    public static partial class DSTerrainDestruction
    {
        public static int ForceForTier(int tier)
        {
            if (tier >= 13) return 4;
            if (tier >= 11) return 4;
            if (tier >= 9) return 3;
            if (tier >= 6) return 2;
            if (tier >= 4) return 1;
            return 0;
        }

        public static int FinalForce(int tier, DestructionScale scale, int extra = 0)
        {
            int f = ForceForTier(tier);
            switch (scale)
            {
                case DestructionScale.Light: f--; break;
                case DestructionScale.Heavy: f++; break;
                case DestructionScale.Ultimate: f += 2; break;
            }
            return Mathf.Clamp(f + extra, 0, 4);
        }

        private static readonly float[] TierRadiusMul =
        {
            1.00f, 1.00f, 1.00f,
            1.05f, 1.15f,
            1.25f, 1.35f, 1.45f,
            1.55f, 1.70f,
            1.85f, 2.00f, 2.20f
        };

        private static float ScaleRadius(int tier, DestructionScale scale, float baseR)
        {
            float k = scale == DestructionScale.Light ? 0.7f : scale == DestructionScale.Heavy ? 1.3f : 1.8f;
            float tierK = TierRadiusMul[Mathf.Clamp(tier - 1, 0, 12)];
            return Mathf.Clamp(baseR * tierK * k, 0.6f, 16f);
        }

        private struct LavaRecord { public int X; public int Y; public double Time; }
        private static readonly System.Collections.Generic.List<LavaRecord> _ourLava = new System.Collections.Generic.List<LavaRecord>();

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

        private static bool MagmaUnlocked(int tier) { return tier >= 11; }

        public static int Blast(Actor by, Vector2 at, float baseRadius, DestructionScale scale,
            Vector2? keep = null, bool fire = true, int extra = 0)
        {
            if (World.world == null) return 0;
            int tier = by != null ? Code.Data.CultivationData.GetRealmTier(by) : 0;
            int force = FinalForce(tier, scale, extra);
            if (force <= 0) return 0;
            float r = ScaleRadius(tier, scale, baseRadius);
            int count = 0;
            int minX = Mathf.Max(0, (int)(at.x - r));
            int maxX = Mathf.Min(MapBox.width - 1, (int)(at.x + r));
            int minY = Mathf.Max(0, (int)(at.y - r));
            int maxY = Mathf.Min(MapBox.height - 1, (int)(at.y + r));
            bool magma = fire && force >= 3 && MagmaUnlocked(tier);
            for (int x = minX; x <= maxX; x++)
            {
                for (int y = minY; y <= maxY; y++)
                {
                    if (Vector2.Distance(at, new Vector2(x, y)) > r) continue;
                    float edge = 1f - Vector2.Distance(at, new Vector2(x, y)) / r;
                    if (force <= 1 && UnityEngine.Random.value > 0.4f + edge * 0.6f) continue;
                    if (keep.HasValue && Vector2.Distance(keep.Value, new Vector2(x, y)) < 1.2f) continue;
                    if (ApplyForceToTile(x, y, force, magma)) count++;
                }
            }
            if (count > 0)
            {
                Code.Core.Safe.Run("DSTerrain", () => { World.world.resetRedrawTimer(); });
            }
            return count;
        }

        public static int Furrow(Actor by, Vector2 a, Vector2 b, float width, DestructionScale scale,
            Vector2? keep = null, int extra = 0)
        {
            if (World.world == null) return 0;
            int tier = by != null ? Code.Data.CultivationData.GetRealmTier(by) : 0;
            int force = FinalForce(tier, scale, extra);
            if (force <= 0) return 0;
            float w = Mathf.Clamp(width * (tier >= 13 ? 1.7f : tier >= 11 ? 1.4f : tier >= 9 ? 1.25f : 1f), 0.5f, 6f);
            Vector2 dir = b - a;
            float dist = dir.magnitude;
            if (dist < 0.5f) dist = 1f;
            dir /= dist;
            int steps = Mathf.CeilToInt(dist / w);
            bool magma = force >= 3 && MagmaUnlocked(tier);
            int count = 0;
            for (int i = 0; i <= steps; i++)
            {
                Vector2 p = a + dir * (w * i);
                for (int ox = -1; ox <= 1; ox++)
                {
                    for (int oy = -1; oy <= 1; oy++)
                    {
                        if (ox != 0 && oy != 0) continue;
                        int x = (int)(p.x + ox);
                        int y = (int)(p.y + oy);
                        if (x < 0 || y < 0 || x >= MapBox.width || y >= MapBox.height) continue;
                        if (keep.HasValue && Vector2.Distance(keep.Value, new Vector2(x, y)) < 1.2f) continue;
                        if (ApplyForceToTile(x, y, Mathf.Max(1, force), magma)) count++;
                    }
                }
            }
            if (count > 0)
            {
                Code.Core.Safe.Run("DSTerrain", () => { World.world.resetRedrawTimer(); });
            }
            return count;
        }

        private static bool ApplyForceToTile(int x, int y, int force, bool magma)
        {
            WorldTile tile = World.world.GetTileSimple(x, y);
            if (tile == null || !IsTileRenderSafe(tile)) return false;
            try { if (!MapAction.checkTileDamageGaiaCovenant(tile, true)) return false; } catch (System.Exception __safeEx) { Code.Core.Safe.Report("DSTerrain", __safeEx); return false; }
            if (tile.Type != null && tile.Type.liquid) return false;
            bool changed = false;
            if (force >= 1)
            {
                try
                {
                    TerraformOptions opt = new TerraformOptions
                    {
                        explode_tile = true,
                        damage_buildings = true,
                        add_burned = true,
                        add_heat = 12 + force * 5
                    };
                    MapAction.explodeTile(tile, 0f, 1f, tile, opt);
                    changed = true;
                }
                catch (System.Exception __safeEx) { Code.Core.Safe.Report("DSTerrain", __safeEx); }
            }
            if (force >= 1 && CanDecrease(tile) && UnityEngine.Random.value < 0.20f)
            {
                Code.Core.Safe.Run("DSTerrain", () => { MapAction.decreaseTile(tile, false, "flash"); tile = RefreshTileRef(tile); changed = true; });
            }
            if (force >= 2 && CanDecrease(tile))
            {
                Code.Core.Safe.Run("DSTerrain", () => { MapAction.decreaseTile(tile, false, "flash"); tile = RefreshTileRef(tile); changed = true; });
            }
            if (force >= 3 && tile != null && CanDecrease(tile))
            {
                Code.Core.Safe.Run("DSTerrain", () => { MapAction.decreaseTile(tile, false, "flash"); tile = RefreshTileRef(tile); changed = true; });
            }
            if (magma && tile != null && IsTileRenderSafe(tile) && !tile.Type.liquid && UnityEngine.Random.value < 0.45f)
            {
                Code.Core.Safe.Run("DSTerrain", () => { LavaHelper.addLava(tile); RegisterOurLava(tile); changed = true; });
            }
            if (force >= 4 && tile != null && CanDecrease(tile))
            {
                Code.Core.Safe.Run("DSTerrain", () => { MapAction.decreaseTile(tile, false, "flash"); changed = true; });
            }
            return changed;
        }
    }
}
