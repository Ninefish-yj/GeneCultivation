
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S256System : AbilitySystem
    {
        internal S256System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.08f + missing * 0.3f));
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f + pCtx.Stage * 0.8f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center,
                    Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 6f),
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.07f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 6f);
        }
    }
}
