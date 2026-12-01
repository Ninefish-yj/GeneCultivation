
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class DefinitionSystem : AbilitySystem
    {
        internal DefinitionSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            bool intact = pCtx.Target != null && pCtx.Target.getHealthRatio() > 0.7f;
            float weaken = intact ? 6f : 3f;

            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", weaken);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.10f + pCtx.Stage * 0.03f));
            if (intact)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2f);
            }
            if (pCtx.Caster.getHealthRatio() < 0.5f)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 3f);
            }
        }
    }
}
