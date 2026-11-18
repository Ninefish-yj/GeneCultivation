// ============================================================
// 境界世界演出与造陆：从旧境界技能体系中保留下来的共享世界效果。
// 不包含任何技能、能量或冷却逻辑。
// ============================================================

using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Data;
using Code.Core;

namespace Code.Realm
{
    public static class RealmWorldFx
    {
        /// <summary>任意坐标版大场面：冲击波 + 慢动作 + 震屏（天地异象/陨石落点复用）。</summary>
        public static void BigSceneFxAt(Vector2 pos, float shockRadius)
        {
            try
            {
                Code.Combat.Fx.CombatFxDirector.Shockwave(pos, shockRadius);
                Code.Combat.Fx.CombatFxCinema.SlowMo(0.35f, 0.28f);
            }
            catch (Exception e) { DSDebug.Verbose("[异常] " + e.Message); }
            try
            {
                var m = typeof(World).GetMethod("startShake",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Instance,
                    null, new[] { typeof(float), typeof(float), typeof(float), typeof(bool), typeof(bool) }, null);
                if (m != null) m.Invoke(World.world, new object[] { 0.55f, 0.02f, 9f, true, true });
            }
            catch (Exception e) { DSDebug.Verbose("[异常] " + e.Message); }
        }

        private static int _reshapeCursor;
        private const int ReshapeSliceSize = 200;
        private static float _lastReshapeTick;

        /// <summary>秒级批量造陆：高阶修行者站在液体/深坑里时逐步抬成陆地。</summary>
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

        /// <summary>按阶位给出造陆半径（不再借用旧技能的伤害半径）。</summary>
        public static int LandRadiusForTier(int pTier)
        {
            if (pTier >= 13) return 12;
            if (pTier >= 12) return 9;
            if (pTier >= 11) return 6;
            return 4;
        }

        /// <summary>任意坐标版造陆：把 pos 周围 radius 格内的液体/岩浆/坑抬成陆地。</summary>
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
                            MapAction.terraformMain(tile, land, true);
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
