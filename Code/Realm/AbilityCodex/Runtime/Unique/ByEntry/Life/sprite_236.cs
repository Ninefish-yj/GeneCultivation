
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S236System : AbilitySystem
    {
        internal S236System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.15f + pCtx.Stage * 0.2f, 1.6f, 8.5f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.14f + missing * 0.12f));
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * 0.03f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius * 0.8f,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            if (pCtx.Stage >= 3)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f + pCtx.Stage);
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
            }
        }
    }
}
