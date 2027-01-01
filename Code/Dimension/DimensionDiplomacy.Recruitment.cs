using System;
using System.Collections.Generic;
using System.IO;

namespace Code.Dimension
{
    internal sealed partial class DimensionDiplomacy
    {
        private sealed class Muster
        {
            internal CityData City;
            internal KingdomData Kingdom;
            internal ArmyData Army;
            internal ActorData Founder;
            internal int Adults, Soldiers;
            internal readonly List<ActorData> Available = new List<ActorData>();
        }

        private readonly Dictionary<(string, long), DimensionSceneSpawn.AnimalProfile> _recruitProfiles =
            new Dictionary<(string, long), DimensionSceneSpawn.AnimalProfile>();

        private void Recruit(double now)
        {
            if (_map.cities.Count == 0) return;
            bool enlist = DimensionLaws.Option(_map, WorldLawLibrary.world_law_civ_army).boolVal;
            var kingdoms = new Dictionary<long, KingdomData>();
            var cities = new Dictionary<long, Muster>();
            var assigned = new HashSet<long>();
            foreach (var k in _map.kingdoms)
            {
                if (k.died_time > 0) continue;
                kingdoms.Add(k.id, k);
                assigned.Add(k.kingID);
            }
            foreach (var city in _map.cities)
            {
                if (city.died_time > 0 || !kingdoms.TryGetValue(city.kingdomID, out var kingdom)) continue;
                cities.Add(city.id, new Muster { City = city, Kingdom = kingdom });
                assigned.Add(city.leaderID);
            }
            foreach (var army in _map.armies)
            {
                if (army.died_time > 0) continue;
                assigned.Add(army.id_captain);
                if (cities.TryGetValue(army.id_city, out var city) && city.Kingdom.id == army.id_kingdom)
                    city.Army = army;
            }
            foreach (var clan in _map.clans) assigned.Add(clan.chief_id);
            foreach (var a in _map.actors_data)
            {
                if (a.id <= 0 || a.health <= 0 || a.transportID > 0 ||
                    !cities.TryGetValue(a.cityID, out var city) || a.civ_kingdom_id != city.Kingdom.id ||
                    DimensionTraveler.IsTraveler(a) || DimensionInvaderRules.IsTemporary(a) ||
                    a.profession == UnitProfession.Nothing) continue;
                if (!DimensionCivilization.LocalProfile(_map, _recruitProfiles, a, out var profile) ||
                    (now - a.created_time) / Year + a.age_overgrowth < DimensionTown.AdultAge(profile.Lifespan)) continue;
                city.Adults++;
                if (a.profession == UnitProfession.Warrior)
                {
                    city.Soldiers++;
                    if (enlist && city.Army != null && a.army == city.Army.id && city.Army.id_captain <= 0)
                        city.Army.id_captain = a.id;
                }
                if (a.profession != UnitProfession.Unit || a.army > 0 || a.plot > 0) continue;
                if (a.id == city.Kingdom.kingID) city.Founder = a;
                else if (!assigned.Contains(a.id)) city.Available.Add(a);
            }

            foreach (var city in cities.Values)
            {
                // 创城时国王也要参与施工，等有其他工人再专职。王位仅由首都居民递补。
                var kingdom = city.Kingdom;
                var town = city.City;
                int next = 0;
                if (city.Founder != null && city.Available.Count >= 2)
                    city.Founder.profession = UnitProfession.King;
                if (town.id == kingdom.capitalID && kingdom.kingID <= 0 && city.Available.Count > 2)
                {
                    var king = city.Available[next++];
                    king.profession = UnitProfession.King;
                    kingdom.kingID = king.id;
                    kingdom.total_kings++;
                    kingdom.timestamp_king_rule = now;
                }
                if (town.leaderID <= 0 && city.Available.Count - next > 2)
                {
                    var leader = city.Available[next++];
                    leader.profession = UnitProfession.Leader;
                    town.leaderID = town.last_leader_id = leader.id;
                    town.total_leaders++;
                }
                if (!enlist) continue;
                int vacancies = Math.Min(city.Adults / 4 - city.Soldiers, city.Available.Count - next - 2);
                if (vacancies <= 0) continue;
                if (city.Army == null) city.Army = RaiseArmy(town, now);
                for (int i = 0; i < vacancies; i++)
                {
                    var soldier = city.Available[next++];
                    soldier.profession = UnitProfession.Warrior;
                    soldier.army = city.Army.id;
                    if (city.Army.id_captain <= 0) city.Army.id_captain = soldier.id;
                }
            }
        }

        private ArmyData RaiseArmy(CityData city, double now)
        {
            var stats = _map.mapStats;
            if (stats.id_army <= 0 || _map.armies.Exists(a => a.id == stats.id_army))
                throw new InvalidDataException("维度军队编号冲突 " + stats.id_army);
            // 原版 Army.loadData 会为空名按所属王国生成本地化名称。
            var army = new ArmyData
            {
                id = stats.getNextId("army"), id_city = city.id, id_kingdom = city.kingdomID, created_time = now
            };
            _map.armies.Add(army);
            return army;
        }
    }
}
