
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S098System : AbilitySystem
    {
        internal S098System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            float heal = pCtx.Caster.getMaxHealth() * (0.18f + missing * 0.30f + pCtx.Stage * 0.03f);
            if (pCtx.Stage >= 2 && missing > 0.5f) heal *= 1.3f;
            AbilityKit.SelfHeal(pCtx.Caster, heal);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f);
        }
    }
}
