
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class BoundarySystem : AbilitySystem
    {
        internal BoundarySystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.6f, 8f);
            AbilityKit.Terrain(pCtx.Caster, pCtx.Center, AbilityKit.ElementOf(pCtx.Entry.Series), 0.9f + pCtx.Stage * 0.1f);
            int crossed = AbilityKit.Knockback(pCtx.Caster, pCtx.Center, radius, 2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 2f + pCtx.Stage * 0.4f);

            if (crossed > 0)
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.14f);
            }
            else
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
            }
        }
    }
}
