
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class ConceptCollapseSystem : AbilitySystem
    {
        internal ConceptCollapseSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 5.5f);
            float ratio = pCtx.Target != null ? pCtx.Target.getHealthRatio() : 1f;
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.55f + pCtx.Stage * 0.1f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 5f);

            if (ratio < 0.3f)
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.3f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f);
            }
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 3f);
        }
    }
}
