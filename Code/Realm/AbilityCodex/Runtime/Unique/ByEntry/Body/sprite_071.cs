
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S071System : AbilitySystem
    {
        internal S071System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f + pCtx.Stage * 0.8f);
            if (pCtx.Stage >= 2 && pCtx.Target != null)
                AbilityKit.Mark(pCtx, pCtx.Target);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 5f), "slowness", 1.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
        }
    }
}
