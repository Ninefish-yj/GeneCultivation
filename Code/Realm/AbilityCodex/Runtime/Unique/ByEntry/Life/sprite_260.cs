
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S260System : AbilitySystem
    {
        internal S260System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.35f + pCtx.Stage * 0.12f), 2f, 9.5f);
            AbilityKit.SpawnField(pCtx, radius, 7f, 1f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.14f + missing * 0.08f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 6f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 8f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.3f, 2f, 9.5f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.09f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 1.2f);
        }
    }
}
