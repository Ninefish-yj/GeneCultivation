
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S247System : AbilitySystem
    {
        internal S247System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.06f + missing * 0.4f));
            if (pCtx.Stage >= 2)
                AbilityKit.AreaHeal(pCtx.Caster, pCtx.Center,
                    Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f),
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f
                        + pCtx.Caster.getMaxHealth() * 0.02f);
            AbilityKit.SelfStatus(pCtx.Caster, "shield", 4f + pCtx.Stage);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 8f);
        }
    }
}
