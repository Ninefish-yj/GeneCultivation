
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S263System : AbilitySystem
    {
        internal S263System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 7f + pCtx.Stage * 1.5f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.06f + missing * 0.1f));
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slow", 8f);
        }
    }
}
