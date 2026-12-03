
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class ZeroSystem : AbilitySystem
    {
        internal ZeroSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 6f);
            AbilityKit.SelfStatus(pCtx.Caster, "slow", 2f);
            bool remains = pCtx.Target == null || pCtx.Target.getHealthRatio() > 0.3f;
            if (remains)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, RootedStatusResolver.Derive(pCtx.Entry, "ds_rooted"), 2f + pCtx.Stage * 0.4f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f);
            }
            else
            {
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.2f);
            }
        }
    }
}
