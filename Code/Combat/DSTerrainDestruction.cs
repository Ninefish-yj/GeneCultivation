using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Core;
using Code.Combat.Fx;

namespace Code.Combat
{
    public static partial class DSTerrainDestruction
    {
        public static readonly Dictionary<Texture2D, Color32[]> MaskPixelCache = new Dictionary<Texture2D, Color32[]>();
        private static int _castSerial;

        private static int NextCastSalt(Vector2 center)
        {
            unchecked
            {
                _castSerial++;
                return TileSalt(center.x, center.y) * 397 ^ (_castSerial * -1640531527);
            }
        }

        /// <summary>
        /// 世界换绑/清场回收（#386）：释放遮罩像素拷贝备忘，下次按需重建。
        /// 破坏判定已不再持有跨施放的 60s 封格表或圆心冷却表，这里无需清理任何地形去重状态。
        /// </summary>
        public static void ClearRuntimeCaches()
        {
            MaskPixelCache.Clear();
        }

        private static int TileSalt(float cx, float cy)
        {
            int ix = (int)Math.Floor(cx);
            int iy = (int)Math.Floor(cy);
            unchecked { return ix * 73856093 ^ iy * 19349663; }
        }

        private static WorldTile GetCenterTile(Vector2 center)
        {
            if (World.world == null) return null;
            return World.world.GetTileSimple((int)Math.Floor(center.x), (int)Math.Floor(center.y));
        }

        public static int DestroyTerrain(
            Vector2 center,
            float radius,
            float destructionChance,
            TerrainDestructionType destructionType = TerrainDestructionType.Generic,
            Actor caster = null,
            DestructionShape shape = DestructionShape.Circle,
            float angleDeg = 0f)
        {
            if (World.world == null || radius <= 0f || destructionChance <= 0f) return 0;

            int destroyedCount = 0;
            try
            {
                WorldTile centerTile = GetCenterTile(center);
                if (centerTile == null) return 0;

                TerraformOptions options = BuildTerraformOptions(destructionType);
                var targets = new List<TerrainTarget>(64);
                TerrainDestructionCore.CollectTargets(center.x, center.y, radius, destructionChance,
                    shape, angleDeg, MapBox.width, MapBox.height, targets, NextCastSalt(center));

                // 去重只在本次施放内生效；每次施放独立，绝不跨施放封格。
                var dedup = new TerrainTileDedup();
                for (int i = 0; i < targets.Count; i++)
                {
                    TerrainTarget target = targets[i];
                    if (!dedup.TryAdd(target.X, target.Y)) continue;

                    WorldTile tile = World.world.GetTileSimple(target.X, target.Y);
                    if (tile == null) continue;

                    if (ApplyDestructionToTile(tile, destructionType, options, caster,
                            centerTile, target.Dist, radius))
                    {
                        destroyedCount++;
                    }
                }

                // 一次施放只重置一次重绘计时，替代每格 setDirty。
                if (destroyedCount > 0) World.world.resetRedrawTimer();
            }
            catch (Exception e)
            {
                Code.Core.Safe.Report("DSTerrain@" + center.x.ToString("F1") + "," + center.y.ToString("F1"), e);
            }

            return destroyedCount;
        }

