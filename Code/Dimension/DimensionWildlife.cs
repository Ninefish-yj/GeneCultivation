using System;
using System.Collections.Generic;
using System.IO;

namespace Code.Dimension
{
    /// <summary>独立世界按自身时钟和法则更新动物。这里不访问活动图的单位、区块或法则缓存。</summary>
    internal sealed class DimensionWildlife
    {
        private readonly SavedMap _map;
        private readonly DimensionLiveGrid _grid;
        private readonly DimensionEcology _ecology;
        private readonly int _seed;
        private readonly Func<int, int, bool> _blocked;
        private readonly HashSet<int> _occupied = new HashSet<int>();
        private readonly int _spawnInterval;
        private readonly bool _spawn, _oldAge;
        private readonly bool _hunger;
        private readonly int _decayInterval;
        private readonly Action<long> _forget;
        private readonly DimensionForage _forage;
        private readonly Dictionary<string, DimensionSceneSpawn.AnimalProfile> _profiles =
            new Dictionary<string, DimensionSceneSpawn.AnimalProfile>();

        internal DimensionWildlife(SavedMap map, DimensionLiveGrid grid, DimensionEcology ecology, int seed,
            Func<int, int, bool> blocked, Action<long> forget)
        {
            _map = map;
            _grid = grid;
            _ecology = ecology;
            _seed = seed;
            _blocked = blocked;
            _forget = forget;
            _forage = new DimensionForage(grid, ecology, blocked);
            _hunger = Enabled(WorldLawLibrary.world_law_hunger);
            _decayInterval = checked((int)Math.Ceiling(SimGlobals.m.interval_nutrition_decay * DimensionEcology.StepsPerSecond));
            if (_decayInterval < 1) throw new InvalidDataException("原版营养消耗间隔必须为正");
            var behaviour = AssetManager.world_behaviours.get("unit_spawn");
            if (behaviour == null || behaviour.id != "unit_spawn" || behaviour.interval <= 0)
                throw new InvalidDataException("原版动物生成行为未注册");
            _spawnInterval = checked((int)Math.Ceiling(behaviour.interval * DimensionEcology.StepsPerSecond));
            _spawn = behaviour.enabled && Enabled(WorldLawLibrary.world_law_animals_spawn);
            _oldAge = Enabled(WorldLawLibrary.world_law_old_age);
        }

        private bool Enabled(WorldLawAsset law)
        {
            var option = _map.worldLaws.list.Find(entry => entry.name == law.id);
            if (option == null) throw new InvalidDataException("维度缺少世界法则 " + law.id);
            return option.boolVal;
        }

        // 只接管本地生成的陆地野生动物。主图访客、已登记的亚种和城市成员保留原版关系。
        private static bool Local(ActorData a) =>
            a.subspecies <= 0 && a.cityID <= 0 && a.civ_kingdom_id <= 0 && a.transportID <= 0 && a.health > 0;

        private DimensionSceneSpawn.AnimalProfile Profile(ActorAsset asset)
        {
            if (!_profiles.TryGetValue(asset.id, out var profile))
                _profiles.Add(asset.id, profile = new DimensionSceneSpawn.AnimalProfile(asset, null));
            return profile;
        }

        internal int? Forage(ActorData a, ActorAsset asset, long tick)
        {
            if (!Local(a) || !asset.default_animal || asset.civ) return null;
            var profile = Profile(asset);
            if (!profile.Grazes || a.nutrition > profile.MaxNutrition * SimGlobals.m.nutrition_level_hungry) return null;
            int cell = a.x + a.y * _grid.Width;
            if ((tick + a.id) % DimensionEcology.StepsPerSecond != 0) return cell;
            int? step = _forage.Find(a.x, a.y, Config.CHUNK_SIZE);
            if (step != cell) return step;
            a.nutrition = _forage.Eat(a.x, a.y, a.nutrition, profile.MaxNutrition,
                TopTileLibrary.grass_low.nutrition, TopTileLibrary.grass_high.nutrition);
            a.food_consumed++;
            return cell;
        }

        internal void Metabolize(long tick)
        {
            if (tick % _decayInterval != 0) return;
            for (int i = _map.actors_data.Count - 1; i >= 0; i--)
            {
                var a = _map.actors_data[i];
                if (!Local(a)) continue;
                var asset = AssetManager.actor_library.get(a.asset_id);
                if (!asset.default_animal || asset.civ || asset.force_ocean_creature || asset.flying) continue;
                var profile = Profile(asset);
                if (!profile.Grazes) continue;
                a.nutrition = DimensionForage.Decay(a.nutrition, profile.Metabolism, profile.MaxNutrition);
                int loss = DimensionForage.StarvationLoss(a.nutrition, _hunger, profile.Health,
                    SimGlobals.m.starvation_damage_multiplier);
                if (loss <= 0) continue;
                a.health -= loss;
                if (a.health > 0) continue;
                Remove(i);
                _map.mapStats.deaths_hunger++;
            }
        }

