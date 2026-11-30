
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S038System : AbilitySystem
    {
        internal S038System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            AbilityKit.SelfStatus(pCtx.Caster, "rage", 5f + pCtx.Stage);
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.05f, 1.2f, 7f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius,
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.16f + pCtx.Stage * 0.05f));
            if (pCtx.Stage >= 3)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f);
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.2f);
            }
        }
    }
}