        public static int DestroyTerrainMasked(UnityEngine.Sprite mask, Vector2 center, float radius,
            float destructionChance, TerrainDestructionType destructionType = TerrainDestructionType.Generic,
            Actor caster = null)
        {
            int count = 0;
            try
            {
                if (mask == null || mask.texture == null) return DestroyTerrain(center, radius, destructionChance, destructionType, caster);
                if (World.world == null || radius <= 0f || destructionChance <= 0f) return 0;

                Texture2D tex = mask.texture;
                int w = tex.width, h = tex.height;
                Color32[] px = null;
                if (!MaskPixelCache.TryGetValue(tex, out px)) { px = tex.GetPixels32(); if (px != null) MaskPixelCache[tex] = px; }
                if (px == null || px.Length < w * h)
                    return DestroyTerrain(center, radius, destructionChance, destructionType, caster);

                TerraformOptions options = BuildTerraformOptions(destructionType);
                WorldTile centerTile = GetCenterTile(center);
                int ir = Mathf.CeilToInt(radius);
                int cx = Mathf.RoundToInt(center.x), cy = Mathf.RoundToInt(center.y);
                int gw = ir * 2 + 1;
                var want = new bool[gw * gw];
                int icx = ir, icy = ir;
                for (int j = 0; j < gw; j++)
                {
                    for (int k = 0; k < gw; k++)
                    {
                        int wx = cx - ir + k, wy = cy - ir + j;
                        if (wx < 0 || wy < 0 || wx >= MapBox.width || wy >= MapBox.height) continue;
                        float dx0 = wx - center.x, dy0 = wy - center.y;
                        float dist0 = Mathf.Sqrt(dx0 * dx0 + dy0 * dy0);
                        if (dist0 > radius) continue;
                        float u0 = 0.5f + dx0 / (radius * 2f);
                        float v0 = 0.5f + dy0 / (radius * 2f);
                        if (u0 < 0f || u0 > 1f || v0 < 0f || v0 > 1f) continue;
                        int mx0 = Mathf.Clamp((int)(u0 * (w - 1)), 0, w - 1);
                        int my0 = Mathf.Clamp((int)(v0 * (h - 1)), 0, h - 1);
                        want[j * gw + k] = px[my0 * w + mx0].a >= 60;
                    }
                }
                for (int j = 1; j < gw - 1; j++)
                    for (int k = 1; k < gw - 1; k++)
                    {
                        if (want[j * gw + k]) continue;
                        int n2 = (want[(j - 1) * gw + k] ? 1 : 0) + (want[(j + 1) * gw + k] ? 1 : 0)
                               + (want[j * gw + k - 1] ? 1 : 0) + (want[j * gw + k + 1] ? 1 : 0);
                        if (n2 >= 4) want[j * gw + k] = true;
                    }
                for (int j = 1; j < gw - 1; j++)
                    for (int k = 1; k < gw - 1; k++)
                    {
                        if (!want[j * gw + k]) continue;
                        int n3 = (want[(j - 1) * gw + k] ? 1 : 0) + (want[(j + 1) * gw + k] ? 1 : 0)
                               + (want[j * gw + k - 1] ? 1 : 0) + (want[j * gw + k + 1] ? 1 : 0);
                        if (n3 == 0) want[j * gw + k] = false;
                    }
                want[icy * gw + icx] = true;

                int salt = NextCastSalt(center);
                var dedup = new TerrainTileDedup();
                for (int j = 0; j < gw; j++)
                {
                    for (int k = 0; k < gw; k++)
                    {
                        if (!want[j * gw + k]) continue;
                        int x = cx - ir + k, y = cy - ir + j;
                        if (x < 0 || y < 0 || x >= MapBox.width || y >= MapBox.height) continue;
                        float dx0 = x - center.x, dy0 = y - center.y;
                        float dist0 = Mathf.Sqrt(dx0 * dx0 + dy0 * dy0);
                        if (!TerrainDestructionCore.ShouldAttempt(x, y, dist0, radius, destructionChance, salt)) continue;
                        if (!dedup.TryAdd(x, y)) continue;
                        WorldTile tile0 = World.world.GetTileSimple(x, y);
                        if (tile0 == null) continue;
                        if (ApplyDestructionToTile(tile0, destructionType, options, caster,
                                centerTile ?? tile0, dist0, radius))
                        {
                            count++;
                        }
                    }
                }
                if (count > 0) World.world.resetRedrawTimer();
                return count;
            }
            catch (System.Exception ex) { Code.Core.Safe.Report("DSTerrain", ex); }
            return count;
        }

        private static bool IsTileRenderSafe(WorldTile tile)
        {
            if (tile == null) return false;
            if (tile.Type == null) return false;
            if (tile.Type.sprites == null) return false;
            if (tile.main_type != null && tile.main_type.sprites == null) return false;
            return true;
        }

        private static WorldTile RefreshTileRef(WorldTile tile)
        {
            if (tile == null) return null;
            return World.world.GetTileSimple(tile.pos.x, tile.pos.y);
        }

        private static TerrainTileSnapshot SnapshotOf(WorldTile tile)
        {
            var snap = new TerrainTileSnapshot();
            if (tile == null) return snap;
            snap.MainType = tile.Type;
            snap.TopType = tile.top_type;
            Building building = tile.building;
            snap.Building = building;
            if (building != null)
            {
                snap.BuildingHealth = building.getHealth();
                snap.BuildingAlive = building.isAlive();
                snap.BuildingOnRemove = building.isOnRemove();
            }
            return snap;
        }

