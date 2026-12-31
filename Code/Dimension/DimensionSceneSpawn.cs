using System;
using System.Collections.Generic;
using System.IO;

namespace Code.Dimension
{
    /// <summary>从原版动物工具向独立地图写入单位。所有编号和时间均来自目标地图。</summary>
    internal static class DimensionSceneSpawn
    {
        internal static void Place(SavedMap map, GodPower power, int x, int y)
        {
            if (map == null || map.mapStats == null || map.actors_data == null || map.subspecies == null)
                throw new InvalidDataException("维度地图缺少单位或亚种数据");
            if (x < 0 || y < 0 || x >= map.width * DimensionRealMapRules.ZoneTileSize ||
                y >= map.height * DimensionRealMapRules.ZoneTileSize)
                throw new ArgumentOutOfRangeException(nameof(x), $"维度落点越界 ({x}, {y})");
            if (power == null) throw new ArgumentNullException(nameof(power));
            if (string.IsNullOrEmpty(power.actor_asset_id) || power.actor_asset_ids?.Length > 0 ||
                !AssetManager.actor_library.has(power.actor_asset_id))
            {
                DimensionRealmManager.SceneToolUnavailable();
                return;
            }

            ActorAsset asset = AssetManager.actor_library.get(power.actor_asset_id);
            if (asset.id != power.actor_asset_id || !asset.default_animal || !asset.can_have_subspecies ||
                asset.skip_save || asset.civ || asset.flying || asset.force_ocean_creature ||
                !IsLandAnimal(asset.default_subspecies_traits))
            {
                DimensionRealmManager.SceneToolUnavailable();
                return;
            }

            SubspeciesData species = null;
            bool hasLocalSpecies = false;
            foreach (SubspeciesData candidate in map.subspecies)
            {
                if (candidate.species_id != asset.id) continue;
                hasLocalSpecies = true;
                if (candidate.id <= 0 || candidate.saved_traits == null ||
                    candidate.saved_chromosome_data == null || candidate.saved_chromosome_data.Count == 0)
                    throw new InvalidDataException("维度亚种记录不完整 " + candidate.id);
                if (!IsLandAnimal(candidate.saved_traits)) continue;
                species = candidate;
                break;
            }

            // 原版读档会在当前地图全局查找同物种亚种。若只有不适合陆地的亚种，不能让它自动关联。
            if (hasLocalSpecies && species == null)
            {
                DimensionRealmManager.SceneToolUnavailable();
                return;
            }
            float health = asset.base_stats["health"];
            float stamina = asset.base_stats["stamina"];
            float lifespan = asset.base_stats["lifespan"];
            foreach (GenomePart part in asset.genome_parts)
            {
                switch (part.id)
                {
                    case "health": health += part.value; break;
                    case "stamina": stamina += part.value; break;
                    case "lifespan": lifespan += part.value; break;
                }
            }
            if (health < 1 || lifespan < 1)
            {
                DimensionRealmManager.SceneToolUnavailable();
                return;
            }

            var traits = species?.saved_actor_birth_traits == null
                ? new List<string>() : new List<string>(species.saved_actor_birth_traits);
            if (!traits.Contains("miracle_born")) traits.Add("miracle_born");
            long id = map.mapStats.id_unit;
            if (id <= 0 || id == long.MaxValue || map.actors_data.Exists(a => a.id == id))
                throw new InvalidDataException("维度单位编号无效或冲突 " + id);
            var actor = new ActorData
            {
                id = id, x = x, y = y, asset_id = asset.id, created_time = map.mapStats.world_time,
                // 首次出现该物种时由 ActorManager.loadObject 在目标世界创建原版亚种和染色体。
                subspecies = species?.id ?? -1L, saved_traits = traits,
                sex = (id & 1) == 0 ? ActorSex.Male : ActorSex.Female,
                health = (int)health, stamina = (int)stamina, nutrition = SimGlobals.m.nutrition_level_on_spawn,
                age_overgrowth = HotkeyLibrary.isHoldingAlt() ? 0 : (int)Math.Ceiling(Math.Pow((int)lifespan, 0.55) * 1.1)
            };
            map.mapStats.getNextId("unit");
            map.actors_data.Add(actor);
            map.mapStats.population = map.actors_data.Count;
            map.mapStats.creaturesCreated++;
        }

        private static bool IsLandAnimal(List<string> traits)
        {
            return traits?.Contains("aquatic") != true && traits?.Contains("prefrontal_cortex") != true;
        }

    }
}
