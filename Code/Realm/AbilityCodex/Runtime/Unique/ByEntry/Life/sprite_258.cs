
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S258System : AbilitySystem
    {
        internal S258System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.08f + missing * 0.45f));
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f + pCtx.Stage);
            if (pCtx.Stage >= 3)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f);
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f);
            }
        }
    }
}
