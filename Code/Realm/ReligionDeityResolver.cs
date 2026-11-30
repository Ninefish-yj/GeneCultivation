
using System;
using Code.Data;

namespace Code.Realm
{
    public static class ReligionDeityResolver
    {
        public static string ResolveDeityName(Religion religion, out string summonKey)
        {
            summonKey = null;
            if (religion == null) return "";

            Actor creator = ActorLookup.ById(religion.data.creator_id);
            if (creator != null)
            {
                string divine = RealmMechanics.GetLocalizedDivineName(creator);
                if (!string.IsNullOrEmpty(divine)) return divine;

                int tier = CultivationData.GetRealmTier(creator);
                if (tier >= 11) return creator.getName();
                return "";
            }

            string creatorName = religion.data.creator_name;
            if (string.IsNullOrEmpty(creatorName)) return "";
            var pool = TrueGodManager.GetReincarnations();
            if (pool == null) return "";
            for (int i = 0; i < pool.Count; i++)
            {
                var god = pool[i];
                if (god == null || !string.Equals(god.Name, creatorName, StringComparison.Ordinal)) continue;
                string text = !string.IsNullOrEmpty(god.DivineName) ? god.DivineName : god.Name;
                summonKey = text;
                return text;
            }
            return "";
        }
    }
}
