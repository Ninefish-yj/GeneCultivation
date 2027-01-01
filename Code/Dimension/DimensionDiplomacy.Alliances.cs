using System.Collections.Generic;

namespace Code.Dimension
{
    internal sealed partial class DimensionDiplomacy
    {
        private static bool Allied(KingdomData a, KingdomData b) =>
            a.allianceID > 0 && a.allianceID == b.allianceID;

        private static IEnumerable<KingdomData> Bloc(SavedMap map, KingdomData country)
        {
            yield return country;
            if (country.allianceID <= 0) yield break;
            foreach (var k in map.kingdoms)
                if (k != country && k.died_time <= 0 && Allied(country, k)) yield return k;
        }

        // 同文化或共同面对更强的第三方。未登记的文化编号不能视为相同。
        private bool Friendly(KingdomData a, KingdomData b)
        {
            if ((a.id_culture > 0 && a.id_culture == b.id_culture) ||
                (a.id_language > 0 && a.id_language == b.id_language &&
                 a.id_religion > 0 && a.id_religion == b.id_religion)) return true;
            int combined = _forces[a.id].Soldiers + _forces[b.id].Soldiers;
            foreach (var rival in _map.kingdoms)
            {
                if (rival == a || rival == b || Allied(rival, a) || Allied(rival, b) ||
                    !_forces.TryGetValue(rival.id, out var f) || f.Soldiers <= combined ||
                    f.Soldiers <= SimGlobals.m.diplomacy_years_war_min_warriors) continue;
                if (_routes.Connected(f.Guard, _forces[a.id].Guard)) return true;
            }
            return false;
        }

        private bool Available(KingdomData k, double now) =>
            _forces.TryGetValue(k.id, out var f) && f.Capital && f.Guard != null &&
            now - k.created_time >= Year * SimGlobals.m.alliance_timeout &&
            (k.timestamp_alliance < 0 || now - k.timestamp_alliance >= Year * SimGlobals.m.alliance_timeout) &&
            !Busy(k);

        private void ReviewAlliances(double now)
        {
            foreach (var a in _map.kingdoms)
            {
                if (!Available(a, now)) continue;
                if (a.allianceID > 0)
                {
                    var treaty = _map.alliances.Find(t => t.id == a.allianceID);
                    if (treaty.alliance_type == AllianceType.Forced ||
                        now - treaty.timestamp_member_joined < Year * SimGlobals.m.alliance_timeout) continue;
                    bool partner = false;
                    foreach (var b in Bloc(_map, a))
                        if (a != b && _forces[b.id].Guard != null && Friendly(a, b)) { partner = true; break; }
                    if (!partner) LeaveAlliance(_map, a, now);
                    continue;
                }
                foreach (var b in _map.kingdoms)
                {
                    if (b == a || !Available(b, now) || !Friendly(a, b) || Truce(a, b, now) ||
                        !_routes.Connected(_forces[a.id].Guard, _forces[b.id].Guard)) continue;
                    if (b.allianceID <= 0)
                    {
                        CreateAlliance(_map, a, b, now);
                    }
                    else
                    {
                        var treaty = _map.alliances.Find(t => t.id == b.allianceID);
                        if (treaty.alliance_type == AllianceType.Forced ||
                            _map.wars.Exists(w => Active(w) && treaty.kingdoms.Exists(id => Includes(w, id)))) continue;
                        Join(treaty, a, now);
                    }
                    break;
                }
            }
        }

        private static AllianceData CreateAlliance(SavedMap map, KingdomData a, KingdomData b, double now)
        {
            var treaty = new AllianceData
            {
                id = map.mapStats.getNextId("alliance"), created_time = now,
                name = a.name + " · " + b.name, motto = string.Empty,
                founder_kingdom_id = a.id, founder_kingdom_name = a.name, founder_actor_id = a.kingID,
                founder_actor_name = map.actors_data.Find(person => person.id == a.kingID)?.name ?? string.Empty,
                kingdoms = new List<long>()
            };
            map.alliances.Add(treaty);
            map.mapStats.alliancesMade++;
            Join(treaty, a, now);
            Join(treaty, b, now);
            return treaty;
        }

        private static void Join(AllianceData alliance, KingdomData k, double now)
        {
            alliance.kingdoms.Add(k.id);
            alliance.timestamp_member_joined = now;
            k.allianceID = alliance.id;
            k.timestamp_alliance = now;
        }

        private static void LeaveAlliance(SavedMap map, KingdomData k, double now)
        {
            var alliance = map.alliances.Find(t => t.id == k.allianceID);
            alliance.kingdoms.Remove(k.id);
            k.allianceID = -1;
            k.timestamp_alliance = now;
            if (alliance.kingdoms.Count > 0) return;
            map.alliances.Remove(alliance);
            map.mapStats.alliancesDissolved++;
        }
    }
}
