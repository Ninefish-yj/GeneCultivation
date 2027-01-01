#if UNIT_TESTS
using System;
using System.Collections.Generic;
using System.IO;
using Xunit;

namespace Code.Dimension
{
    // 仅在该命名空间模拟原版存档字段，避免影响 SaveSchema 等其他测试的 ActorData。
    internal sealed class CustomDataContainer<T> : Dictionary<string, T> { }

    internal sealed partial class SavedMap
    {
        public readonly List<FamilyData> families = new();
        public readonly List<CityData> cities = new();
        public readonly List<KingdomData> kingdoms = new();
        public readonly Dictionary<string, PlayerOptionData> laws = new();
        public readonly List<WarData> wars = new List<WarData>();
        public readonly List<BuildingData> buildings = new List<BuildingData>();
        public int width = 1, height = 1;
        public readonly List<string> tileMap = new List<string> { "soil_low:grass_low", "deep_ocean" };
        public readonly int[][] tileArray = new int[64][];
        public readonly int[][] tileAmounts = new int[64][];
        public readonly MapStats mapStats = new MapStats();
        public readonly List<ActorData> actors_data = new List<ActorData>();
        public readonly List<SubspeciesData> subspecies = new List<SubspeciesData>();

        public SavedMap()
        {
            for (int y = 0; y < 64; y++)
            {
                tileArray[y] = new[] { 0 };
                tileAmounts[y] = new[] { 64 };
            }
        }
    }

    internal sealed partial class MapStats
    {
        public double world_time;
        public int deaths, deaths_weapon, warsStarted, peacesMade, alliancesMade, alliancesDissolved;
        public long id_war = 1, id_alliance = 1, id_diplomacy = 1, id_army = 1;
        public long id_unit = 1, id_subspecies = 1;
        public long id_family = 1, id_kingdom = 1, id_city = 1, id_building = 1;
        public int familiesCreated, kingdomsCreated, citiesCreated, housesBuilt, creaturesBorn;
        public long getNextId(string kind) => kind switch
        {
            "unit" => id_unit++,
            "army" => id_army++,
            "alliance" => id_alliance++,
            "diplomacy" => id_diplomacy++,
            "war" => id_war++,
            "city" => id_city++,
            "kingdom" => id_kingdom++,
            "family" => id_family++,
            "building" => id_building++,
            "subspecies" => id_subspecies++,
            _ => throw new ArgumentException(kind)
        };
    }

    internal class ObjectData
    {
        public long id;
        public double created_time;
        public string name;
        public bool custom_name;
        public int generation;
        public List<string> saved_traits;
        public CustomDataContainer<long> custom_data_long;
        public void set(string key, long value) => (custom_data_long ??= new CustomDataContainer<long>())[key] = value;
        public void get(string key, out long value)
        {
            value = 0;
            custom_data_long?.TryGetValue(key, out value);
        }
    }

    internal sealed class SubspeciesData : MetaObjectData
    {
        public string species_id, biome_variant;
        public List<string> saved_chromosome_data, saved_actor_birth_traits;
        public int skin_id, color_id, original_color_id, mutation, banner_background_id;
    }

    internal sealed class ActorData : ObjectData
    {
        public int x, y, head, sex, phenotype_index, phenotype_shade, age_overgrowth;
        public int health, mana, stamina, nutrition, happiness, level, experience, kills, renown, births, food_consumed;
        public bool favorite;
        public string asset_id, favorite_food;
        public UnitProfession profession;
        public long homeBuildingID = -1, civ_kingdom_id = -1, transportID = -1;
        public long subspecies = -1, cityID = -1;
        public long family = -1, ancestor_family = -1, clan = -1, army = -1, culture = -1, religion = -1, language = -1, plot = -1;
        public long lover = -1, best_friend_id = -1, parent_id_1 = -1, parent_id_2 = -1;
        public List<long> saved_items;
        public ActorBag inventory;
        public CustomDataContainer<float> custom_data_float;
        public CustomDataContainer<int> custom_data_int;
        public CustomDataContainer<bool> custom_data_bool;
        public CustomDataContainer<string> custom_data_string;
        public HashSet<string> custom_data_flags;
        public bool hasFlag(string id) => custom_data_flags?.Contains(id) == true;
        public void addFlag(string id) => (custom_data_flags ??= new HashSet<string>()).Add(id);
    }

    internal sealed class ActorBag
    {
        public Dictionary<string, ResourceContainer> dict = new Dictionary<string, ResourceContainer>();
        public string last_item_to_render;
    }
    internal struct ResourceContainer
    {
        public readonly string id;
        public int amount;
        public ResourceContainer(string id, int amount) { this.id = id; this.amount = amount; }
    }

