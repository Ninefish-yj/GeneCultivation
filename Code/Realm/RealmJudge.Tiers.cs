
using System;
using System.Collections.Generic;
using System.Linq;
using Code.Core;
using Code.Data;
using Code.Traits;
using Code.UI;
using UnityEngine;

namespace Code.Realm
{
    public static partial class RealmJudge
    {
        /// <summary>境界名额挑战的年度次数上限（与纪元主宰挑战额度独立计数）。</summary>
        private const int MaxTierSlotChallengesPerYear = 3;

        public static int GetWorldTrueGodCount()
        {
            return GetTierCount(13);
        }

        public static int GetWorldAscendedCount()
        {
            return GetTierCount(12);
        }

        public static int GetTierCap(int tier)
        {
            if (tier >= 13) return MAX_TRUEGOD_COUNT;
            if (tier == 12) return MAX_ASCENDED_COUNT;
            if (tier == 11) return MAX_DOMAIN_LORD_COUNT;
            if (tier == 10) return MAX_APOSTLE_COUNT;
            return int.MaxValue;
        }

        public static void TrimTierOverflow()
        {
            try
            {
                int trueGodCount = GetWorldTrueGodCount();
                int trueGodCap = MAX_TRUEGOD_COUNT;
                int trueGodSoftCap = trueGodCap + 3;
                if (trueGodCount > trueGodSoftCap)
                {
                    TrimTierToSoftCap(13, trueGodSoftCap);
                }

                int ascendedCount = GetWorldAscendedCount();
                int ascendedCap = MAX_ASCENDED_COUNT;
                int ascendedSoftCap = ascendedCap + 3;
                if (ascendedCount > ascendedSoftCap)
                {
                    TrimTierToSoftCap(12, ascendedSoftCap);
                }

                int domainLordCount = RealmTierCounter.AliveCount(11);
                int domainLordCap = MAX_DOMAIN_LORD_COUNT;
                int domainLordSoftCap = domainLordCap + 3;
                if (domainLordCount > domainLordSoftCap)
                {
                    TrimTierToSoftCap(11, domainLordSoftCap);
                }
            }
            catch (Exception e)
            { Code.Core.Safe.Report("RealmJudge", e); }
        }

