
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S251System : AbilitySystem
    {
        internal S251System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * (1.2f + pCtx.Stage * 0.12f), 1.4f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 5f + pCtx.Stage * 0.5f, 0.8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 2.4f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 1f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 7f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.1f, 1.4f, 8.5f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 1.2f);
            if (pCtx.Stage >= 2)
                AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 0.5f);
        }
    }
}
