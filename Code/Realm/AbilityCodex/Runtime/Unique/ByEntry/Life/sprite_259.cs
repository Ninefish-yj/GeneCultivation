
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S259System : AbilitySystem
    {
        internal S259System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.2f + pCtx.Stage * 0.1f), 1.5f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 6f + pCtx.Stage * 0.5f, 1f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f + pCtx.Stage);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.07f + missing * 0.05f));
            if (pCtx.Stage >= 2)
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.05f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 7f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.5f, 9f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.008f);
        }
    }
}
