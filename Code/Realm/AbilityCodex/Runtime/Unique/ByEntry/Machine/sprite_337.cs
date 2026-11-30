
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S337System : AbilitySystem
    {
        internal S337System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4.5f + pCtx.Stage * 1.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 2f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 4f), "weakened", 2f);
        }
    }
}
