using System;
using UnityEngine;
using Code.Realm.AbilityCodex;

namespace Code.Combat.AI
{
    /// <summary>
    /// AI 仇恨与站位底座：识别敌我、为有身份单位维持环绕/控距姿态。
    /// 旧版通用招式编排（mv_ 选招/连招/擒拿/AoE/终极决策）已整层下线，
    /// 单位战斗回退原版普攻；现役招式接入：领域技由 <see cref="TechniqueDomainCast"/> 独立额度释放，
    /// 其余 1444 条名册技巧由 <see cref="TechniqueCombatCast"/> 按冷却/境界/消耗/怒气/目标战斗释放。
    /// </summary>
    public static class CombatBrain
    {
        private const float DecisionInterval = 0.4f;

        private static float CurrentInterval
        {
            get
            {
                switch (Code.Core.PerfGovernor.Current)
                {
                    case Code.Core.PerfGovernor.Tier.UltraLow: return 0.9f;
                    case Code.Core.PerfGovernor.Tier.Minimal: return 0.7f;
                    case Code.Core.PerfGovernor.Tier.Balanced: return 0.5f;
                    default: return DecisionInterval;
                }
            }
        }

        private static float _lastDecision;

        public static void Tick(float dt)
        {
            try
            {
                if (World.world == null || World.world.isPaused()) return;
                float now = Time.unscaledTime;
                if (now - _lastDecision < CurrentInterval) return;
                _lastDecision = now;
                AdjustStances();
                // 领域技战斗释放：交战目标在 2~7 格内、冷却已好、同域未在场。
                TechniqueDomainCast.Tick(dt);
                // 1444 条名册技巧（非领域）：独立额度，按冷却/境界/消耗/怒气/射程选招走 TechniqueCaster.Cast。
                TechniqueCombatCast.Tick(dt);
                CombatStanceAI.Prune();
            }
            catch (Exception e)
            { Code.Core.Safe.Report("CombatBrain", e); }
        }

        // 相机可越过活动地图边缘。空隙和外侧维度没有本图地块，不能把它们映射到边缘单位。
        private static WorldTile ActiveTileAt(Vector3 position) =>
            World.world.GetTile(Mathf.FloorToInt(position.x), Mathf.FloorToInt(position.y));

        private static void AdjustStances()
        {
            Camera cam = Camera.main;
            if (cam == null) return;
            WorldTile centerTile = ActiveTileAt(cam.transform.position);
            if (centerTile == null) return;
            var units = Code.Core.WorldQuery.SnapshotNearby(centerTile, 24, 60f, false);
            if (units == null) return;

            int budget = 0;
            foreach (Actor unit in units)
            {
                if (++budget > 80) break;
                if (unit == null || !unit.isAlive()) continue;
                if (!AbilityCodexIdentity.Has(unit)) continue;
                Actor target = CombatTargeting.EngagementTarget(unit);
                if (target != null) CombatStanceAI.AdjustStance(unit, target);
            }
        }

        public static bool IsEnemy(Actor a, Actor b) => CombatTargeting.IsEnemy(a, b);
    }
}
