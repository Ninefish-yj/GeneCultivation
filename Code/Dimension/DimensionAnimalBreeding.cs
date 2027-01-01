using System;
using System.Collections.Generic;
using System.IO;

namespace Code.Dimension
{
    internal static partial class DimensionSceneSpawn
    {
        internal sealed class AnimalProfile
        {
            internal readonly ActorAsset Asset;
            internal readonly SubspeciesData Species;
            internal readonly int Health, Stamina, Lifespan, Offspring, Limit, Cost;
            internal readonly int MaxNutrition, Metabolism;
            internal readonly bool Grazes, EatsFruit;

            internal AnimalProfile(ActorAsset asset, SubspeciesData species)
            {
                Asset = asset;
                Species = species;
                var traits = species == null ? asset.default_subspecies_traits : species.saved_traits;
                var stats = new BaseStats();
                var meta = new BaseStats();
                stats.mergeStats(asset.base_stats);
                if (species == null)
                {
                    foreach (GenomePart part in asset.genome_parts)
                        if (part.id == "health" || part.id == "stamina" || part.id == "lifespan" || part.id == "offspring")
                            stats[part.id] += part.value;
                }
                else
                {
                    // 只重算本地存档染色体，不调用会访问活动地图法则或随机数的 createFrom。
                    foreach (var data in species.saved_chromosome_data)
                    {
                        var chromosome = new Chromosome(data.chromosome_type, false);
                        chromosome.load(data);
                        stats.mergeStats(chromosome.getStats());
                        meta.mergeStats(chromosome.getStatsMeta());
                    }
                }
                if (traits != null)
                    foreach (var id in traits)
                    {
                        var trait = AssetManager.subspecies_traits.get(id);
                        if (trait == null || trait.id != id) throw new InvalidDataException("未注册的维度亚种特质 " + id);
                        stats.mergeStats(trait.base_stats);
                        meta.mergeStats(trait.base_stats_meta);
                    }
                Health = (int)stats["health"];
                Limit = (int)meta["limit_population"];
                MaxNutrition = asset.nutrition_max + (int)meta["max_nutrition"];
                Metabolism = Math.Max(SimGlobals.m.base_metabolic_rate, (int)meta["metabolic_rate"]);
                Grazes = meta.hasTag("needs_food") && meta.hasTag("diet_grass") && MaxNutrition > 0;
                EatsFruit = meta.hasTag("needs_food") && meta.hasTag("diet_fruits") && MaxNutrition > 0;
                Stamina = (int)stats["stamina"];
                Lifespan = (int)stats["lifespan"];
                Offspring = (int)stats["offspring"];
                Cost = traits?.Contains("stomach") == true ? SimGlobals.m.nutrition_cost_new_baby : 0;
            }
        }

