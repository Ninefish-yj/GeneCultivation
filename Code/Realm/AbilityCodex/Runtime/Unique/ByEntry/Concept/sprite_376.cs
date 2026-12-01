
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class ReductioSystem : AbilitySystem
    {
        internal ReductioSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            bool confident = pCtx.Target != null && pCtx.Target.getHealthRatio() > 0.75f;
            float weaken = confident ? 6f : 3f;

            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", weaken + pCtx.Stage * 0.3f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (confident ? 0.14f : 0.08f));
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 0.8f);
            if (confident)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.5f);
            }
            if (pCtx.Caster.getHealthRatio() < 0.5f)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f);
            }
        }
    }
}
