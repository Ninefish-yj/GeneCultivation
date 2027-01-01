using System;
using System.Collections.Generic;

namespace Code.Dimension
{
    // 居民行动与城市规划分开结算。新工地建成前只能施工，不能入住。
    internal sealed class DimensionSettlement
    {
        private readonly SavedMap _map;
        private readonly DimensionLiveGrid _grid;
        private readonly Predicate<int> _blocked;
        private readonly Dictionary<long, BuildingData> _homes = new Dictionary<long, BuildingData>();
        private readonly Dictionary<long, BuildingData> _sites = new Dictionary<long, BuildingData>();
        private readonly HashSet<(long, long)> _enemies = new HashSet<(long, long)>();
        private readonly HashSet<long> _fighting = new HashSet<long>();
        private readonly Dictionary<int, ActorData> _guards = new Dictionary<int, ActorData>();
        private readonly HashSet<long> _worked = new HashSet<long>();
        private readonly HashSet<long> _engaged = new HashSet<long>();
        private DimensionGuardPursuit _pursuit;
        private DimensionWorkerRoutes _routes;
        private DimensionCasualties _casualties;

        internal void EnableLocalCombat(DimensionCasualties casualties) => _casualties = casualties;

        // 仅独立维度启用共享寻路。主世界快照沿用原有的居民行动与相邻交手。
        internal void EnableGuardPursuit()
        {
            _pursuit = new DimensionGuardPursuit(_grid, _blocked);
            _routes = new DimensionWorkerRoutes(_grid, _blocked);
        }

        internal DimensionSettlement(SavedMap map, DimensionLiveGrid grid, Predicate<int> blocked)
        {
            _map = map;
            _grid = grid;
            _blocked = blocked;
            foreach (var b in map.buildings)
                if (b.state == BuildingState.Normal && b.cityID > 0) _homes.Add(b.id, b);
            ReadWars();
        }

        private void ReadWars()
        {
            _enemies.Clear();
            _fighting.Clear();
            foreach (var war in _map.wars)
            {
                if (!DimensionDiplomacy.Active(war)) continue;
                foreach (long a in war.list_attackers)
                    foreach (long d in war.list_defenders)
                        if (a > 0 && d > 0 && a != d)
                        {
                            _enemies.Add((a, d));
                            _enemies.Add((d, a));
                            _fighting.Add(a);
                            _fighting.Add(d);
                        }
            }
        }

        internal void Register(BuildingData site) => _homes.Add(site.id, site);

        internal void Begin(long tick)
        {
            if (tick % DimensionEcology.StepsPerSecond != 0) return;
            _worked.Clear();
            _engaged.Clear();
            _guards.Clear();
            if (_routes != null)
            {
                ReadWars();
                _routes.Plan(_homes, _map.actors_data, (tick / DimensionEcology.StepsPerMonth) % 2 != 0, _fighting);
            }
            else
            {
                _sites.Clear();
                foreach (var b in _homes.Values)
                    if (b.hasFlag("under_construction") &&
                        (!_sites.TryGetValue(b.cityID, out var site) || b.id < site.id)) _sites[b.cityID] = b;
            }
            if (_enemies.Count == 0) return;
            foreach (var a in _map.actors_data)
                if (a.profession == UnitProfession.Warrior && _fighting.Contains(a.civ_kingdom_id) && CanFight(a) &&
                    a.transportID <= 0 && _grid.CanStand(a.x, a.y))
                    _guards[a.x + a.y * _grid.Width] = a;
            _pursuit?.Plan(_guards, _enemies);
        }

        internal int? Act(ActorData actor, long tick)
        {
            int cell = actor.x + actor.y * _grid.Width;
            bool worker = actor.cityID > 0 && actor.profession == UnitProfession.Unit;
            bool guard = actor.profession == UnitProfession.Warrior && _fighting.Contains(actor.civ_kingdom_id);
            bool resident = _routes != null && actor.cityID > 0 && actor.homeBuildingID > 0;
            if (!worker && !guard && !resident) return null;
            if (tick % DimensionEcology.StepsPerSecond != 0) return cell;
            if (guard)
            {
                if (Engage(actor)) return cell;
                return _pursuit?.Step(actor, cell, _guards);
            }
            if (_routes != null)
            {
                if (!_routes.TryStep(actor, out int next, out var site)) return null;
                if (site != null && next == cell) Work(site);
                return next;
            }

            bool building = _sites.TryGetValue(actor.cityID, out var target);
            if (!building && (!_homes.TryGetValue(actor.homeBuildingID, out target) ||
                target.cityID != actor.cityID || (tick / DimensionEcology.StepsPerMonth) % 2 == 0)) return null;
            var asset = AssetManager.buildings.get(target.asset_id);
            var area = asset.fundament;
            int dx = Distance(actor.x, target.mainX - area.left, target.mainX + area.right);
            int dy = Distance(actor.y, target.mainY - area.bottom, target.mainY + area.top);
            if (Math.Abs(dx) + Math.Abs(dy) > 1) return Approach(actor, dx, dy);
            if (building) Work(target);
            return cell;
        }

        private void Work(BuildingData target)
        {
            if (!target.hasFlag("under_construction") || !_worked.Add(target.id)) return;
            var asset = AssetManager.buildings.get(target.asset_id);
            if (asset.has_sprite_construction)
            {
                target.change("construction_progress", 1);
                target.get("construction_progress", out int progress, 0);
                if (progress > asset.construction_progress_needed)
                {
                    target.removeInt("construction_progress");
                    target.removeFlag("under_construction");
                }
            }
        }

        private static int Distance(int p, int low, int high) => p < low ? low - p : p > high ? high - p : 0;

        private int? Approach(ActorData a, int dx, int dy)
        {
            int x = a.x + Math.Sign(dx), y = a.y + Math.Sign(dy);
            int horizontal = x + a.y * _grid.Width, vertical = a.x + y * _grid.Width;
            bool h = dx != 0 && _grid.CanStand(x, a.y) && !_blocked(horizontal);
            bool v = dy != 0 && _grid.CanStand(a.x, y) && !_blocked(vertical);
            if (h && (!v || Math.Abs(dx) >= Math.Abs(dy))) return horizontal;
            return v ? vertical : null;
        }

        private bool CanFight(ActorData actor) => _casualties == null
            ? actor.health > 1 : DimensionCasualties.CanFight(actor);

        private bool Engage(ActorData actor)
        {
            if (_engaged.Contains(actor.id)) return true;
            if (!CanFight(actor)) return false;
            foreach (var direction in Directions)
            {
                int x = actor.x + direction.x, y = actor.y + direction.y;
                if (!_grid.CanStand(x, y) || !_guards.TryGetValue(x + y * _grid.Width, out var foe) ||
                    foe.x != x || foe.y != y || _engaged.Contains(foe.id) ||
                    !_enemies.Contains((actor.civ_kingdom_id, foe.civ_kingdom_id))) continue;
                _engaged.Add(actor.id);
                _engaged.Add(foe.id);
                if (_casualties != null) _casualties.Exchange(actor, foe);
                else
                {
                    actor.health--;
                    foe.health--;
                }
                return true;
            }
            return false;
        }

        private static readonly (int x, int y)[] Directions = { (-1, 0), (1, 0), (0, -1), (0, 1) };
    }
}
