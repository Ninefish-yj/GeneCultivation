
using System;
using Code;
using Code.UI;
using Code.Core;
using System.Collections.Generic;
using Code.Data;
using Code.Realm;
using Code.Traits;
using UnityEngine;
using HarmonyLib;
using Code.Dimension;
using Code.Sect;

namespace Code.Core
{
    public static partial class AnnualTickManager
    {
        private static void AutoFoundSects()
        {
            if (!SectManager.Enabled) return;
            const string settledYearKey = "ds_sect_settled_year";
            MapStats stats = World.world.map_stats;
            if (stats.custom_data == null) stats.custom_data = new SaveCustomData();
            stats.custom_data.get(settledYearKey, out int settledYear);
            int year = SectManager.GetCurrentYear();
            if (!SectAnnualRules.IsNewYear(year, settledYear)) return;

            int slots = SectAnnualRules.AutoFoundSlots(SectManager.GetAllSects().Count);
            if (slots > 0) FoundAvailableSects(slots);

            // 自动创立的数量限制不影响已有组织的行动、外交、合并与补任。
            SectManager.RunAnnualWorldTick();
            stats.custom_data.set(settledYearKey, year);
        }

        private static void FoundAvailableSects(int slots)
        {
            try
            {
                int foundedCount = 0;
                var snapshot = new List<long>(_activeCultivatorIds);

                foreach (long id in snapshot)
                {
                    Actor actor = FindActorById(id);
                    if (actor == null || !actor.isAlive()) continue;
                    if (!CultivationData.IsAscended(actor)) continue;

                    int tier = CultivationData.GetRealmTier(actor);
                    string sectId = CultivationData.GetSectId(actor);

                    if (tier < 3 || !string.IsNullOrEmpty(sectId)) continue;

                    float foundChance = tier switch
                    {
                        3 => 0.02f,
                        4 => 0.03f,
                        5 => 0.05f,
                        6 => 0.08f,
                        7 => 0.12f,
                        _ => 0.15f
                    };

                    if (UnityEngine.Random.value <= foundChance)
                    {
                        string sectName = Sect.SectManager.GenerateRandomSectName();

                        var sect = Sect.SectManager.FoundSect(actor, sectName);
                        if (sect != null)
                        {
                            foundedCount++;
                            DSDebug.Verbose($"[GeneCultivation] {actor.getName()}({tier}阶) 自动创立组织 [{sectName}]");

                            DSEventManager.RecordEvent(
                                DSEventType.Faction,
                                string.Format(UILocalization.Get("sect_founded_notify"), TitleSuffixManager.ExtractBaseName(actor.getName()), tier, sectName),
                                "",
                                Code.Realm.TitleSuffixManager.GetBaseName(actor),
                                actor.getID(), 0, actor);
                            if (foundedCount == slots) break;
                        }
                    }
                }

                if (foundedCount > 0)
                {
                    DSDebug.Verbose($"自动创立组织: {foundedCount}个");
                }
            }
            catch (Exception e)
            { Code.Core.Safe.Report("AnnualTick", e); }
        }


        private static void CleanupInactiveCultivators()
        {
            for (int i = _activeCultivatorIds.Count - 1; i >= 0; i--)
            {
                long id = _activeCultivatorIds[i];
                Actor actor = FindActorById(id);
                if (actor == null || !actor.isAlive())
                {
                    _activeCultivatorSet.Remove(id);
                    int last = _activeCultivatorIds.Count - 1;
                    if (i != last)
                    {
                        long moved = _activeCultivatorIds[last];
                        _activeCultivatorIds[i] = moved;
                        _activeIndex[moved] = i;
                    }
                    _activeCultivatorIds.RemoveAt(last);
                    _activeIndex.Remove(id);
                }
            }
        }

        private static readonly Dictionary<Type, System.Reflection.FieldInfo> _brainFieldCache =
            new Dictionary<Type, System.Reflection.FieldInfo>();

        private static bool HasBrainFlag(object asset)
        {
            if (asset == null) return false;
            Type t = asset.GetType();
            System.Reflection.FieldInfo f;
            if (!_brainFieldCache.TryGetValue(t, out f))
            {
                f = t.GetField("brain",
                    System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);
                _brainFieldCache[t] = f;
            }
            if (f == null) return false;
            object v = f.GetValue(asset);
            return v is bool b && b;
        }

        public static bool IsHumanoidCivilized(Actor actor)
        {
            if (actor == null) return false;

            try
            {
                if (actor.kingdom != null && actor.kingdom.asset != null)
                {
                    if (HasBrainFlag(actor.kingdom.asset)) return true;
                }
                if (actor.asset != null)
                {
                    if (HasBrainFlag(actor.asset)) return true;
                }
            }
            catch (System.Exception dsEx) { Code.Core.Safe.Report("AnnualTick", dsEx); }

            if (actor.hasTrait("civilized"))
                return true;

            return false;
        }

        public static CultivationStats GetStatsSnapshot()
        {
            var stats = new CultivationStats();
            var snapshot = new List<long>(_activeCultivatorIds);

            foreach (long id in snapshot)
            {
                Actor actor = FindActorById(id);
                if (actor == null) continue;

                stats.TotalCultivators++;
                int tier = CultivationData.GetRealmTier(actor);
                if (tier >= 1 && tier <= 4) stats.MortalRealm++;
                else if (tier >= 5 && tier <= 9) stats.CultivatorRealm++;
                else if (tier == 10 || tier == 11) stats.SanctuaryCount++;
                else if (tier == 12) stats.Demigod++;
                else if (tier == 13) stats.TrueGod++;

                stats.TotalTurbulence += CultivationData.GetTurbulence(actor);
            }

            if (stats.TotalCultivators > 0)
                stats.AverageTurbulence = stats.TotalTurbulence / stats.TotalCultivators;

            return stats;
        }

        public static bool HasPendingUnitWork => UnitSettleQueue.HasPendingUnitWork;
        public static int PendingUnitCount => UnitSettleQueue.PendingUnitCount;
        public static int DroppedUnitSettleCount => UnitSettleQueue.DroppedUnitSettleCount;
        public static void EnqueueUnitSettlement(List<long> pIds, bool pRunBackfill) { UnitSettleQueue.EnqueueUnitSettlement(pIds, pRunBackfill); }
        public static void FlushUnitSettlement(float pMsBudget, int pHardCap = 400) { UnitSettleQueue.FlushUnitSettlement(pMsBudget, pHardCap); }
        public static void QueueAgeTick(Actor actor) { AgeQueue.QueueAgeTick(actor); }
        public static void DrainAgeQueue(float pMsBudget, int pMaxItems = 512) { AgeQueue.DrainAgeQueue(pMsBudget, pMaxItems); }
        public static bool OnActorAgeUpdated(Actor actor) { return AgeQueue.OnActorAgeUpdated(actor); }
    }
}
