
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S008System : AbilitySystem
    {
        internal S008System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float missing = 1f - pCtx.Caster.getHealthRatio();
            AbilityKit.SelfStatus(pCtx.Caster, "rage", Mathf.Clamp(3f + missing * 3f + pCtx.Stage, 2f, 9f));
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.8f, 1.2f, 7f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "burning", 3f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 1.3f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.1f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "burning", 4f);
        }
    }
}
