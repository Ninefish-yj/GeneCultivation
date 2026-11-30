
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S032System : AbilitySystem
    {
        internal S032System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.65f, 1.2f, 6f);
            for (int i = 0; i < pCtx.Stage; i++)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (0.14f + i * 0.03f));
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f + pCtx.Stage * 0.4f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, Mathf.Clamp(radius * 1.8f, 1.2f, 9f), "weakened", 3f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.5f);
        }
    }
}
