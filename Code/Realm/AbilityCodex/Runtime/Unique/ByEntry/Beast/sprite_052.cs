
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class CatNineLivesSystem : AbilitySystem
    {
        internal CatNineLivesSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.18f + pCtx.Stage * 0.04f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f + pCtx.Stage);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f);
            if (pCtx.Stage >= 3) AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }

        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            return AbilityStruckKit.NegateLethal(pCtx, pIncomingDamage, 20f, 0.15f);
        }
    }
}
