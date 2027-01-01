using System;
using System.Collections.Generic;

namespace Code.Dimension
{
    internal static class DimensionRaidRules
    {
        internal static bool Active(UnitDimensionSpace space) =>
            space != null && space.OwnerId > 0 && space.Stable && !space.IsHeirlessRuin &&
            DimensionRealmRules.CanHostEvents(space.StageEnum);

        internal static bool Ready(UnitDimensionSpace space, int year) =>
            Active(space) && space.PendingEventType == (int)DimensionPendingEvent.None &&
            year - space.LastEventYear >= DimensionRealmRules.SpectacleMinGapYears &&
            !space.Passages.Active.Exists(t => t.IsRaid);

        internal static bool Valid(DimensionPassage trip, UnitDimensionSpace from, UnitDimensionSpace to, bool hostile) =>
            hostile && Active(from) && Active(to) && from != to &&
            trip.ActorId == from.OwnerId && trip.RaidTargetId == to.OwnerId;

        internal static int Resolve(UnitDimensionSpace from, UnitDimensionSpace to, IReadOnlyList<int> defenders)
        {
            if (from == to) throw new ArgumentException("进攻与防守必须来自不同维度");
            int attack = DimensionRealmRules.InvasionStrength(from.Level);
            int defense = DimensionRealmRules.DefensePower(defenders, to.StageEnum);
            if (DimensionRealmRules.ResolveInvasion(defense, attack) == DimensionInvasionOutcome.Repelled) return 0;
            int amount = DimensionRealmRules.InvasionPlunder(to.Energy, to.StageEnum);
            to.Energy -= amount;
            from.Energy += amount;
            return amount;
        }
    }
}
