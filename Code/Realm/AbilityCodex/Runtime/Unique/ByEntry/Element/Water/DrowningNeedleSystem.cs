using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>潜针（第四律）：水够密时，阻隔不算阻隔。承用者命中时一线极细的水刃贯入，
    /// 护盾与甲片在贯入处一并被浸透；这一下自付一份血。</summary>
    internal sealed class DrowningNeedleSystem : AbilitySystem
    {
        private const float BreakSeconds = 3f;
        private const float TriggerCooldown = 2.5f;
        private const float TriggerRadius = 1.4f;
        private const float SelfCostRatio = 0.01f;

        internal DrowningNeedleSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnHit(AbilityCastContext pCtx, Actor pVictim)
        {
            if (pCtx == null || pCtx.Caster == null || !pCtx.Caster.isAlive()) return;
            if (pVictim == null || !pVictim.isAlive()) return;
            // 斩断闸先于冷却闸：斩断期直接返回，不触碰冷却计时（冷却照走、不暂停不重置）。
            if (!SeverMayManifest(pCtx)) return;
            if (!PassiveReady(pCtx.State, TriggerCooldown)) return;
            // 付不起就断：气血不足时不显化，斩断承用进入涸期。
            if (!SeverTryPay(pCtx, SelfCostRatio)) return;

            Actor caster = pCtx.Caster;
            PayPassiveCost(caster, SelfCostRatio);
            SeverRecord(pCtx);
            float dmgMul = SeverDamageMul(pCtx);
            float durMul = SeverDurationMul(pCtx);

            Vector2 center = pVictim.current_position;
            float damage = AbilityKit.DamageOf(caster, pCtx.Entry) * 0.3f * dmgMul;

            AbilityKit.AreaDamage(caster, center, TriggerRadius, damage);
            // 贯入处只穿一条线：护盾与甲片被浸透，用破防近似表达。
            AbilityKit.AreaStatus(caster, center, TriggerRadius, "weakened", BreakSeconds * durMul);
            AbilityKit.AreaStatus(caster, center, TriggerRadius, "slowness", pCtx.Entry.StatusDuration * 0.6f * durMul);
        }
    }
}