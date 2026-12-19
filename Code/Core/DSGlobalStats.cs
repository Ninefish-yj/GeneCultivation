
using System;
using System.Collections.Generic;
using Code.Data;
using Code.Realm;
using UnityEngine;

namespace Code.Core
{
    public struct GlobalStatsSnapshot
    {
        public int TotalAwakened;
        public int TotalPopulation;
        public float AwakenedRatio;
        public int[] TierDistribution;
        public Dictionary<string, int> GeneDistribution;
        public int TotalSects;
        public int TotalDisasters;
        public int TotalBreakthroughs;
        public int TotalAwakenings;
        public float AverageTurbulence;
        public int TrueGodCount;
        public int TotalAbilityUses;
        public int TotalKills;
        public int TotalAbilityKills;
        public int HighestTierReached;
        public int TotalGeneLinkages;
                        public int ActiveRifts;
        public float BarrierIntegrity;
    }

    public static class DSGlobalStats
    {
        private static GlobalStatsSnapshot _cachedSnapshot;
        private static bool _cacheValid = false;
        private static float _lastSnapshotTime = -100f;
        private const float SNAPSHOT_CACHE_INTERVAL = 1.0f;
        private static readonly Dictionary<string, int> _counters = new Dictionary<string, int>();

        public const string COUNTER_BREAKTHROUGHS = "total_breakthroughs";
        public const string COUNTER_DISASTERS = "total_disasters";
        public const string COUNTER_AWAKENINGS = "total_awakenings";
        public const string COUNTER_ABILITY_USES = "total_ability_uses";

        public static void Reset()
        {
            _cacheValid = false;
            _lastSnapshotTime = -100f;
            _counters.Clear();
        }


        public static int GetCounter(string key)
        {
            if (string.IsNullOrEmpty(key)) return 0;
            _counters.TryGetValue(key, out int val);
            return val;
        }

        public static void IncrementBreakthroughCount()
        {
            _counters.TryGetValue(COUNTER_BREAKTHROUGHS, out int val);
            _counters[COUNTER_BREAKTHROUGHS] = val + 1;
        }

        public static void IncrementDisasterCount()
        {
            _counters.TryGetValue(COUNTER_DISASTERS, out int val);
            _counters[COUNTER_DISASTERS] = val + 1;
        }

        public static void IncrementAwakeningCount()
        {
            _counters.TryGetValue(COUNTER_AWAKENINGS, out int val);
            _counters[COUNTER_AWAKENINGS] = val + 1;
        }

        public static void IncrementAbilityUseCount()
        {
            _counters.TryGetValue(COUNTER_ABILITY_USES, out int val);
            _counters[COUNTER_ABILITY_USES] = val + 1;
        }



        public static int GetTotalSects()
        {
            try { return Code.Core.GeneCultivationConfig.EnableSectSystem ? Sect.SectManager.GetAllSects().Count : 0; }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("DSGlobalStats", __safeEx); return 0; }
        }

        public static int GetTotalDisasters()
        {
            return GetCounter(COUNTER_DISASTERS);
        }

        public static int GetTotalBreakthroughs()
        {
            return GetCounter(COUNTER_BREAKTHROUGHS);
        }

        public static int GetTotalAwakenings()
        {
            return GetCounter(COUNTER_AWAKENINGS);
        }

        public static int GetTrueGodCount()
        {
            try { return TrueGodManager.GetTrueGodCount(); }
            catch (System.Exception __safeEx) { Code.Core.Safe.Report("DSGlobalStats", __safeEx); return 0; }
        }

        public static int GetTotalAbilityUses()
        {
            return GetCounter(COUNTER_ABILITY_USES);
        }

        public static int GetHighestTierReached()
        {
            int highest = 0;
            try
            {
                var units = World.world?.units?.units_only_alive;
                if (units == null) return 0;
                foreach (var a in units)
                {
                    try
                    {
                        if (a == null || !a.isAlive()) continue;
                        int t = CultivationData.GetHighestTierReached(a);
                        if (t > highest) highest = t;
                    }
                    catch (System.Exception dsEx) { Code.Core.Safe.Report("DSGlobalStats", dsEx); }
                }
            }
            catch (Exception e) { Code.Core.Safe.Report("DSGlobalStats", e); }
            return highest;
        }


