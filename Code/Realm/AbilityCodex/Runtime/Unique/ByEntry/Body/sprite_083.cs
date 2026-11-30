
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S083System : AbilitySystem
    {
        internal S083System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.5f, 8f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.24f + pCtx.Stage * 0.07f));
            if (pCtx.Stage >= 2)
            {
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1.8f + pCtx.Stage * 0.4f);
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, Mathf.Clamp(radius * 1.3f, 1.5f, 8f),
                    AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.08f);
            }
            if (pCtx.Stage >= 3)
            {
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 4f);
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 5f);
            }
        }
    }
}
