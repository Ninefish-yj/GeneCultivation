using System;
using System.Collections.Generic;
using System.IO;

namespace Code.Dimension
{
    internal sealed partial class DimensionCivilization
    {
        // 只有本图未登记原版亚种、同住且没有现存家庭关系的居民可建立新家庭。
        private void GrowFamily(CityData city, List<ActorData> residents, double now)
        {
            foreach (var mother in residents)
            {
                if (mother.sex != ActorSex.Female || !Eligible(mother)) continue;
                var asset = AssetManager.actor_library.get(mother.asset_id);
                var profile = Profile(asset);
                if (!DimensionAnimalRules.PairedBirth(asset.default_subspecies_traits) || !Adult(mother)) continue;
                foreach (var father in residents)
                {
                    if (father.sex != ActorSex.Male || father.homeBuildingID != mother.homeBuildingID ||
                        father.asset_id != mother.asset_id || !Eligible(father) || !Adult(father) ||
                        DimensionAnimalRules.Related(mother.id, mother.parent_id_1, mother.parent_id_2,
                            father.id, father.parent_id_1, father.parent_id_2)) continue;
                    foreach (int cell in DimensionAnimalRules.Neighbors(mother.x, mother.y, _grid.Width, _grid.Height))
                    {
                        int x = cell % _grid.Width, y = cell / _grid.Width;
                        if (_town.Owner(x, y) != city.id || _blocked(cell) || _occupied.Contains(cell) ||
                            !_grid.CanStand(x, y)) continue;
                        StartFamily(city, mother, father, profile, x, y, now);
                        _occupied.Add(cell);
                        return;
                    }
                }

                bool Adult(ActorData a) => a.nutrition >= profile.Cost && profile.Offspring > 0 &&
                    (now - a.created_time) / 60 + a.age_overgrowth >=
                        (profile.Lifespan > 30 ? 18 : DimensionTown.AdultAge(profile.Lifespan));
            }

            bool Eligible(ActorData a) => a.subspecies <= 0 && a.family <= 0 && a.lover <= 0 && a.births == 0 &&
                a.homeBuildingID > 0 && _places.TryGetValue(a.homeBuildingID, out int free) && free > 0 &&
                a.civ_kingdom_id == city.kingdomID && a.saved_traits?.Contains("infertile") != true;
        }

        private void StartFamily(CityData city, ActorData mother, ActorData father,
            DimensionSceneSpawn.AnimalProfile profile, int x, int y, double now)
        {
            var stats = _map.mapStats;
            if (stats.id_family <= 0 || _map.families.Exists(f => f.id == stats.id_family))
                throw new InvalidDataException("维度家庭编号冲突");
            var kingdom = _map.kingdoms.Find(k => k.id == city.kingdomID);
            if (kingdom == null) throw new InvalidDataException("维度城市缺少所属王国 " + city.id);
            var asset = profile.Asset;
            if (string.IsNullOrEmpty(mother.name)) mother.name = Name(asset, MetaType.Unit, mother.id);
            if (string.IsNullOrEmpty(father.name)) father.name = Name(asset, MetaType.Unit, father.id);
            var family = new FamilyData
            {
                id = stats.id_family, name = Name(asset, MetaType.Family, stats.id_family),
                created_time = now, species_id = asset.id, alpha_id = mother.id,
                main_founder_id_1 = mother.id, main_founder_id_2 = father.id,
                founder_actor_name_1 = mother.name, founder_actor_name_2 = father.name,
                founder_city_id = city.id, founder_city_name = city.name,
                founder_kingdom_id = kingdom.id, founder_kingdom_name = kingdom.name
            };
            var child = DimensionSceneSpawn.AddAnimal(_map, profile, x, y, now, true, false);
            stats.getNextId("family");
            _map.families.Add(family);
            child.family = mother.family = father.family = family.id;
            mother.lover = father.id;
            father.lover = mother.id;
            child.cityID = city.id;
            child.civ_kingdom_id = kingdom.id;
            child.homeBuildingID = mother.homeBuildingID;
            child.parent_id_1 = mother.id;
            child.parent_id_2 = father.id;
            child.generation = Math.Max(mother.generation, father.generation) + 1;
            mother.births++;
            father.births++;
            mother.nutrition -= profile.Cost;
            father.nutrition -= profile.Cost;
            city.total_births++;
            kingdom.total_births++;
            family.total_births++;
            stats.creaturesBorn++;
            stats.familiesCreated++;
        }
    }
}
