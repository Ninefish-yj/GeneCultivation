using System;
using System.Collections.Generic;
using System.IO;

namespace Code.Dimension
{
    /// <summary>手动投放、自然生成和繁殖共用本地地图编号及亚种数据。</summary>
    internal static partial class DimensionSceneSpawn
    {
        internal static void Place(SavedMap map, GodPower power, int x, int y)
        {
            if (power == null) throw new ArgumentNullException(nameof(power));
            if (power.actor_asset_ids?.Length > 0 ||
                !Spawn(map, power.actor_asset_id, x, y, map.mapStats.world_time, true, HotkeyLibrary.isHoldingAlt()))
                DimensionRealmManager.SceneToolUnavailable();
        }

        // 返回值表示原版物种及本图亚种能否作为野生陆地动物投放。地块、法则和密度由调用方判定。
        internal static bool TrySpawnWild(SavedMap map, string assetId, int x, int y, double time) =>
            Spawn(map, assetId, x, y, time, false, false);

        private static bool Spawn(SavedMap map, string assetId, int x, int y, double time, bool manual, bool juvenile)
        {
            if (map == null || map.mapStats == null || map.actors_data == null || map.subspecies == null)
                throw new InvalidDataException("维度地图缺少单位或亚种数据");
            if (x < 0 || y < 0 || x >= map.width * DimensionRealMapRules.ZoneTileSize ||
                y >= map.height * DimensionRealMapRules.ZoneTileSize)
                throw new ArgumentOutOfRangeException(nameof(x), $"维度落点越界 ({x}, {y})");
            if (string.IsNullOrEmpty(assetId) || !AssetManager.actor_library.has(assetId)) return false;
            ActorAsset asset = AssetManager.actor_library.get(assetId);
            // 文明单位仅由玩家手动投放，城市、国籍与亚种均在所属地图建立。
            bool citizen = manual && asset.id == assetId && asset.civ && asset.can_have_subspecies &&
                !asset.skip_save && !asset.is_boat && !asset.flying && !asset.force_ocean_creature &&
                !asset.has_override_sprite;
            if (!citizen && !IsAnimal(asset, assetId)) return false;
            bool Suitable(List<string> traits) => citizen ? traits?.Contains("aquatic") != true : IsLandAnimal(traits);
            if (!Suitable(asset.default_subspecies_traits)) return false;

            SubspeciesData species = null;
            bool hasLocalSpecies = false;
            foreach (SubspeciesData candidate in map.subspecies)
            {
                if (candidate.species_id != asset.id) continue;
                hasLocalSpecies = true;
                if (candidate.id <= 0 || candidate.saved_traits == null ||
                    candidate.saved_chromosome_data == null || candidate.saved_chromosome_data.Count == 0)
                    throw new InvalidDataException("维度亚种记录不完整 " + candidate.id);
                if (!Suitable(candidate.saved_traits)) continue;
                species = candidate;
                break;
            }

            // 原版读档会在当前地图全局查找同物种亚种。若只有不适合陆地的亚种，不能让它自动关联。
            if (hasLocalSpecies && species == null) return false;
            var profile = new AnimalProfile(asset, species);
            if (profile.Health < 1 || profile.Lifespan < 1) return false;
            AddAnimal(map, profile, x, y, time, juvenile, manual);
            map.mapStats.creaturesCreated++;
            return true;
        }

        private static ActorData AddAnimal(SavedMap map, AnimalProfile profile, int x, int y, double time,
            bool juvenile, bool manual)
        {
            var species = profile.Species;
            var traits = species?.saved_actor_birth_traits == null
                ? new List<string>() : new List<string>(species.saved_actor_birth_traits);
            if (manual && !traits.Contains("miracle_born")) traits.Add("miracle_born");
            long id = map.mapStats.id_unit;
            if (id <= 0 || id == long.MaxValue || map.actors_data.Exists(a => a.id == id))
                throw new InvalidDataException("维度单位编号无效或冲突 " + id);
            var actor = new ActorData
            {
                id = id, x = x, y = y, asset_id = profile.Asset.id, created_time = time,
                // 首次出现该物种时由 ActorManager.loadObject 在目标世界创建原版亚种和染色体。
                subspecies = species?.id ?? -1L, saved_traits = traits,
                sex = (id & 1) == 0 ? ActorSex.Male : ActorSex.Female,
                health = profile.Health, stamina = profile.Stamina,
                nutrition = juvenile && profile.Grazes ? SimGlobals.m.nutrition_start_level_baby : SimGlobals.m.nutrition_level_on_spawn,
                age_overgrowth = juvenile ? 0 : DimensionAnimalRules.Maturity(profile.Lifespan)
            };
            map.mapStats.getNextId("unit");
            map.actors_data.Add(actor);
            map.mapStats.population = map.actors_data.Count;
            return actor;
        }

        internal static void AddInvader(SavedMap map, ActorAsset asset, int x, int y)
        {
            var profile = new AnimalProfile(asset, null);
            if (profile.Health <= 0) throw new InvalidDataException("入侵单位生命无效 " + asset.id);
            var unit = AddAnimal(map, profile, x, y, map.mapStats.world_time, false, false);
            unit.set(DimensionInvaderRules.Marker, 1f);
            map.mapStats.creaturesCreated++;
        }

        private static bool IsAnimal(ActorAsset asset, string id) =>
            asset.id == id && asset.default_animal && asset.can_have_subspecies && !asset.skip_save &&
            !asset.civ && !asset.flying && !asset.force_ocean_creature;

        private static bool IsLandAnimal(List<string> traits)
        {
            return traits?.Contains("aquatic") != true && traits?.Contains("prefrontal_cortex") != true;
        }

    }
}
