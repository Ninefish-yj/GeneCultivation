
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S332System : AbilitySystem
    {
        internal S332System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f + pCtx.Stage * 2f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 5f);
        }
    }
}
