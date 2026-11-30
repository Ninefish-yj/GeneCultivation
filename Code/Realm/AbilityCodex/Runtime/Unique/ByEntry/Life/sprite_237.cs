
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S237System : AbilitySystem
    {
        internal S237System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.08f + missing * 0.22f));
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.08f + missing * 0.1f));
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 2.5f + pCtx.Stage);
            if (pCtx.Stage >= 3)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "slow", 5f);
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
            }
        }
    }
}
