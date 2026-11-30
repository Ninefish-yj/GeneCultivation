
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S252System : AbilitySystem
    {
        internal S252System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1f + pCtx.Stage * 0.1f), 1.2f, 7f);
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.1f + missing * 0.1f));
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.04f + missing * 0.16f));
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f + pCtx.Stage);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f);
        }
    }
}
