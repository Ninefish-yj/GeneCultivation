
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S265System : AbilitySystem
    {
        internal S265System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.85f, 1.2f, 7f);
            float damage = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry);
            if (pCtx.Stage >= 2) radius = Mathf.Clamp(radius * 1.45f, 1.2f, 9f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, damage * (0.12f + pCtx.Stage * 0.03f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "poisoned", 3f + pCtx.Stage);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 2.5f);
            AbilityKit.SelfHeal(pCtx.Caster, pCtx.Caster.getMaxHealth() * (0.03f + pCtx.Stage * 0.015f));
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 5f);
        }
    }
}
