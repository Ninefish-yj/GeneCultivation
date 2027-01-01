using System;
using System.Collections.Generic;
using System.IO;

namespace Code.Dimension
{
    internal sealed partial class DimensionCivilization
    {
        private readonly Dictionary<long, int> _places = new Dictionary<long, int>();
        private readonly List<BuildingData> _houses = new List<BuildingData>();

        private void House(CityData city, List<ActorData> residents, double now)
        {
            _places.Clear();
            _houses.Clear();
            foreach (var b in _map.buildings)
            {
                if (b.cityID != city.id || b.state != BuildingState.Normal) continue;
                if (b.hasFlag("under_construction")) continue;
                int capacity = AssetManager.buildings.get(b.asset_id).housing_slots;
                if (capacity <= 0) continue;
                _places.Add(b.id, capacity);
                _houses.Add(b);
            }
            foreach (var resident in residents)
                if (_places.ContainsKey(resident.homeBuildingID)) _places[resident.homeBuildingID]--;

            int index = 0;
            ActorData worker = null;
            bool needsHome = false;
            foreach (var resident in residents)
            {
                if (resident.civ_kingdom_id != city.kingdomID || !LocalProfile(resident, out var profile)) continue;
                if (profile.EatsFruit && resident.nutrition < profile.Cost &&
                    _gathering.Gather(resident, Config.CITY_ZONE_SIZE, ResourceLibrary.berries.restore_nutrition,
                        profile.MaxNutrition, _occupied)) city.total_food_consumed++;
                if (resident.profession == UnitProfession.Unit &&
                    _town.Owner(resident.x, resident.y) == city.id && _grid.CanStand(resident.x, resident.y))
                    worker = resident;
                if (_places.ContainsKey(resident.homeBuildingID)) continue;
                resident.homeBuildingID = -1;
                while (index < _houses.Count && _places[_houses[index].id] <= 0) index++;
                if (index == _houses.Count)
                {
                    needsHome = true;
                    continue;
                }
                resident.homeBuildingID = _houses[index].id;
                _places[resident.homeBuildingID]--;
            }
            if (_births.boolVal && !needsHome && _houses.Count > 0 && (!_populationLimit.boolVal || residents.Count < 100))
                needsHome = GrowFamily(city, residents, now) == FamilyGrowth.NeedsHousing;
            if (needsHome && worker != null && !_routes.HasReachableSite(_map.buildings, residents, city.id))
                Build(city, worker, now);
        }

        private void Build(CityData city, ActorData worker, double now)
        {
            var style = AssetManager.actor_library.get(city.original_actor_asset).architecture_asset;
            if (style?.building_ids_for_construction?.ContainsKey("order_tent") != true) return;
            var asset = style.getBuilding("order_tent");
            if (asset == null || asset.id != style.getBuildingID("order_tent") || asset.housing_slots <= 0)
                throw new InvalidDataException("维度住宅配置无效 " + city.original_actor_asset);
            var area = asset.fundament;
            int? site = _town.Site(worker.x, worker.y, city.id, area.left, area.right, area.bottom, area.top,
                _blocked, _occupied.Contains);
            if (!site.HasValue)
            {
                if (_expansion.boolVal) Expand(city);
                return;
            }
            var stats = _map.mapStats;
            if (stats.id_building <= 0 || _map.buildings.Exists(b => b.id == stats.id_building))
                throw new InvalidDataException("维度建筑编号冲突");
            var house = new BuildingData
            {
                id = stats.getNextId("building"), cityID = city.id, asset_id = asset.id,
                mainX = site.Value % _grid.Width, mainY = site.Value / _grid.Width,
                health = (int)asset.base_stats["health"], created_time = now
            };
            if (asset.has_sprite_construction) house.addFlag("under_construction");
            _register(house);
            _map.buildings.Add(house);
            stats.housesBuilt++;
        }

        // 一次只认领一个与本城陆地相连的空闲分区。
        private void Expand(CityData city)
        {
            int size = Config.CITY_ZONE_SIZE;
            for (int i = 0; i < city.zones.Count; i++)
            {
                var zone = city.zones[i];
                for (int n = 0; n < size; n++)
                {
                    int x = zone.x * size, y = zone.y * size;
                    if (Claim(x, y + n, -1, 0) || Claim(x + size - 1, y + n, 1, 0) ||
                        Claim(x + n, y, 0, -1) || Claim(x + n, y + size - 1, 0, 1)) return;
                }
            }
            bool Claim(int x, int y, int dx, int dy)
            {
                int tx = x + dx, ty = y + dy;
                if (!_grid.CanStand(x, y) || !_grid.CanStand(tx, ty) || _town.Owner(tx, ty) > 0 ||
                    _blocked(x + y * _grid.Width) || _blocked(tx + ty * _grid.Width)) return false;
                _town.Register(tx / size, ty / size, city.id);
                city.zones.Add(new ZoneData { x = tx / size, y = ty / size });
                return true;
            }
        }
    }
}
