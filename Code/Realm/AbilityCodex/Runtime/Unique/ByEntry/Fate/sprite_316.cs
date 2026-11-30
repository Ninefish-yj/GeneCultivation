
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S316System : AbilitySystem
    {
        internal S316System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 4f + pCtx.Stage);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 6f), AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.15f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "shield", 3f);
        }
    }
}
