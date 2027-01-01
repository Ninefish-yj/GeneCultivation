using System;
using System.Collections.Generic;

namespace Code.Dimension
{
    // 从本图的亲子记录重建间隔，读档或子女另组家庭都不能重置它。
    internal sealed class DimensionHouseholds
    {
        private readonly Dictionary<long, double> _lastBirth = new Dictionary<long, double>();

        internal void Observe(ActorData child)
        {
            Record(child.parent_id_1);
            Record(child.parent_id_2);
            void Record(long id)
            {
                if (id > 0 && (!_lastBirth.TryGetValue(id, out double time) || time < child.created_time))
                    _lastBirth[id] = child.created_time;
            }
        }

        internal bool Ready(ActorData a, double now, int life, int offspring, int months, int cost)
        {
            if (a.nutrition < cost || a.saved_traits?.Contains("infertile") == true) return false;
            bool known = _lastBirth.TryGetValue(a.id, out double time);
            return DimensionAnimalRules.CanBreed(now, a.created_time, a.age_overgrowth, life, offspring,
                a.births, known ? time : double.NegativeInfinity, months, a.saved_traits?.Contains("immortal") == true,
                life > 30 ? 18 : DimensionTown.AdultAge(life));
        }

        internal static bool Compatible(ActorData a, ActorData b)
        {
            if (a.id == b.id || a.cityID != b.cityID || a.civ_kingdom_id != b.civ_kingdom_id ||
                a.asset_id != b.asset_id || a.subspecies != b.subspecies ||
                DimensionAnimalRules.Related(a.id, a.parent_id_1, a.parent_id_2, b.id, b.parent_id_1, b.parent_id_2))
                return false;
            if (a.lover > 0 || b.lover > 0)
                return a.lover == b.id && b.lover == a.id && a.family > 0 && a.family == b.family;
            return Single(a) && Single(b) && (a.family <= 0 || a.family != b.family) &&
                (a.ancestor_family <= 0 || a.ancestor_family != b.ancestor_family);
        }

        private static bool Single(ActorData a) => a.births == 0 &&
            (a.family <= 0 || a.parent_id_1 > 0 || a.parent_id_2 > 0);

        // 优先在父母住处留床。原版帐篷只有三床，后续子女可使用同城另一处住所。
        internal static long Bed(Dictionary<long, int> places, long first, long second)
        {
            if (places.TryGetValue(first, out int free) && free > 0) return first;
            if (places.TryGetValue(second, out free) && free > 0) return second;
            long bed = -1;
            foreach (var pair in places)
                if (pair.Value > 0 && (bed < 0 || pair.Key < bed)) bed = pair.Key;
            return bed;
        }

        internal void RecordBirth(ActorData mother, ActorData father, ActorData child, long family, long bed, int cost)
        {
            Bind(mother, father);
            Bind(father, mother);
            child.family = child.ancestor_family = family;
            child.cityID = mother.cityID;
            child.civ_kingdom_id = mother.civ_kingdom_id;
            child.homeBuildingID = bed;
            child.parent_id_1 = mother.id;
            child.parent_id_2 = father.id;
            child.generation = Math.Max(mother.generation, father.generation) + 1;
            Observe(child);

            void Bind(ActorData parent, ActorData partner)
            {
                if (parent.family > 0 && parent.family != family && parent.ancestor_family <= 0)
                    parent.ancestor_family = parent.family;
                parent.family = family;
                parent.lover = partner.id;
                parent.births++;
                parent.nutrition -= cost;
            }
        }
    }
}
