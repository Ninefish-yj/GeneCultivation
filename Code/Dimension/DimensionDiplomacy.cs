using System;
using System.Collections.Generic;

namespace Code.Dimension
{
    // 每月先结算已有战争。征兵与新外交决策只在本地整年进行，读档不会重新掷骰。
    internal sealed partial class DimensionDiplomacy
    {
        private const double Year = 60;
        private readonly SavedMap _map;
        private readonly DimensionDiplomacyRoutes _routes;
        private readonly Dictionary<long, Force> _forces = new Dictionary<long, Force>();

        private sealed class Force
        {
            public int Soldiers, Population, Capacity, Cities;
            public ActorData Guard;
            public bool Capital;
        }

        internal DimensionDiplomacy(SavedMap map, DimensionLiveGrid grid, Predicate<int> blocked)
        {
            _map = map;
            _routes = new DimensionDiplomacyRoutes(grid, blocked);
        }

        internal void Month(double now)
        {
            bool annual = now % Year == 0;
            bool allowed = DimensionLaws.Option(_map, WorldLawLibrary.world_law_diplomacy).boolVal;
            if (!allowed) StopWars(_map, now);
            if (allowed && _map.wars.Exists(Active))
            {
                Census(false);
                Resolve(now);
            }
            if (!annual) return;
            TrimHistory();
            Recruit(now);
            if (!allowed || _map.kingdoms.Count < 2) return;
            Census(true);
            _routes.Reset();
            ReviewAlliances(now);
            foreach (var country in _map.kingdoms)
            {
                if (!_forces.TryGetValue(country.id, out var force) || !force.Capital ||
                    force.Soldiers <= SimGlobals.m.diplomacy_years_war_min_warriors ||
                    (force.Cities < 4 && force.Population < force.Capacity * 0.6) ||
                    !Ready(country, now)) continue;
                KingdomData target = null;
                double closest = double.MaxValue;
                foreach (var other in _map.kingdoms)
                {
                    if (other == country || Allied(country, other) || !Ready(other, now) ||
                        !_forces.TryGetValue(other.id, out var rival) || !rival.Capital || rival.Guard == null ||
                        Friendly(country, other) || Strength(country) < Strength(other) ||
                        Truce(country, other, now)) continue;
                    double dx = force.Guard.x - rival.Guard.x, dy = force.Guard.y - rival.Guard.y;
                    double distance = dx * dx + dy * dy;
                    if (distance >= closest || !_routes.Connected(force.Guard, rival.Guard)) continue;
                    closest = distance;
                    target = other;
                }
                if (target != null) Start(_map, country, target, now);
            }
        }

        private void Census(bool annual)
        {
            _forces.Clear();
            foreach (var k in _map.kingdoms)
                if (k.died_time <= 0) _forces.Add(k.id, new Force());
            foreach (var actor in _map.actors_data)
            {
                if (actor.health <= 0 || !_forces.TryGetValue(actor.civ_kingdom_id, out var f) ||
                    actor.id <= 0 || DimensionInvaderRules.IsTemporary(actor) || DimensionTraveler.IsTraveler(actor)) continue;
                f.Population++;
                if (!DimensionCasualties.CanFight(actor)) continue;
                f.Soldiers++;
                if (f.Guard == null) f.Guard = actor;
            }
            if (!annual) return;
            var cities = new Dictionary<long, Force>();
            foreach (var c in _map.cities)
                if (c.died_time <= 0 && _forces.TryGetValue(c.kingdomID, out var f))
                {
                    f.Cities++;
                    cities.Add(c.id, f);
                }
            foreach (var k in _map.kingdoms)
                if (_forces.TryGetValue(k.id, out var f))
                    f.Capital = cities.TryGetValue(k.capitalID, out var capital) && capital == f;
            foreach (var b in _map.buildings)
                if (b.state == BuildingState.Normal && cities.TryGetValue(b.cityID, out var f) && !b.hasFlag("under_construction"))
                    f.Capacity += AssetManager.buildings.get(b.asset_id).housing_slots;
        }

        private bool Ready(KingdomData k, double now)
        {
            if (now - k.created_time < Year * SimGlobals.m.minimum_kingdom_age_for_attack) return false;
            foreach (var member in Bloc(_map, k))
                if (Busy(member) || (member.timestamp_last_war >= 0 &&
                    now - member.timestamp_last_war <= Year * SimGlobals.m.diplomacy_years_war_timeout)) return false;
            return true;
        }

        private bool Busy(KingdomData k) => _map.wars.Exists(w => Active(w) && Includes(w, k.id));

        private int Strength(KingdomData k)
        {
            int soldiers = 0;
            foreach (var member in Bloc(_map, k))
                if (_forces.TryGetValue(member.id, out var force)) soldiers += force.Soldiers;
            return soldiers;
        }

        private bool Truce(KingdomData a, KingdomData b, double now)
        {
            foreach (var first in Bloc(_map, a))
                foreach (var second in Bloc(_map, b))
                {
                    var relation = Relation(_map, first.id, second.id);
                    if (relation != null && now - relation.timestamp_last_war_ended <
                        Year * SimGlobals.m.minimum_years_between_wars) return true;
                }
            return false;
        }
    }
}
