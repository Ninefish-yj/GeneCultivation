
using UnityEngine;

namespace Code.Realm.AbilityCodex
{
    internal sealed class S279System : AbilitySystem
    {
        internal S279System(AbilityCodexEntry pEntry) : base(pEntry) { }

        internal override void OnCast(AbilityCastContext pCtx)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius * 1.2f, 1.8f, 9f);
            AbilityKit.SpawnField(pCtx, radius, 3.5f, 0.8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "stunned", 2f);
            if (pCtx.Stage >= 3)
                AbilityKit.SelfStatus(pCtx.Caster, "slowness", 4f);
        }

        internal override void OnTick(AbilityCastContext pCtx, float pDt)
        {
            float radius = Mathf.Clamp(pCtx.Entry.Radius, 1.4f, 8f);
            AbilityKit.AreaStatus(pCtx.Caster, pCtx.Center, radius, "slowness", 0.8f);
        }
    }
}