        internal static void Breed(SavedMap map, DimensionLiveGrid grid, long month, Func<int, int, bool> blocked)
        {
            if (map.actors_data.Count < 2) return;
            var law = DimensionLaws.Option(map, WorldLawLibrary.world_law_animals_babies);
            if (!law.boolVal) return;

            double now = month * 5d;
            var occupied = new HashSet<int>();
            var families = new Dictionary<long, (int count, double latest)>();
            var chunks = new Dictionary<(int, int), int>();
            var populations = new Dictionary<(string, long), int>();
            var profiles = new Dictionary<(string, long), AnimalProfile>();
            var males = new Dictionary<(string, long, int), ActorData>();
            var females = new List<ActorData>();
            void AddChild(long parent, double time)
            {
                if (parent <= 0) return;
                if (families.TryGetValue(parent, out var prior))
                    families[parent] = (prior.count + 1, Math.Max(prior.latest, time));
                else families.Add(parent, (1, time));
            }
            int Density(int x, int y)
            {
                chunks.TryGetValue((x / Config.CHUNK_SIZE, y / Config.CHUNK_SIZE), out int n);
                return n;
            }
            void Register(ActorData actor)
            {
                occupied.Add(actor.x + actor.y * grid.Width);
                chunks[(actor.x / Config.CHUNK_SIZE, actor.y / Config.CHUNK_SIZE)] = Density(actor.x, actor.y) + 1;
                var key = (actor.asset_id, actor.subspecies);
                populations.TryGetValue(key, out int n);
                populations[key] = n + 1;
                AddChild(actor.parent_id_1, actor.created_time);
                AddChild(actor.parent_id_2, actor.created_time);
            }
            foreach (var actor in map.actors_data)
                if (actor.health > 0) Register(actor);

            foreach (var actor in map.actors_data)
            {
                if (actor.health <= 0 || actor.transportID > 0 || actor.cityID > 0 || actor.civ_kingdom_id > 0 ||
                    !grid.CanStand(actor.x, actor.y) || blocked(actor.x, actor.y) ||
                    actor.saved_traits?.Contains("infertile") == true) continue;
                var key = (actor.asset_id, actor.subspecies);
                if (!profiles.TryGetValue(key, out var profile))
                {
                    var asset = AssetManager.actor_library.get(actor.asset_id);
                    if (!IsAnimal(asset, actor.asset_id)) continue;
                    SubspeciesData species = null;
                    if (actor.subspecies > 0)
                    {
                        species = map.subspecies.Find(s => s.id == actor.subspecies);
                        if (species == null || species.species_id != actor.asset_id)
                            throw new InvalidDataException("维度动物与本地亚种不匹配 " + actor.id);
                    }
                    var traits = species == null ? asset.default_subspecies_traits : species.saved_traits;
                    if (!IsLandAnimal(traits) || !DimensionAnimalRules.PairedBirth(traits)) continue;
                    profiles.Add(key, profile = new AnimalProfile(asset, species));
                }
                if (profile.Health < 1 || actor.nutrition < profile.Cost) continue;
                bool known = families.TryGetValue(actor.id, out var children);
                if (!DimensionAnimalRules.CanBreed(now, actor.created_time, actor.age_overgrowth, profile.Lifespan,
                    profile.Offspring, children.count, known ? children.latest : double.NegativeInfinity,
                    profile.Asset.months_breeding_timeout, actor.saved_traits?.Contains("immortal") == true)) continue;
                if (actor.sex == ActorSex.Female) females.Add(actor);
                else if (actor.sex == ActorSex.Male)
                    males[(actor.asset_id, actor.subspecies, actor.x + actor.y * grid.Width)] = actor;
            }

            foreach (var mother in females)
            {
                var key = (mother.asset_id, mother.subspecies);
                var profile = profiles[key];
                int limit = profile.Asset.animal_breeding_close_units_limit;
                if ((profile.Limit > 0 && populations[key] >= profile.Limit) || Density(mother.x, mother.y) >= limit) continue;
                ActorData father = null;
                int free = -1;
                foreach (int cell in DimensionAnimalRules.Neighbors(mother.x, mother.y, grid.Width, grid.Height))
                {
                    int x = cell % grid.Width, y = cell / grid.Width;
                    if (Density(x, y) >= limit) continue;
                    if (males.TryGetValue((mother.asset_id, mother.subspecies, cell), out var male) &&
                        !DimensionAnimalRules.Related(mother.id, mother.parent_id_1, mother.parent_id_2,
                            male.id, male.parent_id_1, male.parent_id_2)) father = male;
                    if (!occupied.Contains(cell) && grid.CanStand(x, y) && !blocked(x, y)) free = cell;
                }
                if (father == null || free < 0) continue;
                var baby = AddAnimal(map, profile, free % grid.Width, free / grid.Width, now, true, false);
                baby.parent_id_1 = mother.id;
                baby.parent_id_2 = father.id;
                baby.generation = Math.Max(mother.generation, father.generation) + 1;
                mother.births++;
                father.births++;
                mother.nutrition -= profile.Cost;
                father.nutrition -= profile.Cost;
                males.Remove((father.asset_id, father.subspecies, father.x + father.y * grid.Width));
                map.mapStats.creaturesBorn++;
                Register(baby);
            }
        }
    }
}
