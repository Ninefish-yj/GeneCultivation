
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class PactSealSystem : AbilitySystem
    {
        internal PactSealSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 5.5f);
            bool broken = AbilityKit.ConsumeMark(pCtx, pCtx.Target);
            if (!broken)
            {
                AbilityKit.Mark(pCtx, pCtx.Target);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2f);
                return;
            }

            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 2.5f + pCtx.Stage * 0.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.5f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.18f);
        }
    }
}
