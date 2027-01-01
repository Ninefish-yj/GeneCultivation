using System;
using System.Collections.Generic;
using System.IO;

namespace Code.Dimension
{
    internal sealed partial class DimensionCivilization
    {
        private enum FamilyGrowth { Waiting, NeedsHousing, Born }
        private readonly List<ActorData> _mothers = new List<ActorData>();
        private readonly List<ActorData> _singleMen = new List<ActorData>();
        private readonly Dictionary<long, ActorData> _partners = new Dictionary<long, ActorData>();

        // 先筛选本月有生育资格的居民。已婚者只查找原配偶，每城每月最多出生一人。
        private FamilyGrowth GrowFamily(CityData city, List<ActorData> residents, double now)
        {
            _mothers.Clear();
            _singleMen.Clear();
            _partners.Clear();
            foreach (var a in residents)
            {
                if (a.civ_kingdom_id != city.kingdomID || !_places.ContainsKey(a.homeBuildingID) ||
                    _town.Owner(a.x, a.y) != city.id || !_grid.CanStand(a.x, a.y) ||
                    !LocalProfile(a, out var profile) || profile.Health < 1 ||
                    !DimensionAnimalRules.PairedBirth(profile.Species?.saved_traits ?? profile.Asset.default_subspecies_traits) ||
                    !_households.Ready(a, now, profile.Lifespan, profile.Offspring, profile.Asset.months_breeding_timeout, profile.Cost))
                    continue;
                if (a.sex == ActorSex.Female) _mothers.Add(a);
                if (a.sex != ActorSex.Male) continue;
                if (a.lover > 0) _partners.Add(a.id, a);
                else _singleMen.Add(a);
            }

            foreach (var mother in _mothers)
            {
                ActorData father;
                if (mother.lover > 0)
                {
                    if (!_partners.TryGetValue(mother.lover, out father) ||
                        !DimensionHouseholds.Compatible(mother, father)) continue;
                }
                else
                {
                    father = _singleMen.Find(m => DimensionHouseholds.Compatible(mother, m));
                    if (father == null) continue;
                }

                long bed = DimensionHouseholds.Bed(_places, mother.homeBuildingID, father.homeBuildingID);
                if (bed <= 0) return FamilyGrowth.NeedsHousing;
                foreach (int cell in DimensionAnimalRules.Neighbors(mother.x, mother.y, _grid.Width, _grid.Height))
                {
                    int x = cell % _grid.Width, y = cell / _grid.Width;
                    if (_town.Owner(x, y) != city.id || _blocked(cell) || _occupied.Contains(cell) ||
                        !_grid.CanStand(x, y)) continue;
                    Birth(city, mother, father, bed, x, y, now);
                    _occupied.Add(cell);
                    _places[bed]--;
                    return FamilyGrowth.Born;
                }
            }
            return FamilyGrowth.Waiting;
        }

        private void Birth(CityData city, ActorData mother, ActorData father, long bed, int x, int y, double now)
        {
            var kingdom = _map.kingdoms.Find(k => k.id == city.kingdomID);
            if (kingdom == null) throw new InvalidDataException("维度城市缺少所属王国 " + city.id);
            var profile = _profiles[(mother.asset_id, mother.subspecies)];
            var stats = _map.mapStats;
            FamilyData family;
            bool newFamily = mother.lover <= 0;
            if (newFamily)
            {
                if (stats.id_family <= 0 || _families.ContainsKey(stats.id_family))
                    throw new InvalidDataException("维度家庭编号冲突");
                var asset = profile.Asset;
                if (string.IsNullOrEmpty(mother.name)) mother.name = Name(asset, MetaType.Unit, mother.id);
                if (string.IsNullOrEmpty(father.name)) father.name = Name(asset, MetaType.Unit, father.id);
                family = new FamilyData
                {
                    id = stats.id_family, name = Name(asset, MetaType.Family, stats.id_family),
                    created_time = now, species_id = asset.id, alpha_id = mother.id,
                    subspecies_id = profile.Species?.id ?? -1L, subspecies_name = profile.Species?.name ?? string.Empty,
                    main_founder_id_1 = mother.id, main_founder_id_2 = father.id,
                    founder_actor_name_1 = mother.name, founder_actor_name_2 = father.name,
                    original_family_1 = mother.family, original_family_2 = father.family,
                    founder_city_id = city.id, founder_city_name = city.name,
                    founder_kingdom_id = kingdom.id, founder_kingdom_name = kingdom.name
                };
            }
            else if (!_families.TryGetValue(mother.family, out family))
                throw new InvalidDataException("维度配偶缺少对应的家庭记录 " + mother.family);

            var child = DimensionSceneSpawn.AddAnimal(_map, profile, x, y, now, true, false);
            if (newFamily)
            {
                stats.getNextId("family");
                _map.families.Add(family);
                _families.Add(family.id, family);
                stats.familiesCreated++;
            }
            _households.RecordBirth(mother, father, child, family.id, bed, profile.Cost);
            city.total_births++;
            kingdom.total_births++;
            family.total_births++;
            stats.creaturesBorn++;
        }
    }
}
