// ============================================================
// 文件: AbilitySystemManager.cs
// 职责: 超能施法主系统——唯一入口，负责校验/代价/目标/段位/调子系。
// 说明: 具体机制全部在 AbilitySystem 实例；本类不承载任何 EffectKind 分支。
// ============================================================

using Code.Core;
using Code.Data;
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    public static class AbilitySystemManager
    {
        public static bool Cast(Actor pCaster, ProtoSkill pSkill, Actor pPreferredTarget, out string pReason)
        {
            pReason = null;
            if (pCaster == null || !pCaster.isAlive()) { pReason = "单位无效"; return false; }
            if (pSkill == null) { pReason = "招式无效"; return false; }
            if (World.world == null || World.world.isPaused()) { pReason = "世界暂停"; return false; }

            AbilityCodexEntry e = AbilityCodexEffect.EntryOf(pSkill);
            if (e == null) { pReason = "图鉴条目缺失"; return false; }

            int tier = CultivationData.GetRealmTier(pCaster);
            if (tier <= 0) { pReason = "尚未踏入修行"; return false; }

            // 气血代价的自保线：代价再真实，也不让单位把自己一次性抽死
            float hpCost = AbilityKit.HealthCostRatio(e);
            if (hpCost > 0f && pCaster.getHealthRatio() <= hpCost + 0.12f)
            { pReason = "气血不足，无法支付代价"; return false; }

            Actor target = pPreferredTarget;
            if (target == null || target == pCaster || !target.isAlive())
                target = pCaster.attack_target as Actor;
            if (target == null || target == pCaster || !target.isAlive()) target = null;

            // 自身向的能力以自己为圆心（治疗/护盾/增益/功能），其余落在目标或身前
            bool selfCentered = e.EffectKind == AbilityEffectKind.Heal
                || e.EffectKind == AbilityEffectKind.Shield
                || e.EffectKind == AbilityEffectKind.Buff
                || e.EffectKind == AbilityEffectKind.Utility;

            Vector2 center = selfCentered
                ? pCaster.current_position
                : target != null
                    ? target.current_position + new Vector2(0f, 0.35f)
                    : pCaster.current_position + new Vector2(1f, 0.2f);

            int stage = AbilityCodexStages.StageOf(pCaster);
            AbilitySystem system = GeneCultivationConfig.EnableAbilitySystems
                ? AbilitySystemRegistry.Resolve(e.Id)
                : null;
            AbilityRuntimeState state = AbilityRuntimeState.Of(pCaster, e.Id);
            var ctx = new AbilityCastContext(pCaster, target, center, e, system, state, stage);

            // 子系统可先否决施法；否决时尚未支付代价
            if (system != null && !system.OnPrepare(ctx))
            { pReason = "施法条件不足"; return false; }

            // 代价先付：代价不是文案，必须在效果之前落到血量/状态上。
            AbilityCostEngine.Pay(pCaster, e);

            AbilityCodexFx.Play(pCaster, center, e, target);
            if (system != null) system.OnCast(ctx);
            else AbilityKit.ExecuteDefault(ctx);

            if (state != null)
            {
                state.CastCount++;
                state.LastCastAt = Time.realtimeSinceStartup;
            }
            return true;
        }
    }
}
