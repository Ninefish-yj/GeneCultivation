using System.Collections.Generic;
using Code.Data;
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>
    /// 450 条名册技巧（非领域）· 战斗 AI 释放：与 <see cref="TechniqueDomainCast"/> 并行、额度独立。
    /// 每 0.35s 扫描存活修行者；对有身份、接敌的单位，从 TechniqueDb.CollectForActor 的招式里
    /// 排除领域技（领域由 TechniqueDomainCast 管），按 <see cref="TechniqueCombatRule"/> 选一条
    /// 境界/冷却/气血/射程都合格的技巧，走正常 <see cref="TechniqueCaster.Cast"/>（含 PxTechniqueFx 像素演出与 AbilityKit 结算）。
    /// </summary>
    internal static class TechniqueCombatCast
    {
        private const float ScanInterval = 0.35f;
        /// <summary>同一单位两次一般技巧释放的最小间隔（秒），避免一轮把全部招式同时倾泻。</summary>
        private const float PerCasterGap = 1.1f;
        private const string GateStateId = "__ai_technique_gate";

        private static float _scanClock;
        private static int _rotation;
        private static readonly List<TechniqueDef> Defs = new List<TechniqueDef>(64);
        private static readonly List<TechniqueRow> Rows = new List<TechniqueRow>(64);

        internal static void Tick(float pDt)
        {
            if (pDt <= 0f || World.world == null || World.world.isPaused()) return;
            _scanClock += pDt;
            if (_scanClock < ScanInterval) return;
            _scanClock = 0f;
            MapBox world = World.world;
            if (world.units == null || world.units.units_only_alive == null) return;
            var units = world.units.units_only_alive;
            for (int i = 0; i < units.Count; i++) TryCast(units[i]);
        }

        /// <summary>尝试让该单位战斗释放一条非领域名册技巧。返回 true = 本次已成功施放。</summary>
        internal static bool TryCast(Actor pCaster)
        {
            if (pCaster == null || !pCaster.isAlive()) return false;
            AbilityCodexEntry identity = AbilityCodexIdentity.Get(pCaster);
            if (identity == null) return false;
            int tier = CultivationData.GetRealmTier(pCaster);
            if (tier <= 0) return false;

            float enemyDist;
            Actor enemy = TechniqueDomainCast.NearestEnemy(pCaster, out enemyDist);
            if (enemy == null || enemyDist > TechniqueCombatRule.MaxEnemyTiles) return false;

            float now = Time.realtimeSinceStartup;
            AbilityRuntimeState gate = AbilityRuntimeState.Of(pCaster, GateStateId);
            if (gate != null && gate.LastCastAt > 0f && now - gate.LastCastAt < PerCasterGap) return false;

            float hpRatio = pCaster.getHealthRatio();
            TechniqueDb.CollectForActor(pCaster, Defs);
            Rows.Clear();
            for (int i = 0; i < Defs.Count; i++)
            {
                TechniqueDef def = Defs[i];
                if (def == null || TechniqueDb.IsDomain(def)) continue;
                TechniqueRow row = TechniqueRoster.Find(def.Id);
                if (row.Id == null || !TechniqueCombatRule.IsCombatCandidate(row)) continue;
                Rows.Add(row);
            }
            if (Rows.Count == 0) return false;

            int idx = TechniqueCombatRule.SelectIndex(Rows, tier,
                r => TechniqueDomainCast.CooldownReady(pCaster, TechniqueDb.Get(r.Id)),
                r =>
                {
                    float hpCost = TechniqueCombatRule.HealthCostRatio(r);
                    return !(hpCost > 0f && hpRatio <= hpCost + 0.12f);
                },
                true, enemyDist, _rotation);
            if (idx < 0) return false;

            TechniqueRow picked = Rows[idx];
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
            return true;
        }
    }
}
