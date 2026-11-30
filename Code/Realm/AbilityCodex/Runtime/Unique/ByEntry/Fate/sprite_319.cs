
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class DeathWardSystem : AbilitySystem
    {
        internal DeathWardSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * Mathf.Max(0.12f, missing * 0.45f) * (1f + pCtx.Stage * 0.1f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f + pCtx.Stage);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f);
        }

        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            return AbilityStruckKit.NegateLethal(pCtx, pIncomingDamage, 30f, 0.10f);
        }
    }
}
