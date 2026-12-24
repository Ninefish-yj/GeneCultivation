
using System.Collections.Generic;
using Code.Core;
using Code.Data;
using UnityEngine;

namespace Code.Realm
{
    public static class PantheonSummon
    {
        private const float SUMMON_CHANCE = 0.35f;

        private const int CAP_T13 = 3;
        private const int CAP_T12 = 7;
        private const int CAP_T11 = 16;

        public static void AnnualSummonCheck()
        {
            if (World.world == null) return;

            try
            {
                List<TrueGodManager.TrueGodData> invocable = CollectInvocableGods();
                if (invocable == null || invocable.Count == 0) return;

                if (Random.value >= SUMMON_CHANCE) return;

                TrueGodManager.TrueGodData target = invocable[Random.Range(0, invocable.Count)];

                Actor summoner = FindSummonerForGod(target);
                if (summoner == null) return;
                if (WorldSlotFull(summoner)) return;

                string invokedGodName = !string.IsNullOrEmpty(target.DivineName) ? target.DivineName
                    : (!string.IsNullOrEmpty(target.DivineNameWest) ? target.DivineNameWest : target.Name);
                string displayTitle = !string.IsNullOrEmpty(target.DivineName) ? target.DivineName : target.Name;
                if (invokedGodName != null)
                {
                    bool alreadyPresent = TrueGodManager.IsNamePresentInWorld(target.Name);
                    TrueGodManager.TrueGodData returned = TrueGodManager.TrySummonGodByName(invokedGodName);
                    if (returned != null)
                    {
                        DSNotificationManager.NotifyInfo(Code.UI.UILocalization.Tr("登神者 " + Code.Realm.TitleSuffixManager.GetBaseName(summoner) + " 念诵传说神名「" + displayTitle + "」，上代强者「" + returned.Name + "」应召降临！", "Ascender " + Code.Realm.TitleSuffixManager.GetBaseName(summoner) + " recited legendary god-name \"" + displayTitle + "\"; ancient champion \"" + returned.Name + "\" answered the call!"));
                    }
                    else if (alreadyPresent)
                    {
                        DSNotificationManager.NotifyInfo(Code.UI.UILocalization.Tr("登神者 " + Code.Realm.TitleSuffixManager.GetBaseName(summoner) + " 念诵神名「" + displayTitle + "」，但该神已在世间，无需重复降临。", "Ascender " + Code.Realm.TitleSuffixManager.GetBaseName(summoner) + " recited god-name \"" + displayTitle + "\", but that god is already in the world."));
                    }
                }
            }
            catch (System.Exception ex)
            { Code.Core.Safe.Report("PantheonSummon", ex); }
        }

        private static List<TrueGodManager.TrueGodData> CollectInvocableGods()
        {
            var pool = TrueGodManager.GetReincarnations();
            if (pool == null || pool.Count == 0) return null;

            List<TrueGodManager.TrueGodData> invocable = new List<TrueGodManager.TrueGodData>();
            foreach (var god in pool)
            {
                if (god == null) continue;
                if (FindSummonerForGod(god) != null) invocable.Add(god);
            }
            return invocable;
        }

        private static Actor FindSummonerForGod(TrueGodManager.TrueGodData god)
        {
            if (god == null) return null;

            string worldName = World.world?.name;
            if (string.IsNullOrEmpty(worldName)) return null;
            bool bornHere = string.Equals(god.OriginWorld, worldName, System.StringComparison.OrdinalIgnoreCase);
            bool visitedHere = god.SummonedWorlds != null && god.SummonedWorlds.Contains(worldName);
            if (!bornHere && !visitedHere) return null;

            var alive = World.world.units?.units_only_alive;
            if (alive == null) return null;

            List<Actor> candidates = new List<Actor>();
            foreach (var actor in alive)
            {
                if (actor == null || !actor.isAlive()) continue;
                int tier = CultivationData.GetRealmTier(actor);
                if (tier < 11 || tier > 13) continue;
                candidates.Add(actor);
            }
            if (candidates.Count == 0) return null;
            return candidates[Random.Range(0, candidates.Count)];
        }

        private static bool WorldSlotFull(Actor summoner)
        {
            int tier = CultivationData.GetRealmTier(summoner);
            int cap = tier == 13 ? CAP_T13 : (tier == 12 ? CAP_T12 : CAP_T11);
            int count = 0;
            var alive = World.world.units?.units_only_alive;
            if (alive == null) return true;
            foreach (var actor in alive)
            {
                if (actor == null || !actor.isAlive()) continue;
                if (CultivationData.GetRealmTier(actor) == tier) count++;
            }
            return count >= cap;
        }
    }
}
