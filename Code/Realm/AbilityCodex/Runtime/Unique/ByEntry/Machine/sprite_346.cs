
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S346System : AbilitySystem
    {
        internal S346System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 5f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 8f);
        }
    }
}
