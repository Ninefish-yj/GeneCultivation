
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S059System : AbilitySystem
    {
        internal S059System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.75f, 1.2f, 6f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 5f + pCtx.Stage);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.06f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.5f);
            if (pCtx.Stage >= 3)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 9f);
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 5f);
            }
        }
    }
}
