
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S140System : AbilitySystem
    {
        internal S140System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.7f, 1.2f, 5f);
            bool shared = pCtx.Target != null && pCtx.Target.isAlive() && pCtx.Target.getHealthRatio() < 0.6f;
            float pain = AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * (shared ? 0.28f : 0.16f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius, pain);
            AbilityKit.SelfStatus(pCtx.Caster, "weakened", 2f + pCtx.Stage * 0.8f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "weakened", 3f + pCtx.Stage);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "stunned", 1.2f);
        }
    }
}
