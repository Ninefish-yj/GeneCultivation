using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Code.Dimension
{
    /// <summary>在已脱离运行态的原版存档之间转移一名旅行者。每张地图使用自己的单位和亚种编号。</summary>
    internal static class DimensionTraveler
    {
        private const string OriginKey = "ds_dim_traveler_origin";
        internal static bool IsTraveler(ActorData data)
        {
            data.get(OriginKey, out long origin);
            return origin > 0;
        }
        private const string SpeciesKey = "ds_dim_species_origin";

        internal static long Enter(SavedMap home, SavedMap destination, long actorId, DimensionSpaceRegion region,
            Func<string, bool> canStand, Action<int, int> moved)
        {
            if (region == null || !region.Contains(region.GateX, region.GateY) || region.X != 0 || region.Y != 0 ||
                region.Width != destination.width * DimensionRealMapRules.ZoneTileSize ||
                region.Height != destination.height * DimensionRealMapRules.ZoneTileSize)
                throw new InvalidDataException("维度之门超出地图范围");

            ActorData source = HomeActor(home, actorId);
            if (source.health <= 0) throw new InvalidDataException("无法转移已死亡单位 " + actorId);
            var arrival = FindArrival(destination, region, canStand);
            long id = destination.mapStats.getNextId("unit");
            if (id <= 0 || destination.actors_data.Exists(a => a.id == id))
                throw new InvalidDataException("维度单位编号冲突 " + id);

            // 保留原世界中的位置、装备、城市和亲属关系。目标地图只接收个人属性。
            var traveler = new ActorData
            {
                id = id, x = arrival.x, y = arrival.y,
                name = source.name, custom_name = source.custom_name, favorite = source.favorite,
                asset_id = source.asset_id, sex = source.sex, head = source.head, generation = source.generation,
                favorite_food = source.favorite_food, phenotype_index = source.phenotype_index,
                phenotype_shade = source.phenotype_shade,
                inventory = CopyInventory(source.inventory),
                subspecies = ImportSpecies(home, destination, source.subspecies)
            };
            TransferProgress(source, traveler, destination.mapStats.world_time - home.mapStats.world_time);
            traveler.set(OriginKey, actorId);
            destination.actors_data.Add(traveler);
            if (traveler.x != region.GateX || traveler.y != region.GateY) moved(traveler.x, traveler.y);
            return id;
        }

        // 每段 RLE 只检查横坐标最靠近门的一格。距门更远的行不会给出更近的落点。
        private static (int x, int y) FindArrival(SavedMap map, DimensionSpaceRegion region, Func<string, bool> canStand)
        {
            int gateX = region.GateX, gateY = region.GateY;
            int bestX = -1, bestY = -1;
            long distance = long.MaxValue;
            var passable = new Dictionary<int, bool>();
            for (int dy = 0; dy < region.Height && (long)dy * dy < distance; dy++)
            {
                if (gateY - dy >= 0) ScanRow(gateY - dy);
                if (dy > 0 && gateY + dy < region.Height) ScanRow(gateY + dy);
            }
            if (bestX < 0) throw new InvalidOperationException("维度没有可站立的地形，无法进入");
            return (bestX, bestY);

            void ScanRow(int y)
            {
                int[] ids = map.tileArray[y], lengths = map.tileAmounts[y];
                if (ids.Length != lengths.Length) throw new InvalidDataException("维度地形段数量不一致");
                int left = 0;
                for (int i = 0; i < ids.Length; i++)
                {
                    if (lengths[i] <= 0 || lengths[i] > region.Width - left)
                        throw new InvalidDataException("维度地形段长度无效");
                    int end = left + lengths[i];
                    int x = Math.Min(end - 1, Math.Max(left, gateX));
                    long dx = x - gateX, dy = y - gateY;
                    long d = dx * dx + dy * dy;
                    if (d < distance)
                    {
                        if (!passable.TryGetValue(ids[i], out bool land))
                        {
                            string id = map.tileMap[ids[i]];
                            int colon = id.IndexOf(':');
                            land = canStand(colon < 0 ? id : id.Substring(0, colon));
                            passable.Add(ids[i], land);
                        }
                        if (land) { distance = d; bestX = x; bestY = y; }
                    }
                    left = end;
                }
                if (left != region.Width) throw new InvalidDataException("维度地形行宽无效");
            }
        }

        internal static bool MatchesOrigin(ActorData traveler, long actorId)
        {
            traveler.get(OriginKey, out long origin);
            return origin == actorId;
        }

        internal static void Return(SavedMap home, SavedMap destination, long actorId, long localId, bool aliveAtCapture)
        {
            ActorData original = HomeActor(home, actorId);
            if (localId <= 0) throw new InvalidDataException("旅行者本地编号无效 " + localId);
            ActorData traveler = destination.actors_data.SingleOrDefault(a => a.id == localId);
            if (aliveAtCapture != (traveler != null && traveler.health > 0))
                throw new InvalidDataException("维度快照与旅行者存活状态不一致 " + localId);
            if (traveler != null)
            {
                if (!MatchesOrigin(traveler, actorId)) throw new InvalidDataException("旅行者来源与主世界单位不一致 " + localId);
                destination.actors_data.Remove(traveler);
            }
            // SavedMap.create 只保存存活单位。已死亡的旅行者不能在主世界重新出现。
            if (traveler == null || traveler.health <= 0)
            {
                home.actors_data.Remove(original);
                return;
            }
            TransferProgress(traveler, original, home.mapStats.world_time - destination.mapStats.world_time);
            original.inventory = CopyInventory(traveler.inventory);
        }

        private static ActorData HomeActor(SavedMap home, long actorId)
        {
            if (actorId <= 0) throw new InvalidDataException("主世界旅行者编号无效 " + actorId);
            return home.actors_data.SingleOrDefault(a => a.id == actorId)
                ?? throw new InvalidDataException("主世界缺少旅行者 " + actorId);
        }

        private static long ImportSpecies(SavedMap home, SavedMap destination, long sourceId)
        {
            if (sourceId <= 0) return sourceId;
            foreach (SubspeciesData local in destination.subspecies)
            {
                local.get(SpeciesKey, out long origin);
                if (origin == sourceId) return local.id;
            }

            SubspeciesData source = home.subspecies.SingleOrDefault(s => s.id == sourceId)
                ?? throw new InvalidDataException("主世界缺少旅行者亚种 " + sourceId);
            long id = destination.mapStats.getNextId("subspecies");
            if (id <= 0 || destination.subspecies.Exists(s => s.id == id))
                throw new InvalidDataException("维度亚种编号冲突 " + id);
            // 不带入主世界亚种谱系、演化目标或统计数据。保留染色体和表现型。
            var species = new SubspeciesData
            {
                id = id, species_id = source.species_id, name = source.name, custom_name = source.custom_name,
                saved_chromosome_data = source.saved_chromosome_data, saved_traits = source.saved_traits,
                saved_actor_birth_traits = source.saved_actor_birth_traits, biome_variant = source.biome_variant,
                skin_id = source.skin_id, color_id = source.color_id, original_color_id = source.original_color_id,
                mutation = source.mutation, generation = source.generation, banner_background_id = source.banner_background_id,
                created_time = destination.mapStats.world_time
            };
            species.set(SpeciesKey, sourceId);
            destination.subspecies.Add(species);
            return id;
        }

        private static void TransferProgress(ActorData source, ActorData target, double clockOffset)
        {
            // 两个世界的时间各自推进，通过平移出生时刻保留真实年龄。
            target.created_time = source.created_time + clockOffset;
            target.age_overgrowth = source.age_overgrowth;
            target.health = source.health;
            target.mana = source.mana;
            target.stamina = source.stamina;
            target.nutrition = source.nutrition;
            target.happiness = source.happiness;
            target.level = source.level;
            target.experience = source.experience;
            target.kills = source.kills;
            target.renown = source.renown;
            target.births = source.births;
            target.food_consumed = source.food_consumed;
            var traits = target.saved_traits ?? new List<string>();
            traits.RemoveAll(t => !IsWorldRole(t));
            if (source.saved_traits != null) traits.AddRange(source.saved_traits.Where(t => !IsWorldRole(t)));
            target.saved_traits = traits;

            target.custom_data_int = Merge(source.custom_data_int, target.custom_data_int);
            target.custom_data_long = Merge(source.custom_data_long, target.custom_data_long);
            target.custom_data_float = Merge(source.custom_data_float, target.custom_data_float);
            target.custom_data_bool = Merge(source.custom_data_bool, target.custom_data_bool);
            target.custom_data_string = Merge(source.custom_data_string, target.custom_data_string);
            target.custom_data_flags?.RemoveWhere(IsPortable);
            if (source.custom_data_flags != null)
            {
                if (target.custom_data_flags == null) target.custom_data_flags = new HashSet<string>();
                target.custom_data_flags.UnionWith(source.custom_data_flags.Where(IsPortable));
            }
        }

        // 各图独立持有资源字典，返回时用当前数量替换出发记录，避免重复累加。
        private static ActorBag CopyInventory(ActorBag source)
        {
            if (source == null) return null;
            return new ActorBag
            {
                dict = source.dict == null ? null : new Dictionary<string, ResourceContainer>(source.dict),
                last_item_to_render = source.last_item_to_render
            };
        }

        private static bool IsWorldRole(string key)
        {
            return key.StartsWith("ds_sect_", StringComparison.Ordinal) || key.StartsWith("ds_org_", StringComparison.Ordinal)
                || key == "ds_master_id" || key == "ds_heritage_gen" || key == "ds_era_dominator_trait";
        }

        private static bool IsPortable(string key)
        {
            return (key.StartsWith("ds_", StringComparison.Ordinal) || key.StartsWith("gc_", StringComparison.Ordinal)
                || key == "divine_name" || key == "divine_name_west")
                && key != OriginKey && !IsWorldRole(key);
        }

        private static CustomDataContainer<T> Merge<T>(CustomDataContainer<T> source, CustomDataContainer<T> target)
        {
            if (target != null)
                foreach (string key in target.Keys.Where(IsPortable).ToList()) target.Remove(key);
            if (source == null) return target;
            foreach (string key in source.Keys)
            {
                if (!IsPortable(key)) continue;
                if (target == null) target = new CustomDataContainer<T>();
                target[key] = source[key];
            }
            return target;
        }
    }
}
