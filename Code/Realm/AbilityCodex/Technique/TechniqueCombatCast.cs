using System.Collections.Generic;
using Code.Combat;
using Code.Combat.AI;
using Code.Data;
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 1444 条名册技巧（非领域）· 战斗 AI 释放：与 <see cref="TechniqueDomainCast"/> 并行、额度独立。
    /// 每 0.35s 扫描存活修行者；对有身份、接敌的单位，从 TechniqueDb.CollectForActor 的招式里
    /// 排除领域技（领域由 TechniqueDomainCast 管），按 <see cref="TechniqueCombatSituationRules"/>
    /// 做**情境选招**（战斗手感升级 · 样板 B）：先收集合格候选（境界/冷却/气血/射程），再按
    /// 「意图 × 局面」打分择优（残血求生 / 残敌终结 / 眩晕爆发 / 射程适配 / 重复惩罚），
    /// 走正常 <see cref="TechniqueCaster.Cast"/>（含 PxTechniqueFx 像素演出与 AbilityKit 结算）。
    /// 旧的纯轮转 <see cref="TechniqueCombatRule.SelectIndex"/> 保留不动，可随时回退。
    /// </summary>
    internal static class TechniqueCombatCast
    {
        private const float ScanInterval = 0.35f;
        /// <summary>同一单位两次一般技巧释放的最小间隔（秒），避免一轮把全部招式同时倾泻。</summary>
        private const float PerCasterGap = 1.1f;
        private const string GateStateId = "__ai_technique_gate";
        /// <summary>群伤加成用的「身边敌人」扫描半径（格）。</summary>
        private const float NearbyEnemyRadius = 6f;

        private static float _scanClock;
        private static int _rotation;
        private static readonly List<TechniqueDef> Defs = new List<TechniqueDef>(64);
        // 技巧库按身份静态分组。每轮战斗沿用缓存，避免逐人遍历全量技巧定义。
        private static readonly Dictionary<string, List<TechniqueRow>> RowsByIdentity =
            new Dictionary<string, List<TechniqueRow>>(System.StringComparer.Ordinal);

        /// <summary>情境选招的「上一招」记忆：用于同招连放降权（不落盘，单位死后清）。</summary>
        private sealed class CastMemory
        {
            public string LastId;
            public int Repeats;
        }
        private static readonly Dictionary<Actor, CastMemory> Memory = new Dictionary<Actor, CastMemory>(64);
        private static readonly List<Actor> _deadMemory = new List<Actor>(8);
        private static int _memoryPruneAt = 64;

        internal static void Tick(float pDt)
        {
            if (pDt <= 0f || World.world == null || World.world.isPaused()) return;
            _scanClock += pDt;
            if (_scanClock < ScanInterval) return;
            _scanClock = 0f;
            PruneMemory();
            MapBox world = World.world;
            if (world.units == null || world.units.units_only_alive == null) return;
            var units = world.units.units_only_alive;
            for (int i = 0; i < units.Count; i++) TryCast(units[i]);
        }

        /// <summary>尝试让该单位战斗释放一条非领域名册技巧。返回 true = 本次已成功施放。</summary>
        internal static bool TryCast(Actor pCaster)
        {
            Actor enemy = CombatTargeting.EngagementTarget(pCaster);
            if (enemy == null) return false;
            AbilityCodexEntry identity = AbilityCodexIdentity.Get(pCaster);
            if (identity == null) return false;
            int tier = CultivationData.GetRealmTier(pCaster);
            if (tier <= 0) return false;

            float enemyDist = Vector2.Distance(pCaster.current_position, enemy.current_position);
            if (enemyDist > TechniqueCombatRule.MaxEnemyTiles) return false;

            float now = Time.realtimeSinceStartup;
            AbilityRuntimeState gate = AbilityRuntimeState.Of(pCaster, GateStateId);
            if (gate != null && gate.LastCastAt > 0f && now - gate.LastCastAt < PerCasterGap) return false;

            float hpRatio = pCaster.getHealthRatio();
            if (!RowsByIdentity.TryGetValue(identity.Id, out var actorRows))
            {
                TechniqueDb.CollectForEntry(identity, Defs);
                actorRows = new List<TechniqueRow>(Defs.Count);
                for (int i = 0; i < Defs.Count; i++)
                {
                    TechniqueDef def = Defs[i];
                    if (def == null || TechniqueDb.IsDomain(def)) continue;
                    TechniqueRow row = TechniqueRoster.Find(def.Id);
                    if (row.Id == null || !TechniqueCombatRule.IsCombatCandidate(row)) continue;
                    actorRows.Add(row);
                }
                RowsByIdentity.Add(identity.Id, actorRows);
            }
            if (actorRows.Count == 0) return false;

            // 情境快照 → 打分择优（与旧轮转同一资格口径；旧规则保留可回退）。
            TechniqueCombatSituation situation = BuildSituation(pCaster, enemy, enemyDist, tier, hpRatio);
            float rageNow = RageSystem.Current(pCaster, Time.realtimeSinceStartup);
            int idx = TechniqueCombatSituationRules.SelectBestIndex(actorRows, situation,
                r => TechniqueDomainCast.CooldownReady(pCaster, TechniqueDb.Get(r.Id)),
                r =>
                {
                    float hpCost = TechniqueCombatRule.HealthCostRatio(r);
                    if (hpCost > 0f && hpRatio <= hpCost + 0.12f) return false;
                    return RageSystemCore.CanSpend(rageNow, r.RageCost);
                },
                _rotation);
            if (idx < 0) return false;

            TechniqueRow picked = actorRows[idx];
            // 治疗/净化不空放：血量没掉到 88% 以下先留给别的招式。
            if ((picked.EffectKind == AbilityEffectKind.Heal || picked.EffectKind == AbilityEffectKind.Utility)
                && hpRatio >= 0.88f)
                return false;

            TechniqueDef chosen = TechniqueDb.Get(picked.Id);
            if (chosen == null) return false;
            _rotation++;
            string reason;
            if (!TechniqueCaster.Cast(pCaster, chosen, enemy, out reason)) return false;
            if (gate != null) gate.LastCastAt = now;
            RememberCast(pCaster, picked.Id);
            return true;
        }

        // ---------- 情境快照 ----------

        private static TechniqueCombatSituation BuildSituation(Actor pCaster, Actor pEnemy, float pDist, int pTier, float pHpRatio)
        {
            TechniqueCombatSituation sit = default(TechniqueCombatSituation);
            sit.SelfTier = pTier;
            sit.SelfHpRatio = pHpRatio;
            sit.EnemyHpRatio = pEnemy.getHealthRatio();
            sit.EnemyDistance = pDist;
            sit.EnemyStunned = IsControlled(pEnemy);
            sit.NearbyEnemies = CountNearbyEnemies(pCaster, pEnemy);

            CastMemory mem;
            if (Memory.TryGetValue(pCaster, out mem) && mem != null && !string.IsNullOrEmpty(mem.LastId))
            {
                sit.LastCastId = mem.LastId;
                sit.ConsecutiveRepeats = mem.Repeats;
            }
            return sit;
        }

        /// <summary>敌方是否处于控制/硬直（眩晕/定身/冻结/减速）——此时是爆发窗口。</summary>
        private static bool IsControlled(Actor pEnemy) =>
            pEnemy.hasStatus("stunned") || pEnemy.hasStatus("ds_rooted")
            || pEnemy.hasStatus("frozen") || pEnemy.hasStatus("slowness");

        /// <summary>仅在已有交战目标后统计其他敌人，用于群伤选招，不更换主目标。</summary>
        private static int CountNearbyEnemies(Actor pCaster, Actor pPrimary)
        {
            int count = 1;
            WorldTile tile = pCaster.current_tile;
            if (tile == null) return count;
            var nearby = Code.Core.WorldQuery.SnapshotNearby(tile, 2, NearbyEnemyRadius, false);
            if (nearby == null) return count;
            for (int i = 0; i < nearby.Count; i++)
            {
                Actor a = nearby[i];
                if (!ReferenceEquals(a, pPrimary) && CombatBrain.IsEnemy(pCaster, a)) count++;
            }
            return count;
        }

        // ---------- 上一招记忆（重复惩罚） ----------

        private static void RememberCast(Actor pCaster, string pTechniqueId)
        {
            if (pCaster == null || string.IsNullOrEmpty(pTechniqueId)) return;
            CastMemory mem;
            if (!Memory.TryGetValue(pCaster, out mem) || mem == null)
            {
                mem = new CastMemory();
                Memory[pCaster] = mem;
            }
            if (mem.LastId == pTechniqueId) mem.Repeats++;
            else { mem.LastId = pTechniqueId; mem.Repeats = 1; }
        }

        private static void PruneMemory()
        {
            if (Memory.Count < _memoryPruneAt) return;
            _memoryPruneAt = Mathf.Max(64, Memory.Count + 64);
            _deadMemory.Clear();
            foreach (KeyValuePair<Actor, CastMemory> kv in Memory)
            {
                if (kv.Key == null || !kv.Key.isAlive()) _deadMemory.Add(kv.Key);
            }
            for (int i = 0; i < _deadMemory.Count; i++) Memory.Remove(_deadMemory[i]);
        }
    }
}
