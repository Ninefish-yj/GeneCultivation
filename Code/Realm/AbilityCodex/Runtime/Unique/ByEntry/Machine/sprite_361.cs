
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S361System : AbilitySystem
    {
        internal S361System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            float amount = pCtx.Caster.getMaxHealth() * (0.06f + missing * 0.12f) * (0.8f + pCtx.Stage * 0.15f);
            AbilityKit.SelfHeal(pCtx.Caster, amount);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 2f + pCtx.Stage);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f);
        }
    }
}
