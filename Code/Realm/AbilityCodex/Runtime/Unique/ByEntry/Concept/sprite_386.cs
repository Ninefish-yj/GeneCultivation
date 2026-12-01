
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class ConceptAnchorSystem : AbilitySystem
    {
        internal ConceptAnchorSystem(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 6f + pCtx.Stage * 2f);
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 2f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center,
                Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 5.5f), "weakened", 2f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.02f);
            if (pCtx.Target != null)
            {
                AbilityKit.Knockback(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 6f), 1.1f);
            }
        }

        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            return AbilityStruckKit.NegateLethal(pCtx, pIncomingDamage, 18f, 0.08f);
        }
    }
}
