
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S204System : AbilitySystem
    {
        internal S204System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.2f, 7f);
            AbilityKit.SelfStatus(pCtx.Caster, "dodge", 2f + pCtx.Stage * 0.7f);
            AbilityKit.AreaDamage(pCtx.Caster, pCtx.Center, radius * 0.7f, AbilityKit.DamageOf(pCtx.Caster, pCtx.Entry) * 0.16f);
            if (pCtx.Stage >= 2)
                AbilityKit.SpawnField(pCtx, radius * 0.6f, 2.5f, 0.7f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "weakened", 4f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            if (pCtx.Stage < 2) return;
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 0.6f, 1.2f, 5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 0.8f + pCtx.Stage * 0.2f);
        }
    }
}
