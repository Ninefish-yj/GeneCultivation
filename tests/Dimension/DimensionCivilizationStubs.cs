#if UNIT_TESTS
using System.Collections.Generic;

namespace Code.Dimension
{
    // 只替代原版资源表和对象创建。人口、住宅、家庭与工地运行生产代码。
    internal static class Config { public const int CITY_ZONE_SIZE = 8; }
    internal static class ActorSex { public const int Male = 1, Female = 2, None = 0; }
    internal enum MetaType { City, Kingdom, Unit, Family }
    internal static class NameGenerator
    {
        public static string getName(string template, int sex, bool named, object context, long seed) => template + seed;
    }
    internal sealed class PlayerOptionData { public bool boolVal = true; }
    internal static class WorldLawLibrary
    {
        public const string world_law_diplomacy = "diplomacy", world_law_civ_army = "army",
            world_law_kingdom_expansion = "expand", world_law_civ_babies = "births",
            world_law_civ_limit_population_100 = "limit";
    }
    internal static class DimensionLaws
    {
        public static PlayerOptionData Option(SavedMap map, string law)
        {
            if (!map.laws.TryGetValue(law, out var value)) map.laws.Add(law, value = new());
            return value;
        }
    }
    internal static class ResourceLibrary
    {
        internal static readonly Food berries = new();
        internal sealed class Food { public int restore_nutrition = 30; }
    }
    internal sealed class ZoneData { public int x, y; }
    internal sealed partial class CityData : MetaObjectData
    {
        public long kingdomID, founder_id;
        public string founder_name, original_actor_asset;
        public double timestamp_kingdom;
        public int total_births, total_food_consumed;
        public List<ZoneData> zones = new();
    }
    internal sealed partial class KingdomData : MetaObjectData
    {
        public long capitalID, kingID;
        public string original_actor_asset;
        public double timestamp_king_rule;
        public int total_births;
    }
    internal sealed partial class FamilyData : MetaObjectData
    {
        public long alpha_id, main_founder_id_1, main_founder_id_2, subspecies_id, founder_city_id,
            founder_kingdom_id, original_family_1, original_family_2;
        public string species_id, founder_actor_name_1, founder_actor_name_2, subspecies_name,
            founder_city_name, founder_kingdom_name;
        public int total_births;
    }

    internal sealed class ActorAsset
    {
        public string id, kingdom_id_civilization = "human";
        public bool civ = true;
        public int months_breeding_timeout = 3;
        public ActorAsset architecture_asset => this;
        public string getNameTemplate(MetaType kind) => kind.ToString();
        public Dictionary<string, string> building_ids_for_construction = new() { ["order_tent"] = "test" };
        public AssetManager.TestAsset getBuilding(string key) => AssetManager.buildings.get(getBuildingID(key));
        public string getBuildingID(string key) => building_ids_for_construction[key];
        public List<string> default_subspecies_traits = new()
            { "prefrontal_cortex", "reproduction_strategy_viviparity", "reproduction_sexual" };
    }
    internal static partial class AssetManager
    {
        internal static readonly Actors actor_library = new(), kingdoms = new();
        internal sealed class Actors { public ActorAsset get(string id) => new() { id = id }; }
    }

    internal static class DimensionSceneSpawn
    {
        internal sealed class AnimalProfile
        {
            public readonly ActorAsset Asset;
            public readonly SubspeciesData Species;
            public bool EatsFruit = true;
            public int Health = 100, MaxNutrition = 100, Cost = 50, Lifespan = 70, Offspring = 5;
            public AnimalProfile(ActorAsset asset, SubspeciesData species) { Asset = asset; Species = species; }
        }

        public static ActorData AddAnimal(SavedMap map, AnimalProfile profile, int x, int y, double now,
            bool juvenile, bool manual)
        {
            long id = map.mapStats.getNextId("unit");
            var actor = new ActorData
            {
                id = id, x = x, y = y, asset_id = profile.Asset.id, created_time = now,
                health = profile.Health, nutrition = 100, age_overgrowth = juvenile ? 0 : 20,
                sex = id % 2 == 0 ? ActorSex.Male : ActorSex.Female,
                profession = UnitProfession.Nothing, subspecies = profile.Species?.id ?? -1
            };
            map.actors_data.Add(actor);
            return actor;
        }
    }
}
#endif
