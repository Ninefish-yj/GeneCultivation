
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S153System : AbilitySystem
    {
        internal S153System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 6f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2f + pCtx.Stage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 4f + pCtx.Stage * 1.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }
    }
}