        private static TerraformOptions BuildTerraformOptions(TerrainDestructionType type)
        {
            TerraformOptions options = new TerraformOptions();
            options.apply_force = false;
            options.explode_tile = true;
            // 原版 explodeTile 只在 tile.Type.strength <= explode_strength 时 decreaseTile；
            // TerraformOptions 默认 explode_strength=0 会让 strength>0 的陆地/山体永远不减少。
            options.explode_strength = TerrainDestructionCore.ExplodeStrengthFor(type);
            // 逐格 setDirty 改由施放结束时的 resetRedrawTimer 统一批处理。
            options.explosion_pixel_effect = false;
            options.damage_buildings = true;
            options.add_burned = true;
            options.shake = true;
            options.shake_duration = 0.5f;
            options.shake_interval = 0.04f;
            options.shake_intensity = 0.35f;

            switch (type)
            {
                case TerrainDestructionType.EnergyStorm:
                    options.set_fire = true;
                    options.add_heat = 25;
                    options.remove_tornado = true;
                    options.lightning_effect = false;
                    options.damage = 50;
                    break;

                case TerrainDestructionType.DimensionalStrike:
                    options.add_heat = 10;
                    options.damage = 90;
                    break;

                case TerrainDestructionType.DivinePunishment:
                    options.set_fire = true;
                    options.add_heat = 45;
                    options.damage = 160;
                    break;

                case TerrainDestructionType.Generic:
                default:
                    options.add_heat = 10;
                    options.damage = 20;
                    break;
            }

            return options;
        }

        private static bool ApplyDestructionToTile(
            WorldTile tile,
            TerrainDestructionType destructionType,
            TerraformOptions options,
            Actor caster,
            WorldTile centerTile,
            float dist,
            float radius)
        {
            if (tile == null || tile.Type == null) return false;

            if (tile.Type.liquid)
            {
                if (destructionType != TerrainDestructionType.DimensionalStrike) return false;
                TerrainTileSnapshot liquidBefore = SnapshotOf(tile);
                MapAction.removeLiquid(tile);
                tile = RefreshTileRef(tile);
                return tile == null || TerrainDestructionCore.Changed(liquidBefore, SnapshotOf(tile));
            }

            if (!IsTileRenderSafe(tile))
            {
                Code.Core.DSDebug.Verbose("[地形破坏] 跳过渲染不安全地块: " + tile.pos.x + "," + tile.pos.y);
                return false;
            }

            TerrainTileSnapshot before = SnapshotOf(tile);

            // 对齐原版 MapAction.applyTileDamage 的逐项顺序与口径（不修改地形，仅施加伴随效果）。
            if (options.add_burned && !tile.Type.liquid) tile.setBurned();
            if (options.add_heat != 0) World.world.heat.addTile(tile, options.add_heat);
            if (tile.hasBuilding() && options.damage_buildings && tile.building.isAlive())
                tile.building.getHit(options.damage);
            if (options.set_fire && !tile.Type.liquid)
            {
                tile.data.fire_timestamp = World.world.getCurWorldTime();
                tile.setFireData(true);
            }
            if (options.remove_tornado) MapAction.tryRemoveTornadoFromTile(tile);

            // 使用真实 pDist / pRadius 走原版 explodeTile：衰减概率与 strength 阈值都由原版决定。
            if (options.explode_tile) MapAction.explodeTile(tile, dist, radius, centerTile, options);

            tile = RefreshTileRef(tile);
            if (tile == null) return true;

            // 以下岩浆生成分支与冷却逻辑保持既有口径不变。
            if (destructionType == TerrainDestructionType.FireLava)
            {
                int tier = Code.Data.CultivationData.GetRealmTier(caster);
                if (tier >= 5 && UnityEngine.Random.value < 0.3f)
                {
                    LavaHelper.addLava(tile, "lava3");
                    RegisterOurLava(tile);
                }
            }
            else if (destructionType == TerrainDestructionType.DimensionalStrike)
            {
                if (IsTileRenderSafe(tile) && !tile.Type.liquid && UnityEngine.Random.value < 0.4f)
                {
                    LavaHelper.addLava(tile);
                    RegisterOurLava(tile);
                }
            }
            else if (destructionType == TerrainDestructionType.DivinePunishment)
            {
                World.world.heat.addTile(tile, 10);
                if (IsTileRenderSafe(tile) && !tile.Type.liquid && UnityEngine.Random.value < 0.55f)
                {
                    LavaHelper.addLava(tile);
                    RegisterOurLava(tile);
                }
            }
            else if (destructionType == TerrainDestructionType.EnergyStorm)
            {
                if (IsTileRenderSafe(tile) && !tile.Type.liquid && UnityEngine.Random.value < 0.3f)
                {
                    LavaHelper.addLava(tile);
                    RegisterOurLava(tile);
                }
            }

            tile = RefreshTileRef(tile);
            if (tile == null) return true;
            // 只有主类型/表层/建筑真的发生变化才计入 destroyed，避免“未削地形也返回 true”。
            return TerrainDestructionCore.Changed(before, SnapshotOf(tile));
        }
    }
}