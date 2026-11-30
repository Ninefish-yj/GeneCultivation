
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S024System : AbilitySystem
    {
        internal S024System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float blade = Mathf.Clamp(pCtx.Entry.Radius * 0.55f, 1.2f, 5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, blade, "stunned", 1.2f + pCtx.Stage * 0.4f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, blade, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.28f + pCtx.Stage * 0.05f));
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 8f), "slowness", 2.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }
    }
}
