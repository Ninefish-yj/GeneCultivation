
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class ImmunitySystem : AbilitySystem
    {
        internal ImmunitySystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f + pCtx.Stage * 1.5f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 5.5f), "weakened", 2.5f);
            AbilityKit.Knockback(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 6f), 0.9f);
            if (pCtx.Caster.getHealthRatio() < 0.5f)
            {
                AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.04f);
            }
        }

        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            return AbilityStruckKit.Reflect(pCtx, pAttacker, pIncomingDamage, 0.72f, 0.18f);
        }
    }
}
