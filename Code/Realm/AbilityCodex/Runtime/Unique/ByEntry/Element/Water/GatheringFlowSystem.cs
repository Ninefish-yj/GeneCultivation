using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>汇流（第二律）：无泉可引，便以自己为泉。承用者命中敌人时，脚下铺出一片浅流，
    /// 场内一切持续被浸；铺的是自己的热，每次显化自扣一份体温。</summary>
    internal sealed class GatheringFlowSystem : AbilitySystem
    {
        private const float SelfCostRatio = 0.02f;
        private const float TriggerCooldown = 4f;
        private const float TickEvery = 0.75f;

        internal GatheringFlowSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnHit(AbilityCastContext pCtx, Actor pVictim)
        {
            if (pCtx == null || pCtx.Caster == null || !pCtx.Caster.isAlive()) return;
            Actor caster = pCtx.Caster;
            // 斩断闸先于冷却闸：斩断期直接返回，不触碰冷却计时（冷却照走、不暂停不重置）。
            if (!SeverMayManifest(pCtx)) return;
            if (!PassiveReady(pCtx.State, TriggerCooldown)) return;
            // 付不起就断：体温（气血折算）不足时不显化，斩断承用进入涸期；反噬口径「体温扣空，浅流自收」（倒灌）：斩断同时把水倒灌一记到本人。
            if (!SeverTryPay(pCtx, SelfCostRatio))
            {
                AbilityKit.ApplyBacklash(caster, pCtx.Entry);
                return;
            }

            PayPassiveCost(caster, SelfCostRatio);
            SeverRecord(pCtx);
            float dmgMul = SeverDamageMul(pCtx);
            float durMul = SeverDurationMul(pCtx);

            // 浅流以承用者为心铺开（六阶以下不构成领域，只是脚下一片浅水）。
            var selfCtx = new AbilityCastContext(
                caster, pVictim, caster.current_position,
                pCtx.Entry, pCtx.System, pCtx.State, pCtx.Stage);
            AbilityKit.SpawnField(selfCtx,
                Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 3.0f),
                3.0f * durMul,
                TickEvery);

            AbilityKit.AreaDamage(caster, selfCtx.Center, 3.0f,
                AbilityKit.DamageOf(caster, pCtx.Entry) * 0.08f * dmgMul);
            AbilityKit.AreaStatus(caster, selfCtx.Center, 3.0f,
                "slowness", pCtx.Entry.StatusDuration * 0.6f * durMul);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            if (pCtx == null || pCtx.Caster == null || !pCtx.Caster.isAlive()) return;
            float perTick = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, pCtx.Entry.Radius, perTick);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, pCtx.Entry.Radius, "slowness", 1.6f);
        }
    }
}