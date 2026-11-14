using System;
using System.Collections.Generic;
using UnityEngine;

namespace Code.Core
{
    /// <summary>
    /// 静态字典清理器
    /// 定期清理所有静态字典中的死单位条目，防止内存泄漏
    /// v0.45.34：解决人数到300-400时卡死、到100多年就卡的问题
    /// </summary>
    public static class StaticDictionaryCleaner
    {
        private static float _lastPruneTime = 0f;
        private const float PruneInterval = 30f; // 每30秒启动一次清理
        // v0.47.8：分片清理。实测一次完整清理出现过 29.24ms（单个帧尖刺），
        // 现在把「建存活集合 + 5 个模块」拆成 6 个阶段，每次调用最多花 2ms，
        // 整个清扫在几次 A 级调度内完成，不再有单帧 29ms 的尖刺。
        private const float StageBudgetSec = 0.002f;
        private static int _stage = 6;
        private static bool _sweepRunning;
        private static readonly HashSet<long> _aliveIdsCache = new HashSet<long>();

        /// <summary>每帧调用，分片完成清理</summary>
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

        /// <summary>获取所有活着的单位ID集合（分片阶段 0）</summary>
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

        /// <summary>清理Realm模块的字典</summary>
        private static void PruneRealmDictionaries(HashSet<long> aliveIds)
        {
            // RealmAbilities._cooldowns
            PruneLongNestedDict(Code.Realm.RealmAbilities._cooldowns, aliveIds);
            // RealmAbilities._rageValues
            PruneLongDict(Code.Realm.RealmAbilities._rageValues, aliveIds);

            // PrototypeSkillTable._nextCast
            PruneActorDict(Code.Realm.PrototypeSkillTable._nextCast, aliveIds);

            // HighTierFlight._combat
            PruneActorDict(Code.Realm.HighTierFlight._combat, aliveIds);

            // DSDomainSystem.s_active
            PruneActorDict(Code.Realm.DSDomainSystem.s_active, aliveIds);
        }

        /// <summary>清理Combat模块的字典</summary>
        private static void PruneCombatDictionaries(HashSet<long> aliveIds)
        {
            // StatusResistPatch._lastAttacker
            PruneActorDict(Code.Combat.StatusResistPatch._lastAttacker, aliveIds);

            // CombatMoveDirector._cooldowns
            PruneActorNestedDict(Code.Combat.Moves.CombatMoveDirector._cooldowns, aliveIds);
            // CombatMoveDirector._lastMove
            PruneActorDict(Code.Combat.Moves.CombatMoveDirector._lastMove, aliveIds);

            // CombatLink._links
            PruneActorDict(Code.Combat.Moves.CombatLink._links, aliveIds);

            // CombatImpactPose._impacts
            PruneActorDict(Code.Combat.Moves.CombatImpactPose._impacts, aliveIds);
            // CombatImpactPose._lastHitAt
            PruneActorDict(Code.Combat.Moves.CombatImpactPose._lastHitAt, aliveIds);

            // CombatMovePose._poses
            PruneActorDict(Code.Combat.Moves.CombatMovePose._poses, aliveIds);

            // CombatBalance._impulses
            PruneActorDict(Code.Combat.CombatBalance._impulses, aliveIds);
            // CombatBalance._applied
            PruneActorDict(Code.Combat.CombatBalance._applied, aliveIds);
            // CombatBalance._pending
            PruneActorDict(Code.Combat.CombatBalance._pending, aliveIds);

            // AbilityStatusPatch._combatCooldowns
            PruneLongDict(Code.Combat.AbilityStatusPatch._combatCooldowns, aliveIds);

            // CombatStanceAI._nextMove
            PruneActorDict(Code.Combat.AI.CombatStanceAI._nextMove, aliveIds);

            // CombatRead._readCooldown
            PruneActorDict(Code.Combat.AI.CombatRead._readCooldown, aliveIds);
            // CombatRead._counters
            PruneActorDict(Code.Combat.AI.CombatRead._counters, aliveIds);
        }

        /// <summary>清理Fx模块的字典</summary>
        private static void PruneFxDictionaries(HashSet<long> aliveIds)
        {
            // RealmAuraFx._rings
            PruneLongDict(Code.Combat.Fx.RealmAuraFx._rings, aliveIds);

            // ElementTraceFx._elemCache
            PruneActorDict(Code.Combat.Fx.ElementTraceFx._elemCache, aliveIds);

            // DomainAuraFx._tracked
            PruneLongDict(Code.Combat.Fx.DomainAuraFx._tracked, aliveIds);

            // CombatStatusFx._attachCd
            PruneActorNestedDict(Code.Combat.Fx.CombatStatusFx._attachCd, aliveIds);

            // CombatNarrative._cd
            PruneActorDict(Code.Combat.Fx.CombatNarrative._cd, aliveIds);

            // CombatMapFx._cooldown
            PruneActorDict(Code.Combat.Fx.CombatMapFx._cooldown, aliveIds);

            // CombatFxDirector._hitCooldown
            PruneActorDict(Code.Combat.Fx.CombatFxDirector._hitCooldown, aliveIds);
            // CombatFxDirector._dashes
            PruneActorDict(Code.Combat.Fx.CombatFxDirector._dashes, aliveIds);

            // CombatAuraFx._attached
            PruneActorDict(Code.Combat.Fx.CombatAuraFx._attached, aliveIds);
            // CombatAuraFx._auraKey
            PruneActorDict(Code.Combat.Fx.CombatAuraFx._auraKey, aliveIds);
            // CombatAuraFx._auraParts
            PruneActorListDict(Code.Combat.Fx.CombatAuraFx._auraParts, aliveIds);
        }

