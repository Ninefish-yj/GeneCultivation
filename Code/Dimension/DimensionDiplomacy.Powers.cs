using System;

namespace Code.Dimension
{
    internal sealed partial class DimensionDiplomacy
    {
        internal static KingdomData CountryAt(SavedMap map, int x, int y)
        {
            if (x < 0 || y < 0) return null;
            int zx = x / Config.CITY_ZONE_SIZE, zy = y / Config.CITY_ZONE_SIZE;
            var city = map.cities.Find(c => c.died_time <= 0 && c.zones.Exists(z => z.x == zx && z.y == zy));
            if (city == null || city.kingdomID <= 0) return null;
            return map.kingdoms.Find(country => country.id == city.kingdomID && country.died_time <= 0);
        }

        internal static bool ApplyPower(SavedMap map, string power, int x, int y)
        {
            var k = CountryAt(map, x, y);
            if (k == null) return false;
            double now = map.mapStats.world_time;
            switch (power)
            {
                case "discord":
                    if (k.allianceID <= 0) return false;
                    LeaveAlliance(map, k, now);
                    return true;
                case "friendship":
                    var war = map.wars.Find(w => Active(w) && Includes(w, k.id));
                    if (war == null) return false;
                    if (war.war_type == "spite") End(map, war, WarWinner.Peace, now);
                    else
                        foreach (var member in Bloc(map, k))
                            if (Active(war) && Includes(war, member.id)) Withdraw(map, war, member, now);
                    return true;
                case "spite":
                    if (!DimensionLaws.Option(map, WorldLawLibrary.world_law_diplomacy).boolVal ||
                        !map.kingdoms.Exists(other => other != k && other.died_time <= 0) ||
                        map.wars.Exists(w => Active(w) && w.war_type == "spite" && w.main_attacker == k.id))
                        return false;
                    if (k.allianceID > 0) LeaveAlliance(map, k, now);
                    foreach (var old in map.wars)
                    {
                        if (!Active(old) || old.war_type == "spite" || !Includes(old, k.id)) continue;
                        if (old.main_attacker == k.id) End(map, old, WarWinner.Merged, now);
                        else if (old.main_defender == k.id) End(map, old, WarWinner.Attackers, now);
                        else Withdraw(map, old, k, now);
                    }
                    Start(map, k, null, now);
                    return true;
                default: throw new ArgumentOutOfRangeException(nameof(power));
            }
        }

        private static void Withdraw(SavedMap map, WarData war, KingdomData k, double now)
        {
            if (war.main_attacker == k.id || war.main_defender == k.id)
            {
                End(map, war, WarWinner.Peace, now);
                return;
            }
            bool attacker = war.list_attackers.Contains(k.id);
            var side = attacker ? war.list_attackers : war.list_defenders;
            var past = attacker ? war.past_attackers : war.past_defenders;
            side.Remove(k.id);
            if (!past.Contains(k.id)) past.Add(k.id);
            k.timestamp_last_war = now;
            foreach (long other in attacker ? war.list_defenders : war.list_attackers)
                Peace(map, k.id, other, now);
        }
    }
}
