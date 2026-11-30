
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S344System : AbilitySystem
    {
        internal S344System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 6f + pCtx.Stage * 1.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "slow", 3f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f);
        }
    }
}