    public class DimensionTravelerTests
    {
        private static readonly DimensionSpaceRegion Region = new DimensionSpaceRegion
        {
            Width = 64, Height = 64, GateX = 16, GateY = 32
        };

        private static long Enter(SavedMap home, SavedMap world)
        {
            return DimensionTraveler.Enter(home, world, 42, Region, key => key == "soil_low",
                (_, _) => throw new InvalidOperationException("Unexpected arrival outside the gate"));
        }

        private static SavedMap Home()
        {
            var home = new SavedMap();
            home.mapStats.world_time = 540;
            home.actors_data.Add(new ActorData
            {
                id = 42, x = 100, y = 200, cityID = 7, saved_items = new List<long> { 2 },
                inventory = new ActorBag { dict = new Dictionary<string, ResourceContainer> { ["food"] = new ResourceContainer("food", 12) }, last_item_to_render = "food" },
                created_time = 120, health = 90, subspecies = 3, saved_traits = new List<string> { "ds_sect_leader", "strong" },
                custom_data_float = new CustomDataContainer<float> { ["ds_qi"] = 12 },
                custom_data_string = new CustomDataContainer<string> { ["gc_genome"] = "abc", ["ds_sect_org_state"] = "home" }
            });
            home.subspecies.Add(new SubspeciesData { id = 3, species_id = "human" });
            return home;
        }

        [Fact]
        public void RepeatedCrossingsTransferOnlyCurrentCargoAndNeverLinkTheTwoBags()
        {
            var home = Home();
            var child = new SavedMap();
            var original = home.actors_data[0];
            long local = Enter(home, child);
            var bag = Assert.Single(child.actors_data).inventory;
            Assert.NotSame(original.inventory.dict, bag.dict);
            Assert.Equal(12, bag.dict["food"].amount);
            bag.dict["food"] = new ResourceContainer("food", 3);
            Assert.Equal(12, original.inventory.dict["food"].amount);
            DimensionTraveler.Return(home, child, 42, local, true);
            Assert.NotSame(bag.dict, original.inventory.dict);
            Assert.Equal(3, original.inventory.dict["food"].amount);
            Assert.Empty(child.actors_data);
            local = Enter(home, child);
            Assert.Equal(3, Assert.Single(child.actors_data).inventory.dict["food"].amount);
            child.actors_data[0].inventory = null;
            DimensionTraveler.Return(home, child, 42, local, true);
            Assert.Null(original.inventory);
            Assert.Equal(2L, Assert.Single(original.saved_items));
        }

        [Fact]
        public void SavingDuringVisitAndReturningPreservesOneTravelerAndOneElapsedAge()
        {
            foreach (var elapsed in new[] { 30d, 60d })
            {
                var home = Home();
                var child = new SavedMap();
                child.mapStats.world_time = 90;
                long id = Enter(home, child);
                home.mapStats.world_time += elapsed;
                child.mapStats.world_time += elapsed;
                DimensionTraveler.Return(home, child, 42, id, true);
                var unit = Assert.Single(home.actors_data);
                Assert.Equal(420 + elapsed, home.mapStats.world_time - unit.created_time);
                Assert.Equal(12, unit.inventory.dict["food"].amount);
                Assert.Empty(child.actors_data);
            }
        }

        [Fact]
        public void RoundTrip_TransfersGrowthAndElapsedAge_WithoutLeakingWorldReferences()
        {
            var home = Home();
            var world = new SavedMap();
            world.mapStats.world_time = 90;
            world.actors_data.Add(new ActorData { id = 42, health = 11 });
            world.mapStats.id_unit = 43;
            world.subspecies.Add(new SubspeciesData { id = 3, species_id = "elf" });
            world.mapStats.id_subspecies = 4;
            long id = Enter(home, world);
            var visitor = world.actors_data[1];
            Assert.Equal(43, id);
            Assert.Equal((16, 32), (visitor.x, visitor.y));
            Assert.Equal(4, visitor.subspecies);
            Assert.Equal("human", world.subspecies[1].species_id);
            Assert.Equal(-1, visitor.cityID);
            Assert.Null(visitor.saved_items);
            Assert.DoesNotContain("ds_sect_leader", visitor.saved_traits);
            Assert.False(visitor.custom_data_string.ContainsKey("ds_sect_org_state"));
            Assert.Equal("abc", visitor.custom_data_string["gc_genome"]);
            Assert.Equal(420d, world.mapStats.world_time - visitor.created_time);

            visitor.health = 57;
            visitor.level = 13;
            visitor.custom_data_float["ds_qi"] = 48;
            visitor.custom_data_string["gc_genome"] = "xyz";
            visitor.saved_traits.Remove("strong");
            visitor.saved_traits.Add("fast");
            world.mapStats.world_time += 60;
            DimensionTraveler.Return(home, world, 42, id, true);

            ActorData original = Assert.Single(home.actors_data);
            Assert.Equal((42L, 100, 200, 7L, 3L), (original.id, original.x, original.y, original.cityID, original.subspecies));
            Assert.Equal(2, Assert.Single(original.saved_items));
            Assert.Equal((57, 13), (original.health, original.level));
            Assert.Equal(480d, home.mapStats.world_time - original.created_time);
            Assert.Equal(48f, original.custom_data_float["ds_qi"]);
            Assert.Equal("xyz", original.custom_data_string["gc_genome"]);
            Assert.Equal("home", original.custom_data_string["ds_sect_org_state"]);
            Assert.Equal(new[] { "ds_sect_leader", "fast" }, original.saved_traits);
            Assert.Equal(11, Assert.Single(world.actors_data).health);
            long next = Enter(home, world);
            Assert.NotEqual(id, next);
            Assert.Equal(2, world.subspecies.Count);
            Assert.Equal(4, world.actors_data[1].subspecies);
        }

