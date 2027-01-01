using System;
using System.Collections.Generic;
using System.IO;

namespace Code.Dimension
{
    // 原版 CityManager 会通过 World.world 改活动图。外侧只操作本张 SavedMap 的关系和计数器。
    internal sealed partial class DimensionCivilization
    {
        private readonly SavedMap _map;
        private readonly DimensionLiveGrid _grid;
        private readonly DimensionTown _town;
        private readonly DimensionSpaceRegion _region;
        private readonly Predicate<int> _blocked;
        private readonly Action<BuildingData> _register;
        private readonly Dictionary<long, CityData> _cities = new Dictionary<long, CityData>();
        private readonly Dictionary<long, List<ActorData>> _residents = new Dictionary<long, List<ActorData>>();
        private readonly HashSet<int> _occupied = new HashSet<int>();
        private readonly Dictionary<(string, long), DimensionSceneSpawn.AnimalProfile> _profiles =
            new Dictionary<(string, long), DimensionSceneSpawn.AnimalProfile>();
        private readonly DimensionHouseholds _households = new DimensionHouseholds();
        private readonly DimensionWorkerRoutes _routes;
        private readonly DimensionGathering _gathering;
        private readonly Dictionary<long, FamilyData> _families = new Dictionary<long, FamilyData>();
        private readonly PlayerOptionData _expansion, _births, _populationLimit;

        internal DimensionCivilization(SavedMap map, DimensionLiveGrid grid, DimensionEcology ecology, DimensionSpaceRegion region,
            Predicate<int> blocked, Action<BuildingData> register)
        {
            _map = map;
            _grid = grid;
            _region = region;
            _blocked = blocked;
            _register = register;
            _town = new DimensionTown(grid, Config.CITY_ZONE_SIZE);
            _routes = new DimensionWorkerRoutes(grid, blocked);
            _gathering = new DimensionGathering(grid, _town, ecology, blocked);
            foreach (var family in map.families) _families.Add(family.id, family);
            foreach (var child in map.actors_data)
                if (child.cityID > 0 && child.id > 0 && !DimensionTraveler.IsTraveler(child) &&
                    !DimensionInvaderRules.IsTemporary(child)) _households.Observe(child);
            _expansion = DimensionLaws.Option(map, WorldLawLibrary.world_law_kingdom_expansion);
            _births = DimensionLaws.Option(map, WorldLawLibrary.world_law_civ_babies);
            _populationLimit = DimensionLaws.Option(map, WorldLawLibrary.world_law_civ_limit_population_100);
            foreach (var city in map.cities) Register(city);
        }

        private void Register(CityData city)
        {
            _cities.Add(city.id, city);
            _residents.Add(city.id, new List<ActorData>());
            foreach (var zone in city.zones) _town.Register(zone.x, zone.y, city.id);
        }

        internal void Month(double now, List<ActorData> visitors)
        {
            _occupied.Clear();
            _occupied.Add(_region.AnchorX + _region.AnchorY * _grid.Width);
            _occupied.Add(_region.GateX + _region.GateY * _grid.Width);
            foreach (var visitor in visitors) _occupied.Add(visitor.x + visitor.y * _grid.Width);
            foreach (var group in _residents.Values) group.Clear();
            foreach (var a in _map.actors_data)
            {
                if (a.health <= 0 || a.transportID > 0) continue;
                _occupied.Add(a.x + a.y * _grid.Width);
                if (a.id <= 0 || DimensionTraveler.IsTraveler(a) || DimensionInvaderRules.IsTemporary(a)) continue;
                if (a.cityID <= 0 && a.civ_kingdom_id <= 0 && a.homeBuildingID <= 0 &&
                    a.family <= 0 && a.army <= 0 && a.clan <= 0 && _grid.CanStand(a.x, a.y))
                    Settle(a, now);
                if (!_residents.TryGetValue(a.cityID, out var people)) continue;
                people.Add(a);
                if (a.profession == UnitProfession.Nothing && a.parent_id_1 > 0 &&
                    a.civ_kingdom_id == _cities[a.cityID].kingdomID && LocalProfile(a, out var profile) &&
                    (now - a.created_time) / 60 + a.age_overgrowth >= DimensionTown.AdultAge(profile.Lifespan))
                    a.profession = UnitProfession.Unit;
            }
            foreach (var city in _map.cities)
            {
                var residents = _residents[city.id];
                if (residents.Count > 0) House(city, residents, now);
            }
        }

