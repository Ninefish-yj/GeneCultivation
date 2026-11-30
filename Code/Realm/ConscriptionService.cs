
using System.Collections.Generic;
using UnityEngine;
using Code.Core;
using Code.Data;

namespace Code.Realm
{
    public static class ConscriptionService
    {
        private const int MaxCivKingdoms = 20;

        public static void OnAnnualTick(List<long> actorIds)
        {
            if (!GeneCultivationConfig.EnableConscription) return;
            if (World.world == null || World.world.kingdoms == null) return;
            if (actorIds == null || actorIds.Count == 0) return;

            List<Kingdom> civKingdoms = CollectCivKingdoms();

            foreach (long id in actorIds)
            {
                Actor actor = ActorLookup.ById(id);
                if (actor == null || !actor.isAlive()) continue;

                int tier = CultivationData.GetRealmTier(actor);
                if (tier < GeneCultivationConfig.ConscriptionTier) continue;

                if (actor.hasKingdom() && actor.kingdom != null && actor.kingdom.isCiv()) continue;

                Conscript(actor, civKingdoms);
            }
        }

        private static List<Kingdom> CollectCivKingdoms()
        {
            var list = new List<Kingdom>();
            var all = World.world.kingdoms.list;
            if (all == null) return list;
            for (int i = 0; i < all.Count; i++)
            {
                Kingdom k = all[i];
                if (k != null && k.isCiv()) list.Add(k);
            }
            return list;
        }

        private static Kingdom Conscript(Actor actor, List<Kingdom> civKingdoms)
        {
            int tier = CultivationData.GetRealmTier(actor);

            if (civKingdoms.Count > 0)
            {
                Kingdom nearest = FindNearest(actor, civKingdoms);
                if (nearest != null)
                {
                    actor.joinKingdom(nearest);
                    DSDebug.Verbose($"[GeneCultivation] {actor.getName()}({tier}阶) 入伍王国 [{nearest.data.name}]");
                    return nearest;
                }
            }

            if (civKingdoms.Count >= MaxCivKingdoms) return null;
            if (!CanFoundCiv(actor)) return null;

            Kingdom founded = World.world.kingdoms.makeNewCivKingdom(actor, null, true);
            if (founded != null)
            {
                civKingdoms.Add(founded);
                DSDebug.Verbose($"[GeneCultivation] {actor.getName()}({tier}阶) 立国 [{founded.data.name}]");
            }
            return founded;
        }

        private static Kingdom FindNearest(Actor actor, List<Kingdom> civKingdoms)
        {
            Kingdom best = null;
            float bestSqr = float.MaxValue;
            Vector2 p = actor.current_position;
            for (int i = 0; i < civKingdoms.Count; i++)
            {
                Kingdom k = civKingdoms[i];
                if (k == null) continue;
                Vector3 loc = k.location;
                float dx = loc.x - p.x;
                float dy = loc.y - p.y;
                float sqr = dx * dx + dy * dy;
                if (sqr < bestSqr)
                {
                    bestSqr = sqr;
                    best = k;
                }
            }
            return best;
        }

        private static bool CanFoundCiv(Actor actor)
        {
            if (actor.asset == null) return false;
            string civId = actor.asset.kingdom_id_civilization;
            if (string.IsNullOrEmpty(civId)) return false;
            return AssetManager.kingdoms != null && AssetManager.kingdoms.get(civId) != null;
        }
    }
}
