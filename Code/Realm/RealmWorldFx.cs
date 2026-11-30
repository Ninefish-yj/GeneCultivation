
using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Data;
using Code.Core;

namespace Code.Realm
{
    public static class RealmWorldFx
    {
        public static void BigSceneFxAt(Vector2 pos, float shockRadius, bool shake = true)
        {
            try
            {
                Code.Combat.Fx.CombatFxDirector.Shockwave(pos, shockRadius);
                Code.Combat.Fx.CombatFxCinema.SlowMo(0.35f, 0.28f);
            }
            catch (Exception e) { DSDebug.Verbose("[异常] " + e.Message); }
            if (!shake) return;
            try
            {
                Code.Combat.Fx.FxShakeGate.Request(0.55f, 0.02f, 9f, true, true);
            }
            catch (Exception e) { DSDebug.Verbose("[异常] " + e.Message); }
        }

        private static int _reshapeCursor;
        private const int ReshapeSliceSize = 200;
        private static float _lastReshapeTick;

        public static void TickLandReshape()
        {
            try
            {
                if (World.world == null) return;
                float now = Time.unscaledTime;
                if (now - _lastReshapeTick < 1f) return;
                _lastReshapeTick = now;

                var ids = AnnualTickManager.GetActiveCultivatorIds();
                if (ids == null || ids.Count == 0) return;
                int total = ids.Count;
                if (_reshapeCursor >= total) _reshapeCursor = 0;
                int end = Mathf.Min(total, _reshapeCursor + ReshapeSliceSize);
                for (int i = _reshapeCursor; i < end; i++)
                {
                    try
                    {
                        Actor a = SystemManagerExtensions.FindActorById(ids[i]);
                        if (a == null || !a.isAlive()) continue;
                        int tier = CultivationData.GetRealmTier(a);
                        if (tier < 11) continue;
                        var tile = World.world.GetTileSimple((int)a.current_position.x, (int)a.current_position.y);
                        if (tile == null || tile.Type == null) continue;
                        bool liquid = tile.Type.liquid;
                        bool pit = tile.Type.id != null && tile.Type.id.Contains("pit");
                        bool inDim = Code.Dimension.DimensionRealmManager.IsInDimension(a);
                        if (!liquid && !pit && !inDim) continue;
                        ReshapeLandAt(a.current_position, LandRadiusForTier(tier));
                    }
                    catch (Exception) { }
                }
                _reshapeCursor = end;
            }
            catch (Exception e) { DSDebug.Verbose("[造陆] 秒级处理失败: " + e.Message); }
        }

        public static int LandRadiusForTier(int pTier)
        {
            if (pTier >= 13) return 12;
            if (pTier >= 12) return 9;
            if (pTier >= 11) return 6;
            return 4;
        }

        public static void ReshapeLandAt(Vector2 pos, int radius)
        {
            try
            {
                if (World.world == null) return;
                TileType land = Code.Dimension.DimensionWorldManager.ResolveLandTileForAbility();
                if (land == null) return;
                int cx = (int)pos.x, cy = (int)pos.y;
                int changed = 0;
                for (int dy = -radius; dy <= radius; dy++)
                {
                    for (int dx = -radius; dx <= radius; dx++)
                    {
                        if (dx * dx + dy * dy > radius * radius) continue;
                        WorldTile tile = World.world.GetTileSimple(cx + dx, cy + dy);
                        if (tile == null || tile.Type == null) continue;
                        try
                        {
                            bool liquidish = tile.Type.liquid;
                            bool tooLow = tile.Type.id != null && (tile.Type.id.Contains("pit") || tile.Type.id.Contains("ocean") || tile.Type.id.Contains("deep"));
                            if (!liquidish && !tooLow) continue;
                            MapAction.terraformMain(tile, land, AssetManager.terraform.get("nothing"));
                            if (tile.top_type != null) MapAction.removeGreens(tile);
                            changed++;
                        }
                        catch (Exception) { }
                    }
                }
                if (changed > 0 && GeneCultivationConfig.EnableRichFx)
                {
                    try { Code.Combat.Fx.CombatFx.SigilDomain(pos, "earth", new Color(0.85f, 0.72f, 0.45f), 12, radius * 1.1f, 1.6f); } catch (Exception) { }
                }
            }
            catch (Exception e) { DSDebug.Verbose("[造陆] 失败: " + e.Message); }
        }
    }
}