        [Fact]
        public void MissingDeadVisitor_IsNotResurrected_AndSameNumberedNativeIsUntouched()
        {
            var home = Home();
            var world = new SavedMap();
            world.actors_data.Add(new ActorData { id = 42 });
            world.mapStats.id_unit = 43;
            long id = Enter(home, world);
            world.actors_data.RemoveAt(1);
            DimensionTraveler.Return(home, world, 42, id, false);
            Assert.Empty(home.actors_data);
            Assert.Equal(42, Assert.Single(world.actors_data).id);
        }

        [Fact]
        public void FloodedGate_UsesNearestDryTile_WithoutEditingTerrain()
        {
            var world = new SavedMap();
            world.tileArray[32] = new[] { 0, 1, 0 };
            world.tileAmounts[32] = new[] { 11, 10, 43 };
            (int x, int y) notice = default;
            DimensionTraveler.Enter(Home(), world, 42, Region, key => key == "soil_low",
                (x, y) => notice = (x, y));
            var visitor = Assert.Single(world.actors_data);
            Assert.Equal((16, 31), (visitor.x, visitor.y));
            Assert.Equal((visitor.x, visitor.y), notice);
            Assert.Equal(new[] { 0, 1, 0 }, world.tileArray[32]);
        }

        [Fact]
        public void FloodedWorld_StopsBeforeAllocatingActorOrSpecies()
        {
            var world = new SavedMap();
            world.tileMap[0] = "deep_ocean";
            var home = Home();
            Assert.Throws<InvalidOperationException>(() => Enter(home, world));
            Assert.Single(home.actors_data);
            Assert.Empty(world.actors_data);
            Assert.Empty(world.subspecies);
            Assert.Equal(1, world.mapStats.id_unit);
        }

        [Fact]
        public void WrongSource_IsRejectedBeforeRemovingEitherUnit()
        {
            var home = Home();
            var world = new SavedMap();
            world.actors_data.Add(new ActorData { id = 42, health = 5 });
            Assert.Throws<InvalidDataException>(() => DimensionTraveler.Return(home, world, 42, 42, true));
            Assert.Equal(90, Assert.Single(home.actors_data).health);
            Assert.Equal(5, Assert.Single(world.actors_data).health);
        }

        [Fact]
        public void MissingLiveVisitor_AbortsSaveWithoutTreatingItAsDeath()
        {
            var home = Home();
            var world = new SavedMap();
            long id = Enter(home, world);
            world.actors_data.Clear();
            Assert.Throws<InvalidDataException>(() => DimensionTraveler.Return(home, world, 42, id, true));
            Assert.Equal(90, Assert.Single(home.actors_data).health);
        }

        [Fact]
        public void IdentityTravelsButWorldOfficesStayAtHome()
        {
            var home = Home();
            var world = new SavedMap();
            ActorData original = home.actors_data[0];
            original.saved_traits.Add("ds_era_dominator_trait");
            original.custom_data_string["divine_name"] = "A";
            original.custom_data_string["divine_name_west"] = "B";
            long id = Enter(home, world);
            var visitor = Assert.Single(world.actors_data);
            Assert.True(DimensionTraveler.MatchesOrigin(visitor, 42));
            Assert.DoesNotContain("ds_era_dominator_trait", visitor.saved_traits);
            Assert.Equal("A", visitor.custom_data_string["divine_name"]);
            Assert.Equal("B", visitor.custom_data_string["divine_name_west"]);
            DimensionTraveler.Return(home, world, 42, id, true);
            Assert.Contains("ds_era_dominator_trait", original.saved_traits);
        }
    }
}
#endif
