// ============================================================
// 文件: DomainTerrainLaw.cs
// 归属: 领域系统（DSDomainSystem 的子模块）
// 职责: 领域脉冲时按元素系改写脚下地表——用的是原版已有的地形与植被资产，
//       不是"只有岩浆能写"。火=熔岩、冰=冻土/冰面、水=沼泽、木=丛林、
//       土=沙地、金=赛博地面、雷=晶簇、光=圣辉、暗=腐化、血=血肉、
//       空=奇点、灵=附魔、风=稀树草原。
// 边界: 只写地形，不写状态/伤害；不改城市地块、道路、建筑、坑洞、边水、虚空。
// 预算: 每个领域主 ≥18s 才写一格，同格 ≥90s 不重复写，全场累计上限 3000 格；
//       高倍速档整体跳过（与 CombatFx.ApplyTerrain 的门禁保持一致）。
// ============================================================
using System;
using System.Collections.Generic;
using Code.Core;
using UnityEngine;

namespace Code.Realm
{
    internal static class DomainTerrainLaw
    {
        // 同一个领域主两次改写的最小间隔（秒）
        private const float OWNER_COOLDOWN = 18f;
        // 同一格两次改写的最小间隔（秒）
        private const float TILE_COOLDOWN = 90f;
        // 全场累计改写上限（防"领域走一圈把地图换皮"）
        private const int MAX_TOTAL_TILES = 3000;

        private static readonly Dictionary<long, float> s_ownerNext = new Dictionary<long, float>(64);
        private static readonly Dictionary<long, float> s_tileNext = new Dictionary<long, float>(512);
        private static readonly List<long> s_pruneBuf = new List<long>(128);
        private static readonly HashSet<string> s_missing = new HashSet<string>();   // 已告警过的缺失资产
        private static int s_totalTiles;
        private static float s_nextPrune;

        private static long TileKey(int x, int y) => ((long)x << 32) | (uint)y;

        /// <summary>世界切换/清场时复位（由 DSDomainSystem.ClearActive 调用）。</summary>
        internal static void Clear()
        {
            s_ownerNext.Clear();
            s_tileNext.Clear();
            s_pruneBuf.Clear();
            s_totalTiles = 0;
            s_nextPrune = 0f;
        }

        /// <summary>领域脉冲入口：火系由调用方走半径遮罩，其余 12 系在这里改写单格地形。</summary>
        internal static void OnPulse(Actor caster, string element, int tier)
        {
            if (caster == null || string.IsNullOrEmpty(element)) return;
            if (World.world == null || tier < 6) return;
            if (AnnualTickManager.IsHighSpeed) return;
            if (s_totalTiles >= MAX_TOTAL_TILES) return;

            // 玩家开了"盖亚契约"（地块不可破坏）时，领域不写地形——尊重世界法则设定
            try { if (WorldLawLibrary.world_law_gaias_covenant.isEnabled()) return; } catch { }

            float now = Time.unscaledTime;
            long id = caster.getID();
            float next;
            if (s_ownerNext.TryGetValue(id, out next) && now < next) return;

            PruneIfNeeded(now);

            int radius = Mathf.Max(3, DSDomainSystem.GetRadiusTiles(caster) - 2);   // 留最外圈不写，避免边界忽明忽暗
            Vector2 pos = caster.current_position;
            int cx = (int)pos.x, cy = (int)pos.y;
            int tries = Mathf.Clamp(tier - 4, 2, 8);

            for (int i = 0; i < tries; i++)
            {
                int dx = UnityEngine.Random.Range(-radius, radius + 1);
                int dy = UnityEngine.Random.Range(-radius, radius + 1);
                if (dx * dx + dy * dy > radius * radius) continue;
                int tx = cx + dx, ty = cy + dy;
                if (tx < 0 || ty < 0 || tx >= MapBox.width || ty >= MapBox.height) continue;

                WorldTile tile = World.world.GetTileSimple(tx, ty);
                if (!CanRewrite(tile, element)) continue;

                long key = TileKey(tx, ty);
                float tn;
                if (s_tileNext.TryGetValue(key, out tn) && now < tn) continue;

                if (Apply(tile, element))
                {
                    s_tileNext[key] = now + TILE_COOLDOWN;
                    s_ownerNext[id] = now + OWNER_COOLDOWN;
                    s_totalTiles++;
                    return;
                }
            }
        }

        // ------------------------------------------------------------ 安全门

        private static bool CanRewrite(WorldTile t, string element)
        {
            if (t == null || t.Type == null) return false;
            if (t.hasBuilding()) return false;
            try { if (t.zone != null && t.zone.hasCity()) return false; } catch { }

            string id = t.Type.id ?? string.Empty;
            if (id.StartsWith("border", StringComparison.Ordinal)) return false;   // 地图边水
            if (id.StartsWith("pit", StringComparison.Ordinal)) return false;      // 坑洞（深度链）
            if (t.Type.grey_goo || t.Type.lava) return false;                      // 灰蛊/熔岩不覆盖
            if (t.Type.road) return false;                                          // 道路不覆盖

            // 道路与农田是 top tile（主地形的 road 字段多为 false），单独挡掉，别把农业区踩成荒原
            if (t.top_type != null)
            {
                string topId = t.top_type.id ?? string.Empty;
                if (topId == "road" || topId == "field") return false;
            }

            if (t.Type.liquid)
            {
                // 只有冰系能冻水面（走原版 freeze_to 的合法目标 ice）
                return element == "ice" && t.canBeFrozen();
            }
            return t.Type.ground;
        }

