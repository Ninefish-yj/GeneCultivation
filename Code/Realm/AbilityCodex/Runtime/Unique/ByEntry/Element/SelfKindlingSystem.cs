using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    /// <summary>薪火（第二律）：以自身为薪。承用者命中敌人时，脚下腾起一片跟身火场，
    /// 场内持续受灼；代价是承用者自己的体温与血，每次显化自扣一份。</summary>
    internal sealed class SelfKindlingSystem : AbilitySystem
    {
        private const float SelfCostRatio = 0.02f;
        private const float TriggerCooldown = 4f;
        private const float TickEvery = 0.75f;

        internal SelfKindlingSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnHit(AbilityCastContext pCtx, Actor pVictim)
        {
            if (pCtx == null || pCtx.Caster == null || !pCtx.Caster.isAlive()) return;
            Actor caster = pCtx.Caster;
            if (!PassiveReady(pCtx.State, TriggerCooldown)) return;

            PayPassiveCost(caster, SelfCostRatio);

            // 火场以承用者为心铺开（六阶以下不构成领域，只是较大的落点）。
            var selfCtx = new AbilityCastContext(
                caster, pVictim, caster.current_position,
                pCtx.Entry, pCtx.System, pCtx.State, pCtx.Stage);
            AbilityKit.SpawnField(selfCtx,
                Mathf.Clamp(pCtx.Entry.Radius, 1.5f, 3.0f),
                3.0f,
                TickEvery);

            AbilityKit.AreaDamage(caster, selfCtx.Center, 3.0f,
                AbilityKit.DamageOf(caster, pCtx.Entry) * 0.08f);
            AbilityKit.AreaStatus(caster, selfCtx.Center, 3.0f,
                "burning", pCtx.Entry.StatusDuration * 0.6f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            if (pCtx == null || pCtx.Caster == null || !pCtx.Caster.isAlive()) return;
            float perTick = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, pCtx.Entry.Radius, perTick);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, pCtx.Entry.Radius, "burning", 1.6f);
        }
    }
}