        private void Remove(int index)
        {
            _forget(_map.actors_data[index].id);
            _map.actors_data.RemoveAt(index);
            _map.mapStats.deaths++;
            _map.mapStats.population = _map.actors_data.Count;
        }

        internal void Step(long tick)
        {
            if (tick % DimensionEcology.StepsPerMonth == 0)
            {
                long month = tick / DimensionEcology.StepsPerMonth;
                if (_oldAge && month % 12 == 0) AgeWildAnimals(month);
                DimensionSceneSpawn.Breed(_map, _grid, month, _blocked);
            }
            if (_spawn && tick % _spawnInterval == 0) Populate(tick);
        }

        private void Populate(long tick)
        {
            var random = new Random(unchecked(_seed ^ (int)tick));
            int? origin = _ecology.GrasslandAt((uint)random.Next());
            if (!origin.HasValue) return;
            var biome = AssetManager.biome_library.get("biome_grass");
            if (!biome.pot_spawn_units_auto) return;
            var pool = biome.pot_units_spawn;
            int x = origin.Value % _grid.Width, y = origin.Value / _grid.Width;
            _occupied.Clear();
            int nearby = 0;
            foreach (ActorData actor in _map.actors_data)
            {
                if (actor.health <= 0) continue;
                _occupied.Add(actor.x + actor.y * _grid.Width);
                if (Math.Abs(actor.x / Config.CHUNK_SIZE - x / Config.CHUNK_SIZE) <= 1 &&
                    Math.Abs(actor.y / Config.CHUNK_SIZE - y / Config.CHUNK_SIZE) <= 1) nearby++;
            }
            // 与原版 updateUnitSpawn 一样，在稀疏区块中放置小群。候选来自草地的加权动物表。
            if (nearby > 4) return;
            int start = random.Next(pool.Count);
            for (int i = 0; i < pool.Count; i++)
            {
                string id = pool[(start + i) % pool.Count];
                var asset = AssetManager.actor_library.get(id);
                if (asset == null || asset.id != id) throw new InvalidDataException("草地动物未注册 " + id);
                int limit = asset.max_random_amount;
                foreach (var actor in _map.actors_data) if (actor.asset_id == id) limit--;
                if (limit <= 0) continue;
                int group = Math.Min(limit, random.Next(2, 5));
                int placed = 0;
                for (int dy = -1; dy <= 1 && placed < group; dy++)
                    for (int dx = -1; dx <= 1 && placed < group; dx++)
                    {
                        int px = x + dx, py = y + dy;
                        if (!_grid.CanStand(px, py) || _blocked(px, py) || _occupied.Contains(px + py * _grid.Width)) continue;
                        string ground = _grid.Get(px, py);
                        if (ground != DimensionEcology.Grass && ground != "soil_high:grass_high") continue;
                        if (DimensionSceneSpawn.TrySpawnWild(_map, id, px, py, (double)tick / DimensionEcology.StepsPerSecond))
                            placed++;
                    }
                if (placed > 0) return;
            }
        }

        private void AgeWildAnimals(long month)
        {
            // 只处理外侧自然生成、尚未登记原版亚种的野生动物。城市、家族和装备关系由原版维护。
            for (int i = _map.actors_data.Count - 1; i >= 0; i--)
            {
                var actor = _map.actors_data[i];
                if (!Local(actor) ||
                    actor.saved_traits?.Contains("immortal") == true) continue;
                var asset = AssetManager.actor_library.get(actor.asset_id);
                if (!asset.default_animal || asset.civ) continue;
                double lifespan = asset.getStatsForOverview()["lifespan"];
                double age = Math.Floor((month * 5d - actor.created_time) / 60d) + actor.age_overgrowth;
                if (lifespan <= 0 || age <= lifespan) continue;
                // 原版 Actor.checkNaturalDeath 使用超龄比例计算年度概率。
                double chance = Math.Min(0.9, 1d / (1d + Math.Exp(-5d * ((age - lifespan) / lifespan - 0.5d))));
                if (new Random(unchecked(_seed ^ (int)actor.id ^ (int)month)).NextDouble() >= chance) continue;
                Remove(i);
                _map.mapStats.deaths_age++;
            }
        }
    }
}
