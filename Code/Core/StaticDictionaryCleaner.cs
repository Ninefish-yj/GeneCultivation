using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Core
{
    public static class StaticDictionaryCleaner
    {
        private static float _lastPruneTime = 0f;
        private const float PruneInterval = 30f;
        private const float StageBudgetSec = 0.002f;
        private static int _stage = 6;
        private static bool _sweepRunning;
        private static readonly HashSet<long> _aliveIdsCache = new HashSet<long>();

        public static void Update()
        {
            float now = Time.unscaledTime;
            if (!_sweepRunning)
            {
                if (now - _lastPruneTime < PruneInterval) return;
                _lastPruneTime = now;
                _sweepRunning = true;
                _stage = 0;
            }

            long perfT0 = PerfMeter.Begin();
            try
            {
                RunSweepStages();
            }
            catch (Exception e)
            {
                DSDebug.Warning($"[StaticDictionaryCleaner] 清理异常: {e.Message}");
                _sweepRunning = false;
                _stage = 6;
            }
            finally { PerfMeter.End(PerfMeter.Section.Maintenance, perfT0); }
        }

        private static void RunSweepStages()
        {
            float start = Time.realtimeSinceStartup;
            while (_sweepRunning && Time.realtimeSinceStartup - start < StageBudgetSec)
            {
                switch (_stage)
                {
                    case 0:
                        BuildAliveIds();
                        break;
                    case 1:
                        PruneRealmDictionaries(_aliveIdsCache);
                        break;
                    case 2:
                        PruneCombatDictionaries(_aliveIdsCache);
                        break;
                    case 3:
                        PruneFxDictionaries(_aliveIdsCache);
                        break;
                    case 4:
                        PruneGenomeDictionaries(_aliveIdsCache);
                        break;
                    case 5:
                        PruneCoreDictionaries(_aliveIdsCache);
                        DSDebug.Verbose($"[StaticDictionaryCleaner] 清理完成，存活单位数: {_aliveIdsCache.Count}");
                        break;
                }
                _stage++;
                if (_stage > 5)
                {
                    _aliveIdsCache.Clear();
                    _sweepRunning = false;
                }
            }
        }

        private static void BuildAliveIds()
        {
            _aliveIdsCache.Clear();
            var units = World.world?.units?.units_only_alive;
            if (units == null) return;
            foreach (var a in units)
            {
                if (a != null && a.isAlive())
                    _aliveIdsCache.Add(a.getID());
            }
        }

        private static void PruneRealmDictionaries(HashSet<long> aliveIds)
        {
            PruneActorDict(Code.Realm.DSDomainSystem.s_active, aliveIds);
            PruneActorDict(Code.Realm.AbilityCodex.AbilityCostLedger._ledger, aliveIds);
        }

        private static void PruneCombatDictionaries(HashSet<long> aliveIds)
        {

            PruneActorNestedDict(Code.Combat.Moves.CombatMoveDirector._cooldowns, aliveIds);
            PruneActorDict(Code.Combat.Moves.CombatMoveDirector._lastMove, aliveIds);

            PruneActorDict(Code.Combat.Moves.CombatLink._links, aliveIds);

            PruneActorDict(Code.Combat.Moves.CombatImpactPose._impacts, aliveIds);
            PruneActorDict(Code.Combat.Moves.CombatImpactPose._lastHitAt, aliveIds);

            PruneActorDict(Code.Combat.Moves.CombatMovePose._poses, aliveIds);

            PruneActorDict(Code.Combat.CombatBalance._impulses, aliveIds);
            PruneActorDict(Code.Combat.CombatBalance._applied, aliveIds);
            PruneActorDict(Code.Combat.CombatBalance._pending, aliveIds);

            PruneActorDict(Code.Combat.AI.CombatStanceAI._nextMove, aliveIds);

            PruneActorDict(Code.Combat.AI.CombatRead._readCooldown, aliveIds);
            PruneActorDict(Code.Combat.AI.CombatRead._counters, aliveIds);
        }

        private static void PruneFxDictionaries(HashSet<long> aliveIds)
        {
            PruneLongDict(Code.Combat.Fx.RealmAuraFx._rings, aliveIds);

            PruneActorDict(Code.Combat.Fx.ElementTraceFx._elemCache, aliveIds);

            Code.Combat.Fx.DomainAuraFx.PruneDead(aliveIds);

            Code.Combat.Fx.DomainFieldFx.PruneDead(aliveIds);

            PruneActorNestedDict(Code.Combat.Fx.CombatStatusFx._attachCd, aliveIds);

            PruneActorDict(Code.Combat.Fx.CombatNarrative._cd, aliveIds);

            PruneActorDict(Code.Combat.Fx.CombatFxDirector._hitCooldown, aliveIds);
            PruneActorDict(Code.Combat.Fx.CombatFxDirector._dashes, aliveIds);

            PruneActorDict(Code.Combat.Fx.CombatAuraFx._attached, aliveIds);
            PruneActorDict(Code.Combat.Fx.CombatAuraFx._auraKey, aliveIds);
            PruneActorListDict(Code.Combat.Fx.CombatAuraFx._auraParts, aliveIds);
        }

        private static void PruneGenomeDictionaries(HashSet<long> aliveIds)
        {
            PruneLongNestedDict(Code.Realm.Genome.GeneStatBonus._applied, aliveIds);

            PruneLongDict(Code.Realm.Genome.GeneElementSynergy._cache, aliveIds);

            PruneLongListDict(Code.Data.CultivationData._unlockedCache, aliveIds);
        }

        private static void PruneCoreDictionaries(HashSet<long> aliveIds)
        {
            PruneLongDict(Code.Core.AnnualTickDriver._lastKnownHealth, aliveIds);
            PruneLongDict(Code.Core.AnnualTickDriver._lastDamagedTime, aliveIds);
        }

        public static void PurgeOnActorDeath(Actor deadActor)
        {
            if (deadActor == null) return;

            long id;
            try { id = deadActor.getID(); }
            catch { return; }
            if (id == 0L) return;

            try
            {
                if (Code.Realm.DSDomainSystem.s_active != null)
                    Code.Realm.DSDomainSystem.s_active.Remove(deadActor);

                if (Code.Combat.StatusResistPatch._lastAttacker != null)
                    Code.Combat.StatusResistPatch._lastAttacker.Remove(deadActor);
                if (Code.Combat.Moves.CombatMoveDirector._cooldowns != null)
                    Code.Combat.Moves.CombatMoveDirector._cooldowns.Remove(deadActor);
                if (Code.Combat.Moves.CombatMoveDirector._lastMove != null)
                    Code.Combat.Moves.CombatMoveDirector._lastMove.Remove(deadActor);
                if (Code.Combat.Moves.CombatLink._links != null)
                    Code.Combat.Moves.CombatLink._links.Remove(deadActor);
                if (Code.Combat.Moves.CombatImpactPose._impacts != null)
                    Code.Combat.Moves.CombatImpactPose._impacts.Remove(deadActor);
                if (Code.Combat.Moves.CombatImpactPose._lastHitAt != null)
                    Code.Combat.Moves.CombatImpactPose._lastHitAt.Remove(deadActor);
                if (Code.Combat.Moves.CombatMovePose._poses != null)
                    Code.Combat.Moves.CombatMovePose._poses.Remove(deadActor);
                if (Code.Combat.CombatBalance._impulses != null)
                    Code.Combat.CombatBalance._impulses.Remove(deadActor);
                if (Code.Combat.CombatBalance._applied != null)
                    Code.Combat.CombatBalance._applied.Remove(deadActor);
                if (Code.Combat.CombatBalance._pending != null)
                    Code.Combat.CombatBalance._pending.Remove(deadActor);
                if (Code.Combat.AI.CombatStanceAI._nextMove != null)
                    Code.Combat.AI.CombatStanceAI._nextMove.Remove(deadActor);
                if (Code.Combat.AI.CombatRead._readCooldown != null)
                    Code.Combat.AI.CombatRead._readCooldown.Remove(deadActor);
                if (Code.Combat.AI.CombatRead._counters != null)
                    Code.Combat.AI.CombatRead._counters.Remove(deadActor);

                if (Code.Combat.Fx.RealmAuraFx._rings != null)
                    Code.Combat.Fx.RealmAuraFx._rings.Remove(id);
                if (Code.Combat.Fx.ElementTraceFx._elemCache != null)
                    Code.Combat.Fx.ElementTraceFx._elemCache.Remove(deadActor);
                if (Code.Combat.Fx.DomainAuraFx._tracked != null)
                    Code.Combat.Fx.DomainAuraFx._tracked.Remove(id);
                if (Code.Combat.Fx.DomainFieldFx._tracked != null)
                    Code.Combat.Fx.DomainFieldFx._tracked.Remove(id);
                if (Code.Combat.Fx.CombatStatusFx._attachCd != null)
                    Code.Combat.Fx.CombatStatusFx._attachCd.Remove(deadActor);
                if (Code.Combat.Fx.CombatNarrative._cd != null)
                    Code.Combat.Fx.CombatNarrative._cd.Remove(deadActor);
                if (Code.Combat.Fx.CombatFxDirector._hitCooldown != null)
                    Code.Combat.Fx.CombatFxDirector._hitCooldown.Remove(deadActor);
                if (Code.Combat.Fx.CombatFxDirector._dashes != null)
                    Code.Combat.Fx.CombatFxDirector._dashes.Remove(deadActor);
                if (Code.Combat.Fx.CombatAuraFx._attached != null)
                    Code.Combat.Fx.CombatAuraFx._attached.Remove(deadActor);
                if (Code.Combat.Fx.CombatAuraFx._auraKey != null)
                    Code.Combat.Fx.CombatAuraFx._auraKey.Remove(deadActor);
                if (Code.Combat.Fx.CombatAuraFx._auraParts != null)
                    Code.Combat.Fx.CombatAuraFx._auraParts.Remove(deadActor);

                if (Code.Realm.Genome.GeneStatBonus._applied != null)
                    Code.Realm.Genome.GeneStatBonus._applied.Remove(id);
                if (Code.Realm.Genome.GeneElementSynergy._cache != null)
                    Code.Realm.Genome.GeneElementSynergy._cache.Remove(id);
                if (Code.Data.CultivationData._unlockedCache != null)
                    Code.Data.CultivationData._unlockedCache.Remove(id);

                if (Code.Core.AnnualTickDriver._lastKnownHealth != null)
                    Code.Core.AnnualTickDriver._lastKnownHealth.Remove(id);
                if (Code.Core.AnnualTickDriver._lastDamagedTime != null)
                    Code.Core.AnnualTickDriver._lastDamagedTime.Remove(id);

                try { Code.Realm.HighTierFlight.Unregister(deadActor); } catch { }
                try { Code.GeneLinkageSystem.ForgetActor(deadActor); } catch { }
                try { Code.Realm.Genome.GenomeEffects.InvalidateCache(deadActor); } catch { }
            }
            catch (Exception e)
            {
                DSDebug.Verbose($"[StaticDictionaryCleaner] 死亡即时清理异常: {e.Message}");
            }
        }

        internal static void PruneActorDict<T>(Dictionary<Actor, T> dict, HashSet<long> aliveIds)
        {
            if (dict == null || dict.Count == 0) return;
            try
            {
                var dead = new List<Actor>();
                foreach (var kv in dict)
                {
                    if (kv.Key == null || !kv.Key.isAlive() || !aliveIds.Contains(kv.Key.getID()))
                        dead.Add(kv.Key);
                }
                for (int i = 0; i < dead.Count; i++)
                    dict.Remove(dead[i]);
            }
            catch (Exception) { }
        }

        internal static void PruneLongDict<T>(Dictionary<long, T> dict, HashSet<long> aliveIds)
        {
            if (dict == null || dict.Count == 0) return;
            try
            {
                var dead = new List<long>();
                foreach (var kv in dict)
                {
                    if (!aliveIds.Contains(kv.Key))
                        dead.Add(kv.Key);
                }
                for (int i = 0; i < dead.Count; i++)
                    dict.Remove(dead[i]);
            }
            catch (Exception) { }
        }

        private static void PruneActorNestedDict(Dictionary<Actor, Dictionary<string, float>> dict, HashSet<long> aliveIds)
        {
            if (dict == null || dict.Count == 0) return;
            try
            {
                var dead = new List<Actor>();
                foreach (var kv in dict)
                {
                    if (kv.Key == null || !kv.Key.isAlive() || !aliveIds.Contains(kv.Key.getID()))
                        dead.Add(kv.Key);
                }
                for (int i = 0; i < dead.Count; i++)
                    dict.Remove(dead[i]);
            }
            catch (Exception) { }
        }

        private static void PruneLongNestedDict(Dictionary<long, Dictionary<string, float>> dict, HashSet<long> aliveIds)
        {
            if (dict == null || dict.Count == 0) return;
            try
            {
                var dead = new List<long>();
                foreach (var kv in dict)
                {
                    if (!aliveIds.Contains(kv.Key))
                        dead.Add(kv.Key);
                }
                for (int i = 0; i < dead.Count; i++)
                    dict.Remove(dead[i]);
            }
            catch (Exception) { }
        }

        private static void PruneActorListDict<T>(Dictionary<Actor, List<T>> dict, HashSet<long> aliveIds)
        {
            if (dict == null || dict.Count == 0) return;
            try
            {
                var dead = new List<Actor>();
                foreach (var kv in dict)
                {
                    if (kv.Key == null || !kv.Key.isAlive() || !aliveIds.Contains(kv.Key.getID()))
                        dead.Add(kv.Key);
                }
                for (int i = 0; i < dead.Count; i++)
                    dict.Remove(dead[i]);
            }
            catch (Exception) { }
        }

        private static void PruneLongListDict(Dictionary<long, List<string>> dict, HashSet<long> aliveIds)
        {
            if (dict == null || dict.Count == 0) return;
            try
            {
                var dead = new List<long>();
                foreach (var kv in dict)
                {
                    if (!aliveIds.Contains(kv.Key))
                        dead.Add(kv.Key);
                }
                for (int i = 0; i < dead.Count; i++)
                    dict.Remove(dead[i]);
            }
            catch (Exception) { }
        }
    }
}
