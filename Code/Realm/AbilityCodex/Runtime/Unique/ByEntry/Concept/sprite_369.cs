
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class PermutationSystem : AbilitySystem
    {
        internal PermutationSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3.5f + pCtx.Stage * 0.4f);

            if (pCtx.Target != null)
            {
                AbilityShift.Swap(pCtx.Caster, pCtx.Target, AbilityShift.TintOf(pCtx.Entry));
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.5f);
            }
            else
            {
                AbilityShift.ScrambleInRadius(pCtx.Caster, pCtx.Center, radius, 12);
            }
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
        }
    }
}