        private static void TrimTierToSoftCap(int tier, int softCap)
        {
            var actorsAtTier = new List<Actor>();
            foreach (var actor in World.world.units)
            {
                if (actor == null || !actor.isAlive()) continue;
                int actorTier = CultivationData.GetRealmTier(actor);
                if ((tier >= 13 && actorTier >= 13) || (tier == 12 && actorTier == 12) || (tier == 11 && actorTier == 11))
                {
                    actorsAtTier.Add(actor);
                }
            }

            if (actorsAtTier.Count <= softCap) return;

            actorsAtTier.Sort((a, b) => CalculateCombatPower(a).CompareTo(CalculateCombatPower(b)));

            int toKill = actorsAtTier.Count - softCap;
            string tierName = UILocalization.GetTierName(tier);
            DSDebug.Warning($"[GeneCultivation] {tierName}数量溢出（{actorsAtTier.Count}人），修剪最弱的{toKill}人，降到{softCap}人");

            for (int i = 0; i < toKill; i++)
            {
                var weakActor = actorsAtTier[i];
                if (weakActor != null && weakActor.isAlive())
                {
                    try
                    {
                        var killMethod = weakActor.GetType().GetMethod("kill",
                            System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                        if (killMethod != null)
                        {
                            killMethod.Invoke(weakActor, new object[] { null, null });
                        }
                    }
                    catch (System.Exception __safeEx) { Code.Core.Safe.Report("RealmJudge", __safeEx); }
                }
            }
        }

        private static float CalculateCombatPower(Actor actor)
        {
            if (actor == null) return 1f;
            try
            {
                float maxHealth = actor.getMaxHealth();
                float attack = 0f;
                float defense = 0f;
                try
                {
                    var statsField = actor.GetType().GetField("stats",
                        System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                    if (statsField != null)
                    {
                        var stats = statsField.GetValue(actor);
                        if (stats != null)
                        {
                            var attackProp = stats.GetType().GetProperty("attack");
                            var defenseProp = stats.GetType().GetProperty("defense");
                            if (attackProp != null) attack = (float)attackProp.GetValue(stats);
                            if (defenseProp != null) defense = (float)defenseProp.GetValue(stats);
                        }
                    }
                }
                catch (System.Exception __safeEx) { Code.Core.Safe.Report("RealmJudge", __safeEx); }

                int tier = CultivationData.GetRealmTier(actor);
                float tierBonus = 1f + tier * 0.10f;

                float geBonus = 1f;
                try
                {
                    geBonus += Code.Core.GeneEnergyCalculator.GetDamageBonus(actor);
                }
                catch (System.Exception __safeEx) { Code.Core.Safe.Report("RealmJudge", __safeEx); }

                float power = maxHealth * (1f + attack / 100f) * (1f + defense / 200f) * tierBonus * geBonus;
                return Mathf.Max(1f, power);
            }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("RealmJudge", __safeEx); return 1f; }
        }

        public static bool EnsureTierSlot(int tier, Actor excludeActor)
        {
            int cap = GetTierCap(tier);
            if (cap == int.MaxValue) return true;

            int currentCount = 0;
            if (tier >= 13)
                currentCount = GetWorldTrueGodCount();
            else if (tier == 12)
                currentCount = GetWorldAscendedCount();
            else if (tier == 11)
                currentCount = RealmTierCounter.AliveCount(11);
            else if (tier == 10)
                currentCount = RealmTierCounter.AliveCount(10);
            if (currentCount < cap) return true;

            int currentYear = (int)(World.world.getCurWorldTime() / 365.0);
            if (currentYear != _lastChallengeYear)
            {
                _lastChallengeYear = currentYear;
                _yearlyChallengeCount = 0;
            }
            if (_yearlyChallengeCount >= MaxTierSlotChallengesPerYear)
            {
                DSDebug.Verbose($"[GeneCultivation] {UILocalization.GetTierName(tier)}阶年度挑战次数已用完（{MaxTierSlotChallengesPerYear}次），{excludeActor?.getName()} 今年无法挑战");
                return false;
            }
            _yearlyChallengeCount++;

            var candidates = new System.Collections.Generic.List<Actor>();

            List<Actor> cachedAtTier;
            if (RealmTierCounter.ActorsCache.TryGetValue(tier, out cachedAtTier) && cachedAtTier != null)
            {
                for (int i = 0; i < cachedAtTier.Count; i++)
                {
                    Actor a = cachedAtTier[i];
                    if (a == null || !a.isAlive() || a == excludeActor) continue;
                    int at = CultivationData.GetRealmTier(a);
                    if ((tier >= 13 && at >= 13) || (tier == 12 && at == 12) ||
                        (tier == 11 && at == 11) || (tier == 10 && at == 10))
                    {
                        candidates.Add(a);
                    }
                }
            }
            else
            {
                foreach (var actor in World.world.units)
                {
                    if (actor == null || !actor.isAlive()) continue;
                    if (actor == excludeActor) continue;
                    int actorTier = CultivationData.GetRealmTier(actor);
                    if ((tier >= 13 && actorTier >= 13) ||
                        (tier == 12 && actorTier == 12) ||
                        (tier == 11 && actorTier == 11) ||
                        (tier == 10 && actorTier == 10))
                    {
                        candidates.Add(actor);
                    }
                }
            }

            if (candidates.Count == 0)
            {
                DSDebug.Verbose($"[GeneCultivation] {tier}阶名额已满（{cap}人），但找不到可挑战的同阶单位，{excludeActor?.getName()} 无法突破");
                return false;
            }

            Actor victim = candidates[UnityEngine.Random.Range(0, candidates.Count)];
            string tierName = UILocalization.GetTierName(tier);
            string victimName = victim.getName();
            string challengerName = excludeActor?.getName() ?? "未知";

            Code.Core.Safe.Run("RealmJudge", () => { excludeActor.addTrait(TraitManager.STATUS_BREAKTHROUGH_MOMENTUM); });

            StartChallengeDuelCoroutineReal(excludeActor, victim, tier);
            return true;
        }

        private static void StartChallengeDuelCoroutineReal(Actor challenger, Actor defender, int tier)
        {
            try
            {
                var driver = GameObject.FindObjectOfType<Code.Core.AnnualTickDriver>();
                if (driver != null)
                {
                    driver.StartCoroutine(driver.ChallengeDuelRealCoroutine(challenger, defender, tier));
                }
                else
                {
                    DSDebug.Warning("[GeneCultivation] 找不到AnnualTickDriver，挑战战斗无法启动");
                }
            }
            catch (System.Exception e)
            { Code.Core.Safe.Report("RealmJudge", e); }
        }

    }
}