        // ------------------------------------------------------------ 改写分派

        private static bool Apply(WorldTile t, string element)
        {
            try
            {
                TerraformOptions opt = Opt();
                switch (element)
                {
                    case "ice": return ApplyIce(t, opt);
                    case "water": return ApplyTop(t, opt, "swamp_low", "swamp_high");
                    case "wood": return ApplyTop(t, opt, "jungle_low", "jungle_high");
                    case "earth": return ApplyTop(t, opt, "desert_low", "desert_high");
                    case "metal": return ApplyTop(t, opt, "cybertile_low", "cybertile_high");
                    case "thunder": return ApplyTop(t, opt, "crystal_low", "crystal_high");
                    case "light": return ApplyTop(t, opt, "celestial_low", "celestial_high");
                    case "dark": return ApplyTop(t, opt, "corrupted_low", "corrupted_high");
                    case "blood": return ApplyTop(t, opt, "biomass_low", "biomass_high");
                    case "space": return ApplyTop(t, opt, "singularity_low", "singularity_high");
                    case "spirit": return ApplyTop(t, opt, "enchanted_low", "enchanted_high");
                    case "wind": return ApplyTop(t, opt, "savanna_low", "savanna_high");
                    default: return false;
                }
            }
            catch (Exception e) { DSDebug.Verbose("[DomainLaw] terrain: " + e.Message); return false; }
        }

        /// <summary>冰系：水面冻成冰面；沙地盖雪沙、丘陵盖雪丘；其余盖永久冻土壳。主地形不动，避免冻土无法回暖。</summary>
        private static bool ApplyIce(WorldTile t, TerraformOptions opt)
        {
            if (t.Type.liquid) return FreezeWater(t, opt);
            string id = t.Type.id ?? string.Empty;
            TopTileType top = null;
            if (id.IndexOf("sand", StringComparison.Ordinal) >= 0) top = Top("snow_sand");
            else if (id.IndexOf("hill", StringComparison.Ordinal) >= 0) top = Top("snow_hills");
            if (top == null) top = Top(t.Type.rank_type == TileRank.High ? "permafrost_high" : "permafrost_low");
            return ApplyTopTile(t, top, opt);
        }

        private static bool FreezeWater(WorldTile t, TerraformOptions opt)
        {
            TileType ice = null;
            try { ice = AssetManager.tiles.get("ice"); } catch { }
            if (ice == null)
            {
                if (s_missing.Add("ice")) DSDebug.Warning("[DomainLaw] 缺主地形资产: ice");
                return false;
            }
            if (t.Type == ice) return false;
            MapAction.terraformMain(t, ice, opt);
            return true;
        }

        private static bool ApplyTop(WorldTile t, TerraformOptions opt, string lowId, string highId)
        {
            bool high = t.Type.rank_type == TileRank.High;
            TopTileType top = Top(high ? highId : lowId);
            if (top == null) top = Top(high ? lowId : highId);   // 缺高档就退低档
            return ApplyTopTile(t, top, opt);
        }

        private static bool ApplyTopTile(WorldTile t, TopTileType top, TerraformOptions opt)
        {
            if (top == null) return false;
            if (t.top_type == top) return false;                  // 已经是这类植被，不重复写
            MapAction.terraformTop(t, top, opt);
            return true;
        }

        // ------------------------------------------------------------ 资产与清理

        private static TerraformOptions Opt()
        {
            // nothing = 不闪白、不烧焦；视觉提示交给领域自身的脉冲粒子
            try { return AssetManager.terraform.get("nothing"); } catch { return null; }
        }

        private static TopTileType Top(string id)
        {
            try
            {
                TopTileType t = AssetManager.top_tiles.get(id);
                if (t == null && s_missing.Add(id))
                    DSDebug.Warning("[DomainLaw] 缺顶端地形资产: " + id);
                return t;
            }
            catch (Exception e) { DSDebug.Verbose("[DomainLaw] top " + id + ": " + e.Message); return null; }
        }

        /// <summary>每 60 秒清一次过期的"同格冷却"记录，避免字典无限涨。</summary>
        private static void PruneIfNeeded(float now)
        {
            if (now < s_nextPrune) return;
            s_nextPrune = now + 60f;
            if (s_tileNext.Count < 256) return;

            s_pruneBuf.Clear();
            foreach (var kv in s_tileNext)
                if (kv.Value <= now) s_pruneBuf.Add(kv.Key);
            for (int i = 0; i < s_pruneBuf.Count; i++) s_tileNext.Remove(s_pruneBuf[i]);
            s_pruneBuf.Clear();

            // 领域主基本都已过期的情况，整表丢弃
            if (s_ownerNext.Count > 256) s_ownerNext.Clear();
        }
    }
}
