
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S155System : AbilitySystem
    {
        internal S155System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.9f, 1.2f, 6f);
            float depth = pCtx.Target != null && pCtx.Target.getHealthRatio() < 0.5f ? 1.4f : 1f;
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", (2.5f + pCtx.Stage) * depth);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 4f + pCtx.Stage);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.12f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 6f);
        }
    }
}
