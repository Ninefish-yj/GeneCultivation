
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S228System : AbilitySystem
    {
        internal S228System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.65f, 1.2f, 5f);
            bool decaying = pCtx.Target != null && pCtx.Target.isAlive() && pCtx.Target.getHealthRatio() < 0.4f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.24f + pCtx.Stage * 0.06f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f + pCtx.Stage);
            if (decaying)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.04f + pCtx.Stage * 0.01f));
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }
    }
}
