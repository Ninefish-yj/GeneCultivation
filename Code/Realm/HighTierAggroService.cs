
using System;
using System.Collections.Generic;
using UnityEngine;
using Code.Core;
using Code.Data;

namespace Code.Realm
{
    public static class HighTierAggroService
    {
        private const int MaxPairUnits = 64;

        public static void OnAnnualTick(List<long> actorIds)
        {
            if (!GeneCultivationConfig.EnableHighTierAggro) return;
            if (World.world == null) return;
            if (actorIds == null || actorIds.Count == 0) return;

            List<Actor> high = CollectHighTier(actorIds);
            if (high.Count < 2) return;

            float rangeSqr = GeneCultivationConfig.HighTierAggroRange * GeneCultivationConfig.HighTierAggroRange;

            for (int i = 0; i < high.Count; i++)
            {
                Actor a = high[i];
                if (a == null || !a.isAlive()) continue;
                Vector2 pa = a.current_position;

                for (int j = i + 1; j < high.Count; j++)
                {
                    Actor b = high[j];
                    if (b == null || !b.isAlive()) continue;
                    if (a == b) continue;

                    if (IsSameSide(a, b)) continue;

                    float dx = b.current_position.x - pa.x;
                    float dy = b.current_position.y - pa.y;
                    if (dx * dx + dy * dy > rangeSqr) continue;

                    if (!a.isInAggroList(b)) a.addAggro(b);
                    if (!b.isInAggroList(a)) b.addAggro(a);
                }
            }
        }

        private static List<Actor> CollectHighTier(List<long> actorIds)
        {
            var list = new List<Actor>();
            for (int i = 0; i < actorIds.Count && list.Count < MaxPairUnits; i++)
            {
                Actor actor = ActorLookup.ById(actorIds[i]);
                if (actor == null || !actor.isAlive()) continue;
                if (CultivationData.GetRealmTier(actor) < GeneCultivationConfig.HighTierAggroTier) continue;
                list.Add(actor);
            }
            return list;
        }

        private static bool IsSameSide(Actor a, Actor b)
        {
            try
            {
                return a.kingdom != null && ReferenceEquals(a.kingdom, b.kingdom);
            }
            catch (System.Exception __safeEx)
            { Code.Core.Safe.Report("HighTierAggroService", __safeEx); return false; }
        }
    }
}
