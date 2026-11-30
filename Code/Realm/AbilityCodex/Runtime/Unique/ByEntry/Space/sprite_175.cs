
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S175System : AbilitySystem
    {
        internal S175System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 5f + pCtx.Stage * 0.8f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f);
        }
    }
}
