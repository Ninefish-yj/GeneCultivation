using System.Collections.Generic;
using Code.Core;
using Code.Data;

namespace Code.Dimension
{
    public static partial class DimensionRealmManager
    {
        private static bool AtWar(Actor attacker, Actor defender) =>
            attacker != null && defender != null && attacker.kingdom != null && defender.kingdom != null &&
            attacker.kingdom != defender.kingdom && attacker.kingdom.isEnemy(defender.kingdom);

        // 与裂隙和虚空事件共享冷却。轮换先手，避免按存档顺序固定一方进攻。
        private static void ProcessRaids(List<UnitDimensionSpace> spaces, int year)
        {
            if (spaces.Count < 2 || IsTravelPending) return;
            var ready = spaces.FindAll(s => DimensionRaidRules.Ready(s, year) &&
                GetSpace(s.OwnerId) == s && _liveWorlds.ContainsKey(s));
            if (ready.Count < 2) return;
            ready.Sort((a, b) => a.OwnerId.CompareTo(b.OwnerId));
            int first = UnityEngine.Random.Range(0, ready.Count);
            for (int i = 0; i < ready.Count; i++)
            {
                int index = (first + i) % ready.Count;
                var from = ready[index];
                if (!DimensionRaidRules.Ready(from, year) ||
                    UnityEngine.Random.value >= DimensionRealmRules.SpectacleChancePerYear) continue;
                var attacker = GetOwnerActor(from);
                var home = from.Passages.Find(from.OwnerId);
                if (home == null ? !CanEnter(from, attacker) :
                    !HasAccess(from, attacker) || !Away(attacker) || ControllableUnit.isControllingUnit(attacker)) continue;
                for (int j = 1; j < ready.Count; j++)
                {
                    var to = ready[(index + j) % ready.Count];
                    if (!DimensionRaidRules.Ready(to, year) || !AtWar(attacker, GetOwnerActor(to))) continue;
                    var target = _liveWorlds[to];
                    var r = to.Region;
                    if (!target.GateOpen() || !target.Orders.Route(-from.OwnerId, target.Grid,
                        r.GateX, r.GateY, r.AnchorX, r.AnchorY, target.Blocked)) continue;
                    if (home != null) _liveWorlds[from].Recall(home, _liveWorlds[from].Tick);
                    target.Depart(attacker, target.Tick);
                    var trip = to.Passages.Find(from.OwnerId);
                    trip.RaidTargetId = to.OwnerId;
                    trip.ReturnTick += target.Orders.Remaining(trip.SceneId);
                    from.LastEventYear = to.LastEventYear = year;
                    NotifyRecord(DSEventType.Warning, "dim_raid_title", "dim_raid_start",
                        GetOwnerDisplayName(from), from.OwnerId, GetOwnerDisplayName(from), GetOwnerDisplayName(to));
                    break;
                }
            }
        }

        private sealed partial class LiveWorld
        {
            private bool Authorized(DimensionPassage trip, Actor actor)
            {
                if (!trip.IsRaid) return HasAccess(Space, actor);
                var from = GetSpace(trip.ActorId);
                return HasAccess(from, actor) && DimensionRaidRules.Valid(trip, from, Space,
                    AtWar(actor, GetOwnerActor(Space)));
            }

            // 只把行军位置写入存档。重载或道路被截断后按当前地形重算路径。
            private bool AdvanceRaid(DimensionPassage trip, long tick)
            {
                var r = Space.Region;
                bool arrived = trip.X == r.AnchorX && trip.Y == r.AnchorY;
                if (!arrived && (Orders.Remaining(trip.SceneId) > 0 ||
                    Orders.Route(trip.SceneId, Grid, trip.X, trip.Y, r.AnchorX, r.AnchorY, _blocked))) return true;
                var from = GetSpace(trip.ActorId);
                int amount = 0;
                if (arrived)
                {
                    var defenders = GetDwellers(Space).ConvertAll(a => CultivationData.GetRealmTier(a));
                    amount = DimensionRaidRules.Resolve(from, Space, defenders);
                }
                Recall(trip, tick);
                NotifyRecord(DSEventType.Disaster, "dim_raid_title", amount > 0 ? "dim_raid_taken" : "dim_raid_end",
                    GetOwnerDisplayName(Space), Space.OwnerId, GetOwnerDisplayName(from), GetOwnerDisplayName(Space), amount);
                return false;
            }
        }
    }
}
