
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S277System : AbilitySystem
    {
        internal S277System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.Mark(pCtx, pCtx.Target);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2.5f);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.05f);
        }
    }
}
