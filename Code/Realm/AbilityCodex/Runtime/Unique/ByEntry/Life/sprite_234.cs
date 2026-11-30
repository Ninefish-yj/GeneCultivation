
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class StaunchSystem : AbilitySystem
    {
        internal StaunchSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.12f + missing * 0.2f) * (1f + pCtx.Stage * 0.1f));
            AbilityKit.SelfStatus(pCtx.Caster, "slowness", 1.5f);
            if (pCtx.Stage >= 2) AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "slow", 4f);
        }
    }
}
