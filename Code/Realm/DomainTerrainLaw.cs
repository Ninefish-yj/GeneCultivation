using System;
using System.Collections.Generic;
using Code.Core;
using UnityEngine;

namespace Code.Realm
{
    internal static class DomainTerrainLaw
    {
        private const float OWNER_COOLDOWN = 18f;
        private const float TILE_COOLDOWN = 90f;
        private const int MAX_TOTAL_TILES = 3000;

        private static readonly Dictionary<long, float> s_ownerNext = new Dictionary<long, float>(64);
        private static readonly Dictionary<long, float> s_tileNext = new Dictionary<long, float>(512);
        private static readonly List<long> s_pruneBuf = new List<long>(128);
        private static readonly HashSet<string> s_missing = new HashSet<string>();
        private static int s_totalTiles;
        private static float s_nextPrune;

        private static long TileKey(int x, int y) => ((long)x << 32) | (uint)y;

        internal static void Clear()
        {
            s_ownerNext.Clear();
            s_tileNext.Clear();
            s_pruneBuf.Clear();
            s_totalTiles = 0;
            s_nextPrune = 0f;
        }

        internal static void OnPulse(Actor caster, string element, int tier)
        {
            if (caster == null || string.IsNullOrEmpty(element)) return;
            if (World.world == null || tier < 6) return;
            if (AnnualTickManager.IsHighSpeed) return;
            if (s_totalTiles >= MAX_TOTAL_TILES) return;

            try { if (WorldLawLibrary.world_law_gaias_covenant.isEnabled()) return; } catch { }

            float now = Time.unscaledTime;
            long id = caster.getID();
            float next;
            if (s_ownerNext.TryGetValue(id, out next) && now < next) return;

            PruneIfNeeded(now);

            int radius = Mathf.Max(3, DSDomainSystem.GetRadiusTiles(caster) - 2);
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


        private static bool CanRewrite(WorldTile t, string element)
        {
            if (t == null || t.Type == null) return false;
            if (t.hasBuilding()) return false;
            try { if (t.zone != null && t.zone.hasCity()) return false; } catch { }

            string id = t.Type.id ?? string.Empty;
            if (id.StartsWith("border", StringComparison.Ordinal)) return false;
            if (id.StartsWith("pit", StringComparison.Ordinal)) return false;
            if (t.Type.grey_goo || t.Type.lava) return false;
            if (t.Type.road) return false;

            if (t.top_type != null)
            {
                string topId = t.top_type.id ?? string.Empty;
                if (topId == "road" || topId == "field") return false;
            }

            if (t.Type.liquid)
            {
                return element == "ice" && t.canBeFrozen();
            }
            return t.Type.ground;
        }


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
            if (top == null) top = Top(high ? lowId : highId);
            return ApplyTopTile(t, top, opt);
        }

        private static bool ApplyTopTile(WorldTile t, TopTileType top, TerraformOptions opt)
        {
            if (top == null) return false;
            if (t.top_type == top) return false;
            MapAction.terraformTop(t, top, opt);
            return true;
        }


        private static TerraformOptions Opt()
        {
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

            if (s_ownerNext.Count > 256) s_ownerNext.Clear();
        }
    }
}
