using System;

namespace Code.Dimension
{
    internal sealed partial class DimensionDiplomacy
    {
        // 两张地图允许有相同的王国编号。只认可当前地图中的同一个对象。
        internal sealed class Selection
        {
            private KingdomData _first;
            private string _power;
            internal void Clear() => _first = null;

            internal (string key, string first, string second, bool changed) Click(SavedMap map, string power, int x, int y)
            {
                bool unity = power == "unity";
                if (!unity && power != "whisper_of_war") throw new ArgumentOutOfRangeException(nameof(power));
                if (_first != null && (_power != power || _first.died_time > 0 || !map.kingdoms.Contains(_first))) Clear();
                var b = CountryAt(map, x, y);
                if (b == null) return (unity ? "unity_selected" : "whisper_selected", "", "", false);
                if (_first == null)
                {
                    _power = power;
                    _first = b;
                    return (unity ? "unity_selected_first" : "whisper_selected_first", b.name, "", false);
                }
                var a = _first;
                Clear();
                if (a == b || (unity && Allied(a, b)))
                    return (unity ? "unity_cancelled" : "whisper_cancelled", a.name, b.name, false);
                if (Opposed(map, a.id, b.id))
                {
                    _first = a;
                    return (unity ? "unity_in_war" : "whisper_already_in_war", a.name, b.name, false);
                }
                if (!unity && !DimensionLaws.Option(map, WorldLawLibrary.world_law_diplomacy).boolVal)
                    return ("whisper_cancelled", a.name, b.name, false);
                double now = map.mapStats.world_time;
                if (unity)
                {
                    // 禁止把两个正在相互作战的阵营合成一个同盟。
                    foreach (var member in Bloc(map, b.allianceID > 0 ? b : a))
                        if (Opposed(map, member.id, b.allianceID > 0 ? a.id : b.id))
                            return ("unity_in_war", a.name, b.name, false);
                    bool create = a.allianceID <= 0 && b.allianceID <= 0;
                    ForceAlliance(map, a, b, now);
                    return (create ? "unity_new_alliance" : "unity_joined_alliance", a.name, b.name, true);
                }
                if (Allied(a, b)) LeaveAlliance(map, a, now);
                foreach (var w in map.wars)
                    if (Active(w) && Includes(w, a.id) && Includes(w, b.id) && w.war_type != "spite")
                        Withdraw(map, w, b, now);
                var current = map.wars.Find(w => Active(w) && Includes(w, b.id) && w.war_type != "spite");
                if (current != null && !Includes(current, a.id))
                {
                    var side = current.list_attackers.Contains(b.id) ? current.list_defenders : current.list_attackers;
                    side.Add(a.id);
                    a.timestamp_last_war = now;
                    return ("whisper_joined_war", a.name, b.name, true);
                }
                Start(map, a, b, now, "whisper_of_war");
                return ("whisper_new_war", a.name, b.name, true);
            }

            private static bool Opposed(SavedMap map, long a, long b) =>
                map.wars.Exists(w => Active(w) && ((w.list_attackers.Contains(a) && w.list_defenders.Contains(b)) ||
                    (w.list_attackers.Contains(b) && w.list_defenders.Contains(a))));

            private static void ForceAlliance(SavedMap map, KingdomData a, KingdomData b, double now)
            {
                if (a.allianceID > 0 && b.allianceID > 0) LeaveAlliance(map, a, now);
                AllianceData alliance;
                if (a.allianceID <= 0 && b.allianceID <= 0)
                    alliance = CreateAlliance(map, a, b, now);
                else
                {
                    long id = a.allianceID > 0 ? a.allianceID : b.allianceID;
                    alliance = map.alliances.Find(t => t.id == id);
                    Join(alliance, a.allianceID > 0 ? b : a, now);
                }
                alliance.alliance_type = AllianceType.Forced;
            }
        }
    }
}