        public static GlobalStatsSnapshot GetStatsSnapshot()
        {
            if (_cacheValid && Time.realtimeSinceStartup - _lastSnapshotTime < SNAPSHOT_CACHE_INTERVAL)
            {
                return _cachedSnapshot;
            }

            var snap = new GlobalStatsSnapshot();
            snap.TierDistribution = new int[14];
            snap.GeneDistribution = new Dictionary<string, int>();

            try
            {
                var units = World.world?.units?.units_only_alive;
                if (units != null)
                {
                    float turbSum = 0f;
                    int turbCount = 0;

                    foreach (var a in units)
                    {
                        try
                        {
                            if (a == null || !a.isAlive()) continue;
                            snap.TotalPopulation++;

                            int tier = CultivationData.GetRealmTier(a);
                            if (tier >= 0 && tier <= 13)
                                snap.TierDistribution[tier]++;

                            if (tier >= 1)
                            {
                                snap.TotalAwakened++;
                                turbSum += CultivationData.GetTurbulence(a);
                                turbCount++;
                                snap.TotalKills += CultivationData.GetKillsTotal(a);
                                snap.TotalAbilityKills += CultivationData.GetAbilityKills(a);
                                snap.TotalGeneLinkages += CultivationData.GetGeneLinkageCount(a);
                                int ht = CultivationData.GetHighestTierReached(a);
                                if (ht > snap.HighestTierReached) snap.HighestTierReached = ht;
                            }

                            var unlocked = CultivationData.GetUnlockedElements(a);
                            if (unlocked != null && unlocked.Count > 0)
                            {
                                foreach (var eid in unlocked)
                                {
                                    if (string.IsNullOrEmpty(eid)) continue;
                                    if (snap.GeneDistribution.ContainsKey(eid))
                                        snap.GeneDistribution[eid]++;
                                    else
                                        snap.GeneDistribution[eid] = 1;

                                }
                            }
                        }
                        catch (System.Exception dsEx) { Code.Core.Safe.Report("DSGlobalStats", dsEx); }
                    }

                    if (turbCount > 0)
                        snap.AverageTurbulence = turbSum / turbCount;
                }
            }
            catch (Exception e) { Code.Core.Safe.Report("DSGlobalStats", e); }

            snap.AwakenedRatio = snap.TotalPopulation > 0
                ? (float)snap.TotalAwakened / snap.TotalPopulation
                : 0f;
            snap.TotalSects = GetTotalSects();
            snap.TotalDisasters = GetTotalDisasters();
            snap.TotalBreakthroughs = GetTotalBreakthroughs();
            snap.TotalAwakenings = GetTotalAwakenings();
            snap.TrueGodCount = GetTrueGodCount();
            snap.TotalAbilityUses = GetTotalAbilityUses();

            try
            {
                snap.ActiveRifts = Disaster.DisasterManager.GetRiftCount();
                snap.BarrierIntegrity = Disaster.DisasterManager.GetBarrierIntegrity();
            }
            catch (System.Exception dsEx) { Code.Core.Safe.Report("DSGlobalStats", dsEx); }

            _cachedSnapshot = snap;
            _cacheValid = true;
            _lastSnapshotTime = Time.realtimeSinceStartup;

            return snap;
        }


        public static int GetLowTierCount(int[] tierDist)
        {
            return tierDist[1] + tierDist[2] + tierDist[3];
        }

        public static int GetMidTierCount(int[] tierDist)
        {
            return tierDist[4] + tierDist[5] + tierDist[6];
        }

        public static int GetHighTierCount(int[] tierDist)
        {
            return tierDist[7] + tierDist[8] + tierDist[9];
        }

        public static int GetUltraTierCount(int[] tierDist)
        {
            return tierDist[10] + tierDist[11] + tierDist[12];
        }

        public static int GetTrueTierCount(int[] tierDist)
        {
            return tierDist[13];
        }
    }
}

