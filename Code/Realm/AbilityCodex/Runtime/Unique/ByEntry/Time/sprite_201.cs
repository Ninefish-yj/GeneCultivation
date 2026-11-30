
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class BreathReturnSystem : AbilitySystem
    {
        internal BreathReturnSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.2f + pCtx.Stage * 0.05f));
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            if (pCtx.Stage >= 2) AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "slowness", 4f);
        }
    }
}