        /// <summary>清理Genome模块的字典</summary>
        private static void PruneGenomeDictionaries(HashSet<long> aliveIds)
        {
            // GeneStatBonus._applied
            PruneLongNestedDict(Code.Realm.Genome.GeneStatBonus._applied, aliveIds);

            // GeneElementSynergy._cache
            PruneLongDict(Code.Realm.Genome.GeneElementSynergy._cache, aliveIds);

            // CultivationData._unlockedCache
            PruneLongListDict(Code.Data.CultivationData._unlockedCache, aliveIds);
        }

        /// <summary>清理Core模块的字典</summary>
        private static void PruneCoreDictionaries(HashSet<long> aliveIds)
        {
            // AnnualTickDriver._lastKnownHealth
            PruneLongDict(Code.Core.AnnualTickDriver._lastKnownHealth, aliveIds);
            // AnnualTickDriver._lastDamagedTime
            PruneLongDict(Code.Core.AnnualTickDriver._lastDamagedTime, aliveIds);
        }

        /// <summary>
        /// 死亡即时清理：单位死亡时立即清理所有相关字典，不用等30秒周期清理
        /// 设计来源：天人武道 MartialRuntimeJanitor
        /// </summary>
        public static void PurgeOnActorDeath(Actor deadActor)
        {
            if (deadActor == null) return;

            long id;
            try { id = deadActor.getID(); }
            catch { return; }
            if (id == 0L) return;

            try
            {
                // Realm 模块
                if (Code.Realm.RealmAbilities._cooldowns != null)
                    Code.Realm.RealmAbilities._cooldowns.Remove(id);
                if (Code.Realm.RealmAbilities._rageValues != null)
                    Code.Realm.RealmAbilities._rageValues.Remove(id);
                if (Code.Realm.PrototypeSkillTable._nextCast != null)
                    Code.Realm.PrototypeSkillTable._nextCast.Remove(deadActor);
                if (Code.Realm.HighTierFlight._combat != null)
                    Code.Realm.HighTierFlight._combat.Remove(deadActor);
                if (Code.Realm.DSDomainSystem.s_active != null)
                    Code.Realm.DSDomainSystem.s_active.Remove(deadActor);

                // Combat 模块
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
                if (Code.Combat.AbilityStatusPatch._combatCooldowns != null)
                    Code.Combat.AbilityStatusPatch._combatCooldowns.Remove(id);
                if (Code.Combat.AI.CombatStanceAI._nextMove != null)
                    Code.Combat.AI.CombatStanceAI._nextMove.Remove(deadActor);
                if (Code.Combat.AI.CombatRead._readCooldown != null)
                    Code.Combat.AI.CombatRead._readCooldown.Remove(deadActor);
                if (Code.Combat.AI.CombatRead._counters != null)
                    Code.Combat.AI.CombatRead._counters.Remove(deadActor);

                // Fx 模块
                if (Code.Combat.Fx.RealmAuraFx._rings != null)
                    Code.Combat.Fx.RealmAuraFx._rings.Remove(id);
                if (Code.Combat.Fx.ElementTraceFx._elemCache != null)
                    Code.Combat.Fx.ElementTraceFx._elemCache.Remove(deadActor);
                if (Code.Combat.Fx.DomainAuraFx._tracked != null)
                    Code.Combat.Fx.DomainAuraFx._tracked.Remove(id);
                if (Code.Combat.Fx.CombatStatusFx._attachCd != null)
                    Code.Combat.Fx.CombatStatusFx._attachCd.Remove(deadActor);
                if (Code.Combat.Fx.CombatNarrative._cd != null)
                    Code.Combat.Fx.CombatNarrative._cd.Remove(deadActor);
                if (Code.Combat.Fx.CombatMapFx._cooldown != null)
                    Code.Combat.Fx.CombatMapFx._cooldown.Remove(deadActor);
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

                // Genome 模块
                if (Code.Realm.Genome.GeneStatBonus._applied != null)
                    Code.Realm.Genome.GeneStatBonus._applied.Remove(id);
                if (Code.Realm.Genome.GeneElementSynergy._cache != null)
                    Code.Realm.Genome.GeneElementSynergy._cache.Remove(id);
                if (Code.Data.CultivationData._unlockedCache != null)
                    Code.Data.CultivationData._unlockedCache.Remove(id);

                // Core 模块
                if (Code.Core.AnnualTickDriver._lastKnownHealth != null)
                    Code.Core.AnnualTickDriver._lastKnownHealth.Remove(id);
                if (Code.Core.AnnualTickDriver._lastDamagedTime != null)
                    Code.Core.AnnualTickDriver._lastDamagedTime.Remove(id);

                // v0.47.0：高阶位登记表（飞行/悬浮热路径 O(1) 早退依赖）
                try { Code.Realm.HighTierFlight.Unregister(deadActor); } catch { }
                // v0.47.0：基因连锁缓存脏标记
                try { Code.GeneLinkageSystem.ForgetActor(deadActor); } catch { }
                // v0.47.3：基因有效集/表达缓存
                try { Code.Realm.Genome.GenomeEffects.InvalidateCache(deadActor); } catch { }
            }
            catch (Exception e)
            {
                DSDebug.Verbose($"[StaticDictionaryCleaner] 死亡即时清理异常: {e.Message}");
            }
        }

        // 辅助方法：清理Dictionary<Actor, T>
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

        // 辅助方法：清理Dictionary<long, T>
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

        // 辅助方法：清理Dictionary<Actor, Dictionary<string, float>>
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

        // 辅助方法：清理Dictionary<long, Dictionary<string, float>>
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

        // 辅助方法：清理Dictionary<Actor, List<T>>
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

        // 辅助方法：清理Dictionary<long, List<string>>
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