        private bool LocalProfile(ActorData a, out DimensionSceneSpawn.AnimalProfile profile) =>
            LocalProfile(_map, _profiles, a, out profile);

        internal static bool LocalProfile(SavedMap map,
            Dictionary<(string, long), DimensionSceneSpawn.AnimalProfile> profiles, ActorData a,
            out DimensionSceneSpawn.AnimalProfile profile)
        {
            var key = (a.asset_id, a.subspecies);
            if (profiles.TryGetValue(key, out profile)) return true;
            var asset = AssetManager.actor_library.get(a.asset_id);
            if (!asset.civ || asset.id != a.asset_id) return false;
            SubspeciesData species = null;
            if (a.subspecies > 0)
            {
                species = map.subspecies.Find(s => s.id == a.subspecies);
                if (species == null || species.species_id != asset.id || species.saved_traits == null ||
                    species.saved_chromosome_data == null || species.saved_chromosome_data.Count == 0)
                    throw new InvalidDataException("维度居民与本地亚种不匹配 " + a.id);
                if (!species.saved_traits.Contains("prefrontal_cortex") || species.saved_traits.Contains("aquatic"))
                    return false;
            }
            profile = new DimensionSceneSpawn.AnimalProfile(asset, species);
            profiles.Add(key, profile);
            return true;
        }

        private void Settle(ActorData a, double now)
        {
            var asset = AssetManager.actor_library.get(a.asset_id);
            if (!asset.civ || asset.architecture_asset == null || string.IsNullOrEmpty(asset.kingdom_id_civilization) ||
                asset.architecture_asset.building_ids_for_construction?.ContainsKey("order_tent") != true ||
                !AssetManager.kingdoms.get(asset.kingdom_id_civilization).civ) return;
            if (!LocalProfile(a, out var profile)) return;
            if ((now - a.created_time) / 60 + a.age_overgrowth < DimensionTown.AdultAge(profile.Lifespan)) return;
            long owner = _town.Owner(a.x, a.y);
            CityData city;
            if (owner > 0)
            {
                city = _cities[owner];
                if (city.original_actor_asset != a.asset_id || city.kingdomID <= 0) return;
            }
            else
            {
                if (!_town.CanFound(a.x, a.y) || _blocked(a.x + a.y * _grid.Width)) return;
                city = Found(a, asset, now);
            }
            a.cityID = city.id;
            a.civ_kingdom_id = city.kingdomID;
            a.profession = UnitProfession.Unit;
        }

        private static string Name(ActorAsset asset, MetaType type, long id) =>
            NameGenerator.getName(asset.getNameTemplate(type), ActorSex.None, false, null, id + (int)type);

        private CityData Found(ActorData founder, ActorAsset asset, double now)
        {
            var stats = _map.mapStats;
            if (stats.id_kingdom <= 0 || stats.id_city <= 0 || _cities.ContainsKey(stats.id_city) ||
                _map.kingdoms.Exists(k => k.id == stats.id_kingdom))
                throw new InvalidDataException("维度王国或城市编号冲突");
            if (string.IsNullOrEmpty(founder.name)) founder.name = Name(asset, MetaType.Unit, founder.id);
            var kingdom = new KingdomData
            {
                id = stats.id_kingdom, created_time = now, original_actor_asset = asset.id,
                name = Name(asset, MetaType.Kingdom, stats.id_kingdom), capitalID = stats.id_city,
                kingID = founder.id, timestamp_king_rule = now
            };
            var city = new CityData
            {
                id = stats.id_city, created_time = now, original_actor_asset = asset.id,
                name = Name(asset, MetaType.City, stats.id_city), kingdomID = kingdom.id,
                founder_id = founder.id, founder_name = founder.name, timestamp_kingdom = now
            };
            foreach (var zone in _town.District(founder.x, founder.y))
                city.zones.Add(new ZoneData { x = zone.x, y = zone.y });
            stats.getNextId("kingdom");
            stats.getNextId("city");
            _map.kingdoms.Add(kingdom);
            _map.cities.Add(city);
            Register(city);
            stats.kingdomsCreated++;
            stats.citiesCreated++;
            return city;
        }
    }
}
