
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S245System : AbilitySystem
    {
        internal S245System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (0.9f + pCtx.Stage * 0.05f), 1.2f, 6.5f);
            float drain = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.18f + pCtx.Stage * 0.05f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, drain);
            AbilityKit.SelfHeal(pCtx.Caster, drain * 0.6f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.SelfStatus(pCtx.Caster, "rage", 3f + pCtx.Stage);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "poisoned", 6f);
        }
    }
}
