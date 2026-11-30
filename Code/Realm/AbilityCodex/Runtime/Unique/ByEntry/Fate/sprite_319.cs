
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class DeathWardSystem : AbilitySystem
    {
        internal DeathWardSystem(AbilityCodexEntry pEntry) : base(pEntry) { }
        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            float max = pCtx.Caster.getMaxHealth();
            // 替死的木偶已备好：先补回一段气血，再立起护罩。
            AbilityKit.SelfHeal(pCtx.Caster, max * Mathf.Max(0.10f, missing * 0.40f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 5f + pCtx.Stage);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 1.5f);
            if (missing > 0.4f)
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 2.5f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 7f);
        }

        internal override float OnStruck(AbilityCastContext pCtx, Actor pAttacker, float pIncomingDamage)
        {
            return AbilityStruckKit.NegateLethal(pCtx, pIncomingDamage, 30f, 0.10f);
        }
    }
}
