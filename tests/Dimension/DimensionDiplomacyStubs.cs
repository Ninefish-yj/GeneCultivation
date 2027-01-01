#if UNIT_TESTS
using System.Collections.Generic;

namespace Code.Dimension
{
    internal static class SimGlobals
    {
        internal static readonly Settings m = new();
        internal sealed class Settings
        {
            public int diplomacy_years_war_min_warriors = 10, minimum_kingdom_age_for_attack = 5,
                diplomacy_years_war_timeout = 5, minimum_years_between_wars = 5,
                minimum_age_before_war_stop = 10, alliance_timeout = 3;
        }
    }

    internal sealed partial class SavedMap
    {
        public readonly List<DiplomacyRelationData> relations = new();
        public readonly List<AllianceData> alliances = new();
    }
    internal sealed partial class CityData
    {
        public int total_leaders;
        public long last_leader_id = -1;
    }
    internal sealed partial class KingdomData
    {
        public int total_kings;
        public long allianceID = -1, id_culture = -1, id_language = -1, id_religion = -1;
        public double timestamp_last_war = -1, timestamp_alliance = -1;
    }
    internal sealed partial class WarData
    {
        public bool favorite = false;
        public long main_attacker, main_defender, started_by_actor_id, started_by_kingdom_id;
        public string started_by_actor_name, started_by_kingdom_name, war_type = "normal";
        public List<long> past_attackers = new(), past_defenders = new(), died_attackers = new(), died_defenders = new();
    }
    internal enum AllianceType { Normal, Forced }
    internal sealed class AllianceData : MetaObjectData
    {
        public List<long> kingdoms;
        public double timestamp_member_joined;
        public long founder_actor_id, founder_kingdom_id;
        public string founder_actor_name, founder_kingdom_name, motto;
        public AllianceType alliance_type = AllianceType.Normal;
    }
    internal sealed class DiplomacyRelationData : ObjectData
    {
        public long kingdom1_id, kingdom2_id;
        public string rel_id;
        public double timestamp_last_war_ended;
    }
}
#endif
